namespace LeetCode.Solutions.Recursion;

/// <summary>
/// 50. Pow(x, n) (Medium) - https://leetcode.com/problems/powx-n/
/// Pattern: fast exponentiation (halve the power). x^n = (x^(n/2))^2, times an extra x when n is odd.
/// Compute the half ONCE; calling Pow twice per level makes it O(n) again.
/// Negative n: x^(-n) = (1/x)^n. The power is held in a long because -int.MinValue overflows an int.
/// Recursive: O(log n) time, O(log n) stack. Iterative (walk the bits of the power): O(log n) time, O(1) space.
/// Edge cases: n == 0 returns 1, x == 0, x == 1 or -1 with huge n, n == int.MinValue, overflow to infinity.
/// </summary>
public static class PowXNSolution
{
    public static double MyPow(double x, int n)
    {
        long power = n;
        if (power < 0)
        {
            x = 1 / x;
            power = -power;
        }
        return Pow(x, power);
    }

    public static double MyPowIterative(double x, int n)
    {
        long power = n;
        if (power < 0)
        {
            x = 1 / x;
            power = -power;
        }

        double result = 1;
        while (power > 0)
        {
            if ((power & 1) == 1) result *= x;             // this bit of the power is set
            x *= x;                                        // square for the next bit
            power >>= 1;
        }
        return result;
    }

    private static double Pow(double x, long n)
    {
        if (n == 0) return 1;

        double half = Pow(x, n / 2);
        return n % 2 == 0 ? half * half : x * half * half;
    }
}
