using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Editor tool: dresses the DustLevel scene as "הגינה שלי" and builds the MainMenu scene.
/// It is safe to run again: it deletes what it built before and rebuilds it.
/// Menu: OralQuest / Build Garden.
/// </summary>
public static partial class GardenSceneBuilder
{
    private const string GardenFolder = "Assets/Garden";
    private const string MaterialsFolder = GardenFolder + "/Materials";
    private const string CatalogPath = GardenFolder + "/LevelCatalog.asset";
    private const string GameScenePath = "Assets/Scenes/DustLevel.unity";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string DustPrefabPath = "Assets/Prefabs/Dust.prefab";
    private const string WindPrefabPath = "Assets/Prefabs/Wind.prefab";
    private const string ShaderName = "Universal Render Pipeline/Lit";

    private static readonly string[] BuiltRoots = { "Garden", "GardenUI", "Controllers" };
    private static readonly string[] ObsoleteRoots = { "GameManager", "TreasureMap", "Canvas" };

    private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();

    [MenuItem("OralQuest/Build Garden")]
    public static void BuildAll()
    {
        EnsureFolders();
        LevelCatalog catalog = CreateCatalog();
        PrepareMaterials();
        ReskinPrefabs();
        BuildGameScene(catalog);
        BuildMenuScene();
        SetBuildSettings();
        BuildYardScene();
        AssetDatabase.SaveAssets();
        Debug.Log("Garden built.");
    }

