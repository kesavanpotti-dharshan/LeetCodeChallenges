namespace LeetCode.Solutions.LinkedLists;

/// <summary>
/// 23. Merge k Sorted Lists (Hard) - https://leetcode.com/problems/merge-k-sorted-lists/
/// Pattern: min-heap holding one candidate per list, its current front node.
/// Seed the heap with every non-null head. Repeatedly remove the SMALLEST node (not the first inserted),
/// attach it to the output, and push its next node (the new front of that list) if there is one.
/// The dummy head avoids a special case for the first attach.
/// Min-heap, because the next output is always the smallest front; the same reason 215 uses a min-heap.
/// Time O(N log k) for N total nodes, space O(k) for the heap (nodes are relinked, not copied).
/// Alternative: merge lists in pairs (divide and conquer), also O(N log k) with O(1) extra space.
/// Merging each list into one growing result is O(k * N), worse.
/// Edge cases: no lists, all lists empty, null entries mixed in, a single list, duplicates across lists.
/// </summary>
public static class MergeKSortedListsSolution
{
    public static ListNode? MergeKLists(ListNode?[] lists)
    {
        var heap = new PriorityQueue<ListNode, int>();

        foreach (var head in lists)
        {
            if (head != null)
            {
                heap.Enqueue(head, head.val);
            }
        }

        var dummy = new ListNode();
        var tail = dummy;

        while (heap.Count > 0)
        {
            var node = heap.Dequeue();
            tail.next = node;
            tail = node;

            if (node.next != null)
            {
                heap.Enqueue(node.next, node.next.val);
            }
        }

        return dummy.next;
    }
}
