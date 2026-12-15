using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One flower the player grew in an earlier visit: where it stands (slot) and its color.</summary>
[Serializable]
public struct SavedFlower
{
    public int slot;
    public float r;
    public float g;
    public float b;

    public Color Color => new Color(r, g, b);
}

/// <summary>
/// What the garden remembers between visits: the number of visits and the flowers that stay.
/// Flowers fill the free places (slots) in order; when all places are full the oldest flower
/// is replaced, so the garden never overflows. There is no data about the player, only flowers.
/// </summary>
[Serializable]
public class GardenMemory
{
    public int visits;
    public int nextSlot;
    public List<SavedFlower> flowers = new List<SavedFlower>();
    // Added later: old saves do not have it and keep the empty default.
    public GardenBuildData build = new GardenBuildData();

    /// <summary>The number the coming visit will have.</summary>
    public int NextVisitNumber => visits + 1;

    /// <summary>Records one finished visit that grew "count" flowers of the given color.</summary>
    public void AddVisit(Color color, int count, int slotCount)
    {
        if (slotCount < 1) throw new ArgumentOutOfRangeException(nameof(slotCount));

        visits++;
        for (int i = 0; i < count; i++)
        {
            int slot = nextSlot % slotCount;
            flowers.RemoveAll(flower => flower.slot == slot);
            flowers.Add(new SavedFlower { slot = slot, r = color.r, g = color.g, b = color.b });
            nextSlot = (slot + 1) % slotCount;
        }
    }

    public string ToJson() => JsonUtility.ToJson(this);

    /// <summary>Returns an empty memory when the text is missing or damaged.</summary>
    public static GardenMemory Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new GardenMemory();
        try
        {
            GardenMemory memory = JsonUtility.FromJson<GardenMemory>(json);
            if (memory == null || memory.flowers == null || memory.visits < 0) return new GardenMemory();
            if (memory.build == null) memory.build = new GardenBuildData();
            return memory;
        }
        catch (ArgumentException)
        {
            return new GardenMemory();
        }
    }
}
