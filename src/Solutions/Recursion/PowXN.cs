namespace LeetCode.Solutions.Recursion;

/// <summary>
/// 50. Pow(x, n) (Medium) - https://leetcode.com/problems/powx-n/
/// Pattern: fast exponentiation (halve the power). x^n = (x^(n/2))^2, times an extra x when n is odd.
/// Compute the half ONCE; calling Pow twice per level makes it O(n) again.
/// Negative n: compute x^|n| first, then return 1 / result. Do NOT invert x first: 1/x is rounded once and the squaring
/// ladder multiplies that error by about n (LeetCode case x=-0.99999999685, n=-1669585506 fails at 2.5e-5 vs 1e-5 allowed).
/// The power is held in a long because -int.MinValue overflows an int.
/// Recursive: O(log n) time, O(log n) stack. Iterative (walk the bits of the power): O(log n) time, O(1) space.
/// Edge cases: n == 0 returns 1, x == 0, x == 1 or -1 with huge n, n == int.MinValue, overflow to infinity.
/// </summary>
public static class PowXNSolution
{
    public static double MyPow(double x, int n)
    {
        long power = Math.Abs((long)n);
        double result = Pow(x, power);
        return n < 0 ? 1 / result : result;              // invert once, at the end
    }

    public static double MyPowIterative(double x, int n)
    {
        long power = Math.Abs((long)n);

        double result = 1;
        while (power > 0)
        {
            if ((power & 1) == 1) result *= x;             // this bit of the power is set
            x *= x;                                        // square for the next bit
            power >>= 1;
        }
        return n < 0 ? 1 / result : result;                // invert once, at the end
    }

    private static double Pow(double x, long n)
    {
        if (n == 0) return 1;

        double half = Pow(x, n / 2);
        return n % 2 == 0 ? half * half : x * half * half;
    }
}
