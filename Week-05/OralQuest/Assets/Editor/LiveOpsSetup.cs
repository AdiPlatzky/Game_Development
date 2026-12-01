using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Editor-only: adds the live event components to the DustLevel scene.</summary>
public static class LiveOpsSetup
{
    private const string ScenePath = "Assets/Scenes/DustLevel.unity";
    private const string ConfigPath = "Assets/LiveOps/live-config.json";
    private const string FontPath = "Assets/Fonts/DavidLibre-Bold.ttf";
    private const string RemoteUrl = "https://raw.githubusercontent.com/AdiPlatzky/Game_Development/" +
        "main/Week-05/OralQuest/Assets/LiveOps/live-config.json";

    [MenuItem("OralQuest/Add Live Ops")]
    public static void AddToScene()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var config = AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigPath);
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        var spawner = Object.FindFirstObjectByType<DustSpawner>();
        if (config == null || font == null || spawner == null || Camera.main == null ||
            LiveConfig.Parse(config.text) == null)
        {
            Debug.LogError("Live Ops setup: config, font, DustSpawner or camera is missing or invalid.");
            return;
        }

        var old = GameObject.Find("LiveOps");
        if (old != null) Object.DestroyImmediate(old);
        var root = new GameObject("LiveOps");
        var loader = root.AddComponent<LiveConfigLoader>();
        Set(loader, "defaultConfig", config);
        var serialized = new SerializedObject(loader);
        serialized.FindProperty("remoteUrl").stringValue = RemoteUrl;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var theme = root.AddComponent<LiveEventTheme>();
        Set(theme, "loader", loader);
        Set(theme, "dustSpawner", spawner);
        Set(theme, "gameCamera", Camera.main);

        var canvasObject = new GameObject("LiveOps Canvas", typeof(RectTransform));
        canvasObject.transform.SetParent(root.transform, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var panel = new GameObject("Banner", typeof(RectTransform));
        var rect = (RectTransform)panel.transform;
        rect.SetParent(canvasObject.transform, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -30f);
        rect.sizeDelta = new Vector2(1000f, 210f);
        var image = panel.AddComponent<Image>();
        image.color = new Color(0.12f, 0.3f, 0.16f, 0.95f);
        image.raycastTarget = false;
        Text title = Label(panel.transform, "Title", font, 72, new Color(1f, 0.87f, 0.35f), 45f);
        Text message = Label(panel.transform, "Message", font, 46, Color.white, -50f);

        var banner = root.AddComponent<LiveEventBanner>();
        Set(banner, "loader", loader);
        Set(banner, "banner", panel);
        Set(banner, "titleText", title);
        Set(banner, "messageText", message);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Live Ops added to DustLevel.");
    }

    private static Text Label(Transform parent, string name, Font font, int size, Color color, float y)
    {
        var label = new GameObject(name, typeof(RectTransform));
        var rect = (RectTransform)label.transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = new Vector2(0f, y);
        rect.sizeDelta = new Vector2(980f, 100f);
        var text = label.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static void Set(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
