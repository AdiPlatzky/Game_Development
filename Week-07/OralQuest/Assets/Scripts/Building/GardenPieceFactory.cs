using UnityEngine;

/// <summary>
/// Builds the garden pieces from simple shapes at runtime, so no art files are needed.
/// Every piece stands on its own origin (the ground), is about one world unit wide and has no
/// colliders, so it never blocks the breeze. The shapes face the camera (front is -z).
/// </summary>
public static class GardenPieceFactory
{
    public const string PathId = "path";
    public const string FenceId = "fence";
    public const string PondId = "pond";
    public const string BenchId = "bench";
    public const string BirdhouseId = "birdhouse";
    public const string GreenhouseId = "greenhouse";
    public const string TomatoesId = "tomatoes";
    public const string LanternId = "lantern";

    private static readonly Color Stone = new Color(0.66f, 0.66f, 0.68f);
    private static readonly Color StoneDark = new Color(0.55f, 0.55f, 0.58f);
    private static readonly Color Wood = new Color(0.78f, 0.58f, 0.36f);
    private static readonly Color WoodDark = new Color(0.52f, 0.36f, 0.2f);
    private static readonly Color Water = new Color(0.35f, 0.65f, 0.92f);
    private static readonly Color WaterLight = new Color(0.65f, 0.85f, 1f);
    private static readonly Color Roof = new Color(0.75f, 0.32f, 0.25f);
    private static readonly Color Dark = new Color(0.12f, 0.1f, 0.1f);
    private static readonly Color Glass = new Color(0.75f, 0.92f, 1f, 0.35f);
    private static readonly Color Frame = new Color(0.95f, 0.95f, 0.93f);
    private static readonly Color Soil = new Color(0.4f, 0.26f, 0.16f);
    private static readonly Color Green = new Color(0.28f, 0.6f, 0.28f);
    private static readonly Color Tomato = new Color(0.9f, 0.2f, 0.18f);
    private static readonly Color Metal = new Color(0.25f, 0.27f, 0.3f);
    private static readonly Color Flame = new Color(1f, 0.85f, 0.4f);

    /// <summary>
    /// Builds the piece with the given id under "parent". Returns null for an unknown id.
    /// "solid" is a plain opaque material, "glass" a transparent one and "glow" one with emission.
    /// The colors come from a property block, so the materials can be shared.
    /// </summary>
    public static Transform Build(string id, Transform parent, Material solid, Material glass, Material glow)
    {
        var root = new GameObject("Piece " + id).transform;
        root.SetParent(parent, false);

        switch (id)
        {
            case PathId: BuildPath(root, solid); break;
            case FenceId: BuildFence(root, solid); break;
            case PondId: BuildPond(root, solid); break;
            case BenchId: BuildBench(root, solid); break;
            case BirdhouseId: BuildBirdhouse(root, solid); break;
            case GreenhouseId: BuildGreenhouse(root, solid, glass); break;
            case TomatoesId: BuildTomatoes(root, solid); break;
            case LanternId: BuildLantern(root, solid, glow); break;
            default:
                Object.Destroy(root.gameObject);
                return null;
        }
        return root;
    }

    private static Transform Shape(PrimitiveType type, Transform parent, Material material, Color color,
        Vector3 position, Vector3 scale, float zRotation = 0f, float xRotation = 0f)
    {
        Transform part = FlowerFactory.Part(type, parent, material, color);
        part.localPosition = position;
        part.localScale = scale;
        part.localRotation = Quaternion.Euler(xRotation, 0f, zRotation);
        return part;
    }

