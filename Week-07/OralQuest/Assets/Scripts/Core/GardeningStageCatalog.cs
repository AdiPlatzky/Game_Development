/// <summary>Which movement a gardening job asks for.</summary>
public enum StageMovement
{
    /// <summary>Open the mouth, then pucker the lips.</summary>
    OpenPucker,
    /// <summary>Open the mouth, then close it with the upper lip over the lower one.</summary>
    OpenLipCover,
    /// <summary>Hold puckered lips.</summary>
    Pucker,
    /// <summary>Hold a wide smile.</summary>
    HoldSmile,
    /// <summary>Roll the lips in, then let them out.</summary>
    LipsInOut,
    /// <summary>Move the jaw to one side, then to the other.</summary>
    JawSideToSide,
    /// <summary>Hold the jaw to the right.</summary>
    JawRight,
    /// <summary>Hold the jaw to the left.</summary>
    JawLeft,
    /// <summary>Smile, then pucker the lips.</summary>
    SmilePucker,
    /// <summary>Open the mouth, then close it.</summary>
    OpenClose,
    /// <summary>No mouth movement: the patient chooses (a seed, a design).</summary>
    Choice,
}

/// <summary>Hebrew names and movement of every gardening job.</summary>
public static class GardeningStageCatalog
{
    public static StageMovement MovementOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Soil: return StageMovement.OpenLipCover;
            case GardeningStage.Holes: return StageMovement.OpenPucker;
            case GardeningStage.Water: return StageMovement.Pucker;
            case GardeningStage.Grow: return StageMovement.HoldSmile;
            case GardeningStage.Prune: return StageMovement.JawSideToSide;
            case GardeningStage.Sweep: return StageMovement.JawSideToSide;
            case GardeningStage.Firm: return StageMovement.LipsInOut;
            case GardeningStage.TreeRight: return StageMovement.JawRight;
            case GardeningStage.TreeLeft: return StageMovement.JawLeft;
            case GardeningStage.Whistle: return StageMovement.SmilePucker;
            case GardeningStage.FeedDuck: return StageMovement.OpenClose;
            default: return StageMovement.Choice;
        }
    }

    /// <summary>True for a movement that is held; the others are counted in repetitions.</summary>
    public static bool IsHold(StageMovement movement) =>
        movement == StageMovement.Pucker || movement == StageMovement.HoldSmile ||
        movement == StageMovement.JawRight || movement == StageMovement.JawLeft;

    public static string TitleOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Soil: return "מכינים אדמה";
            case GardeningStage.Holes: return "עושים חורים לזרעים";
            case GardeningStage.Sow: return "זורעים";
            case GardeningStage.Water: return "משקים";
            case GardeningStage.Grow: return "הצמחים גדלים";
            case GardeningStage.Prune: return "גוזמים";
            case GardeningStage.Sweep: return "מטאטאים עלים";
            case GardeningStage.Firm: return "מהדקים את האדמה";
            case GardeningStage.TreeRight: return "מטפלים בעץ הימני";
            case GardeningStage.TreeLeft: return "מטפלים בעץ השמאלי";
            case GardeningStage.Whistle: return "שורקים לצופית";
            case GardeningStage.FeedDuck: return "מאכילים את הברווז";
            default: return "מעצבים את הגינה";
        }
    }

    /// <summary>The short name of the exercise, for the therapist's screen.</summary>
    public static string ExerciseOf(GardeningStage stage)
    {
        switch (MovementOf(stage))
        {
            case StageMovement.OpenPucker: return "פתיחה ואז נשיקה";
            case StageMovement.OpenLipCover: return "פתיחה ושפה עליונה על התחתונה";
            case StageMovement.Pucker: return "נשיקה";
            case StageMovement.HoldSmile: return "חיוך";
            case StageMovement.LipsInOut: return "שפתיים פנימה והחוצה";
            case StageMovement.JawSideToSide: return "לסת מצד לצד";
            case StageMovement.JawRight: return "לסת ימינה";
            case StageMovement.JawLeft: return "לסת שמאלה";
            case StageMovement.SmilePucker: return "חיוך ונשיקה לסירוגין";
            case StageMovement.OpenClose: return "פתיחה וסגירה";
            default: return "בחירה";
        }
    }
}
