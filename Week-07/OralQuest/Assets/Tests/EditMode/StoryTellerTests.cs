using System;
using System.Collections.Generic;
using NUnit.Framework;

public class StoryTellerTests
{
    private const int LevelCount = 4;
    private const int MaxLineLength = 70;
    private static readonly string[] ForbiddenWords = { "טעית", "טעות", "נכשל", "הפסד", "הפסדת", "שגיאה", "עונש" };

    private StoryTeller teller;

    [SetUp]
    public void CreateTeller() => teller = new StoryTeller();

    private static IEnumerable<TimeOfDay> AllTimes() => (TimeOfDay[])Enum.GetValues(typeof(TimeOfDay));

    private static List<string> AllCatalogIds()
    {
        var ids = new List<string>();
        foreach (GardenPiece piece in GardenPieceCatalog.Create()) ids.Add(piece.id);
        return ids;
    }

    private static IEnumerable<string> AllLines(StoryChapter chapter)
    {
        yield return chapter.title;
        foreach (string line in chapter.openingLines) yield return line;
        yield return chapter.closingLine;
        if (chapter.giftSentence != "") yield return chapter.giftSentence;
    }

    private static bool ContainsHebrew(string text)
    {
        foreach (char c in text)
        {
            if (c >= '֐' && c <= '׿') return true;
        }
        return false;
    }

    [Test]
    public void EveryLevelAndTime_GivesHebrewText_WithAndWithoutPieces()
    {
        foreach (List<string> placed in new[] { new List<string>(), AllCatalogIds() })
        {
            for (int level = 0; level < LevelCount; level++)
            {
                foreach (TimeOfDay time in AllTimes())
                {
                    StoryChapter chapter = teller.GetChapter(level, time, placed);
                    Assert.AreEqual(level, chapter.levelIndex);
                    Assert.IsNotEmpty(chapter.openingLines);
                    Assert.IsNotEmpty(chapter.OpeningText);
                    foreach (string line in AllLines(chapter))
                    {
                        Assert.IsNotEmpty(line, $"level {level} {time}");
                        Assert.IsTrue(ContainsHebrew(line), line);
                    }
                }
            }
        }
    }

    [Test]
    public void TitlesAreDifferentForEachLevel()
    {
        var titles = new HashSet<string>();
        for (int level = 0; level < LevelCount; level++)
        {
            titles.Add(teller.GetChapter(level, TimeOfDay.Morning, null).title);
        }
        Assert.AreEqual(LevelCount, titles.Count);
    }

    [Test]
    public void NothingBuilt_HasNoGiftAndStillOpensWarmly()
    {
        StoryChapter chapter = teller.GetChapter(0, TimeOfDay.Morning, new List<string>());
        Assert.AreEqual("", chapter.giftSentence);
        Assert.AreEqual(1, chapter.openingLines.Length);
    }

    [Test]
    public void EveryPlacedPiece_CanBeMentionedInTheOpening()
    {
        foreach (GardenPiece piece in GardenPieceCatalog.Create())
        {
            bool mentioned = false;
            for (int level = 0; level < LevelCount && !mentioned; level++)
            {
                foreach (TimeOfDay time in AllTimes())
                {
                    StoryChapter chapter = teller.GetChapter(level, time, new List<string> { piece.id });
                    Assert.AreEqual(2, chapter.openingLines.Length, piece.id);
                    Assert.IsNotEmpty(chapter.giftSentence, piece.id);
                    if (chapter.OpeningText.Contains(piece.displayName)) mentioned = true;
                }
            }
            Assert.IsTrue(mentioned, piece.id);
        }
    }

    [Test]
    public void UnknownNullAndDuplicateIds_DoNotThrow()
    {
        var odd = new List<string> { null, "", "unknown", "fence", "fence" };
        Assert.DoesNotThrow(() => teller.GetChapter(1, TimeOfDay.Noon, odd));
        StoryChapter chapter = teller.GetChapter(1, TimeOfDay.Noon, new List<string> { "unknown", null });
        Assert.AreEqual(1, chapter.openingLines.Length);
        Assert.AreEqual("", chapter.giftSentence);
    }

    [Test]
    public void OutOfRangeInput_DoesNotThrowAndUsesNearestChapter()
    {
        Assert.DoesNotThrow(() => teller.GetChapter(-5, (TimeOfDay)99, null));
        Assert.AreEqual(0, teller.GetChapter(-5, TimeOfDay.Morning, null).levelIndex);
        Assert.AreEqual(LevelCount - 1, teller.GetChapter(40, TimeOfDay.Morning, null).levelIndex);
    }

    [Test]
    public void SameInput_GivesSameText()
    {
        var placed = new List<string> { "path", "bench", "pond" };
        StoryChapter a = teller.GetChapter(2, TimeOfDay.Evening, placed);
        StoryChapter b = teller.GetChapter(2, TimeOfDay.Evening, placed);
        Assert.AreEqual(a.OpeningText, b.OpeningText);
        Assert.AreEqual(a.giftSentence, b.giftSentence);
    }

    [Test]
    public void Texts_AreShortAndNeverNegative()
    {
        var placed = AllCatalogIds();
        var lists = new[] { new List<string>(), placed };
        foreach (List<string> list in lists)
        {
            for (int level = 0; level < LevelCount; level++)
            {
                foreach (TimeOfDay time in AllTimes())
                {
                    foreach (string line in AllLines(teller.GetChapter(level, time, list)))
                    {
                        Assert.LessOrEqual(line.Length, MaxLineLength, line);
                        foreach (string word in ForbiddenWords) StringAssert.DoesNotContain(word, line);
                    }
                }
            }
        }
        Assert.LessOrEqual(StoryTeller.GuidedWelcomeLine.Length, MaxLineLength);
    }

    [Test]
    public void PlacedIds_ReadsTheSlotsOfTheBuild()
    {
        var build = new GardenBuild();
        build.GrantPiece();
        build.GrantPiece();
        build.Place("path", 3);
        build.Place("fence", 1);
        CollectionAssert.AreEqual(new[] { "fence", "path" }, teller.PlacedIds(build));
        Assert.IsEmpty(teller.PlacedIds(null));
    }
}
