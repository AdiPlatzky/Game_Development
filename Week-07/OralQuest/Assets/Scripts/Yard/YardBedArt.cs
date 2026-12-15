using System;
using UnityEngine;

/// <summary>How one bed looks right now: how much of every step can be seen on it (0 to 1).</summary>
public struct BedLook
{
    public bool used;
    public string type;
    public float soil, holes, sown, firm, water, grow;

    /// <summary>
    /// Reads the finished steps of the saved bed. The step being performed (only on the active bed)
    /// shows as far as it got.
    /// </summary>
    public static BedLook From(GardenPlot plot, bool active, GardeningStage? live, float progress)
    {
        float Amount(GardeningStage stage)
        {
            if (plot.stagesDone > System.Array.IndexOf(GardenPlot.Steps, stage)) return 1f;
            return active && live == stage ? progress : 0f;
        }

        return new BedLook
        {
            used = active || plot.stagesDone > 0,
            type = string.IsNullOrEmpty(plot.bedType) ? YardKinds.Lettuce : plot.bedType,
            soil = Amount(GardeningStage.Soil),
            holes = Amount(GardeningStage.Holes),
            sown = Amount(GardeningStage.Sow),
            firm = Amount(GardeningStage.Firm),
            water = Amount(GardeningStage.Water),
            grow = Amount(GardeningStage.Grow),
        };
    }
}

/// <summary>Draws one bed, 160 by 108 pixels, from its top left corner.</summary>
public static class YardBedArt
{
    private const int Places = 12;
    private const int Furrows = 5;

    public static void Draw(YardPainter p, BedLook bed)
    {
        if (!bed.used)
        {
            DrawEmpty(p);
            return;
        }
        YardColor soil = bed.water > 0f ? YardColor.SoilWet : bed.soil >= 0.5f ? YardColor.SoilTurned : YardColor.SoilDry;
        Vector2[] places = Positions(bed.type);
        if (bed.type == YardKinds.Pots) DrawPots(p, soil, bed.sown > 0f);
        else DrawGround(p, bed, soil);

        int holes = Mathf.RoundToInt(bed.holes * Places);
        for (int i = 0; i < holes; i++)
        {
            Vector2 q = places[i];
            if (bed.sown <= 0f)
            {
                p.Ellipse(q.x, q.y - 3f, 8f, 3f, YardColor.HoleRim);
                p.Ellipse(q.x, q.y, 7f, 4.5f, YardColor.Hole);
            }
            else if (bed.water <= 0f)
            {
                p.Ellipse(q.x, q.y, 6f, 3.5f, YardColor.Hole);
                p.Ellipse(q.x - 2f, q.y - 1f, 2.4f, 1.8f, YardColor.Seed);
                p.Ellipse(q.x + 3f, q.y, 2.4f, 1.8f, YardColor.Seed);
            }
        }

        // Pressed down: a flat patch of soil covers the seeds, one place after another.
        int firmed = bed.water > 0f ? 0 : Mathf.RoundToInt(bed.firm * Places);
        for (int i = 0; i < firmed; i++)
        {
            p.Ellipse(places[i].x, places[i].y, 9f, 4.5f, YardColor.SoilTurned);
            p.Line(places[i].x - 5f, places[i].y, places[i].x + 5f, places[i].y, 1.5f, YardColor.SoilDry);
        }

        if (bed.water > 0f) DrawDripLines(p, bed);
        if (bed.sown > 0f && bed.water > 0f) DrawPlants(p, bed, places);
    }

    private static void DrawEmpty(YardPainter p)
    {
        p.Box(0f, 4f, 160f, 108f, YardColor.White);
        p.Box(3f, 7f, 154f, 102f, YardColor.LawnLight);
        for (int i = 0; i < 9; i++)
        {
            float x = 20f + i * 15f, y = 36f + (i * 37) % 62;
            p.Line(x, y, x - 5f, y - 11f, 3f, YardColor.Tuft);
            p.Line(x, y, x + 4f, y - 13f, 3f, YardColor.Tuft);
        }
    }

