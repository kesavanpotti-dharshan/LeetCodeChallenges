using LeetCode.Solutions.Arrays;

namespace Solutions.Tests;

public class NextPermutationTests
{
    [Theory]
    [InlineData(new[] { 1, 2, 3 }, new[] { 1, 3, 2 })]
    [InlineData(new[] { 3, 2, 1 }, new[] { 1, 2, 3 })]
    [InlineData(new[] { 1, 1, 5 }, new[] { 1, 5, 1 })]
    [InlineData(new[] { 1, 3, 2 }, new[] { 2, 1, 3 })]
    [InlineData(new[] { 1, 3, 5, 4, 2 }, new[] { 1, 4, 2, 3, 5 })]
    [InlineData(new[] { 1, 5, 1 }, new[] { 5, 1, 1 })]
    [InlineData(new[] { 1 }, new[] { 1 })]
    [InlineData(new[] { 2, 2, 2 }, new[] { 2, 2, 2 })]
    [InlineData(new[] { 1, 2 }, new[] { 2, 1 })]
    [InlineData(new[] { 2, 1 }, new[] { 1, 2 })]
    public void ReturnsExpected(int[] input, int[] expected)
    {
        var nums = (int[])input.Clone();
        NextPermutationSolution.NextPermutation(nums);
        Assert.Equal(expected, nums);
    }

    [Theory]
    [InlineData(new[] { 1, 2, 3 })]
    [InlineData(new[] { 1, 1, 2 })]
    [InlineData(new[] { 1, 2, 2, 3 })]
    [InlineData(new[] { 3, 3, 3 })]
    [InlineData(new[] { 1, 2, 3, 4 })]
    [InlineData(new[] { 0, 1, 1, 2, 2 })]
    public void WalksEveryArrangementInDictionaryOrder_ThenWraps(int[] values)
    {
        var all = AllArrangements(values);

        for (int k = 0; k < all.Count; k++)
        {
            var nums = (int[])all[k].Clone();
            NextPermutationSolution.NextPermutation(nums);
            Assert.Equal(all[(k + 1) % all.Count], nums);
        }
    }

    // All distinct arrangements, generated in dictionary order.
    private static List<int[]> AllArrangements(int[] values)
    {
        var sorted = values.OrderBy(x => x).ToArray();
        var used = new bool[sorted.Length];
        var current = new List<int>();
        var result = new List<int[]>();

        void Build()
        {
            if (current.Count == sorted.Length)
            {
                result.Add(current.ToArray());
                return;
            }

            for (int i = 0; i < sorted.Length; i++)
            {
                if (used[i]) continue;
                if (i > 0 && sorted[i] == sorted[i - 1] && !used[i - 1]) continue;   // skip duplicate branches

                used[i] = true;
                current.Add(sorted[i]);
                Build();
                current.RemoveAt(current.Count - 1);
                used[i] = false;
            }
        }

        Build();
        return result;
    }
}
