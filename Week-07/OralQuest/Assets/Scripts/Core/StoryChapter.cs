/// <summary>
/// One chapter of the garden story: the text Nechama says at the start of a level and the lines
/// at its end. Pure data, built by <see cref="StoryTeller"/>.
/// </summary>
public class StoryChapter
{
    /// <summary>Zero-based level this chapter belongs to.</summary>
    public int levelIndex;
    /// <summary>Chapter title, for example the first chapter's name.</summary>
    public string title = "";
    /// <summary>Opening lines in order: an everyday moment first, then (when something was built) a piece of the garden.</summary>
    public string[] openingLines = new string[0];
    /// <summary>The closing line of the chapter. Never empty.</summary>
    public string closingLine = "";
    /// <summary>A warm sentence about a piece the player built. Empty when nothing is built yet.</summary>
    public string giftSentence = "";

    /// <summary>The opening lines joined into one text for the speech bubble.</summary>
    public string OpeningText => string.Join(" ", openingLines ?? new string[0]);
}
