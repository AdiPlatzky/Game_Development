using System.Collections.Generic;

/// <summary>The garden pieces in the order they are given.</summary>
public static class GardenPieceCatalog
{
    public static List<GardenPiece> Create()
    {
        return new List<GardenPiece>
        {
            new GardenPiece("path", "שביל"),
            new GardenPiece("fence", "גדר"),
            new GardenPiece("pond", "ברכה"),
            new GardenPiece("bench", "ספסל"),
            new GardenPiece("birdhouse", "בית ציפור"),
            new GardenPiece("greenhouse", "חממה"),
            new GardenPiece("tomatoes", "ערוגת עגבניות"),
            new GardenPiece("lantern", "פנס"),
        };
    }
}
