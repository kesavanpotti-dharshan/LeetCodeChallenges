namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 56. Merge Intervals (Medium) - https://leetcode.com/problems/merge-intervals/
/// Pattern: sort by start, then sweep while holding one "current" interval that is still open.
/// Sorting makes overlapping intervals adjacent, so one comparison is enough: next.start &lt;= current.end.
/// On overlap the new end is max(current.end, next.end), not always next.end ([1,10],[2,3] stays [1,10]).
/// No overlap: current is finished, move it to the result and start a new current.
/// The last current is never closed inside the loop, so add it after the loop.
/// Touching intervals ([1,4],[4,5]) merge, hence &lt;= and not &lt;.
/// Time O(n log n) for the sort, space O(n) for the result.
/// Edge cases: empty input, single interval, unsorted input, contained interval, all overlapping, none overlapping.
/// </summary>
public static class MergeIntervalsSolution
{
    public static int[][] Merge(int[][] intervals)
    {
        if (intervals.Length <= 1)
        {
            return intervals.Select(i => new[] { i[0], i[1] }).ToArray();
        }

        // Sort a copy so the caller's array keeps its order.
        var sorted = intervals.OrderBy(i => i[0]).ToArray();
        var result = new List<int[]>();

        // Copy the values so stretching current never modifies the caller's interval.
        var current = new[] { sorted[0][0], sorted[0][1] };

        for (int i = 1; i < sorted.Length; i++)
        {
            if (sorted[i][0] <= current[1])
            {
                current[1] = Math.Max(current[1], sorted[i][1]);
            }
            else
            {
                result.Add(current);
                current = new[] { sorted[i][0], sorted[i][1] };
            }
        }

        result.Add(current);
        return result.ToArray();
    }
}
