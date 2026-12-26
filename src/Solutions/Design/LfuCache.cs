namespace LeetCode.Solutions.Design;

/// <summary>
/// 460. LFU Cache (Hard) - https://leetcode.com/problems/lfu-cache/
/// Pattern: hash map + one LRU-ordered linked list per frequency + a minFreq pointer.
/// Evict: the least frequently used key; ties are broken by least recently used within that frequency.
/// Structure:
///   _nodes   : key to its list node (O(1) lookup, and the node can be unlinked in O(1)).
///   _buckets : frequency to linked list of entries (First = most recent, Last = least recent).
///   _minFreq : lowest frequency currently present, so the eviction bucket is found in O(1).
/// Touch (every Get, and every Put on an existing key): move the node from bucket f to bucket f+1.
///   If bucket f became empty, delete it, and if f was _minFreq then _minFreq++.
/// New key: evict first if full (take _buckets[_minFreq].Last), then add at frequency 1 and set _minFreq = 1.
/// Complexity: Get and Put are O(1); space O(capacity).
/// Edge cases: capacity 0 (Put is a no-op), update of an existing key counts as a use,
///   evict BEFORE inserting the new key, new key resets _minFreq to 1.
/// </summary>
public class LfuCache
{
    private sealed class Entry
    {
        public required int Key { get; init; }
        public int Value { get; set; }
        public int Freq { get; set; } = 1;
    }

    private readonly int _capacity;
    private readonly Dictionary<int, LinkedListNode<Entry>> _nodes = new();
    private readonly Dictionary<int, LinkedList<Entry>> _buckets = new();
    private int _minFreq;

    public LfuCache(int capacity)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    public int Get(int key)
    {
        if (!_nodes.TryGetValue(key, out var node)) return -1;
        Touch(node);
        return node.Value.Value;
    }

    public void Put(int key, int value)
    {
        if (_capacity == 0) return;

        if (_nodes.TryGetValue(key, out var node))
        {
            node.Value.Value = value;
            Touch(node);
            return;
        }

        if (_nodes.Count == _capacity)
        {
            var bucket = _buckets[_minFreq];
            var victim = bucket.Last!;
            bucket.RemoveLast();
            if (bucket.Count == 0) _buckets.Remove(_minFreq);
            _nodes.Remove(victim.Value.Key);
        }

        var entry = new Entry { Key = key, Value = value };
        _nodes[key] = GetBucket(1).AddFirst(entry);
        _minFreq = 1;
    }

    private void Touch(LinkedListNode<Entry> node)
    {
        var entry = node.Value;
        var oldBucket = _buckets[entry.Freq];
        oldBucket.Remove(node);

        if (oldBucket.Count == 0)
        {
            _buckets.Remove(entry.Freq);
            if (_minFreq == entry.Freq) _minFreq++;
        }

        entry.Freq++;
        GetBucket(entry.Freq).AddFirst(node);
    }

    private LinkedList<Entry> GetBucket(int freq)
    {
        if (!_buckets.TryGetValue(freq, out var list))
        {
            list = new LinkedList<Entry>();
            _buckets[freq] = list;
        }

        return list;
    }
}
