using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>The uGUI screens: game HUD, intro card, seed picker, end card and the main menu.</summary>
public static partial class GardenSceneBuilder
{
    private const string FontPath = "Assets/Fonts/DavidLibre-Bold.ttf";
    private static readonly Vector2 PortraitReference = new Vector2(1080f, 1920f);
    private static readonly Color Cream = new Color(1f, 0.98f, 0.92f, 0.96f);
    private static readonly Color InkGreen = new Color(0.13f, 0.3f, 0.17f);
    private static readonly Color SoftGreen = new Color(0.35f, 0.5f, 0.35f);
    private static readonly Color ButtonGreen = new Color(0.27f, 0.6f, 0.33f);
    private static readonly Color ButtonBrown = new Color(0.6f, 0.42f, 0.25f);
    private static readonly Color Dim = new Color(0f, 0.08f, 0f, 0.5f);

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    private static Font UiFont => AssetDatabase.LoadAssetAtPath<Font>(FontPath);
    private static Sprite RoundSprite => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    private static Sprite KnobSprite => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

    // ---------------------------------------------------------------- uGUI helpers

    private static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Stretch(RectTransform rect, float padding = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * padding;
        rect.offsetMax = Vector2.one * -padding;
    }

    private static Image Card(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, Color color)
    {
        RectTransform rect = Rect(parent, name, anchor, pivot, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = RoundSprite;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static HebrewLabel Label(Transform parent, string name, int fontSize, Color color, Vector2 anchor,
        Vector2 position, Vector2 size, int maxChars = 26)
    {
        RectTransform rect = Rect(parent, name, anchor, Center, position, size);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = UiFont;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        var label = rect.gameObject.AddComponent<HebrewLabel>();
        var serialized = new SerializedObject(label);
        serialized.FindProperty("maxCharsPerLine").intValue = maxChars;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return label;
    }

    private static Button MakeButton(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
        Color color, string text, int fontSize)
    {
        Image image = Card(parent, name, anchor, Center, position, size, color);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.highlightedColor = Color.white * 1.08f;
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        button.colors = colors;
        HebrewLabel label = Label(image.transform, "Label", fontSize, Color.white, Center, Vector2.zero, size, 18);
        Stretch((RectTransform)label.transform);
        label.Set(text);
        return button;
    }

    private static Canvas MakeCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = PortraitReference;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static RectTransform FullScreen(Transform parent, string name)
    {
        RectTransform rect = Rect(parent, name, Center, Center, Vector2.zero, Vector2.zero);
        Stretch(rect);
        return rect;
    }

    private static void DimBackground(Transform parent)
    {
        var image = FullScreen(parent, "Dim").gameObject.AddComponent<Image>();
        image.color = Dim;
    }

    /// <summary>Remembers the current rectangle as the portrait layout and adds a landscape one.</summary>
    private static void Responsive(List<ResponsiveHud.Entry> entries, RectTransform rect,
        Vector2 landscapeAnchor, Vector2 landscapePivot, Vector2 landscapePosition, Vector2 landscapeSize, float landscapeScale = 1f)
    {
        entries.Add(new ResponsiveHud.Entry
        {
            rect = rect,
            portrait = ResponsiveHud.Capture(rect),
            landscape = new ResponsiveHud.Layout
            {
                anchorMin = landscapeAnchor,
                anchorMax = landscapeAnchor,
                pivot = landscapePivot,
                position = landscapePosition,
                size = landscapeSize,
                scale = landscapeScale,
            },
        });
    }

    private static ResponsiveHud AddHud(Canvas canvas, List<ResponsiveHud.Entry> entries)
    {
        var hud = canvas.gameObject.AddComponent<ResponsiveHud>();
        Set(hud, "scaler", canvas.GetComponent<CanvasScaler>());
        hud.entries = entries.ToArray();
        EditorUtility.SetDirty(hud);
        return hud;
    }

    // ---------------------------------------------------------------- game HUD

    private static void BuildGameUi(LevelLoader loader, DustSpawner spawner, OralMovementDetector detector, SeedPuzzle puzzle, GardenKeeper keeper)
    {
        Canvas canvas = MakeCanvas("GardenUI", 5);
        Transform ui = canvas.transform;
        var entries = new List<ResponsiveHud.Entry>();
        Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);
        Vector2 left = new Vector2(0f, 0.5f), right = new Vector2(1f, 0.5f);

        // Nechama's speech bubble, under the live event banner.
        // The cards are compact and the bubble fades away after a while, so the sky and the garden stay visible.
        Image bubble = Card(ui, "Narrator bubble", top, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(1000f, 200f), Cream);
        HebrewLabel bubbleText = Label(bubble.transform, "Text", 46, InkGreen, Center, Vector2.zero, Vector2.zero, 24);
        Stretch((RectTransform)bubbleText.transform, 20f);
        bubble.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
        Set(bubble.gameObject.AddComponent<TapToCloseCard>(), "label", bubbleText);
        Label(bubble.transform, "Name", 40, new Color(0.8f, 0.35f, 0.25f), new Vector2(1f, 1f), new Vector2(-90f, -30f), new Vector2(160f, 50f)).Set("נחמה");
        Responsive(entries, bubble.rectTransform, left, new Vector2(0f, 0.5f), new Vector2(30f, 120f), new Vector2(440f, 420f));

        // The one instruction for right now.
        Image promptCard = Card(ui, "Exercise prompt", top, new Vector2(0.5f, 1f), new Vector2(0f, -235f), new Vector2(960f, 140f), Cream);
        HebrewLabel promptText = Label(promptCard.transform, "Text", 54, InkGreen, Center, Vector2.zero, Vector2.zero, 16);
        Stretch((RectTransform)promptText.transform, 16f);
        Responsive(entries, promptCard.rectTransform, right, new Vector2(1f, 0.5f), new Vector2(-30f, 120f), new Vector2(440f, 230f));

        // Bottom row: progress, the manual button and the menu.
        Image progressCard = Card(ui, "Progress", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 40f), new Vector2(240f, 130f), Cream);
        HebrewLabel progressText = Label(progressCard.transform, "Text", 54, InkGreen, Center, Vector2.zero, new Vector2(230f, 120f), 14);
        Responsive(entries, progressCard.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(30f, 30f), new Vector2(240f, 120f));
        Button done = MakeButton(ui, "Done button", bottom, new Vector2(0f, 105f), new Vector2(440f, 130f), ButtonGreen, "עשיתי", 70);
        Responsive(entries, (RectTransform)done.transform, bottom, Center, new Vector2(0f, 90f), new Vector2(440f, 120f));
        Button menu = MakeButton(ui, "Menu button", new Vector2(1f, 0f), new Vector2(-160f, 105f), new Vector2(240f, 130f), ButtonBrown, "תפריט", 54);
        menu.gameObject.AddComponent<SceneLoadButton>();
        Responsive(entries, (RectTransform)menu.transform, new Vector2(1f, 0f), Center, new Vector2(-150f, 90f), new Vector2(240f, 120f));

        // Seed picker (hidden until the leaves are cleared).
        Image seedPanel = Card(ui, "Seed picker", bottom, new Vector2(0.5f, 0f), new Vector2(0f, 260f), new Vector2(1040f, 460f), Cream);
        seedPanel.raycastTarget = true;
        Label(seedPanel.transform, "Title", 56, InkGreen, new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(900f, 80f)).Set("בחרו זרע לפינה");
        RectTransform packets = Rect(seedPanel.transform, "Packets", Center, Center, Vector2.zero, Vector2.zero);
        packets.anchorMin = Vector2.zero;
        packets.anchorMax = Vector2.one;
        packets.offsetMin = new Vector2(20f, 100f);
        packets.offsetMax = new Vector2(-20f, -110f);
        var grid = packets.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(200f, 200f);
        grid.spacing = new Vector2(20f, 20f);
        grid.childAlignment = TextAnchor.MiddleCenter;
        Button packet = MakeButton(packets, "Packet template", Center, Vector2.zero, new Vector2(200f, 200f), Color.white, "זרע", 50);
        packet.GetComponentInChildren<Text>().color = InkGreen;
        packet.gameObject.SetActive(false);
        Button hint = MakeButton(seedPanel.transform, "Hint button", new Vector2(0f, 0f), new Vector2(110f, 55f), new Vector2(170f, 74f), ButtonBrown, "רמז", 42);
        seedPanel.gameObject.SetActive(false);
        Responsive(entries, seedPanel.rectTransform, right, new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(480f, 660f));

        // Intro card for the guided first visit.
        RectTransform introRoot = FullScreen(ui, "Intro card");
        DimBackground(introRoot);
        Image intro = Card(introRoot, "Card", Center, Center, new Vector2(0f, 20f), new Vector2(940f, 1180f), Cream);
        Label(intro.transform, "Title", 110, InkGreen, new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(880f, 150f)).Set("הגינה שלי");
        Image face = Card(intro.transform, "Face", Center, Center, new Vector2(0f, 180f), new Vector2(340f, 340f), new Color(0.98f, 0.8f, 0.66f));
        face.sprite = KnobSprite;
        face.type = Image.Type.Simple;
        EyeDot(face.transform, -75f);
        EyeDot(face.transform, 75f);
        Image mouth = Card(face.transform, "Mouth", Center, Center, new Vector2(0f, -70f), new Vector2(120f, 150f), new Color(0.6f, 0.15f, 0.2f));
        mouth.sprite = KnobSprite;
        mouth.type = Image.Type.Simple;
        var mouthDemo = face.gameObject.AddComponent<MouthDemo>();
        Set(mouthDemo, "mouth", mouth.rectTransform);
        Label(intro.transform, "How", 56, InkGreen, Center, new Vector2(0f, -190f), new Vector2(860f, 240f), 28)
            .Set("פותחים את הפה לאט, ואחר כך מכווצים את השפתיים. כל תנועה מנקה עלים ומצמיחה נבט.");
        Label(intro.transform, "No camera", 42, SoftGreen, Center, new Vector2(0f, -340f), new Vector2(860f, 80f), 34)
            .Set("אין מצלמה? לוחצים על הכפתור עשיתי.");
        Button start = MakeButton(intro.transform, "Start button", new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(620f, 150f), ButtonGreen, "בואו נתחיל", 72);
        Responsive(entries, intro.rectTransform, Center, Center, new Vector2(0f, 0f), new Vector2(940f, 1180f), 0.85f);
        introRoot.gameObject.SetActive(false);

        // End card.
        RectTransform endRoot = FullScreen(ui, "End card");
        DimBackground(endRoot);
        Image end = Card(endRoot, "Card", Center, Center, Vector2.zero, new Vector2(940f, 860f), Cream);
        HebrewLabel summary = Label(end.transform, "Summary", 70, InkGreen, new Vector2(0.5f, 1f), new Vector2(0f, -220f), new Vector2(860f, 260f), 30);
        HebrewLabel advice = Label(end.transform, "Advice", 52, SoftGreen, Center, new Vector2(0f, 40f), new Vector2(860f, 200f), 30);
        Button again = MakeButton(end.transform, "Again button", new Vector2(0.5f, 0f), new Vector2(0f, 290f), new Vector2(620f, 140f), ButtonGreen, "ביקור נוסף", 64);
        Button menuEnd = MakeButton(end.transform, "Menu button", new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(620f, 140f), ButtonBrown, "תפריט", 64);
        Responsive(entries, end.rectTransform, Center, Center, Vector2.zero, new Vector2(940f, 860f), 0.85f);
        endRoot.gameObject.SetActive(false);

        AddHud(canvas, entries);

        // Wire the views. They live on the HUD root so the scene stays tidy.
        var narrator = ui.gameObject.AddComponent<NarratorView>();
        Set(narrator, "levelLoader", loader);
        Set(narrator, "spawner", spawner);
        Set(narrator, "puzzle", puzzle);
        Set(narrator, "keeper", keeper);
        Set(narrator, "bubbleText", bubbleText);

        var prompt = ui.gameObject.AddComponent<ExercisePrompt>();
        Set(prompt, "detector", detector);
        Set(prompt, "spawner", spawner);
        Set(prompt, "label", promptText);
        Set(prompt, "container", promptCard.gameObject);

        var progress = ui.gameObject.AddComponent<ProgressView>();
        Set(progress, "levelLoader", loader);
        Set(progress, "spawner", spawner);
        Set(progress, "label", progressText);

        var manual = ui.gameObject.AddComponent<ManualRepetitionButton>();
        Set(manual, "button", done);
        Set(manual, "detector", detector);
        Set(manual, "spawner", spawner);

        var picker = ui.gameObject.AddComponent<SeedPickerView>();
        Set(picker, "puzzle", puzzle);
        Set(picker, "panel", seedPanel.gameObject);
        Set(picker, "packetTemplate", packet);
        Set(picker, "hintButton", hint);

        var introView = ui.gameObject.AddComponent<IntroCard>();
        Set(introView, "levelLoader", loader);
        Set(introView, "spawner", spawner);
        Set(introView, "card", introRoot.gameObject);
        Set(introView, "startButton", start);

        var endView = ui.gameObject.AddComponent<EndPanelView>();
        Set(endView, "puzzle", puzzle);
        Set(endView, "spawner", spawner);
        Set(endView, "panel", endRoot.gameObject);
        Set(endView, "summary", summary);
        Set(endView, "advice", advice);
        Set(endView, "menuButton", menuEnd);
        Set(endView, "againButton", again);

        PlaceEventBanner();
    }

