using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class ThreadSafeLruCacheTests
{
    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset _now = new(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }

    [Fact]
    public void PutThenTryGetReturnsValue()
    {
        var cache = new ThreadSafeLruCache<string, int>(2);
        cache.Put("a", 1);
        Assert.True(cache.TryGet("a", out var value));
        Assert.Equal(1, value);
    }

    [Fact]
    public void MissingKeyReturnsFalse()
    {
        var cache = new ThreadSafeLruCache<string, int>(2);
        Assert.False(cache.TryGet("nope", out _));
    }

    [Fact]
    public void EvictsLeastRecentlyUsed()
    {
        var cache = new ThreadSafeLruCache<int, int>(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.TryGet(1, out _);        // 2 is now least recent
        cache.Put(3, 3);               // evicts 2
        Assert.False(cache.TryGet(2, out _));
        Assert.True(cache.TryGet(1, out _));
        Assert.True(cache.TryGet(3, out _));
    }

    [Fact]
    public void UpdateExistingKeyReplacesValueAndRefreshesRecency()
    {
        var cache = new ThreadSafeLruCache<int, int>(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.Put(1, 10);
        cache.Put(3, 3);               // evicts 2
        Assert.True(cache.TryGet(1, out var v));
        Assert.Equal(10, v);
        Assert.False(cache.TryGet(2, out _));
    }

    [Fact]
    public void RemoveDeletesEntry()
    {
        var cache = new ThreadSafeLruCache<int, int>(2);
        cache.Put(1, 1);
        Assert.True(cache.Remove(1));
        Assert.False(cache.Remove(1));
        Assert.Equal(0, cache.Count);
    }

    [Fact]
    public void EntryExpiresAfterTtl()
    {
        var clock = new ManualTimeProvider();
        var cache = new ThreadSafeLruCache<string, int>(2, clock);
        cache.Put("a", 1, TimeSpan.FromSeconds(10));

        clock.Advance(TimeSpan.FromSeconds(9));
        Assert.True(cache.TryGet("a", out _));

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.False(cache.TryGet("a", out _));
        Assert.Equal(0, cache.Count);
    }

    [Fact]
    public void PutWithoutTtlNeverExpires()
    {
        var clock = new ManualTimeProvider();
        var cache = new ThreadSafeLruCache<string, int>(2, clock);
        cache.Put("a", 1);
        clock.Advance(TimeSpan.FromDays(365));
        Assert.True(cache.TryGet("a", out _));
    }

    [Fact]
    public void ConcurrentUseKeepsCacheWithinCapacity()
    {
        const int capacity = 100;
        var cache = new ThreadSafeLruCache<int, int>(capacity);

        Parallel.For(0, 200_000, i =>
        {
            int key = Random.Shared.Next(0, 500);
            if (i % 3 == 0) cache.Put(key, i);
            else if (i % 3 == 1) cache.TryGet(key, out _);
            else cache.Remove(key);
        });

        Assert.InRange(cache.Count, 0, capacity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void InvalidCapacityThrows(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ThreadSafeLruCache<int, int>(capacity));
    }

    [Fact]
    public void NonPositiveTtlThrows()
    {
        var cache = new ThreadSafeLruCache<int, int>(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => cache.Put(1, 1, TimeSpan.Zero));
    }
}
