using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The cartoon mouth mirror and the therapist's screen. Everything is created under the HUD canvas, and
/// building again replaces it, so it can be used by every scene that has such a canvas.
/// </summary>
public static partial class GardenSceneBuilder
{
    private const string HudCanvasName = "GardenUI";
    private const string MirrorName = "Mouth mirror";
    private const string TherapistButtonName = "Therapist button";
    private const string TherapistPanelName = "Therapist panel";

    // Portrait, from the top: the cards and the event banner end near 610, the leaves start near 880.
    private const float MirrorTop = 630f;
    private const float TherapistCardWidth = 1000f;
    private const float TherapistCardHeight = 1730f;
    private const float TherapistLandscapeScale = 0.63f;

    private static readonly Color SkinColor = new Color(1f, 0.85f, 0.66f);
    private static readonly Color HairColor = new Color(0.6f, 0.42f, 0.25f);
    private static readonly Color EyeColor = new Color(0.1f, 0.1f, 0.12f);
    private static readonly Color LipColor = new Color(0.85f, 0.38f, 0.31f);
    private static readonly Color MouthInsideColor = new Color(0.42f, 0.12f, 0.1f);
    private static readonly Color RowColor = new Color(0.93f, 0.89f, 0.77f, 1f);

    /// <summary>
    /// Builds the mirror, the "מטפלת" button and the therapist panel on the HUD of the open scene.
    /// A scene with another canvas name passes its canvas; mirrorTop and siblingIndex let it choose
    /// where the mirror stands and what may draw over it.
    /// </summary>
    private static void BuildTherapistAndMirror(Canvas canvas = null, float mirrorTop = MirrorTop, int siblingIndex = 0,
        float mirrorScale = 1f)
    {
        if (canvas == null)
        {
            GameObject found = GameObject.Find(HudCanvasName);
            if (found != null) canvas = found.GetComponent<Canvas>();
        }
        if (canvas == null)
        {
            Debug.LogError("Therapist screen: no canvas named " + HudCanvasName + " in the open scene.");
            return;
        }

        Transform ui = canvas.transform;
        var hud = ui.GetComponent<ResponsiveHud>();
        var entries = new List<ResponsiveHud.Entry>();
        if (hud != null) entries.AddRange(hud.entries);
        RemoveTherapistAndMirror(ui, entries);

        RectTransform mirror = BuildMirror(ui, mirrorTop, entries, mirrorScale);
        Button open = BuildTherapistButton(ui, mirrorTop, entries);
        mirror.SetSiblingIndex(siblingIndex);
        open.transform.SetSiblingIndex(siblingIndex);
        BuildTherapistPanel(ui, open, entries);

        if (hud == null) hud = AddHud(canvas, entries);
        hud.entries = entries.ToArray();
        EditorUtility.SetDirty(hud);
    }

