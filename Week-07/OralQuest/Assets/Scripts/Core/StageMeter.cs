using System;

/// <summary>
/// Measures one job of the garden: repetitions of a two-part movement, or one hold.
/// No failure and no countdown: a lost face only pauses.
/// </summary>
public class StageMeter
{
    private readonly StageMovement movement;
    private readonly RepetitionThresholds repetition;
    private readonly ShapeThresholds shape;
    private readonly HoldTracker hold;
    private readonly RepetitionSequence openPucker;
    private readonly AlternationSequence smilePucker;
    private readonly int required;
    private bool halfway;
    private int side;

    public int RepetitionsDone { get; private set; }
    public bool Completed { get; private set; }
    public bool IsHold => hold != null;

    /// <summary>The first part of a two-part repetition was done and the second is awaited.</summary>
    public bool Halfway => halfway;

    /// <summary>Fill amount from 0 to 1.</summary>
    public float Progress => Completed ? 1f : hold != null ? hold.Progress : (float)RepetitionsDone / required;

    public StageMeter(StageMovement movement, TherapistSettings settings, HoldThresholds holdThresholds,
        RepetitionThresholds repetitionThresholds, float drainPerSecond, ShapeThresholds shapeThresholds = null,
        AlternationThresholds alternationThresholds = null)
    {
        if (movement == StageMovement.Choice) throw new ArgumentException("A choice step is not measured.", nameof(movement));
        this.movement = movement;
        repetition = repetitionThresholds;
        shape = shapeThresholds ?? new ShapeThresholds();
        required = Math.Max(TherapistSettings.MinRepetitions, settings.repetitions);
        if (movement == StageMovement.OpenPucker) openPucker = new RepetitionSequence(repetitionThresholds);
        if (movement == StageMovement.SmilePucker)
            smilePucker = new AlternationSequence(alternationThresholds ?? new AlternationThresholds());
        if (!GardeningStageCatalog.IsHold(movement)) return;
        float threshold = movement == StageMovement.HoldSmile ? holdThresholds.smileThreshold
            : movement == StageMovement.Pucker ? repetitionThresholds.puckerThreshold
            : shape.jawSideThreshold;
        hold = new HoldTracker(threshold, settings.holdSeconds) { DrainPerSecond = drainPerSecond };
    }

    /// <summary>Feeds one measurement. Returns true when a repetition was just counted.</summary>
    public bool Feed(MouthSignal signal, float deltaSeconds)
    {
        if (Completed) return false;
        if (hold != null)
        {
            float value = movement == StageMovement.HoldSmile ? signal.smile
                : movement == StageMovement.Pucker ? signal.pucker
                : movement == StageMovement.JawRight ? signal.jawRight
                : signal.jawLeft;
            if (hold.Feed(signal.hasFace, value, deltaSeconds)) Completed = true;
            return false;
        }
        if (!Repeated(signal)) return false;
        Count();
        return true;
    }

    private bool Repeated(MouthSignal signal)
    {
        if (openPucker != null) return openPucker.Feed(signal.hasFace, signal.jawOpen, signal.pucker);
        if (smilePucker != null)
            return smilePucker.Feed(signal.hasFace, signal.smile, signal.pucker, signal.jawOpen);
        if (!signal.hasFace)
        {
            halfway = false;
            side = 0;
            return false;
        }

        bool open = signal.jawOpen >= repetition.openJawThreshold;
        bool closed = signal.jawOpen <= shape.closedJawMax;
        switch (movement)
        {
            case StageMovement.OpenLipCover:
                return TwoParts(open, closed && signal.lipCover >= shape.lipCoverThreshold);
            case StageMovement.OpenClose:
                return TwoParts(open, closed);
            case StageMovement.LipsInOut:
                return TwoParts(signal.lipRoll >= shape.lipsInThreshold, signal.lipRoll <= shape.lipsOutThreshold);
            default:
                return OtherSide(signal);
        }
    }

    private bool TwoParts(bool first, bool second)
    {
        if (!halfway)
        {
            halfway = first;
            return false;
        }
        if (!second) return false;
        halfway = false;
        return true;
    }

    /// <summary>One repetition is both sides, whichever comes first.</summary>
    private bool OtherSide(MouthSignal signal)
    {
        float threshold = shape.jawSideThreshold;
        int now = signal.jawRight >= threshold && signal.jawRight > signal.jawLeft ? 1
            : signal.jawLeft >= threshold ? -1 : 0;
        if (now == 0) return false;
        if (side == 0 || side == now)
        {
            side = now;
            return false;
        }
        side = 0;
        return true;
    }

    /// <summary>The manual "I did it" press: one repetition, or the whole hold.</summary>
    public void Manual()
    {
        if (Completed) return;
        if (hold != null) Completed = true;
        else Count();
    }

    private void Count()
    {
        RepetitionsDone++;
        if (RepetitionsDone >= required) Completed = true;
    }
}
