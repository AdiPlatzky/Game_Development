using UnityEngine;

/// <summary>
/// The parts of the gardener, each drawn once and then only moved: torso, head, two arms and two legs that
/// bend at the elbow and the knee, and the tool in the hands.
/// </summary>
public sealed class YardGardenerBody
{
    private const float UpperArm = 15f, Forearm = 14f, Thigh = 14f, Shin = 14f;
    private const float ShoulderHeight = 27f, ShoulderWidth = 12f, HipWidth = 6f, NeckHeight = 31f, LeanOfHead = 0.5f;
    private const float ShearsOpenDegrees = 22f;
    // Small steps toward the camera, so that nearer parts cover farther ones.
    private const float Layer = -0.03f;

    private readonly YardPainter shadow, torso, head, tool, blade;
    private readonly Limb backArm, frontArm, backLeg, frontLeg;
    private GardeningStage? held;
    private bool drawn;

    public YardGardenerBody(Transform root, YardShapes shapes, YardPalette palette)
    {
        YardPainter Part(string name, int layer) =>
            new YardPainter(root, name, layer * Layer, Vector2.zero, shapes, palette);
        Limb Make(string name, int layer, float upper, float lower, YardColor upperColor, YardColor lowerColor,
            float width, YardColor endColor, bool foot)
        {
            var limb = new Limb(Part(name + " upper", layer), Part(name + " lower", layer + 1), upper, lower);
            limb.First.Line(0f, 0f, upper, 0f, width, upperColor);
            limb.First.Circle(upper, 0f, width / 2f, upperColor);
            limb.Second.Line(0f, 0f, lower, 0f, width - 1f, lowerColor);
            if (foot) limb.Second.Ellipse(lower, 0f, 3.5f, 6f, endColor);
            else limb.Second.Circle(lower, 0f, 4.2f, endColor);
            return limb;
        }

        shadow = Part("Shadow", 0);
        shadow.Ellipse(0f, -3f, 24f, 6f, YardColor.LawnDark);
        backArm = Make("Back arm", 1, UpperArm, Forearm, YardColor.Shirt, YardColor.Skin, 8f, YardColor.Skin, false);
        backLeg = Make("Back leg", 3, Thigh, Shin, YardColor.Pants, YardColor.Pants, 10f, YardColor.WoodDark, true);
        frontLeg = Make("Front leg", 5, Thigh, Shin, YardColor.Pants, YardColor.Pants, 10f, YardColor.WoodDark, true);

        torso = Part("Torso", 7);
        torso.Box(-14f, -32f, 28f, 36f, YardColor.Shirt);
        torso.Box(-12f, -20f, 24f, 24f, YardColor.Overalls);
        torso.Line(-9f, -30f, -7f, -18f, 4f, YardColor.Overalls);
        torso.Line(9f, -30f, 7f, -18f, 4f, YardColor.Overalls);

        // The head is drawn from the neck up, looking a little forward.
        head = Part("Head", 8);
        head.Circle(2f, -14f, 16f, YardColor.Skin);
        head.Circle(-2f, -14f, 2.2f, YardColor.Black);
        head.Circle(10f, -14f, 2.2f, YardColor.Black);
        head.Ellipse(5f, -6f, 6f, 2.2f, YardColor.Red);
        head.Ellipse(2f, -25f, 27f, 7f, YardColor.Hat);
        head.Polygon(YardColor.HatLight, -13f, -26f, -8f, -41f, 12f, -41f, 17f, -26f);
        head.Box(-13f, -31f, 30f, 5f, YardColor.Red);

        tool = Part("Tool", 9);
        blade = Part("Tool second half", 10);
        frontArm = Make("Front arm", 11, UpperArm, Forearm, YardColor.Shirt, YardColor.Skin, 8f, YardColor.Skin, false);
    }

    /// <summary>Takes the tool of a step, or nothing.</summary>
    public void Hold(GardeningStage? stage)
    {
        if (drawn && held == stage) return;
        drawn = true;
        held = stage;
        tool.Clear();
        blade.Clear();
        if (stage.HasValue) YardToolArt.Draw(tool, blade, stage.Value);
    }

    public void Apply(GardenerPose pose)
    {
        Vector2 hips = pose.hips;
        Vector2 Upper(float x, float y) => hips + Turn(new Vector2(x, y), pose.lean);

        Place(torso.Root, hips, pose.lean);
        Place(head.Root, Upper(0f, NeckHeight), pose.lean * LeanOfHead);

        frontArm.Reach(Upper(ShoulderWidth, ShoulderHeight), pose.frontHand, 1f, false);
        backArm.Reach(Upper(-ShoulderWidth, ShoulderHeight), pose.backHand, -1f, false);
        frontLeg.Reach(hips + new Vector2(HipWidth, 0f), pose.frontFoot, 1f, true);
        backLeg.Reach(hips + new Vector2(-HipWidth, 0f), pose.backFoot, 1f, true);

        // The bread leaves the hand when the duck takes it.
        tool.Root.gameObject.SetActive(held != GardeningStage.FeedDuck || pose.open > 0.5f);
        float open = held == GardeningStage.Prune ? pose.open * ShearsOpenDegrees : 0f;
        Place(tool.Root, pose.tool, pose.toolAngle + open);
        Place(blade.Root, pose.tool, pose.toolAngle - open);
    }

    private static Vector2 Turn(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    private static void Place(Transform part, Vector2 pixel, float degrees)
    {
        part.localPosition = new Vector3(pixel.x * YardPainter.Unit, pixel.y * YardPainter.Unit, part.localPosition.z);
        part.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    /// <summary>Two bones that reach for a point.</summary>
    private readonly struct Limb
    {
        private const float Slack = 0.1f;

        public readonly YardPainter First, Second;
        private readonly float upper, lower;

        public Limb(YardPainter first, YardPainter second, float upper, float lower)
        {
            First = first;
            Second = second;
            this.upper = upper;
            this.lower = lower;
        }

        /// <param name="side">The side an elbow or a knee bends to when both ways are possible.</param>
        /// <param name="knee">Knees bend forward; elbows bend down and outward.</param>
        public void Reach(Vector2 root, Vector2 target, float side, bool knee)
        {
            Vector2 toward = target - root;
            float distance = Mathf.Clamp(toward.magnitude, Mathf.Abs(upper - lower) + Slack, upper + lower - Slack);
            float aim = Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg;
            float bend = Mathf.Acos(Mathf.Clamp(
                (upper * upper + distance * distance - lower * lower) / (2f * upper * distance), -1f, 1f)) * Mathf.Rad2Deg;

            Vector2 one = root + Turn(new Vector2(upper, 0f), aim + bend);
            Vector2 other = root + Turn(new Vector2(upper, 0f), aim - bend);
            float Score(Vector2 joint) => knee ? joint.x : side * joint.x - joint.y;
            Vector2 middle = Score(one) >= Score(other) ? one : other;

            Vector2 end = middle + (target - middle).normalized * lower;
            Place(First.Root, root, Angle(middle - root));
            Place(Second.Root, middle, Angle(end - middle));
        }

        private static float Angle(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
    }
}
