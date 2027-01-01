namespace LeetCode.Solutions.Design;

public interface IKeyValueStore<TKey, TValue> where TKey : notnull
{
    /// <summary>Stores or overwrites a value. A null ttl means the entry never expires. Overwriting resets the TTL.</summary>
    void Set(TKey key, TValue value, TimeSpan? ttl = null);

    bool TryGet(TKey key, out TValue? value);

    /// <summary>Returns true only if the key existed and had not already expired.</summary>
    bool Remove(TKey key);
}

/// <summary>
/// In-memory key-value store with per-entry expiration (LLD). Thread-safe through one lock.
/// Store the value plus an ABSOLUTE expiry time (ExpiresAt, null = never) and compute "expired?" when needed.
/// A stored expired flag would go stale, and a TTL alone would lose the time it was set.
/// Expired means now >= ExpiresAt, so a 10 s TTL is gone AT 10 s.
/// Expiry is checked on every read (lazy): required for correctness, because a key must act as missing the moment it
/// expires, not at the next sweep. The sweep (RemoveExpired) is only for memory, so keys nobody reads again do not leak.
/// All operations hold the lock, because a plain Dictionary is not thread-safe and TryGet is check-then-act:
/// without the lock another thread could Set a fresh value between "it is expired" and "remove it", and the fresh value would be deleted.
/// The clock is injected (TimeProvider) so tests move time by hand.
/// Follow-ups: ConcurrentDictionary or lock striping for throughput, a min-heap ordered by expiry so the sweep only
/// touches due entries (O(n) scan otherwise), a max size with LRU eviction.
/// </summary>
public sealed class InMemoryKeyValueStore<TKey, TValue> : IKeyValueStore<TKey, TValue>
    where TKey : notnull
{
    private readonly record struct Entry(TValue Value, DateTimeOffset? ExpiresAt);

    private readonly Dictionary<TKey, Entry> _entries = new();
    private readonly object _gate = new();
    private readonly TimeProvider _time;

    public InMemoryKeyValueStore(TimeProvider? time = null) => _time = time ?? TimeProvider.System;

    public void Set(TKey key, TValue value, TimeSpan? ttl = null)
    {
        if (ttl is { } t && t <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(ttl), "TTL must be positive.");
        }

        lock (_gate)
        {
            var expiresAt = ttl is { } span ? _time.GetUtcNow() + span : (DateTimeOffset?)null;
            _entries[key] = new Entry(value, expiresAt);
        }
    }

    public bool TryGet(TKey key, out TValue? value)
    {
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var entry))
            {
                if (!IsExpired(entry, _time.GetUtcNow()))
                {
                    value = entry.Value;
                    return true;
                }

                _entries.Remove(key);
            }
        }

        value = default;
        return false;
    }

    public bool Remove(TKey key)
    {
        lock (_gate)
        {
            if (!_entries.TryGetValue(key, out var entry))
            {
                return false;
            }

            _entries.Remove(key);
            return !IsExpired(entry, _time.GetUtcNow());
        }
    }

    /// <summary>Sweeps expired entries and returns how many were removed. Call it from a timer.</summary>
    public int RemoveExpired()
    {
        lock (_gate)
        {
            var now = _time.GetUtcNow();
            var expired = _entries.Where(e => IsExpired(e.Value, now)).Select(e => e.Key).ToList();
            foreach (var key in expired)
            {
                _entries.Remove(key);
            }

            return expired.Count;
        }
    }

    /// <summary>Number of stored entries, including expired ones not yet removed.</summary>
    public int StoredCount
    {
        get
        {
            lock (_gate)
            {
                return _entries.Count;
            }
        }
    }

    private static bool IsExpired(Entry entry, DateTimeOffset now) => entry.ExpiresAt is { } at && now >= at;
}
