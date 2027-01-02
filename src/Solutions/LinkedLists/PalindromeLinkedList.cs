namespace LeetCode.Solutions.LinkedLists;

/// <summary>
/// 234. Palindrome Linked List (Easy) - https://leetcode.com/problems/palindrome-linked-list/
/// Simple version: copy the values into a list and compare from both ends. O(n) time, O(n) space.
/// O(1) space version (below):
///  1. Find the middle with slow and fast pointers: slow moves 1 step, fast moves 2, so when fast reaches the end slow is
///     at the middle. (Two pointers at the same speed would never meet in a normal list.)
///  2. Reverse the list from the middle onward, so the second half can be read "backwards".
///  3. Walk from the head and from the reversed half together; any mismatch means false. Stop when the reversed half ends.
///     For odd lengths slow lands on the middle node; comparing it with itself is harmless.
///  4. Reverse the second half again to leave the caller's list as it was found.
/// Time O(n), space O(1). Edge cases: empty list, one node, two nodes, odd and even lengths.
/// </summary>
public static class PalindromeLinkedListSolution
{
    public static bool IsPalindrome(ListNode? head)
    {
        if (head?.next == null)
        {
            return true;
        }

        ListNode? slow = head;
        ListNode? fast = head;
        while (fast != null && fast.next != null)
        {
            slow = slow!.next;
            fast = fast.next.next;
        }

        var reversedHead = Reverse(slow);
        bool result = true;

        for (ListNode? a = head, b = reversedHead; b != null; a = a!.next, b = b.next)
        {
            if (a!.val != b.val)
            {
                result = false;
                break;
            }
        }

        Reverse(reversedHead);
        return result;
    }

    public static bool IsPalindromeWithList(ListNode? head)
    {
        var values = new List<int>();
        for (var node = head; node != null; node = node.next)
        {
            values.Add(node.val);
        }

        for (int i = 0, j = values.Count - 1; i < j; i++, j--)
        {
            if (values[i] != values[j])
            {
                return false;
            }
        }

        return true;
    }

    private static ListNode? Reverse(ListNode? head)
    {
        ListNode? prev = null;
        while (head != null)
        {
            var next = head.next;
            head.next = prev;
            prev = head;
            head = next;
        }

        return prev;
    }
}
