/// <summary>The ids that are written into the yard save, with their Hebrew names.</summary>
public static class YardKinds
{
    public const string Lettuce = "lettuce";
    public const string Flowers = "flowers";
    public const string Pots = "pots";

    public const string PathStone = "stone";
    public const string PathStraw = "straw";
    public const string PathGrass = "grass";

    public const string PotTree = "potTree";
    public const string PotFlower = "potFlower";
    public const string Logs = "logs";
    public const string BirdHouse = "house";
    public const string StrawBale = "straw";
    public const string Lamp = "lamp";

    public static readonly string[] Beds = { Lettuce, Flowers, Pots };
    public static readonly string[] BedNames = { "חסה", "פרחים", "אדניות" };
    public static readonly string[] Paths = { PathStone, PathStraw, PathGrass };
    public static readonly string[] PathNames = { "שביל אבן", "שביל קש", "שביל דשא" };
    public static readonly string[] Items = { PotTree, PotFlower, Logs, BirdHouse, StrawBale, Lamp };
    public static readonly string[] ItemNames =
        { "אדנית עם עץ", "אדנית פרחים", "בולי עץ", "בית ציפורים", "חבילת קש", "פנס קטן" };
}
