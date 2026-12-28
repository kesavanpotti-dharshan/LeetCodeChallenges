namespace LeetCode.Solutions.Design;

/// <summary>
/// Per-key ordered executor with a global concurrency cap, retries and backpressure.
/// Requirements: tasks with the same key run one at a time in submission order; different keys run in
///   parallel; at most N tasks run at once overall.
/// Design: a dictionary of per-key state. Each key keeps the TAIL task of its chain; a new task awaits the
///   previous tail, so same-key work is ordered and different keys are independent.
///   Global cap: one SemaphoreSlim(N), acquired only when it is this task's turn (waiting tasks hold no slot).
///   Failure: a predecessor's failure is ignored by the next task and reaches only its own caller.
///   Retries: inside the key's turn (ordering holds); the slot is released during backoff (exponential + jitter).
///   Backpressure: Pending counter per key (queued + running); above the limit, Submit rejects fast.
///   Cleanup: when Pending reaches 0 the key is removed, so memory does not grow with the number of keys.
///   Cancellation: the token goes to the semaphore wait and to the work. A cancelled task still waits its turn
///   (so it cannot let a later task overtake a running predecessor) and then exits without running its work.
///   Shutdown: DisposeAsync rejects new work, then awaits every tail (each tail finishes after its whole chain).
/// Thread safety: one short lock around bookkeeping; user work never runs inside it (Task.Yield).
/// Complexity: Submit is O(1); space O(active keys + pending tasks).
/// Trade-offs: chaining is the smallest design; for bounded waiting (not rejecting) use a bounded Channel per key.
/// Edge cases: failing predecessor, cancellation while queued, retry of an earlier task, key reuse after cleanup,
///   Submit after dispose.
/// </summary>
public sealed record RetryPolicy(int MaxAttempts, TimeSpan BaseDelay, Func<Exception, bool>? ShouldRetry = null);

public sealed class KeyedExecutor : IAsyncDisposable
{
    private sealed class KeyState
    {
        public Task Tail = Task.CompletedTask;
        public int Pending;   // queued + running
    }

    private readonly SemaphoreSlim _gate;
    private readonly int _maxPendingPerKey;
    private readonly object _lock = new();
    private readonly Dictionary<string, KeyState> _keys = new();
    private bool _disposed;

    public KeyedExecutor(int maxConcurrency, int maxPendingPerKey = 1000)
    {
        if (maxConcurrency <= 0) throw new ArgumentOutOfRangeException(nameof(maxConcurrency));
        if (maxPendingPerKey <= 0) throw new ArgumentOutOfRangeException(nameof(maxPendingPerKey));

        _gate = new SemaphoreSlim(maxConcurrency);
        _maxPendingPerKey = maxPendingPerKey;
    }

    public Task<T> SubmitAsync<T>(string key, Func<CancellationToken, Task<T>> work,
                                  RetryPolicy? policy = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(work);
        policy ??= new RetryPolicy(1, TimeSpan.Zero);

        Task<T> current;
        KeyState state;
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (!_keys.TryGetValue(key, out state!))
            {
                state = new KeyState();
                _keys[key] = state;
            }

            if (state.Pending >= _maxPendingPerKey)
            {
                throw new InvalidOperationException($"Queue for key '{key}' is full.");
            }

            state.Pending++;
            current = RunAfterAsync(state.Tail, work, policy, ct);
            state.Tail = current;
        }

        _ = current.ContinueWith(_ => OnFinished(key, state), TaskScheduler.Default);
        return current;
    }

    public Task SubmitAsync(string key, Func<CancellationToken, Task> work,
                            RetryPolicy? policy = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(work);

        return SubmitAsync<bool>(key, async token =>
        {
            await work(token).ConfigureAwait(false);
            return true;
        }, policy, ct);
    }

    private async Task<T> RunAfterAsync<T>(Task previous, Func<CancellationToken, Task<T>> work,
                                           RetryPolicy policy, CancellationToken ct)
    {
        await Task.Yield();   // never run user code inside the caller's lock

        try { await previous.ConfigureAwait(false); }
        catch { /* the predecessor's failure belongs to its own caller */ }

        for (int attempt = 1; ; attempt++)
        {
            await _gate.WaitAsync(ct).ConfigureAwait(false);   // throws if cancelled; no slot taken
            try
            {
                ct.ThrowIfCancellationRequested();
                return await work(ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (attempt < policy.MaxAttempts && IsRetryable(ex, policy, ct))
            {
                // fall through: finally releases the slot, then we back off
            }
            finally
            {
                _gate.Release();
            }

            await Task.Delay(Backoff(policy.BaseDelay, attempt), ct).ConfigureAwait(false);
        }
    }

    private void OnFinished(string key, KeyState state)
    {
        lock (_lock)
        {
            if (--state.Pending == 0)
            {
                _keys.Remove(key);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        Task[] pending;
        lock (_lock)
        {
            if (_disposed) return;
            _disposed = true;
            pending = _keys.Values.Select(s => s.Tail).ToArray();
        }

        try { await Task.WhenAll(pending).ConfigureAwait(false); }
        catch { /* each caller observes its own failure */ }

        _gate.Dispose();
    }

    private static bool IsRetryable(Exception ex, RetryPolicy policy, CancellationToken ct) =>
        !ct.IsCancellationRequested
        && ex is not OperationCanceledException
        && (policy.ShouldRetry?.Invoke(ex) ?? true);

    private static TimeSpan Backoff(TimeSpan baseDelay, int attempt)
    {
        double cap = baseDelay.TotalMilliseconds * Math.Pow(2, attempt - 1);
        double jittered = cap * (0.5 + Random.Shared.NextDouble() / 2);
        return TimeSpan.FromMilliseconds(Math.Min(jittered, 30_000));
    }
}
