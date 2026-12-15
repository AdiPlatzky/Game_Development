using System;
using NUnit.Framework;

public class YardStatsTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 14, 10, 0, 0);

    [Test]
    public void EmptyLog_ShowsZero()
    {
        var log = new ProgressLog();
        Assert.AreEqual(0, YardStats.PracticeDays(log));
        Assert.AreEqual(0, YardStats.VisitsToday(log, Today));
    }

    [Test]
    public void AMissedDay_DoesNotResetThePracticeDays()
    {
        var log = new ProgressLog();
        log.AddVisit(Today.AddDays(-5));
        log.AddVisit(Today);
        Assert.AreEqual(2, YardStats.PracticeDays(log));
    }

    [Test]
    public void VisitsToday_CountsOnlyTodayAndStopsAtTheMaximum()
    {
        var log = new ProgressLog();
        log.AddVisit(Today.AddDays(-1));
        for (int i = 0; i <= YardStats.VisitsPerDay; i++) log.AddVisit(Today);
        Assert.AreEqual(YardStats.VisitsPerDay, YardStats.VisitsToday(log, Today));
    }
}
