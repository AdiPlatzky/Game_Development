using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The wide yard: beds, fruit trees, path, pond and bench. It draws only what the yard save and the
/// session's events say, and moves the gardener and the camera to the step of the moment.
/// </summary>
public class YardWorldView : MonoBehaviour
{
    private const int StationCount = 5;
    private const int BedStation = 0, TreeStation = 1, PathStation = 2, PondStation = 3, BenchStation = 4;
    private const float WorkBurstSeconds = 1.4f;
    private const float TallDecorateZoom = 1.15f, WideDecorateZoom = 1.35f, DecorateRaise = 0.17f;
    private static readonly Vector2 WideArea = new Vector2(18.6f, 13f), TallArea = new Vector2(12.4f, 19f);
    private const int SunRays = 12;
    private const float RayFrom = 34f, RayTo = 47f, RayWidth = 4f;
    private const int ProgressSteps = 24;
    private const float BackgroundDepth = 6f, StationDepth = 4f, BedDepth = 3f, GardenerDepth = 1f,
        EffectDepth = 0.5f, SkyDistance = 17f;
    private const float QuickArrival = 0f;
    private const float EffectHeight = 1.3f, EffectSide = 0.6f;

    /// <summary>The simulation pixel that lands in the middle of a station.</summary>
    private static readonly Vector2 StationOrigin = new Vector2(200f, 447f);
    private static readonly Vector2[] BedCorners = { new Vector2(8f, 446f), new Vector2(232f, 446f), new Vector2(120f, 312f) };
    private static readonly Vector2[] GardenerAtBed = { new Vector2(184f, 525f), new Vector2(216f, 525f), new Vector2(314f, 428f) };

    /// <summary>Where the map marker of a place stands (the bed offset is from its corner).</summary>
    private static readonly Vector2 BedMiddle = new Vector2(80f, 104f), TreesMiddle = new Vector2(200f, 510f),
        PathMiddle = new Vector2(200f, 545f), CornerMiddle = new Vector2(232f, 530f),
        RightTreeMiddle = new Vector2(306f, 345f), LeftTreeMiddle = new Vector2(96f, 345f),
        DuckMiddle = new Vector2(206f, 450f), BirdMiddle = new Vector2(132f, 312f);
    private static readonly Vector2 BirdPerch = new Vector2(132f, 372f);
    private static readonly Vector2 NechamaMarker = new Vector2(298f, 456f);

    /// <summary>Station and pixel of each of the eight free places for items.</summary>
    private static readonly Vector3[] Spots =
    {
        new Vector3(0, 42, 400), new Vector3(0, 362, 398), new Vector3(1, 200, 372), new Vector3(1, 46, 558),
        new Vector3(2, 78, 372), new Vector3(2, 322, 556), new Vector3(3, 56, 540), new Vector3(3, 340, 372),
    };

    [SerializeField] private YardSession session;
    [SerializeField] private YardCameraRig cameraRig;
    [SerializeField, Tooltip("One material for every YardColor, in the same order.")]
    private Material[] materials = new Material[0];
    [SerializeField, Tooltip("Distance between stations. A negative number lays them out from right to left.")]
    private float stationSpacing = 6f;

    [Header("Light of the day")]
    [SerializeField] private Color morningSky = new Color(0.75f, 0.9f, 0.98f);
    [SerializeField] private Color noonSky = new Color(0.55f, 0.8f, 0.96f);
    [SerializeField] private Color eveningSky = new Color(0.27f, 0.27f, 0.5f);
    [SerializeField] private Color eveningTint = new Color(0.78f, 0.72f, 0.85f);
    [SerializeField] private Color overviewGround = new Color(0.55f, 0.79f, 0.38f);

    private readonly YardPainter[] stations = new YardPainter[StationCount];
    private readonly string[] stationKeys = new string[StationCount];
    private readonly YardPainter[] beds = new YardPainter[YardSave.PlotCount];
    private readonly string[] bedKeys = new string[YardSave.PlotCount];
    private readonly DailyRhythm rhythm = new DailyRhythm();

    private YardShapes shapes;
    private YardPalette palette;
    private YardPainter background, sky;
    private YardGardener gardener;
    private YardDuck duck;
    private YardActionEffect effect;
    private TimeOfDay time;
    private string previewPath;
    private bool overview;
    private int lookedStation;
    private float panFrom;
    private float shownProgress;

