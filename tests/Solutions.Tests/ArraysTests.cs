using LeetCode.Solutions.Arrays;

namespace Solutions.Tests;

public class CanPlaceFlowersTests
{
    [Theory]
    [InlineData(new[] { 1, 0, 0, 0, 1 }, 1, true)]
    [InlineData(new[] { 1, 0, 0, 0, 1 }, 2, false)]
    [InlineData(new[] { 0 }, 1, true)]
    [InlineData(new[] { 1 }, 1, false)]
    [InlineData(new[] { 1 }, 0, true)]
    [InlineData(new[] { 0, 0, 0 }, 2, true)]
    [InlineData(new[] { 0, 0, 1, 0, 0 }, 1, true)]
    [InlineData(new[] { 1, 0, 1, 0, 1 }, 1, false)]
    public void ReturnsExpected(int[] bed, int n, bool expected)
    {
        Assert.Equal(expected, CanPlaceFlowersSolution.CanPlaceFlowers(bed, n));
    }

    [Fact]
    public void DoesNotMutateInput()
    {
        int[] bed = { 1, 0, 0, 0, 1 };
        CanPlaceFlowersSolution.CanPlaceFlowers(bed, 1);
        Assert.Equal(new[] { 1, 0, 0, 0, 1 }, bed);
    }
}

public class KidsWithCandiesTests
{
    [Theory]
    [InlineData(new[] { 2, 3, 5, 1, 3 }, 3, new[] { true, true, true, false, true })]
    [InlineData(new[] { 4, 2, 1, 1, 2 }, 1, new[] { true, false, false, false, false })]
    [InlineData(new[] { 12, 1, 12 }, 10, new[] { true, false, true })]
    [InlineData(new[] { 5 }, 0, new[] { true })]
    public void ReturnsExpected(int[] candies, int extra, bool[] expected)
    {
        Assert.Equal(expected, KidsWithCandiesSolution.KidsWithCandies(candies, extra).ToArray());
    }

    [Fact]
    public void EmptyInputReturnsEmptyList()
    {
        Assert.Empty(KidsWithCandiesSolution.KidsWithCandies(Array.Empty<int>(), 3));
    }
}

public class ThreeSumTests
{
    [Theory]
    [InlineData(new[] { -1, 0, 1, 2, -1, -4 }, new[] { "-1,-1,2", "-1,0,1" })]
    [InlineData(new[] { 0, 0, 0 }, new[] { "0,0,0" })]
    [InlineData(new[] { 0, 0, 0, 0 }, new[] { "0,0,0" })]
    [InlineData(new[] { 0, 1, 1 }, new string[0])]
    [InlineData(new[] { -2, 0, 0, 2, 2 }, new[] { "-2,0,2" })]
    [InlineData(new[] { 1, 2 }, new string[0])]
    [InlineData(new int[0], new string[0])]
    public void ReturnsExpectedTriples(int[] nums, string[] expected)
    {
        var actual = ThreeSumSolution.ThreeSum(nums)
            .Select(t => string.Join(",", t))
            .OrderBy(s => s, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(expected.OrderBy(s => s, StringComparer.Ordinal).ToArray(), actual);
    }
}

public class GroupAnagramsTests
{
    public static IEnumerable<object[]> Cases => new[]
    {
        new object[] { new[] { "eat", "tea", "tan", "ate", "nat", "bat" }, new[] { "ate,eat,tea", "bat", "nat,tan" } },
        new object[] { new[] { "" }, new[] { "" } },
        new object[] { new[] { "a" }, new[] { "a" } },
        new object[] { new[] { "ab", "ba", "ab" }, new[] { "ab,ab,ba" } },
        new object[] { new[] { "abc", "def" }, new[] { "abc", "def" } },
        new object[] { new string[0], new string[0] },
    };

    private static string[] Normalize(IList<IList<string>> groups) => groups
        .Select(g => string.Join(",", g.OrderBy(w => w, StringComparer.Ordinal)))
        .OrderBy(s => s, StringComparer.Ordinal)
        .ToArray();

