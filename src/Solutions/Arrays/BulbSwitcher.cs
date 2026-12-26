namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 319. Bulb Switcher (Medium) - https://leetcode.com/problems/bulb-switcher/
/// Pattern: math insight (divisor counting).
/// Brute force: simulate every round with a bool array, O(n log n) time, O(n) space.
/// Key insight: bulb k is toggled once per divisor of k, so it ends ON only with an odd number of divisors.
///   Divisors pair up (d, k/d), so the count is even except for perfect squares (d == k/d).
///   Bulbs left on are exactly the perfect squares &lt;= n, so the answer is floor(sqrt(n)).
/// Complexity: O(1) time and space (integer square root below avoids floating-point rounding).
/// Edge cases: n == 0 (no bulbs), n == 1, n just below and at a perfect square, n up to 1e9.
/// </summary>
public static class BulbSwitcherSolution
{
    public static int BulbSwitch(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        int root = (int)Math.Sqrt(n);

        // Guard against floating-point rounding at the boundary.
        while ((long)(root + 1) * (root + 1) <= n) root++;
        while ((long)root * root > n) root--;

        return root;
    }

    public static int BulbSwitchBruteForce(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));

        var on = new bool[n + 1];
        for (int round = 1; round <= n; round++)
        {
            for (int bulb = round; bulb <= n; bulb += round)
            {
                on[bulb] = !on[bulb];
            }
        }

        return on.Count(b => b);
    }
}
