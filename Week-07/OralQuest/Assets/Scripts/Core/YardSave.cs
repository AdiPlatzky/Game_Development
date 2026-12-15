using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One thing the patient put somewhere in the yard.</summary>
[Serializable]
public class YardItem
{
    public string kind = "";
    public int spot;
}

/// <summary>Everything that makes this patient's garden their own. It only grows.</summary>
[Serializable]
public class YardSave
{
    public const int PlotCount = 3;
    public const int SpotCount = 8;

    public List<GardenPlot> plots = new List<GardenPlot>();
    public int activePlot;
    public string pathType = "";
    /// <summary>The last day the trees were pruned and the path was swept (empty = never).</summary>
    public string prunedDay = "";
    public string sweptDay = "";
    public string decoratedDay = "";
    /// <summary>The visit in hand: its part of the day, the places and jobs done, and whether it ended.</summary>
    public string visitSlot = "";
    public List<string> visitWorked = new List<string>();
    public List<GardeningStage> visitStages = new List<GardeningStage>();
    public bool visitClosed;
    public List<YardItem> items = new List<YardItem>();

    public GardenPlot ActivePlot
    {
        get
        {
            Repair();
            return plots[activePlot];
        }
    }

    /// <summary>The first bed that still has steps left; the first bed when all are finished.</summary>
    public int SuggestedPlot()
    {
        Repair();
        for (int i = 0; i < plots.Count; i++)
            if (!plots[i].IsFinished) return i;
        return 0;
    }

    /// <summary>Remembers the day of work that is not on a bed.</summary>
    public void RecordDay(GardeningStage stage, string day)
    {
        if (stage == GardeningStage.Prune) prunedDay = day;
        else if (stage == GardeningStage.Sweep) sweptDay = day;
        else if (stage == GardeningStage.Design) decoratedDay = day;
    }

    /// <summary>Opens a new visit: everything can be chosen again.</summary>
    public void StartVisit(string slot)
    {
        Repair();
        activePlot = SuggestedPlot();
        visitSlot = slot;
        visitWorked.Clear();
        visitStages.Clear();
        visitClosed = false;
    }

    public string ItemAt(int spot)
    {
        foreach (YardItem item in items)
            if (item.spot == spot) return item.kind;
        return null;
    }

    /// <summary>Puts an item on a free spot. Returns false when the spot is taken or unknown.</summary>
    public bool Place(string kind, int spot)
    {
        if (string.IsNullOrEmpty(kind) || spot < 0 || spot >= SpotCount || ItemAt(spot) != null) return false;
        items.Add(new YardItem { kind = kind, spot = spot });
        return true;
    }

    private void Repair()
    {
        plots ??= new List<GardenPlot>();
        items ??= new List<YardItem>();
        visitStages ??= new List<GardeningStage>();
        visitWorked ??= new List<string>();
        while (plots.Count < PlotCount) plots.Add(new GardenPlot());
        activePlot = Mathf.Clamp(activePlot, 0, PlotCount - 1);
    }

    public string ToJson() => JsonUtility.ToJson(this);

    /// <summary>Returns a fresh yard when the text is missing or damaged.</summary>
    public static YardSave Parse(string json)
    {
        YardSave save = null;
        if (!string.IsNullOrWhiteSpace(json))
        {
            try { save = JsonUtility.FromJson<YardSave>(json); }
            catch (ArgumentException) { save = null; }
        }
        save ??= new YardSave();
        save.Repair();
        return save;
    }
}
