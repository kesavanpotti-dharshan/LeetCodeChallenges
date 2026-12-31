namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 239. Sliding Window Maximum (Hard) - https://leetcode.com/problems/sliding-window-maximum/
/// Pattern: monotonic deque of INDICES whose values decrease from front to back. The front is the window maximum.
/// For each i: (1) expire the front if its index <= i - k, (2) pop from the back while nums[back] <= nums[i]
/// (a smaller number that arrives earlier can never beat a bigger one that arrives later), (3) push i,
/// (4) once i >= k - 1 the window is full, so record nums[front].
/// Store indices, not values: expiry depends on position, and duplicate values would be ambiguous.
/// Brute force: scan k numbers per window, O(n*k). Heap with lazy deletion: O(n log n).
/// Time O(n): every index is pushed once and popped at most once. Space O(k).
/// Edge cases: k == 1 (returns the array), k == n (single maximum), strictly decreasing and increasing input, duplicates.
/// </summary>
public static class SlidingWindowMaximumSolution
{
    public static int[] MaxSlidingWindow(int[] nums, int k)
    {
        if (nums.Length == 0 || k <= 0)
        {
            return [];
        }

        var result = new int[nums.Length - k + 1];
        var deque = new LinkedList<int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (deque.Count > 0 && deque.First!.Value <= i - k)
            {
                deque.RemoveFirst();
            }

            while (deque.Count > 0 && nums[deque.Last!.Value] <= nums[i])
            {
                deque.RemoveLast();
            }

            deque.AddLast(i);

            if (i >= k - 1)
            {
                result[i - k + 1] = nums[deque.First!.Value];
            }
        }

        return result;
    }

    public static int[] MaxSlidingWindowBruteForce(int[] nums, int k)
    {
        if (nums.Length == 0 || k <= 0)
        {
            return [];
        }

        var result = new int[nums.Length - k + 1];
        for (int start = 0; start < result.Length; start++)
        {
            int max = nums[start];
            for (int j = start + 1; j < start + k; j++)
            {
                max = Math.Max(max, nums[j]);
            }

            result[start] = max;
        }

        return result;
    }
}