    private static void DrawGround(YardPainter p, BedLook bed, YardColor soil)
    {
        bool round = bed.type == YardKinds.Flowers;
        if (round)
        {
            p.Ellipse(80f, 56f, 79f, 55f, YardColor.WoodDark);
            p.Ellipse(80f, 56f, 76f, 52f, soil);
        }
        else
        {
            p.Box(1f, 5f, 158f, 106f, YardColor.WoodDark);
            p.Box(4f, 8f, 152f, 100f, soil);
        }

        int furrows = Mathf.RoundToInt(bed.soil * Furrows);
        for (int i = 0; i < furrows; i++)
        {
            float half = round ? (i == 0 || i == Furrows - 1 ? 42f : 66f) : 68f;
            float y = 22f + i * 18f;
            p.Line(80f - half, y, 80f + half, y, 4f, YardColor.SoilLine);
        }

        // Weeds and pebbles that disappear while the soil is being prepared.
        int weeds = Mathf.RoundToInt((1f - bed.soil) * Places);
        for (int i = 0; i < weeds; i++)
        {
            float x = 36f + (i * 53) % 90, y = 30f + (i * 29) % 60;
            p.Ellipse(x, y, 5f, 3.5f, i % 2 == 0 ? YardColor.Stone : YardColor.StoneDark);
            p.Line(x + 9f, y + 6f, x + 5f, y - 4f, 2.5f, YardColor.Tuft);
            p.Line(x + 9f, y + 6f, x + 14f, y - 3f, 2.5f, YardColor.Tuft);
        }

        if (round)
        {
            for (int i = 0; i < 26; i++)
            {
                float a = i * Mathf.PI * 2f / 26f;
                p.Ellipse(80f + 78f * Mathf.Cos(a), 56f + 54f * Mathf.Sin(a), 9f, 7f,
                    i % 2 == 0 ? YardColor.Stone : YardColor.StoneDark);
            }
            return;
        }
        p.Line(2f, 7f, 158f, 7f, 11f, YardColor.Wood);
        p.Line(2f, 109f, 158f, 109f, 11f, YardColor.Wood);
        p.Line(3f, 8f, 3f, 108f, 11f, YardColor.Wood);
        p.Line(157f, 8f, 157f, 108f, 11f, YardColor.Wood);
        foreach (float x in new[] { 3f, 157f })
        {
            p.Circle(x, 7f, 6f, YardColor.WoodLight);
            p.Circle(x, 109f, 6f, YardColor.WoodLight);
        }
    }

