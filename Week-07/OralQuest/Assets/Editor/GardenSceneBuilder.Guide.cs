using UnityEngine;
using UnityEngine.UI;

/// <summary>The row of numbers at the top of the yard, and Tzufit's guide.</summary>
public static partial class GardenSceneBuilder
{
    private const float StatsTop = 14f;
    private const float StatsHeight = 90f;

    private static readonly Color BirdBody = new Color(0.45f, 0.35f, 0.75f);
    private static readonly Color BirdHead = new Color(0.25f, 0.45f, 0.75f);
    private static readonly Color BirdChest = new Color(0.98f, 0.66f, 0.2f);
    private static readonly Color GuideArrow = new Color(0.86f, 0.36f, 0.24f);

    private static void BuildStats(YardSession session, Transform ui, System.Collections.Generic.List<ResponsiveHud.Entry> entries)
    {
        Vector2 top = new Vector2(0.5f, 1f);
        Image card = Card(ui, "Stats", top, top, new Vector2(0f, -StatsTop), new Vector2(1040f, StatsHeight), Cream);
        // Drawn first, so the therapist panel and the story cover it.
        card.transform.SetSiblingIndex(0);
        var labels = new HebrewLabel[3];
        for (int i = 0; i < labels.Length; i++)
            labels[i] = Label(card.transform, "Stat " + i, 36, InkGreen, Center, new Vector2(345f * (1 - i), 0f),
                new Vector2(340f, 70f), 30);
        KeepInLandscape(entries, card.rectTransform);

        var view = ui.gameObject.AddComponent<YardStatsView>();
        Set(view, "session", session);
        Set(view, "jobs", labels[0]);
        Set(view, "visits", labels[1]);
        Set(view, "days", labels[2]);
    }

    private static void BuildGuide(YardSession session, Transform ui, RectTransform instructionCard,
        RectTransform progressCard, System.Collections.Generic.List<ResponsiveHud.Entry> entries)
    {
        Vector2 topRight = Vector2.one;
        Button ask = MakeButton(ui, "Guide button", topRight, new Vector2(-145f, -YardMirrorTop - 160f),
            new Vector2(250f, 90f), BirdBody, "איפה מסתכלים?", 32);
        Responsive(entries, (RectTransform)ask.transform, new Vector2(0f, 1f), Center, new Vector2(155f, -180f),
            new Vector2(250f, 90f));
        // Under the panels, like the therapist button.
        ask.transform.SetSiblingIndex(ui.Find(TherapistButtonName).GetSiblingIndex());

        // Above the game, under the therapist panel.
        RectTransform layer = FullScreen(ui, "Guide");
        layer.SetSiblingIndex(ui.Find(TherapistPanelName).GetSiblingIndex());

        Image bubble = Card(layer, "Bubble", Center, Center, Vector2.zero, new Vector2(570f, 210f), Color.white);
        var edge = bubble.gameObject.AddComponent<Outline>();
        edge.effectColor = BirdBody;
        edge.effectDistance = new Vector2(6f, 6f);
        HebrewLabel words = Label(bubble.transform, "Words", 48, InkGreen, Center, Vector2.zero,
            new Vector2(540f, 180f), 22);

        // An arrow pointing up: a shaft and two slanted strokes.
        RectTransform arrow = Rect(layer, "Arrow", Center, Center, Vector2.zero, new Vector2(100f, 120f));
        Stroke(arrow, "Shaft", new Vector2(0f, -10f), new Vector2(26f, 100f), 0f);
        Stroke(arrow, "Left", new Vector2(-24f, 24f), new Vector2(26f, 76f), -45f);
        Stroke(arrow, "Right", new Vector2(24f, 24f), new Vector2(26f, 76f), 45f);

        RectTransform bird = DrawBird(layer);

        var view = ui.gameObject.AddComponent<YardGuideView>();
        Set(view, "session", session);
        Set(view, "layer", layer);
        Set(view, "bubble", bubble.rectTransform);
        Set(view, "words", words);
        Set(view, "arrow", arrow);
        Set(view, "bird", bird);
        Set(view, "askButton", ask);
        Set(view, "instructionCard", instructionCard);
        Set(view, "mirror", (RectTransform)ui.Find(MirrorName));
        Set(view, "progressCard", progressCard);
    }

    /// <summary>Tzufit, drawn from a few shapes.</summary>
    private static RectTransform DrawBird(Transform parent)
    {
        RectTransform bird = Rect(parent, "Tzufit", Center, Center, Vector2.zero, new Vector2(140f, 110f));
        Image tail = Card(bird, "Tail", Center, Center, new Vector2(58f, -14f), new Vector2(70f, 24f), BirdHead);
        tail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -22f);
        Disc(bird, "Body", new Vector2(8f, -8f), new Vector2(104f, 82f), BirdBody);
        Disc(bird, "Chest", new Vector2(-8f, -20f), new Vector2(66f, 50f), BirdChest);
        Disc(bird, "Wing", new Vector2(24f, -2f), new Vector2(58f, 38f), BirdHead);
        Disc(bird, "Head", new Vector2(-36f, 28f), new Vector2(64f, 62f), BirdHead);
        Disc(bird, "Eye", new Vector2(-46f, 36f), new Vector2(15f, 15f), EyeColor);
        Image beak = Card(bird, "Beak", Center, Center, new Vector2(-84f, 18f), new Vector2(54f, 11f), EyeColor);
        beak.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 14f);
        return bird;
    }

    private static void Stroke(Transform arrow, string name, Vector2 position, Vector2 size, float angle)
    {
        Image image = Card(arrow, name, Center, Center, position, size, GuideArrow);
        image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
