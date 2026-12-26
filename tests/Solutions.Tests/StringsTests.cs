using LeetCode.Solutions.Strings;

namespace Solutions.Tests;

public class GcdOfStringsTests
{
    [Theory]
    [InlineData("ABCABC", "ABC", "ABC")]
    [InlineData("ABABAB", "ABAB", "AB")]
    [InlineData("LEET", "CODE", "")]
    [InlineData("ABC", "ABC", "ABC")]
    [InlineData("", "ABC", "")]
    [InlineData("ABC", "", "")]
    public void ReturnsExpected(string a, string b, string expected)
    {
        Assert.Equal(expected, GcdOfStringsSolution.GcdOfStrings(a, b));
    }

    [Fact]
    public void NullInputThrows()
    {
        Assert.Throws<ArgumentNullException>(() => GcdOfStringsSolution.GcdOfStrings(null!, "A"));
    }
}

public class MergeStringsAlternatelyTests
{
    [Theory]
    [InlineData("abc", "pqr", "apbqcr")]
    [InlineData("ab", "pqrs", "apbqrs")]
    [InlineData("abcd", "pq", "apbqcd")]
    [InlineData("", "abc", "abc")]
    [InlineData("abc", "", "abc")]
    public void ReturnsExpected(string a, string b, string expected)
    {
        Assert.Equal(expected, MergeStringsAlternatelySolution.MergeAlternately(a, b));
    }
}

public class LongestSubstringWithoutRepeatingTests
{
    [Theory]
    [InlineData("abcabcbb", 3)]
    [InlineData("bbbbb", 1)]
    [InlineData("pwwkew", 3)]
    [InlineData("abba", 2)]
    [InlineData(" ", 1)]
    [InlineData("a", 1)]
    [InlineData("", 0)]
    [InlineData("dvdf", 3)]
    public void ReturnsExpected(string s, int expected)
    {
        Assert.Equal(expected, LongestSubstringWithoutRepeatingSolution.LengthOfLongestSubstring(s));
    }
}

public class MinimumWindowSubstringTests
{
    [Theory]
    [InlineData("ADOBECODEBANC", "ABC", "BANC")]
    [InlineData("a", "a", "a")]
    [InlineData("a", "aa", "")]
    [InlineData("ab", "b", "b")]
    [InlineData("aa", "aa", "aa")]
    [InlineData("abc", "cba", "abc")]
    [InlineData("bba", "ab", "ba")]
    [InlineData("a", "b", "")]
    [InlineData("abc", "abcd", "")]
    [InlineData("", "a", "")]
    [InlineData("a", "", "")]
    public void ReturnsExpected(string s, string t, string expected)
    {
        Assert.Equal(expected, MinimumWindowSubstringSolution.MinWindow(s, t));
    }
}
