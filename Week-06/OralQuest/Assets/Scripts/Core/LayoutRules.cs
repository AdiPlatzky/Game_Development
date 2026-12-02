using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Rules a map must follow so that the wind can always reach the next leaf pile.
/// The wind starts below the pile and flies straight up, so an uncleared pile in the
/// same column and below it would block the shot.
/// </summary>
public static class LayoutRules
{
    /// <summary>
    /// True when, for every pile, no pile that is cleared later sits below it in the same column.
    /// "Same column" means the horizontal distance is smaller than minColumnGap.
    /// </summary>
    public static bool WindPathsAreClear(IReadOnlyList<Vector2> piles, float minColumnGap)
    {
        for (int i = 0; i < piles.Count; i++)
        {
            for (int later = i + 1; later < piles.Count; later++)
            {
                bool sameColumn = Mathf.Abs(piles[later].x - piles[i].x) < minColumnGap;
                bool below = piles[later].y < piles[i].y;
                if (sameColumn && below) return false;
            }
        }
        return true;
    }

    /// <summary>True when every pile, and the avatar below it, stays inside the visible area.</summary>
    public static bool InsideBounds(IReadOnlyList<Vector2> piles, float halfWidth, float minY, float maxY,
        float avatarDistanceBelow)
    {
        foreach (Vector2 pile in piles)
        {
            bool horizontal = Mathf.Abs(pile.x) <= halfWidth;
            bool vertical = pile.y - avatarDistanceBelow >= minY && pile.y <= maxY;
            if (!horizontal || !vertical) return false;
        }
        return true;
    }

    /// <summary>True when no two piles are closer than minDistance (they would overlap).</summary>
    public static bool NoOverlap(IReadOnlyList<Vector2> piles, float minDistance)
    {
        for (int i = 0; i < piles.Count; i++)
            for (int j = i + 1; j < piles.Count; j++)
                if (Vector2.Distance(piles[i], piles[j]) < minDistance) return false;
        return true;
    }
}
