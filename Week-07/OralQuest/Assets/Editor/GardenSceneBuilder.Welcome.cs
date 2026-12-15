using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The welcome card: Tzufit, what the game is for, and how to play in three steps.</summary>
public static partial class GardenSceneBuilder
{
    private static readonly string[] WelcomeSteps =
    {
        "נוגעים בשלט בגינה כדי לבחור משימה.",
        "עושים מול המצלמה את התנועה שעל המסך, לאט ובנוחות.",
        "כשהתנועה נקלטת הפס מתמלא והגינה משתנה. אין שעון ואין הפסד.",
    };

    private static void BuildWelcome(Transform ui, List<ResponsiveHud.Entry> entries)
    {
        Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);
        RectTransform root = FullScreen(ui, "Welcome");
        DimBackground(root);
        // The dim layer blocks touches on the garden behind the card.
        root.GetComponentInChildren<Image>().raycastTarget = true;
        Image card = Card(root, "Card", Center, Center, Vector2.zero, new Vector2(1000f, 1500f), Color.white);
        card.raycastTarget = true;

        RectTransform bird = DrawBird(card.transform);
        bird.anchorMin = bird.anchorMax = top;
        bird.anchoredPosition = new Vector2(0f, -150f);
        bird.localScale = Vector3.one * 1.6f;

        Label(card.transform, "Title", 66, new Color(0.7f, 0.32f, 0.23f), top, new Vector2(0f, -310f),
            new Vector2(940f, 100f), 24).Set("ברוכים הבאים לגינה שלי");
        Label(card.transform, "Goal", 48, InkGreen, top, new Vector2(0f, -470f), new Vector2(920f, 220f), 30)
            .Set("אני צופית. ביחד נטפח את הגינה, ובדרך נתרגל את הפה והלסת, כמו שהמטפלת ביקשה.");

        for (int i = 0; i < WelcomeSteps.Length; i++)
        {
            float y = -730f - i * 190f;
            Image badge = Disc(card.transform, "Number " + (i + 1), Vector2.zero, new Vector2(96f, 96f), ButtonBrown);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = top;
            badge.rectTransform.anchoredPosition = new Vector2(410f, y);
            HebrewLabel digit = Label(badge.transform, "Digit", 56, Color.white, Center, Vector2.zero, new Vector2(96f, 96f), 4);
            digit.Set((i + 1).ToString());
            Label(card.transform, "Step " + (i + 1), 44, InkGreen, top, new Vector2(-40f, y), new Vector2(780f, 170f), 36)
                .Set(WelcomeSteps[i]);
        }

        Button start = MakeButton(card.transform, "Start button", bottom, new Vector2(0f, 120f), new Vector2(620f, 140f),
            ButtonGreen, "בואו נתחיל", 64);
        KeepInLandscape(entries, card.rectTransform);

        var view = ui.gameObject.AddComponent<YardWelcomeView>();
        Set(view, "panel", root.gameObject);
        Set(view, "startButton", start);
        Set(view, "bird", bird);
        // On top of everything in the yard, so it is the first thing seen.
        root.SetAsLastSibling();
    }
}
