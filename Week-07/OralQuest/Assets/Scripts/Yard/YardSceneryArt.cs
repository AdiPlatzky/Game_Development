using UnityEngine;

/// <summary>Draws the things of the yard: trees, path, pond, bench, the patient's items and the people.</summary>
public static class YardSceneryArt
{
    private const int LeafPiles = 10;

    public static void Flower(YardPainter p, float x, float y, YardColor petals, float size = 1f)
    {
        p.Push(x, y, size);
        p.Line(0f, 0f, 0f, -16f, 3f, YardColor.Leaf);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            p.Circle(Mathf.Cos(a) * 6f, -19f + Mathf.Sin(a) * 6f, 5f, petals);
        }
        p.Circle(0f, -19f, 4f, YardColor.FlowerCenter);
        p.Pop();
    }

    /// <summary>A fruit tree. <paramref name="pruned"/> goes from shaggy (0) to tidy with fruit (1).</summary>
    /// <summary>Blossoms that open on a tree that was taken care of.</summary>
    public static void Blossoms(YardPainter p, float x, float y, float amount)
    {
        int count = Mathf.RoundToInt(amount * 12f);
        for (int i = 0; i < count; i++)
        {
            float a = i * 2.4f, r = 12f + (i * 11) % 34;
            Flower(p, x + Mathf.Cos(a) * r, y - 112f + Mathf.Sin(a) * r * 0.8f, YardColor.FlowerPink, 0.6f);
        }
    }

    /// <summary>Tzufit, the little bird, on a branch of her own. She sings more notes as the whistling goes on.</summary>
    public static void Tzufit(YardPainter p, float x, float y, float song)
    {
        p.Line(x - 4f, y + 74f, x, y + 8f, 5f, YardColor.WoodDark);
        p.Line(x - 24f, y + 10f, x + 24f, y + 8f, 4f, YardColor.WoodDark);
        p.Polygon(YardColor.Overalls, x - 10f, y - 2f, x - 28f, y + 6f, x - 9f, y + 7f);
        p.Ellipse(x, y - 2f, 14f, 10f, YardColor.FlowerPurple);
        p.Circle(x + 11f, y - 12f, 8f, YardColor.Overalls);
        p.Circle(x + 13f, y - 14f, 1.8f, YardColor.Black);
        p.Line(x + 17f, y - 12f, x + 31f, y - 8f, 2.5f, YardColor.Black);
        p.Ellipse(x - 2f, y - 1f, 9f, 5f, YardColor.FlowerOrange);

        int notes = Mathf.CeilToInt(song * 5f);
        for (int i = 0; i < notes; i++)
        {
            float nx = x + 26f + i * 13f, ny = y - 28f - (i % 2) * 14f - i * 4f;
            p.Circle(nx, ny, 4f, YardColor.WoodDark);
            p.Line(nx + 3.5f, ny, nx + 3.5f, ny - 14f, 2f, YardColor.WoodDark);
        }
    }

    /// <summary>
    /// The duck around its middle. <paramref name="look"/> is 1 to face right and -1 to face left.
    /// </summary>
    public static void Duck(YardPainter p, float x, float y, float look, bool beakOpen, bool bread)
    {
        p.Ellipse(x, y, 20f, 12f, YardColor.White);
        p.Ellipse(x - look * 5f, y - 1f, 10f, 6f, YardColor.Cloud);
        p.Circle(x + look * 15f, y - 12f, 9f, YardColor.White);
        p.Circle(x + look * 18f, y - 14f, 1.8f, YardColor.Black);
        float root = x + look * 22f, tip = x + look * 34f;
        if (beakOpen)
        {
            p.Polygon(YardColor.Beak, root, y - 13f, tip, y - 21f, root + look, y - 9f);
            p.Polygon(YardColor.Beak, root, y - 9f, tip - look * 2f, y + 3f, root + look, y - 7f);
        }
        else p.Polygon(YardColor.Beak, root, y - 13f, tip, y - 9f, root + look, y - 6f);
        if (!bread) return;
        p.Ellipse(tip - look * 2f, y - 9f, 5f, 4f, YardColor.WoodLight);
    }

    /// <summary>A small heart over a duck that has eaten.</summary>
    public static void Heart(YardPainter p, float x, float y)
    {
        p.Circle(x - 3.5f, y, 4.5f, YardColor.FlowerPink);
        p.Circle(x + 3.5f, y, 4.5f, YardColor.FlowerPink);
        p.Polygon(YardColor.FlowerPink, x - 7.6f, y + 2f, x + 7.6f, y + 2f, x, y + 11f);
    }

    public static void Tree(YardPainter p, float x, float y, bool lemon, float pruned)
    {
        p.Push(x, y);
        p.Ellipse(0f, 4f, 50f, 11f, YardColor.LawnDark);
        p.Polygon(YardColor.WoodDark, -10f, 4f, -7f, -70f, 7f, -70f, 10f, 4f);
        p.Line(0f, -50f, -28f, -84f, 7f, YardColor.WoodDark);
        p.Line(0f, -56f, 28f, -90f, 7f, YardColor.WoodDark);
        p.Circle(0f, -112f, 46f, YardColor.Leaf);
        p.Circle(-30f, -96f, 30f, YardColor.LeafMid);
        p.Circle(30f, -98f, 31f, YardColor.LeafMid);
        p.Circle(0f, -132f, 28f, YardColor.LeafMid);

        int wild = Mathf.RoundToInt((1f - pruned) * 11f);
        for (int i = 0; i < wild; i++)
        {
            float a = i * 2.4f;
            float bx = Mathf.Cos(a) * (58f + (i * 7) % 14), by = -110f + Mathf.Sin(a) * (46f + (i * 5) % 14);
            p.Line(bx * 0.5f, -110f + (by + 110f) * 0.5f, bx, by, 3f, YardColor.Wood);
            p.Ellipse(bx, by, 9f, 6f, YardColor.Leaf);
        }

        var fruits = new[]
        {
            new Vector2(-26f, -112f), new Vector2(20f, -130f), new Vector2(30f, -96f), new Vector2(-6f, -92f),
            new Vector2(-34f, -86f), new Vector2(6f, -118f), new Vector2(-14f, -140f),
        };
        int ripe = Mathf.RoundToInt(pruned * fruits.Length);
        for (int i = 0; i < ripe; i++)
        {
            p.Ellipse(fruits[i].x, fruits[i].y, 9f, lemon ? 7f : 9f, lemon ? YardColor.Lemon : YardColor.Orange);
            p.Circle(fruits[i].x - 2f, fruits[i].y - 2f, 2.2f, YardColor.White);
        }
        p.Pop();
    }

    public static void FallenBranches(YardPainter p, float pruned)
    {
        int count = Mathf.RoundToInt((1f - pruned) * 7f);
        for (int k = 0; k < count; k++)
            p.Ellipse(150f + (k * 41) % 100, 545f + (k * 17) % 30, 8f, 4f, YardColor.Leaf, k * 35f);
    }

    /// <summary>The winding path across one station, in the material the patient chose.</summary>
    public static void Path(YardPainter p, string material)
    {
        bool straw = material == YardKinds.PathStraw, grass = material == YardKinds.PathGrass;
        YardColor edge = straw ? YardColor.PathStraw : grass ? YardColor.PathGrass : YardColor.PathStone;
        const int Steps = 26;
        for (int i = 0; i <= Steps * 2; i++)
        {
            Vector2 q = PathPoint(i / (float)Steps);
            p.Circle(q.x, q.y, 34f, edge);
        }
        for (int i = 0; i < 17; i++)
        {
            Vector2 q = PathPoint((i + 0.5f) * 2f / 17f);
            if (straw)
            {
                for (int k = -2; k <= 2; k++)
                    p.Line(q.x - 9f, q.y + k * 9f, q.x + 9f, q.y + k * 9f - 5f, 3f, YardColor.PathStrawDark);
            }
            else if (grass)
            {
                p.Circle(q.x, q.y - 12f, 4f, YardColor.PathGrassDot);
                p.Circle(q.x + 8f, q.y + 11f, 4f, YardColor.PathGrassDot);
            }
            else p.Ellipse(q.x, q.y, 13f, 18f, YardColor.PathStoneDark, i % 2 == 0 ? 8f : -8f);
        }
    }

    /// <summary>Fallen leaves on the path. They go away as <paramref name="swept"/> grows.</summary>
    public static void Leaves(YardPainter p, float swept)
    {
        var piles = new[]
        {
            new Vector2(350f, 388f), new Vector2(300f, 420f), new Vector2(262f, 458f), new Vector2(200f, 452f),
            new Vector2(154f, 478f), new Vector2(110f, 500f), new Vector2(58f, 516f), new Vector2(318f, 380f),
            new Vector2(232f, 478f), new Vector2(86f, 492f),
        };
        var colors = new[] { YardColor.AutumnOrange, YardColor.AutumnYellow, YardColor.AutumnRed };
        for (int i = 0; i < LeafPiles; i++)
        {
            if ((i + 0.5f) / LeafPiles >= 1f - swept) continue;
            for (int k = 0; k < 3; k++)
            {
                float x = piles[i].x + (i * 13 + k * 19) % 34 - 17, y = piles[i].y + (i * 7 + k * 11) % 24 - 12;
                p.Ellipse(x, y, 11f, 6f, colors[(i + k) % colors.Length], (i * 47 + k * 110) % 360);
            }
        }
    }

    public static void Pond(YardPainter p)
    {
        p.Ellipse(200f, 462f, 142f, 80f, YardColor.PathStone);
        p.Ellipse(200f, 462f, 128f, 69f, YardColor.Water);
        p.Ellipse(176f, 446f, 70f, 30f, YardColor.WaterLight);
        p.Ellipse(250f, 480f, 22f, 10f, YardColor.Leaf);
        p.Ellipse(150f, 492f, 18f, 8f, YardColor.Leaf);
        Flower(p, 250f, 480f, YardColor.White, 0.8f);
        for (int k = 0; k < 4; k++)
        {
            p.Line(78f + k * 8f, 430f - k * 3f, 74f + k * 8f, 388f - k * 5f, 3f, YardColor.Leaf);
            p.Ellipse(74f + k * 8f, 386f - k * 5f, 4f, 9f, YardColor.WoodDark);
        }
    }

    public static void Bench(YardPainter p, float x, float y)
    {
        p.Push(x, y);
        p.Ellipse(0f, 8f, 66f, 12f, YardColor.LawnDark);
        p.Box(-52f, -52f, 7f, 62f, YardColor.WoodDark);
        p.Box(45f, -52f, 7f, 62f, YardColor.WoodDark);
        p.Box(-60f, -52f, 120f, 10f, YardColor.Wood);
        p.Box(-60f, -38f, 120f, 10f, YardColor.Wood);
        p.Box(-62f, -20f, 124f, 14f, YardColor.WoodLight);
        p.Pop();
    }

    public static void Lantern(YardPainter p, bool lit)
    {
        p.Ellipse(0f, 2f, 13f, 4f, YardColor.LawnDark);
        p.Box(-2.5f, -56f, 5f, 58f, YardColor.Black);
        if (lit) p.Circle(0f, -65f, 26f, YardColor.SunHalo);
        p.Box(-13f, -78f, 26f, 26f, YardColor.Black);
        p.Box(-10f, -75f, 20f, 20f, lit ? YardColor.LampGlow : YardColor.Glass);
        p.Polygon(YardColor.Black, -16f, -77f, 0f, -90f, 16f, -77f);
    }

    /// <summary>One of the things the patient can place, standing on the point (0, 0).</summary>
    public static void Item(YardPainter p, string kind, bool lit)
    {
        switch (kind)
        {
            case YardKinds.PotTree: Pot(p, false); break;
            case YardKinds.PotFlower: Pot(p, true); break;
            case YardKinds.Logs:
                p.Ellipse(0f, 3f, 32f, 7f, YardColor.LawnDark);
                p.Line(-22f, -6f, 20f, -6f, 17f, YardColor.WoodDark);
                p.Line(-10f, -20f, 26f, -20f, 15f, YardColor.Wood);
                p.Circle(20f, -6f, 8f, YardColor.WoodLight);
                p.Circle(26f, -20f, 7f, YardColor.WoodLight);
                p.Circle(20f, -6f, 3f, YardColor.WoodDark);
                break;
            case YardKinds.BirdHouse:
                p.Ellipse(0f, 2f, 16f, 5f, YardColor.LawnDark);
                p.Box(-3f, -44f, 6f, 46f, YardColor.WoodDark);
                p.Box(-18f, -74f, 36f, 32f, YardColor.WoodLight);
                p.Polygon(YardColor.Red, -24f, -70f, 0f, -94f, 24f, -70f);
                p.Circle(0f, -58f, 7f, YardColor.Hole);
                p.Box(-9f, -48f, 18f, 4f, YardColor.WoodDark);
                break;
            case YardKinds.StrawBale:
                p.Ellipse(0f, 3f, 32f, 7f, YardColor.LawnDark);
                p.Box(-28f, -30f, 56f, 32f, YardColor.PathStraw);
                for (int i = 0; i < 5; i++)
                    p.Line(-24f, -25f + i * 6f, 24f, -23f + i * 6f, 2f, YardColor.PathStrawDark);
                p.Line(-10f, -30f, -10f, 2f, 3f, YardColor.WoodDark);
                p.Line(12f, -30f, 12f, 2f, 3f, YardColor.WoodDark);
                break;
            case YardKinds.Lamp: Lantern(p, lit); break;
        }
    }

    private static void Pot(YardPainter p, bool flowers)
    {
        p.Ellipse(0f, 3f, 30f, 8f, YardColor.LawnDark);
        for (int i = 0; i < 12; i++)
            p.Ellipse(-25f + i * 4.5f, 4f + (i % 3) * 2f, 4.5f, 3f, YardColor.Pebble);
        p.Polygon(YardColor.Clay, -20f, -30f, 20f, -30f, 13f, 0f, -13f, 0f);
        p.Box(-23f, -36f, 46f, 9f, YardColor.ClayLight);
        if (flowers)
        {
            p.Ellipse(0f, -40f, 22f, 9f, YardColor.Leaf);
            Flower(p, -11f, -36f, YardColor.FlowerPink);
            Flower(p, 3f, -42f, YardColor.FlowerPurple);
            Flower(p, 14f, -35f, YardColor.White);
            return;
        }
        p.Box(-3f, -62f, 6f, 28f, YardColor.WoodDark);
        p.Circle(0f, -72f, 19f, YardColor.Leaf);
        p.Circle(-8f, -78f, 9f, YardColor.LeafMid);
        p.Circle(8f, -68f, 4f, YardColor.Orange);
        p.Circle(-6f, -66f, 4f, YardColor.Orange);
        p.Circle(4f, -82f, 4f, YardColor.Orange);
    }

    /// <summary>The neighbor, standing on the point (0, 0).</summary>
    public static void Nechama(YardPainter p, float x, float y)
    {
        p.Push(x, y);
        p.Ellipse(0f, 4f, 24f, 6f, YardColor.LawnDark);
        p.Polygon(YardColor.Dress, -22f, 2f, -15f, -34f, -7f, -44f, 7f, -44f, 15f, -34f, 22f, 2f);
        p.Box(-13f, -44f, 26f, 8f, YardColor.Scarf);
        p.Circle(0f, -64f, 22f, YardColor.Hair);
        p.Circle(0f, -87f, 8f, YardColor.Hair);
        p.Circle(0f, -58f, 18f, YardColor.Skin);
        p.Circle(-7f, -60f, 2.4f, YardColor.Black);
        p.Circle(7f, -60f, 2.4f, YardColor.Black);
        p.Ellipse(-11f, -52f, 4f, 2.5f, YardColor.Cheek);
        p.Ellipse(11f, -52f, 4f, 2.5f, YardColor.Cheek);
        p.Ellipse(0f, -49f, 6f, 2.5f, YardColor.Red);
        p.Pop();
    }

    /// <summary>A point of the path curve: 0 to 1 is the first half, 1 to 2 the second.</summary>
    private static Vector2 PathPoint(float t)
    {
        if (t <= 1f)
            return Bezier(new Vector2(400f, 372f), new Vector2(300f, 380f), new Vector2(330f, 450f), new Vector2(210f, 460f), t);
        return Bezier(new Vector2(210f, 460f), new Vector2(90f, 470f), new Vector2(90f, 520f), new Vector2(0f, 512f), t - 1f);
    }

    private static Vector2 Bezier(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
    {
        float u = 1f - t;
        return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
    }
}
