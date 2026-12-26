namespace LeetCode.Solutions.Arrays;

/// <summary>
/// 605. Can Place Flowers (Easy) - https://leetcode.com/problems/can-place-flowers/
/// Pattern: greedy scan.
/// Approach: plant at the first spot whose neighbours are empty, then skip the next spot.
/// Time O(n), space O(1). Does not mutate the input.
/// Edge cases: n == 0, single plot, bed edges, already full bed, all empty bed.
/// </summary>
public static class CanPlaceFlowersSolution
{
    public static bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        ArgumentNullException.ThrowIfNull(flowerbed);

        for (int i = 0; i < flowerbed.Length && n > 0; i++)
        {
            bool isEmpty = flowerbed[i] == 0;
            bool leftEmpty = i == 0 || flowerbed[i - 1] == 0;
            bool rightEmpty = i == flowerbed.Length - 1 || flowerbed[i + 1] == 0;

            if (isEmpty && leftEmpty && rightEmpty)
            {
                n--;
                i++; // the next plot cannot hold a flower
            }
        }

        return n <= 0;
    }
}
