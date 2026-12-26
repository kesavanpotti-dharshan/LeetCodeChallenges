namespace LeetCode.Solutions.Design;

/// <summary>
/// 146. LRU Cache (Medium) - https://leetcode.com/problems/lru-cache/
/// Pattern: hash map + doubly linked list.
/// Key insight: the map gives O(1) lookup (key to node); the list keeps recency order
///   (First = most recent, Last = least recent), and a node can be unlinked in O(1) once we hold it.
/// Eviction: remove list.Last, and use the key stored in the node to remove the map entry.
/// Complexity: Get and Put are O(1); space O(capacity).
/// Edge cases: updating an existing key (refresh, do not Add), capacity 1, missing key returns -1.
/// Not thread-safe; see the generic version for locking.
/// </summary>
public class LruCache
{
    private readonly int _capacity;
    private readonly Dictionary<int, LinkedListNode<(int Key, int Value)>> _map = new();
    private readonly LinkedList<(int Key, int Value)> _list = new();

    public LruCache(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;
    }

    public int Get(int key)
    {
        if (!_map.TryGetValue(key, out var node)) return -1;
        MoveToFront(node);
        return node.Value.Value;
    }

    public void Put(int key, int value)
    {
        if (_map.TryGetValue(key, out var node))
        {
            node.Value = (key, value);
            MoveToFront(node);
            return;
        }

        if (_map.Count == _capacity)
        {
            var lru = _list.Last!;
            _map.Remove(lru.Value.Key);
            _list.RemoveLast();
        }

        _map[key] = _list.AddFirst((key, value));
    }

    private void MoveToFront(LinkedListNode<(int Key, int Value)> node)
    {
        _list.Remove(node);
        _list.AddFirst(node);
    }
}
