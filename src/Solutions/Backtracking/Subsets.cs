namespace LeetCode.Solutions.Backtracking;

/// <summary>
/// 78. Subsets (Medium) - https://leetcode.com/problems/subsets/
/// Pattern: backtracking over a take/skip decision tree. Each element is taken or skipped, so there are 2^n subsets.
/// After exploring "take", undo it (RemoveAt) so the "skip" branch starts from the right list.
/// When every element is decided, save a COPY of the working list (saving the list itself would end up empty).
/// Time O(n * 2^n) (2^n subsets, copy cost up to n). Space O(n) for recursion and the working list, excluding output.
/// Input must be distinct. For duplicates (90. Subsets II): sort first and, after skipping a value, skip all its copies.
/// Edge cases: empty array returns [[]]; single element returns [[], [x]].
/// </summary>
public static class SubsetsSolution
{
    public static IList<IList<int>> Subsets(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        var result = new List<IList<int>>();
        var current = new List<int>();

        void Explore(int index)
        {
            if (index == nums.Length)
            {
                result.Add(new List<int>(current));
                return;
            }

            current.Add(nums[index]);                    // choice 1: take it
            Explore(index + 1);

            current.RemoveAt(current.Count - 1);         // undo, so skip starts clean
            Explore(index + 1);                          // choice 2: skip it
        }

        Explore(0);
        return result;
    }
}
