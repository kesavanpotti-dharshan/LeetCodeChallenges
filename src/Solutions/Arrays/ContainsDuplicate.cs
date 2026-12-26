namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 217. Contains Duplicate (Easy) - https://leetcode.com/problems/contains-duplicate/
/// Pattern: hash set.
/// Brute force: compare every pair, O(n^2). Too slow for n up to 100,000.
/// HashSet: HashSet.Add returns false when the value is already present. Time O(n), space O(n).
/// Sorted: sort a copy and compare neighbours. Time O(n log n), O(1) extra space if the input may be changed.
/// Edge cases: empty array, single element, duplicates at the ends, negative numbers.
/// </summary>
public static class ContainsDuplicateSolution
{
    public static bool ContainsDuplicate(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        var seen = new HashSet<int>();
        foreach (int num in nums)
        {
            if (!seen.Add(num)) return true;
        }

        return false;
    }

    public static bool ContainsDuplicateSorted(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        int[] copy = (int[])nums.Clone();
        Array.Sort(copy);

        for (int i = 1; i < copy.Length; i++)
        {
            if (copy[i] == copy[i - 1]) return true;
        }

        return false;
    }
}
