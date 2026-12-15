using System;

/// <summary>A garden piece standing in a slot.</summary>
[Serializable]
public struct PlacedPiece
{
    public string pieceId;
    public int slot;
}
