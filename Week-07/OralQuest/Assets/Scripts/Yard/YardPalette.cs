using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The colors of the yard. The builder makes one material for each, in this order.</summary>
public enum YardColor
{
    Lawn, LawnDark, LawnLight, Tuft, Fence, FenceDark,
    SoilDry, SoilTurned, SoilWet, SoilLine, Hole, HoleRim, Seed,
    Wood, WoodDark, WoodLight,
    Stone, StoneDark, Pebble,
    Clay, ClayLight,
    Leaf, LeafMid, LeafLight, LettuceRed, LettuceRedLight,
    FlowerPink, FlowerOrange, FlowerPurple, White, FlowerCenter, Berry,
    AutumnOrange, AutumnYellow, AutumnRed,
    Orange, Lemon,
    PathStone, PathStoneDark, PathStraw, PathStrawDark, PathGrass, PathGrassDot,
    Water, WaterLight, Drip,
    Skin, Hair, Dress, Scarf, Shirt, Overalls, Pants, Hat, HatLight, Red, Beak, Black, Cheek, Metal,
    // Lights keep their color in the evening.
    LampGlow, Glass, Sun, SunHalo, Moon, Cloud,
}

/// <summary>
/// The materials of the yard for this run. They are copies, so tinting them for the evening never
/// changes the assets.
/// </summary>
public sealed class YardPalette : IDisposable
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private readonly List<Material> copies = new List<Material>();

    public YardPalette(Material[] sources, Color tint)
    {
        foreach (Material source in sources)
        {
            var copy = new Material(source);
            if (copies.Count < (int)YardColor.LampGlow)
                copy.SetColor(BaseColorId, copy.GetColor(BaseColorId) * tint);
            copies.Add(copy);
        }
    }

    public Material Get(YardColor color) => copies[(int)color];

    public void Dispose()
    {
        foreach (Material copy in copies) UnityEngine.Object.Destroy(copy);
        copies.Clear();
    }
}
