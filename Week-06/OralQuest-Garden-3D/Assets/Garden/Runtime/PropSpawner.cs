using System.Collections.Generic;
using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>Creates the prefabs for the props that <see cref="PropPlacer"/> chose.</summary>
    public sealed class PropSpawner
    {
        private readonly Dictionary<PropKind, GameObject[]> prefabs;

        public PropSpawner(GameObject[] trees, GameObject[] bushes, GameObject[] flowers, GameObject[] rocks)
        {
            prefabs = new Dictionary<PropKind, GameObject[]>
            {
                { PropKind.Tree, trees },
                { PropKind.Bush, bushes },
                { PropKind.Flower, flowers },
                { PropKind.Rock, rocks }
            };
        }

        /// <returns>How many objects were created.</returns>
        public int Spawn(IReadOnlyList<PropInstance> props, Terrain terrain, int resolution, Transform parent)
        {
            int created = 0;
            foreach (PropInstance prop in props)
            {
                GameObject[] options = prefabs[prop.Kind];
                if (options == null || options.Length == 0)
                    continue;
                GameObject prefab = options[prop.Variant % options.Length];
                Vector3 position = TerrainSpace.CellToWorld(terrain, resolution, prop.Position);
                GameObject instance = Object.Instantiate(prefab, position, Quaternion.Euler(0f, prop.YawDegrees, 0f), parent);
                instance.transform.localScale *= prop.Scale;
                created++;
            }
            return created;
        }
    }
}
