using System;
using NUnit.Framework;
using UnityEngine;

public class DifficultyAdvisorTests
{
    private static VisitRecord Visit(int help, int wrong) =>
        new VisitRecord { helpPresses = help, wrongChoices = wrong };

    [Test]
    public void NoVisits_KeepsTheLevel()
    {
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(new VisitRecord[0]));
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(null));
    }

    [Test]
    public void TwoOfLastThreeStruggling_EasesDown()
    {
        var visits = new[] { Visit(0, 0), Visit(2, 0), Visit(0, 2) };
        Assert.AreEqual(DifficultyAdvice.EaseDown, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void AHintRequestInTwoOfThreeVisits_EasesDown()
    {
        // The hint can be asked for only once a visit, so one press must already count.
        var visits = new[] { Visit(1, 0), Visit(0, 0), Visit(1, 0) };
        Assert.AreEqual(DifficultyAdvice.EaseDown, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void AHintRequestInOneOfThreeVisits_IsNotEnough()
    {
        var visits = new[] { Visit(0, 0), Visit(1, 0), Visit(0, 0) };
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void OneStrugglingVisit_IsNotEnough()
    {
        var visits = new[] { Visit(0, 0), Visit(0, 0), Visit(3, 0) };
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void OnlyTheLastThreeVisitsCount()
    {
        var visits = new[] { Visit(5, 5), Visit(5, 5), Visit(0, 0), Visit(0, 0), Visit(0, 0) };
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void FiveCalmVisits_OffersAHarderLevel()
    {
        var visits = new[] { Visit(0, 0), Visit(0, 0), Visit(0, 0), Visit(0, 0), Visit(0, 0) };
        Assert.AreEqual(DifficultyAdvice.OfferHarder, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void FourCalmVisits_AreNotEnoughToOfferHarder()
    {
        var visits = new[] { Visit(0, 0), Visit(0, 0), Visit(0, 0), Visit(0, 0) };
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(visits));
    }

    [Test]
    public void OneHelpPressInFiveVisits_DoesNotOfferHarder()
    {
        var visits = new[] { Visit(0, 0), Visit(1, 0), Visit(0, 0), Visit(0, 0), Visit(0, 0) };
        Assert.AreEqual(DifficultyAdvice.Keep, DifficultyAdvisor.Advise(visits));
    }
}

public class LiveConfigTests
{
    private const string ValidJson = "{\"version\":1,\"events\":[{\"id\":\"spring\",\"enabled\":true," +
        "\"startUtc\":\"2026-12-01T00:00:00Z\",\"endUtc\":\"2027-03-01T00:00:00Z\"," +
        "\"title\":\"t\",\"message\":\"m\",\"dustColor\":\"#F27BA5\",\"backgroundColor\":\"#A9D8A0\"}]}";

    [Test]
    public void ValidConfig_IsParsed()
    {
        LiveConfig config = LiveConfig.Parse(ValidJson);
        Assert.IsNotNull(config);
        Assert.AreEqual("spring", config.events[0].id);
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("not json")]
    [TestCase("{\"events\":[]}")]
    public void UnusableText_ReturnsNull(string text)
    {
        Assert.IsNull(LiveConfig.Parse(text));
    }

    [Test]
    public void EventInsideItsDates_IsActive()
    {
        LiveConfig config = LiveConfig.Parse(ValidJson);
        Assert.IsNotNull(config.FindActive(new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void EventOutsideItsDates_IsNotActive()
    {
        LiveConfig config = LiveConfig.Parse(ValidJson);
        Assert.IsNull(config.FindActive(new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc)));
        Assert.IsNull(config.FindActive(new DateTime(2027, 3, 1, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void DisabledEvent_IsNeverActive()
    {
        LiveConfig config = LiveConfig.Parse(ValidJson.Replace("\"enabled\":true", "\"enabled\":false"));
        Assert.IsNull(config.FindActive(new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void EventWithBadDate_IsNeverActive()
    {
        LiveConfig config = LiveConfig.Parse(ValidJson.Replace("2026-12-01T00:00:00Z", "nonsense"));
        Assert.IsNull(config.FindActive(new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc)));
    }
}

public class HebrewTextTests
{
    [Test]
    public void EmptyText_GivesEmptyText()
    {
        Assert.AreEqual(string.Empty, HebrewText.Display(null));
        Assert.AreEqual(string.Empty, HebrewText.Display(""));
    }

    [Test]
    public void HebrewWord_IsReversedForDisplay()
    {
        Assert.AreEqual("םולש", HebrewText.Display("שלום"));
    }

    [Test]
    public void Numbers_KeepTheirReadingOrder()
    {
        Assert.AreEqual("12 גבא", HebrewText.Display("אבג 12"));
    }

    [Test]
    public void Brackets_AreMirrored()
    {
        // Reversed order plus mirrored brackets keeps the brackets around the same word.
        Assert.AreEqual("(בא)", HebrewText.Display("(אב)"));
    }

    [Test]
    public void LongText_IsWrappedBeforeReversing()
    {
        Assert.AreEqual("דג בא\nוה", HebrewText.Display("אב גד הו", 5));
    }
}

public class EasingTests
{
    private const float Overshoot = 1.7f;
    private const float Tolerance = 0.0001f;

    [Test]
    public void OutBack_StartsAtZeroAndEndsAtOne()
    {
        Assert.AreEqual(0f, Easing.OutBack(0f, Overshoot), Tolerance);
        Assert.AreEqual(1f, Easing.OutBack(1f, Overshoot), Tolerance);
    }

    [Test]
    public void OutBack_OvershootsBeforeSettling()
    {
        float max = 0f;
        for (float t = 0f; t <= 1f; t += 0.05f) max = Mathf.Max(max, Easing.OutBack(t, Overshoot));
        Assert.Greater(max, 1f);
    }

    [Test]
    public void OutBack_WithoutOvershoot_NeverExceedsOne()
    {
        for (float t = 0f; t <= 1f; t += 0.05f)
            Assert.LessOrEqual(Easing.OutBack(t, 0f), 1f + Tolerance);
    }

    [Test]
    public void OutBack_ClampsOutOfRangeInput()
    {
        Assert.AreEqual(0f, Easing.OutBack(-5f, Overshoot), Tolerance);
        Assert.AreEqual(1f, Easing.OutBack(5f, Overshoot), Tolerance);
    }
}