    public bool IsGardenerWalking => gardener != null && gardener.IsWalking;
    public int LookedStation => lookedStation;
    public int LastStation => StationCount - 1;
    /// <summary>The station step that moves the view to the right on the screen.</summary>
    public int Rightward => stationSpacing < 0f ? -1 : 1;

    private void Awake()
    {
        time = rhythm.GetTimeOfDay(DateTime.Now);
        shapes = new YardShapes();
        palette = new YardPalette(materials, time == TimeOfDay.Evening ? eveningTint : Color.white);
        cameraRig.View.backgroundColor = SkyColor();

        background = new YardPainter(transform, "Ground", BackgroundDepth, StationOrigin, shapes, palette);
        DrawGround();
        sky = new YardPainter(cameraRig.transform, "Sky", SkyDistance, StationOrigin, shapes, palette);
        DrawSky();
        for (int i = 0; i < StationCount; i++)
            stations[i] = new YardPainter(transform, "Station " + i, StationDepth, StationOrigin, shapes, palette);
        for (int i = 0; i < beds.Length; i++)
            // The back bed is drawn behind the two front ones.
            beds[i] = new YardPainter(stations[BedStation].Root, "Bed " + i,
                BedDepth - StationDepth - (i == 2 ? 0f : 0.3f), StationOrigin, shapes, palette);
        PlaceStations();
        gardener = new YardGardener(transform, GardenerDepth, shapes, palette);
        gardener.Dress(null, false);
        duck = new YardDuck(stations[PondStation], shapes, palette);
        effect = new YardActionEffect(transform, EffectDepth, shapes, palette);
    }

    private void OnEnable()
    {
        session.PickingStarted += OnPickingStarted;
        session.VisitClosed += OnPickingStarted;
        session.WalkStarted += OnWalkStarted;
        session.StageStarted += OnStageStarted;
        session.ProgressChanged += OnProgressChanged;
        session.StageCompleted += OnStageCompleted;
        session.VisitFinished += OnVisitFinished;
        session.YardChanged += OnYardChanged;
    }

    private void OnDisable()
    {
        session.PickingStarted -= OnPickingStarted;
        session.VisitClosed -= OnPickingStarted;
        session.WalkStarted -= OnWalkStarted;
        session.StageStarted -= OnStageStarted;
        session.ProgressChanged -= OnProgressChanged;
        session.StageCompleted -= OnStageCompleted;
        session.VisitFinished -= OnVisitFinished;
        session.YardChanged -= OnYardChanged;
    }

    private void OnDestroy()
    {
        palette?.Dispose();
        shapes?.Dispose();
    }

    private void Update()
    {
        effect.Tick(Time.deltaTime);
        TickDuck(Time.deltaTime);
        bool walking = gardener.IsWalking;
        gardener.Tick(Time.deltaTime);
        if (!walking) return;
        // The camera travels from station to station together with the gardener.
        if (!overview)
            cameraRig.Follow(new Vector2(Mathf.SmoothStep(panFrom, StationX(lookedStation), gardener.Progress), 0f));
    }

    private void TickDuck(float deltaSeconds)
    {
        YardSession.Phase phase = session.Current;
        bool atWork = !overview && session.Yard != null &&
                      (phase == YardSession.Phase.Walking || phase == YardSession.Phase.Moving ||
                       phase == YardSession.Phase.Resting) && session.Stage == GardeningStage.FeedDuck;
        bool moving = atWork && phase != YardSession.Phase.Walking;
        bool fed = session.Yard != null && session.Yard.visitStages.Contains(GardeningStage.FeedDuck);
        duck.Tick(deltaSeconds, atWork, moving && session.Halfway, moving ? session.RepetitionsDone : 0,
            fed && !atWork, gardener);
    }

    public bool IsOverview => overview;

    /// <summary>Where Nechama's marker stands, while the whole garden is shown.</summary>
    public Vector3 NechamaPoint =>
        stations[BenchStation].Root.position + stations[BenchStation].Local(NechamaMarker.x, NechamaMarker.y);

    // ---------------------------------------------------------------- what the HUD asks for

    /// <summary>Turns the camera to another station while the patient designs.</summary>
    public void LookAt(int station)
    {
        lookedStation = Mathf.Clamp(station, 0, StationCount - 1);
        if (!overview) cameraRig.Follow(new Vector2(StationX(lookedStation), 0f));
    }

