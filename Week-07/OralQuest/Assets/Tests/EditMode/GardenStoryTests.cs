using NUnit.Framework;

public class GardenStoryTests
{
    // A page that is longer than this does not fit the story card.
    private const int MaxPageLength = 140;

    [Test]
    public void EveryLevelHasAChapter_WithShortPages()
    {
        Assert.AreEqual(4, GardenStory.ChapterCount);
        for (int chapter = 0; chapter < GardenStory.ChapterCount; chapter++)
        {
            Assert.IsNotEmpty(GardenStory.TitleOf(chapter));
            Assert.Greater(GardenStory.PageCount(chapter), 1);
            for (int page = 0; page < GardenStory.PageCount(chapter); page++)
            for (int plant = 0; plant < GardenStory.Plants.Length; plant++)
            {
                string text = GardenStory.Page(chapter, page, plant);
                Assert.IsNotEmpty(text);
                Assert.LessOrEqual(text.Length, MaxPageLength);
                StringAssert.DoesNotContain("{", text);
            }
        }
    }

    [Test]
    public void TheChosenPlant_ComesBackInALaterChapter()
    {
        StringAssert.Contains(GardenStory.Plants[2], GardenStory.Page(2, 0, 2));
    }

    [Test]
    public void ThereIsOneChoicePage_AndItIsNotTheLastOfItsChapter()
    {
        int choices = 0;
        for (int chapter = 0; chapter < GardenStory.ChapterCount; chapter++)
        for (int page = 0; page < GardenStory.PageCount(chapter); page++)
        {
            if (!GardenStory.AsksForPlant(chapter, page)) continue;
            choices++;
            Assert.Less(page, GardenStory.PageCount(chapter) - 1);
        }
        Assert.AreEqual(1, choices);
    }
}
