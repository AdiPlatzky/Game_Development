using UnityEngine;

/// <summary>
/// A few small falling bits (water, earth, leaves) that show while the step is moving forward.
/// </summary>
public sealed class YardActionEffect
{
    private const int Bits = 9;
    private const float ShowSeconds = 0.9f;
    private const float FallUnits = 0.9f;
    private const float FallsPerSecond = 1.2f;
    private const float Spacing = 0.13f;

    private readonly YardPainter[] bits = new YardPainter[Bits];
    private readonly Transform root;
    private float timeLeft;
    private float phase;
    private YardColor color;
    private bool drawn;

    public YardActionEffect(Transform parent, float depth, YardShapes shapes, YardPalette palette)
    {
        root = new GameObject("Action effect").transform;
        root.SetParent(parent, false);
        root.localPosition = new Vector3(0f, 0f, depth);
        for (int i = 0; i < Bits; i++) bits[i] = new YardPainter(root, "Bit " + i, 0f, Vector2.zero, shapes, palette);
        root.gameObject.SetActive(false);
    }

    public void Play(GardeningStage stage, Vector3 point)
    {
        YardColor wanted = ColorOf(stage);
        if (!drawn || wanted != color)
        {
            drawn = true;
            color = wanted;
            foreach (YardPainter bit in bits)
            {
                bit.Clear();
                bit.Ellipse(0f, 0f, 4f, 5.5f, color);
            }
        }
        root.localPosition = new Vector3(point.x, point.y, root.localPosition.z);
        root.gameObject.SetActive(true);
        timeLeft = ShowSeconds;
    }

    public void Stop()
    {
        timeLeft = 0f;
        root.gameObject.SetActive(false);
    }

    public void Tick(float deltaSeconds)
    {
        if (timeLeft <= 0f) return;
        timeLeft -= deltaSeconds;
        if (timeLeft <= 0f)
        {
            Stop();
            return;
        }
        phase += deltaSeconds * FallsPerSecond;
        for (int i = 0; i < Bits; i++)
        {
            float fall = Mathf.Repeat(phase + i * 0.37f, 1f);
            bits[i].Root.localPosition = new Vector3((i - Bits / 2) * Spacing, -fall * FallUnits, -i * 0.001f);
        }
    }

    private static YardColor ColorOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Water: return YardColor.Drip;
            case GardeningStage.Grow: return YardColor.FlowerCenter;
            case GardeningStage.Prune: return YardColor.LeafMid;
            case GardeningStage.Sweep: return YardColor.AutumnOrange;
            case GardeningStage.TreeRight: return YardColor.FlowerPink;
            case GardeningStage.TreeLeft: return YardColor.FlowerPink;
            case GardeningStage.Whistle: return YardColor.FlowerPurple;
            default: return YardColor.SoilTurned;
        }
    }
}
