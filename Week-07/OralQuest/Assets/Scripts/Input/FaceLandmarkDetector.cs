using System;
using System.Globalization;
using UnityEngine;
using Unity.InferenceEngine;

// Diagnostic prototype for OralQuest. All inference and image sampling are local.
// Reference model IO: skykim/uniteseoul2025-motiontracking (FaceTracking).
// No ComputeShader, Python, UDP or custom JavaScript is used here.
public class FaceLandmarkDetector : MonoBehaviour
{
    [SerializeField] private DeviceCameraController cameraSource;
    [SerializeField] private ModelAsset faceDetector;
    [SerializeField] private ModelAsset faceLandmarks;
    [SerializeField] private ModelAsset faceBlendshape;
    [SerializeField] private TextAsset anchorsCsv;
    [SerializeField, Min(MinSampleInterval)] private float sampleInterval = 0.15f;
    [SerializeField, Min(0.1f), Tooltip("Seconds without a new camera frame before the face is dropped.")]
    private float staleFrameSeconds = 1f;
    [SerializeField, Range(0f, 1f)] private float detectionThreshold = 0.5f;
    [SerializeField, Range(0f, 1f)] private float presenceThreshold = 0.5f;
    [SerializeField] private bool showMetrics;
    [Header("Debug panel (only when showMetrics is on)")]
    [SerializeField, Min(8)] private int debugFontSize = 15;
    [SerializeField] private Rect debugPanel = new Rect(12, 12, 320, 305);
    [SerializeField, Min(0)] private int debugScreenMargin = 24;

    // Model-specific dimensions and landmark subset, fixed by the three ONNX models.
    // They are not exercise thresholds and must not be edited.
    private const float MinSampleInterval = 0.05f;
    private const int MinCameraSize = 16;
    private const int BoxValuesPerAnchor = 16;
    private const int BlendshapeLandmarkCount = 146;
    private const int BlendshapeCount = 52;
    private const float MaxChannelValue = 255f;
    private const float SigmoidClamp = 100f;
    private const float MinBoxSide = 1f;
    private const float MaxBoxSideInDetectorSizes = 2f;
    private const float MinEyeLineSquared = 1f;
    private const int FullTurn = 360, QuarterTurn = 90, HalfTurn = 180, ThreeQuarterTurn = 270;
    private const int DetectorSize = 128;
    private const int MeshSize = 256;
    private const int AnchorCount = 896;
    private const int LandmarkCount = 478;
    private const float CropExpansion = 1.8f;
    private static readonly int[] BlendshapeLandmarks = {
        0,1,4,5,6,7,8,10,13,14,17,21,33,37,39,40,46,52,53,54,55,
        58,61,63,65,66,67,70,78,80,81,82,84,87,88,91,93,95,103,105,
        107,109,127,132,133,136,144,145,146,148,149,150,152,153,154,
        155,157,158,159,160,161,162,163,168,172,173,176,178,181,185,
        191,195,197,234,246,249,251,263,267,269,270,276,282,283,284,
        285,288,291,293,295,296,297,300,308,310,311,312,314,317,318,
        321,323,324,332,334,336,338,356,361,362,365,373,374,375,377,
        378,379,380,381,382,384,385,386,387,388,389,390,397,398,400,
        402,405,409,415,454,466,468,469,470,471,472,473,474,475,476,477
    };

    // Indices in the MediaPipe 52-coefficient output order.
    private const int JawOpenIndex = 25, MouthCloseIndex = 27, PuckerIndex = 38;
    private const int SmileLeftIndex = 44, SmileRightIndex = 45;
    private const int StretchLeftIndex = 46, StretchRightIndex = 47;
    private const int JawLeftIndex = 24, JawRightIndex = 26;
    private const int RollLowerIndex = 40, RollUpperIndex = 41;
    // Landmarks of the 478-point mesh.
    private const int NoseTip = 1, LowerLip = 14, OuterEyeA = 33, ChinPoint = 152, OuterEyeB = 263;

