using System.IO;
using Garden.Runtime;
using UnityEditor;
using UnityEngine;

namespace Garden.Editor
{
    /// <summary>
    /// Editor-only. Creates the textures, materials and prefabs of the garden from Unity primitives,
    /// so the project needs no downloaded art. Safe to run again: existing assets are overwritten.
    /// </summary>
    public static class GardenAssetBuilder
    {
        public const string Root = "Assets/Garden/Generated";
        private const int TextureSize = 128;
        private const float GroundTileMeters = 9f;
        private const int BedFlowerCount = 55;
        private const float BedFlowerRadius = 3.2f;
        private const int BedStoneCount = 18;
        private const float BedStoneRadius = 3.75f;
        private const int BedSeed = 7;

        // Palette: soft greens, warm wood, pastel flowers.
        private static readonly Color Grass = Hex("#86B56A");
        private static readonly Color GrassDark = Hex("#5E9A52");
        private static readonly Color Sand = Hex("#E2CBA0");
        private static readonly Color SandDark = Hex("#C9AE7F");
        private static readonly Color Stone = Hex("#9A9A94");
        private static readonly Color StoneDark = Hex("#6E6E6A");

        public static TerrainLayer[] Layers;
        public static Material TerrainMaterial;
        public static GameObject[] Trees, Bushes, Flowers, Rocks;
        public static GameObject Gate, Bed, Bird, Gardener;

        public static void BuildAll()
        {
            EnsureFolder(Root);
            EnsureFolder(Root + "/Textures");
            EnsureFolder(Root + "/Materials");
            EnsureFolder(Root + "/Prefabs");

            Layers = new[]
            {
                MakeLayer("Grass", Grass, GrassDark, 5f),
                MakeLayer("Path", Sand, SandDark, 9f),
                MakeLayer("Rock", Stone, StoneDark, 6f)
            };
            TerrainMaterial = MakeTerrainMaterial();

            Material trunk = Mat("Trunk", Hex("#8B6B4A"));
            Material leafA = Mat("LeafA", Hex("#5FA55A"));
            Material leafB = Mat("LeafB", Hex("#7CBB6A"));
            Material pine = Mat("Pine", Hex("#3F8A55"));
            Material bush = Mat("Bush", Hex("#68AE62"));
            Material stem = Mat("Stem", Hex("#4F9A4B"));
            Material rockMat = Mat("RockMat", Hex("#98978F"));
            Material rockMat2 = Mat("RockMat2", Hex("#80807A"));
            Material wood = Mat("Wood", Hex("#A27B4F"));
            Material soil = Mat("Soil", Hex("#6B4A32"));
            Material yellow = Mat("FlowerYellow", Hex("#FFD84A"));
            Material[] blooms =
            {
                Mat("FlowerPink", Hex("#F27BA5")), Mat("FlowerWhite", Hex("#FFF6EA")),
                Mat("FlowerPurple", Hex("#A98BE0")), Mat("FlowerOrange", Hex("#FFA45C"))
            };

            Trees = new[] { TreeRound(trunk, leafA, leafB), TreeTall(trunk, pine) };
            Bushes = new[] { BushPrefab("Bush_A", bush, 1.2f), BushPrefab("Bush_B", leafB, 0.9f) };
            Flowers = new GameObject[blooms.Length];
            for (int i = 0; i < blooms.Length; i++)
                Flowers[i] = FlowerPrefab("Flower_" + i, stem, blooms[i], yellow);
            Rocks = new[]
            {
                RockPrefab("Rock_A", rockMat, new Vector3(1.7f, 1f, 1.3f), 0f),
                RockPrefab("Rock_B", rockMat2, new Vector3(1.1f, 0.8f, 1.9f), 35f)
            };
            Gate = GatePrefab(wood, blooms[0]);
            Bed = BedPrefab(soil, stem, wood, Flowers, yellow);
            Bird = BirdPrefab();
            Gardener = GardenerPrefab();
            AssetDatabase.SaveAssets();
        }

        // ------------------------------------------------------------ textures and materials

