namespace LeetCode.Solutions.Graphs;

/// <summary>
/// 1462. Course Schedule IV (Medium) - https://leetcode.com/problems/course-schedule-iv/
/// Pattern: reachability. Edge direction differs from 207: [a, b] means a first, then b, so the edge is a -> b.
/// "Is u a prerequisite of v" is "can I walk forward from u to v". Run one BFS per course to fill reach[start][target],
/// then answer every query with a table lookup.
/// Time O(n * (n + E)) to build, O(1) per query. Space O(n^2) for the table plus the graph.
/// Alternative: Floyd-Warshall transitive closure, O(n^3), k must be the outer loop.
/// Edge cases: no prerequisites, u == v (false in a DAG), duplicate queries, long chain, several paths to one course.
/// </summary>
public static class CourseScheduleIVSolution
{
    public static IList<bool> CheckIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries)
    {
        ArgumentNullException.ThrowIfNull(prerequisites);
        ArgumentNullException.ThrowIfNull(queries);

        var graph = new List<int>[numCourses];
        for (int i = 0; i < numCourses; i++) graph[i] = new List<int>();

        foreach (var pair in prerequisites)
            graph[pair[0]].Add(pair[1]);                 // a must come before b: edge a -> b

        var reach = new bool[numCourses][];
        for (int start = 0; start < numCourses; start++)
        {
            reach[start] = new bool[numCourses];
            var queue = new Queue<int>();
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                foreach (int next in graph[current])
                {
                    if (reach[start][next]) continue;    // already found, do not walk it twice
                    reach[start][next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        var answers = new List<bool>(queries.Length);
        foreach (var q in queries)
            answers.Add(reach[q[0]][q[1]]);

        return answers;
    }
}
