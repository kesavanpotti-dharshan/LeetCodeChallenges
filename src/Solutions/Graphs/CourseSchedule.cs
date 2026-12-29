namespace LeetCode.Solutions.Graphs;

/// <summary>
/// 207. Course Schedule and 210. Course Schedule II (Medium).
/// Pattern: topological sort with Kahn's algorithm (BFS using in-degrees).
/// Edge [course, prerequisite] becomes prerequisite -> course; indegree[course]++.
/// Start from courses with no prerequisites; taking one lowers the in-degree of its dependents.
/// A cycle means some courses never reach in-degree 0, so fewer than numCourses are taken.
/// Time O(V + E), space O(V + E). Many valid orders can exist; FindOrder returns one.
/// Edge cases: no prerequisites, self-loop [0,0], two-course cycle, disconnected graph, numCourses == 1.
/// </summary>
public static class CourseScheduleSolution
{
    public static bool CanFinish(int numCourses, int[][] prerequisites) =>
        FindOrder(numCourses, prerequisites).Length == numCourses;

    public static int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        ArgumentNullException.ThrowIfNull(prerequisites);

        var graph = new List<int>[numCourses];
        for (int i = 0; i < numCourses; i++) graph[i] = new List<int>();
        var indegree = new int[numCourses];

        foreach (var pair in prerequisites)
        {
            int course = pair[0], prerequisite = pair[1];
            graph[prerequisite].Add(course);
            indegree[course]++;
        }

        var queue = new Queue<int>();
        for (int i = 0; i < numCourses; i++)
        {
            if (indegree[i] == 0) queue.Enqueue(i);
        }

        var order = new List<int>(numCourses);
        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            order.Add(current);                  // record each course once, when it is taken

            foreach (int next in graph[current])
            {
                if (--indegree[next] == 0) queue.Enqueue(next);
            }
        }

        return order.Count == numCourses ? order.ToArray() : Array.Empty<int>();
    }
}
