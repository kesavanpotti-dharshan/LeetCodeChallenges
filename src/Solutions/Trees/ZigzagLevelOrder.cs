namespace LeetCode.Solutions.Trees;

/// <summary>
/// 103. Binary Tree Zigzag Level Order Traversal (Medium) - https://leetcode.com/problems/binary-tree-zigzag-level-order-traversal/
/// Pattern: BFS by level. Snapshot queue.Count at the start of each round to know where the level ends.
/// Always enqueue left then right; only the placement into the level array flips (front or back) each level.
/// Time O(n), space O(w) where w is the widest level.
/// Edge cases: null root, single node, left-only or right-only chain, unbalanced tree.
/// </summary>
public static class ZigzagLevelOrderSolution
{
    public static IList<IList<int>> ZigzagLevelOrder(TreeNode? root)
    {
        var result = new List<IList<int>>();
        if (root == null) return result;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        bool leftToRight = true;

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            var level = new int[levelSize];

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                level[leftToRight ? i : levelSize - 1 - i] = node.val;
                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            result.Add(level);
            leftToRight = !leftToRight;
        }

        return result;
    }
}
