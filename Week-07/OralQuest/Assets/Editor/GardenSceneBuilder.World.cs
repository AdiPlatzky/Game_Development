using UnityEngine;

/// <summary>The 3D objects of the garden: sky, hills, fence, soil, characters and decorations.</summary>
public static partial class GardenSceneBuilder
{
    // The play area is z = -0.2. Everything else is behind it (larger z) so it never blocks the breeze.
    private const float SoilZ = 0.1f;

    internal static void BuildBackdrop(Transform parent)
    {
        Make("Star", new Color(1f, 0.97f, 0.8f), 0f, new Color(1f, 0.97f, 0.8f) * 1.5f);
        Make("Moon", new Color(0.96f, 0.95f, 0.85f), 0f, new Color(0.9f, 0.9f, 0.75f) * 0.8f);

        Transform sky = Group(parent, "Sky", Vector3.zero);
        GameObject halo = Prim(PrimitiveType.Sphere, sky, "SunHalo", new Vector3(-2.0f, 3.1f, 13f), Vector3.one * 2.3f, "SunHalo");
        GameObject sun = Prim(PrimitiveType.Sphere, sky, "Sun", new Vector3(-2.0f, 3.1f, 12.5f), Vector3.one * 1.25f, "Sun");
        GameObject moon = Prim(PrimitiveType.Sphere, sky, "Moon", new Vector3(-1.9f, 3.5f, 12f), Vector3.one * 0.9f, "Moon");
        Transform stars = Group(sky, "Stars", Vector3.zero);
        Vector2[] starSpots =
        {
            new Vector2(-2.6f, 3.9f), new Vector2(-0.9f, 4.2f), new Vector2(0.6f, 3.6f), new Vector2(1.9f, 4.3f),
            new Vector2(2.7f, 3.5f), new Vector2(-2.9f, 2.9f), new Vector2(-0.2f, 2.9f), new Vector2(1.2f, 3.1f),
            new Vector2(-1.6f, 4.5f), new Vector2(0.0f, 4.7f), new Vector2(2.4f, 4.8f), new Vector2(-2.9f, 4.6f),
        };
        for (int i = 0; i < starSpots.Length; i++)
            Prim(PrimitiveType.Sphere, stars, "Star " + i, new Vector3(starSpots[i].x, starSpots[i].y, 12f),
                Vector3.one * (i % 3 == 0 ? 0.16f : 0.1f), "Star");
        stars.gameObject.SetActive(false);
        moon.SetActive(false);

        var bodies = sky.gameObject.AddComponent<SkyBodies>();
        Set(bodies, "sun", sun.transform);
        Set(bodies, "halo", halo.transform);
        Set(bodies, "moon", moon.transform);
        Set(bodies, "stars", stars.gameObject);
        Cloud(sky, "Cloud 1", new Vector3(2.4f, 4.3f, 11f), 1f, 0f);
        Cloud(sky, "Cloud 2", new Vector3(-5.2f, 2.8f, 11f), 0.8f, 1.7f);
        Cloud(sky, "Cloud 3", new Vector3(5.6f, 2.6f, 11f), 0.9f, 3.1f);

        Transform hills = Group(parent, "Hills", Vector3.zero);
        Prim(PrimitiveType.Sphere, hills, "Hill far left", new Vector3(-4f, -2.6f, 9f), new Vector3(11f, 9f, 2f), "HillFar");
        Prim(PrimitiveType.Sphere, hills, "Hill far right", new Vector3(5f, -3.2f, 9f), new Vector3(12f, 10f, 2f), "HillFar");
        Prim(PrimitiveType.Sphere, hills, "Hill mid", new Vector3(0.5f, -2.8f, 7f), new Vector3(13f, 8f, 2f), "HillMid");

        Prim(PrimitiveType.Cube, parent, "Lawn", new Vector3(0f, -2.6f, 1.6f), new Vector3(34f, 7.2f, 0.1f), "Lawn");
        Prim(PrimitiveType.Cube, parent, "Lawn shade", new Vector3(0f, -5.4f, 1.5f), new Vector3(34f, 3f, 0.1f), "LawnDark");

        Transform fence = Group(parent, "Fence", new Vector3(0f, 1.5f, 2.2f));
        for (int i = -9; i <= 9; i++)
        {
            Prim(PrimitiveType.Cube, fence, "Plank " + i, new Vector3(i * 0.62f, 0f, 0f), new Vector3(0.42f, 1.1f, 0.12f), "Wood");
            Prim(PrimitiveType.Sphere, fence, "Cap " + i, new Vector3(i * 0.62f, 0.6f, 0f), new Vector3(0.42f, 0.3f, 0.12f), "Wood");
        }
        Prim(PrimitiveType.Cube, fence, "Rail top", new Vector3(0f, 0.25f, 0.1f), new Vector3(12f, 0.12f, 0.1f), "WoodDark");
        Prim(PrimitiveType.Cube, fence, "Rail low", new Vector3(0f, -0.25f, 0.1f), new Vector3(12f, 0.12f, 0.1f), "WoodDark");
    }

