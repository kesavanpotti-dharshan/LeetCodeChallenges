namespace LeetCode.Solutions.LinkedLists;

public class ListNode
{
    public int val;
    public ListNode? next;

    public ListNode(int val = 0, ListNode? next = null)
    {
        this.val = val;
        this.next = next;
    }

    public static ListNode? FromArray(params int[] values)
    {
        var dummy = new ListNode();
        var tail = dummy;
        foreach (int v in values)
        {
            tail.next = new ListNode(v);
            tail = tail.next;
        }

        return dummy.next;
    }

    public static int[] ToArray(ListNode? head)
    {
        var values = new List<int>();
        for (var node = head; node != null; node = node.next)
        {
            values.Add(node.val);
        }

        return values.ToArray();
    }
}
