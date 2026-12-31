namespace LeetCode.Solutions.Design;

/// <summary>
/// 362. Design Hit Counter (Medium) - https://leetcode.com/problems/design-hit-counter/
/// Count hits in the last 300 seconds. A hit that is 300 seconds old or more is outside the window.
/// QueueHitCounter: queue of timestamps; on GetHits drop every expired hit from the front (a while loop, not one item).
///   Hit O(1), GetHits O(1) amortized, memory grows with the number of hits.
/// BucketHitCounter: circular array of 300 per-second buckets (timestamp + count). A bucket whose stored second is
///   not the current one is stale and is reused. Hit O(1), GetHits O(300), fixed memory regardless of hit volume.
/// Edge cases: no hits, many hits in one second, a gap over 300 seconds, a query exactly 300 seconds after a hit.
/// Timestamps are assumed non-decreasing and not thread-safe.
/// </summary>
public class QueueHitCounter
{
    private const int WindowSeconds = 300;
    private readonly Queue<int> _hits = new();

    public void Hit(int timestamp) => _hits.Enqueue(timestamp);

    public int GetHits(int timestamp)
    {
        while (_hits.Count > 0 && timestamp - _hits.Peek() >= WindowSeconds)
            _hits.Dequeue();

        return _hits.Count;
    }
}

public class BucketHitCounter
{
    private const int WindowSeconds = 300;
    private readonly int[] _times = new int[WindowSeconds];
    private readonly int[] _counts = new int[WindowSeconds];

    public void Hit(int timestamp)
    {
        int slot = timestamp % WindowSeconds;
        if (_times[slot] != timestamp)                   // slot holds an old second, so reuse it
        {
            _times[slot] = timestamp;
            _counts[slot] = 1;
        }
        else
        {
            _counts[slot]++;
        }
    }

    public int GetHits(int timestamp)
    {
        int total = 0;
        for (int i = 0; i < WindowSeconds; i++)
        {
            if (timestamp - _times[i] < WindowSeconds) total += _counts[i];
        }
        return total;
    }
}
