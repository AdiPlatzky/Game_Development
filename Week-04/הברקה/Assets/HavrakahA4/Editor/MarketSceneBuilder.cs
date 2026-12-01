#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor-only: builds the "market theft" level on top of a copy of the hamlet sample scene.
/// Existing scenes are never modified.
/// Depends on the prefabs in Assets/Scenes: the sample scene's houses and props point to them.
/// </summary>
public static partial class MarketSceneBuilder
{
    public const string ScenePath = "Assets/HavrakahA4/Scenes/H01_MarketTheft.unity";
    private const string Pack = "Assets/MedievalEnvironmentPack/";
    private const string SourceScene = Pack + "Samples/URP/URPScene.unity";
    private const string MaterialFolder = "Assets/HavrakahA4/Materials/Market";

    [MenuItem("Havrakah A4/Build market theft scene")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play mode", "Exit Play mode first.", "OK");
            return;
        }
        if (!Application.isBatchMode)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Rebuild the market scene?",
                    "Manual changes in H01_MarketTheft will be replaced.", "Rebuild", "Cancel")) return;
        }

        Directory.CreateDirectory(MaterialFolder);
        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        AssetDatabase.Refresh();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AssetDatabase.DeleteAsset(ScenePath);
        if (!AssetDatabase.CopyAsset(SourceScene, ScenePath))
        {
            Debug.LogError("Could not copy the sample scene: " + SourceScene);
            return;
        }
        Scene scene = EditorSceneManager.OpenScene(ScenePath);

        PrepareEnvironment(scene);
        BuildGameplay();
        EditorSceneManager.SaveScene(scene);
        RegisterForBuild();
        SharpenRendering();
        AssetDatabase.SaveAssets();
        Debug.Log("Market scene ready: " + ScenePath);
        if (!Application.isBatchMode)
            EditorUtility.DisplayDialog("Market scene ready", "Press Play to try it.", "OK");
    }

    /// <summary>The Web build uses the mobile render asset, which renders at reduced resolution.</summary>
    private static void SharpenRendering()
    {
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
            "Assets/Settings/Mobile_RPAsset.asset");
        if (asset == null) return;
        asset.renderScale = 1f;
        asset.msaaSampleCount = 4;
        EditorUtility.SetDirty(asset);
    }

    private static void RegisterForBuild()
    {
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        scenes.AddRange(EditorBuildSettings.scenes.Where(s => s.path != ScenePath)
            .Select(s => new EditorBuildSettingsScene(s.path, false)));
        EditorBuildSettings.scenes = scenes.ToArray();
        // Lets the Web build load on hosts that do not send compression headers (itch.io included).
        PlayerSettings.WebGL.decompressionFallback = true;
    }

    // ---------------------------------------------------------------- environment

    private static void PrepareEnvironment(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.name == "Hero Camera") Object.DestroyImmediate(root);

        var props = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Where(t => t.name.StartsWith("SM_") && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
            .Select(t => t.gameObject).ToList();

        // The house prefab carries leftover market objects from an earlier draft; hide them.
        foreach (GameObject prop in props)
            foreach (Transform child in prop.GetComponentsInChildren<Transform>(true))
                if (child.name.StartsWith("Market_") && child.gameObject != prop ||
                    child.name.StartsWith("Stall_") || child.name.StartsWith("Jewelry_"))
                    child.gameObject.SetActive(false);

        foreach (GameObject prop in props)
        {
            // The well moves aside so the suspects are visible from the starting point.
            if (prop.name == "SM_Well") prop.transform.position = new Vector3(-4.7f, 0f, 3.3f);
            if (prop.name == "SM_Bucket (1)") prop.transform.position = new Vector3(-4.7f, 1.2f, 3.3f);
            // The crates would hide the alarm bell from the starting point.
            if (prop.name == "SM_Crate (1)") prop.transform.position = new Vector3(6.2f, 0f, 1.6f);
            if (prop.name == "SM_Crate (2)") prop.transform.position = new Vector3(6.2f, 0.8f, 1.6f);
            // These bushes stand where the bell lane and the stall are built.
            if (prop.name == "SM_Bush (2)" || prop.name == "SM_Bush") { prop.SetActive(false); continue; }
            string n = prop.name;
            if (n.StartsWith("SM_Grass") || n.StartsWith("SM_Flowers") || n.StartsWith("SM_Bush") ||
                n.StartsWith("SM_Door")) continue;
            if (n.StartsWith("SM_Tree_Oak") || n.StartsWith("SM_Tree_Pine"))
            {
                var trunk = prop.AddComponent<CapsuleCollider>();
                trunk.radius = 0.35f; trunk.height = 4f; trunk.center = new Vector3(0f, 2f, 0f);
            }
            else FitBox(prop);
        }

        var sky = new Material(Shader.Find("Skybox/Procedural"));
        string skyPath = MaterialFolder + "/Sky.mat";
        AssetDatabase.DeleteAsset(skyPath);
        AssetDatabase.CreateAsset(sky, skyPath);
        sky.SetColor("_SkyTint", new Color(0.55f, 0.65f, 0.75f));
        sky.SetColor("_GroundColor", new Color(0.42f, 0.55f, 0.36f));
        sky.SetFloat("_AtmosphereThickness", 0.8f);
        sky.SetFloat("_Exposure", 1.15f);
        RenderSettings.skybox = sky;
        // Soft warm haze hides the edge of the world.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.74f, 0.8f, 0.8f);
        RenderSettings.fogStartDistance = 16f;
        RenderSettings.fogEndDistance = 55f;
        BuildSurroundings();

        GameObject ground = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .First(t => t.name.StartsWith("Scene_Hamlet_Ground")).gameObject;
        foreach (MeshFilter mesh in ground.GetComponentsInChildren<MeshFilter>())
            mesh.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh.sharedMesh;

        // Invisible walls keep the player inside the village.
        var bounds = new GameObject("Boundary Walls");
        Wall(bounds, new Vector3(0f, 2f, -10f), new Vector3(30f, 4f, 0.5f));
        Wall(bounds, new Vector3(0f, 2f, 13f), new Vector3(30f, 4f, 0.5f));
        Wall(bounds, new Vector3(-13f, 2f, 1.5f), new Vector3(0.5f, 4f, 23f));
        Wall(bounds, new Vector3(13f, 2f, 1.5f), new Vector3(0.5f, 4f, 23f));
    }

    private static void BuildSurroundings()
    {
        var surroundings = new GameObject("Surroundings");
        Shape(surroundings, "Far Meadow", PrimitiveType.Plane, new Vector3(0f, -0.12f, 0f),
            new Vector3(18f, 1f, 18f), PackMaterial("Mat_Grass"));
        var pine = AssetDatabase.LoadAssetAtPath<GameObject>(Pack + "Prefabs/URP/SM_Tree_Pine.prefab");
        var oak = AssetDatabase.LoadAssetAtPath<GameObject>(Pack + "Prefabs/URP/SM_Tree_Oak.prefab");
        if (pine == null || oak == null) return;
        // Two uneven rings of trees close the horizon around the village.
        var random = new System.Random(7);
        for (int i = 0; i < 90; i++)
        {
            float angle = i / 90f * Mathf.PI * 4f;
            float radius = (i < 45 ? 18f : 24f) + (float)random.NextDouble() * 4f;
            var tree = (GameObject)PrefabUtility.InstantiatePrefab(i % 3 == 0 ? oak : pine);
            tree.transform.SetParent(surroundings.transform, false);
            tree.transform.position = new Vector3(Mathf.Cos(angle) * radius, -0.1f,
                Mathf.Sin(angle) * radius + 1.5f);
            tree.transform.rotation = Quaternion.Euler(0f, random.Next(360), 0f);
            tree.transform.localScale *= 0.9f + (float)random.NextDouble() * 0.7f;
        }
    }

    private static void Wall(GameObject parent, Vector3 position, Vector3 size)
    {
        var wall = new GameObject("Wall");
        wall.transform.SetParent(parent.transform);
        wall.transform.position = position;
        wall.AddComponent<BoxCollider>().size = size;
    }

    private static void FitBox(GameObject prop)
    {
        var local = new Bounds();
        bool first = true;
        foreach (MeshFilter filter in prop.GetComponentsInChildren<MeshFilter>())
        {
            Matrix4x4 toProp = prop.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            Bounds mesh = filter.sharedMesh.bounds;
            for (int corner = 0; corner < 8; corner++)
            {
                var sign = new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1,
                    (corner & 4) == 0 ? -1 : 1);
                Vector3 point = toProp.MultiplyPoint3x4(mesh.center + Vector3.Scale(mesh.extents, sign));
                if (first) { local = new Bounds(point, Vector3.zero); first = false; }
                else local.Encapsulate(point);
            }
        }
        if (first) return;
        var box = prop.AddComponent<BoxCollider>();
        box.center = local.center;
        box.size = local.size;
    }

    // ---------------------------------------------------------------- gameplay

    private static void BuildGameplay()
    {
        var game = new GameObject("Game");
        var puzzle = Child(game, "PuzzleState", Vector3.zero).AddComponent<A4PuzzleState>();

        // Player: a kinematic CharacterController with the camera as its eyes.
        GameObject player = Child(game, "Player", new Vector3(-0.4f, 0.1f, -6.6f));
        var body = player.AddComponent<CharacterController>();
        body.height = 1.8f; body.center = new Vector3(0f, 0.9f, 0f);
        body.radius = 0.32f; body.stepOffset = 0.3f; body.slopeLimit = 45f;
        GameObject eyes = Child(player, "Main Camera", Vector3.zero);
        eyes.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        eyes.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);
        eyes.tag = "MainCamera";
        var camera = eyes.AddComponent<Camera>();
        camera.nearClipPlane = 0.08f;
        camera.fieldOfView = 66f;
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        eyes.AddComponent<AudioListener>();
        var explorer = player.AddComponent<A4Explorer>();
        explorer.Configure(eyes.transform);
        Set(explorer, "lockCursorOnStart", false);
        var interactor = eyes.AddComponent<A4ClueInteractor>();
        Set(interactor, "aimTolerance", 0.4f);
        Set(interactor, "reach", 4f);

        A4BellCollision bell = BuildBellMachine(game, puzzle);
        BuildStall(game, puzzle);
        BuildEvidence(game, puzzle);
        BuildSuspects(game, puzzle, bell);
        BuildInterface(puzzle, interactor);
    }

    private static A4BellCollision BuildBellMachine(GameObject game, A4PuzzleState puzzle)
    {
        GameObject machine = Child(game, "Alarm Bell Machine", new Vector3(3.3f, 0f, 0f));
        Material wood = PackMaterial("Mat_WoodDark");
        Material gold = Flat("Gold", new Color(0.95f, 0.68f, 0.18f), 0.75f, 0.6f);
        Material iron = PackMaterial("Mat_Metal");

        // Frame that holds the bell.
        Shape(machine, "Post Left", PrimitiveType.Cube, new Vector3(-0.75f, 1.15f, 1.5f),
            new Vector3(0.16f, 2.3f, 0.16f), wood, true);
        Shape(machine, "Post Right", PrimitiveType.Cube, new Vector3(0.75f, 1.15f, 1.5f),
            new Vector3(0.16f, 2.3f, 0.16f), wood, true);
        Shape(machine, "Beam", PrimitiveType.Cube, new Vector3(0f, 2.34f, 1.5f),
            new Vector3(1.9f, 0.18f, 0.22f), wood, true);

        // The bell: one collider on the object that receives the collision.
        GameObject bellObject = Child(machine, "Alarm Bell", new Vector3(0f, 1.5f, 1.5f));
        var box = bellObject.AddComponent<BoxCollider>();
        box.size = new Vector3(0.75f, 0.8f, 0.6f);
        Shape(bellObject, "Crown", PrimitiveType.Sphere, new Vector3(0f, 0.17f, 0f),
            new Vector3(0.5f, 0.55f, 0.5f), gold);
        Shape(bellObject, "Waist", PrimitiveType.Cylinder, new Vector3(0f, -0.04f, 0f),
            new Vector3(0.5f, 0.2f, 0.5f), gold);
        Shape(bellObject, "Lip", PrimitiveType.Cylinder, new Vector3(0f, -0.25f, 0f),
            new Vector3(0.72f, 0.05f, 0.72f), gold);
        Shape(bellObject, "Clapper", PrimitiveType.Sphere, new Vector3(0f, -0.38f, 0f),
            new Vector3(0.14f, 0.14f, 0.14f), iron);
        Shape(bellObject, "Hanger", PrimitiveType.Cylinder, new Vector3(0f, 0.6f, 0f),
            new Vector3(0.07f, 0.19f, 0.07f), iron);

        // Launch stand and the physical ball.
        Shape(machine, "Ball Stand", PrimitiveType.Cylinder, new Vector3(0f, 0.612f, -0.9f),
            new Vector3(0.18f, 0.612f, 0.18f), wood, true);
        GameObject ballObject = Shape(machine, "Ball", PrimitiveType.Sphere, new Vector3(0f, 1.42f, -0.9f),
            new Vector3(0.38f, 0.38f, 0.38f), iron, true);
        var ball = ballObject.AddComponent<Rigidbody>();
        ball.mass = 1f; ball.useGravity = false; ball.isKinematic = true;
        WorldLabel(machine, "F", new Vector3(0f, 1.82f, -0.9f), 0.032f);

        var collision = bellObject.AddComponent<A4BellCollision>();
        collision.Configure(ball, puzzle);
        Set(collision, "clueDescription",
            "הפעמון צלצל: \"גנב!\" אחד מהשלושה נבהל ושלח יד אל ראשו.");

        var launcher = Child(machine, "Bell Launcher", Vector3.zero).AddComponent<A4BellLauncher>();
        launcher.Configure(ball);
        Set(launcher, "launchDirection",
            (bellObject.transform.position - ballObject.transform.position).normalized);

        var source = bellObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        bellObject.AddComponent<A4BellSound>().Configure(collision);
        return collision;
    }

    private static void BuildStall(GameObject game, A4PuzzleState puzzle)
    {
        GameObject stall = Child(game, "Jewelry Stall", new Vector3(-2.7f, 0f, -1.6f));
        stall.transform.rotation = Quaternion.Euler(0f, 35f, 0f);
        Material wood = PackMaterial("Mat_Wood");
        Material cream = PackMaterial("Mat_ClothCream");
        Material red = Flat("Red Cloth", new Color(0.62f, 0.07f, 0.09f), 0f, 0.1f);
        Material velvet = Flat("Velvet", new Color(0.33f, 0.04f, 0.2f), 0f, 0.05f);
        Material gold = Flat("Gold", new Color(0.95f, 0.68f, 0.18f), 0.75f, 0.6f);

        Shape(stall, "Counter", PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f),
            new Vector3(1.7f, 0.9f, 0.7f), wood, true);
        Shape(stall, "Counter Cloth", PrimitiveType.Cube, new Vector3(0f, 0.915f, 0f),
            new Vector3(1.8f, 0.04f, 0.8f), red);
        foreach (float x in new[] { -0.88f, 0.88f })
            Shape(stall, "Canopy Post", PrimitiveType.Cube, new Vector3(x, 1.2f, 0.38f),
                new Vector3(0.09f, 2.4f, 0.09f), wood, true);
        for (int i = 0; i < 8; i++)
        {
            GameObject stripe = Shape(stall, "Canopy", PrimitiveType.Cube,
                new Vector3(-0.875f + i * 0.25f, 2.4f, 0.05f), new Vector3(0.25f, 0.05f, 1.15f),
                i % 2 == 0 ? red : cream);
            stripe.transform.localRotation = Quaternion.Euler(-13f, 0f, 0f);
        }
        // Remaining trinkets make the one empty cushion stand out.
        foreach (float x in new[] { -0.58f, 0.58f })
        {
            Shape(stall, "Cushion", PrimitiveType.Sphere, new Vector3(x, 0.97f, -0.05f),
                new Vector3(0.36f, 0.12f, 0.3f), velvet);
            Shape(stall, "Jewel", PrimitiveType.Sphere, new Vector3(x, 1.06f, -0.05f),
                new Vector3(0.11f, 0.09f, 0.11f), gold);
        }
        GameObject empty = Child(stall, "Clue - Empty Cushion", new Vector3(0f, 1.02f, -0.1f));
        Shape(empty, "Cushion", PrimitiveType.Sphere, Vector3.zero,
            new Vector3(0.46f, 0.16f, 0.38f), velvet);
        Shape(empty, "Hollow", PrimitiveType.Cylinder, new Vector3(0f, 0.078f, 0f),
            new Vector3(0.17f, 0.006f, 0.14f), Flat("Hollow", new Color(0.09f, 0.01f, 0.06f), 0f, 0f));
        MakeClue(empty, puzzle, "empty_cushion", "הכרית הריקה",
            "כרית הקטיפה ריקה. התכשיט היקר ביותר בשוק נעלם הבוקר.",
            new Vector3(0.55f, 0.35f, 0.45f), Vector3.zero);
    }

    private static void BuildEvidence(GameObject game, A4PuzzleState puzzle)
    {
        GameObject evidence = Child(game, "Evidence", Vector3.zero);
        Material wood = PackMaterial("Mat_WoodDark");
        Material paper = Flat("Parchment", new Color(0.93f, 0.84f, 0.6f), 0f, 0f);
        Material ink = Flat("Ink", new Color(0.12f, 0.08f, 0.05f), 0f, 0f);
        Material iron = PackMaterial("Mat_Metal");

        // Witness note on a notice board beside the starting point.
        GameObject board = Child(evidence, "Clue - Witness Note", new Vector3(-2.2f, 0f, -4.5f));
        board.transform.rotation = Quaternion.Euler(0f, -35f, 0f);
        Shape(board, "Leg", PrimitiveType.Cube, new Vector3(0f, 0.55f, 0.06f),
            new Vector3(0.12f, 1.1f, 0.1f), wood);
        Shape(board, "Board", PrimitiveType.Cube, new Vector3(0f, 1.38f, 0.04f),
            new Vector3(0.95f, 0.72f, 0.07f), wood);
        Shape(board, "Paper", PrimitiveType.Cube, new Vector3(0f, 1.39f, -0.008f),
            new Vector3(0.66f, 0.52f, 0.015f), paper);
        for (int i = 0; i < 5; i++)
            Shape(board, "Line", PrimitiveType.Cube, new Vector3(0.03f * (i % 2), 1.55f - i * 0.08f, -0.019f),
                new Vector3(0.48f - 0.06f * (i % 3), 0.018f, 0.004f), ink);
        MakeClue(board, puzzle, "witness_note", "פתק מעד ראייה",
            "\"שלושה עמדו ליד הדוכן, וכולם חבשו כובעים. אחד מהם הוא הגנב.\"",
            new Vector3(1f, 0.85f, 0.25f), new Vector3(0f, 1.38f, 0f));

        // A fallen lantern with a scorched scrap, on the way from the stall.
        GameObject lantern = Child(evidence, "Clue - Fallen Lantern", new Vector3(-1.25f, 0f, -0.1f));
        GameObject glass = Shape(lantern, "Glass", PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 0f),
            new Vector3(0.24f, 0.17f, 0.24f), Flat("Lantern Glow", new Color(1f, 0.55f, 0.1f), 0f, 0.8f,
                new Color(1.6f, 0.65f, 0.1f)));
        glass.transform.localRotation = Quaternion.Euler(0f, 25f, 82f);
        foreach (float x in new[] { -0.2f, 0.2f })
        {
            GameObject cap = Shape(lantern, "Cap", PrimitiveType.Cylinder, new Vector3(x, 0.15f, 0f),
                new Vector3(0.28f, 0.025f, 0.28f), iron);
            cap.transform.localRotation = Quaternion.Euler(0f, 25f, 82f);
        }
        Material burnt = Flat("Burnt Cloth", new Color(0.05f, 0.04f, 0.035f), 0f, 0f);
        GameObject scrap = Shape(lantern, "Burnt Scrap", PrimitiveType.Cube, new Vector3(0.33f, 0.03f, 0.22f),
            new Vector3(0.34f, 0.015f, 0.22f), burnt);
        scrap.transform.localRotation = Quaternion.Euler(0f, 40f, 0f);
        MakeClue(lantern, puzzle, "fallen_lantern", "פנס שנפל",
            "פנס הפוך ולידו פיסת בד חרוכה. מי שברח מכאן עבר קרוב מדי ללהבה.",
            new Vector3(0.9f, 0.45f, 0.7f), new Vector3(0.1f, 0.2f, 0.1f));

        // Soot marks lead from the lantern towards the suspects.
        for (int i = 0; i < 7; i++)
        {
            var at = new Vector3(-1.4f - 0.1f * Mathf.Sin(i) + (i % 2 == 0 ? -0.12f : 0.12f) + i * 0.17f,
                0.035f, 0.55f + i * 0.5f);
            Shape(evidence, "Soot Print", PrimitiveType.Cylinder, at,
                new Vector3(0.15f, 0.004f, 0.26f), burnt);
        }

        // The village elders' saying: a nudge, never the answer itself.
        GameObject scroll = Child(evidence, "Clue - Elders Scroll", new Vector3(4.5f, 0.88f, 3.2f));
        GameObject roll = Shape(scroll, "Scroll", PrimitiveType.Cylinder, Vector3.zero,
            new Vector3(0.12f, 0.27f, 0.12f), paper);
        roll.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Shape(scroll, "Ribbon", PrimitiveType.Cylinder, Vector3.zero,
            new Vector3(0.135f, 0.03f, 0.135f), Flat("Red Cloth", new Color(0.62f, 0.07f, 0.09f), 0f, 0.1f))
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        MakeClue(scroll, puzzle, "elders_scroll", "מגילת זקני הכפר",
            "\"אל תחפש את האשם בדבריו. הקשב לפעמון, והבט מה הוא ממהר לבדוק.\"",
            new Vector3(0.7f, 0.35f, 0.4f), Vector3.zero);
    }

    private static void BuildSuspects(GameObject game, A4PuzzleState puzzle, A4BellCollision bell)
    {
        GameObject suspects = Child(game, "Suspects", Vector3.zero);
        Material straw = PackMaterial("Mat_Straw");
        Material white = Flat("Flour White", new Color(0.93f, 0.92f, 0.88f), 0f, 0f);
        Material dark = Flat("Merchant Hat", new Color(0.13f, 0.09f, 0.14f), 0f, 0.1f);

        GameObject baker = Suspect(suspects, "Clue - Baker", new Vector3(-0.7f, 0f, 4.7f),
            Flat("Baker Tunic", new Color(0.86f, 0.78f, 0.64f), 0f, 0f), white, HatStyle.Tall,
            out _, out _);
        MakeSuspectClue(baker, puzzle, "baker", "האופה",
            "האופה: \"כל הבוקר עמדתי ליד התנור.\" הכובע שלו מקומח וקר.");

        GameObject gardener = Suspect(suspects, "Clue - Gardener", new Vector3(1.1f, 0f, 5.1f),
            Flat("Gardener Tunic", new Color(0.22f, 0.45f, 0.2f), 0f, 0f), straw, HatStyle.Wide,
            out _, out _);
        MakeSuspectClue(gardener, puzzle, "gardener", "הגנן",
            "הגנן: \"השקיתי את הערוגות.\" כובע הקש שלו עדיין לח.");

        GameObject merchant = Suspect(suspects, "Clue - Merchant", new Vector3(2.8f, 0f, 4.7f),
            Flat("Merchant Tunic", new Color(0.2f, 0.25f, 0.52f), 0f, 0f), dark, HatStyle.Pointed,
            out Transform arm, out Transform hat);
        MakeSuspectClue(merchant, puzzle, "merchant", "הסוחר",
            "הסוחר: \"לא ראיתי כלום.\" הוא מזיע, וריח חריף עומד באוויר.");
        AddSmoke(hat);
        merchant.AddComponent<A4SuspectReaction>()
            .Configure(bell, arm, hat, new Vector3(-150f, 0f, -25f));
    }

    private enum HatStyle { Tall, Wide, Pointed }

    private static GameObject Suspect(GameObject parent, string name, Vector3 position, Material tunic,
        Material hatMaterial, HatStyle style, out Transform rightArm, out Transform hat)
    {
        GameObject person = Child(parent, name, position);
        Material skin = Flat("Skin", new Color(0.84f, 0.6f, 0.44f), 0f, 0.1f);
        Material trousers = Flat("Trousers", new Color(0.24f, 0.17f, 0.12f), 0f, 0f);
        Material eyes = Flat("Ink", new Color(0.12f, 0.08f, 0.05f), 0f, 0f);

        foreach (float x in new[] { -0.13f, 0.13f })
        {
            Shape(person, "Leg", PrimitiveType.Capsule, new Vector3(x, 0.34f, 0f),
                new Vector3(0.18f, 0.34f, 0.18f), trousers);
            Shape(person, "Eye", PrimitiveType.Sphere, new Vector3(x * 0.55f, 1.66f, 0.175f),
                new Vector3(0.045f, 0.055f, 0.03f), eyes);
        }
        Shape(person, "Body", PrimitiveType.Capsule, new Vector3(0f, 0.98f, 0f),
            new Vector3(0.52f, 0.45f, 0.4f), tunic);
        Shape(person, "Belt", PrimitiveType.Cylinder, new Vector3(0f, 0.82f, 0f),
            new Vector3(0.535f, 0.035f, 0.415f), trousers);
        Shape(person, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.62f, 0f),
            new Vector3(0.4f, 0.42f, 0.38f), skin);
        Shape(person, "Nose", PrimitiveType.Sphere, new Vector3(0f, 1.59f, 0.19f),
            new Vector3(0.07f, 0.08f, 0.08f), skin);

        rightArm = null;
        foreach (float side in new[] { -1f, 1f })
        {
            // The pivot sits at the shoulder so the whole arm can swing.
            GameObject pivot = Child(person, side > 0 ? "Right Arm" : "Left Arm",
                new Vector3(side * 0.32f, 1.32f, 0f));
            Shape(pivot, "Sleeve", PrimitiveType.Capsule, new Vector3(0f, -0.28f, 0f),
                new Vector3(0.15f, 0.31f, 0.15f), tunic);
            Shape(pivot, "Hand", PrimitiveType.Sphere, new Vector3(0f, -0.62f, 0f),
                new Vector3(0.13f, 0.13f, 0.13f), skin);
            if (side > 0) rightArm = pivot.transform;
        }

        GameObject hatObject = Child(person, "Hat", new Vector3(0f, 1.79f, 0f));
        hat = hatObject.transform;
        float brim = style == HatStyle.Wide ? 0.82f : 0.52f;
        Shape(hatObject, "Brim", PrimitiveType.Cylinder, Vector3.zero,
            new Vector3(brim, 0.018f, brim), hatMaterial);
        if (style == HatStyle.Tall)
        {
            Shape(hatObject, "Crown", PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 0f),
                new Vector3(0.32f, 0.15f, 0.32f), hatMaterial);
            Shape(hatObject, "Puff", PrimitiveType.Sphere, new Vector3(0f, 0.31f, 0f),
                new Vector3(0.43f, 0.22f, 0.43f), hatMaterial);
        }
        else if (style == HatStyle.Wide)
            Shape(hatObject, "Crown", PrimitiveType.Sphere, new Vector3(0f, 0.04f, 0f),
                new Vector3(0.4f, 0.28f, 0.4f), hatMaterial);
        else
        {
            for (int i = 0; i < 4; i++)
                Shape(hatObject, "Crown", PrimitiveType.Cylinder, new Vector3(0f, 0.06f + i * 0.085f, 0f),
                    new Vector3(0.36f - i * 0.08f, 0.045f, 0.36f - i * 0.08f), hatMaterial);
            // A tiny glowing scorch: in plain sight all along.
            Shape(hatObject, "Ember", PrimitiveType.Sphere, new Vector3(-0.1f, 0.14f, 0.1f),
                new Vector3(0.085f, 0.065f, 0.06f), Flat("Ember", new Color(0.9f, 0.18f, 0.02f), 0f, 0f,
                    new Color(1.5f, 0.2f, 0f)));
        }

        // The whole person turns to face the starting point.
        person.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        return person;
    }

    private static void MakeSuspectClue(GameObject person, A4PuzzleState puzzle, string id,
        string title, string description)
    {
        var capsule = person.AddComponent<CapsuleCollider>();
        capsule.radius = 0.4f; capsule.height = 2.1f; capsule.center = new Vector3(0f, 1.05f, 0f);
        person.AddComponent<A4Clue>().Configure(puzzle, id, description, title);
    }

    private static void MakeClue(GameObject owner, A4PuzzleState puzzle, string id, string title,
        string description, Vector3 size, Vector3 center)
    {
        var box = owner.AddComponent<BoxCollider>();
        box.size = size;
        box.center = center;
        // Clue volumes are only there to be examined; they must not block walking or the cast.
        box.isTrigger = true;
        owner.AddComponent<A4Clue>().Configure(puzzle, id, description, title);
    }

    private static void AddSmoke(Transform hat)
    {
        GameObject smoke = Child(hat.gameObject, "Smoke", new Vector3(0f, 0.34f, 0f));
        smoke.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        var particles = smoke.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.startLifetime = 2.6f;
        main.startSpeed = 0.24f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
        main.startColor = new Color(0.33f, 0.31f, 0.3f, 0.6f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;
        var emission = particles.emission;
        emission.rateOverTime = 9f;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 9f;
        shape.radius = 0.05f;
        var size = particles.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2f));
        var color = particles.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial = SmokeMaterial();
    }

    // ---------------------------------------------------------------- small helpers

    private static GameObject Child(GameObject parent, string name, Vector3 localPosition)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent.transform, false);
        child.transform.localPosition = localPosition;
        return child;
    }

    private static GameObject Shape(GameObject parent, string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Material material, bool solid = false)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        shape.transform.SetParent(parent.transform, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) Object.DestroyImmediate(shape.GetComponent<Collider>());
        return shape;
    }

    private static Material PackMaterial(string name)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(Pack + "Materials/URP/" + name + ".mat");
        return material != null ? material : Flat(name, Color.gray, 0f, 0f);
    }

    private static Material Flat(string name, Color color, float metallic, float smoothness,
        Color? glow = null)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metallic);
        material.SetFloat("_Smoothness", smoothness);
        if (glow.HasValue)
        {
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            material.SetColor("_EmissionColor", glow.Value);
        }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material SmokeMaterial()
    {
        string texturePath = MaterialFolder + "/SoftDot.asset";
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture == null)
        {
            const int size = 64;
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), Vector2.one * (size - 1) / 2f) / (size / 2f);
                    float alpha = Mathf.Clamp01(1f - distance);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha * (3f - 2f * alpha)));
                }
            texture.Apply();
            AssetDatabase.CreateAsset(texture, texturePath);
        }
        string path = MaterialFolder + "/Smoke.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void Set(Object target, string field, object value)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogError($"{target.GetType().Name} has no serialized field '{field}'.");
            return;
        }
        switch (value)
        {
            case bool b: property.boolValue = b; break;
            case int i: property.intValue = i; break;
            case float f: property.floatValue = f; break;
            case string s: property.stringValue = s; break;
            case Vector3 v: property.vector3Value = v; break;
            case Object o: property.objectReferenceValue = o; break;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
