namespace LeetCode.Solutions.Design;

/// <summary>
/// Rate limiter (LLD): allow at most `limit` requests per user in any sliding window of length `window`.
/// Related LeetCode: 359 Logger Rate Limiter, 362 Design Hit Counter.
/// Approach (sliding window log): keep a queue of accepted-request timestamps per user.
///   1. Drop timestamps from the front that are at least `window` old.
///   2. If `limit` timestamps remain, reject (a rejected request is NOT recorded).
///   3. Otherwise record now and allow.
/// The check and the add happen under one lock so two simultaneous requests cannot both take the last slot.
/// Time: O(1) amortized per call (each timestamp is removed once). Space: O(limit) per active user.
/// Known limits: one global lock (use a lock per user or ConcurrentDictionary to scale), idle users keep an
/// empty queue (add cleanup), single process only (use Redis for many servers). Token bucket is the lower-memory alternative.
/// Edge cases: limit 1, request exactly `window` after the oldest (allowed), many users, null user id.
/// </summary>
public sealed class SlidingWindowRateLimiter
{
    private readonly int _limit;
    private readonly TimeSpan _window;
    private readonly TimeProvider _time;
    private readonly Dictionary<string, Queue<DateTimeOffset>> _requests = new();
    private readonly object _lock = new();

    public SlidingWindowRateLimiter(int limit, TimeSpan window, TimeProvider? time = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(limit, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(window, TimeSpan.Zero);
        _limit = limit;
        _window = window;
        _time = time ?? TimeProvider.System;
    }

    public bool TryAcquire(string userId)
    {
        ArgumentNullException.ThrowIfNull(userId);
        DateTimeOffset now = _time.GetUtcNow();

        lock (_lock)
        {
            if (!_requests.TryGetValue(userId, out var queue))
            {
                queue = new Queue<DateTimeOffset>();
                _requests[userId] = queue;
            }

            while (queue.Count > 0 && now - queue.Peek() >= _window)
                queue.Dequeue();                       // forget requests outside the window

            if (queue.Count >= _limit) return false;

            queue.Enqueue(now);
            return true;
        }
    }
}
