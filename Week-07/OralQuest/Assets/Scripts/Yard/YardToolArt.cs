/// <summary>
/// The tools, drawn around the hand that holds them: the handle goes along x, y points down. The second
/// painter is for a part that moves by itself (the other half of the shears).
/// </summary>
public static class YardToolArt
{
    public static void Draw(YardPainter p, YardPainter second, GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Soil:
                p.Line(-18f, 0f, 30f, 0f, 4f, YardColor.WoodDark);
                p.Polygon(YardColor.Metal, 27f, -2f, 33f, -2f, 35f, 13f, 27f, 13f);
                break;
            case GardeningStage.Holes:
                p.Line(-8f, 0f, 20f, 0f, 5f, YardColor.WoodDark);
                p.Polygon(YardColor.Metal, 20f, -4f, 30f, 0f, 20f, 4f);
                p.Line(-8f, -5f, -8f, 5f, 4f, YardColor.Wood);
                break;
            case GardeningStage.FeedDuck:
                // A piece of bread, held out in front of the fingers.
                p.Ellipse(8f, 0f, 7f, 5.5f, YardColor.WoodLight);
                p.Ellipse(9f, -1f, 4.5f, 3.2f, YardColor.Seed);
                break;
            case GardeningStage.Sow:
                p.Ellipse(1f, 4f, 9f, 11f, YardColor.WoodLight);
                p.Line(-6f, -5f, 8f, -5f, 3f, YardColor.WoodDark);
                p.Circle(-2f, -7f, 2.6f, YardColor.Seed);
                p.Circle(4f, -7f, 2.6f, YardColor.Seed);
                break;
            case GardeningStage.Water:
                p.Line(-2f, -4f, 14f, -4f, 3f, YardColor.Overalls);
                p.Box(-4f, -2f, 22f, 17f, YardColor.Overalls);
                p.Line(16f, 8f, 32f, -5f, 4f, YardColor.Overalls);
                p.Ellipse(33f, -6f, 3f, 6f, YardColor.Metal, 50f);
                break;
            case GardeningStage.Prune:
                p.Line(0f, 0f, 24f, 0f, 3.5f, YardColor.Metal);
                p.Circle(-3f, 0f, 5f, YardColor.Red);
                second.Line(0f, 0f, 24f, 0f, 3.5f, YardColor.Metal);
                second.Circle(-3f, 0f, 5f, YardColor.Red);
                break;
            case GardeningStage.Sweep:
                p.Line(-20f, 0f, 28f, 0f, 4f, YardColor.WoodDark);
                p.Polygon(YardColor.PathStraw, 25f, -4f, 40f, -10f, 40f, 12f, 25f, 4f);
                p.Line(27f, -5f, 27f, 5f, 4f, YardColor.Red);
                break;
            case GardeningStage.Firm:
                p.Line(-8f, 0f, 20f, 0f, 5f, YardColor.WoodDark);
                p.Box(20f, -11f, 7f, 22f, YardColor.Wood);
                break;
            case GardeningStage.TreeRight:
            case GardeningStage.TreeLeft:
                // A coil of rope.
                p.Circle(3f, 0f, 9f, YardColor.PathStraw);
                p.Circle(3f, 0f, 4f, YardColor.WoodDark);
                p.Line(10f, 4f, 20f, 9f, 2.5f, YardColor.PathStraw);
                break;
            case GardeningStage.Design:
                p.Polygon(YardColor.Clay, -11f, -10f, 11f, -10f, 7f, 8f, -7f, 8f);
                p.Box(-13f, -14f, 26f, 5f, YardColor.ClayLight);
                p.Ellipse(0f, -17f, 12f, 5f, YardColor.Leaf);
                p.Circle(-5f, -21f, 5f, YardColor.FlowerPink);
                p.Circle(5f, -22f, 5f, YardColor.FlowerPurple);
                break;
        }
    }
}
