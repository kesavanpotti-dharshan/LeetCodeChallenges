namespace LeetCode.Solutions.Strings;

/// <summary>
/// 3. Longest Substring Without Repeating Characters (Medium)
/// https://leetcode.com/problems/longest-substring-without-repeating-characters/
/// Pattern: sliding window with a last-seen index map.
/// Brute force: check every substring, O(n^3) (O(n^2) with a set per start).
/// Approach: move right one step at a time. If s[right] was seen inside the current window,
/// move left to just past that occurrence. Track the best window length.
/// The index >= left check ignores occurrences that are already outside the window ("abba" gives 2).
/// Time O(n), space O(min(n, alphabet size)).
/// Edge cases: empty string, single character, all identical, repeat outside the window.
/// </summary>
public static class LongestSubstringWithoutRepeatingSolution
{
    public static int LengthOfLongestSubstring(string s)
    {
        ArgumentNullException.ThrowIfNull(s);

        var lastSeen = new Dictionary<char, int>();
        int best = 0, left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            if (lastSeen.TryGetValue(s[right], out int index) && index >= left)
            {
                left = index + 1;
            }

            lastSeen[s[right]] = right;
            best = Math.Max(best, right - left + 1);
        }

        return best;
    }
}
