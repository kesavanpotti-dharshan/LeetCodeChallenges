namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 11. Container With Most Water (Medium) - https://leetcode.com/problems/container-with-most-water/
/// Pattern: two pointers from both ends. area = min(height[left], height[right]) * (right - left).
/// Start with the widest container. To find a better one we must shrink the width, so move one pointer inward:
/// always the one at the SHORTER line. Moving the taller line cannot help: the height is still capped by the shorter
/// line (or lower) and the width got smaller, so the area can only stay the same or drop.
/// Discarding the shorter line is safe: any container pairing it with a line inside the range is narrower and
/// still capped by it, and pairings with lines outside the range were already measured.
/// When the two lines are equal, moving either one is fine.
/// Brute force: every pair, O(n^2). Two pointers: O(n) time, O(1) space.
/// Overflow: on LeetCode the maximum area is about 1e9, which fits in an int. With bigger limits use long.
/// Edge cases: two lines only, zero heights, all equal heights, the best pair being the two ends.
/// </summary>
public static class ContainerWithMostWaterSolution
{
    public static int MaxArea(int[] height)
    {
        int left = 0;
        int right = height.Length - 1;
        int best = 0;

        while (left < right)
        {
            int area = Math.Min(height[left], height[right]) * (right - left);
            best = Math.Max(best, area);

            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return best;
    }

    public static int MaxAreaBruteForce(int[] height)
    {
        int best = 0;
        for (int i = 0; i < height.Length; i++)
        {
            for (int j = i + 1; j < height.Length; j++)
            {
                best = Math.Max(best, Math.Min(height[i], height[j]) * (j - i));
            }
        }

        return best;
    }
}
