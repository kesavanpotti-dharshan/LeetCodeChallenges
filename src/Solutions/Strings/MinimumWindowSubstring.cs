namespace LeetCode.Solutions.Strings;

/// <summary>
/// 76. Minimum Window Substring (Hard) - https://leetcode.com/problems/minimum-window-substring/
/// Pattern: variable-size sliding window with need/window counts.
/// Brute force: test every substring, O(n^2 * m) or worse.
/// Approach: expand right until the window covers t, then shrink left while it still covers t,
/// recording the smallest window. 'formed' counts distinct characters whose window count meets
/// the needed count, so validity is checked in O(1): formed == required.
/// Time O(|s| + |t|), space O(|t|).
/// Edge cases: t longer than s, not enough duplicates ("a", "aa"), empty strings, whole string needed.
/// </summary>
public static class MinimumWindowSubstringSolution
{
    public static string MinWindow(string s, string t)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(t);

        if (s.Length == 0 || t.Length == 0 || t.Length > s.Length)
        {
            return string.Empty;
        }

        var need = new Dictionary<char, int>();
        foreach (char c in t)
        {
            need[c] = need.GetValueOrDefault(c) + 1;
        }

        var window = new Dictionary<char, int>();
        int required = need.Count, formed = 0;
        int left = 0, bestLength = int.MaxValue, bestStart = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];
            if (need.ContainsKey(c))
            {
                window[c] = window.GetValueOrDefault(c) + 1;
                if (window[c] == need[c]) formed++;
            }

            while (formed == required)
            {
                if (right - left + 1 < bestLength)
                {
                    bestLength = right - left + 1;
                    bestStart = left;
                }

                char leaving = s[left];
                if (need.ContainsKey(leaving))
                {
                    window[leaving]--;
                    if (window[leaving] < need[leaving]) formed--;
                }
                left++;
            }
        }

        return bestLength == int.MaxValue ? string.Empty : s.Substring(bestStart, bestLength);
    }
}