    // Flat stepping stones in a gentle zigzag.
    private static void BuildPath(Transform root, Material solid)
    {
        Shape(PrimitiveType.Sphere, root, solid, Stone, new Vector3(-0.45f, 0.12f, 0f), new Vector3(0.38f, 0.2f, 0.1f), 6f);
        Shape(PrimitiveType.Sphere, root, solid, StoneDark, new Vector3(-0.15f, 0.2f, 0f), new Vector3(0.34f, 0.18f, 0.1f), -8f);
        Shape(PrimitiveType.Sphere, root, solid, Stone, new Vector3(0.18f, 0.1f, 0f), new Vector3(0.4f, 0.2f, 0.1f), 4f);
        Shape(PrimitiveType.Sphere, root, solid, StoneDark, new Vector3(0.48f, 0.22f, 0f), new Vector3(0.32f, 0.18f, 0.1f), -5f);
        Shape(PrimitiveType.Sphere, root, solid, Stone, new Vector3(0f, 0.42f, 0.05f), new Vector3(0.3f, 0.16f, 0.1f), 3f);
    }

    // Four posts joined by two rails.
    private static void BuildFence(Transform root, Material solid)
    {
        const int PostCount = 4;
        const float Spacing = 0.36f;
        float start = -Spacing * (PostCount - 1) / 2f;
        for (int i = 0; i < PostCount; i++)
            Shape(PrimitiveType.Cube, root, solid, Wood, new Vector3(start + i * Spacing, 0.3f, 0f), new Vector3(0.1f, 0.6f, 0.08f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0f, 0.22f, -0.06f), new Vector3(1.1f, 0.07f, 0.05f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0f, 0.45f, -0.06f), new Vector3(1.1f, 0.07f, 0.05f));
    }

    // A flat blue disc tilted toward the camera, with a stone rim.
    private static void BuildPond(Transform root, Material solid)
    {
        const float TiltDegrees = -75f;
        Shape(PrimitiveType.Cylinder, root, solid, Stone, new Vector3(0f, 0.3f, 0.02f), new Vector3(1.2f, 0.03f, 0.95f), 0f, TiltDegrees);
        Shape(PrimitiveType.Cylinder, root, solid, Water, new Vector3(0f, 0.3f, -0.02f), new Vector3(1.05f, 0.03f, 0.8f), 0f, TiltDegrees);
        Shape(PrimitiveType.Cylinder, root, solid, WaterLight, new Vector3(-0.2f, 0.36f, -0.05f), new Vector3(0.35f, 0.03f, 0.18f), 0f, TiltDegrees);
    }

