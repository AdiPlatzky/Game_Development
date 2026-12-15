using System;
using NUnit.Framework;

public class DailyVisitLogTests
{
    private static DateTime At(int day, int hour, int minute = 0, int second = 0) =>
        new DateTime(2026, 12, day, hour, minute, second);

    [Test]
    public void NewLog_HasNoVisits()
    {
        Assert.AreEqual(0, new DailyVisitLog().VisitsToday(At(11, 9)));
    }

    [Test]
    public void SameDay_IncrementsTheCount()
    {
        var log = new DailyVisitLog();
        Assert.AreEqual(1, log.AddVisit(At(11, 8)));
        Assert.AreEqual(2, log.AddVisit(At(11, 13)));
        Assert.AreEqual(3, log.AddVisit(At(11, 19)));
        Assert.AreEqual(3, log.VisitsToday(At(11, 21)));
    }

    [Test]
    public void NewDay_ResetsTheCount()
    {
        var log = new DailyVisitLog();
        log.AddVisit(At(11, 8));
        log.AddVisit(At(11, 13));
        Assert.AreEqual(1, log.AddVisit(At(12, 8)));
        Assert.AreEqual(1, log.VisitsToday(At(12, 9)));
    }

    [Test]
    public void VisitsToday_IsZeroWhenStoredDayIsNotToday()
    {
        var log = new DailyVisitLog();
        log.AddVisit(At(11, 8));
        Assert.AreEqual(0, log.VisitsToday(At(12, 8)));
        Assert.AreEqual(0, log.VisitsToday(At(10, 8)));
    }

    [Test]
    public void Midnight_StartsANewDay()
    {
        var log = new DailyVisitLog();
        log.AddVisit(At(11, 23, 59, 59));
        Assert.AreEqual(1, log.VisitsToday(At(11, 23, 59, 59)));
        Assert.AreEqual(0, log.VisitsToday(At(12, 0, 0, 0)));
        Assert.AreEqual(1, log.AddVisit(At(12, 0, 0, 0)));
    }

    [Test]
    public void DayKey_UsesTheFixedFormat()
    {
        Assert.AreEqual("2026-12-05", DailyVisitLog.DayKey(new DateTime(2026, 12, 5, 7, 0, 0)));
    }

    [Test]
    public void Json_RoundTripKeepsDayAndCount()
    {
        var log = new DailyVisitLog();
        log.AddVisit(At(11, 8));
        log.AddVisit(At(11, 9));

        DailyVisitLog restored = DailyVisitLog.Parse(log.ToJson());

        Assert.AreEqual(2, restored.VisitsToday(At(11, 10)));
        Assert.AreEqual(0, restored.VisitsToday(At(12, 10)));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("not json at all")]
    [TestCase("{{{{")]
    [TestCase("[1,2,3]")]
    [TestCase("{\"visits\":-4,\"date\":\"2026-12-11\"}")]
    public void Parse_ToleratesEmptyAndCorruptText(string text)
    {
        DailyVisitLog log = null;
        Assert.DoesNotThrow(() => log = DailyVisitLog.Parse(text));
        Assert.IsNotNull(log);
        Assert.AreEqual(0, log.VisitsToday(At(11, 10)));
        Assert.DoesNotThrow(() => log.AddVisit(At(11, 10)));
        Assert.AreEqual(1, log.VisitsToday(At(11, 10)));
    }
}
