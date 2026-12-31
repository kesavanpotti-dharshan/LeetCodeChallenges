using LeetCode.Solutions.LinkedLists;

namespace Solutions.Tests;

public class MergeKSortedListsTests
{
    private static int[] Merge(params int[][] lists) =>
        ListNode.ToArray(MergeKSortedListsSolution.MergeKLists(lists.Select(l => ListNode.FromArray(l)).ToArray()));

    [Fact]
    public void LeetCodeExample()
    {
        Assert.Equal(new[] { 1, 1, 2, 3, 4, 4, 5, 6 }, Merge([1, 4, 5], [1, 3, 4], [2, 6]));
    }

    [Fact]
    public void PracticeTrace()
    {
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Merge([2, 5], [1, 3], [4]));
    }

    [Fact]
    public void NoLists_ReturnsNull()
    {
        Assert.Null(MergeKSortedListsSolution.MergeKLists([]));
    }

    [Fact]
    public void OnlyEmptyLists_ReturnsNull()
    {
        Assert.Null(MergeKSortedListsSolution.MergeKLists([null]));
        Assert.Null(MergeKSortedListsSolution.MergeKLists([null, null]));
    }

    [Fact]
    public void NullEntriesAreSkipped()
    {
        var lists = new[] { null, ListNode.FromArray(1, 3), null, ListNode.FromArray(2) };
        Assert.Equal(new[] { 1, 2, 3 }, ListNode.ToArray(MergeKSortedListsSolution.MergeKLists(lists)));
    }

    [Fact]
    public void SingleList_IsReturnedAsIs()
    {
        Assert.Equal(new[] { 1, 2, 3 }, Merge([1, 2, 3]));
    }

    [Fact]
    public void DuplicatesAndNegatives()
    {
        Assert.Equal(new[] { -3, -1, -1, 0, 0, 2 }, Merge([-3, -1, 0], [-1, 0, 2]));
    }

    [Fact]
    public void ListsOfVeryDifferentLengths()
    {
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, Merge([1], [2, 3, 4, 5, 6, 7], [8]));
    }
}