    private Worker detectorWorker, meshWorker, blendWorker;
    private int detectorOutputCount, meshOutputCount;
    private string meshPresenceOutput;
    private Vector2[] anchors;
    private Color32[] pixels;
    private int rawWidth, rawHeight, imageWidth, imageHeight, rotation;
    private bool verticalMirror;
    private readonly float[] detectorData = new float[DetectorSize * DetectorSize * 3];
    private readonly float[] meshData = new float[MeshSize * MeshSize * 3];
    private readonly float[] blendData = new float[BlendshapeLandmarkCount * 2];
    private readonly float[] scores = new float[BlendshapeCount];
    private float nextSample, lastFrameTime;
    private bool ready;
    private string status = "Waiting for initialization...";
    private float inferenceMs;
    public bool HasFace { get; private set; }
    public float JawOpen => HasFace ? scores[JawOpenIndex] : 0f;
    public float MouthClose => HasFace ? scores[MouthCloseIndex] : 0f;
    public float MouthPucker => HasFace ? scores[PuckerIndex] : 0f;
    public float MouthSmileLeft => HasFace ? scores[SmileLeftIndex] : 0f;
    public float MouthSmileRight => HasFace ? scores[SmileRightIndex] : 0f;
    public float MouthStretchLeft => HasFace ? scores[StretchLeftIndex] : 0f;
    public float MouthStretchRight => HasFace ? scores[StretchRightIndex] : 0f;

    public float JawLeft => Score(JawLeftIndex);
    public float JawRight => Score(JawRightIndex);
    public float LipRoll => (Score(RollLowerIndex) + Score(RollUpperIndex)) * 0.5f;
    public float LipCover => MouthSignal.LipCoverOf(Score(RollLowerIndex), Score(RollUpperIndex));

    // Raw values for the camera test screen (which movements can this camera tell apart?).
    public int ScoreCount => scores.Length;
    public float Score(int index) => HasFace ? scores[index] : 0f;
    /// <summary>Counts finished camera samples, with or without a face.</summary>
    public int SampleNumber { get; private set; }
    // Sideways shift from the middle between the eyes, along the eye line, in eye distances.
    public float NoseShift { get; private set; }
    public float ChinShift { get; private set; }
    public float LipShift { get; private set; }
    public float ChinDrop { get; private set; }

    private void OnEnable()
    {
        try
        {
            if (cameraSource == null || faceDetector == null || faceLandmarks == null ||
                faceBlendshape == null || anchorsCsv == null)
                throw new InvalidOperationException("Assign all five Inspector fields.");
            anchors = ParseAnchors(anchorsCsv.text);
            if (BlendshapeLandmarks.Length != BlendshapeLandmarkCount)
                throw new InvalidOperationException("Unexpected landmark subset length.");
            var detector = ModelLoader.Load(faceDetector);
            var mesh = ModelLoader.Load(faceLandmarks);
            var blend = ModelLoader.Load(faceBlendshape);
            detectorOutputCount = detector.outputs.Count;
            meshOutputCount = mesh.outputs.Count;
            // The FaceMesh V2 ONNX conversion normally names the presence logit Identity_1.
            // Require an identifiable presence output; never silently guess a scalar.
            meshPresenceOutput = null;
            foreach (var output in mesh.outputs)
            {
                if (output.name == "Identity_1" || output.name == "face_flag" ||
                    output.name == "face_presence") meshPresenceOutput = output.name;
            }
            if (meshPresenceOutput == null)
                throw new InvalidOperationException("FaceMesh presence output not recognized. Check model Outputs in Inspector.");
            detectorWorker = new Worker(detector, BackendType.CPU);
            meshWorker = new Worker(mesh, BackendType.CPU);
            blendWorker = new Worker(blend, BackendType.CPU);
            ready = true;
            nextSample = 0;
            lastFrameTime = Time.realtimeSinceStartup;
            status = "Waiting for camera...";
        }
        catch (Exception e) { Fail(e); }
    }

