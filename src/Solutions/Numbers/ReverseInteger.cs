namespace LeetCode.Solutions.Numbers;

/// <summary>
/// 7. Reverse Integer (Medium) - https://leetcode.com/problems/reverse-integer/
/// Return x with its digits reversed, or 0 if the result does not fit in a signed 32-bit integer.
/// Digit by digit with arithmetic (no string or queue needed): last digit = x % 10, remove it with x / 10,
/// build the answer with result = result * 10 + digit.
/// The trap is overflow. An int wraps silently, so checking AFTER the formula is too late: the wrong number is already there.
/// Check BEFORE multiplying: if result > int.MaxValue / 10 (214748364) the next step must overflow. Negatives use int.MinValue / 10.
/// Negatives work without special handling because in C# -123 % 10 is -3, so the digits come out negative.
/// Trailing zeros vanish naturally (120 builds 0, 2, 21). Never negate x: -int.MinValue overflows, the same trap as in Pow(x, n).
/// For a valid 32-bit input the "digit > 7" and "digit &lt; -8" parts can never trigger (the last digit handled is the input's
/// leading digit, at most 2), but they are the standard, harmless guard.
/// Simplest safe version in real code: compute in long and return 0 if it does not fit in an int (ReverseWithLong).
/// Time O(log x), space O(1).
/// </summary>
public static class ReverseIntegerSolution
{
    public static int Reverse(int x)
    {
        int result = 0;

        while (x != 0)
        {
            int digit = x % 10;
            x /= 10;

            if (result > int.MaxValue / 10 || (result == int.MaxValue / 10 && digit > 7))
            {
                return 0;
            }

            if (result < int.MinValue / 10 || (result == int.MinValue / 10 && digit < -8))
            {
                return 0;
            }

            result = result * 10 + digit;
        }

        return result;
    }

    public static int ReverseWithLong(int x)
    {
        long value = x;
        long result = 0;

        while (value != 0)
        {
            result = result * 10 + value % 10;
            value /= 10;
        }

        return result is < int.MinValue or > int.MaxValue ? 0 : (int)result;
    }
}
