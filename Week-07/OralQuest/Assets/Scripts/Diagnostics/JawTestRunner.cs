using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// A development screen, not part of the game: asks for one mouth or jaw movement at a time and
/// saves every camera sample to BalanceReports, so we can see which movements the camera can
/// tell apart before building an exercise on them. Only numbers are saved, never pictures.
/// </summary>
public class JawTestRunner : MonoBehaviour
{
    [SerializeField] private DeviceCameraController cameraSource;
    [SerializeField] private FaceLandmarkDetector detector;
    [SerializeField] private Font font;
    [SerializeField, Min(1)] private float readySeconds = 3f;
    [SerializeField, Min(1)] private float holdSeconds = 4f;
    [SerializeField, Min(1)] private int rounds = 2;

    private struct Move
    {
        public string key, text;
        public Move(string key, string text) { this.key = key; this.text = text; }
    }

    private static readonly Move[] Moves = {
        new Move("rest", "פנים רפויות, לא זזים"),
        new Move("upperOverLower", "לסגור כשהשפה העליונה מכסה את התחתונה, ולהחזיק"),
        new Move("closed", "לסגור את הפה רגיל"),
        new Move("lowerOverUpper", "לסגור כשהשפה התחתונה מכסה את העליונה, ולהחזיק"),
    };

    private readonly List<string> rows = new List<string>();
    private int step = -1;
    private float stepStart;
    private int lastSample;
    private string savedPath;

    private int StepCount => Moves.Length * rounds;
    private bool Running => step >= 0 && step < StepCount;
    private bool Holding => Running && Time.unscaledTime - stepStart >= readySeconds;

    private void Update()
    {
        if (!Running) return;
        if (detector.SampleNumber != lastSample)
        {
            lastSample = detector.SampleNumber;
            Record();
        }
        if (Time.unscaledTime - stepStart < readySeconds + holdSeconds) return;
        step++;
        stepStart = Time.unscaledTime;
        if (step >= StepCount) Save();
    }

    private void Begin()
    {
        rows.Clear();
        var header = new StringBuilder("round,move,holding,face,noseShift,chinShift,lipShift,chinDrop");
        for (int i = 0; i < detector.ScoreCount; i++) header.Append(",s").Append(i);
        rows.Add(header.ToString());
        savedPath = null;
        lastSample = detector.SampleNumber;
        step = 0;
        stepStart = Time.unscaledTime;
    }

    private void Record()
    {
        var row = new StringBuilder();
        row.Append(step / Moves.Length + 1).Append(',').Append(Moves[step % Moves.Length].key);
        row.Append(Holding ? ",1" : ",0").Append(detector.HasFace ? ",1" : ",0");
        foreach (float value in new[] { detector.NoseShift, detector.ChinShift, detector.LipShift, detector.ChinDrop })
            row.Append(',').Append(value.ToString("F4", CultureInfo.InvariantCulture));
        for (int i = 0; i < detector.ScoreCount; i++)
            row.Append(',').Append(detector.Score(i).ToString("F4", CultureInfo.InvariantCulture));
        rows.Add(row.ToString());
    }

    private void Save()
    {
        string folder = Path.Combine(Application.dataPath, "..", "BalanceReports");
        Directory.CreateDirectory(folder);
        savedPath = Path.GetFullPath(Path.Combine(folder,
            "jaw_test_" + System.DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture) + ".csv"));
        File.WriteAllLines(savedPath, rows);
    }

    private void OnGUI()
    {
        // The camera picture, mirrored like a mirror, so right is right.
        var cam = cameraSource.CameraTexture;
        if (cam != null && cam.isPlaying && cam.width > 16)
        {
            float height = Screen.height * 0.6f;
            float width = height * cam.width / cam.height;
            if (width > Screen.width) { width = Screen.width; height = width * cam.height / cam.width; }
            GUI.DrawTextureWithTexCoords(new Rect((Screen.width - width) / 2f, 0f, width, height), cam,
                new Rect(1f, 0f, -1f, 1f));
        }

        float unit = Screen.height / 20f;
        float top = Screen.height * 0.62f;
        if (step < 0)
        {
            Line(top, "בדיקה קצרה, קצת יותר מדקה", unit * 0.8f, Color.white);
            Line(top + unit, "אפשר לעצור בכל רגע אם משהו כואב", unit * 0.7f, Color.white);
            if (Button(top + unit * 2.5f, unit * 1.6f, "להתחיל")) Begin();
        }
        else if (Running)
        {
            float passed = Time.unscaledTime - stepStart;
            bool hold = Holding;
            Line(top, hold ? "עכשיו" : "להתכונן, פנים רפויות", unit * 0.8f, hold ? Color.green : Color.yellow);
            Line(top + unit * 1.2f, Moves[step % Moves.Length].text, unit, Color.white);
            float filled = hold ? (passed - readySeconds) / holdSeconds : passed / readySeconds;
            var bar = new Rect(Screen.width * 0.15f, top + unit * 3f, Screen.width * 0.7f, unit * 0.4f);
            Fill(bar, new Color(1f, 1f, 1f, 0.2f));
            bar.width *= Mathf.Clamp01(filled);
            Fill(bar, hold ? Color.green : Color.yellow);
            Line(top + unit * 4f, detector.HasFace ? "" : "לא רואים את הפנים", unit * 0.7f, Color.red);
        }
        else
        {
            Line(top, "סיימנו, תודה. אפשר לעצור ולסגור", unit, Color.white);
            GUI.Label(new Rect(0f, top + unit * 2f, Screen.width, unit), savedPath,
                new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter });
        }
    }

    private void Line(float y, string text, float size, Color color)
    {
        var style = new GUIStyle(GUI.skin.label) { font = font, fontSize = Mathf.RoundToInt(size * 0.75f), alignment = TextAnchor.MiddleCenter };
        style.normal.textColor = color;
        GUI.Label(new Rect(0f, y, Screen.width, size * 1.4f), text, style);
    }

    private bool Button(float y, float height, string text)
    {
        var style = new GUIStyle(GUI.skin.button) { font = font, fontSize = Mathf.RoundToInt(height * 0.5f) };
        return GUI.Button(new Rect(Screen.width * 0.3f, y, Screen.width * 0.4f, height), text, style);
    }

    private static void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