    private void Update()
    {
        if (!ready) return;
        var cam = cameraSource.CameraTexture;
        if (cam == null || !cam.isPlaying || cam.width <= MinCameraSize || cam.height <= MinCameraSize)
        {
            ClearFace("Waiting for camera...");
            return;
        }
        float now = Time.realtimeSinceStartup;
        if (!cam.didUpdateThisFrame)
        {
            if (now - lastFrameTime > staleFrameSeconds) ClearFace("No fresh camera frames");
            return;
        }
        lastFrameTime = now;
        if (now < nextSample) return;
        try
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            rawWidth = cam.width;
            rawHeight = cam.height;
            rotation = ((cam.videoRotationAngle % FullTurn) + FullTurn) % FullTurn;
            verticalMirror = cam.videoVerticallyMirrored;
            imageWidth = rotation == QuarterTurn || rotation == ThreeQuarterTurn ? rawHeight : rawWidth;
            imageHeight = rotation == QuarterTurn || rotation == ThreeQuarterTurn ? rawWidth : rawHeight;
            if (pixels == null || pixels.Length != rawWidth * rawHeight)
                pixels = new Color32[rawWidth * rawHeight];
            pixels = cam.GetPixels32(pixels);
            RunInference();
            SampleNumber++;
            inferenceMs = (float)watch.Elapsed.TotalMilliseconds;
            // Do not queue frames: schedule the next sample after this one finishes.
            nextSample = Time.realtimeSinceStartup + Mathf.Max(MinSampleInterval, sampleInterval);
        }
        catch (Exception e) { Fail(e); }
    }

    private void RunInference()
    {
        // Preserve aspect ratio with a square, padded image. Coordinates are top-down.
        float side = Mathf.Max(imageWidth, imageHeight);
        Vector2 center = new Vector2(imageWidth * 0.5f, imageHeight * 0.5f);
        SampleSquare(detectorData, DetectorSize, center, side, 0f, true);
        using var detectionInput = new Tensor<float>(new TensorShape(1, DetectorSize, DetectorSize, 3), detectorData);
        detectorWorker.Schedule(detectionInput);
        float[] boxes = FindOutput(detectorWorker, detectorOutputCount, AnchorCount * BoxValuesPerAnchor);
        float[] logits = FindOutput(detectorWorker, detectorOutputCount, AnchorCount);
        // One user: select the highest-scoring anchor. No NMS is needed for this prototype.
        int best = -1;
        float confidence = detectionThreshold;
        for (int i = 0; i < logits.Length; i++)
        {
            float p = Sigmoid(logits[i]);
            if (p > confidence) { confidence = p; best = i; }
        }
        if (best < 0) { ClearFace("No face detected"); return; }
        int offset = best * BoxValuesPerAnchor;
        Vector2 anchor = anchors[best] * DetectorSize;
        Vector2 boxCenter = anchor + new Vector2(boxes[offset], boxes[offset + 1]);
        float boxSide = Mathf.Max(Mathf.Abs(boxes[offset + 2]), Mathf.Abs(boxes[offset + 3]));
        if (!Finite(boxSide) || boxSide < MinBoxSide || boxSide > DetectorSize * MaxBoxSideInDetectorSizes ||
            !Finite(boxCenter.x) || !Finite(boxCenter.y))
        { ClearFace("Invalid face crop"); return; }
        Vector2 cropCenter = center + (boxCenter - Vector2.one * (DetectorSize * 0.5f)) * (side / DetectorSize);
        float cropSide = boxSide * side / DetectorSize * CropExpansion;
        // Rotate crop using the two detected eye points to reduce sensitivity to head roll.
        Vector2 eyeLine = new Vector2(boxes[offset + 6] - boxes[offset + 4], boxes[offset + 7] - boxes[offset + 5]);
        if (eyeLine.x < 0f) eyeLine = -eyeLine;
        float roll = eyeLine.sqrMagnitude > MinEyeLineSquared ? Mathf.Atan2(eyeLine.y, eyeLine.x) : 0f;
        SampleSquare(meshData, MeshSize, cropCenter, cropSide, roll, false);
        using var meshInput = new Tensor<float>(new TensorShape(1, MeshSize, MeshSize, 3), meshData);
        meshWorker.Schedule(meshInput);
        var presence = ((Tensor<float>)meshWorker.PeekOutput(meshPresenceOutput)).DownloadToArray();
        if (presence.Length != 1) throw new InvalidOperationException("Unexpected face presence output size.");
        if (!Finite(presence[0]) || Sigmoid(presence[0]) < presenceThreshold)
        { ClearFace("Face landmarks not reliable"); return; }
        float[] landmarks = FindOutput(meshWorker, meshOutputCount, LandmarkCount * 3);
        for (int i = 0; i < BlendshapeLandmarks.Length; i++)
        {
            int k = BlendshapeLandmarks[i] * 3;
            blendData[i * 2] = landmarks[k];
            blendData[i * 2 + 1] = landmarks[k + 1];
            if (!Finite(blendData[i * 2]) || !Finite(blendData[i * 2 + 1]))
            { ClearFace("Invalid facial landmarks"); return; }
        }
        using var blendInput = new Tensor<float>(new TensorShape(1, BlendshapeLandmarkCount, 2), blendData);
        blendWorker.Schedule(blendInput);
        float[] result = ((Tensor<float>)blendWorker.PeekOutput(0)).DownloadToArray();
        if (result.Length != scores.Length) throw new InvalidOperationException("Expected " + BlendshapeCount + " blendshape values.");
        foreach (float value in result)
            if (!Finite(value)) { ClearFace("Invalid blendshape output"); return; }
        Array.Copy(result, scores, scores.Length);
        MeasureShifts(landmarks);
        HasFace = true;
        status = "Face detected";
    }

    private void MeasureShifts(float[] landmarks)
    {
        Vector2 Point(int i) => new Vector2(landmarks[i * 3], landmarks[i * 3 + 1]);
        Vector2 left = Point(OuterEyeA), right = Point(OuterEyeB);
        Vector2 eyes = right - left;
        float distance = eyes.magnitude;
        if (distance < MinBoxSide) return;
        Vector2 along = eyes / distance;
        Vector2 down = new Vector2(-along.y, along.x);
        Vector2 middle = (left + right) * 0.5f;
        NoseShift = Vector2.Dot(Point(NoseTip) - middle, along) / distance;
        ChinShift = Vector2.Dot(Point(ChinPoint) - middle, along) / distance;
        LipShift = Vector2.Dot(Point(LowerLip) - middle, along) / distance;
        ChinDrop = Vector2.Dot(Point(ChinPoint) - middle, down) / distance;
    }

    private static float[] FindOutput(Worker worker, int count, int expectedLength)
    {
        for (int i = 0; i < count; i++)
            if (worker.PeekOutput(i) is Tensor<float> output && output.shape.length == expectedLength)
                return output.DownloadToArray();
        throw new InvalidOperationException("Missing model output with " + expectedLength + " values.");
    }

    private void SampleSquare(float[] destination, int size, Vector2 center, float side, float angle, bool signed)
    {
        float step = side / size;
        float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
        int k = 0;
        for (int y = 0; y < size; y++)
        {
            float dy = (y + 0.5f - size * 0.5f) * step;
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - size * 0.5f) * step;
                float px = center.x + dx * c - dy * s - 0.5f;
                float py = center.y + dx * s + dy * c - 0.5f;
                Vector3 rgb = SamplePixel(px, py);
                destination[k++] = signed ? rgb.x * 2f - 1f : rgb.x;
                destination[k++] = signed ? rgb.y * 2f - 1f : rgb.y;
                destination[k++] = signed ? rgb.z * 2f - 1f : rgb.z;
            }
        }
    }

    private Vector3 SamplePixel(float x, float y)
    {
        if (x < 0f || y < 0f || x > imageWidth - 1 || y > imageHeight - 1) return Vector3.zero;
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        int x1 = Mathf.Min(x0 + 1, imageWidth - 1), y1 = Mathf.Min(y0 + 1, imageHeight - 1);
        Vector3 a = Vector3.Lerp(ReadPixel(x0, y0), ReadPixel(x1, y0), x - x0);
        Vector3 b = Vector3.Lerp(ReadPixel(x0, y1), ReadPixel(x1, y1), x - x0);
        return Vector3.Lerp(a, b, y - y0);
    }

    private Vector3 ReadPixel(int x, int y)
    {
        int rx = x, ry = y;
        switch (rotation)
        {
            case QuarterTurn: rx = y; ry = rawHeight - 1 - x; break;
            case HalfTurn: rx = rawWidth - 1 - x; ry = rawHeight - 1 - y; break;
            case ThreeQuarterTurn: rx = rawWidth - 1 - y; ry = x; break;
        }
        // Unity pixel arrays start at the bottom-left; model coordinates start at the top-left.
        int row = verticalMirror ? ry : rawHeight - 1 - ry;
        Color32 p = pixels[row * rawWidth + rx];
        return new Vector3(p.r, p.g, p.b) / MaxChannelValue;
    }

    private static Vector2[] ParseAnchors(string csv)
    {
        var lines = csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length != AnchorCount) throw new InvalidOperationException("Expected " + AnchorCount + " anchor rows.");
        var result = new Vector2[AnchorCount];
        for (int i = 0; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');
            if (parts.Length != 4) throw new InvalidOperationException("Invalid anchors.csv row " + i);
            result[i] = new Vector2(float.Parse(parts[0], CultureInfo.InvariantCulture),
                float.Parse(parts[1], CultureInfo.InvariantCulture));
        }
        return result;
    }

    private static float Sigmoid(float x) => 1f / (1f + Mathf.Exp(-Mathf.Clamp(x, -SigmoidClamp, SigmoidClamp)));
    private static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);
    private void ClearFace(string message)
    {
        HasFace = false;
        Array.Clear(scores, 0, scores.Length);
        status = message;
    }
    private void Fail(Exception e)
    {
        ready = false;
        ClearFace("ERROR: " + e.Message);
        Debug.LogException(e, this);
        ReleaseWorkers();
    }
    private void ReleaseWorkers()
    {
        detectorWorker?.Dispose(); detectorWorker = null;
        meshWorker?.Dispose(); meshWorker = null;
        blendWorker?.Dispose(); blendWorker = null;
    }
    private void OnDisable()
    {
        ready = false;
        ClearFace("Tracking disabled");
        ReleaseWorkers();
        pixels = null;
    }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private void OnGUI()
    {
        if (!showMetrics)
            return;
        // Draw above the existing camera preview. Diagnostic UI only.
        int previousDepth = GUI.depth;
        GUI.depth = -100;
        var label = new GUIStyle(GUI.skin.label) { fontSize = debugFontSize, wordWrap = true };
        GUILayout.BeginArea(new Rect(debugPanel.x, debugPanel.y, Mathf.Min(debugPanel.width, Screen.width - debugScreenMargin), debugPanel.height), GUI.skin.box);
        GUILayout.Label(status, label);
        GUILayout.Label($"Processing: {inferenceMs:F0} ms", label);
        if (HasFace)
        {
            GUILayout.Label($"jawOpen: {JawOpen:F2}", label);
            GUILayout.Label($"mouthClose: {MouthClose:F2}", label);
            GUILayout.Label($"mouthPucker: {MouthPucker:F2}", label);
            GUILayout.Label($"mouthSmileLeft: {MouthSmileLeft:F2}", label);
            GUILayout.Label($"mouthSmileRight: {MouthSmileRight:F2}", label);
            GUILayout.Label($"mouthStretchLeft: {MouthStretchLeft:F2}", label);
            GUILayout.Label($"mouthStretchRight: {MouthStretchRight:F2}", label);
        }
        GUILayout.EndArea();
        GUI.depth = previousDepth;
    }
#endif
}
