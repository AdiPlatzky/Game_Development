using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the Yard scene from nothing and puts the "הגינה שלי" button in the main menu.
/// Safe to run again. Menu: OralQuest / Build Yard.
/// </summary>
public static partial class GardenSceneBuilder
{
    private const string YardScenePath = "Assets/Scenes/Yard.unity";
    private const string YardSceneName = "Yard";
    private const string YardButtonName = "Yard button";
    private const string MenuCanvasName = "MenuUI";

    // Portrait canvas (1080 x 1920). The mirror stands under the instruction card.
    private const float YardMirrorTop = 350f;
    private const float YardMirrorScale = 1.6f;
    private const float FooterY = 105f;
    private const float PanelY = 195f;
    // A portrait layout at this scale looks the same on a landscape canvas (1080 / 1920).
    private const float YardLandscapeScale = 0.5625f;

    private static readonly Color BarBack = new Color(0.86f, 0.83f, 0.72f);

    [MenuItem("OralQuest/Build Yard")]
    public static void BuildYardScene()
    {
        EnsureFolders();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Saved first, so another scene can be opened next to it.
        EditorSceneManager.SaveScene(scene, YardScenePath);
        FaceLandmarkDetector detector = CopyFaceTracking(scene);
        // Opening scenes unloads unused assets, so materials are made after it.
        Material[] materials = YardMaterials();

        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = SkyColor;
        cameraObject.AddComponent<AudioListener>();
        AddAmbient(null);
        var rig = cameraObject.AddComponent<YardCameraRig>();

        var light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.87f);
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        light.shadows = LightShadows.None;

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
        eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        var controllers = new GameObject("Controllers");
        var mouth = controllers.AddComponent<FaceMouthSource>();
        Set(mouth, "detector", detector);
        var session = controllers.AddComponent<YardSession>();
        Set(session, "mouth", mouth);
        var bootstrap = controllers.AddComponent<YardBootstrap>();
        Set(bootstrap, "session", session);

        AddYardSound(session);

        var world = new GameObject("Yard").AddComponent<YardWorldView>();
        Set(world, "session", session);
        Set(world, "cameraRig", rig);
        SetArray(world, "materials", materials);

