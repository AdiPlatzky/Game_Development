using System;
using System.Threading.Tasks;

/// <summary>
/// Binary search over an integer parameter. The predicate must be true for small values and
/// false for large ones (monotone), for example "mean visit length is below the limit".
/// </summary>
public static class ParameterSearch
{
    /// <summary>The largest value in [low, high] that passes, or low - 1 when none passes.</summary>
    public static int LargestPassing(int low, int high, Func<int, bool> passes)
    {
        int best = low - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            if (passes(middle))
            {
                best = middle;
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }
        return best;
    }

    /// <summary>The same search for a predicate that has to run on the Unity main thread over several frames.</summary>
    public static async Task<int> LargestPassingAsync(int low, int high, Func<int, Task<bool>> passes)
    {
        int best = low - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            if (await passes(middle))
            {
                best = middle;
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }
        return best;
    }
}
