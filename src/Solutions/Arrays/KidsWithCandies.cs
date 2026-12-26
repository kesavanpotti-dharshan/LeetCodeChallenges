namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 1431. Kids With the Greatest Number of Candies (Easy)
/// https://leetcode.com/problems/kids-with-the-greatest-number-of-candies/
/// Pattern: single pass for the max, second pass to compare.
/// Time O(n), space O(n) for the result. Preallocates the result list.
/// Edge cases: empty array, one kid, all equal, extraCandies == 0.
/// </summary>
public static class KidsWithCandiesSolution
{
    public static IList<bool> KidsWithCandies(int[] candies, int extraCandies)
    {
        ArgumentNullException.ThrowIfNull(candies);

        int max = int.MinValue;
        foreach (int candy in candies)
        {
            if (candy > max) max = candy;
        }

        var result = new List<bool>(candies.Length);
        foreach (int candy in candies)
        {
            result.Add(candy + extraCandies >= max);
        }

        return result;
    }
}
