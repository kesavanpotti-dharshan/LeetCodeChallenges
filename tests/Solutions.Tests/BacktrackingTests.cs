using LeetCode.Solutions.Backtracking;

namespace Solutions.Tests;

public class SubsetsTests
{
    private static List<string> Normalize(IList<IList<int>> subsets) =>
        subsets.Select(s => string.Join(",", s.OrderBy(x => x))).OrderBy(x => x).ToList();

    [Fact]
    public void ThreeElements_ReturnsAllEightSubsets()
    {
        var result = SubsetsSolution.Subsets(new[] { 1, 2, 3 });
        Assert.Equal(8, result.Count);
        Assert.Equal(new[] { "", "1", "1,2", "1,2,3", "1,3", "2", "2,3", "3" }.OrderBy(x => x).ToList(), Normalize(result));
    }

    [Fact]
    public void EmptyArray_ReturnsOnlyEmptySubset()
    {
        var result = SubsetsSolution.Subsets(Array.Empty<int>());
        Assert.Single(result);
        Assert.Empty(result[0]);
    }

    [Fact]
    public void SingleElement_ReturnsEmptyAndSingleton() =>
        Assert.Equal(new[] { "", "7" }, Normalize(SubsetsSolution.Subsets(new[] { 7 })));

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(10)]
    public void CountIsTwoToTheN_AndNoDuplicates(int n)
    {
        var result = SubsetsSolution.Subsets(Enumerable.Range(1, n).ToArray());
        Assert.Equal(1 << n, result.Count);
        Assert.Equal(result.Count, Normalize(result).Distinct().Count());
    }

    [Fact]
    public void Subsets_AreIndependentCopies()
    {
        var result = SubsetsSolution.Subsets(new[] { 1, 2 });
        Assert.Contains(result, s => s.Count == 2);     // would fail if every entry were the same emptied list
    }
}