    private static void BuildBench(Transform root, Material solid)
    {
        Shape(PrimitiveType.Cube, root, solid, Wood, new Vector3(0f, 0.32f, 0f), new Vector3(1.05f, 0.1f, 0.3f));
        Shape(PrimitiveType.Cube, root, solid, Wood, new Vector3(0f, 0.6f, 0.12f), new Vector3(1.05f, 0.28f, 0.06f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(-0.42f, 0.14f, 0f), new Vector3(0.08f, 0.28f, 0.26f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0.42f, 0.14f, 0f), new Vector3(0.08f, 0.28f, 0.26f));
    }

    // A small house on a pole with a two-sided roof and a round door.
    private static void BuildBirdhouse(Transform root, Material solid)
    {
        Shape(PrimitiveType.Cylinder, root, solid, WoodDark, new Vector3(0f, 0.3f, 0.02f), new Vector3(0.07f, 0.3f, 0.07f));
        Shape(PrimitiveType.Cube, root, solid, Wood, new Vector3(0f, 0.68f, 0f), new Vector3(0.45f, 0.38f, 0.3f));
        Shape(PrimitiveType.Cube, root, solid, Roof, new Vector3(-0.14f, 0.93f, 0f), new Vector3(0.36f, 0.06f, 0.36f), 30f);
        Shape(PrimitiveType.Cube, root, solid, Roof, new Vector3(0.14f, 0.93f, 0f), new Vector3(0.36f, 0.06f, 0.36f), -30f);
        Shape(PrimitiveType.Sphere, root, solid, Dark, new Vector3(0f, 0.68f, -0.16f), new Vector3(0.14f, 0.14f, 0.04f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0f, 0.55f, -0.2f), new Vector3(0.2f, 0.04f, 0.1f));
    }

    // A white frame around a translucent glass box.
    private static void BuildGreenhouse(Transform root, Material solid, Material glass)
    {
        const float Width = 1.1f;
        const float Height = 0.6f;
        const float Depth = 0.45f;
        const float Bar = 0.05f;
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0f, 0.04f, 0f), new Vector3(Width + 0.06f, 0.08f, Depth + 0.04f));
        Shape(PrimitiveType.Cube, root, glass, Glass, new Vector3(0f, 0.08f + Height / 2f, 0f), new Vector3(Width, Height, Depth));
        Shape(PrimitiveType.Cube, root, glass, Glass, new Vector3(0f, 0.08f + Height + 0.08f, 0f), new Vector3(Width * 0.7f, 0.16f, Depth * 0.8f));
        foreach (float x in new[] { -Width / 2f, 0f, Width / 2f })
            Shape(PrimitiveType.Cube, root, solid, Frame, new Vector3(x, 0.08f + Height / 2f, -Depth / 2f - 0.01f), new Vector3(Bar, Height, Bar));
        Shape(PrimitiveType.Cube, root, solid, Frame, new Vector3(0f, 0.08f + Height, -Depth / 2f - 0.01f), new Vector3(Width + Bar, Bar, Bar));
        Shape(PrimitiveType.Cube, root, solid, Frame, new Vector3(0f, 0.08f + Height / 2f, -Depth / 2f - 0.01f), new Vector3(Width, Bar * 0.7f, Bar));
        // A green plant inside, so the glass looks like it holds something.
        Shape(PrimitiveType.Sphere, root, solid, Green, new Vector3(-0.2f, 0.3f, 0.05f), new Vector3(0.28f, 0.3f, 0.2f));
        Shape(PrimitiveType.Sphere, root, solid, Green, new Vector3(0.22f, 0.28f, 0.05f), new Vector3(0.24f, 0.26f, 0.2f));
    }

    // A brown bed with green plants and red tomatoes.
    private static void BuildTomatoes(Transform root, Material solid)
    {
        Shape(PrimitiveType.Cube, root, solid, Soil, new Vector3(0f, 0.12f, 0f), new Vector3(1.1f, 0.24f, 0.4f));
        Shape(PrimitiveType.Cube, root, solid, WoodDark, new Vector3(0f, 0.2f, -0.2f), new Vector3(1.14f, 0.08f, 0.04f));
        const int PlantCount = 4;
        const float Spacing = 0.27f;
        float start = -Spacing * (PlantCount - 1) / 2f;
        for (int i = 0; i < PlantCount; i++)
        {
            float x = start + i * Spacing;
            Shape(PrimitiveType.Cylinder, root, solid, Green, new Vector3(x, 0.4f, 0f), new Vector3(0.04f, 0.18f, 0.04f));
            Shape(PrimitiveType.Sphere, root, solid, Green, new Vector3(x, 0.62f, 0.02f), new Vector3(0.22f, 0.2f, 0.12f));
            Shape(PrimitiveType.Sphere, root, solid, Tomato, new Vector3(x + 0.04f, 0.5f, -0.1f), Vector3.one * 0.17f);
        }
        Shape(PrimitiveType.Sphere, root, solid, Tomato, new Vector3(-0.1f, 0.64f, -0.1f), Vector3.one * 0.15f);
        Shape(PrimitiveType.Sphere, root, solid, Tomato, new Vector3(0.32f, 0.66f, -0.1f), Vector3.one * 0.15f);
    }

    // A pole with a glowing lantern on top.
    private static void BuildLantern(Transform root, Material solid, Material glow)
    {
        Shape(PrimitiveType.Cylinder, root, solid, Metal, new Vector3(0f, 0.33f, 0f), new Vector3(0.06f, 0.33f, 0.06f));
        Shape(PrimitiveType.Cylinder, root, solid, Metal, new Vector3(0f, 0.04f, 0f), new Vector3(0.22f, 0.04f, 0.22f));
        Shape(PrimitiveType.Sphere, root, glow, Flame, new Vector3(0f, 0.82f, 0f), Vector3.one * 0.3f);
        Shape(PrimitiveType.Cylinder, root, solid, Metal, new Vector3(0f, 1.0f, 0f), new Vector3(0.2f, 0.03f, 0.2f));
    }
}