    [Theory]
    [MemberData(nameof(Cases))]
    public void SortedKeyGroupsCorrectly(string[] input, string[] expected)
    {
        Assert.Equal(expected, Normalize(GroupAnagramsSolution.GroupAnagramsSorted(input)));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void CountKeyGroupsCorrectly(string[] input, string[] expected)
    {
        Assert.Equal(expected, Normalize(GroupAnagramsSolution.GroupAnagramsCounted(input)));
    }
}

public class ContainsDuplicateTests
{
    public static IEnumerable<object[]> Cases => new[]
    {
        new object[] { new[] { 1, 2, 3, 1 }, true },
        new object[] { new[] { 1, 2, 3, 4 }, false },
        new object[] { new[] { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 }, true },
        new object[] { new[] { 1 }, false },
        new object[] { new int[0], false },
        new object[] { new[] { -1, -1 }, true },
        new object[] { new[] { 5, 1, 2, 3, 5 }, true },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void HashSetVersion(int[] nums, bool expected)
    {
        Assert.Equal(expected, ContainsDuplicateSolution.ContainsDuplicate(nums));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void SortedVersion(int[] nums, bool expected)
    {
        Assert.Equal(expected, ContainsDuplicateSolution.ContainsDuplicateSorted(nums));
    }

    [Fact]
    public void SortedVersionDoesNotMutateInput()
    {
        int[] nums = { 3, 1, 2, 1 };
        ContainsDuplicateSolution.ContainsDuplicateSorted(nums);
        Assert.Equal(new[] { 3, 1, 2, 1 }, nums);
    }
}

public class ContainsNearbyDuplicateTests
{
    public static IEnumerable<object[]> Cases => new[]
    {
        new object[] { new[] { 1, 2, 3, 1 }, 3, true },
        new object[] { new[] { 1, 0, 1, 1 }, 1, true },
        new object[] { new[] { 1, 2, 3, 1, 2, 3 }, 2, false },
        new object[] { new[] { 1 }, 5, false },
        new object[] { new[] { 1, 1 }, 0, false },
        new object[] { new[] { 99, 99 }, 2, true },
        new object[] { new int[0], 3, false },
        new object[] { new[] { -1, -1 }, 1, true },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void DictionaryVersion(int[] nums, int k, bool expected)
    {
        Assert.Equal(expected, ContainsNearbyDuplicateSolution.ContainsNearbyDuplicate(nums, k));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void WindowVersion(int[] nums, int k, bool expected)
    {
        Assert.Equal(expected, ContainsNearbyDuplicateSolution.ContainsNearbyDuplicateWindow(nums, k));
    }
}

public class BulbSwitcherTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    [InlineData(8, 2)]
    [InlineData(9, 3)]
    [InlineData(99999999, 9999)]
    [InlineData(1000000000, 31622)]
    public void ReturnsExpected(int n, int expected)
    {
        Assert.Equal(expected, BulbSwitcherSolution.BulbSwitch(n));
    }

    [Fact]
    public void MatchesBruteForceForSmallInputs()
    {
        for (int n = 0; n <= 200; n++)
        {
            Assert.Equal(BulbSwitcherSolution.BulbSwitchBruteForce(n), BulbSwitcherSolution.BulbSwitch(n));
        }
    }

    [Fact]
    public void NegativeInputThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BulbSwitcherSolution.BulbSwitch(-1));
    }
}

public class MergeIntervalsTests
{
    private static int[][] I(params int[][] intervals) => intervals;

    [Fact]
    public void MergesOverlapping_LeavesSeparate()
    {
        var result = MergeIntervalsSolution.Merge(I([1, 3], [2, 6], [8, 10], [15, 18]));
        Assert.Equal(I([1, 6], [8, 10], [15, 18]), result);
    }

    [Fact]
    public void TouchingIntervalsMerge()
    {
        Assert.Equal(I([1, 5]), MergeIntervalsSolution.Merge(I([1, 4], [4, 5])));
    }

    [Fact]
    public void UnsortedInputIsSortedFirst()
    {
        Assert.Equal(I([1, 7]), MergeIntervalsSolution.Merge(I([4, 7], [1, 4])));
    }

