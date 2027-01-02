using LeetCode.Solutions.Strings;

namespace Solutions.Tests;

public class ValidParenthesesTests
{
    [Theory]
    [InlineData("()", true)]
    [InlineData("()[]{}", true)]
    [InlineData("{[]}", true)]
    [InlineData("([{}])", true)]
    [InlineData("(())", true)]
    [InlineData("", true)]
    [InlineData("(]", false)]
    [InlineData("([)]", false)]
    [InlineData("(", false)]
    [InlineData(")", false)]
    [InlineData("((", false)]
    [InlineData("))", false)]
    [InlineData(")(", false)]
    [InlineData("{[}", false)]
    [InlineData("(()", false)]
    public void ReturnsExpected(string s, bool expected)
    {
        Assert.Equal(expected, ValidParenthesesSolution.IsValid(s));
    }
}
