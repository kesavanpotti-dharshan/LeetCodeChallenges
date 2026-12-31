using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class LoggerTests
{
    [Fact]
    public void LeetCodeExample_ReturnsExpectedSequence()
    {
        var logger = new Logger();
        Assert.True(logger.ShouldPrintMessage(1, "foo"));
        Assert.True(logger.ShouldPrintMessage(2, "bar"));
        Assert.False(logger.ShouldPrintMessage(3, "foo"));
        Assert.False(logger.ShouldPrintMessage(8, "bar"));
        Assert.False(logger.ShouldPrintMessage(10, "foo"));
        Assert.True(logger.ShouldPrintMessage(11, "foo"));
    }

    [Fact]
    public void RejectedCall_DoesNotExtendTheBlock()
    {
        var logger = new Logger();
        Assert.True(logger.ShouldPrintMessage(0, "a"));
        Assert.False(logger.ShouldPrintMessage(5, "a"));
        Assert.True(logger.ShouldPrintMessage(10, "a"));
    }

    [Fact]
    public void DifferentMessages_AreIndependent()
    {
        var logger = new Logger();
        Assert.True(logger.ShouldPrintMessage(1, "a"));
        Assert.True(logger.ShouldPrintMessage(1, "b"));
    }

    [Fact]
    public void NullMessage_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new Logger().ShouldPrintMessage(1, null!));
}

public class HitCounterTests
{
    public static IEnumerable<object[]> Counters()
    {
        yield return new object[] { new Func<(Action<int> Hit, Func<int, int> Get)>(() => { var c = new QueueHitCounter(); return (c.Hit, c.GetHits); }) };
        yield return new object[] { new Func<(Action<int> Hit, Func<int, int> Get)>(() => { var c = new BucketHitCounter(); return (c.Hit, c.GetHits); }) };
    }

    [Theory]
    [MemberData(nameof(Counters))]
    public void LeetCodeExample(Func<(Action<int> Hit, Func<int, int> Get)> make)
    {
        var (hit, get) = make();
        hit(1); hit(2); hit(3);
        Assert.Equal(3, get(4));
        hit(300);
        Assert.Equal(4, get(300));
        Assert.Equal(3, get(301));
    }

    [Theory]
    [MemberData(nameof(Counters))]
    public void NoHits_ReturnsZero(Func<(Action<int> Hit, Func<int, int> Get)> make)
    {
        var (_, get) = make();
        Assert.Equal(0, get(1000));
    }

    [Theory]
    [MemberData(nameof(Counters))]
    public void ManyHitsInSameSecond_AreAllCounted(Func<(Action<int> Hit, Func<int, int> Get)> make)
    {
        var (hit, get) = make();
        for (int i = 0; i < 1000; i++) hit(5);
        Assert.Equal(1000, get(5));
        Assert.Equal(1000, get(304));
        Assert.Equal(0, get(305));                       // exactly 300 s after the hits
    }

    [Theory]
    [MemberData(nameof(Counters))]
    public void GapLongerThanWindow_ExpiresEverything(Func<(Action<int> Hit, Func<int, int> Get)> make)
    {
        var (hit, get) = make();
        hit(1); hit(2);
        Assert.Equal(0, get(2000));
    }

    [Theory]
    [MemberData(nameof(Counters))]
    public void SlotReuse_DoesNotLeakOldHits(Func<(Action<int> Hit, Func<int, int> Get)> make)
    {
        var (hit, get) = make();
        hit(10);                                         // slot 10
        hit(310);                                        // same slot, 300 s later
        Assert.Equal(1, get(310));
    }
}
