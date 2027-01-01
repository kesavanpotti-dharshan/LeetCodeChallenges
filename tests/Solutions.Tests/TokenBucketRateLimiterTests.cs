using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class TokenBucketRateLimiterTests
{
    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset _now = new(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }

    private static TimeSpan Sec(double s) => TimeSpan.FromSeconds(s);

    [Fact]
    public void NewUserCanBurstUpToCapacity_ThenIsRejected()
    {
        var limiter = new TokenBucketRateLimiter(5, 1, new ManualTimeProvider());
        for (int i = 0; i < 5; i++)
        {
            Assert.True(limiter.TryAcquire("u"));
        }

        Assert.False(limiter.TryAcquire("u"));
    }

    [Fact]
    public void TokensRefillOverTime()
    {
        var clock = new ManualTimeProvider();
        var limiter = new TokenBucketRateLimiter(5, 1, clock);
        for (int i = 0; i < 5; i++) limiter.TryAcquire("u");

        clock.Advance(Sec(3));

        Assert.True(limiter.TryAcquire("u"));
        Assert.True(limiter.TryAcquire("u"));
        Assert.True(limiter.TryAcquire("u"));
        Assert.False(limiter.TryAcquire("u"));
    }

    [Fact]
    public void RefillNeverExceedsCapacity()
    {
        var clock = new ManualTimeProvider();
        var limiter = new TokenBucketRateLimiter(3, 1, clock);
        limiter.TryAcquire("u");
        clock.Advance(TimeSpan.FromHours(1));

        int allowed = 0;
        for (int i = 0; i < 10; i++)
        {
            if (limiter.TryAcquire("u")) allowed++;
        }

        Assert.Equal(3, allowed);
    }

    [Fact]
    public void PracticeTrace_CapacityTwo_HalfTokenPerSecond()
    {
        var clock = new ManualTimeProvider();
        var limiter = new TokenBucketRateLimiter(2, 0.5, clock);
        double[] times = [0, 0, 0, 1, 2, 4];
        bool[] expected = [true, true, false, false, true, true];

        double previous = 0;
        for (int i = 0; i < times.Length; i++)
        {
            clock.Advance(Sec(times[i] - previous));
            previous = times[i];
            Assert.Equal(expected[i], limiter.TryAcquire("u"));
        }
    }

    [Fact]
    public void RejectedCall_KeepsTheFractionalToken()
    {
        var clock = new ManualTimeProvider();
        var limiter = new TokenBucketRateLimiter(1, 1, clock);
        Assert.True(limiter.TryAcquire("u"));

        clock.Advance(Sec(0.5));
        Assert.False(limiter.TryAcquire("u"));       // 0.5 token, kept

        clock.Advance(Sec(0.5));
        Assert.True(limiter.TryAcquire("u"));        // 0.5 + 0.5 = 1.0
    }

    [Fact]
    public void UsersAreIndependent()
    {
        var limiter = new TokenBucketRateLimiter(1, 1, new ManualTimeProvider());
        Assert.True(limiter.TryAcquire("a"));
        Assert.False(limiter.TryAcquire("a"));
        Assert.True(limiter.TryAcquire("b"));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -0.5)]
    public void InvalidSettings_Throw(int capacity, double rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBucketRateLimiter(capacity, rate));
    }

    [Fact]
    public async Task ConcurrentRequests_NeverExceedCapacity()
    {
        var limiter = new TokenBucketRateLimiter(100, 0.000001);
        int allowed = 0;

        var tasks = Enumerable.Range(0, 8).Select(_ => Task.Run(() =>
        {
            for (int i = 0; i < 100; i++)
            {
                if (limiter.TryAcquire("shared")) Interlocked.Increment(ref allowed);
            }
        })).ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(100, allowed);                  // 800 attempts, exactly capacity allowed
    }
}
