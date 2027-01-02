namespace LeetCode.Solutions.Strings;

/// <summary>
/// 20. Valid Parentheses (Easy) - https://leetcode.com/problems/valid-parentheses/
/// Pattern: stack. The most recent opening bracket is the one a closing bracket must match (last in, first out).
/// A queue would give the OLDEST opening bracket, which is wrong for nested brackets like "{[]}".
/// Opening bracket: push. Closing bracket: the stack must not be empty and the popped top must be its opener.
/// Three ways to be invalid: wrong type ("(]"), closing with nothing open (")"), openings left at the end ("(").
/// So the final check is that the stack is empty; the order check happens inside the loop.
/// An odd length can never pair up, so it returns false at once.
/// Time O(n), space O(n). Assumes the input contains only ( ) { } [ ] as in the problem statement.
/// </summary>
public static class ValidParenthesesSolution
{
    public static bool IsValid(string s)
    {
        if (s.Length % 2 != 0)
        {
            return false;
        }

        var pairs = new Dictionary<char, char> { [')'] = '(', [']'] = '[', ['}'] = '{' };
        var stack = new Stack<char>();

        foreach (char c in s)
        {
            if (pairs.TryGetValue(c, out char opener))
            {
                if (stack.Count == 0 || stack.Pop() != opener)
                {
                    return false;
                }
            }
            else
            {
                stack.Push(c);
            }
        }

        return stack.Count == 0;
    }
}