    [Fact]
    public void ContainedIntervalKeepsLargerEnd()
    {
        Assert.Equal(I([1, 10]), MergeIntervalsSolution.Merge(I([1, 10], [2, 3])));
    }

    [Fact]
    public void TraceFromPractice()
    {
        var result = MergeIntervalsSolution.Merge(I([8, 10], [1, 3], [2, 6], [12, 15], [4, 5]));
        Assert.Equal(I([1, 6], [8, 10], [12, 15]), result);
    }

    [Fact]
    public void SingleAndEmpty()
    {
        Assert.Equal(I([5, 6]), MergeIntervalsSolution.Merge(I([5, 6])));
        Assert.Empty(MergeIntervalsSolution.Merge([]));
    }

    [Fact]
    public void DoesNotModifyInput()
    {
        var input = I([8, 10], [1, 3], [2, 6]);
        MergeIntervalsSolution.Merge(input);
        Assert.Equal(I([8, 10], [1, 3], [2, 6]), input);
    }
}

public class KthLargestTests
{
    [Theory]
    [InlineData(new[] { 3, 2, 1, 5, 6, 4 }, 2, 5)]
    [InlineData(new[] { 3, 2, 3, 1, 2, 4, 5, 5, 6 }, 4, 4)]
    [InlineData(new[] { 1 }, 1, 1)]
    [InlineData(new[] { 7, 7, 7 }, 2, 7)]
    [InlineData(new[] { -1, -5, -3 }, 1, -1)]
    [InlineData(new[] { -1, -5, -3 }, 3, -5)]
    [InlineData(new[] { 3, 2, 1, 5, 6, 4 }, 3, 4)]
    public void HeapAndSortingAgree(int[] nums, int k, int expected)
    {
        Assert.Equal(expected, KthLargestSolution.FindKthLargest(nums, k));
        Assert.Equal(expected, KthLargestSolution.FindKthLargestBySorting(nums, k));
    }

    [Fact]
    public void DoesNotModifyInput()
    {
        var nums = new[] { 3, 2, 1, 5, 6, 4 };
        KthLargestSolution.FindKthLargestBySorting(nums, 2);
        Assert.Equal(new[] { 3, 2, 1, 5, 6, 4 }, nums);
    }
}

public class SlidingWindowMaximumTests
{
    [Theory]
    [InlineData(new[] { 1, 3, -1, -3, 5, 3, 6, 7 }, 3, new[] { 3, 3, 5, 5, 6, 7 })]
    [InlineData(new[] { 1 }, 1, new[] { 1 })]
    [InlineData(new[] { 5, 3, 1, 2, 4 }, 3, new[] { 5, 3, 4 })]
    [InlineData(new[] { 1, -1 }, 1, new[] { 1, -1 })]
    [InlineData(new[] { 9, 11 }, 2, new[] { 11 })]
    [InlineData(new[] { 4, 3, 2, 1 }, 2, new[] { 4, 3, 2 })]
    [InlineData(new[] { 1, 2, 3, 4 }, 2, new[] { 2, 3, 4 })]
    [InlineData(new[] { 3, 3, 3, 3 }, 2, new[] { 3, 3, 3 })]
    [InlineData(new[] { 7, 2, 4 }, 3, new[] { 7 })]
    public void DequeAndBruteForceMatchExpected(int[] nums, int k, int[] expected)
    {
        Assert.Equal(expected, SlidingWindowMaximumSolution.MaxSlidingWindow(nums, k));
        Assert.Equal(expected, SlidingWindowMaximumSolution.MaxSlidingWindowBruteForce(nums, k));
    }

    [Fact]
    public void AgreesWithBruteForceOnRandomInput()
    {
        var random = new Random(239);
        for (int round = 0; round < 200; round++)
        {
            int n = random.Next(1, 40);
            int k = random.Next(1, n + 1);
            var nums = Enumerable.Range(0, n).Select(_ => random.Next(-20, 20)).ToArray();

            Assert.Equal(
                SlidingWindowMaximumSolution.MaxSlidingWindowBruteForce(nums, k),
                SlidingWindowMaximumSolution.MaxSlidingWindow(nums, k));
        }
    }
}
