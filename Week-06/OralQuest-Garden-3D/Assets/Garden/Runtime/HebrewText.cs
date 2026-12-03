// Copied from the OralQuest project (same author). Converts logical-order Hebrew to the visual order uGUI Text draws.
using System.Collections.Generic;
using System.Text;

/// <summary>Converts logical-order Hebrew into the visual order that uGUI Text draws.</summary>
public static class HebrewText
{
    public static string Display(string logical, int maxCharsPerLine = int.MaxValue)
    {
        if (string.IsNullOrEmpty(logical)) return string.Empty;
        var lines = new List<string>();
        foreach (string paragraph in logical.Split('\n'))
        {
            // Wrap before reversing, otherwise the line order comes out upside down.
            var line = new StringBuilder();
            foreach (string word in paragraph.Split(' '))
            {
                if (line.Length > 0 && line.Length + 1 + word.Length > maxCharsPerLine)
                {
                    lines.Add(Reverse(line.ToString()));
                    line.Clear();
                }
                if (line.Length > 0) line.Append(' ');
                line.Append(word);
            }
            lines.Add(Reverse(line.ToString()));
        }
        return string.Join("\n", lines);
    }

    private static string Reverse(string line)
    {
        var result = new StringBuilder(line.Length);
        int i = line.Length - 1;
        while (i >= 0)
        {
            if (!IsLeftToRight(line[i])) { result.Append(Mirror(line[i--])); continue; }
            // Numbers and Latin words keep their own reading order.
            int start = i;
            while (start > 0 && (IsLeftToRight(line[start - 1]) ||
                   (start > 1 && "/.:".IndexOf(line[start - 1]) >= 0 && IsLeftToRight(line[start - 2]))))
                start--;
            result.Append(line, start, i - start + 1);
            i = start - 1;
        }
        return result.ToString();
    }

    private static bool IsLeftToRight(char c) =>
        (c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

    private static char Mirror(char c)
    {
        switch (c)
        {
            case '(': return ')';
            case ')': return '(';
            case '[': return ']';
            case ']': return '[';
            default: return c;
        }
    }
}
