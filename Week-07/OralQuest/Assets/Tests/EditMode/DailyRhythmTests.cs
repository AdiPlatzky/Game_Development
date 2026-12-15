using System;
using NUnit.Framework;

public class DailyRhythmTests
{
    private DailyRhythm rhythm;

    [SetUp]
    public void CreateRhythm() => rhythm = new DailyRhythm();

    private static DateTime At(int hour) => new DateTime(2026, 12, 11, hour, 30, 0);

    [Test]
    public void Hours_MapToTimeOfDay()
    {
        Assert.AreEqual(TimeOfDay.Morning, rhythm.GetTimeOfDay(At(8)));
        Assert.AreEqual(TimeOfDay.Noon, rhythm.GetTimeOfDay(At(13)));
        Assert.AreEqual(TimeOfDay.Evening, rhythm.GetTimeOfDay(At(19)));
    }

    [Test]
    public void Boundaries_BelongToTheLaterPart()
    {
        Assert.AreEqual(TimeOfDay.Morning, rhythm.GetTimeOfDay(At(DailyRhythm.DefaultMorningStartHour)));
        Assert.AreEqual(TimeOfDay.Morning, rhythm.GetTimeOfDay(At(DailyRhythm.DefaultNoonStartHour - 1)));
        Assert.AreEqual(TimeOfDay.Noon, rhythm.GetTimeOfDay(At(DailyRhythm.DefaultNoonStartHour)));
        Assert.AreEqual(TimeOfDay.Evening, rhythm.GetTimeOfDay(At(DailyRhythm.DefaultEveningStartHour)));
    }

    [Test]
    public void Night_CountsAsEvening()
    {
        Assert.AreEqual(TimeOfDay.Evening, rhythm.GetTimeOfDay(At(2)));
        Assert.AreEqual(TimeOfDay.Evening, rhythm.GetTimeOfDay(At(23)));
    }

    [Test]
    public void EditableHours_ChangeTheResult()
    {
        rhythm.NoonStartHour = 9;
        Assert.AreEqual(TimeOfDay.Noon, rhythm.GetTimeOfDay(At(9)));
    }

    [Test]
    public void Hours_AreClamped()
    {
        rhythm.MorningStartHour = -4;
        rhythm.EveningStartHour = 99;
        Assert.AreEqual(0, rhythm.MorningStartHour);
        Assert.AreEqual(23, rhythm.EveningStartHour);
    }

    [Test]
    public void Lantern_LightsAtVisitsPerDay()
    {
        Assert.AreEqual(3, rhythm.VisitsPerDay);
        Assert.IsFalse(rhythm.LanternLit(0));
        Assert.IsFalse(rhythm.LanternLit(2));
        Assert.IsTrue(rhythm.LanternLit(3));
        Assert.IsTrue(rhythm.LanternLit(7));
    }

    [Test]
    public void Lantern_NegativeVisits_StaysOff()
    {
        Assert.IsFalse(rhythm.LanternLit(-1));
    }

    [Test]
    public void VisitsPerDay_IsClampedAndChangesTheLantern()
    {
        rhythm.VisitsPerDay = 0;
        Assert.AreEqual(DailyRhythm.MinVisitsPerDay, rhythm.VisitsPerDay);
        rhythm.VisitsPerDay = 5;
        Assert.IsFalse(rhythm.LanternLit(4));
        Assert.IsTrue(rhythm.LanternLit(5));
    }
}
