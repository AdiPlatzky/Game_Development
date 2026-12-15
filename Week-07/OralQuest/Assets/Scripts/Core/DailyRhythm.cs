using System;

/// <summary>
/// The daily rhythm of the garden: the light follows the clock and the lantern lights up
/// after enough visits today. Nothing is ever taken away for a missed visit.
/// </summary>
public class DailyRhythm
{
    public const int DefaultMorningStartHour = 5;
    public const int DefaultNoonStartHour = 11;
    public const int DefaultEveningStartHour = 17;
    public const int DefaultVisitsPerDay = 3;
    public const int MinVisitsPerDay = 1;
    private const int LastHour = 23;

    private int morningStartHour = DefaultMorningStartHour;
    private int noonStartHour = DefaultNoonStartHour;
    private int eveningStartHour = DefaultEveningStartHour;
    private int visitsPerDay = DefaultVisitsPerDay;

    public int MorningStartHour { get => morningStartHour; set => morningStartHour = ClampHour(value); }
    public int NoonStartHour { get => noonStartHour; set => noonStartHour = ClampHour(value); }
    public int EveningStartHour { get => eveningStartHour; set => eveningStartHour = ClampHour(value); }

    /// <summary>Visits that light the lantern. At least MinVisitsPerDay.</summary>
    public int VisitsPerDay
    {
        get => visitsPerDay;
        set => visitsPerDay = Math.Max(MinVisitsPerDay, value);
    }

    /// <summary>
    /// Checks evening first, then noon, then morning. Hours before the morning start count as evening (night).
    /// </summary>
    public TimeOfDay GetTimeOfDay(DateTime now)
    {
        int hour = now.Hour;
        if (hour >= eveningStartHour) return TimeOfDay.Evening;
        if (hour >= noonStartHour) return TimeOfDay.Noon;
        if (hour >= morningStartHour) return TimeOfDay.Morning;
        return TimeOfDay.Evening;
    }

    public bool LanternLit(int visitsToday) => visitsToday >= visitsPerDay;

    private static int ClampHour(int hour) => Math.Max(0, Math.Min(LastHour, hour));
}
