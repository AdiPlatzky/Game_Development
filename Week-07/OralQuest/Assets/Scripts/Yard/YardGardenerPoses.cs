using UnityEngine;

/// <summary>
/// Where the gardener's joints and tool are at one moment. Points are in the pixels of the figure, from
/// between the feet, with x forward and y up. Angles are in degrees, counterclockwise.
/// </summary>
public struct GardenerPose
{
    public Vector2 hips, frontFoot, backFoot, frontHand, backHand, tool;
    public float lean, toolAngle, open;

    public static GardenerPose Lerp(GardenerPose a, GardenerPose b, float t) => new GardenerPose
    {
        hips = Vector2.Lerp(a.hips, b.hips, t),
        frontFoot = Vector2.Lerp(a.frontFoot, b.frontFoot, t),
        backFoot = Vector2.Lerp(a.backFoot, b.backFoot, t),
        frontHand = Vector2.Lerp(a.frontHand, b.frontHand, t),
        backHand = Vector2.Lerp(a.backHand, b.backHand, t),
        tool = Vector2.Lerp(a.tool, b.tool, t),
        lean = Mathf.Lerp(a.lean, b.lean, t),
        toolAngle = Mathf.LerpAngle(a.toolAngle, b.toolAngle, t),
        open = Mathf.Lerp(a.open, b.open, t),
    };
}

/// <summary>The movements of a working person, one for every tool. All numbers are figure pixels and seconds.</summary>
public static class YardGardenerPoses
{
    /// <summary>Almost the length of a leg, so that a standing gardener stands straight.</summary>
    private const float HipHeight = 27.7f;
    private const float StrideLength = 6f, StepHeight = 7f, ArmSwing = 9f, WalkBob = 1.5f;
    private const float BreathsPerSecond = 0.35f;
    /// <summary>How far up the handle the second hand holds a long tool.</summary>
    private const float SecondGrip = 13f;

    private const float HoeSeconds = 1.5f, HoleSeconds = 1.4f, SowSeconds = 1.3f, PourSeconds = 2.2f,
        SnipSeconds = 0.7f, SweepSeconds = 1.3f, ClapSeconds = 0.8f, PlaceSeconds = 1.8f;

    public static GardenerPose Ready(GardeningStage? tool, float time)
    {
        float breath = Mathf.Sin(time * BreathsPerSecond * Mathf.PI * 2f);
        var pose = new GardenerPose
        {
            hips = new Vector2(0f, HipHeight + breath * 0.5f),
            frontFoot = new Vector2(8f, 0f),
            backFoot = new Vector2(-8f, 0f),
            frontHand = new Vector2(21f, 30f + breath),
            backHand = new Vector2(-20f, 29f + breath),
        };
        switch (tool)
        {
            case GardeningStage.Soil: return Long(pose, new Vector2(19f, 29f), -52f);
            case GardeningStage.Holes:
            case GardeningStage.Firm: return One(pose, new Vector2(20f, 32f), -80f);
            case GardeningStage.TreeRight:
            case GardeningStage.TreeLeft: return One(pose, new Vector2(20f, 34f), 0f);
            case GardeningStage.FeedDuck: return Feed(0.6f, true, time);
            case GardeningStage.Sow:
                pose.backHand = new Vector2(-8f, 30f);
                pose.tool = pose.backHand;
                return pose;
            case GardeningStage.Water: return One(pose, new Vector2(20f, 32f), 0f);
            case GardeningStage.Prune: return One(pose, new Vector2(20f, 34f), 30f);
            case GardeningStage.Sweep: return Long(pose, new Vector2(17f, 29f), -64f);
            case GardeningStage.Design:
                pose.frontHand = new Vector2(24f, 34f);
                pose.backHand = new Vector2(6f, 34f);
                pose.tool = new Vector2(16f, 30f);
                return pose;
            default: return pose;
        }
    }