        private static TerrainLayer MakeLayer(string name, Color a, Color b, float noiseScale)
        {
            string texturePath = $"{Root}/Textures/{name}.png";
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float coarse = TileableNoise(x, y, noiseScale);
                    float fine = TileableNoise(x, y, noiseScale * 4f);
                    float t = Mathf.Clamp01(coarse * 0.7f + fine * 0.3f);
                    texture.SetPixel(x, y, Color.Lerp(a, b, t));
                }
            }
            File.WriteAllBytes(texturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();

            string layerPath = $"{Root}/Textures/{name}.terrainlayer";
            var layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(layerPath);
            if (layer == null)
            {
                layer = new TerrainLayer();
                AssetDatabase.CreateAsset(layer, layerPath);
            }
            layer.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            layer.tileSize = new Vector2(GroundTileMeters, GroundTileMeters);
            layer.smoothness = 0f;
            layer.metallic = 0f;
            EditorUtility.SetDirty(layer);
            return layer;
        }

        /// <summary>Perlin noise that repeats at the texture edge, so the ground has no visible seams.</summary>
        private static float TileableNoise(int x, int y, float scale)
        {
            float u = x / (float)TextureSize;
            float v = y / (float)TextureSize;
            float a = Mathf.PerlinNoise(u * scale, v * scale);
            float b = Mathf.PerlinNoise((u - 1f) * scale, v * scale);
            float c = Mathf.PerlinNoise(u * scale, (v - 1f) * scale);
            float d = Mathf.PerlinNoise((u - 1f) * scale, (v - 1f) * scale);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        private static Material MakeTerrainMaterial()
        {
            string path = Root + "/Materials/Terrain.mat";
            Shader shader = Shader.Find("Nature/Terrain/Standard") ?? Shader.Find("Nature/Terrain/Diffuse");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = shader;
            EditorUtility.SetDirty(material);
            return material;
        }

        public static Material Mat(string name, Color color, float smoothness = 0.12f)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            material.SetFloat("_Glossiness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        // ------------------------------------------------------------ prefabs

        private static GameObject TreeRound(Material trunk, Material leafA, Material leafB)
        {
            var root = new GameObject("Tree_Round");
            Part(root, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.3f, 0f), new Vector3(0.5f, 1.3f, 0.5f), trunk, true);
            Part(root, PrimitiveType.Sphere, "Crown", new Vector3(0f, 3.2f, 0f), new Vector3(3.2f, 2.8f, 3.2f), leafA);
            Part(root, PrimitiveType.Sphere, "CrownTop", new Vector3(0.6f, 4.2f, 0.2f), new Vector3(2.1f, 1.9f, 2.1f), leafB);
            return Save(root);
        }

        private static GameObject TreeTall(Material trunk, Material pine)
        {
            var root = new GameObject("Tree_Tall");
            Part(root, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 1.1f, 0f), new Vector3(0.45f, 1.1f, 0.45f), trunk, true);
            Part(root, PrimitiveType.Sphere, "Tier1", new Vector3(0f, 2.3f, 0f), new Vector3(2.8f, 1.7f, 2.8f), pine);
            Part(root, PrimitiveType.Sphere, "Tier2", new Vector3(0f, 3.5f, 0f), new Vector3(2.1f, 1.6f, 2.1f), pine);
            Part(root, PrimitiveType.Sphere, "Tier3", new Vector3(0f, 4.6f, 0f), new Vector3(1.3f, 1.5f, 1.3f), pine);
            return Save(root);
        }

        private static GameObject BushPrefab(string name, Material leaf, float size)
        {
            var root = new GameObject(name);
            Part(root, PrimitiveType.Sphere, "Main", new Vector3(0f, 0.45f * size, 0f), new Vector3(1.4f, 1f, 1.4f) * size, leaf);
            Part(root, PrimitiveType.Sphere, "Side", new Vector3(0.55f * size, 0.3f * size, 0.2f), new Vector3(0.9f, 0.7f, 0.9f) * size, leaf);
            return Save(root);
        }

