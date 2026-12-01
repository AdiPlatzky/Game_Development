#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Editor-only helper: creates two isolated playable MVP scenes, preserving existing scene assets.</summary>
public static class A4SceneBuilder
{
    private const string Root = "Assets/HavrakahA4";
    private const string HavrakahPath = Root + "/Scenes/A4_Havrakah.unity";
    private const string AntPath = Root + "/Scenes/A4_AtGrassLevel.unity";

    [MenuItem("Havrakah A4/Build both demo scenes")]
    public static void BuildScenes()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play mode", "Exit Play mode before building scenes.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if ((File.Exists(HavrakahPath) || File.Exists(AntPath)) &&
            !EditorUtility.DisplayDialog("Replace A4 demo scenes?",
                "This rebuilds only A4_Havrakah and A4_AtGrassLevel. P01_Market and other scenes are unchanged.",
                "Rebuild", "Cancel")) return;

        Directory.CreateDirectory(Root + "/Scenes");
        Directory.CreateDirectory(Root + "/Materials");
        AssetDatabase.Refresh();
        MakePuzzleScene();
        MakeAntScene();

        // These two scenes are at the front of Build Settings, retaining any existing scenes afterward.
        var oldScenes = EditorBuildSettings.scenes;
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(HavrakahPath, true),
            new EditorBuildSettingsScene(AntPath, true)
        };
        foreach (var entry in oldScenes)
            if (entry.path != HavrakahPath && entry.path != AntPath) scenes.Add(entry);
        EditorBuildSettings.scenes = scenes.ToArray();

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(HavrakahPath);
        EditorUtility.DisplayDialog("A4 scenes ready",
            "Created A4_Havrakah and A4_AtGrassLevel. Press Play. E = inspect, F = bell, Tab = answer. The Web build starts in Havrakah.",
            "Let's test");
    }

    private static void MakePuzzleScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddSun();
        AddGround(new Color(0.75f, 0.72f, 0.62f));

        // Main camera is a child of the player. No Rigidbody belongs to this player.
        GameObject player = new GameObject("Player - CharacterController");
        player.transform.position = new Vector3(0f, 0f, -5f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.center = new Vector3(0f, 0.9f, 0f);
        cc.radius = 0.32f; cc.stepOffset = 0.3f; cc.slopeLimit = 45f;
        GameObject eyes = new GameObject("Main Camera");
        eyes.transform.SetParent(player.transform, false);
        eyes.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        Camera camera = eyes.AddComponent<Camera>();
        camera.nearClipPlane = 0.08f;
        camera.fieldOfView = 68f;
        eyes.tag = "MainCamera";
        eyes.AddComponent<AudioListener>();
        player.AddComponent<A4Explorer>().Configure(eyes.transform);
        eyes.AddComponent<A4ClueInteractor>();

        GameObject rules = new GameObject("PuzzleState - logic and events");
        A4PuzzleState puzzle = rules.AddComponent<A4PuzzleState>();

        AddClue(puzzle, "Clue_EmptyJewelryDisplay", "empty_display",
            "A precious brooch is missing from its velvet display.",
            new Vector3(-2.2f, 1.43f, 2.2f), Color.red);
        AddClue(puzzle, "Clue_WitnessNote", "witness_note",
            "Three passersby were near the stall when the alarm rang.",
            new Vector3(0f, 1.43f, 2.2f), new Color(0.94f, 0.83f, 0.49f));
        AddClue(puzzle, "Clue_BurnedHat", "burned_hat",
            "There is a dark scorched mark inside a hat's brim.",
            new Vector3(2.2f, 1.43f, 2.2f), new Color(0.32f, 0.43f, 0.8f));

        // Physical test lane: the ball is held kinematic until F. The stationary bell has a collider.
        GameObject ballObj = Primitive("PhysicsBall - Rigidbody", PrimitiveType.Sphere,
            new Vector3(4.2f, 1.15f, -0.2f), new Vector3(0.55f, 0.55f, 0.55f),
            new Color(1f, 0.64f, 0.16f));
        Rigidbody ball = ballObj.AddComponent<Rigidbody>();
        ball.mass = 1f;
        ball.useGravity = false;
        ball.isKinematic = true;
        ball.collisionDetectionMode = CollisionDetectionMode.Discrete;
        GameObject bellObj = Primitive("AlarmBell - Collision receiver", PrimitiveType.Cube,
            new Vector3(4.2f, 1.15f, 2.2f), new Vector3(1f, 1.4f, 0.35f),
            new Color(0.94f, 0.67f, 0.20f));
        A4BellCollision bell = bellObj.AddComponent<A4BellCollision>();
        bell.Configure(ball, puzzle);
        GameObject launcher = new GameObject("BellLauncher - F + AddForce");
        launcher.AddComponent<A4BellLauncher>().Configure(ball);

        GameObject ui = new GameObject("PuzzleHUD - subscribes to events");
        ui.AddComponent<A4PuzzleHUD>().Configure(puzzle, bell);

        // Tiny scenery: intentionally not on the path to clue blocks.
        Primitive("MarketHouse_Left", PrimitiveType.Cube, new Vector3(-6.9f, 1.5f, 5.0f),
            new Vector3(2.4f, 3f, 2.5f), new Color(0.62f, 0.43f, 0.29f));
        Primitive("MarketHouse_Right", PrimitiveType.Cube, new Vector3(6.9f, 1.5f, 5.0f),
            new Vector3(2.4f, 3f, 2.5f), new Color(0.62f, 0.43f, 0.29f));

        EditorSceneManager.SaveScene(scene, HavrakahPath);
    }

    private static void AddClue(A4PuzzleState state, string name, string id,
        string clueText, Vector3 at, Color color)
    {
        Vector3 basePosition = new Vector3(at.x, 0.58f, at.z);
        Primitive("DisplayStand_" + id, PrimitiveType.Cube, basePosition,
            new Vector3(0.9f, 1.16f, 0.9f), new Color(0.44f, 0.34f, 0.29f));
        GameObject clue = Primitive(name, PrimitiveType.Cube, at,
            new Vector3(0.8f, 0.55f, 0.8f), color);
        clue.AddComponent<A4Clue>().Configure(state, id, clueText);
    }

    private static void MakeAntScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddSun();
        AddGround(new Color(0.46f, 0.68f, 0.37f));
        GameObject cameraObj = new GameObject("TopDownCamera");
        cameraObj.tag = "MainCamera";
        cameraObj.transform.position = new Vector3(0f, 15f, 0f);
        cameraObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 7f;
        cameraObj.AddComponent<AudioListener>();

        GameObject ant = new GameObject("AntPlayer");
        ant.transform.position = new Vector3(0f, 0f, -3f);
        CharacterController cc = ant.AddComponent<CharacterController>();
        cc.height = 1f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.5f, 0f);
        ant.AddComponent<A4AntMover>();
        GameObject antVisual = Primitive("AntBody", PrimitiveType.Capsule,
            new Vector3(0f, 0.48f, -3f), new Vector3(0.5f, 0.5f, 0.5f),
            new Color(0.24f, 0.18f, 0.11f));
        antVisual.transform.SetParent(ant.transform, true);
        Collider visualCollider = antVisual.GetComponent<Collider>();
        if (visualCollider != null) UnityEngine.Object.DestroyImmediate(visualCollider);

        GameObject[] leaves = new GameObject[3];
        leaves[0] = Primitive("Leaf_1", PrimitiveType.Cube, new Vector3(-2.4f, 0.2f, 0.6f),
            new Vector3(0.7f, 0.2f, 0.4f), new Color(0.1f, 0.65f, 0.1f));
        leaves[1] = Primitive("Leaf_2", PrimitiveType.Cube, new Vector3(2.3f, 0.2f, 1.6f),
            new Vector3(0.7f, 0.2f, 0.4f), new Color(0.1f, 0.65f, 0.1f));
        leaves[2] = Primitive("Leaf_3", PrimitiveType.Cube, new Vector3(0f, 0.2f, 3.3f),
            new Vector3(0.7f, 0.2f, 0.4f), new Color(0.1f, 0.65f, 0.1f));
        // This prototype uses distance checks for pickup; no Rigidbody needed here.
        GameObject rules = new GameObject("AntGame - pickup rules and events");
        A4AntGame antGame = rules.AddComponent<A4AntGame>();
        antGame.Configure(ant.transform, leaves);
        GameObject ui = new GameObject("AntHUD - listens for events");
        ui.AddComponent<A4AntHUD>().Configure(antGame);
        EditorSceneManager.SaveScene(scene, AntPath);
    }

    private static void AddGround(Color color)
    {
        Primitive("Ground - MeshCollider", PrimitiveType.Plane, Vector3.zero,
            new Vector3(1.8f, 1f, 1.8f), color);
    }

    private static void AddSun()
    {
        GameObject sun = new GameObject("Directional Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        sun.transform.rotation = Quaternion.Euler(50f, -28f, 0f);
        RenderSettings.ambientLight = new Color(0.65f, 0.70f, 0.80f);
    }

    private static GameObject Primitive(string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = GetMaterial(name, color);
        return go;
    }

    private static Material GetMaterial(string name, Color color)
    {
        string safe = name.Replace(' ', '_').Replace('/', '_');
        string assetPath = Root + "/Materials/" + safe + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (mat != null) return mat;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        AssetDatabase.CreateAsset(mat, assetPath);
        return mat;
    }
}
#endif
