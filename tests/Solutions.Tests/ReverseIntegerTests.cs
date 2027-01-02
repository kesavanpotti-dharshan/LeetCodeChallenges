using LeetCode.Solutions.Numbers;

namespace Solutions.Tests;

public class ReverseIntegerTests
{
    [Theory]
    [InlineData(123, 321)]
    [InlineData(-123, -321)]
    [InlineData(120, 21)]
    [InlineData(-120, -21)]
    [InlineData(0, 0)]
    [InlineData(7, 7)]
    [InlineData(-7, -7)]
    [InlineData(1000, 1)]
    [InlineData(1534236469, 0)]                 // reversed is 9646324351, too big
    [InlineData(-1534236469, 0)]
    [InlineData(int.MaxValue, 0)]               // 7463847412
    [InlineData(int.MinValue, 0)]               // -8463847412
    [InlineData(1463847412, 2147483641)]        // the largest result that still fits
    [InlineData(-1463847412, -2147483641)]
    [InlineData(1563847412, 0)]                 // reversed 2147483651, just over the limit
    [InlineData(2147447412, 2147447412)]        // a palindrome that fits
    public void BothVersionsMatchExpected(int x, int expected)
    {
        Assert.Equal(expected, ReverseIntegerSolution.Reverse(x));
        Assert.Equal(expected, ReverseIntegerSolution.ReverseWithLong(x));
    }

    [Fact]
    public void AgreesWithLongVersionOnRandomInput()
    {
        var random = new Random(7);
        for (int round = 0; round < 5000; round++)
        {
            int x = random.Next(int.MinValue, int.MaxValue);
            Assert.Equal(ReverseIntegerSolution.ReverseWithLong(x), ReverseIntegerSolution.Reverse(x));
        }
    }
}
