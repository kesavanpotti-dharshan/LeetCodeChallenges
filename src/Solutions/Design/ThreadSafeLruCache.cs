namespace LeetCode.Solutions.Design;

/// <summary>
/// Thread-safe generic LRU cache with optional per-entry TTL.
/// Structure: Dictionary (key to node) + LinkedList (First = most recent, Last = least recent).
/// Thread safety: one private lock around every operation. A reader-writer lock does not help,
///   because even a read (TryGet) mutates the list to refresh recency, so every operation is a write.
/// TTL: lazy expiry. An expired entry is removed when it is accessed; entries that are never read
///   again leave through normal LRU eviction. A background sweep is the production alternative.
/// Time: uses TimeProvider so tests can control the clock.
/// Scaling: if one lock becomes a bottleneck, shard into N caches by key hash (each with its own lock).
/// Complexity: TryGet, Put and Remove are O(1); space O(capacity).
/// Never call user code (value factories, callbacks) while holding the lock.
/// </summary>
public class ThreadSafeLruCache<TKey, TValue> where TKey : notnull
{
    private sealed class Entry
    {
        public required TKey Key { get; init; }
        public TValue Value { get; set; } = default!;
        public DateTimeOffset? ExpiresAt { get; set; }
    }

    private readonly int _capacity;
    private readonly TimeProvider _time;
    private readonly object _lock = new();
    private readonly Dictionary<TKey, LinkedListNode<Entry>> _map = new();
    private readonly LinkedList<Entry> _list = new();

    public ThreadSafeLruCache(int capacity, TimeProvider? timeProvider = null)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
        _time = timeProvider ?? TimeProvider.System;
    }

    public int Count
    {
        get { lock (_lock) return _map.Count; }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        lock (_lock)
        {
            if (_map.TryGetValue(key, out var node))
            {
                if (IsExpired(node.Value))
                {
                    RemoveNode(node);
                }
                else
                {
                    MoveToFront(node);
                    value = node.Value.Value;
                    return true;
                }
            }
        }

        value = default!;
        return false;
    }

    public void Put(TKey key, TValue value, TimeSpan? ttl = null)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (ttl is { } t && t <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(ttl));

        lock (_lock)
        {
            DateTimeOffset? expiresAt = ttl is null ? null : _time.GetUtcNow() + ttl.Value;

            if (_map.TryGetValue(key, out var node))
            {
                node.Value.Value = value;
                node.Value.ExpiresAt = expiresAt;
                MoveToFront(node);
                return;
            }

            if (_map.Count == _capacity)
            {
                RemoveNode(_list.Last!);
            }

            _map[key] = _list.AddFirst(new Entry { Key = key, Value = value, ExpiresAt = expiresAt });
        }
    }

    public bool Remove(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        lock (_lock)
        {
            if (!_map.TryGetValue(key, out var node)) return false;
            RemoveNode(node);
            return true;
        }
    }

    // Callers must hold _lock.
    private bool IsExpired(Entry entry) =>
        entry.ExpiresAt is { } at && _time.GetUtcNow() >= at;

    private void RemoveNode(LinkedListNode<Entry> node)
    {
        _map.Remove(node.Value.Key);
        _list.Remove(node);
    }

    private void MoveToFront(LinkedListNode<Entry> node)
    {
        _list.Remove(node);
        _list.AddFirst(node);
    }
}
