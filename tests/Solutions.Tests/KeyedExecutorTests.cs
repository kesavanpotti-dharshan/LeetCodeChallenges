using System.Collections.Concurrent;
using LeetCode.Solutions.Design;

namespace Solutions.Tests;

public class KeyedExecutorTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static void InterlockedMax(ref int target, int value)
    {
        int current;
        while (value > (current = Volatile.Read(ref target)))
        {
            if (Interlocked.CompareExchange(ref target, value, current) == current) break;
        }
    }

    private static TaskCompletionSource NewGate() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    // 1. Same key: strictly one at a time, in submission order.
    [Fact]
    public async Task SameKey_RunsSequentiallyInSubmissionOrder()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 4);
        var finished = new ConcurrentQueue<int>();
        int running = 0, maxRunning = 0;

        var tasks = Enumerable.Range(0, 20).Select(i =>
            executor.SubmitAsync("a", async _ =>
            {
                InterlockedMax(ref maxRunning, Interlocked.Increment(ref running));
                await Task.Delay(Random.Shared.Next(1, 15));
                finished.Enqueue(i);
                Interlocked.Decrement(ref running);
                return i;
            })).ToArray();

        await Task.WhenAll(tasks).WaitAsync(Timeout);

        Assert.Equal(Enumerable.Range(0, 20), finished);
        Assert.Equal(1, maxRunning);
    }

    // 2. Different keys: both tasks run at the same moment.
    [Fact]
    public async Task DifferentKeys_RunInParallel()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);
        var release = NewGate();
        var startedA = NewGate();
        var startedB = NewGate();

        var a = executor.SubmitAsync("a", async _ => { startedA.SetResult(); await release.Task; return 1; });
        var b = executor.SubmitAsync("b", async _ => { startedB.SetResult(); await release.Task; return 2; });

        await Task.WhenAll(startedA.Task, startedB.Task).WaitAsync(TimeSpan.FromSeconds(5));
        release.SetResult();

        Assert.Equal(new[] { 1, 2 }, await Task.WhenAll(a, b).WaitAsync(TimeSpan.FromSeconds(5)));
    }

    // 3. The global cap is never exceeded.
    [Fact]
    public async Task NeverExceedsMaxConcurrency()
    {
        const int limit = 3;
        await using var executor = new KeyedExecutor(limit);
        int inFlight = 0, maxSeen = 0;

        var tasks = Enumerable.Range(0, 30).Select(i =>
            executor.SubmitAsync($"key-{i}", async _ =>
            {
                InterlockedMax(ref maxSeen, Interlocked.Increment(ref inFlight));
                await Task.Delay(20);
                Interlocked.Decrement(ref inFlight);
                return i;
            })).ToArray();

        await Task.WhenAll(tasks).WaitAsync(Timeout);

        Assert.InRange(maxSeen, 1, limit);
    }

    // 4. A failure reaches its own caller and does not block the next task for that key.
    [Fact]
    public async Task FailedTask_DoesNotBlockNextTaskForSameKey()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);

        var first = executor.SubmitAsync<int>("a", _ => throw new InvalidOperationException("boom"));
        var second = executor.SubmitAsync("a", _ => Task.FromResult(42));

        await Assert.ThrowsAsync<InvalidOperationException>(() => first);
        Assert.Equal(42, await second.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    // 5. Retries: fails twice, succeeds on the third attempt.
    [Fact]
    public async Task Retry_SucceedsOnThirdAttempt()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);
        int attempts = 0;
        var policy = new RetryPolicy(MaxAttempts: 3, BaseDelay: TimeSpan.FromMilliseconds(1));

        var result = await executor.SubmitAsync("a", _ =>
        {
            if (Interlocked.Increment(ref attempts) < 3) throw new InvalidOperationException("transient");
            return Task.FromResult(7);
        }, policy).WaitAsync(Timeout);

        Assert.Equal(7, result);
        Assert.Equal(3, attempts);
    }

    // 6. Non-retryable errors are thrown after one attempt.
    [Fact]
    public async Task Retry_NonRetryableExceptionIsNotRetried()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);
        int attempts = 0;
        var policy = new RetryPolicy(5, TimeSpan.FromMilliseconds(1), ex => ex is not ArgumentException);

        var task = executor.SubmitAsync<int>("a", _ =>
        {
            Interlocked.Increment(ref attempts);
            throw new ArgumentException("permanent");
        }, policy);

        await Assert.ThrowsAsync<ArgumentException>(() => task);
        Assert.Equal(1, attempts);
    }

    // 7. While one task backs off, its slot is free: another key runs (concurrency 1).
    [Fact]
    public async Task Retry_ReleasesSlotDuringBackoff()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 1);
        var firstAttemptDone = NewGate();
        int attempts = 0;
        var policy = new RetryPolicy(2, TimeSpan.FromMilliseconds(400));   // backoff is at least 200 ms

        var a = executor.SubmitAsync("a", _ =>
        {
            if (Interlocked.Increment(ref attempts) == 1)
            {
                firstAttemptDone.SetResult();
                throw new InvalidOperationException("transient");
            }
            return Task.FromResult(1);
        }, policy);

        await firstAttemptDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var b = executor.SubmitAsync("b", _ => Task.FromResult(2));

        Assert.Equal(2, await b.WaitAsync(TimeSpan.FromSeconds(5)));
        Assert.False(a.IsCompleted);                 // a is still backing off
        Assert.Equal(1, await a.WaitAsync(Timeout));
    }

    // 8. A retrying task keeps its turn: the next task for the same key waits for it.
    [Fact]
    public async Task Retry_PreservesSameKeyOrder()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);
        var events = new ConcurrentQueue<string>();
        int attempts = 0;
        var policy = new RetryPolicy(2, TimeSpan.FromMilliseconds(5));

        var first = executor.SubmitAsync("a", _ =>
        {
            events.Enqueue($"first-attempt-{Interlocked.Increment(ref attempts)}");
            if (attempts == 1) throw new InvalidOperationException("transient");
            return Task.FromResult(1);
        }, policy);

        var second = executor.SubmitAsync("a", _ =>
        {
            events.Enqueue("second");
            return Task.FromResult(2);
        });

        await Task.WhenAll(first, second).WaitAsync(Timeout);

        Assert.Equal(new[] { "first-attempt-1", "first-attempt-2", "second" }, events);
    }

    // 9. Backpressure: the third submit for a full key is rejected.
    [Fact]
    public async Task Backpressure_RejectsWhenKeyQueueIsFull()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2, maxPendingPerKey: 2);
        var release = NewGate();

        var first = executor.SubmitAsync("a", async _ => { await release.Task; return 1; });
        var second = executor.SubmitAsync("a", _ => Task.FromResult(2));

        Assert.Throws<InvalidOperationException>(() => { _ = executor.SubmitAsync("a", _ => Task.FromResult(3)); });

        // A different key is not affected.
        Assert.Equal(9, await executor.SubmitAsync("b", _ => Task.FromResult(9)).WaitAsync(TimeSpan.FromSeconds(5)));

        release.SetResult();
        await Task.WhenAll(first, second).WaitAsync(Timeout);
    }

    // 10. A task cancelled while queued never runs its work.
    [Fact]
    public async Task Cancellation_QueuedTaskNeverRuns()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2);
        var release = NewGate();
        bool ran = false;
        using var cts = new CancellationTokenSource();

        var blocker = executor.SubmitAsync("a", async _ => { await release.Task; return 1; });
        var queued = executor.SubmitAsync("a", _ => { ran = true; return Task.FromResult(2); }, ct: cts.Token);

        cts.Cancel();
        release.SetResult();

        await blocker.WaitAsync(Timeout);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => queued);
        Assert.False(ran);
    }

    // 11. Dispose waits for queued work to finish.
    [Fact]
    public async Task Dispose_DrainsQueuedWork()
    {
        var executor = new KeyedExecutor(maxConcurrency: 2);
        var task = executor.SubmitAsync("a", async _ => { await Task.Delay(50); return 5; });

        await executor.DisposeAsync();

        Assert.True(task.IsCompletedSuccessfully);
        Assert.Equal(5, task.Result);
    }

    // 12. Submitting after dispose is rejected.
    [Fact]
    public async Task Dispose_RejectsNewSubmissions()
    {
        var executor = new KeyedExecutor(maxConcurrency: 2);
        await executor.DisposeAsync();

        Assert.Throws<ObjectDisposedException>(() => { _ = executor.SubmitAsync("a", _ => Task.FromResult(1)); });
    }

    // 13. A key can be reused after its queue drains (cleanup does not break later submits).
    [Fact]
    public async Task KeyCanBeReusedAfterItDrains()
    {
        await using var executor = new KeyedExecutor(maxConcurrency: 2, maxPendingPerKey: 1);

        Assert.Equal(1, await executor.SubmitAsync("a", _ => Task.FromResult(1)).WaitAsync(Timeout));
        await Task.Delay(50);   // let the cleanup continuation run
        Assert.Equal(2, await executor.SubmitAsync("a", _ => Task.FromResult(2)).WaitAsync(Timeout));
    }
}
