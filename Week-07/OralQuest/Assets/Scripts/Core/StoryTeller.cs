using System;
using System.Collections.Generic;

/// <summary>
/// Tells the gentle story of the garden. Each of the four levels is a chapter. The text depends on
/// the level, the time of day and what the player has already built. It is deterministic (no random),
/// never negative, never promises any effect on health, and never throws on unknown input.
/// </summary>
public class StoryTeller
{
    private const int LevelCount = 4;
    private const int TimeCount = 3;

    /// <summary>The welcome of the guided first level.</summary>
    public const string GuidedWelcomeLine = "שלום, אני נחמה, השכנה. בואו, נשב רגע בגינה. אין מה למהר.";

    private static readonly string[] Titles =
    {
        "פרק א: הזמנה לגינה",
        "פרק ב: הנבטים הראשונים",
        "פרק ג: ניצנים בדרך",
        "פרק ד: הגינה פורחת",
    };

    // [level, time of day: Morning, Noon, Evening]
    private static readonly string[,] Moments =
    {
        {
            "בוקר טוב, אני נחמה. בואו, כוס התה שלי מחכה בגינה.",
            "צהריים טובים. לפני הארוחה נשב רגע בגינה, בלי למהר.",
            "ערב טוב, אני נחמה. הגינה שקטה, ואני שמחה שבאתם.",
        },
        {
            "בוקר טוב. עם כוס התה ראיתי נבטים קטנים בגינה.",
            "צהריים טובים. הנבטים מחכים לכם, ואחר כך הארוחה.",
            "ערב טוב. הנבטים נחים, ואנחנו נעזור להם עוד קצת.",
        },
        {
            "בוקר טוב. עם כוס התה רואים ניצנים חדשים בגינה.",
            "צהריים טובים. צופית אומרת שהניצנים מתחילים להיפתח.",
            "ערב טוב. צופית שרה לניצנים, ואני מחכה לכם בשקט.",
        },
        {
            "בוקר טוב. צופית והאפרוחים מחכים לכם עם כוס התה.",
            "צהריים טובים. הגינה פורחת, ונשב איתכם לפני הארוחה.",
            "ערב טוב. הגינה פורחת, ואפשר לשבת עוד רגע בשקט.",
        },
    };

    private static readonly string[] Closings =
    {
        "תודה שבאתם. הגינה תחכה לכם בפעם הבאה.",
        "הנבטים גדלים לאט. נתראה בקרוב בגינה.",
        "הניצנים מחכים לפרוח. תודה שבאתם.",
        "הגינה פורחת בזכותכם. תודה, ונתראה שוב.",
    };

    private static readonly Dictionary<string, string> PieceMentions = new Dictionary<string, string>
    {
        { "path", "השביל שבניתם מזמין לטייל בגינה." },
        { "fence", "הגדר שהצבתם נראית נהדר." },
        { "pond", "הברכה שלכם נוצצת באור." },
        { "bench", "הספסל שלכם מחכה לכוס תה." },
        { "birdhouse", "בית ציפור שהצבתם מחכה לצופית." },
        { "greenhouse", "החממה שלכם חמימה ונעימה." },
        { "tomatoes", "ערוגת עגבניות שנטעתם מתמלאת בירוק." },
        { "lantern", "הפנס שלכם מחכה לערב." },
    };

    private static readonly Dictionary<string, string> PieceGifts = new Dictionary<string, string>
    {
        { "path", "נחמה הלכה בשביל שלכם עם סל הקטיף, ושמחה מאוד." },
        { "fence", "צופית נחה על הגדר שלכם ושרה לאפרוחים." },
        { "pond", "צופית שתתה מהברכה שלכם, והאפרוחים הציצו מהקן." },
        { "bench", "נחמה ישבה על הספסל שלכם עם כוס תה." },
        { "birdhouse", "האפרוחים של צופית מצאו בית חמים בגינה שלכם." },
        { "greenhouse", "בחממה שלכם גדלו היום שתילים חדשים לנחמה." },
        { "tomatoes", "נחמה קטפה עגבניות מהערוגה שלכם לארוחה." },
        { "lantern", "הפנס שלכם האיר את הגינה, ונחמה אמרה תודה." },
    };

    /// <summary>
    /// The chapter for a level. A level outside 0-3 uses the nearest chapter. Piece ids that are
    /// null or unknown are ignored. Does not change the list.
    /// </summary>
    public StoryChapter GetChapter(int levelIndex, TimeOfDay time, IList<string> placedPieceIds)
    {
        int level = Math.Max(0, Math.Min(LevelCount - 1, levelIndex));
        int timeIndex = Math.Max(0, Math.Min(TimeCount - 1, (int)time));
        List<string> known = KnownIds(placedPieceIds);

        var chapter = new StoryChapter
        {
            levelIndex = level,
            title = Titles[level],
            closingLine = Closings[level],
        };

        string moment = Moments[level, timeIndex];
        if (known.Count == 0)
        {
            chapter.openingLines = new[] { moment };
            return chapter;
        }

        // Different levels and times of day pick different pieces, so the story does not repeat itself.
        string mentioned = known[(level + timeIndex) % known.Count];
        string gifted = known[(level + timeIndex + 1) % known.Count];
        chapter.openingLines = new[] { moment, PieceMentions[mentioned] };
        chapter.giftSentence = PieceGifts[gifted];
        return chapter;
    }

    /// <summary>The ids of the pieces standing in the garden, by slot order. An empty list for null.</summary>
    public List<string> PlacedIds(GardenBuild build)
    {
        var result = new List<string>();
        if (build == null) return result;
        for (int slot = 0; slot < build.SlotCount; slot++)
        {
            string id = build.PieceAt(slot);
            if (id != null) result.Add(id);
        }
        return result;
    }

    private static List<string> KnownIds(IList<string> ids)
    {
        var known = new List<string>();
        if (ids == null) return known;
        foreach (string id in ids)
        {
            if (id != null && PieceMentions.ContainsKey(id) && !known.Contains(id)) known.Add(id);
        }
        return known;
    }
}
