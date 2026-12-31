namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 215. Kth Largest Element in an Array (Medium) - https://leetcode.com/problems/kth-largest-element-in-an-array/
/// Pattern: min-heap of size k. Keep only the k biggest numbers seen so far.
/// When the heap grows past k, Dequeue removes the smallest, which cannot be in the top k.
/// After the loop the top (Peek) is the smallest of the k biggest, which is the kth largest.
/// A max-heap would hand back the biggest first, the wrong end to throw away. (Kth smallest uses a max-heap of size k.)
/// A heap is not sorted: only the top is guaranteed.
/// Time O(n log k), space O(k). Simple alternative: sort and take index n-k, O(n log n).
/// Quickselect is O(n) average, O(n^2) worst; know the name.
/// Edge cases: k == 1 (maximum), k == n (minimum), duplicates ([3,2,3,1,2,4,5,5,6], k=4 gives 4), negatives.
/// </summary>
public static class KthLargestSolution
{
    public static int FindKthLargest(int[] nums, int k)
    {
        var heap = new PriorityQueue<int, int>();   // .NET PriorityQueue is a min-heap by default

        foreach (int n in nums)
        {
            heap.Enqueue(n, n);
            if (heap.Count > k)
            {
                heap.Dequeue();
            }
        }

        return heap.Peek();
    }

    public static int FindKthLargestBySorting(int[] nums, int k)
    {
        var sorted = (int[])nums.Clone();   // keep the caller's array unchanged
        Array.Sort(sorted);
        return sorted[sorted.Length - k];
    }
}
