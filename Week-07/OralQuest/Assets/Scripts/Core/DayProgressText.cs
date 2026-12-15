using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

/// <summary>Writes the practice history as neutral Hebrew lines: what was done, never a score.</summary>
public static class DayProgressText
{
    public const string Empty = "עדיין אין תרגול רשום";

    // Slashes keep a date together when HebrewText reorders the line; hyphens would not.
    private const string ShortDateFormat = "dd'/'MM";

    /// <summary>One line per day, in the order given. Logical order, lines separated by '\n'.</summary>
    public static string Lines(IReadOnlyList<DayProgress> days)
    {
        if (days == null || days.Count == 0) return Empty;
        var text = new StringBuilder();
        foreach (DayProgress day in days)
        {
            if (text.Length > 0) text.Append('\n');
            text.Append(Line(day));
        }
        return text.ToString();
    }

    public static string Line(DayProgress day) => string.Format(CultureInfo.InvariantCulture,
        "{0}: ביקורים {1}, חזרות {2}, החזקות {3}", ShortDate(day.date), day.visits, day.repetitions, day.holds);

    private static string ShortDate(string stored)
    {
        bool parsed = DateTime.TryParseExact(stored, DailyVisitLog.DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date);
        return parsed ? date.ToString(ShortDateFormat, CultureInfo.InvariantCulture) : stored;
    }
}
