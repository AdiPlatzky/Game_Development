using System;
using System.Collections.Generic;
using NUnit.Framework;

public class GardeningTests
{
    private const string Today = "2026-01-02";

    private static YardSave Started()
    {
        YardSave yard = YardSave.Parse(null);
        yard.StartVisit("slot");
        return yard;
    }

    private static List<YardJob> Offered(YardSave yard, TherapistSettings settings = null) =>
        YardJobs.Offered(yard, settings ?? new TherapistSettings(), Today);

    private static void Do(YardSave yard, YardJob job)
    {
        yard.visitWorked.Add(job.Place);
        yard.visitStages.Add(job.stage);
    }

    [Test]
    public void Patient_ChoosesAmongEverythingTheTherapistLeftOn()
    {
        List<YardJob> offered = Offered(Started());

        Assert.AreEqual(YardSave.PlotCount, offered.FindAll(j => j.area == YardArea.Bed).Count);
        foreach (YardArea area in new[] { YardArea.Trees, YardArea.RightTree, YardArea.LeftTree,
                     YardArea.Path, YardArea.Duck, YardArea.Bird })
            Assert.IsTrue(offered.Exists(j => j.area == area), area + " is missing.");
        Assert.IsFalse(offered.Exists(j => j.area == YardArea.Corner), "Decorating comes after the exercises.");
    }

    [Test]
    public void OneVisit_NeverAsksForTheSameMovementTwice()
    {
        YardSave yard = Started();
        var settings = new TherapistSettings { stagesPerVisit = 10 };
        var movements = new List<StageMovement>();

        List<YardJob> offered = Offered(yard, settings);
        while (offered.Count > 0 && offered[0].area != YardArea.Corner)
        {
            movements.Add(GardeningStageCatalog.MovementOf(offered[0].stage));
            Do(yard, offered[0]);
            offered = Offered(yard, settings);
        }

        CollectionAssert.AllItemsAreUnique(movements);
    }

    [Test]
    public void TreesAndPath_AreTheSameMovement_SoOnlyOneOfThem()
    {
        YardSave yard = Started();
        Do(yard, Offered(yard).Find(j => j.area == YardArea.Trees));

        Assert.IsFalse(Offered(yard).Exists(j => j.area == YardArea.Path));
    }

    [Test]
    public void SwitchedOffJobs_AreNotOffered()
    {
        var settings = new TherapistSettings();
        settings.SetEnabled(GardeningStage.Soil, false);
        settings.SetEnabled(GardeningStage.TreeLeft, false);
        settings.SetEnabled(GardeningStage.FeedDuck, false);

        List<YardJob> offered = Offered(Started(), settings);

        Assert.IsTrue(offered.TrueForAll(j => settings.IsEnabled(j.stage)));
        Assert.IsFalse(offered.Exists(j => j.area == YardArea.LeftTree || j.area == YardArea.Duck));
    }

    [Test]
    public void AfterTheTherapistNumber_OnlyTheGiftIsLeft()
    {
        YardSave yard = Started();
        var settings = new TherapistSettings { stagesPerVisit = 3 };
        for (int i = 0; i < 3; i++) Do(yard, Offered(yard, settings)[0]);

        List<YardJob> offered = Offered(yard, settings);

        Assert.AreEqual(1, offered.Count);
        Assert.AreEqual(YardArea.Corner, offered[0].area);
        Assert.AreEqual(3, YardJobs.Done(yard));
    }

    [Test]
    public void VisitLength_IsNeverMoreThanWhatCanBeDone()
    {
        var settings = new TherapistSettings { stagesPerVisit = 8 };
        foreach (GardeningStage stage in new[] { GardeningStage.Soil, GardeningStage.Holes, GardeningStage.Water,
                     GardeningStage.Grow, GardeningStage.Firm, GardeningStage.TreeRight, GardeningStage.TreeLeft,
                     GardeningStage.Whistle })
            settings.SetEnabled(stage, false);

        // Left on: the trees and the path (one movement between them) and the duck.
        Assert.AreEqual(2, YardJobs.PerVisit(Started(), settings));
    }

    [Test]
    public void ChoosingASeed_IsNotCountedAsAnExercise()
    {
        YardSave yard = Started();
        yard.visitStages.Add(GardeningStage.Sow);

        Assert.AreEqual(0, YardJobs.Done(yard));
    }

    [Test]
    public void EveryPartOfTheDay_IsItsOwnVisit()
    {
        var morning = new DateTime(2026, 1, 2, 8, 0, 0);

        Assert.AreEqual(VisitSlot.Key(morning), VisitSlot.Key(morning.AddHours(1)));
        Assert.AreNotEqual(VisitSlot.Key(morning), VisitSlot.Key(morning.AddHours(5)));
        Assert.AreNotEqual(VisitSlot.Key(morning), VisitSlot.Key(morning.AddDays(1)));
    }

