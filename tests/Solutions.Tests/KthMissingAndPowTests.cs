using LeetCode.Solutions.BinarySearch;
using LeetCode.Solutions.Recursion;

namespace Solutions.Tests;

public class KthMissingPositiveTests
{
    [Theory]
    [InlineData(new[] { 2, 3, 4, 7, 11 }, 5, 9)]
    [InlineData(new[] { 1, 2, 3, 4 }, 2, 6)]
    [InlineData(new[] { 5, 6, 7 }, 3, 3)]
    [InlineData(new[] { 5, 6 }, 2, 2)]
    [InlineData(new int[0], 4, 4)]
    [InlineData(new[] { 1 }, 1, 2)]
    [InlineData(new[] { 2 }, 1, 1)]
    public void FindKthPositive_ReturnsKthMissing(int[] arr, int k, int expected) =>
        Assert.Equal(expected, KthMissingPositiveSolution.FindKthPositive(arr, k));

    [Fact]
    public void FindKthPositive_MatchesLinearScan_OnRandomInputs()
    {
        var rng = new Random(7);
        for (int trial = 0; trial < 300; trial++)
        {
            var arr = Enumerable.Range(1, 30).Where(_ => rng.Next(2) == 0).ToArray();
            int k = rng.Next(1, 40);

            int missing = 0, candidate = 0;
            var present = new HashSet<int>(arr);
            while (missing < k)
            {
                candidate++;
                if (!present.Contains(candidate)) missing++;
            }

            Assert.Equal(candidate, KthMissingPositiveSolution.FindKthPositive(arr, k));
        }
    }

    [Fact]
    public void FindKthPositive_AnswerIsNeverInTheArray()
    {
        var arr = new[] { 5, 6, 7 };
        for (int k = 1; k <= 10; k++)
            Assert.DoesNotContain(KthMissingPositiveSolution.FindKthPositive(arr, k), arr);
    }
}

public class PowXNTests
{
    [Theory]
    [InlineData(2.0, 10, 1024.0)]
    [InlineData(2.1, 3, 9.261)]
    [InlineData(2.0, -2, 0.25)]
    [InlineData(2.0, -3, 0.125)]
    [InlineData(5.0, 0, 1.0)]
    [InlineData(0.0, 5, 0.0)]
    [InlineData(1.0, int.MaxValue, 1.0)]
    [InlineData(-1.0, int.MaxValue, -1.0)]
    [InlineData(-1.0, int.MinValue, 1.0)]
    [InlineData(2.0, int.MinValue, 0.0)]
    public void MyPow_ReturnsExpected(double x, int n, double expected)
    {
        Assert.Equal(expected, PowXNSolution.MyPow(x, n), 6);
        Assert.Equal(expected, PowXNSolution.MyPowIterative(x, n), 6);
    }

    [Fact]
    public void MyPow_MatchesMathPow_OnRandomInputs()
    {
        var rng = new Random(11);
        for (int trial = 0; trial < 300; trial++)
        {
            double x = 0.5 + rng.NextDouble() * 1.5;
            int n = rng.Next(-20, 21);
            double expected = Math.Pow(x, n);
            Assert.Equal(expected, PowXNSolution.MyPow(x, n), 6);
            Assert.Equal(expected, PowXNSolution.MyPowIterative(x, n), 6);
        }
    }

    [Fact]
    public void MyPow_LeetCodeRoundingCase_StaysWithinTolerance()
    {
        // Failed on LeetCode when x was inverted before the squaring ladder (error 2.5e-5, limit 1e-5).
        const double x = -0.9999999968539456;
        const int n = -1669585506;
        const double expected = 191.0636968744869;       // high-precision value
        Assert.InRange(PowXNSolution.MyPow(x, n), expected - 1e-5, expected + 1e-5);
        Assert.InRange(PowXNSolution.MyPowIterative(x, n), expected - 1e-5, expected + 1e-5);
    }

    [Fact]
    public void MyPow_LargeResult_OverflowsToInfinity() =>
        Assert.True(double.IsPositiveInfinity(PowXNSolution.MyPow(10.0, 400)));
}