    /// <summary>Shows a path material before it is chosen for good. Null goes back to the saved one.</summary>
    public void PreviewPath(string material)
    {
        previewPath = material;
        Refresh();
    }

    public Vector3 SpotPosition(int spot)
    {
        Vector3 s = Spots[spot];
        YardPainter station = stations[(int)s.x];
        return station.Root.position + station.Local(s.y, s.z - 14f);
    }

    /// <summary>The whole garden, raised so that the choice panel under it covers nothing.</summary>
    public void ShowForDecorating()
    {
        SetOverview(true);
        float size = cameraRig.View.aspect > 1f ? WideDecorateZoom : TallDecorateZoom;
        Vector2 area = (cameraRig.View.aspect > 1f ? WideArea : TallArea) * size;
        float halfHeight = Mathf.Max(area.x / (2f * cameraRig.View.aspect), area.y / 2f);
        cameraRig.ShowArea(new Vector2(0f, -halfHeight * DecorateRaise), area);
    }

    /// <summary>Where a job is, while the whole garden is shown.</summary>
    public Vector3 JobPoint(YardJob job)
    {
        int station = StationOf(job.stage);
        Vector2 pixel;
        switch (job.area)
        {
            case YardArea.Bed: pixel = BedCorners[job.plot] + BedMiddle; break;
            case YardArea.Trees: pixel = TreesMiddle; break;
            case YardArea.Path: pixel = PathMiddle; break;
            case YardArea.RightTree: pixel = RightTreeMiddle; break;
            case YardArea.LeftTree: pixel = LeftTreeMiddle; break;
            case YardArea.Duck: pixel = DuckMiddle; break;
            case YardArea.Bird: pixel = BirdMiddle; break;
            default: pixel = CornerMiddle; break;
        }
        return stations[station].Root.position + stations[station].Local(pixel.x, pixel.y);
    }

    /// <summary>Rearranges the stations into one picture of the whole garden, and back.</summary>
    public void SetOverview(bool show)
    {
        overview = show;
        gardener.SetVisible(!show);
        effect.Stop();
        background.Root.gameObject.SetActive(!show);
        sky.Root.gameObject.SetActive(!show);
        cameraRig.View.backgroundColor = !show ? SkyColor()
            : time == TimeOfDay.Evening ? overviewGround * eveningTint : overviewGround;
        PlaceStations();
        if (!show)
        {
            cameraRig.Follow(new Vector2(StationX(lookedStation), 0f));
            return;
        }
        bool wide = cameraRig.View.aspect > 1f;
        cameraRig.ShowArea(Vector2.zero, wide ? WideArea : TallArea);
    }

    // ---------------------------------------------------------------- session events

    private void OnPickingStarted()
    {
        previewPath = null;
        Refresh();
        SetOverview(true);
    }

    private void OnWalkStarted(GardeningStage stage)
    {
        previewPath = null;
        shownProgress = 0f;
        // Back from the map: the camera comes down where the gardener is, and goes on with them.
        float cameFrom = StationX(lookedStation);
        if (overview) SetOverview(false);
        Refresh();
        int station = StationOf(stage);
        Vector3 goal = GardenerPoint(stage);
        lookedStation = station;
        if (!gardener.IsPlaced)
        {
            gardener.Place(StationPoint(station, new Vector2(60f, 560f)));
            cameraRig.Follow(new Vector2(StationX(station), 0f));
        }
        gardener.Dress(stage, false);
        panFrom = gardener.IsPlaced ? cameFrom : StationX(station);
        gardener.WalkTo(goal, session.WalkSeconds);
    }

    private void OnStageStarted(GardeningStage stage)
    {
        // "I did it" during a walk skips straight here.
        gardener.WalkTo(GardenerPoint(stage), QuickArrival);
        gardener.Face(EffectPoint(stage).x - gardener.Position.x);
        LookAt(StationOf(stage));
        Refresh();
    }

    private void OnProgressChanged(float progress)
    {
        Refresh();
        // The gardener works while the patient does; a slow drain is not work.
        bool forward = progress > shownProgress;
        shownProgress = progress;
        // Feeding has no falling bits: the duck itself answers.
        if (overview || !forward || session.Stage == GardeningStage.FeedDuck) return;
        gardener.Work(WorkBurstSeconds);
        effect.Play(session.Stage, EffectPoint(session.Stage));
    }

