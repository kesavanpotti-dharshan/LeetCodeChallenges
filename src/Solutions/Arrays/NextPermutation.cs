namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 31. Next Permutation (Medium) - https://leetcode.com/problems/next-permutation/
/// The next permutation is the next arrangement in dictionary order; if the array is the largest arrangement, wrap to the smallest.
/// Key observation: a DESCENDING tail is already the largest arrangement of its numbers, so no reshuffle of the tail alone
/// can give a bigger result. The change must reach the first element left of the tail that is smaller than its right
/// neighbour (the pivot).
///  1. Pivot: scan from the right for the first i where nums[i] &lt; nums[i+1]. None means the whole array is descending.
///  2. Partner: scan from the right for the first j where nums[j] &gt; nums[i]. The tail is descending, so this is the
///     smallest number in it that beats the pivot.
///  3. Swap nums[i] and nums[j].
///  4. Reverse the tail after i. It is still descending, so reversing makes it ascending, the smallest arrangement,
///     giving the smallest possible increase. With no pivot (i = -1) this reverses the whole array.
/// Duplicates: the pivot scan uses nums[i] &gt;= nums[i+1] and the partner scan uses nums[j] &lt;= nums[i], so equal values never count as a dip.
/// Time O(n), space O(1), in place.
/// Edge cases: one element, all equal, already the largest, already the smallest, duplicates ([1,5,1] becomes [5,1,1]).
/// </summary>
public static class NextPermutationSolution
{
    public static void NextPermutation(int[] nums)
    {
        int i = nums.Length - 2;
        while (i >= 0 && nums[i] >= nums[i + 1])
        {
            i--;
        }

        if (i >= 0)
        {
            int j = nums.Length - 1;
            while (nums[j] <= nums[i])
            {
                j--;
            }

            (nums[i], nums[j]) = (nums[j], nums[i]);
        }

        Array.Reverse(nums, i + 1, nums.Length - i - 1);
    }
}