        BuildYardUi(session, world, camera);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        AddYardButtonToMenu();
        // Again, now that the scene file exists.
        SetBuildSettings();
        AssetDatabase.SaveAssets();
    }

    private static void AddYardSound(YardSession session)
    {
        var holder = new GameObject("Work sounds");
        holder.AddComponent<AudioSource>().playOnAwake = false;
        var sound = holder.AddComponent<YardSound>();
        Set(sound, "session", session);
        SetArray(sound, "steps", Clips("footstep_grass_1.ogg", "footstep_grass_2.ogg", "footstep_grass_3.ogg",
            "footstep_grass_4.ogg"));
        SetArray(sound, "dig", Clips("dig_soil_1.ogg"));
        SetArray(sound, "sow", Clips("seeds_sow_1.ogg"));
        SetArray(sound, "water", Clips("water_pouring_3.wav"));
        SetArray(sound, "snip", Clips("shears_snip_1.mp3", "shears_snip_2.mp3"));
        SetArray(sound, "leaves", Clips("sweep_leaves_1.wav", "sweep_leaves_2.wav", "sweep_leaves_3.wav"));
        SetArray(sound, "chirp", Clips("bird_chirp_1.wav"));
        Set(sound, "done", Clip("reward_jingle_sax16.ogg"));
    }

    /// <summary>The camera and face tracker, with the same settings and models as in the game scene.</summary>
    private static FaceLandmarkDetector CopyFaceTracking(Scene target)
    {
        Scene source = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Additive);
        GameObject[] roots = source.GetRootGameObjects();
        DeviceCameraController oldCamera = roots
            .Select(root => root.GetComponentInChildren<DeviceCameraController>(true)).First(found => found != null);
        FaceLandmarkDetector oldDetector = roots
            .Select(root => root.GetComponentInChildren<FaceLandmarkDetector>(true)).First(found => found != null);

        SceneManager.SetActiveScene(target);
        var camera = new GameObject("CameraManager").AddComponent<DeviceCameraController>();
        EditorUtility.CopySerialized(oldCamera, camera);
        var detector = new GameObject("FaceLandmarkManager").AddComponent<FaceLandmarkDetector>();
        EditorUtility.CopySerialized(oldDetector, detector);
        Set(detector, "cameraSource", camera);

        EditorSceneManager.CloseScene(source, true);
        return detector;
    }

    private static void SetArray(Object target, string field, Object[] values)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty array = serialized.FindProperty(field);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- materials

    private static Material[] YardMaterials()
    {
        var result = new List<Material>();
        foreach (YardColor color in System.Enum.GetValues(typeof(YardColor)))
        {
            string name = "Yard_" + color;
            Color value = ColorOf(color);
            // The sun has no glow of its own: added light would wash its yellow out to white.
            bool glows = color >= YardColor.LampGlow && color != YardColor.Sun && color != YardColor.SunHalo;
            Make(name, value, 0f, glows ? value * 0.35f : (Color?)null);
            result.Add(Materials[name]);
        }
        return result.ToArray();
    }

    private static Color Rgb(int hex) =>
        new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);

    private static Color ColorOf(YardColor color)
    {
        switch (color)
        {
            case YardColor.Lawn: return Rgb(0x9bdc63);
            case YardColor.LawnDark: return Rgb(0x7fbf4e);
            case YardColor.LawnLight: return Rgb(0x8fcf5e);
            case YardColor.Tuft: return Rgb(0x5f9f3a);
            case YardColor.Fence: return Rgb(0xe3a35b);
            case YardColor.FenceDark: return Rgb(0xc58a48);
            case YardColor.SoilDry: return Rgb(0xb59a70);
            case YardColor.SoilTurned: return Rgb(0xa8734a);
            case YardColor.SoilWet: return Rgb(0x6e4630);
            case YardColor.SoilLine: return Rgb(0x855a3c);
            case YardColor.Hole: return Rgb(0x4a2e1d);
            case YardColor.HoleRim: return Rgb(0xc89a6a);
            case YardColor.Seed: return Rgb(0xf3dfa2);
            case YardColor.Wood: return Rgb(0x8b5a33);
            case YardColor.WoodDark: return Rgb(0x6b4630);
            case YardColor.WoodLight: return Rgb(0xd9a466);
            case YardColor.Stone: return Rgb(0xcfcabd);
            case YardColor.StoneDark: return Rgb(0xaca597);
            case YardColor.Pebble: return Rgb(0xfbfbf6);
            case YardColor.Clay: return Rgb(0xc96f45);
            case YardColor.ClayLight: return Rgb(0xe08a5c);
            case YardColor.Leaf: return Rgb(0x3f8a34);
            case YardColor.LeafMid: return Rgb(0x5cae47);
            case YardColor.LeafLight: return Rgb(0x9bd66a);
            case YardColor.LettuceRed: return Rgb(0x8c2a47);
            case YardColor.LettuceRedLight: return Rgb(0xb04a5e);
            case YardColor.FlowerPink: return Rgb(0xef6f9a);
            case YardColor.FlowerOrange: return Rgb(0xf6a63a);
            case YardColor.FlowerPurple: return Rgb(0x9a6fe0);
            case YardColor.White: return Rgb(0xfff6f6);
            case YardColor.FlowerCenter: return Rgb(0xffd93b);
            case YardColor.Berry: return Rgb(0xd93a36);
            case YardColor.AutumnOrange: return Rgb(0xd8742c);
            case YardColor.AutumnYellow: return Rgb(0xe6a12f);
            case YardColor.AutumnRed: return Rgb(0xb4522a);
            case YardColor.Orange: return Rgb(0xff9420);
            case YardColor.Lemon: return Rgb(0xffe14a);
            case YardColor.PathStone: return Rgb(0xd9ceb0);
            case YardColor.PathStoneDark: return Rgb(0xb9b4a6);
            case YardColor.PathStraw: return Rgb(0xe3c56d);
            case YardColor.PathStrawDark: return Rgb(0xc89f45);
            case YardColor.PathGrass: return Rgb(0x6fbb49);
            case YardColor.PathGrassDot: return Rgb(0xe9f7c9);
            case YardColor.Water: return Rgb(0x6fc3e8);
            case YardColor.WaterLight: return Rgb(0xa6dcf2);
            case YardColor.Drip: return Rgb(0x4fb4ee);
            case YardColor.Skin: return Rgb(0xffd9a8);
            case YardColor.Hair: return Rgb(0xfbf6e8);
            case YardColor.Dress: return Rgb(0xe8875f);
            case YardColor.Scarf: return Rgb(0x72b7d0);
            case YardColor.Shirt: return Rgb(0xe9b44c);
            case YardColor.Overalls: return Rgb(0x4d84b0);
            case YardColor.Pants: return Rgb(0x3f6f9a);
            case YardColor.Hat: return Rgb(0xe8c869);
            case YardColor.HatLight: return Rgb(0xf2d680);
            case YardColor.Red: return Rgb(0xd65f42);
            case YardColor.Beak: return Rgb(0xf0a030);
            case YardColor.Black: return Rgb(0x2b2b2b);
            case YardColor.Cheek: return Rgb(0xf59aa8);
            case YardColor.Metal: return Rgb(0x8c96a0);
            case YardColor.LampGlow: return Rgb(0xffe27a);
            case YardColor.Glass: return Rgb(0xd9ecf0);
            case YardColor.Sun: return Rgb(0xf7b500);
            case YardColor.SunHalo: return Rgb(0xffd84a);
            case YardColor.Moon: return Rgb(0xf4f1d8);
            default: return Color.white;
        }
    }

    // ---------------------------------------------------------------- screen

    private static void BuildYardUi(YardSession session, YardWorldView world, Camera camera)
    {
        Canvas canvas = MakeCanvas("YardUI", 5);
        Transform ui = canvas.transform;
        var entries = new List<ResponsiveHud.Entry>();
        Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);

        // Everything that belongs to the visit; hidden while the whole garden is shown.
        RectTransform play = FullScreen(ui, "Play");

        Image topCard = Card(play, "Step card", top, top, new Vector2(0f, -116f), new Vector2(1040f, 220f), Cream);
        HebrewLabel title = Label(topCard.transform, "Title", 66, InkGreen, top, new Vector2(0f, -52f), new Vector2(1000f, 90f), 30);
        HebrewLabel instruction = Label(topCard.transform, "Instruction", 46, SoftGreen, top, new Vector2(0f, -145f),
            new Vector2(1000f, 130f), 34);
        KeepInLandscape(entries, topCard.rectTransform);

        // The markers of the map: three beds, the trees, the path and the decorating corner.
        RectTransform map = FullScreen(play, "Map markers");
        var markers = new Button[YardMapView.MarkerCount];
        for (int i = 0; i < markers.Length; i++)
        {
            markers[i] = MakeButton(map, "Marker " + i, Vector2.zero, Vector2.zero, new Vector2(230f, 84f),
                Color.white, "לזרוע", 36);
            markers[i].GetComponentInChildren<Text>().color = InkGreen;
        }
        Button enough = MakeButton(play, "Enough button", bottom, new Vector2(380f, FooterY), new Vector2(300f, 130f), ButtonGreen,
            "מספיק לעכשיו", 44);
        KeepInLandscape(entries, (RectTransform)enough.transform);

        // The bar that fills, with the count of repetitions.
        Image progress = Card(play, "Progress", bottom, bottom, new Vector2(0f, PanelY), new Vector2(1040f, 170f), Cream);
        Image bar = Card(progress.transform, "Bar", Center, Center, new Vector2(0f, 35f), new Vector2(940f, 56f), BarBack);
        RectTransform fill = Rect(bar.transform, "Fill", Center, Center, Vector2.zero, Vector2.zero);
        var fillImage = fill.gameObject.AddComponent<Image>();
        fillImage.color = ButtonGreen;
        fillImage.raycastTarget = false;
        Stretch(fill);
        fill.anchorMin = new Vector2(1f, 0f);
        HebrewLabel count = Label(progress.transform, "Count", 56, InkGreen, Center, new Vector2(0f, -40f), new Vector2(600f, 70f), 20);
        KeepInLandscape(entries, progress.rectTransform);
        progress.gameObject.SetActive(false);

        Button done = MakeButton(play, "Done button", bottom, new Vector2(0f, FooterY), new Vector2(440f, 130f), ButtonGreen, "עשיתי", 70);
        KeepInLandscape(entries, (RectTransform)done.transform);
        done.gameObject.SetActive(false);

        // Spots come before the panels, so a panel is never covered by them.
        RectTransform spotLayer = FullScreen(play, "Spots");
        var spots = new Button[YardSave.SpotCount];
        for (int i = 0; i < spots.Length; i++)
        {
            spots[i] = MakeButton(spotLayer, "Spot " + i, Vector2.zero, Vector2.zero, new Vector2(110f, 110f),
                new Color(1f, 1f, 1f, 0.85f), "+", 80);
            var image = (Image)spots[i].targetGraphic;
            image.sprite = KnobSprite;
            image.type = Image.Type.Simple;
            spots[i].GetComponentInChildren<Text>().color = InkGreen;
        }

        // Sowing.
        Image sow = Card(play, "Sow panel", bottom, bottom, new Vector2(0f, PanelY), new Vector2(1040f, 250f), Cream);
        sow.raycastTarget = true;
        Button[] beds = ChipRow(sow.transform, "Bed", YardKinds.BedNames, 0f, 200f, 56);
        KeepInLandscape(entries, sow.rectTransform);
        sow.gameObject.SetActive(false);

        // Designing: a path, an item, and a place for it.
        Image design = Card(play, "Design panel", bottom, bottom, new Vector2(0f, PanelY), new Vector2(1040f, 430f), Cream);
        design.raycastTarget = true;
        Button[] paths = ChipRow(design.transform, "Path", YardKinds.PathNames, 155f, 90f, 42);
        Button[] items = ChipRow(design.transform, "Item", YardKinds.ItemNames.Take(3).ToArray(), 50f, 90f, 42)
            .Concat(ChipRow(design.transform, "Item", YardKinds.ItemNames.Skip(3).ToArray(), -50f, 90f, 42))
            .ToArray();
        Button finish = MakeButton(design.transform, "Finish button", Center, new Vector2(0f, -155f), new Vector2(660f, 90f),
            ButtonGreen, "סיימתי בלי פריט", 46);
        KeepInLandscape(entries, design.rectTransform);
        design.gameObject.SetActive(false);

        BuildNechama(session, world, camera, ui, play, entries);

        // The end of the visit.
        RectTransform closing = FullScreen(play, "Closing card");
        DimBackground(closing);
        Image end = Card(closing, "Card", Center, Center, Vector2.zero, new Vector2(960f, 1000f), Cream);
        end.raycastTarget = true;
        HebrewLabel summary = Label(end.transform, "Summary", 62, InkGreen, top, new Vector2(0f, -170f), new Vector2(900f, 290f), 28);
        HebrewLabel gift = Label(end.transform, "Gift", 46, new Color(0.7f, 0.32f, 0.23f), top, new Vector2(0f, -410f),
            new Vector2(900f, 160f), 34);
        HebrewLabel next = Label(end.transform, "Next visit", 56, InkGreen, bottom, new Vector2(0f, 390f),
            new Vector2(900f, 110f), 34);
        Button seeGarden = MakeButton(end.transform, "See garden button", bottom, new Vector2(0f, 170f), new Vector2(640f, 130f),
            ButtonGreen, "לראות את הגינה", 56);
        KeepInLandscape(entries, end.rectTransform);
        closing.gameObject.SetActive(false);

        // Always on screen.
        Button overview = MakeButton(ui, "Overview button", bottom, new Vector2(385f, FooterY), new Vector2(260f, 130f), ButtonBrown,
            "הגינה שלי", 46);
        KeepInLandscape(entries, (RectTransform)overview.transform);
        var hud = ui.gameObject.AddComponent<YardHudView>();
        Set(hud, "session", session);
        Set(hud, "title", title);
        Set(hud, "instruction", instruction);
        Set(hud, "progressCard", progress.gameObject);
        Set(hud, "barFill", fill);
        Set(hud, "count", count);
        Set(hud, "doneButton", done);

        var choice = ui.gameObject.AddComponent<YardChoiceView>();
        Set(choice, "session", session);
        Set(choice, "world", world);
        Set(choice, "worldCamera", camera);
        Set(choice, "sowPanel", sow.gameObject);
        SetArray(choice, "bedButtons", beds);
        Set(choice, "designPanel", design.gameObject);
        SetArray(choice, "pathButtons", paths);
        SetArray(choice, "itemButtons", items);
        Set(choice, "finishButton", finish);
        Set(choice, "spotLayer", spotLayer.gameObject);
        SetArray(choice, "spotButtons", spots);

        var ending = ui.gameObject.AddComponent<YardClosingView>();
        Set(ending, "session", session);
        Set(ending, "world", world);
        Set(ending, "playLayer", play.gameObject);
        Set(ending, "card", closing.gameObject);
        Set(ending, "summary", summary);
        Set(ending, "gift", gift);
        Set(ending, "next", next);
        Set(ending, "seeGardenButton", seeGarden);
        Set(ending, "overviewButton", overview);
        Set(ending, "overviewLabel", overview.GetComponentInChildren<HebrewLabel>());

        AddHud(canvas, entries);
        BuildTherapistAndMirror(canvas, YardMirrorTop, 0, YardMirrorScale);

        // The therapist can open one more visit now, next to the panel's close button.
        Transform card = ui.Find(TherapistPanelName + "/Card");
        var close = (RectTransform)card.Find("Close button");
        close.anchoredPosition = new Vector2(-235f, close.anchoredPosition.y);
        Button reopen = MakeButton(card, "Reopen button", bottom, new Vector2(235f, close.anchoredPosition.y),
            new Vector2(440f, 110f), ButtonBrown, "לפתוח ביקור עכשיו", 40);
        reopen.gameObject.AddComponent<YardReopenButton>();

        var mapView = ui.gameObject.AddComponent<YardMapView>();
        Set(mapView, "session", session);
        Set(mapView, "world", world);
        Set(mapView, "worldCamera", camera);
        Set(mapView, "layer", map.gameObject);
        SetArray(mapView, "markers", markers);
        Set(mapView, "endButton", enough);
        Set(mapView, "mirror", ui.Find(MirrorName).gameObject);
        Set(choice, "instruction", instruction);
        Set(choice, "mirror", ui.Find(MirrorName).gameObject);

        BuildStats(session, ui, entries);
        BuildGuide(session, ui, topCard.rectTransform, progress.rectTransform, entries);
        BuildWelcome(ui, entries);
        canvas.GetComponent<ResponsiveHud>().entries = MergeEntries(canvas.GetComponent<ResponsiveHud>(), entries);
    }

    /// <summary>Adds the entries made after the HUD was wired, keeping the ones it already has.</summary>
    private static ResponsiveHud.Entry[] MergeEntries(ResponsiveHud hud, List<ResponsiveHud.Entry> entries) =>
        hud.entries.Concat(entries.Where(entry => hud.entries.All(known => known.rect != entry.rect))).ToArray();

    /// <summary>
    /// Nechama in the garden: a marker next to her, and her speech bubble. The story chapters open from
    /// the bubble. It stays until the patient touches one of its buttons.
    /// </summary>
    private static void BuildNechama(YardSession session, YardWorldView world, Camera camera, Transform ui,
        RectTransform play, List<ResponsiveHud.Entry> entries)
    {
        Vector2 bottom = new Vector2(0.5f, 0f);
        Button visit = MakeButton(ui, "Nechama button", Vector2.zero, Vector2.zero, new Vector2(270f, 100f),
            new Color(1f, 0.86f, 0.8f), "לבקר את נחמה", 40);
        visit.GetComponentInChildren<Text>().color = InkGreen;
        // Above the markers, under the closing card.
        visit.transform.SetSiblingIndex(play.GetSiblingIndex() + 1);

        Image bubble = Card(ui, "Nechama bubble", bottom, bottom, new Vector2(0f, 740f), new Vector2(1000f, 480f), Color.white);
        bubble.raycastTarget = true;
        bubble.transform.SetSiblingIndex(visit.transform.GetSiblingIndex() + 1);
        // The tail points down toward her.
        Image tail = Card(bubble.transform, "Tail", bottom, Center, new Vector2(330f, 0f), new Vector2(64f, 64f), Color.white);
        tail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        Vector2 top = new Vector2(0.5f, 1f);
        Label(bubble.transform, "Name", 44, new Color(0.7f, 0.32f, 0.23f), top, new Vector2(0f, -45f),
            new Vector2(900f, 60f)).Set("נחמה");
        HebrewLabel words = Label(bubble.transform, "Words", 52, InkGreen, top, new Vector2(0f, -180f),
            new Vector2(940f, 210f), 32);
        Button chapters = MakeButton(bubble.transform, "Chapters button", bottom, new Vector2(230f, 85f),
            new Vector2(440f, 120f), ButtonBrown, "לשמוע סיפור", 48);
        Button close = MakeButton(bubble.transform, "Close bubble button", bottom, new Vector2(-230f, 85f),
            new Vector2(440f, 120f), ButtonGreen, "תודה, לגינה", 48);
        KeepInLandscape(entries, bubble.rectTransform);
        bubble.gameObject.SetActive(false);

        YardStoryView story = BuildStory(ui, bubble.transform.GetSiblingIndex() + 1, entries);

        var view = ui.gameObject.AddComponent<YardNechamaView>();
        Set(view, "story", story);
        Set(view, "storyButton", chapters);
        Set(view, "session", session);
        Set(view, "world", world);
        Set(view, "worldCamera", camera);
        Set(view, "visitButton", visit);
        Set(view, "bubble", bubble.gameObject);
        Set(view, "words", words);
        Set(view, "closeButton", close);
    }

    /// <summary>The story card: a list of chapters, then short pages read at the patient's own pace.</summary>
    private static YardStoryView BuildStory(Transform ui, int siblingIndex, List<ResponsiveHud.Entry> entries)
    {
        Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);
        RectTransform root = FullScreen(ui, "Story");
        root.SetSiblingIndex(siblingIndex);
        DimBackground(root);
        Image card = Card(root, "Card", Center, Center, Vector2.zero, new Vector2(1000f, 1200f), Color.white);
        card.raycastTarget = true;
        HebrewLabel title = Label(card.transform, "Title", 62, new Color(0.7f, 0.32f, 0.23f), top, new Vector2(0f, -90f),
            new Vector2(940f, 100f), 30);
        HebrewLabel words = Label(card.transform, "Words", 52, InkGreen, Center, new Vector2(0f, 110f),
            new Vector2(940f, 700f), 30);

        var list = new Button[GardenStory.ChapterCount];
        for (int i = 0; i < list.Length; i++)
        {
            list[i] = MakeButton(card.transform, "Chapter button " + i, Center, new Vector2(0f, 270f - i * 160f),
                new Vector2(860f, 130f), ButtonBrown, GardenStory.TitleOf(i), 50);
        }
        var choices = new Button[GardenStory.Plants.Length];
        for (int i = 0; i < choices.Length; i++)
        {
            choices[i] = MakeButton(card.transform, "Plant button " + i, bottom, new Vector2(310f - i * 310f, 260f),
                new Vector2(290f, 130f), ButtonBrown, GardenStory.Plants[i], 52);
        }
        Button next = MakeButton(card.transform, "Next page button", bottom, new Vector2(0f, 260f),
            new Vector2(600f, 130f), ButtonGreen, "המשך", 60);
        Button play = MakeButton(card.transform, "Play chapter button", bottom, new Vector2(0f, 260f),
            new Vector2(600f, 130f), ButtonGreen, "לשחק את הפרק", 56);
        Button back = MakeButton(card.transform, "Leave story button", bottom, new Vector2(0f, 100f),
            new Vector2(600f, 120f), ButtonBrown, "חזרה לגינה", 48);
        KeepInLandscape(entries, card.rectTransform);
        root.gameObject.SetActive(false);

        var view = ui.gameObject.AddComponent<YardStoryView>();
        Set(view, "panel", root.gameObject);
        Set(view, "title", title);
        Set(view, "words", words);
        SetArray(view, "chapterButtons", list);
        SetArray(view, "plantButtons", choices);
        Set(view, "nextButton", next);
        Set(view, "playButton", play);
        Set(view, "backButton", back);
        return view;
    }

    /// <summary>Three equal choice buttons in a row, in reading order (from the right).</summary>
    private static Button[] ChipRow(Transform panel, string name, string[] texts, float y, float height, int fontSize)
    {
        const float Width = 320f, Step = 340f;
        var buttons = new Button[texts.Length];
        for (int i = 0; i < texts.Length; i++)
        {
            buttons[i] = MakeButton(panel, name + " " + texts[i], Center, new Vector2(Step * (1 - i), y),
                new Vector2(Width, height), Color.white, texts[i], fontSize);
            buttons[i].GetComponentInChildren<Text>().color = InkGreen;
        }
        return buttons;
    }

    /// <summary>Gives an element the same look on a landscape canvas as it has in portrait.</summary>
    private static void KeepInLandscape(List<ResponsiveHud.Entry> entries, RectTransform rect) =>
        Responsive(entries, rect, rect.anchorMin, rect.pivot, rect.anchoredPosition * YardLandscapeScale,
            rect.sizeDelta, YardLandscapeScale);

    // ---------------------------------------------------------------- main menu

    private static void AddYardButtonToMenu()
    {
        Scene scene = EditorSceneManager.OpenScene(MenuScenePath);
        GameObject root = scene.GetRootGameObjects().FirstOrDefault(found => found.name == MenuCanvasName);
        if (root == null)
        {
            Debug.LogError("Yard: no canvas named " + MenuCanvasName + " in the menu. Run OralQuest / Build Garden first.");
            return;
        }
        Transform ui = root.transform;
        Transform old = ui.Find(YardButtonName);
        if (old != null) Object.DestroyImmediate(old.gameObject);

        Vector2 bottom = new Vector2(0.5f, 0f);
        Button button = MakeButton(ui, YardButtonName, bottom, new Vector2(0f, 150f), new Vector2(900f, 190f),
            ButtonBrown, "הגינה שלי", 78);
        SetString(button.gameObject.AddComponent<SceneLoadButton>(), "sceneName", YardSceneName);

        var hud = root.GetComponent<ResponsiveHud>();
        if (hud != null)
        {
            var entries = hud.entries.Where(entry => entry.rect != null).ToList();
            // In landscape the level list reaches low, so this button is smaller there.
            Responsive(entries, (RectTransform)button.transform, bottom, Center, new Vector2(0f, 65f),
                new Vector2(900f, 190f), 0.55f);
            hud.entries = entries.ToArray();
            EditorUtility.SetDirty(hud);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
