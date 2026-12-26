using System.Text;

namespace LeetCode.Solutions.Strings;

/// <summary>
/// 1768. Merge Strings Alternately (Easy)
/// https://leetcode.com/problems/merge-strings-alternately/
/// Pattern: two pointers.
/// Approach: walk both strings with one index, append from each while it has characters left.
/// Time O(n + m), space O(n + m). Uses StringBuilder with capacity to avoid reallocations.
/// Edge cases: empty word, very different lengths.
/// </summary>
public static class MergeStringsAlternatelySolution
{
    public static string MergeAlternately(string word1, string word2)
    {
        ArgumentNullException.ThrowIfNull(word1);
        ArgumentNullException.ThrowIfNull(word2);

        var builder = new StringBuilder(word1.Length + word2.Length);

        for (int i = 0; i < word1.Length || i < word2.Length; i++)
        {
            if (i < word1.Length) builder.Append(word1[i]);
            if (i < word2.Length) builder.Append(word2[i]);
        }

        return builder.ToString();
    }
}
