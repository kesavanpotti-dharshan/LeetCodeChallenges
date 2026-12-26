using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class LruCacheTests
{
    [Fact]
    public void LeetCodeExample()
    {
        var cache = new LruCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        Assert.Equal(1, cache.Get(1));
        cache.Put(3, 3);               // evicts 2
        Assert.Equal(-1, cache.Get(2));
        cache.Put(4, 4);               // evicts 1
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(3, cache.Get(3));
        Assert.Equal(4, cache.Get(4));
    }

    [Fact]
    public void MissingKeyReturnsMinusOne()
    {
        Assert.Equal(-1, new LruCache(1).Get(42));
    }

    [Fact]
    public void CapacityOneEvictsPrevious()
    {
        var cache = new LruCache(1);
        cache.Put(1, 1);
        cache.Put(2, 2);
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(2, cache.Get(2));
    }

    [Fact]
    public void UpdatingExistingKeyChangesValueAndRefreshesRecency()
    {
        var cache = new LruCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.Put(1, 10);              // refresh 1, so 2 is now least recent
        cache.Put(3, 3);               // evicts 2
        Assert.Equal(10, cache.Get(1));
        Assert.Equal(-1, cache.Get(2));
    }

    [Fact]
    public void GetRefreshesRecency()
    {
        var cache = new LruCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.Get(1);                  // 2 is now least recent
        cache.Put(3, 3);
        Assert.Equal(1, cache.Get(1));
        Assert.Equal(-1, cache.Get(2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidCapacityThrows(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache(capacity));
    }
}

public class LfuCacheTests
{
    [Fact]
    public void LeetCodeExample()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        Assert.Equal(1, cache.Get(1));
        cache.Put(3, 3);               // evicts 2 (freq 1)
        Assert.Equal(-1, cache.Get(2));
        Assert.Equal(3, cache.Get(3));
        cache.Put(4, 4);               // 1 and 3 tie at freq 2, evicts 1 (least recent)
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(3, cache.Get(3));
        Assert.Equal(4, cache.Get(4));
    }

    [Fact]
    public void FrequencyBeatsRecency()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.Get(1);
        cache.Get(1);
        cache.Get(2);                  // 2 is more recent, but 1 is used more often
        cache.Put(3, 3);               // evicts 2
        Assert.Equal(-1, cache.Get(2));
        Assert.Equal(1, cache.Get(1));
    }

    [Fact]
    public void TieOnFrequencyEvictsLeastRecentlyUsed()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);               // both freq 1; 1 is older
        cache.Put(3, 3);               // evicts 1
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(2, cache.Get(2));
    }

    [Fact]
    public void PutOnExistingKeyUpdatesValueAndCountsAsUse()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        cache.Put(1, 10);              // freq of 1 becomes 2
        cache.Put(3, 3);               // evicts 2
        Assert.Equal(10, cache.Get(1));
        Assert.Equal(-1, cache.Get(2));
    }

    [Fact]
    public void NewKeyResetsMinFrequency()
    {
        var cache = new LfuCache(2);
        cache.Put(1, 1);
        cache.Get(1);
        cache.Get(1);                  // 1 at freq 3
        cache.Put(2, 2);               // freq 1
        cache.Put(3, 3);               // evicts 2, not 1
        Assert.Equal(-1, cache.Get(2));
        Assert.Equal(1, cache.Get(1));
    }

    [Fact]
    public void CapacityZeroStoresNothing()
    {
        var cache = new LfuCache(0);
        cache.Put(1, 1);
        Assert.Equal(-1, cache.Get(1));
    }

    [Fact]
    public void NegativeCapacityThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LfuCache(-1));
    }
}
