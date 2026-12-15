using System.Collections.Generic;

/// <summary>The default chores. The numbers come from the speech therapist handouts.</summary>
public static class ChoreCatalog
{
    public const string WindId = "wind";
    public const string ChicksId = "chicks";
    public const string SunId = "sun";
    public const string BeeId = "bee";

    public const int DefaultRepetitions = LevelDefaults.TherapistRepetitions;
    public const float DefaultHoldSeconds = 5f;

    private const string HandoutName = "תרגילים אורומוטוריים למטופלים";

    public static List<ChoreDefinition> Create()
    {
        return new List<ChoreDefinition>
        {
            new ChoreDefinition
            {
                id = WindId,
                title = "רוח",
                instruction = "פותחים את הפה, ואז מכווצים את השפתיים, כמו רוח קלה",
                metaphor = "הרוח מנפחת את הלחיים ומנשבת את העלים מהשביל",
                kind = ChoreKind.Repetition,
                repetitions = DefaultRepetitions,
                holdSeconds = DefaultHoldSeconds,
                sourceHandout = HandoutName + ", תרגיל 1",
            },
            new ChoreDefinition
            {
                id = ChicksId,
                title = "גוזלים פותחים מקור",
                instruction = "פותחים את הפה לאט, ונשארים כך עוד רגע",
                metaphor = "הגוזלים בקן פותחים מקור ומחכים לאוכל",
                kind = ChoreKind.Hold,
                repetitions = DefaultRepetitions,
                holdSeconds = DefaultHoldSeconds,
                sourceHandout = HandoutName + ", תרגיל 2",
            },
            new ChoreDefinition
            {
                id = SunId,
                title = "שמש זורחת",
                instruction = "מחייכים חיוך רחב, ונשארים כך כמו השמש",
                metaphor = "השמש עולה לאט מעל הגדר ומחממת את הגינה",
                kind = ChoreKind.Hold,
                repetitions = DefaultRepetitions,
                holdSeconds = DefaultHoldSeconds,
                sourceHandout = HandoutName + ", תרגיל 3",
            },
            new ChoreDefinition
            {
                id = BeeId,
                title = "דבורה בין פרחים",
                instruction = "מחייכים, ואז מכווצים את השפתיים, ושוב, כמו דבורה מפרח לפרח",
                metaphor = "הדבורה עפה מפרח לפרח ואוספת צוף",
                kind = ChoreKind.Alternate,
                repetitions = DefaultRepetitions,
                holdSeconds = DefaultHoldSeconds,
                sourceHandout = HandoutName + ", תרגיל 4",
            },
        };
    }

    /// <summary>Finds a chore by id. Returns null for a missing list or an unknown id.</summary>
    public static ChoreDefinition Find(IList<ChoreDefinition> chores, string id)
    {
        if (chores == null || string.IsNullOrEmpty(id)) return null;
        foreach (ChoreDefinition chore in chores)
        {
            if (chore != null && chore.id == id) return chore;
        }
        return null;
    }
}
