namespace LeetCode.Solutions.BinarySearch;

/// <summary>
/// 33. Search in Rotated Sorted Array (Medium) - https://leetcode.com/problems/search-in-rotated-sorted-array/
/// Pattern: binary search where one half is always sorted. Compare nums[lo] with nums[mid] to find the sorted half,
/// check whether the target lies inside that half's range, then keep or discard it.
/// The "<=" in nums[lo] <= nums[mid] matters: when lo == mid the left half is one element and counts as sorted.
/// mid = lo + (hi - lo) / 2 avoids int overflow. Time O(log n), space O(1). Values must be distinct.
/// With duplicates (81) the sorted half can be ambiguous and the worst case becomes O(n).
/// Edge cases: empty array, single element, not rotated, target missing, two elements.
/// </summary>
public static class SearchRotatedSortedArraySolution
{
    public static int Search(int[] nums, int target)
    {
        ArgumentNullException.ThrowIfNull(nums);
        int lo = 0, hi = nums.Length - 1;

        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (nums[mid] == target) return mid;

            if (nums[lo] <= nums[mid])                       // left half is sorted
            {
                if (nums[lo] <= target && target < nums[mid]) hi = mid - 1;
                else lo = mid + 1;
            }
            else                                             // right half is sorted
            {
                if (nums[mid] < target && target <= nums[hi]) lo = mid + 1;
                else hi = mid - 1;
            }
        }

        return -1;
    }
}
