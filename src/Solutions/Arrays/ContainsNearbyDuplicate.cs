namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 219. Contains Duplicate II (Easy) - https://leetcode.com/problems/contains-duplicate-ii/
/// Pattern: hash map of last index, or a sliding window set of size k.
/// Brute force: compare each element with the next k, O(n * k).
/// Key insight: only the most recent previous index of a value matters.
///   Dictionary: value to last index, check i - last &lt;= k. Always update the index. Time O(n), space O(n).
///   Window set: keep the last k values, Add fails on a repeat. Time O(n), space O(min(n, k)).
/// Edge cases: k == 0 (always false), single element, k larger than the array, negative numbers.
/// </summary>
public static class ContainsNearbyDuplicateSolution
{
    public static bool ContainsNearbyDuplicate(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);

        var lastIndex = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (lastIndex.TryGetValue(nums[i], out int previous) && i - previous <= k)
            {
                return true;
            }

            lastIndex[nums[i]] = i;
        }

        return false;
    }

    public static bool ContainsNearbyDuplicateWindow(int[] nums, int k)
    {
        ArgumentNullException.ThrowIfNull(nums);

        var window = new HashSet<int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (!window.Add(nums[i])) return true;
            if (window.Count > k) window.Remove(nums[i - k]);
        }

        return false;
    }
}
