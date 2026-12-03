using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>Turns a heightmap and an alphamap into a real Unity Terrain with a collider.</summary>
    public static class TerrainFactory
    {
        public static Terrain Create(float[,] heights, float[,,] alphamap, TerrainLayer[] layers,
            TerrainScale scale, Material material, Transform parent)
        {
            var data = new TerrainData
            {
                heightmapResolution = HeightGrid.Columns(heights),
                size = new Vector3(scale.widthMeters, scale.heightMeters, scale.depthMeters)
            };
            data.SetHeights(0, 0, heights);
            data.terrainLayers = layers;
            data.alphamapResolution = alphamap.GetLength(0);
            data.SetAlphamaps(0, 0, alphamap);

            GameObject root = Terrain.CreateTerrainGameObject(data);
            root.name = "Garden Terrain";
            root.transform.SetParent(parent, false);
            // Center the terrain on the origin so the garden is symmetric around (0, 0).
            root.transform.position = new Vector3(-scale.widthMeters / 2f, 0f, -scale.depthMeters / 2f);

            var terrain = root.GetComponent<Terrain>();
            if (material != null)
                terrain.materialTemplate = material;
            return terrain;
        }
    }
}