    private static void RemoveTherapistAndMirror(Transform ui, List<ResponsiveHud.Entry> entries)
    {
        var oldView = ui.GetComponent<TherapistPanelView>();
        if (oldView != null) Object.DestroyImmediate(oldView);
        foreach (string name in new[] { MirrorName, TherapistButtonName, TherapistPanelName })
        {
            Transform old = ui.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
        entries.RemoveAll(entry => entry.rect == null);
    }

    // ---------------------------------------------------------------- mouth mirror

    private static RectTransform BuildMirror(Transform ui, float top, List<ResponsiveHud.Entry> entries, float scale)
    {
        Vector2 size = new Vector2(200f, 240f);
        Vector2 topLeft = new Vector2(0f, 1f);
        Image card = Card(ui, MirrorName, topLeft, topLeft, new Vector2(20f, -top), size, Cream);
        var ring = card.gameObject.AddComponent<Outline>();
        ring.effectColor = ButtonGreen;
        ring.effectDistance = new Vector2(6f, 6f);
        ring.enabled = false;

        Vector2 faceAt = new Vector2(0f, 28f);
        Disc(card.transform, "Hair", faceAt + new Vector2(0f, 12f), new Vector2(172f, 168f), HairColor);
        // Behind the face: only its lower edge shows, and it slides sideways with the jaw.
        Image chin = Disc(card.transform, "Chin", faceAt + new Vector2(0f, -68f), new Vector2(100f, 62f), SkinColor);
        Image face = Disc(card.transform, "Face", faceAt, new Vector2(164f, 160f), SkinColor);
        Disc(face.transform, "Left eye", new Vector2(-32f, 22f), new Vector2(18f, 22f), EyeColor);
        Disc(face.transform, "Right eye", new Vector2(32f, 22f), new Vector2(18f, 22f), EyeColor);
        Image lips = Disc(face.transform, "Lips", new Vector2(0f, -34f), new Vector2(56f, 16f), LipColor);
        Image inner = Disc(lips.transform, "Inside", Vector2.zero, new Vector2(40f, 0f), MouthInsideColor);

        // The lower half of a disc: a wide open smile.
        Image smile = Disc(face.transform, "Smile", new Vector2(0f, -34f), new Vector2(92f, 72f), MouthInsideColor);
        smile.type = Image.Type.Filled;
        smile.fillMethod = Image.FillMethod.Vertical;
        smile.fillOrigin = (int)Image.OriginVertical.Bottom;
        smile.fillAmount = 0.5f;
        smile.gameObject.SetActive(false);

        HebrewLabel label = Label(card.transform, "Label", 27, InkGreen, new Vector2(0.5f, 0f), new Vector2(0f, 30f),
            new Vector2(190f, 46f), 18);
        label.Set(MouthPoseClassifier.LabelOf(MouthPose.NoFace));

        var view = card.gameObject.AddComponent<MouthMirrorView>();
        Set(view, "detector", Object.FindFirstObjectByType<FaceLandmarkDetector>(FindObjectsInactive.Include));
        Set(view, "lips", lips.rectTransform);
        Set(view, "inner", inner.rectTransform);
        Set(view, "chin", chin.rectTransform);
        Set(view, "smile", smile.rectTransform);
        Set(view, "label", label);
        Set(view, "ring", ring);

        // Landscape: the left side, above the progress card and below the speech bubble.
        card.transform.localScale = Vector3.one * scale;
        Responsive(entries, card.rectTransform, Vector2.zero, Vector2.zero, new Vector2(30f, 170f), size, scale);
        return card.rectTransform;
    }

    private static Image Disc(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        Image image = Card(parent, name, Center, Center, position, size, color);
        image.sprite = KnobSprite;
        image.type = Image.Type.Simple;
        return image;
    }

    // ---------------------------------------------------------------- therapist panel

    private static Button BuildTherapistButton(Transform ui, float top, List<ResponsiveHud.Entry> entries)
    {
        Vector2 size = new Vector2(190f, 90f);
        // MakeButton places by the center of the button.
        Button button = MakeButton(ui, TherapistButtonName, Vector2.one, new Vector2(-115f, -top - 45f), size,
            ButtonBrown, "מטפלת", 44);
        Responsive(entries, (RectTransform)button.transform, new Vector2(0f, 1f), Center, new Vector2(125f, -75f), size);
        return button;
    }

    private static void BuildTherapistPanel(Transform ui, Button open, List<ResponsiveHud.Entry> entries)
    {
        RectTransform root = FullScreen(ui, TherapistPanelName);
        DimBackground(root);
        Vector2 size = new Vector2(TherapistCardWidth, TherapistCardHeight);
        Image card = Card(root, "Card", Center, Center, Vector2.zero, size, Cream);
        card.raycastTarget = true;
        Vector2 top = new Vector2(0.5f, 1f);
        Label(card.transform, "Title", 76, InkGreen, top, new Vector2(0f, -70f), new Vector2(900f, 100f)).Set("מטפלת");
        Label(card.transform, "Subtitle", 40, SoftGreen, top, new Vector2(0f, -150f), new Vector2(900f, 60f), 50)
            .Set("מה המטופל יתבקש לעשות, וכמה. משפיע מהביקור הבא.");

        // Two columns, read from the right: the job, and under it the exercise it asks for.
        const float FirstRow = -245f, RowSpacing = 112f, Column = 238f;
        float y = FirstRow;
        var rows = new List<TherapistPanelView.StageRow>();
        foreach (GardeningStage stage in System.Enum.GetValues(typeof(GardeningStage)))
        {
            if (stage == GardeningStage.Sow) continue;
            bool rightColumn = rows.Count % 2 == 0;
            rows.Add(BuildStageRow(card.transform, stage, new Vector2(rightColumn ? Column : -Column, y)));
            if (!rightColumn) y -= RowSpacing;
        }

        const float StepperSpacing = 100f;
        y -= 20f;
        TherapistPanelView.Stepper reps = BuildStepper(card.transform, "Repetitions", "חזרות", y);
        TherapistPanelView.Stepper hold = BuildStepper(card.transform, "Hold seconds", "זמן החזקה (שניות)", y - StepperSpacing);
        TherapistPanelView.Stepper stages = BuildStepper(card.transform, "Stages per visit", "משימות בביקור", y - 2f * StepperSpacing);
        y -= 3f * StepperSpacing;

        Label(card.transform, "Progress title", 48, InkGreen, top, new Vector2(0f, y), new Vector2(900f, 70f), 40)
            .Set("תרגול בימים האחרונים");
        HebrewLabel progress = Label(card.transform, "Progress", 36, InkGreen, top, new Vector2(0f, y - 210f),
            new Vector2(940f, 340f), 80);
        progress.GetComponent<Text>().alignment = TextAnchor.UpperCenter;

        Button close = MakeButton(card.transform, "Close button", new Vector2(0.5f, 0f), new Vector2(0f, 75f),
            new Vector2(420f, 110f), ButtonGreen, "סגירה", 56);

        Responsive(entries, card.rectTransform, Center, Center, Vector2.zero, size, TherapistLandscapeScale);

        var view = ui.gameObject.AddComponent<TherapistPanelView>();
        Set(view, "panel", root.gameObject);
        Set(view, "openButton", open);
        Set(view, "closeButton", close);
        Set(view, "progressText", progress);
        view.stageRows = rows.ToArray();
        view.repetitions = reps;
        view.holdSeconds = hold;
        view.stagesPerVisit = stages;
        EditorUtility.SetDirty(view);
        root.gameObject.SetActive(false);
    }

    /// <summary>A full-width row that switches one step; the whole row can be pressed.</summary>
    private static TherapistPanelView.StageRow BuildStageRow(Transform card, GardeningStage stage, Vector2 position)
    {
        Image row = Card(card, "Stage " + stage, new Vector2(0.5f, 1f), Center, position,
            new Vector2(460f, 102f), RowColor);
        row.raycastTarget = true;
        Image box = Card(row.transform, "Box", Center, Center, new Vector2(185f, 0f), new Vector2(56f, 56f), Color.white);
        Image mark = Disc(box.transform, "Mark", Vector2.zero, new Vector2(40f, 40f), ButtonGreen);
        Label(row.transform, "Name", 36, InkGreen, Center, new Vector2(-35f, 20f), new Vector2(370f, 48f), 30)
            .Set(GardeningStageCatalog.TitleOf(stage));
        Label(row.transform, "Exercise", 27, SoftGreen, Center, new Vector2(-35f, -24f), new Vector2(370f, 40f), 34)
            .Set(GardeningStageCatalog.ExerciseOf(stage));

        var toggle = row.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = row;
        toggle.graphic = mark;
        toggle.isOn = true;
        return new TherapistPanelView.StageRow { stage = stage, toggle = toggle };
    }

    /// <summary>The name on the right, then minus, value and plus from left to right.</summary>
    private static TherapistPanelView.Stepper BuildStepper(Transform card, string name, string title, float y)
    {
        RectTransform row = Rect(card, name, new Vector2(0.5f, 1f), Center, new Vector2(0f, y), new Vector2(900f, 90f));
        Label(row, "Name", 44, InkGreen, Center, new Vector2(200f, 0f), new Vector2(480f, 80f), 30).Set(title);
        var stepper = new TherapistPanelView.Stepper
        {
            minus = MakeButton(row, "Minus", Center, new Vector2(-380f, 0f), new Vector2(100f, 86f), ButtonBrown, "-", 60),
            value = Label(row, "Value", 52, InkGreen, Center, new Vector2(-250f, 0f), new Vector2(140f, 80f), 10),
            plus = MakeButton(row, "Plus", Center, new Vector2(-120f, 0f), new Vector2(100f, 86f), ButtonBrown, "+", 60),
        };
        return stepper;
    }
}
