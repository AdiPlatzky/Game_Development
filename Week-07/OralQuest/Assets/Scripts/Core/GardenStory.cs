using System;

/// <summary>
/// The story Nechama tells, adapted from the player's own Twine story "הגינה שלי" (assignment 5). Four
/// chapters, one for each level, in short pages. One choice, the first plant, comes back in later pages.
/// Deterministic, never negative, and it promises nothing about health.
/// </summary>
public static class GardenStory
{
    public const int ChapterCount = 4;

    /// <summary>What can be planted first. The first one is used until the player chooses.</summary>
    public static readonly string[] Plants = { "ורד", "לימון", "נענע" };

    private static readonly string[] Titles =
    {
        "פרק א: הזמנה לגינה",
        "פרק ב: הנבטים הראשונים",
        "פרק ג: ניצנים בדרך",
        "פרק ד: הגינה פורחת",
    };

    // {0} is the chosen plant. The choice page is the one at ChoicePage of the first chapter.
    private static readonly string[][] Pages =
    {
        new[]
        {
            "אחרי חורף ארוך וקשה יוצאים שוב אל המרפסת. העציצים ריקים. על הכיסא מונח פתק:",
            "\"שמרתי לכם זרעים. אין שום מהירות. נחמה, מהדלת ממול.\"",
            "נחמה מגיעה עם קנקן תה. \"הגינה הזאת לא ממהרת,\" היא אומרת. \"מה נשתול ראשון?\"",
            "שתלתם {0}. נחמה מוזגת תה. \"גם לנוח זה לטפל בגינה. הזרע יחכה.\"",
        },
        new[]
        {
            "האדמה זזה, ונבט ירוק קטן יוצא. נחמה מוחאת כפיים בשקט.",
            "כמה ביקורים אחר כך, ציפור קטנה עם נוצות מבריקות מתיישבת על המעקה. זאת צופית, והיא עוד חוששת.",
            "יושבים בשקט ומחייכים, והשמש יוצאת מבין העננים. צופית נשארת רגע ארוך יותר.",
        },
        new[]
        {
            "בלילה נושבת רוח חזקה. עלים מפוזרים בכל מקום, וצופית איננה. ה{0} עומד.",
            "\"החורף מנסה לחזור,\" אומרת נחמה. היא אוחזת במטאטא ומספרת:",
            "\"גם אני הפסקתי לטפל בגינה שלי, פעם. מאז שאתם כאן חזרתי אליה.\"",
            "על ה{0} מופיעים ניצנים. צופית חוזרת, ומביאה חומר לקן.",
        },
        new[]
        {
            "הכול פורח. ועדת הגינה השכונתית שולחת הזמנה לחג הפריחה.",
            "אתם ונחמה יושבים מול הפריחה. ריח ה{0} ממלא את המרפסת.",
            "בקן של צופית נשמע ציוץ חדש. ביקור אחר ביקור, הגינה חזרה להיות שלכם.",
            "נחמה מניחה שקית זרעים חדשה: \"לעונה הבאה.\"",
        },
    };

    private const int ChoiceChapter = 0, ChoicePage = 2;

    public static string TitleOf(int chapter) => Titles[Clamp(chapter, ChapterCount)];

    public static int PageCount(int chapter) => Pages[Clamp(chapter, ChapterCount)].Length;

    /// <summary>The page on which the player chooses the plant before going on.</summary>
    public static bool AsksForPlant(int chapter, int page) => chapter == ChoiceChapter && page == ChoicePage;

    /// <summary>The words of one page. Numbers out of range use the nearest chapter and page.</summary>
    public static string Page(int chapter, int page, int plant)
    {
        string[] pages = Pages[Clamp(chapter, ChapterCount)];
        return string.Format(pages[Clamp(page, pages.Length)], Plants[Clamp(plant, Plants.Length)]);
    }

    private static int Clamp(int value, int count) => Math.Max(0, Math.Min(count - 1, value));
}
