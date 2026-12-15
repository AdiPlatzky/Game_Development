using UnityEngine;

/// <summary>
/// The gardener figure: walks to a point in a given time, and works with the tool of the step while asked
/// to. Here is only when and where; <see cref="YardGardenerPoses"/> says how the body moves and
/// <see cref="YardGardenerBody"/> draws it.
/// </summary>
public sealed class YardGardener
{
    private const float Size = 1.35f;
    private const float StepsPerSecond = 1.6f;
    private const float BlendPerSecond = 4f;

    private readonly Transform root;
    private readonly YardGardenerBody body;
    private Vector3 from, to;
    private float duration, elapsed;
    private GardeningStage? tool;
    private bool sitting;
    private float facing = 1f;
    private float workLeft, workAmount, workTime, walkTime, breathTime;

    private const float ReachPerSecond = 2.5f;
    private float reach = 0.6f, wantedReach = 0.6f;
    private bool hasBread = true;

    /// <summary>While feeding: how far the hand reaches to the beak, and whether it holds bread.</summary>
    public void Offer(float howFar, bool bread)
    {
        wantedReach = howFar;
        hasBread = bread;
    }

    public bool IsWalking => elapsed < duration;
    public bool IsPlaced { get; private set; }
    public Vector3 Position { get; private set; }
    /// <summary>How much of the current walk is behind, from 0 to 1.</summary>
    public float Progress => duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

    public YardGardener(Transform parent, float depth, YardShapes shapes, YardPalette palette)
    {
        root = new GameObject("Gardener").transform;
        root.SetParent(parent, false);
        root.localPosition = new Vector3(0f, 0f, depth);
        root.localScale = new Vector3(Size, Size, 1f);
        body = new YardGardenerBody(root, shapes, palette);
        Pose();
    }

    public void SetVisible(bool visible) => root.gameObject.SetActive(visible);

    public void Place(Vector3 point)
    {
        IsPlaced = true;
        from = to = point;
        duration = elapsed = 0f;
        Apply(point);
    }

    public void WalkTo(Vector3 point, float seconds)
    {
        from = Position;
        to = point;
        duration = seconds;
        elapsed = 0f;
        workLeft = workAmount = 0f;
        if (seconds <= 0f) Place(point);
        else Face(point.x - from.x);
    }

    /// <summary>Turns toward a side: negative is left, positive is right, zero keeps the side.</summary>
    public void Face(float side)
    {
        if (Mathf.Approximately(side, 0f)) return;
        facing = Mathf.Sign(side);
        root.localScale = new Vector3(Size * facing, Size, 1f);
    }

    /// <summary>Keeps working for at least this long.</summary>
    public void Work(float seconds) => workLeft = Mathf.Max(workLeft, seconds);

    public void Dress(GardeningStage? newTool, bool sit)
    {
        if (tool != newTool) workTime = 0f;
        tool = newTool;
        sitting = sit;
        body.Hold(tool);
    }

    public void Tick(float deltaSeconds)
    {
        breathTime += deltaSeconds;
        workLeft = Mathf.Max(0f, workLeft - deltaSeconds);
        workAmount = Mathf.MoveTowards(workAmount, workLeft > 0f ? 1f : 0f, BlendPerSecond * deltaSeconds);
        if (workAmount > 0f) workTime += deltaSeconds;
        reach = Mathf.MoveTowards(reach, wantedReach, ReachPerSecond * deltaSeconds);
        if (IsWalking)
        {
            elapsed += deltaSeconds;
            walkTime += deltaSeconds;
            float t = Mathf.Clamp01(elapsed / duration);
            Apply(Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t)));
        }
        Pose();
    }

    private void Pose()
    {
        GardenerPose pose;
        if (IsWalking) pose = YardGardenerPoses.Walk(tool, walkTime * StepsPerSecond);
        else if (sitting) pose = YardGardenerPoses.Sit(breathTime);
        else if (tool == GardeningStage.FeedDuck) pose = YardGardenerPoses.Feed(reach, hasBread, breathTime);
        else
        {
            pose = YardGardenerPoses.Ready(tool, breathTime);
            if (workAmount > 0f)
                pose = GardenerPose.Lerp(pose, YardGardenerPoses.Work(tool, workTime), workAmount);
        }
        body.Apply(pose);
    }

    private void Apply(Vector3 point)
    {
        Position = point;
        root.localPosition = new Vector3(point.x, point.y, root.localPosition.z);
    }
}