    /// <summary>The live event banner sits at the very top, above the bubble, and follows the same scaling.</summary>
    private static void PlaceEventBanner()
    {
        var liveBanner = Object.FindFirstObjectByType<LiveEventBanner>(FindObjectsInactive.Include);
        if (liveBanner == null) return;
        var bannerObject = new SerializedObject(liveBanner).FindProperty("banner").objectReferenceValue as GameObject;
        if (bannerObject == null) return;
        var rect = bannerObject.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(0f, -400f);

        var scaler = bannerObject.GetComponentInParent<CanvasScaler>();
        if (scaler == null) return;
        // Below the garden screens, so the intro and end cards dim the banner instead of hiding behind it.
        scaler.GetComponent<Canvas>().sortingOrder = 3;
        var hud = scaler.GetComponent<ResponsiveHud>();
        if (hud == null) hud = scaler.gameObject.AddComponent<ResponsiveHud>();
        Set(hud, "scaler", scaler);
        var entries = new List<ResponsiveHud.Entry>();
        Responsive(entries, rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(900f, 190f), 0.9f);
        hud.entries = entries.ToArray();
        EditorUtility.SetDirty(hud);
    }

    private static void EyeDot(Transform face, float x)
    {
        Image eye = Card(face, "Eye", Center, Center, new Vector2(x, 60f), new Vector2(34f, 34f), new Color(0.1f, 0.1f, 0.12f));
        eye.sprite = KnobSprite;
        eye.type = Image.Type.Simple;
    }

