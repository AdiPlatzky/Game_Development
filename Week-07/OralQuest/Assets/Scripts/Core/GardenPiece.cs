using System;

/// <summary>One thing the player can build in the garden.</summary>
[Serializable]
public class GardenPiece
{
    public string id = "";
    public string displayName = "";

    public GardenPiece() { }

    public GardenPiece(string id, string displayName)
    {
        this.id = id;
        this.displayName = displayName;
    }
}
