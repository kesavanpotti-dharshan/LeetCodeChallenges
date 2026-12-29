namespace LeetCode.Solutions.Graphs;

/// <summary>
/// 200. Number of Islands (Medium) and 695. Max Area of Island (Medium).
/// Pattern: grid flood fill. Scan every cell; on unvisited land, "sink" the whole island so it is not counted again.
/// Time O(rows * cols), each cell is visited a constant number of times.
/// Space: O(rows * cols) worst case for the explicit stack (iterative, so no stack overflow on large grids).
/// Mutates the grid (sinking); copy first if the caller needs it intact.
/// Edge cases: empty grid, all water, all land, single cell, diagonal land cells (not connected).
/// </summary>
public static class IslandsSolution
{
    private static readonly (int Row, int Col)[] Directions = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public static int NumIslands(char[][] grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        int count = 0;
        for (int r = 0; r < grid.Length; r++)
        {
            for (int c = 0; c < grid[r].Length; c++)
            {
                if (grid[r][c] != '1') continue;
                count++;
                Sink(grid, r, c);
            }
        }
        return count;
    }

    public static int MaxAreaOfIsland(int[][] grid)
    {
        ArgumentNullException.ThrowIfNull(grid);
        int best = 0;
        for (int r = 0; r < grid.Length; r++)
        {
            for (int c = 0; c < grid[r].Length; c++)
            {
                if (grid[r][c] != 1) continue;
                best = Math.Max(best, SinkAndCount(grid, r, c));
            }
        }
        return best;
    }

    private static void Sink(char[][] grid, int row, int col)
    {
        var stack = new Stack<(int, int)>();
        grid[row][col] = '0';
        stack.Push((row, col));
        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            foreach (var (dr, dc) in Directions)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= grid.Length || nc < 0 || nc >= grid[nr].Length || grid[nr][nc] != '1') continue;
                grid[nr][nc] = '0';          // mark when pushed, so a cell is never pushed twice
                stack.Push((nr, nc));
            }
        }
    }

    private static int SinkAndCount(int[][] grid, int row, int col)
    {
        int area = 0;
        var stack = new Stack<(int, int)>();
        grid[row][col] = 0;
        stack.Push((row, col));
        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            area++;
            foreach (var (dr, dc) in Directions)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= grid.Length || nc < 0 || nc >= grid[nr].Length || grid[nr][nc] != 1) continue;
                grid[nr][nc] = 0;
                stack.Push((nr, nc));
            }
        }
        return area;
    }
}
