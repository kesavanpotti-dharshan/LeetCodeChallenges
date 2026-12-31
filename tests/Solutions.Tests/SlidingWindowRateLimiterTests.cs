using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class SlidingWindowRateLimiterTests
{
    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset _now = new(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(10);

    [Fact]
    public void AllowsUpToLimit_ThenRejects()
    {
        var limiter = new SlidingWindowRateLimiter(3, Window, new ManualTimeProvider());
        Assert.True(limiter.TryAcquire("u"));
        Assert.True(limiter.TryAcquire("u"));
        Assert.True(limiter.TryAcquire("u"));
        Assert.False(limiter.TryAcquire("u"));
    }

    [Fact]
    public void RequestExactlyOneWindowLater_IsAllowed()
    {
        var clock = new ManualTimeProvider();
        var limiter = new SlidingWindowRateLimiter(1, Window, clock);
        Assert.True(limiter.TryAcquire("u"));
        clock.Advance(TimeSpan.FromSeconds(9));
        Assert.False(limiter.TryAcquire("u"));
        clock.Advance(TimeSpan.FromSeconds(1));      // exactly 10 s after the first request
        Assert.True(limiter.TryAcquire("u"));
    }

    [Fact]
    public void BurstAtWindowEdge_IsRejected_UnlikeFixedWindow()
    {
        var clock = new ManualTimeProvider();
        var limiter = new SlidingWindowRateLimiter(3, Window, clock);
        for (int i = 0; i < 3; i++) Assert.True(limiter.TryAcquire("u"));   // t = 0
        clock.Advance(TimeSpan.FromSeconds(9));
        for (int i = 0; i < 3; i++) Assert.False(limiter.TryAcquire("u"));  // t = 9
        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(limiter.TryAcquire("u"));                               // t = 10
    }

    [Fact]
    public void OneRequestPerSecond_FreesSlotsOneAtATime()
    {
        var clock = new ManualTimeProvider();
        var limiter = new SlidingWindowRateLimiter(3, Window, clock);
        var results = new List<bool>();
        for (int second = 0; second <= 13; second++)
        {
            results.Add(limiter.TryAcquire("u"));
            clock.Advance(TimeSpan.FromSeconds(1));
        }
        // 0-2 allowed, 3-9 rejected, 10-12 allowed, 13 rejected
        Assert.Equal(
            new[] { true, true, true, false, false, false, false, false, false, false, true, true, true, false },
            results);
    }

    [Fact]
    public void RejectedRequests_AreNotRecorded()
    {
        var clock = new ManualTimeProvider();
        var limiter = new SlidingWindowRateLimiter(1, Window, clock);
        Assert.True(limiter.TryAcquire("u"));        // t = 0
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.False(limiter.TryAcquire("u"));       // t = 5, must not extend the block
        clock.Advance(TimeSpan.FromSeconds(5));
        Assert.True(limiter.TryAcquire("u"));        // t = 10
    }

    [Fact]
    public void UsersAreLimitedIndependently()
    {
        var limiter = new SlidingWindowRateLimiter(1, Window, new ManualTimeProvider());
        Assert.True(limiter.TryAcquire("a"));
        Assert.False(limiter.TryAcquire("a"));
        Assert.True(limiter.TryAcquire("b"));
    }

    [Fact]
    public void Constructor_RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlidingWindowRateLimiter(0, Window));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlidingWindowRateLimiter(1, TimeSpan.Zero));
    }

    [Fact]
    public void NullUserId_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new SlidingWindowRateLimiter(1, Window).TryAcquire(null!));

    [Fact]
    public async Task ConcurrentRequests_NeverExceedLimit()
    {
        var limiter = new SlidingWindowRateLimiter(50, TimeSpan.FromMinutes(1));
        int allowed = 0;
        await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => Task.Run(() =>
        {
            if (limiter.TryAcquire("u")) Interlocked.Increment(ref allowed);
        })));
        Assert.Equal(50, allowed);
    }
}
