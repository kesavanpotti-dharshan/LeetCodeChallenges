using LeetCode.Solutions.Arrays;
using LeetCode.Solutions.BinarySearch;

namespace Solutions.Tests;

public class SearchRotatedSortedArrayTests
{
    [Theory]
    [InlineData(new[] { 4, 5, 6, 7, 0, 1, 2 }, 0, 4)]
    [InlineData(new[] { 4, 5, 6, 7, 0, 1, 2 }, 3, -1)]
    [InlineData(new[] { 4, 5, 6, 7, 0, 1, 2 }, 4, 0)]
    [InlineData(new[] { 4, 5, 6, 7, 0, 1, 2 }, 2, 6)]
    [InlineData(new[] { 3, 1 }, 1, 1)]
    [InlineData(new[] { 1 }, 1, 0)]
    [InlineData(new[] { 1 }, 0, -1)]
    [InlineData(new[] { 1, 2, 3, 4, 5 }, 4, 3)]
    [InlineData(new int[0], 5, -1)]
    public void Search_ReturnsIndexOrMinusOne(int[] nums, int target, int expected) =>
        Assert.Equal(expected, SearchRotatedSortedArraySolution.Search(nums, target));

    [Fact]
    public void Search_FindsEveryElementInEveryRotation()
    {
        var sorted = Enumerable.Range(1, 9).ToArray();
        for (int shift = 0; shift < sorted.Length; shift++)
        {
            var rotated = sorted.Skip(shift).Concat(sorted.Take(shift)).ToArray();
            for (int i = 0; i < rotated.Length; i++)
                Assert.Equal(i, SearchRotatedSortedArraySolution.Search(rotated, rotated[i]));
            Assert.Equal(-1, SearchRotatedSortedArraySolution.Search(rotated, 100));
        }
    }
}

public class SubarraySumEqualsKTests
{
    [Theory]
    [InlineData(new[] { 1, 1, 1 }, 2, 2)]
    [InlineData(new[] { 1, 2, 3 }, 3, 2)]
    [InlineData(new[] { 1, -1, 0 }, 0, 3)]
    [InlineData(new[] { 3, 4, 7, 2, -3, 1, 4, 2 }, 7, 4)]
    [InlineData(new[] { 5 }, 5, 1)]
    [InlineData(new[] { 5 }, 3, 0)]
    [InlineData(new[] { -1, -1, 1 }, 0, 1)]
    [InlineData(new[] { 0, 0, 0 }, 0, 6)]
    public void SubarraySum_CountsMatchingSubarrays(int[] nums, int k, int expected) =>
        Assert.Equal(expected, SubarraySumEqualsKSolution.SubarraySum(nums, k));

    [Fact]
    public void SubarraySum_MatchesBruteForce_OnRandomInputs()
    {
        var rng = new Random(42);
        for (int trial = 0; trial < 200; trial++)
        {
            var nums = Enumerable.Range(0, rng.Next(1, 15)).Select(_ => rng.Next(-5, 6)).ToArray();
            int k = rng.Next(-5, 6);
            int brute = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                int sum = 0;
                for (int j = i; j < nums.Length; j++) { sum += nums[j]; if (sum == k) brute++; }
            }
            Assert.Equal(brute, SubarraySumEqualsKSolution.SubarraySum(nums, k));
        }
    }
}
