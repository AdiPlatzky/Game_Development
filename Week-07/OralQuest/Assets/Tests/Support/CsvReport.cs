using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>
/// Writes balance reports to the folder BalanceReports in the project root (outside Assets,
/// so Unity does not import them). Nothing here is read back by the game.
/// </summary>
public static class CsvReport
{
    public const string FolderName = "BalanceReports";
    private const string NumberFormat = "0.###";

    public static string FolderPath
    {
        get
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, FolderName);
        }
    }

    public static string Number(float value) => value.ToString(NumberFormat, CultureInfo.InvariantCulture);

    public static string Flag(bool value) => value ? "1" : "0";

    /// <summary>Writes the file (replacing an older one) and returns its full path.</summary>
    public static string Write(string fileName, string header, IEnumerable<string> rows)
    {
        Directory.CreateDirectory(FolderPath);
        string path = Path.Combine(FolderPath, fileName);
        var lines = new List<string> { header };
        lines.AddRange(rows);
        File.WriteAllLines(path, lines);
        return path;
    }
}