    [Test]
    public void VisitInHand_SurvivesSaving()
    {
        YardSave yard = YardSave.Parse(null);
        yard.StartVisit("slot");
        Do(yard, Offered(yard)[0]);
        yard.visitClosed = true;

        YardSave loaded = YardSave.Parse(yard.ToJson());

        Assert.AreEqual("slot", loaded.visitSlot);
        CollectionAssert.AreEqual(yard.visitStages, loaded.visitStages);
        CollectionAssert.AreEqual(yard.visitWorked, loaded.visitWorked);
        Assert.IsTrue(loaded.visitClosed);
    }

    [Test]
    public void WorkOutsideTheBeds_DoesNotSkipBedSteps()
    {
        var plot = new GardenPlot();
        plot.Complete(GardeningStage.Prune);
        plot.Complete(GardeningStage.Sweep);
        plot.Complete(GardeningStage.Design);

        Assert.AreEqual(0, plot.stagesDone);
    }

    [Test]
    public void FinishedBed_CanStillBeWatered_OncePerVisit()
    {
        YardSave yard = Started();
        foreach (GardenPlot plot in yard.plots) plot.stagesDone = GardenPlot.StageCount;

        YardJob care = Offered(yard).Find(j => j.area == YardArea.Bed);
        Do(yard, care);

        Assert.AreEqual(GardeningStage.Water, care.stage);
        Assert.IsFalse(care.needed);
        Assert.IsFalse(Offered(yard).Exists(j => j.area == YardArea.Bed), "Watering came already.");
    }

    [Test]
    public void Sowing_CannotBeSwitchedOff_DecoratingCan()
    {
        var settings = new TherapistSettings();
        settings.SetEnabled(GardeningStage.Sow, false);
        settings.SetEnabled(GardeningStage.Design, false);

        Assert.IsTrue(settings.IsEnabled(GardeningStage.Sow));
        Assert.IsFalse(settings.IsEnabled(GardeningStage.Design));
    }

    [Test]
    public void Bed_NeverGoesBackwards()
    {
        var plot = new GardenPlot();
        plot.Complete(GardeningStage.Water);
        plot.Complete(GardeningStage.Soil);

        Assert.AreEqual(Array.IndexOf(GardenPlot.Steps, GardeningStage.Water) + 1, plot.stagesDone);
    }

    [Test]
    public void Settings_SurviveSavingAndAreClamped()
    {
        var settings = new TherapistSettings { repetitions = 500, holdSeconds = 0f, stagesPerVisit = 0 };
        settings.SetEnabled(GardeningStage.Prune, false);

        TherapistSettings loaded = TherapistSettings.Parse(settings.ToJson());

        Assert.AreEqual(TherapistSettings.MaxRepetitions, loaded.repetitions);
        Assert.AreEqual(TherapistSettings.MinHoldSeconds, loaded.holdSeconds);
        Assert.AreEqual(TherapistSettings.MinStagesPerVisit, loaded.stagesPerVisit);
        Assert.IsFalse(loaded.IsEnabled(GardeningStage.Prune));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("not json {")]
    public void DamagedSave_GivesDefaults(string json)
    {
        Assert.AreEqual(TherapistSettings.DefaultStagesPerVisit, TherapistSettings.Parse(json).stagesPerVisit);
        Assert.AreEqual(0, ProgressLog.Parse(json).days.Count);
    }

    [Test]
    public void ProgressLog_GroupsByDay_NewestFirst_AndIsBounded()
    {
        var log = new ProgressLog();
        var first = new DateTime(2026, 1, 1, 9, 0, 0);
        log.AddVisit(first);
        log.AddRepetitions(first, 5);
        log.AddHold(first);
        log.AddVisit(first.AddHours(4));

        Assert.AreEqual(1, log.days.Count);
        Assert.AreEqual(2, log.days[0].visits);
        Assert.AreEqual(5, log.days[0].repetitions);

        for (int i = 1; i <= ProgressLog.MaxDaysKept + 3; i++) log.AddVisit(first.AddDays(i));

        Assert.AreEqual(ProgressLog.MaxDaysKept, log.days.Count);
        List<DayProgress> latest = log.Latest(2);
        Assert.AreEqual(DailyVisitLog.DayKey(first.AddDays(ProgressLog.MaxDaysKept + 3)), latest[0].date);
    }

    [Test]
    public void EveryStep_HasAHebrewTitle()
    {
        foreach (GardeningStage stage in Enum.GetValues(typeof(GardeningStage)))
        {
            Assert.IsNotEmpty(GardeningStageCatalog.TitleOf(stage));
            Assert.IsNotEmpty(GardeningStageCatalog.ExerciseOf(stage));
        }
    }
}
