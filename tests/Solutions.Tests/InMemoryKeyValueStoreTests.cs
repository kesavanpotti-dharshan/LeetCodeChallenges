using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class InMemoryKeyValueStoreTests
{
    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset _now = new(2027, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan by) => _now += by;
    }

    private static TimeSpan Sec(int s) => TimeSpan.FromSeconds(s);

    [Fact]
    public void SetThenGet_ReturnsValue()
    {
        var store = new InMemoryKeyValueStore<string, int>(new ManualTimeProvider());
        store.Set("a", 1);
        Assert.True(store.TryGet("a", out var value));
        Assert.Equal(1, value);
    }

    [Fact]
    public void MissingKey_ReturnsFalse()
    {
        var store = new InMemoryKeyValueStore<string, int>(new ManualTimeProvider());
        Assert.False(store.TryGet("nope", out _));
    }

    [Fact]
    public void EntryWithoutTtl_NeverExpires()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("a", 1);
        clock.Advance(TimeSpan.FromDays(365));
        Assert.True(store.TryGet("a", out _));
    }

    [Fact]
    public void EntryIsGoneExactlyAtItsTtl()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("a", 1, Sec(10));
        clock.Advance(Sec(9));
        Assert.True(store.TryGet("a", out _));
        clock.Advance(Sec(1));                       // exactly 10 s: now >= ExpiresAt
        Assert.False(store.TryGet("a", out _));
    }

    [Fact]
    public void PracticeTrace_OverwriteResetsTtl()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("a", 1, Sec(10));                  // t=0, expires at 10
        clock.Advance(Sec(6));
        store.Set("a", 2, Sec(10));                  // t=6, expires at 16
        clock.Advance(Sec(6));                       // t=12
        Assert.True(store.TryGet("a", out var value));
        Assert.Equal(2, value);
        clock.Advance(Sec(4));                       // t=16
        Assert.False(store.TryGet("a", out _));
    }

    [Fact]
    public void OverwriteWithoutTtl_RemovesTheOldExpiry()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("a", 1, Sec(5));
        store.Set("a", 2);
        clock.Advance(Sec(60));
        Assert.True(store.TryGet("a", out var value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void Remove_ReturnsTrueOnlyForLiveKeys()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("live", 1);
        store.Set("old", 2, Sec(5));
        clock.Advance(Sec(5));

        Assert.True(store.Remove("live"));
        Assert.False(store.Remove("live"));
        Assert.False(store.Remove("old"));           // expired already counts as not found
        Assert.False(store.Remove("never"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NonPositiveTtl_Throws(int seconds)
    {
        var store = new InMemoryKeyValueStore<string, int>(new ManualTimeProvider());
        Assert.Throws<ArgumentOutOfRangeException>(() => store.Set("a", 1, Sec(seconds)));
    }

    [Fact]
    public void Sweep_RemovesOnlyExpiredEntries()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("short", 1, Sec(5));
        store.Set("long", 2, Sec(50));
        store.Set("forever", 3);
        clock.Advance(Sec(10));

        Assert.Equal(3, store.StoredCount);          // expired entry is still stored until read or swept
        Assert.Equal(1, store.RemoveExpired());
        Assert.Equal(2, store.StoredCount);
        Assert.True(store.TryGet("long", out _));
        Assert.True(store.TryGet("forever", out _));
    }

    [Fact]
    public void ReadingAnExpiredKey_CleansItUp()
    {
        var clock = new ManualTimeProvider();
        var store = new InMemoryKeyValueStore<string, int>(clock);
        store.Set("a", 1, Sec(1));
        clock.Advance(Sec(2));
        Assert.False(store.TryGet("a", out _));
        Assert.Equal(0, store.StoredCount);
    }

    [Fact]
    public async Task ConcurrentSetsAndGets_DoNotCorruptTheStore()
    {
        var store = new InMemoryKeyValueStore<int, int>();
        var tasks = Enumerable.Range(0, 8).Select(worker => Task.Run(() =>
        {
            for (int i = 0; i < 5000; i++)
            {
                int key = i % 100;
                store.Set(key, worker, TimeSpan.FromMinutes(1));
                store.TryGet(key, out _);
                if (i % 7 == 0) store.Remove(key);
            }
        })).ToArray();

        await Task.WhenAll(tasks);

        for (int key = 0; key < 100; key++)
        {
            store.Set(key, key);
            Assert.True(store.TryGet(key, out var value));
            Assert.Equal(key, value);
        }
    }
}