    public static GardenerPose Walk(GardeningStage? tool, float steps)
    {
        // Nobody walks on their knees: the bread is carried like any small thing.
        bool carriesBread = tool == GardeningStage.FeedDuck;
        GardenerPose pose = Ready(carriesBread ? null : tool, 0f);
        if (carriesBread)
        {
            pose.tool = pose.frontHand;
            pose.open = 1f;
        }
        float phase = steps * Mathf.PI * 2f;
        float swing = Mathf.Sin(phase), lift = Mathf.Cos(phase);
        pose.hips.y = HipHeight - WalkBob + Mathf.Abs(lift) * WalkBob;
        pose.frontFoot = new Vector2(5f + swing * StrideLength, Mathf.Max(0f, lift) * StepHeight);
        pose.backFoot = new Vector2(-5f - swing * StrideLength, Mathf.Max(0f, -lift) * StepHeight);
        // Arms swing against the legs; the tool travels with the front hand.
        Vector2 swung = new Vector2(-swing * ArmSwing, Mathf.Abs(swing) * 2f);
        pose.frontHand += swung * 0.5f;
        pose.tool += swung * 0.5f;
        if (tool != GardeningStage.Design) pose.backHand = new Vector2(-17f + swing * ArmSwing, 30f);
        return pose;
    }

    /// <summary>
    /// Kneeling at the water and holding out bread. <paramref name="reach"/> 0 is the hand drawn back,
    /// 1 is the bread at the beak. <see cref="GardenerPose.open"/> says whether there is bread in the hand.
    /// </summary>
    public static GardenerPose Feed(float reach, bool bread, float time)
    {
        float breath = Mathf.Sin(time * BreathsPerSecond * Mathf.PI * 2f);
        var pose = new GardenerPose
        {
            hips = new Vector2(0f, 16f + breath * 0.3f),
            frontFoot = new Vector2(14f, 0f),
            backFoot = new Vector2(-14f, 0f),
            frontHand = Vector2.Lerp(new Vector2(16f, 24f), new Vector2(44f, 28f), reach),
            backHand = new Vector2(-2f, 16f),
            lean = Mathf.Lerp(-6f, -22f, reach),
            open = bread ? 1f : 0f,
        };
        pose.tool = pose.frontHand;
        return pose;
    }

    public static GardenerPose Sit(float time)
    {
        float breath = Mathf.Sin(time * BreathsPerSecond * Mathf.PI * 2f);
        return new GardenerPose
        {
            hips = new Vector2(0f, 16f),
            frontFoot = new Vector2(17f, 0f),
            backFoot = new Vector2(3f, 0f),
            frontHand = new Vector2(12f, 20f + breath),
            backHand = new Vector2(-6f, 20f + breath),
        };
    }

