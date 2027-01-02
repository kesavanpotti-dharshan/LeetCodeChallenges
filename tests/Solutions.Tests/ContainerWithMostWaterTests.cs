using LeetCode.Solutions.Arrays;

namespace Solutions.Tests;

public class ContainerWithMostWaterTests
{
    [Theory]
    [InlineData(new[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 }, 49)]
    [InlineData(new[] { 1, 1 }, 1)]
    [InlineData(new[] { 4, 3, 2, 1, 4 }, 16)]
    [InlineData(new[] { 1, 2, 1 }, 2)]
    [InlineData(new[] { 2, 3, 4, 5, 18, 17, 6 }, 17)]
    [InlineData(new[] { 1, 0, 0, 0, 0, 0, 0, 2, 2 }, 8)]
    [InlineData(new[] { 0, 0 }, 0)]
    [InlineData(new[] { 5, 5, 5, 5 }, 15)]
    public void TwoPointersAndBruteForceMatchExpected(int[] height, int expected)
    {
        Assert.Equal(expected, ContainerWithMostWaterSolution.MaxArea(height));
        Assert.Equal(expected, ContainerWithMostWaterSolution.MaxAreaBruteForce(height));
    }

    [Fact]
    public void LargestLeetCodeInput_DoesNotOverflow()
    {
        var height = Enumerable.Repeat(10_000, 100_000).ToArray();
        Assert.Equal(999_990_000, ContainerWithMostWaterSolution.MaxArea(height));
    }

    [Fact]
    public void AgreesWithBruteForceOnRandomInput()
    {
        var random = new Random(11);
        for (int round = 0; round < 300; round++)
        {
            int n = random.Next(2, 40);
            var height = Enumerable.Range(0, n).Select(_ => random.Next(0, 50)).ToArray();

            Assert.Equal(
                ContainerWithMostWaterSolution.MaxAreaBruteForce(height),
                ContainerWithMostWaterSolution.MaxArea(height));
        }
    }
}
