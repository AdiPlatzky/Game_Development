using System;
using System.Collections.Generic;

/// <summary>The saved form of a GardenBuild. Plain data that is embedded in the GardenMemory JSON.</summary>
[Serializable]
public class GardenBuildData
{
    public List<string> ownedIds = new List<string>();
    public List<PlacedPiece> placed = new List<PlacedPiece>();
}
