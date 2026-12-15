using System.Collections.Generic;
using UnityEngine;

/// <summary>Holds the levels shown in the menu. It is created by the editor menu OralQuest.</summary>
[CreateAssetMenu(fileName = "LevelCatalog", menuName = "OralQuest/Level Catalog")]
public class LevelCatalog : ScriptableObject
{
    public List<LevelDefinition> levels = new List<LevelDefinition>();
    public List<SeedKind> seedPool = new List<SeedKind>();
}
