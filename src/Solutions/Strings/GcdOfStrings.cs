namespace LeetCode.Solutions.Strings;

/// <summary>
/// 1071. Greatest Common Divisor of Strings (Easy)
/// https://leetcode.com/problems/greatest-common-divisor-of-strings/
/// Pattern: math (Euclidean algorithm) plus a concatenation check.
/// Approach: a common divisor string exists only if str1 + str2 == str2 + str1.
/// Then its length is gcd(len1, len2).
/// Time O(n + m), space O(n + m) for the concatenations.
/// Edge cases: empty input (guard first, before any modulo), identical strings, no common divisor.
/// </summary>
public static class GcdOfStringsSolution
{
    public static string GcdOfStrings(string str1, string str2)
    {
        ArgumentNullException.ThrowIfNull(str1);
        ArgumentNullException.ThrowIfNull(str2);

        if (str1.Length == 0 || str2.Length == 0)
        {
            return string.Empty;
        }

        if (str1 + str2 != str2 + str1)
        {
            return string.Empty;
        }

        int length = Gcd(str1.Length, str2.Length);
        return str1[..length];
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return a;
    }
}