        private static GameObject FlowerPrefab(string name, Material stem, Material bloom, Material center)
        {
            var root = new GameObject(name);
            Part(root, PrimitiveType.Cylinder, "Stem", new Vector3(0f, 0.32f, 0f), new Vector3(0.07f, 0.32f, 0.07f), stem);
            Part(root, PrimitiveType.Sphere, "Bloom", new Vector3(0f, 0.68f, 0f), new Vector3(0.45f, 0.2f, 0.45f), bloom);
            Part(root, PrimitiveType.Sphere, "Center", new Vector3(0f, 0.74f, 0f), new Vector3(0.18f, 0.12f, 0.18f), center);
            return Save(root);
        }

        private static GameObject RockPrefab(string name, Material rock, Vector3 size, float yaw)
        {
            var root = new GameObject(name);
            GameObject part = Part(root, PrimitiveType.Sphere, "Rock", new Vector3(0f, size.y * 0.3f, 0f), size, rock, true);
            part.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            return Save(root);
        }

        private static GameObject GatePrefab(Material wood, Material bloom)
        {
            var root = new GameObject("Gate");
            const float halfSpan = 2.7f;
            const float postHeight = 3.3f;
            Part(root, PrimitiveType.Cube, "PostLeft", new Vector3(-halfSpan, postHeight / 2f, 0f), new Vector3(0.4f, postHeight, 0.4f), wood, true);
            Part(root, PrimitiveType.Cube, "PostRight", new Vector3(halfSpan, postHeight / 2f, 0f), new Vector3(0.4f, postHeight, 0.4f), wood, true);
            Part(root, PrimitiveType.Cube, "Beam", new Vector3(0f, postHeight, 0f), new Vector3(halfSpan * 2f + 0.8f, 0.4f, 0.45f), wood);
            for (int i = 0; i < 7; i++)
            {
                float x = Mathf.Lerp(-halfSpan, halfSpan, i / 6f);
                Part(root, PrimitiveType.Sphere, "Blossom" + i, new Vector3(x, postHeight + 0.3f, 0f), new Vector3(0.45f, 0.4f, 0.45f), bloom);
            }
            return Save(root);
        }