    // ---------------------------------------------------------------- main menu

    private static void BuildMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // A new scene unloads unused assets, so the catalog is loaded after it.
        var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);

        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        ConfigureCamera(camera);
        cameraObject.AddComponent<ResponsiveGameCamera>();

        var lightObject = new GameObject("Directional Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.87f);
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(35f, -25f, 0f);

        var garden = new GameObject("Garden").transform;
        BuildBackdrop(garden);
        BuildCharacters(garden);
        BuildDecorations(garden);
        BuildTrees(garden);
        AddAmbient(null);

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
        var module = eventSystem.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();

        Canvas canvas = MakeCanvas("MenuUI", 5);
        Transform ui = canvas.transform;
        var entries = new List<ResponsiveHud.Entry>();

        Image titleCard = Card(ui, "Title card", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(940f, 330f), Cream);
        Label(titleCard.transform, "Title", 130, InkGreen, Center, new Vector2(0f, 40f), new Vector2(900f, 170f)).Set("הגינה שלי");
        Label(titleCard.transform, "Subtitle", 56, SoftGreen, Center, new Vector2(0f, -85f), new Vector2(900f, 90f), 30)
            .Set("בחרו ביקור, ובקצב שלכם");
        Responsive(entries, titleCard.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(940f, 330f), 0.6f);

        RectTransform list = Rect(ui, "Levels", Center, Center, new Vector2(0f, -170f), new Vector2(900f, 1000f));
        var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 26f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        Responsive(entries, list, Center, Center, new Vector2(0f, -150f), new Vector2(900f, 1000f), 0.62f);

        Button template = MakeButton(list, "Level button template", Center, Vector2.zero, new Vector2(900f, 210f), ButtonGreen, "ביקור", 78);
        var titleRect = (RectTransform)template.transform.Find("Label");
        titleRect.anchorMin = titleRect.anchorMax = Center;
        titleRect.anchoredPosition = new Vector2(0f, 38f);
        titleRect.sizeDelta = new Vector2(860f, 100f);
        Label(template.transform, "Description", 44, new Color(1f, 1f, 1f, 0.92f), Center, new Vector2(0f, -48f), new Vector2(860f, 70f), 40);
        template.gameObject.SetActive(false);
        AddHud(canvas, entries);

        var menu = ui.gameObject.AddComponent<MainMenuView>();
        Set(menu, "catalog", catalog);
        Set(menu, "levelButtonTemplate", template);

        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }
}
