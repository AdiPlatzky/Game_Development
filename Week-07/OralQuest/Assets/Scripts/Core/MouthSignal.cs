/// <summary>One measurement of the mouth, whatever produced it.</summary>
public struct MouthSignal
{
    public bool hasFace;
    public float jawOpen;
    public float pucker;
    public float smile;
    public float jawLeft;
    public float jawRight;
    /// <summary>How much the upper lip covers the lower one, see <see cref="LipCoverOf"/>.</summary>
    public float lipCover;
    /// <summary>How much the lips are rolled in.</summary>
    public float lipRoll;

    /// <summary>
    /// When the upper lip covers the lower one, the lower lip disappears much more than the upper one.
    /// The opposite movement and rolling both lips in give about the same value for both lips, so
    /// they come out near zero.
    /// </summary>
    public static float LipCoverOf(float rollLower, float rollUpper) => System.Math.Max(0f, rollLower - rollUpper);
}
