namespace LeetCode.Solutions.BinarySearch;

/// <summary>
/// 1539. Kth Missing Positive Number (Easy) - https://leetcode.com/problems/kth-missing-positive-number/
/// Pattern: binary search for the first index satisfying a condition (lower-bound template).
/// Missing numbers before arr[i] = arr[i] - (i + 1); this never decreases, so it is binary searchable.
/// Find the first index lo where that count reaches k (or n if none). lo array elements come before the answer,
/// so the answer is lo + k (counting 1..answer gives lo present numbers and k missing numbers).
/// Rule for the loop: the condition is true at hi and false before lo. True at mid -> hi = mid, false -> lo = mid + 1.
/// Time O(log n), space O(1). Linear scan alternative is O(n).
/// Edge cases: empty array returns k, gaps before the first element ([5,6]), all missing after the array ([1,2,3,4]).
/// </summary>
public static class KthMissingPositiveSolution
{
    public static int FindKthPositive(int[] arr, int k)
    {
        ArgumentNullException.ThrowIfNull(arr);
        int lo = 0, hi = arr.Length;                       // the answer index can be 0..n

        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;

            if (arr[mid] - (mid + 1) >= k) hi = mid;       // k-th missing is at or before arr[mid]
            else lo = mid + 1;                             // not enough missing yet
        }

        return lo + k;
    }
}