    // ---------------------------------------------------------------- assets

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(GardenFolder)) AssetDatabase.CreateFolder("Assets", "Garden");
        if (!AssetDatabase.IsValidFolder(MaterialsFolder)) AssetDatabase.CreateFolder(GardenFolder, "Materials");
    }

    private static LevelCatalog CreateCatalog()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<LevelCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }
        // The catalog is the source of truth once it exists: only fill it when it is empty.
        if (catalog.levels.Count == 0) catalog.levels = LevelDefaults.Create();
        if (catalog.seedPool.Count == 0) catalog.seedPool = LevelDefaults.CreateSeedPool();
        EditorUtility.SetDirty(catalog);
        return catalog;
    }

    private static void PrepareMaterials()
    {
        Make("Sun", new Color(1f, 0.72f, 0.05f), 0f, new Color(0.35f, 0.2f, 0f));
        Make("SunHalo", new Color(1f, 0.85f, 0.3f), 0f, new Color(0.25f, 0.18f, 0f));
        Make("Cloud", new Color(1f, 1f, 1f), 0f, new Color(0.7f, 0.75f, 0.8f) * 0.4f);
        Make("HillFar", new Color(0.62f, 0.82f, 0.62f));
        Make("HillMid", new Color(0.5f, 0.76f, 0.46f));
        Make("Lawn", new Color(0.55f, 0.82f, 0.42f));
        Make("LawnDark", new Color(0.42f, 0.7f, 0.34f));
        Make("Soil", new Color(0.5f, 0.34f, 0.22f));
        Make("SoilEdge", new Color(0.33f, 0.21f, 0.13f));
        Make("Wood", new Color(0.78f, 0.58f, 0.36f));
        Make("WoodDark", new Color(0.55f, 0.38f, 0.22f));
        Make("Leaf", new Color(0.72f, 0.45f, 0.16f));
        Make("LeafLight", new Color(0.86f, 0.62f, 0.25f));
        Make("LeafDark", new Color(0.52f, 0.3f, 0.12f));
        Make("Breeze", new Color(0.85f, 0.95f, 1f), 0.6f, new Color(0.55f, 0.8f, 1f) * 0.8f);
        Make("Plant", new Color(0.3f, 0.65f, 0.3f));
        Make("Dress", new Color(0.93f, 0.55f, 0.45f));
        Make("Skin", new Color(0.96f, 0.78f, 0.65f));
        Make("Hair", new Color(0.88f, 0.88f, 0.9f));
        Make("Scarf", new Color(0.4f, 0.65f, 0.85f));
        Make("BirdBlue", new Color(0.35f, 0.65f, 0.95f));
        Make("BirdWing", new Color(0.2f, 0.45f, 0.8f));
        Make("Beak", new Color(1f, 0.65f, 0.15f));
        Make("Black", new Color(0.08f, 0.08f, 0.1f));
        Make("White", new Color(1f, 1f, 1f));
        Make("Pink", new Color(1f, 0.6f, 0.78f));
        Make("Yellow", new Color(1f, 0.85f, 0.25f));
        Make("Red", new Color(0.88f, 0.25f, 0.22f));
        Make("Rock", new Color(0.62f, 0.63f, 0.66f));
        Make("Metal", new Color(0.35f, 0.6f, 0.78f), 0.5f);
        Make("Clay", new Color(0.82f, 0.45f, 0.3f));
        Make("Water", new Color(0.5f, 0.78f, 0.95f), 0.8f);
    }

    private static void Make(string name, Color color, float smoothness = 0.15f, Color? emission = null)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(ShaderName));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);
        if (emission.HasValue)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission.Value);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        }
        EditorUtility.SetDirty(material);
        Materials[name] = material;
    }

    /// <summary>Dry leaves for the dust and a soft light for the breeze, keeping the A4 physics untouched.</summary>
    private static void ReskinPrefabs()
    {
        GameObject dust = PrefabUtility.LoadPrefabContents(DustPrefabPath);
        for (int i = dust.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(dust.transform.GetChild(i).gameObject);
        dust.GetComponent<Renderer>().sharedMaterial = Materials["Leaf"];

        // Small leaf pieces on top of the main lump. Parent scale is flat, so z is stretched.
        AddLeaf(dust.transform, new Vector3(-0.32f, 0.18f, -1.2f), new Vector3(0.55f, 0.35f, 1.4f), 25f, "LeafLight");
        AddLeaf(dust.transform, new Vector3(0.3f, 0.12f, -1.3f), new Vector3(0.5f, 0.32f, 1.4f), -30f, "LeafDark");
        AddLeaf(dust.transform, new Vector3(0.02f, -0.22f, -1.2f), new Vector3(0.6f, 0.32f, 1.4f), 8f, "LeafLight");
        AddLeaf(dust.transform, new Vector3(-0.05f, 0.28f, -1.5f), new Vector3(0.4f, 0.28f, 1.4f), -10f, "Leaf");
        PrefabUtility.SaveAsPrefabAsset(dust, DustPrefabPath);
        PrefabUtility.UnloadPrefabContents(dust);

        GameObject wind = PrefabUtility.LoadPrefabContents(WindPrefabPath);
        wind.GetComponent<Renderer>().sharedMaterial = Materials["Breeze"];
        PrefabUtility.SaveAsPrefabAsset(wind, WindPrefabPath);
        PrefabUtility.UnloadPrefabContents(wind);
    }

    private static void AddLeaf(Transform parent, Vector3 localPosition, Vector3 localScale, float zRotation, string material)
    {
        GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.DestroyImmediate(leaf.GetComponent<Collider>());
        leaf.name = "LeafPiece";
        leaf.transform.SetParent(parent, false);
        leaf.transform.localPosition = localPosition;
        leaf.transform.localScale = localScale;
        leaf.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
        leaf.GetComponent<Renderer>().sharedMaterial = Materials[material];
    }

    // ---------------------------------------------------------------- shared helpers

    internal static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 position,
        Vector3 scale, string material, float zRotation = 0f)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
        go.GetComponent<Renderer>().sharedMaterial = Materials[material];
        return go;
    }

    internal static Transform Group(Transform parent, string name, Vector3 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        return go.transform;
    }

    internal static void Set(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        Debug.Assert(property != null, target.GetType().Name + "." + field + " is missing");
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void SetString(Object target, string field, string value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).stringValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- the game scene

    private static void BuildGameScene(LevelCatalog catalog)
    {
        var scene = EditorSceneManager.OpenScene(GameScenePath);
        // Opening a scene unloads unused assets, so the catalog must be loaded again.
        catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
            if (System.Array.IndexOf(BuiltRoots, root.name) >= 0 || System.Array.IndexOf(ObsoleteRoots, root.name) >= 0)
                Object.DestroyImmediate(root);
        }

        Camera camera = Camera.main;
        ConfigureCamera(camera);
        ConfigureLight();

        var spawner = Object.FindFirstObjectByType<DustSpawner>();
        var detector = Object.FindFirstObjectByType<OralMovementDetector>();
        var windCaster = Object.FindFirstObjectByType<WindCaster>();
        SetPositions(spawner, "fallbackPositions", catalog.levels[1].leafPositions);

        Material breeze = Materials["Breeze"];
        windCaster.GetComponentInChildren<Renderer>().sharedMaterial = breeze;

        var garden = new GameObject("Garden").transform;
        BuildBackdrop(garden);
        BuildTrees(garden);
        BuildSoil(garden);
        Transform bird = BuildCharacters(garden);
        Transform decorations = BuildDecorations(garden);

        var controllers = new GameObject("Controllers");
        var loader = controllers.AddComponent<LevelLoader>();
        Set(loader, "catalog", catalog);
        Set(loader, "spawner", spawner);
        Set(loader, "decorationsRoot", decorations);

        var puzzle = controllers.AddComponent<SeedPuzzle>();
        Set(puzzle, "levelLoader", loader);
        Set(puzzle, "dustSpawner", spawner);

        var bloom = controllers.AddComponent<GardenBloom>();
        Set(bloom, "spawner", spawner);
        Set(bloom, "puzzle", puzzle);
        Set(bloom, "plantMaterial", Materials["Plant"]);

        var keeper = controllers.AddComponent<GardenKeeper>();
        Set(keeper, "spawner", spawner);
        Set(keeper, "puzzle", puzzle);
        Set(keeper, "plantMaterial", Materials["Plant"]);
        SetPositions(keeper, "slotPositions", GardenSlots());

        AddAmbient(controllers.transform);
        controllers.AddComponent<AudioSource>().playOnAwake = false;
        var chime = controllers.AddComponent<ChimePlayer>();
        Set(chime, "leafClip", Clip("leaves_rustle_1.wav"));
        Set(chime, "solvedClip", Clip("reward_jingle_sax16.ogg"));
        Set(chime, "spawner", spawner);
        Set(chime, "puzzle", puzzle);

        var reaction = bird.gameObject.AddComponent<BirdReaction>();
        Set(reaction, "spawner", spawner);

        BuildGameUi(loader, spawner, detector, puzzle, keeper);
        BuildChores(loader, detector);
        BuildBuilding(controllers.transform, puzzle);
        BuildTherapistAndMirror();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    /// <summary>Places for remembered flowers: a row along the bottom of the bed and a row along the top.</summary>
    private static Vector2[] GardenSlots()
    {
        const int PerRow = 8;
        const float Spacing = 0.8f;
        const float StartX = -2.8f;
        const float BottomY = -1.55f;
        const float TopY = 1.3f;
        const float TopShift = 0.4f;

        var slots = new List<Vector2>();
        for (int i = 0; i < PerRow; i++)
        {
            // Alternating rows, so the garden fills evenly from the first visits.
            slots.Add(new Vector2(StartX + i * Spacing, BottomY));
            slots.Add(new Vector2(StartX + TopShift + i * Spacing, TopY));
        }
        return slots.ToArray();
    }

    /// <summary>An object with the outdoor sounds (wind and birds).</summary>
    private const string SoundFolder = "Assets/Audio/CC0/";
    private const float AmbienceVolume = 0.2f;

    private static AudioClip Clip(string file) => AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + file);

    private static Object[] Clips(params string[] files) => System.Array.ConvertAll(files, file => (Object)Clip(file));

    /// <summary>Quiet birds, and nothing else, behind every scene.</summary>
    internal static void AddAmbient(Transform parent)
    {
        var ambient = new GameObject("Ambient sound");
        if (parent != null) ambient.transform.SetParent(parent, false);
        var source = ambient.AddComponent<AudioSource>();
        source.clip = Clip("ambience_birds_1.ogg");
        source.loop = true;
        source.volume = AmbienceVolume;
    }

    private static void SetPositions(Object target, string field, Vector2[] positions)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty array = serialized.FindProperty(field);
        array.arraySize = positions.Length;
        for (int i = 0; i < positions.Length; i++)
            array.GetArrayElementAtIndex(i).vector2Value = positions[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static readonly Color SkyColor = new Color(0.74f, 0.9f, 0.96f);

    private static void ConfigureCamera(Camera camera)
    {
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = SkyColor;
    }

    private static void ConfigureLight()
    {
        Light light = Object.FindFirstObjectByType<Light>();
        if (light == null) return;
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.87f);
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        light.shadows = LightShadows.None;
    }

    private static void SetBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(YardScenePath, true),
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
        };
    }
}
