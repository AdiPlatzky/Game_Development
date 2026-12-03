using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>Converts between heightmap cells (what the algorithms use) and world positions.</summary>
    public static class TerrainSpace
    {
        /// <summary>World position of a heightmap cell, with y on the ground surface.</summary>
        public static Vector3 CellToWorld(Terrain terrain, int resolution, Vector2 cell)
        {
            Vector3 size = terrain.terrainData.size;
            Vector3 origin = terrain.transform.position;
            float x = origin.x + cell.x / (resolution - 1) * size.x;
            float z = origin.z + cell.y / (resolution - 1) * size.z;
            return new Vector3(x, GroundY(terrain, x, z), z);
        }

        /// <summary>Height of the ground at a world x/z position.</summary>
        public static float GroundY(Terrain terrain, float x, float z)
        {
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }

        /// <summary>The same position with y moved onto the ground, plus an optional lift.</summary>
        public static Vector3 OnGround(Terrain terrain, Vector3 position, float lift)
        {
            return new Vector3(position.x, GroundY(terrain, position.x, position.z) + lift, position.z);
        }
    }
}
