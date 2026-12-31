namespace LeetCode.Solutions.Design;

/// <summary>
/// 359. Logger Rate Limiter (Easy) - https://leetcode.com/problems/logger-rate-limiter/
/// Pattern: a rate limiter with limit 1 per message, so one number per message replaces a queue.
/// Store, per message, the next timestamp at which it may print (timestamp + 10). Update only when printing;
/// a rejected call changes nothing. The boundary is allowed: at exactly +10 seconds the message prints again.
/// Time O(1) per call. Space O(distinct messages); in production evict entries whose time has passed.
/// Not thread-safe as written (add a lock or ConcurrentDictionary).
/// </summary>
public class Logger
{
    private const int WindowSeconds = 10;
    private readonly Dictionary<string, int> _nextAllowed = new();

    public bool ShouldPrintMessage(int timestamp, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (_nextAllowed.TryGetValue(message, out int next) && timestamp < next)
            return false;

        _nextAllowed[message] = timestamp + WindowSeconds;
        return true;
    }
}
