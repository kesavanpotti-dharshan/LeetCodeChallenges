namespace LeetCode.Solutions.Design;

/// <summary>
/// Token bucket rate limiter per key (LLD). Each key has a bucket holding up to `capacity` tokens; a request costs one.
/// Tokens refill at `refillPerSecond`, but never past capacity.
/// Lazy refill: no background thread. On each request compute
///   tokens = min(capacity, tokens + elapsedSeconds * refillPerSecond); lastRefill = now
/// as if the bucket had been filling the whole time. Then allow only if tokens >= 1.
/// Tokens are a double: a 0.5 token from a rejected call is kept, so the next call can use it.
/// lastRefill is updated on EVERY call, rejects included, so elapsed time is never counted twice.
/// A new key starts full (an initial burst of `capacity` is allowed). Elapsed time is clamped at 0 if the clock moves backwards.
/// Versus the sliding window limiter: a token bucket allows a burst up to capacity and then settles to the refill rate,
/// using O(1) memory per key (two numbers). The sliding window is strict (never more than N in any window) but stores up to N timestamps.
/// One lock guards all buckets. Follow-ups: retry-after = (1 - tokens) / rate, a cost per request, evicting idle buckets,
/// and an atomic script in a shared store when many servers enforce the same limit.
/// </summary>
public sealed class TokenBucketRateLimiter
{
    private sealed class Bucket
    {
        public double Tokens;
        public DateTimeOffset LastRefill;
    }

    private readonly Dictionary<string, Bucket> _buckets = new();
    private readonly object _gate = new();
    private readonly int _capacity;
    private readonly double _refillPerSecond;
    private readonly TimeProvider _time;

    public TokenBucketRateLimiter(int capacity, double refillPerSecond, TimeProvider? time = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(refillPerSecond);

        _capacity = capacity;
        _refillPerSecond = refillPerSecond;
        _time = time ?? TimeProvider.System;
    }

    public bool TryAcquire(string key)
    {
        lock (_gate)
        {
            var now = _time.GetUtcNow();

            if (!_buckets.TryGetValue(key, out var bucket))
            {
                bucket = new Bucket { Tokens = _capacity, LastRefill = now };
                _buckets[key] = bucket;
            }
            else
            {
                double elapsed = Math.Max(0, (now - bucket.LastRefill).TotalSeconds);
                bucket.Tokens = Math.Min(_capacity, bucket.Tokens + elapsed * _refillPerSecond);
                bucket.LastRefill = now;
            }

            if (bucket.Tokens < 1)
            {
                return false;
            }

            bucket.Tokens -= 1;
            return true;
        }
    }
}
