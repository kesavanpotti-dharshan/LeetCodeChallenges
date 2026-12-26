namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 49. Group Anagrams (Medium) - https://leetcode.com/problems/group-anagrams/
/// Pattern: hashing with a canonical key.
/// Brute force: compare every pair of words, O(n^2 * k).
/// Idea: anagrams share a canonical key, so group words in a Dictionary&lt;key, List&lt;word&gt;&gt;.
///   Sorted key: sort the characters of each word. Time O(n * k log k), works for any characters.
///   Count key: 26 letter counts joined with '#'. Time O(n * k), lowercase a-z only.
/// Space O(n * k) for both.
/// Edge cases: empty string, single word, identical words, no anagrams, empty input array.
/// </summary>
public static class GroupAnagramsSolution
{
    public static IList<IList<string>> GroupAnagramsSorted(string[] strs)
    {
        ArgumentNullException.ThrowIfNull(strs);

        var groups = new Dictionary<string, IList<string>>();

        foreach (string word in strs)
        {
            char[] chars = word.ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);

            if (!groups.TryGetValue(key, out var list))
            {
                list = new List<string>();
                groups[key] = list;
            }
            list.Add(word);
        }

        return groups.Values.ToList();
    }

    public static IList<IList<string>> GroupAnagramsCounted(string[] strs)
    {
        ArgumentNullException.ThrowIfNull(strs);

        var groups = new Dictionary<string, IList<string>>();

        foreach (string word in strs)
        {
            var counts = new int[26];
            foreach (char c in word)
            {
                counts[c - 'a']++;
            }
            string key = string.Join('#', counts);

            if (!groups.TryGetValue(key, out var list))
            {
                list = new List<string>();
                groups[key] = list;
            }
            list.Add(word);
        }

        return groups.Values.ToList();
    }
}
