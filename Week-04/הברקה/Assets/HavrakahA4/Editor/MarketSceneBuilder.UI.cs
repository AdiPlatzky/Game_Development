#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Editor-only: the part of the market scene builder that creates the user interface.</summary>
public static partial class MarketSceneBuilder
{
    private const string FontFolder = "Assets/HavrakahA4/Fonts/";

    private static readonly Color Parchment = new Color(0.99f, 0.94f, 0.80f, 1f);
    private static readonly Color Brown = new Color(0.13f, 0.06f, 0.02f, 1f);
    private static readonly Color Wine = new Color(0.45f, 0.04f, 0.04f, 1f);
    private static readonly Color Gold = new Color(0.97f, 0.76f, 0.28f, 1f);
    private static readonly Color Shade = new Color(0.07f, 0.04f, 0.02f, 0.72f);

    private static Font Regular => AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "DavidLibre-Regular.ttf");
    private static Font Bold => AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "DavidLibre-Bold.ttf");

    private static void WorldLabel(GameObject parent, string value, Vector3 position, float size)
    {
        GameObject label = Child(parent, "Label " + value, position);
        var text = label.AddComponent<TextMesh>();
        text.font = Bold;
        text.text = value;
        text.fontSize = 100;
        text.characterSize = size;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = Gold;
        label.GetComponent<MeshRenderer>().sharedMaterial = Bold.material;
    }

    private static void BuildInterface(A4PuzzleState puzzle, A4ClueInteractor interactor)
    {
        var events = new GameObject("EventSystem");
        events.AddComponent<EventSystem>();
        events.AddComponent<InputSystemUIInputModule>();

        var canvasObject = new GameObject("Interface", typeof(RectTransform));
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvasObject.AddComponent<GraphicRaycaster>();

        // ---- HUD while exploring
        RectTransform hud = Screen(canvasObject.transform, "HUD", Color.clear);
        Image counterBox = Box(hud, "Counter", new Vector2(1f, 1f), new Vector2(-200f, -75f), new Vector2(340f, 100f), Parchment);
        Text counter = Label(counterBox.transform, "Text", "רמזים: 0", 56, Brown, Vector2.zero,
            new Vector2(320f, 90f), Bold);
        Button solve = MakeButton(hud, "Solve", "פתרון  [Tab]", new Vector2(0f, 1f), new Vector2(220f, -75f), new Vector2(380f, 100f));
        Label(hud, "Crosshair", "+", 44, Color.white, Vector2.zero, new Vector2(60f, 60f), Bold)
            .gameObject.AddComponent<Shadow>();
        Image prompt = Box(hud, "Prompt", Center, new Vector2(0f, -130f), new Vector2(1000f, 95f), Shade);
        Text promptText = Label(prompt.transform, "Text", "", 56, Gold, Vector2.zero, new Vector2(980f, 90f), Bold);
        Image toast = Box(hud, "Clue Toast", new Vector2(0.5f, 0f), new Vector2(0f, 190f),
            new Vector2(1560f, 340f), Parchment);
        Label(toast.transform, "Heading", "רמז חדש", 48, Wine, new Vector2(0f, 120f), new Vector2(1500f, 60f), Bold);
        Text toastText = Label(toast.transform, "Text", "", 56, Brown, new Vector2(0f, -35f),
            new Vector2(1500f, 230f), Bold);
        toast.gameObject.SetActive(false);
        prompt.gameObject.SetActive(false);

        // ---- Opening story
        RectTransform intro = Screen(canvasObject.transform, "Intro", Shade);
        Image story = Box(intro, "Panel", Center, Vector2.zero, new Vector2(1760f, 1040f), Parchment);
        Label(story.transform, "Title", "הברקה", 150, Wine, new Vector2(0f, 400f), new Vector2(1600f, 180f), Bold);
        Label(story.transform, "Chapter", "חידה ראשונה: תעלומת השוק", 64, Wine, new Vector2(0f, 270f),
            new Vector2(1600f, 80f), Bold);
        Label(story.transform, "Story",
            "בוקר בשוק הכפר. התכשיט היקר ביותר נעלם מהדוכן!\nשלושה אנשים עמדו בסביבה, וכל אחד מהם נשבע שהוא חף מפשע.\nחקרו את הסביבה, אספו רמזים וגלו איזה פתגם עתיק מסגיר את הגנב.",
            56, Brown, new Vector2(0f, 80f), new Vector2(1660f, 280f), Bold, 66);
        Label(story.transform, "Controls",
            "הליכה: מקשי WASD    מבט: עכבר\nבדיקת רמז: מקש E    פעמון האזעקה: מקש F\nהקלדת הפתרון: מקש Tab    שחרור העכבר: מקש Esc",
            50, Wine, new Vector2(0f, -190f), new Vector2(1660f, 220f), Bold, 68);
        Button start = MakeButton(story.transform, "Start", "התחילו לחקור", Center, new Vector2(0f, -405f),
            new Vector2(620f, 140f));

        // ---- Answer and clue journal
        RectTransform answer = Screen(canvasObject.transform, "Answer", Shade);
        Image sheet = Box(answer, "Panel", Center, Vector2.zero, new Vector2(1820f, 1060f), Parchment);
        Label(sheet.transform, "Title", "איזה פתגם מסתתר בשוק?", 72, Wine, new Vector2(0f, 465f),
            new Vector2(1700f, 90f), Bold);
        Label(sheet.transform, "Journal Title", "יומן הרמזים", 46, Wine, new Vector2(0f, 390f),
            new Vector2(1700f, 56f), Bold);
        Text journal = Label(sheet.transform, "Journal", "עדיין לא נאספו רמזים", 40, Brown,
            new Vector2(0f, 95f), new Vector2(1720f, 520f), Bold);
        journal.alignment = TextAnchor.UpperRight;

        Image field = Box(sheet.transform, "Input", Center, new Vector2(0f, -230f), new Vector2(1300f, 110f),
            new Color(1f, 0.97f, 0.89f, 1f));
        field.raycastTarget = true;
        var outline = field.gameObject.AddComponent<Outline>();
        outline.effectColor = Wine;
        outline.effectDistance = new Vector2(3f, -3f);
        Text hidden = Label(field.transform, "Hidden Text", "", 56, Color.clear, Vector2.zero,
            new Vector2(1260f, 90f), Regular);
        hidden.supportRichText = false;
        Text typed = Label(field.transform, "Typed Text", "", 60, Brown, Vector2.zero,
            new Vector2(1260f, 90f), Bold);
        var input = field.gameObject.AddComponent<InputField>();
        input.targetGraphic = field;
        input.textComponent = hidden;
        input.characterLimit = 60;
        input.lineType = InputField.LineType.SingleLine;
        input.customCaretColor = true;
        input.caretColor = Color.clear;
        input.selectionColor = Color.clear;

        Text attempts = Label(sheet.transform, "Attempts", "", 42, Brown, new Vector2(0f, -318f),
            new Vector2(1500f, 50f), Bold);
        Text feedback = Label(sheet.transform, "Feedback", "", 42, Wine, new Vector2(0f, -370f),
            new Vector2(1500f, 50f), Bold);
        Button check = MakeButton(sheet.transform, "Check", "בדקו תשובה", Center, new Vector2(280f, -455f),
            new Vector2(500f, 105f));
        Button close = MakeButton(sheet.transform, "Close", "חזרה לשוק", Center, new Vector2(-280f, -455f),
            new Vector2(500f, 105f));

        // ---- Paused (the browser released the mouse)
        RectTransform pause = Screen(canvasObject.transform, "Pause", new Color(0f, 0f, 0f, 0.35f));
        Button resume = MakeButton(pause, "Resume", "לחצו להמשך", Center, Vector2.zero, new Vector2(640f, 150f));

        // ---- Win or lose
        RectTransform end = Screen(canvasObject.transform, "End", Shade);
        Image result = Box(end, "Panel", Center, Vector2.zero, new Vector2(1700f, 960f), Parchment);
        Text endTitle = Label(result.transform, "Title", "", 104, Wine, new Vector2(0f, 330f),
            new Vector2(1620f, 140f), Bold);
        Text endBody = Label(result.transform, "Body", "", 64, Brown, new Vector2(0f, 20f),
            new Vector2(1620f, 420f), Bold);
        Button replay = MakeButton(result.transform, "Replay", "שחקו שוב", Center, new Vector2(0f, -340f),
            new Vector2(560f, 140f));

        // ---- Components that connect the screens to the game
        var flow = canvasObject.AddComponent<A4ScreenFlow>();
        Set(flow, "puzzle", puzzle);
        Set(flow, "introScreen", intro.gameObject);
        Set(flow, "hudScreen", hud.gameObject);
        Set(flow, "answerScreen", answer.gameObject);
        Set(flow, "pauseScreen", pause.gameObject);
        Set(flow, "endScreen", end.gameObject);
        Set(flow, "startButton", start);
        Set(flow, "resumeButton", resume);
        Set(flow, "solveButton", solve);
        Set(flow, "closeAnswerButton", close);
        Set(flow, "replayButton", replay);

        var answerView = answer.gameObject.AddComponent<A4AnswerView>();
        Set(answerView, "puzzle", puzzle);
        Set(answerView, "input", input);
        Set(answerView, "typedText", typed);
        Set(answerView, "attemptsText", attempts);
        Set(answerView, "feedbackText", feedback);
        Set(answerView, "checkButton", check);

        var journalView = canvasObject.AddComponent<A4JournalView>();
        Set(journalView, "puzzle", puzzle);
        Set(journalView, "counterText", counter);
        Set(journalView, "journalText", journal);
        Set(journalView, "toast", toast.gameObject);
        Set(journalView, "toastText", toastText);
        Set(journalView, "journalLineLength", 76);
        Set(journalView, "toastLineLength", 56);

        var promptView = canvasObject.AddComponent<A4PromptView>();
        Set(promptView, "interactor", interactor);
        Set(promptView, "prompt", prompt.gameObject);
        Set(promptView, "promptText", promptText);

        var endView = canvasObject.AddComponent<A4EndView>();
        Set(endView, "puzzle", puzzle);
        Set(endView, "titleText", endTitle);
        Set(endView, "bodyText", endBody);
        Set(endView, "lineLength", 50);

        hud.gameObject.SetActive(false);
        answer.gameObject.SetActive(false);
        pause.gameObject.SetActive(false);
        end.gameObject.SetActive(false);
    }

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    private static RectTransform Screen(Transform parent, string name, Color color)
    {
        var screen = new GameObject(name, typeof(RectTransform));
        var rect = (RectTransform)screen.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        if (color.a > 0f) screen.AddComponent<Image>().color = color;
        return rect;
    }

    private static Image Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
        Color color)
    {
        var box = new GameObject(name, typeof(RectTransform));
        Place((RectTransform)box.transform, parent, anchor, position, size);
        var image = box.AddComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 0.4f;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Creates a text object. Pass lineLength to wrap long Hebrew text.</summary>
    private static Text Label(Transform parent, string name, string value, int fontSize, Color color,
        Vector2 position, Vector2 size, Font font, int lineLength = int.MaxValue)
    {
        var label = new GameObject(name, typeof(RectTransform));
        Place((RectTransform)label.transform, parent, Center, position, size);
        var text = label.AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.lineSpacing = 1.05f;
        text.raycastTarget = false;
        text.text = A4Rtl.Display(value, lineLength);
        return text;
    }

    private static Button MakeButton(Transform parent, string name, string caption, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        Image image = Box(parent, name, anchor, position, size, Gold);
        image.raycastTarget = true;
        var shadow = image.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
        shadow.effectDistance = new Vector2(4f, -5f);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;
        Label(image.transform, "Text", caption, 56, Brown, Vector2.zero, size, Bold);
        return button;
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 anchor, Vector2 position,
        Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
#endif
