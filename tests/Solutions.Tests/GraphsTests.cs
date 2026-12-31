using LeetCode.Solutions.Graphs;

namespace Solutions.Tests;

public class IslandsTests
{
    private static char[][] Grid(params string[] rows) => rows.Select(r => r.ToCharArray()).ToArray();
    private static int[][] IntGrid(params string[] rows) => rows.Select(r => r.Select(ch => ch - '0').ToArray()).ToArray();

    [Fact]
    public void NumIslands_Example_ReturnsThree() =>
        Assert.Equal(3, IslandsSolution.NumIslands(Grid("11000", "11000", "00100", "00011")));

    [Fact]
    public void NumIslands_OneBigIsland() =>
        Assert.Equal(1, IslandsSolution.NumIslands(Grid("111", "010", "111")));

    [Fact]
    public void NumIslands_DiagonalCellsAreSeparate() =>
        Assert.Equal(2, IslandsSolution.NumIslands(Grid("10", "01")));

    [Fact]
    public void NumIslands_AllWater_ReturnsZero() =>
        Assert.Equal(0, IslandsSolution.NumIslands(Grid("00", "00")));

    [Fact]
    public void NumIslands_EmptyGrid_ReturnsZero() =>
        Assert.Equal(0, IslandsSolution.NumIslands(Array.Empty<char[]>()));

    [Fact]
    public void NumIslands_LargeSolidGrid_DoesNotOverflowStack()
    {
        var grid = Enumerable.Range(0, 500).Select(_ => new string('1', 500).ToCharArray()).ToArray();
        Assert.Equal(1, IslandsSolution.NumIslands(grid));
    }

    [Fact]
    public void MaxArea_ThreeCellIslandBeatsSingles() =>
        Assert.Equal(3, IslandsSolution.MaxAreaOfIsland(IntGrid(
            "0010000", "0001000", "0100110", "0000010")));

    [Fact]
    public void MaxArea_AllWater_ReturnsZero() =>
        Assert.Equal(0, IslandsSolution.MaxAreaOfIsland(IntGrid("000", "000")));

    [Fact]
    public void MaxArea_SingleCell_ReturnsOne() =>
        Assert.Equal(1, IslandsSolution.MaxAreaOfIsland(IntGrid("1")));

    [Fact]
    public void MaxArea_PicksLargerIsland() =>
        Assert.Equal(3, IslandsSolution.MaxAreaOfIsland(IntGrid("1100", "0000", "0111")));
}

public class CourseScheduleTests
{
    [Theory]
    [InlineData(2, new[] { 1, 0 }, true)]
    public void CanFinish_Basic(int n, int[] pair, bool expected) =>
        Assert.Equal(expected, CourseScheduleSolution.CanFinish(n, new[] { pair }));

    [Fact]
    public void CanFinish_TwoCourseCycle_ReturnsFalse() =>
        Assert.False(CourseScheduleSolution.CanFinish(2, new[] { new[] { 1, 0 }, new[] { 0, 1 } }));

    [Fact]
    public void CanFinish_SelfLoop_ReturnsFalse() =>
        Assert.False(CourseScheduleSolution.CanFinish(1, new[] { new[] { 0, 0 } }));

    [Fact]
    public void CanFinish_NoPrerequisites_ReturnsTrue() =>
        Assert.True(CourseScheduleSolution.CanFinish(3, Array.Empty<int[]>()));

    [Fact]
    public void FindOrder_Diamond_RespectsPrerequisites()
    {
        var prereqs = new[] { new[] { 1, 0 }, new[] { 2, 0 }, new[] { 3, 1 }, new[] { 3, 2 } };
        var order = CourseScheduleSolution.FindOrder(4, prereqs);

        Assert.Equal(4, order.Length);
        Assert.Equal(4, order.Distinct().Count());
        foreach (var p in prereqs)
            Assert.True(Array.IndexOf(order, p[1]) < Array.IndexOf(order, p[0]));
    }

    [Fact]
    public void FindOrder_Cycle_ReturnsEmpty() =>
        Assert.Empty(CourseScheduleSolution.FindOrder(2, new[] { new[] { 1, 0 }, new[] { 0, 1 } }));

    [Fact]
    public void FindOrder_SingleCourse_ReturnsZero() =>
        Assert.Equal(new[] { 0 }, CourseScheduleSolution.FindOrder(1, Array.Empty<int[]>()));
}

public class CourseScheduleIVTests
{
    [Fact]
    public void NoPrerequisites_AllFalse() =>
        Assert.Equal(new[] { false, false },
            CourseScheduleIVSolution.CheckIfPrerequisite(2, Array.Empty<int[]>(), new[] { new[] { 1, 0 }, new[] { 0, 1 } }));

    [Fact]
    public void DirectPrerequisite_IsDirectional() =>
        Assert.Equal(new[] { false, true },
            CourseScheduleIVSolution.CheckIfPrerequisite(2, new[] { new[] { 1, 0 } }, new[] { new[] { 0, 1 }, new[] { 1, 0 } }));

    [Fact]
    public void IndirectPrerequisite_ThroughChain() =>
        Assert.Equal(new[] { true, true },
            CourseScheduleIVSolution.CheckIfPrerequisite(3,
                new[] { new[] { 1, 2 }, new[] { 1, 0 }, new[] { 2, 0 } },
                new[] { new[] { 1, 0 }, new[] { 1, 2 } }));

    [Fact]
    public void BranchingGraph_AnswersEachQuery()
    {
        // 0 -> 1 -> 2 and 0 -> 3
        var prereqs = new[] { new[] { 0, 1 }, new[] { 1, 2 }, new[] { 0, 3 } };
        var queries = new[] { new[] { 0, 2 }, new[] { 2, 0 }, new[] { 3, 2 } };
        Assert.Equal(new[] { true, false, false },
            CourseScheduleIVSolution.CheckIfPrerequisite(4, prereqs, queries));
    }

    [Fact]
    public void SameCourse_IsNotItsOwnPrerequisite() =>
        Assert.Equal(new[] { false },
            CourseScheduleIVSolution.CheckIfPrerequisite(2, new[] { new[] { 0, 1 } }, new[] { new[] { 0, 0 } }));
}
