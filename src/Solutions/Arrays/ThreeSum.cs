namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 15. 3Sum (Medium) - https://leetcode.com/problems/3sum/
/// Pattern: sort + two pointers.
/// Approach: sort, fix i, then move lo/hi inward looking for -nums[i]. Skip repeated values
/// for i, lo and hi so each triple appears once.
/// Brute force is O(n^3) with a set to dedupe. This is O(n^2) time, O(1) extra space (plus sort).
/// Sorts the input array in place.
/// Edge cases: fewer than 3 items, all zeros, all positives or negatives, many duplicates.
/// </summary>
public static class ThreeSumSolution
{
    public static IList<IList<int>> ThreeSum(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        Array.Sort(nums);
        var result = new List<IList<int>>();

        for (int i = 0; i < nums.Length - 2; i++)
        {
            if (nums[i] > 0) break;
            if (i > 0 && nums[i] == nums[i - 1]) continue;

            int lo = i + 1, hi = nums.Length - 1;
            while (lo < hi)
            {
                int sum = nums[i] + nums[lo] + nums[hi];
                if (sum < 0)
                {
                    lo++;
                }
                else if (sum > 0)
                {
                    hi--;
                }
                else
                {
                    result.Add(new List<int> { nums[i], nums[lo], nums[hi] });
                    lo++;
                    hi--;
                    while (lo < hi && nums[lo] == nums[lo - 1]) lo++;
                    while (lo < hi && nums[hi] == nums[hi + 1]) hi--;
                }
            }
        }

        return result;
    }
}