    public static GardenerPose Work(GardeningStage? tool, float time)
    {
        GardenerPose pose = Ready(tool, time);
        switch (tool)
        {
            case GardeningStage.Soil:
            {
                // Raise the hoe slowly, bring it down fast, pull the earth back.
                float u = Mathf.Repeat(time / HoeSeconds, 1f);
                float up = u < 0.55f ? Mathf.SmoothStep(0f, 1f, u / 0.55f) : u < 0.72f ? 1f - (u - 0.55f) / 0.17f : 0f;
                float pull = u < 0.72f ? 0f : Mathf.Sin((u - 0.72f) / 0.28f * Mathf.PI);
                pose.lean = Mathf.Lerp(-20f, 6f, up);
                pose.hips.y = HipHeight - (1f - up) * 3f;
                return Long(pose, Vector2.Lerp(new Vector2(21f, 24f), new Vector2(10f, 56f), up) - new Vector2(pull * 6f, 0f),
                    Mathf.Lerp(-48f, 105f, up));
            }
            case GardeningStage.Firm:
            case GardeningStage.Holes:
            {
                // Bend the knees, press the dibber into the ground, come up.
                float press = Wave(time, HoleSeconds);
                pose.hips.y = HipHeight - press * 9f;
                pose.lean = -press * 28f;
                return One(pose, Vector2.Lerp(new Vector2(19f, 38f), new Vector2(25f, 15f), press), -82f);
            }
            case GardeningStage.Sow:
            {
                // The front hand takes seeds from the bag and throws them forward in an arc.
                float u = Mathf.Repeat(time / SowSeconds, 1f);
                float thrown = u < 0.4f ? 0f : Mathf.Sin(Mathf.Clamp01((u - 0.4f) / 0.6f) * Mathf.PI * 0.5f);
                pose.frontHand = u < 0.4f
                    ? Vector2.Lerp(new Vector2(27f, 40f), pose.backHand + new Vector2(5f, 4f), u / 0.4f)
                    : Vector2.Lerp(pose.backHand + new Vector2(5f, 4f), new Vector2(29f, 42f), thrown);
                pose.lean = -6f - thrown * 8f;
                return pose;
            }
            case GardeningStage.Water:
            {
                // Tip the can and move it along the row and back.
                float pour = Wave(time, PourSeconds);
                pose.lean = -10f - pour * 5f;
                return One(pose, new Vector2(20f + pour * 7f, 33f), -18f - pour * 14f);
            }
            case GardeningStage.TreeRight:
            case GardeningStage.TreeLeft:
            {
                // Wind the rope around the branch, both hands up.
                float turn = time * Mathf.PI / SnipSeconds;
                var circle = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 5f;
                pose.backHand = new Vector2(10f, 62f);
                pose.lean = 4f;
                return One(pose, new Vector2(21f, 60f) + circle, 0f);
            }
            case GardeningStage.Whistle:
            {
                // A hand by the mouth, the other waves to the bird.
                float wave = Wave(time, ClapSeconds);
                pose.backHand = new Vector2(8f, 58f);
                pose.frontHand = new Vector2(22f + wave * 5f, 66f + wave * 4f);
                return pose;
            }
            case GardeningStage.Prune:
            {
                // Reach up to the branch and snip; the other hand holds it.
                float snip = Wave(time, SnipSeconds);
                float reach = Mathf.Sin(time * Mathf.PI * 2f / (SnipSeconds * 4f));
                pose.open = 1f - snip;
                pose.backHand = new Vector2(6f, 66f + reach * 2f);
                pose.lean = 4f;
                pose.frontFoot.x = 11f;
                return One(pose, new Vector2(22f, 58f + reach * 5f), 38f);
            }
            case GardeningStage.Sweep:
            {
                // Long strokes from side to side, with the weight moving from foot to foot.
                float stroke = Mathf.Sin(time * Mathf.PI * 2f / SweepSeconds);
                pose.lean = -14f - stroke * 5f;
                pose.hips.x = stroke * 4f;
                return Long(pose, new Vector2(15f + stroke * 8f, 28f), -60f + stroke * 24f);
            }
            case GardeningStage.Design:
            {
                // Bend down, set the pot, straighten up.
                float down = Wave(time, PlaceSeconds);
                pose.hips.y = HipHeight - down * 9f;
                pose.lean = -down * 32f;
                Vector2 held = Vector2.Lerp(new Vector2(16f, 32f), new Vector2(27f, 8f), down);
                pose.tool = held;
                pose.frontHand = held + new Vector2(8f, 6f);
                pose.backHand = held + new Vector2(-8f, 6f);
                return pose;
            }
            default:
            {
                // The plants are growing: clap.
                float apart = Wave(time, ClapSeconds);
                pose.frontHand = new Vector2(5f + apart * 14f, 44f);
                pose.backHand = new Vector2(-3f - apart * 14f, 44f);
                pose.hips.y = HipHeight + (1f - apart) * 2f;
                return pose;
            }
        }
    }

    /// <summary>0 to 1 and back, smoothly, once in the given time.</summary>
    private static float Wave(float time, float seconds) => 0.5f - 0.5f * Mathf.Cos(time * Mathf.PI * 2f / seconds);

    private static GardenerPose One(GardenerPose pose, Vector2 grip, float angle)
    {
        pose.frontHand = pose.tool = grip;
        pose.toolAngle = angle;
        return pose;
    }

    private static GardenerPose Long(GardenerPose pose, Vector2 grip, float angle)
    {
        pose = One(pose, grip, angle);
        float radians = angle * Mathf.Deg2Rad;
        pose.backHand = grip - new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * SecondGrip;
        return pose;
    }
}
