using LeetCode.Solutions.Trees;

namespace Solutions.Tests;

public class ZigzagLevelOrderTests
{
    [Fact]
    public void Example_ReturnsZigzag()
    {
        var root = new TreeNode(3, new TreeNode(9), new TreeNode(20, new TreeNode(15), new TreeNode(7)));
        var result = ZigzagLevelOrderSolution.ZigzagLevelOrder(root);
        Assert.Equal(new[] { new[] { 3 }, new[] { 20, 9 }, new[] { 15, 7 } }, result.Select(l => l.ToArray()));
    }

    [Fact]
    public void ThreeLevelsWithGaps_AlternatesDirection()
    {
        var root = new TreeNode(1, new TreeNode(2, new TreeNode(4)), new TreeNode(3, null, new TreeNode(5)));
        var result = ZigzagLevelOrderSolution.ZigzagLevelOrder(root);
        Assert.Equal(new[] { new[] { 1 }, new[] { 3, 2 }, new[] { 4, 5 } }, result.Select(l => l.ToArray()));
    }

    [Fact]
    public void NullRoot_ReturnsEmpty() =>
        Assert.Empty(ZigzagLevelOrderSolution.ZigzagLevelOrder(null));

    [Fact]
    public void SingleNode_ReturnsOneLevel() =>
        Assert.Equal(new[] { new[] { 1 } }, ZigzagLevelOrderSolution.ZigzagLevelOrder(new TreeNode(1)).Select(l => l.ToArray()));
}
