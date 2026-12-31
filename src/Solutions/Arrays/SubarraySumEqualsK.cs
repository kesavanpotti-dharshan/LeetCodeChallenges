namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 560. Subarray Sum Equals K (Medium) - https://leetcode.com/problems/subarray-sum-equals-k/
/// Pattern: prefix sum + hash map of "prefix sum -> times seen".
/// A subarray ending here sums to k exactly when an earlier prefix equals (sum - k).
/// Brute force: every start, extend the end with a running sum, O(n^2). A sliding window fails because negatives
/// mean adding a number can lower the sum.
/// Seed the map with {0: 1} (the empty prefix) so subarrays starting at index 0 are counted.
/// Look up BEFORE recording the current sum, otherwise k == 0 would count a position against itself.
/// Time O(n), space O(n). Uses long sums to avoid overflow.
/// Edge cases: k == 0 with zeros or cancelling numbers ([1,-1,0], k=0 gives 3), single element, all negatives.
/// </summary>
public static class SubarraySumEqualsKSolution
{
    public static int SubarraySum(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);
        var seen = new Dictionary<long, int> { [0] = 1 };
        long sum = 0;
        int count = 0;

        foreach (int n in nums)
        {
            sum += n;

            if (seen.TryGetValue(sum - k, out int times))
                count += times;

            seen[sum] = seen.GetValueOrDefault(sum) + 1;
        }

        return count;
    }
}