    private void OnStageCompleted(GardeningStage stage)
    {
        previewPath = null;
        Refresh();
        gardener.Work(WorkBurstSeconds);
    }

    private void OnVisitFinished()
    {
        if (overview) SetOverview(false);
        Refresh();
        effect.Stop();
        lookedStation = BenchStation;
        Vector3 seat = StationPoint(BenchStation, new Vector2(232f, 462f));
        gardener.Dress(null, true);
        panFrom = cameraRig.transform.position.x;
        if (gardener.IsPlaced) gardener.WalkTo(seat, session.WalkSeconds);
        else
        {
            gardener.Place(seat);
            cameraRig.Follow(new Vector2(StationX(BenchStation), 0f));
        }
    }

    private void OnYardChanged() => Refresh();

    /// <summary>How far a job of this visit got: it stays to be seen until the next visit.</summary>
    private float DoneInVisit(GardeningStage stage)
    {
        if (LiveStage() == stage) return Quantized(session.Progress);
        return session.Yard.visitStages.Contains(stage) ? 1f : 0f;
    }

    // ---------------------------------------------------------------- places

    private float StationX(int station) => station * stationSpacing;

    private static int StationOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Prune:
            case GardeningStage.TreeRight:
            case GardeningStage.TreeLeft: return TreeStation;
            case GardeningStage.Sweep: return PathStation;
            case GardeningStage.FeedDuck: return PondStation;
            case GardeningStage.Whistle:
            case GardeningStage.Design: return BenchStation;
            default: return BedStation;
        }
    }

    private Vector3 StationPoint(int station, Vector2 pixel) =>
        new Vector3(StationX(station), 0f, 0f) + stations[station].Local(pixel.x, pixel.y);

    private Vector3 GardenerPoint(GardeningStage stage)
    {
        int station = StationOf(stage);
        switch (stage)
        {
            case GardeningStage.Prune: return StationPoint(station, new Vector2(196f, 545f));
            case GardeningStage.TreeRight: return StationPoint(station, new Vector2(262f, 545f));
            case GardeningStage.TreeLeft: return StationPoint(station, new Vector2(140f, 545f));
            case GardeningStage.Sweep: return StationPoint(station, new Vector2(178f, 545f));
            case GardeningStage.FeedDuck: return StationPoint(station, new Vector2(96f, 540f));
            case GardeningStage.Whistle: return StationPoint(station, new Vector2(186f, 545f));
            case GardeningStage.Design: return StationPoint(station, new Vector2(150f, 545f));
            default: return StationPoint(station, GardenerAtBed[session.Yard.activePlot]);
        }
    }

    private Vector3 EffectPoint(GardeningStage stage)
    {
        // The gardener turns toward this point, so it also says which way to face.
        if (stage == GardeningStage.TreeRight) return StationPoint(TreeStation, RightTreeMiddle);
        if (stage == GardeningStage.TreeLeft) return StationPoint(TreeStation, LeftTreeMiddle);
        if (stage == GardeningStage.FeedDuck) return StationPoint(PondStation, DuckMiddle);
        if (stage == GardeningStage.Whistle) return StationPoint(BenchStation, BirdPerch);
        if (StationOf(stage) != BedStation)
            return gardener.Position + new Vector3(EffectSide, EffectHeight, 0f);
        Vector2 corner = BedCorners[session.Yard.activePlot];
        return StationPoint(BedStation, corner + new Vector2(80f, -10f));
    }

    private void PlaceStations()
    {
        bool wide = cameraRig.View.aspect > 1f;
        Vector2[] tiles = wide
            ? new[] { new Vector2(-6f, 2.4f), new Vector2(0f, 2.4f), new Vector2(6f, 2.4f), new Vector2(-3f, -2.4f), new Vector2(3f, -2.4f) }
            : new[] { new Vector2(0f, 4.8f), new Vector2(-3f, 0f), new Vector2(3f, 0f), new Vector2(-3f, -4.8f), new Vector2(3f, -4.8f) };
        for (int i = 0; i < StationCount; i++)
        {
            Vector2 at = overview ? tiles[i] : new Vector2(StationX(i), 0f);
            stations[i].Root.localPosition = new Vector3(at.x, at.y, StationDepth);
        }
    }

    // ---------------------------------------------------------------- drawing

    private void Refresh()
    {
        if (session.Yard == null) return;
        RefreshBeds();
        RefreshStations();
    }

    private void RefreshBeds()
    {
        YardSave yard = session.Yard;
        GardeningStage? live = LiveStage();
        float progress = Quantized(session.Progress);
        for (int i = 0; i < beds.Length && i < yard.plots.Count; i++)
        {
            BedLook look = BedLook.From(yard.plots[i], i == yard.activePlot, live, progress);
            string key = $"{look.used} {look.type} {look.soil} {look.holes} {look.sown} {look.firm} " +
                         $"{look.water} {look.grow}";
            if (key == bedKeys[i]) continue;
            bedKeys[i] = key;
            beds[i].Clear();
            beds[i].Push(BedCorners[i].x, BedCorners[i].y);
            YardBedArt.Draw(beds[i], look);
            beds[i].Pop();
        }
    }

    private void RefreshStations()
    {
        float pruned = Tended(GardeningStage.Prune);
        float swept = Tended(GardeningStage.Sweep);
        float right = DoneInVisit(GardeningStage.TreeRight), left = DoneInVisit(GardeningStage.TreeLeft);
        float song = DoneInVisit(GardeningStage.Whistle);
        string path = !string.IsNullOrEmpty(previewPath) ? previewPath
            : !string.IsNullOrEmpty(session.Yard.pathType) ? session.Yard.pathType : YardKinds.PathStone;
        bool lit = time == TimeOfDay.Evening ||
                   (session.Current == YardSession.Phase.Finished &&
                    rhythm.LanternLit(DailyVisitStore.VisitsToday(DateTime.Now)));

        for (int i = 0; i < StationCount; i++)
        {
            string items = "";
            for (int spot = 0; spot < Spots.Length; spot++)
                if ((int)Spots[spot].x == i) items += session.Yard.ItemAt(spot) + ",";
            string key = $"{items} {lit}" +
                         (i == TreeStation ? $" {pruned} {right} {left}" : "") +
                         (i == BenchStation ? " " + song : "") +
                         (i == PathStation ? $" {swept} {path}" : "");
            if (key == stationKeys[i]) continue;
            stationKeys[i] = key;
            DrawStation(i, pruned, swept, path, lit);
            if (i == TreeStation)
            {
                YardSceneryArt.Blossoms(stations[i], 96f, 478f, left);
                YardSceneryArt.Blossoms(stations[i], 306f, 478f, right);
            }
            else if (i == BenchStation) YardSceneryArt.Tzufit(stations[i], BirdPerch.x, BirdPerch.y, song);
        }
    }

    private void DrawStation(int i, float pruned, float swept, string path, bool lit)
    {
        YardPainter p = stations[i];
        p.Clear();
        switch (i)
        {
            case BedStation:
                YardSceneryArt.Flower(p, 34f, 356f, YardColor.FlowerPink, 1.3f);
                YardSceneryArt.Flower(p, 60f, 372f, YardColor.FlowerOrange);
                YardSceneryArt.Flower(p, 352f, 352f, YardColor.FlowerPurple, 1.3f);
                YardSceneryArt.Flower(p, 322f, 368f, YardColor.White);
                break;
            case TreeStation:
                YardSceneryArt.Tree(p, 96f, 478f, false, pruned);
                YardSceneryArt.Tree(p, 306f, 478f, true, pruned);
                YardSceneryArt.FallenBranches(p, pruned);
                break;
            case PathStation:
                YardSceneryArt.Path(p, path);
                YardSceneryArt.Leaves(p, swept);
                YardSceneryArt.Flower(p, 60f, 420f, YardColor.FlowerPink, 1.2f);
                YardSceneryArt.Flower(p, 346f, 500f, YardColor.FlowerCenter, 1.2f);
                YardSceneryArt.Flower(p, 250f, 358f, YardColor.FlowerPurple);
                break;
            case BenchStation:
                YardSceneryArt.Bench(p, 232f, 470f);
                p.Push(96f, 468f, 1.25f);
                YardSceneryArt.Lantern(p, lit);
                p.Pop();
                YardSceneryArt.Nechama(p, 356f, 420f);
                YardSceneryArt.Flower(p, 150f, 372f, YardColor.FlowerPink, 1.2f);
                YardSceneryArt.Flower(p, 178f, 360f, YardColor.FlowerCenter);
                break;
            default:
                YardSceneryArt.Pond(p);
                break;
        }

        for (int spot = 0; spot < Spots.Length; spot++)
        {
            string kind = (int)Spots[spot].x == i ? session.Yard.ItemAt(spot) : null;
            if (kind == null) continue;
            p.Push(Spots[spot].y, Spots[spot].z);
            YardSceneryArt.Item(p, kind, lit);
            p.Pop();
        }
    }

    private void DrawGround()
    {
        // In station pixels: the whole row of stations, with plenty of lawn on both sides for wide windows.
        float span = Mathf.Abs(stationSpacing) / YardPainter.Unit;
        float lastStation = (StationCount - 1) * stationSpacing / YardPainter.Unit;
        float first = Mathf.Min(0f, lastStation) - span;
        float last = Mathf.Max(0f, lastStation) + 2f * span;

        background.Box(first - 3f * span, 300f, last - first + 6f * span, 1700f, YardColor.Lawn);
        background.Box(first - 3f * span, 292f, last - first + 6f * span, 14f, YardColor.LawnDark);
        // The fence along the back of the yard.
        for (float x = first; x < last; x += 46f)
        {
            background.Box(x, 268f, 20f, 38f, YardColor.Fence);
            background.Circle(x + 10f, 268f, 10f, YardColor.Fence);
        }
        background.Box(first, 286f, last - first, 7f, YardColor.FenceDark);
        for (float x = first; x < last; x += 90f)
        {
            float y = 330f + Mathf.Repeat(x * 7.3f, 250f);
            background.Line(x, y, x - 3f, y - 7f, 2f, YardColor.Tuft);
            background.Line(x, y, x + 3f, y - 8f, 2f, YardColor.Tuft);
        }
    }

    /// <summary>The sun or the moon, the clouds or the stars. It travels with the camera.</summary>
    private void DrawSky()
    {
        if (time == TimeOfDay.Evening)
        {
            for (int i = 0; i < 30; i++)
                sky.Circle(20f + (i * 137) % 370, 100f + (i * 61) % 150, 1.4f + i % 3 * 0.7f, YardColor.Moon);
            sky.Circle(268f, 214f, 24f, YardColor.Moon);
            return;
        }
        float x = time == TimeOfDay.Morning ? 262f : 205f;
        float y = time == TimeOfDay.Morning ? 248f : 232f;
        for (int i = 0; i < SunRays; i++)
        {
            float angle = i * Mathf.PI * 2f / SunRays;
            var toward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            sky.Line(x + toward.x * RayFrom, y + toward.y * RayFrom, x + toward.x * RayTo, y + toward.y * RayTo,
                RayWidth, YardColor.Sun);
        }
        sky.Circle(x, y, 30f, YardColor.SunHalo);
        sky.Circle(x, y, 23f, YardColor.Sun);
        Cloud(120f, 240f, 1f);
        Cloud(356f, 262f, 0.7f);
    }

    private void Cloud(float x, float y, float size)
    {
        sky.Push(x, y, size);
        sky.Ellipse(0f, 0f, 36f, 17f, YardColor.Cloud);
        sky.Ellipse(-24f, 7f, 22f, 12f, YardColor.Cloud);
        sky.Ellipse(22f, 6f, 26f, 13f, YardColor.Cloud);
        sky.Pop();
    }

    // ---------------------------------------------------------------- reading the session

    private GardeningStage? LiveStage() =>
        session.Current == YardSession.Phase.Moving ? session.Stage : (GardeningStage?)null;

    private static float Quantized(float progress) => Mathf.Floor(progress * ProgressSteps) / ProgressSteps;

    /// <summary>How tidy the trees or the path are: done today, or as far as the step in hand got.</summary>
    private float Tended(GardeningStage stage)
    {
        if (LiveStage() == stage) return Quantized(session.Progress);
        string done = stage == GardeningStage.Prune ? session.Yard.prunedDay : session.Yard.sweptDay;
        return done == DailyVisitLog.DayKey(DateTime.Now) ? 1f : 0f;
    }

    private Color SkyColor() =>
        time == TimeOfDay.Morning ? morningSky : time == TimeOfDay.Noon ? noonSky : eveningSky;
}