    private static void DrawPots(YardPainter p, YardColor soil, bool pebbles)
    {
        for (int row = 0; row < 2; row++)
        for (int column = 0; column < 3; column++)
        {
            float x = 30f + column * 50f, y = 36f + row * 54f;
            p.Ellipse(x, y + 20f, 24f, 7f, YardColor.LawnDark);
            p.Polygon(YardColor.Clay, x - 22f, y - 2f, x + 22f, y - 2f, x + 15f, y + 20f, x - 15f, y + 20f);
            p.Ellipse(x, y - 2f, 23f, 11f, YardColor.ClayLight);
            p.Ellipse(x, y - 2f, 19f, 8f, soil);
            if (!pebbles) continue;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                p.Circle(x + 14f * Mathf.Cos(a), y - 2f + 5.5f * Mathf.Sin(a), 2.8f, YardColor.Pebble);
            }
        }
    }

    private static void DrawDripLines(YardPainter p, BedLook bed)
    {
        float[] rows = bed.type == YardKinds.Pots ? new[] { 36f, 90f }
            : bed.type == YardKinds.Flowers ? new[] { 40f, 58f, 76f }
            : new[] { 32f, 62f, 92f };
        int shown = Mathf.CeilToInt(bed.water * rows.Length);
        for (int i = 0; i < shown; i++)
        {
            float y = rows[i] + 4f;
            p.Line(10f, y, 150f, y, 3.5f, YardColor.Black);
            p.Box(6f, y - 16f, 5f, 20f, YardColor.Wood);
            p.Box(149f, y - 16f, 5f, 20f, YardColor.Wood);
            for (int k = 0; k < 4; k++) p.Circle(28f + k * 35f, y + 4f, 2.8f, YardColor.Drip);
        }
    }

    private static void DrawPlants(YardPainter p, BedLook bed, Vector2[] places)
    {
        int count = bed.grow > 0f ? Places : Mathf.RoundToInt(bed.water * Places);
        var order = new int[count];
        var heights = new float[count];
        for (int i = 0; i < count; i++)
        {
            order[i] = i;
            heights[i] = places[i].y;
        }
        // Plants lower on the screen stand in front.
        Array.Sort(heights, order);
        foreach (int i in order) DrawPlant(p, bed, i, places[i]);
    }

    private static void DrawPlant(YardPainter p, BedLook bed, int index, Vector2 q)
    {
        if (bed.grow <= 0f)
        {
            p.Line(q.x, q.y, q.x, q.y - 6f, 2.5f, YardColor.Leaf);
            p.Ellipse(q.x - 3f, q.y - 7f, 3.5f, 2f, YardColor.LeafLight);
            p.Ellipse(q.x + 3f, q.y - 7f, 3.5f, 2f, YardColor.LeafLight);
            return;
        }
        float size = 0.55f + 0.45f * bed.grow;
        if (bed.type == YardKinds.Flowers)
        {
            var petals = new[] { YardColor.FlowerPink, YardColor.FlowerOrange, YardColor.FlowerPurple, YardColor.White };
            YardSceneryArt.Flower(p, q.x, q.y, petals[index % petals.Length], size);
        }
        else if (bed.type == YardKinds.Pots) DrawHerb(p, q, index, size);
        else DrawLettuce(p, q, (index / 4) % 2 == 1, size);
    }

    private static void DrawLettuce(YardPainter p, Vector2 q, bool red, float size)
    {
        p.Push(q.x, q.y - 1f, size);
        p.Ellipse(0f, 0f, 13f, 8f, red ? YardColor.LettuceRed : YardColor.Leaf);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            p.Circle(Mathf.Cos(a) * 8f, -4f + Mathf.Sin(a) * 4f, 6f, red ? YardColor.LettuceRed : YardColor.LeafMid);
        }
        YardColor heart = red ? YardColor.LettuceRedLight : YardColor.LeafLight;
        p.Circle(-3f, -6f, 5f, heart);
        p.Circle(4f, -5f, 4f, heart);
        p.Pop();
    }

    private static void DrawHerb(YardPainter p, Vector2 q, int index, float size)
    {
        p.Push(q.x, q.y, size);
        for (int k = -2; k <= 2; k++)
        {
            float top = -13f + Mathf.Abs(k) * 2f;
            p.Line(0f, 0f, k * 4f, top, 2.5f, YardColor.Leaf);
            p.Ellipse(k * 4f, top, 3.5f, 5f, YardColor.LeafMid);
        }
        if (index % 2 == 1)
        {
            p.Circle(-5f, -5f, 3.6f, YardColor.Berry);
            p.Circle(6f, -3f, 3.6f, YardColor.Berry);
        }
        p.Pop();
    }

    /// <summary>The twelve planting places of a bed.</summary>
    private static Vector2[] Positions(string type)
    {
        var places = new Vector2[Places];
        if (type == YardKinds.Flowers)
        {
            places[0] = new Vector2(80f, 58f);
            for (int i = 0; i < 4; i++)
                places[1 + i] = new Vector2(80f + 26f * Mathf.Cos(i * 1.571f + 0.78f), 58f + 19f * Mathf.Sin(i * 1.571f + 0.78f));
            for (int i = 0; i < 7; i++)
                places[5 + i] = new Vector2(80f + 56f * Mathf.Cos(i * 0.898f), 58f + 38f * Mathf.Sin(i * 0.898f));
            return places;
        }
        for (int i = 0; i < Places; i++)
        {
            if (type == YardKinds.Pots)
                places[i] = new Vector2(30f + (i / 2 % 3) * 50f + (i % 2 == 0 ? -8f : 8f), 36f + (i / 6) * 54f);
            else
                places[i] = new Vector2(28f + (i % 4) * 35f, 32f + (i / 4) * 30f);
        }
        return places;
    }
}
