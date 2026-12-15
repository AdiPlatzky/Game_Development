using System;

/// <summary>The exercise "smile, then pucker the lips" as a two-stage state machine.</summary>
public class AlternationSequence
{
    /// <summary>What the sequence is waiting for.</summary>
    public enum Stage { WaitSmile, WaitPucker }

    private readonly AlternationThresholds thresholds;

    public Stage Current { get; private set; } = Stage.WaitSmile;

    public AlternationSequence(AlternationThresholds thresholds)
    {
        this.thresholds = thresholds ?? throw new ArgumentNullException(nameof(thresholds));
    }

    /// <summary>Feeds one measurement. Returns true when a smile followed by a pucker has just ended.</summary>
    public bool Feed(bool hasFace, float smile, float pucker, float jawOpen)
    {
        if (!hasFace)
        {
            Current = Stage.WaitSmile;
            return false;
        }

        bool isSmiling = smile >= thresholds.smileThreshold && pucker <= thresholds.smilePuckerMax;
        bool isPuckered = pucker >= thresholds.puckerThreshold
                          && smile <= thresholds.puckerSmileMax
                          && jawOpen <= thresholds.puckerJawMax;

        if (Current == Stage.WaitSmile && isSmiling)
        {
            Current = Stage.WaitPucker;
        }
        else if (Current == Stage.WaitPucker && isPuckered)
        {
            Current = Stage.WaitSmile;
            return true;
        }
        return false;
    }

    public void Reset() => Current = Stage.WaitSmile;
}
