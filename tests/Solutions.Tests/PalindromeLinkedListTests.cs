using LeetCode.Solutions.LinkedLists;

namespace Solutions.Tests;

public class PalindromeLinkedListTests
{
    [Theory]
    [InlineData(new[] { 1, 2, 2, 1 }, true)]
    [InlineData(new[] { 1, 2 }, false)]
    [InlineData(new[] { 1 }, true)]
    [InlineData(new[] { 1, 1 }, true)]
    [InlineData(new[] { 1, 2, 1 }, true)]
    [InlineData(new[] { 1, 2, 3, 2, 1 }, true)]
    [InlineData(new[] { 1, 2, 3, 1, 2 }, false)]
    [InlineData(new[] { 1, 2, 3, 4 }, false)]
    [InlineData(new[] { 9, 9, 9, 9, 9 }, true)]
    public void BothApproachesMatchExpected(int[] values, bool expected)
    {
        Assert.Equal(expected, PalindromeLinkedListSolution.IsPalindrome(ListNode.FromArray(values)));
        Assert.Equal(expected, PalindromeLinkedListSolution.IsPalindromeWithList(ListNode.FromArray(values)));
    }

    [Fact]
    public void EmptyList_IsAPalindrome()
    {
        Assert.True(PalindromeLinkedListSolution.IsPalindrome(null));
    }

    [Theory]
    [InlineData(new[] { 1, 2, 2, 1 })]
    [InlineData(new[] { 1, 2, 3, 2, 1 })]
    [InlineData(new[] { 1, 2, 3, 4 })]
    public void LeavesTheListUnchanged(int[] values)
    {
        var head = ListNode.FromArray(values);
        PalindromeLinkedListSolution.IsPalindrome(head);
        Assert.Equal(values, ListNode.ToArray(head));
    }

    [Fact]
    public void AgreesWithListVersionOnRandomInput()
    {
        var random = new Random(234);
        for (int round = 0; round < 300; round++)
        {
            int n = random.Next(1, 12);
            var values = Enumerable.Range(0, n).Select(_ => random.Next(0, 3)).ToArray();

            Assert.Equal(
                PalindromeLinkedListSolution.IsPalindromeWithList(ListNode.FromArray(values)),
                PalindromeLinkedListSolution.IsPalindrome(ListNode.FromArray(values)));
        }
    }
}