    /// <summary>Trees on both sides. They only show in wide (landscape) windows, where the sides are free.</summary>
    internal static void BuildTrees(Transform parent)
    {
        Transform trees = Group(parent, "Trees", Vector3.zero);
        Tree(trees, "Tree left", new Vector3(-6f, 0.3f, 4f), 1.2f);
        Tree(trees, "Tree right", new Vector3(6.3f, 0.6f, 4f), 1.35f);
        Tree(trees, "Small tree left", new Vector3(-9f, 0.1f, 5f), 0.9f);
        Tree(trees, "Small tree right", new Vector3(9f, 0.2f, 5f), 1f);
        Bush(trees, "Side bush left", new Vector3(-5.2f, -2.4f, 1.2f), 1.2f);
        Bush(trees, "Side bush right", new Vector3(5.1f, -2.8f, 1.2f), 1.1f);
    }

    private static void Tree(Transform parent, string name, Vector3 position, float size)
    {
        Transform tree = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, tree, "Trunk", new Vector3(0f, 1f * size, 0f), new Vector3(0.45f, 1.2f, 0.45f) * size, "WoodDark");
        Prim(PrimitiveType.Sphere, tree, "Crown", new Vector3(0f, 3.1f * size, 0f), new Vector3(2.6f, 2.4f, 1.6f) * size, "Plant");
        Prim(PrimitiveType.Sphere, tree, "Crown left", new Vector3(-0.9f * size, 2.5f * size, -0.1f), new Vector3(1.7f, 1.5f, 1.2f) * size, "LawnDark");
        Prim(PrimitiveType.Sphere, tree, "Crown right", new Vector3(0.95f * size, 2.6f * size, -0.1f), new Vector3(1.7f, 1.5f, 1.2f) * size, "Lawn");
        Prim(PrimitiveType.Sphere, tree, "Fruit 1", new Vector3(-0.4f * size, 2.9f * size, -0.9f * size), Vector3.one * 0.2f, "Red");
        Prim(PrimitiveType.Sphere, tree, "Fruit 2", new Vector3(0.7f * size, 3.3f * size, -0.9f * size), Vector3.one * 0.2f, "Red");
    }

    private static void Cloud(Transform parent, string name, Vector3 position, float size, float phase)
    {
        Transform cloud = Group(parent, name, position);
        Prim(PrimitiveType.Sphere, cloud, "Puff A", new Vector3(0f, 0f, 0f), new Vector3(1.8f, 1.1f, 0.6f) * size, "Cloud");
        Prim(PrimitiveType.Sphere, cloud, "Puff B", new Vector3(-0.9f * size, -0.1f, 0f), new Vector3(1.2f, 0.8f, 0.6f) * size, "Cloud");
        Prim(PrimitiveType.Sphere, cloud, "Puff C", new Vector3(0.95f * size, -0.1f, 0f), new Vector3(1.3f, 0.85f, 0.6f) * size, "Cloud");
        var bob = cloud.gameObject.AddComponent<FloatBob>();
        var serialized = new UnityEditor.SerializedObject(bob);
        serialized.FindProperty("amplitude").vector3Value = new Vector3(0.5f, 0.05f, 0f);
        serialized.FindProperty("speed").floatValue = 0.15f;
        serialized.FindProperty("phase").floatValue = phase;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildSoil(Transform parent)
    {
        Transform bed = Group(parent, "Flower bed", Vector3.zero);
        Prim(PrimitiveType.Cube, bed, "Bed frame", new Vector3(0f, 0.05f, SoilZ + 0.1f), new Vector3(7.4f, 3.9f, 0.2f), "SoilEdge");
        Prim(PrimitiveType.Cube, bed, "Soil", new Vector3(0f, 0.05f, SoilZ), new Vector3(7f, 3.5f, 0.2f), "Soil");
        // Small stones and furrows so the soil does not look flat.
        for (int i = 0; i < 9; i++)
        {
            float x = -3.1f + i * 0.78f;
            Prim(PrimitiveType.Cube, bed, "Furrow " + i, new Vector3(x, -1.6f + (i % 2) * 0.1f, SoilZ - 0.11f),
                new Vector3(0.5f, 0.05f, 0.02f), "SoilEdge", 0f);
        }
        Prim(PrimitiveType.Sphere, bed, "Stone 1", new Vector3(-3.1f, 1.4f, SoilZ - 0.05f), new Vector3(0.28f, 0.2f, 0.12f), "Rock");
        Prim(PrimitiveType.Sphere, bed, "Stone 2", new Vector3(3.15f, -1.5f, SoilZ - 0.05f), new Vector3(0.32f, 0.22f, 0.12f), "Rock");
    }

    /// <summary>Nechama behind the fence on the right, Tzufit on a fence post on the left.</summary>
    private static Transform BuildCharacters(Transform parent)
    {
        Transform people = Group(parent, "Characters", Vector3.zero);

        Transform nechama = Group(people, "Nechama", new Vector3(2.2f, 1.45f, 1.9f));
        Prim(PrimitiveType.Capsule, nechama, "Dress", new Vector3(0f, -0.1f, 0f), new Vector3(0.95f, 0.8f, 0.7f), "Dress");
        Prim(PrimitiveType.Sphere, nechama, "Head", new Vector3(0f, 0.85f, 0f), Vector3.one * 0.62f, "Skin");
        Prim(PrimitiveType.Sphere, nechama, "Hair", new Vector3(0f, 1.03f, 0.08f), new Vector3(0.68f, 0.5f, 0.6f), "Hair");
        Prim(PrimitiveType.Sphere, nechama, "Bun", new Vector3(0f, 1.38f, 0.1f), Vector3.one * 0.26f, "Hair");
        Prim(PrimitiveType.Sphere, nechama, "Scarf", new Vector3(0f, 0.55f, -0.05f), new Vector3(0.62f, 0.2f, 0.5f), "Scarf");
        Prim(PrimitiveType.Sphere, nechama, "Eye L", new Vector3(-0.12f, 0.88f, -0.28f), Vector3.one * 0.06f, "Black");
        Prim(PrimitiveType.Sphere, nechama, "Eye R", new Vector3(0.12f, 0.88f, -0.28f), Vector3.one * 0.06f, "Black");
        Prim(PrimitiveType.Sphere, nechama, "Cheek L", new Vector3(-0.2f, 0.76f, -0.26f), new Vector3(0.12f, 0.08f, 0.05f), "Pink");
        Prim(PrimitiveType.Sphere, nechama, "Cheek R", new Vector3(0.2f, 0.76f, -0.26f), new Vector3(0.12f, 0.08f, 0.05f), "Pink");
        Prim(PrimitiveType.Sphere, nechama, "Smile", new Vector3(0f, 0.7f, -0.3f), new Vector3(0.16f, 0.05f, 0.04f), "Red");

        Transform bird = Group(people, "Tzufit", new Vector3(-2.5f, 2.35f, 1.9f));
        Prim(PrimitiveType.Sphere, bird, "Body", Vector3.zero, new Vector3(0.7f, 0.55f, 0.5f), "BirdBlue");
        Prim(PrimitiveType.Sphere, bird, "Head", new Vector3(-0.28f, 0.28f, 0f), Vector3.one * 0.38f, "BirdBlue");
        Prim(PrimitiveType.Sphere, bird, "Wing", new Vector3(0.06f, 0f, -0.18f), new Vector3(0.42f, 0.28f, 0.1f), "BirdWing", 15f);
        Prim(PrimitiveType.Sphere, bird, "Tail", new Vector3(0.4f, -0.05f, 0f), new Vector3(0.36f, 0.12f, 0.1f), "BirdWing", -15f);
        Prim(PrimitiveType.Sphere, bird, "Beak", new Vector3(-0.5f, 0.26f, 0f), new Vector3(0.18f, 0.1f, 0.1f), "Beak");
        Prim(PrimitiveType.Sphere, bird, "Eye", new Vector3(-0.36f, 0.34f, -0.17f), Vector3.one * 0.06f, "Black");
        Prim(PrimitiveType.Sphere, bird, "Belly", new Vector3(-0.08f, -0.12f, -0.1f), new Vector3(0.4f, 0.25f, 0.3f), "White");
        return bird;
    }

    /// <summary>Ten decorations. A level shows the first N of them (3, 6 or 10).</summary>
    private static Transform BuildDecorations(Transform parent)
    {
        Transform root = Group(parent, "Decorations", Vector3.zero);

        Butterfly(root, "Butterfly pink", new Vector3(-1.6f, 2.4f, 6f), "Pink", 0f);
        Sunflower(root, "Sunflower", new Vector3(-2.7f, 2.45f, 1.8f));
        Bush(root, "Bush right", new Vector3(2.65f, -2.0f, 1.2f), 0.8f);
        Butterfly(root, "Butterfly yellow", new Vector3(1.2f, 2.1f, 6f), "Yellow", 2f);
        Mushroom(root, "Mushrooms", new Vector3(-2.75f, -3.15f, 1.1f));
        Prim(PrimitiveType.Sphere, root, "Rock", new Vector3(2.7f, -3.5f, 1.1f), new Vector3(0.7f, 0.45f, 0.4f), "Rock");
        Pot(root, "Tulip pot", new Vector3(-2.65f, -2.35f, 0.8f));
        WateringCan(root, "Watering can", new Vector3(2.55f, -2.9f, 0.8f));
        Bush(root, "Bush left", new Vector3(-2.75f, -1.95f, 1.2f), 0.7f);
        BirdBath(root, "Bird bath", new Vector3(-2.2f, -3.55f, 1f));
        return root;
    }

    private static void Butterfly(Transform parent, string name, Vector3 position, string material, float phase)
    {
        Transform butterfly = Group(parent, name, position);
        Prim(PrimitiveType.Sphere, butterfly, "Wing L", new Vector3(-0.17f, 0.05f, 0f), new Vector3(0.3f, 0.36f, 0.04f), material, 20f);
        Prim(PrimitiveType.Sphere, butterfly, "Wing R", new Vector3(0.17f, 0.05f, 0f), new Vector3(0.3f, 0.36f, 0.04f), material, -20f);
        Prim(PrimitiveType.Capsule, butterfly, "Body", Vector3.zero, new Vector3(0.07f, 0.18f, 0.07f), "Black");
        butterfly.localScale = Vector3.one * 1.4f;
        var bob = butterfly.gameObject.AddComponent<FloatBob>();
        var serialized = new UnityEditor.SerializedObject(bob);
        serialized.FindProperty("amplitude").vector3Value = new Vector3(0.5f, 0.35f, 0f);
        serialized.FindProperty("speed").floatValue = 0.8f;
        serialized.FindProperty("phase").floatValue = phase;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Sunflower(Transform parent, string name, Vector3 position)
    {
        Transform flower = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, flower, "Stem", new Vector3(0f, -0.4f, 0f), new Vector3(0.08f, 0.8f, 0.08f), "Plant");
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI * 2f / 10f;
            Prim(PrimitiveType.Sphere, flower, "Petal " + i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.34f,
                new Vector3(0.24f, 0.24f, 0.06f), "Yellow");
        }
        Prim(PrimitiveType.Sphere, flower, "Center", new Vector3(0f, 0f, -0.04f), new Vector3(0.42f, 0.42f, 0.1f), "WoodDark");
        Prim(PrimitiveType.Sphere, flower, "Leaf", new Vector3(0.22f, -0.55f, 0f), new Vector3(0.36f, 0.16f, 0.05f), "Plant", 30f);
    }

    private static void Bush(Transform parent, string name, Vector3 position, float size)
    {
        Transform bush = Group(parent, name, position);
        Prim(PrimitiveType.Sphere, bush, "Big", Vector3.zero, new Vector3(1.4f, 1f, 0.8f) * size, "LawnDark");
        Prim(PrimitiveType.Sphere, bush, "Left", new Vector3(-0.6f * size, -0.1f, -0.05f), new Vector3(0.9f, 0.7f, 0.6f) * size, "Plant");
        Prim(PrimitiveType.Sphere, bush, "Right", new Vector3(0.6f * size, -0.1f, -0.05f), new Vector3(1f, 0.75f, 0.6f) * size, "Plant");
        Prim(PrimitiveType.Sphere, bush, "Berry 1", new Vector3(-0.2f * size, 0.25f * size, -0.4f), Vector3.one * 0.14f, "Red");
        Prim(PrimitiveType.Sphere, bush, "Berry 2", new Vector3(0.35f * size, 0.1f * size, -0.4f), Vector3.one * 0.14f, "Red");
    }

    private static void Mushroom(Transform parent, string name, Vector3 position)
    {
        Transform group = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, group, "Stem 1", new Vector3(0f, 0.12f, 0f), new Vector3(0.14f, 0.15f, 0.14f), "White");
        Prim(PrimitiveType.Sphere, group, "Cap 1", new Vector3(0f, 0.3f, 0f), new Vector3(0.45f, 0.28f, 0.3f), "Red");
        Prim(PrimitiveType.Cylinder, group, "Stem 2", new Vector3(0.4f, 0.07f, 0f), new Vector3(0.1f, 0.1f, 0.1f), "White");
        Prim(PrimitiveType.Sphere, group, "Cap 2", new Vector3(0.4f, 0.2f, 0f), new Vector3(0.3f, 0.2f, 0.2f), "Red");
        Prim(PrimitiveType.Sphere, group, "Dot 1", new Vector3(-0.08f, 0.38f, -0.15f), Vector3.one * 0.06f, "White");
        Prim(PrimitiveType.Sphere, group, "Dot 2", new Vector3(0.1f, 0.35f, -0.15f), Vector3.one * 0.05f, "White");
    }

    private static void Pot(Transform parent, string name, Vector3 position)
    {
        Transform pot = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, pot, "Pot", new Vector3(0f, 0f, 0f), new Vector3(0.5f, 0.28f, 0.5f), "Clay");
        Prim(PrimitiveType.Cylinder, pot, "Stem", new Vector3(0f, 0.45f, 0f), new Vector3(0.05f, 0.3f, 0.05f), "Plant");
        Prim(PrimitiveType.Sphere, pot, "Tulip", new Vector3(0f, 0.85f, 0f), new Vector3(0.3f, 0.4f, 0.25f), "Pink");
    }

    private static void WateringCan(Transform parent, string name, Vector3 position)
    {
        Transform can = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, can, "Body", Vector3.zero, new Vector3(0.5f, 0.28f, 0.5f), "Metal");
        Prim(PrimitiveType.Cylinder, can, "Spout", new Vector3(-0.42f, 0.15f, 0f), new Vector3(0.09f, 0.3f, 0.09f), "Metal", 55f);
        Prim(PrimitiveType.Cylinder, can, "Handle", new Vector3(0.32f, 0.12f, 0f), new Vector3(0.07f, 0.22f, 0.07f), "Metal", -20f);
    }

    private static void BirdBath(Transform parent, string name, Vector3 position)
    {
        Transform bath = Group(parent, name, position);
        Prim(PrimitiveType.Cylinder, bath, "Stand", new Vector3(0f, -0.2f, 0f), new Vector3(0.22f, 0.35f, 0.22f), "Rock");
        Prim(PrimitiveType.Cylinder, bath, "Bowl", new Vector3(0f, 0.12f, 0f), new Vector3(0.9f, 0.07f, 0.9f), "Rock");
        Prim(PrimitiveType.Cylinder, bath, "Water", new Vector3(0f, 0.17f, -0.02f), new Vector3(0.74f, 0.03f, 0.74f), "Water");
    }
}