        private static GameObject BedPrefab(Material soil, Material stem, Material wood, GameObject[] flowers, Material yellow)
        {
            var root = new GameObject("FlowerBed");
            Part(root, PrimitiveType.Cylinder, "Soil", new Vector3(0f, 0.06f, 0f), new Vector3(BedStoneRadius * 2f, 0.06f, BedStoneRadius * 2f), soil);
            for (int i = 0; i < BedStoneCount; i++)
            {
                float angle = i / (float)BedStoneCount * Mathf.PI * 2f;
                GameObject stone = Part(root, PrimitiveType.Sphere, "Stone" + i,
                    new Vector3(Mathf.Cos(angle) * BedStoneRadius, 0.15f, Mathf.Sin(angle) * BedStoneRadius),
                    new Vector3(0.9f, 0.45f, 0.7f), Mat("BedStone", Hex("#B9B3A6")));
                stone.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            }
            var random = new System.Random(BedSeed);
            for (int i = 0; i < BedFlowerCount; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float radius = Mathf.Sqrt((float)random.NextDouble()) * BedFlowerRadius;
                var flower = (GameObject)PrefabUtility.InstantiatePrefab(flowers[random.Next(flowers.Length)], root.transform);
                flower.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, 0.1f, Mathf.Sin(angle) * radius);
                flower.transform.localScale = Vector3.one * Mathf.Lerp(1.1f, 1.9f, (float)random.NextDouble());
                flower.transform.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
            }
            // One tall sunflower in the middle: the thing the player walks toward.
            Part(root, PrimitiveType.Cylinder, "SunflowerStem", new Vector3(0f, 1.4f, 0f), new Vector3(0.14f, 1.4f, 0.14f), stem);
            Part(root, PrimitiveType.Sphere, "SunflowerPetals", new Vector3(0f, 2.9f, 0f), new Vector3(1.4f, 0.3f, 1.4f), yellow);
            Part(root, PrimitiveType.Sphere, "SunflowerCenter", new Vector3(0f, 3.0f, 0f), new Vector3(0.7f, 0.25f, 0.7f), Mat("SunflowerCenter", Hex("#6B4423")));
            root.AddComponent<GoalBed>();
            return Save(root);
        }

        private static GameObject BirdPrefab()
        {
            Material body = Mat("BirdBody", Hex("#5BB6E6"), 0.3f);
            Material belly = Mat("BirdBelly", Hex("#F7EFD8"), 0.3f);
            Material beak = Mat("BirdBeak", Hex("#FFA03C"));
            Material dark = Mat("BirdWing", Hex("#3C8FC4"));
            var root = new GameObject("Bird");
            Part(root, PrimitiveType.Sphere, "Body", new Vector3(0f, 0.25f, 0f), new Vector3(0.5f, 0.45f, 0.75f), body);
            Part(root, PrimitiveType.Sphere, "Belly", new Vector3(0f, 0.15f, 0.05f), new Vector3(0.38f, 0.3f, 0.55f), belly);
            Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 0.5f, 0.38f), new Vector3(0.34f, 0.32f, 0.34f), body);
            Part(root, PrimitiveType.Cube, "Beak", new Vector3(0f, 0.47f, 0.6f), new Vector3(0.09f, 0.08f, 0.2f), beak);
            Part(root, PrimitiveType.Cube, "Tail", new Vector3(0f, 0.28f, -0.5f), new Vector3(0.22f, 0.05f, 0.4f), dark);
            Transform left = WingPivot(root, "WingLeft", -0.2f, -0.3f, dark);
            Transform right = WingPivot(root, "WingRight", 0.2f, 0.3f, dark);
            var controller = root.AddComponent<BirdController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("leftWing").objectReferenceValue = left;
            serialized.FindProperty("rightWing").objectReferenceValue = right;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return Save(root);
        }

        private static Transform WingPivot(GameObject root, string name, float x, float wingOffset, Material material)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(x, 0.38f, 0f);
            Part(pivot.gameObject, PrimitiveType.Cube, "Wing", new Vector3(wingOffset, 0f, 0f), new Vector3(0.6f, 0.04f, 0.35f), material);
            return pivot;
        }

        private static GameObject GardenerPrefab()
        {
            var root = new GameObject("Gardener");
            Material shirt = Mat("GardenerShirt", Hex("#7FB86A"));
            Material skin = Mat("GardenerSkin", Hex("#F0C9A0"));
            Material straw = Mat("GardenerHat", Hex("#EBCB78"));
            Material trousers = Mat("GardenerTrousers", Hex("#6F7FA8"));
            Part(root, PrimitiveType.Capsule, "Body", new Vector3(0f, 1.0f, 0f), new Vector3(0.7f, 0.6f, 0.7f), shirt);
            Part(root, PrimitiveType.Capsule, "Legs", new Vector3(0f, 0.4f, 0f), new Vector3(0.55f, 0.4f, 0.55f), trousers);
            Part(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.65f, 0f), new Vector3(0.45f, 0.45f, 0.45f), skin);
            Part(root, PrimitiveType.Cylinder, "HatBrim", new Vector3(0f, 1.83f, 0f), new Vector3(0.95f, 0.025f, 0.95f), straw);
            Part(root, PrimitiveType.Cylinder, "HatTop", new Vector3(0f, 1.92f, 0f), new Vector3(0.5f, 0.09f, 0.5f), straw);
            return Save(root);
        }

        // ------------------------------------------------------------ helpers

        private static GameObject Part(GameObject parent, PrimitiveType type, string name, Vector3 localPosition,
            Vector3 localScale, Material material, bool keepCollider = false)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent.transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            if (!keepCollider)
                Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        private static GameObject Save(GameObject root)
        {
            string path = $"{Root}/Prefabs/{root.name}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static Color Hex(string html)
        {
            ColorUtility.TryParseHtmlString(html, out Color color);
            return color;
        }
    }
}
