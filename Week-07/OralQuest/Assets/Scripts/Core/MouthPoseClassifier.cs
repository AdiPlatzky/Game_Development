using System;

/// <summary>
/// Names the pose of one mouth measurement with the same rules and thresholds the exercises use.
/// When several poses fit, the order is: no face, jaw to a side, puckered, open, smile,
/// lips rolled in, upper lip over the lower one, rest.
/// </summary>
public class MouthPoseClassifier
{
    private readonly RepetitionThresholds repetition;
    private readonly HoldThresholds hold;

    private readonly ShapeThresholds shape;

    public MouthPoseClassifier(RepetitionThresholds repetition, HoldThresholds hold, ShapeThresholds shape = null)
    {
        this.shape = shape ?? new ShapeThresholds();
        this.repetition = repetition ?? throw new ArgumentNullException(nameof(repetition));
        this.hold = hold ?? throw new ArgumentNullException(nameof(hold));
    }

    public MouthPose Classify(MouthSignal signal)
    {
        if (!signal.hasFace) return MouthPose.NoFace;
        if (signal.jawRight >= shape.jawSideThreshold && signal.jawRight > signal.jawLeft) return MouthPose.JawRight;
        if (signal.jawLeft >= shape.jawSideThreshold) return MouthPose.JawLeft;
        if (signal.pucker >= repetition.puckerThreshold && signal.jawOpen <= repetition.puckerJawMax)
            return MouthPose.Pucker;
        if (signal.jawOpen >= repetition.openJawThreshold && signal.pucker <= repetition.openPuckerMax)
            return MouthPose.Open;
        if (signal.smile >= hold.smileThreshold) return MouthPose.Smile;
        // Before "lips in": a strong lip cover also raises the average lip roll.
        if (signal.lipCover >= shape.lipCoverThreshold && signal.jawOpen <= shape.closedJawMax)
            return MouthPose.LipCover;
        if (signal.lipRoll >= shape.lipsInThreshold) return MouthPose.LipsIn;
        return MouthPose.Rest;
    }

    /// <summary>The short Hebrew name of a pose, in logical order.</summary>
    public static string LabelOf(MouthPose pose)
    {
        switch (pose)
        {
            case MouthPose.Open: return "פה פתוח";
            case MouthPose.Pucker: return "שפתיים מכווצות";
            case MouthPose.Smile: return "חיוך";
            case MouthPose.JawRight: return "לסת ימינה";
            case MouthPose.JawLeft: return "לסת שמאלה";
            case MouthPose.LipsIn: return "שפתיים פנימה";
            case MouthPose.LipCover: return "שפה על שפה";
            case MouthPose.Rest: return "מנוחה";
            default: return "מחכה לפנים";
        }
    }
}
