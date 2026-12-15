using UnityEngine;

/// <summary>
/// The duck of the pond. While fed it swims to the gardener, opens its beak when the patient opens the
/// mouth, and takes the bread when the mouth closes. It only reads what it is told each frame.
/// </summary>
public sealed class YardDuck
{
    private const float SwimUnitsPerSecond = 1.2f;
    private const float ChewSeconds = 1f;
    /// <summary>How much of the chewing the bread is still seen in the beak.</summary>
    private const float BreadSeconds = 0.6f;
    /// <summary>Hand positions: waiting near the beak, and at the open beak.</summary>
    private const float Waiting = 0.65f, Giving = 1f, Back = 0f;
    private const float InFront = -0.3f;

    private static readonly Vector2 Home = new Vector2(206f, 450f), FeedingPlace = new Vector2(204f, 508f);

    private readonly YardPainter painter;
    private readonly Vector3 swimTo;
    private Vector3 swum;
    private float chewLeft;
    private int bites;
    private int drawn = -1;

    public YardDuck(YardPainter pond, YardShapes shapes, YardPalette palette)
    {
        painter = new YardPainter(pond.Root, "Duck", InFront, Home, shapes, palette);
        swimTo = pond.Local(FeedingPlace.x, FeedingPlace.y) - pond.Local(Home.x, Home.y);
    }

    public void Tick(float deltaSeconds, bool feeding, bool mouthOpen, int repetitions, bool fed,
        YardGardener gardener)
    {
        if (!feeding) bites = 0;
        if (repetitions > bites) chewLeft = ChewSeconds;
        bites = feeding ? repetitions : 0;
        chewLeft = feeding ? Mathf.Max(0f, chewLeft - deltaSeconds) : 0f;

        bool chewing = chewLeft > 0f;
        bool open = feeding && mouthOpen && !chewing;
        bool bread = chewLeft > ChewSeconds - BreadSeconds;
        gardener.Offer(chewing ? Back : open ? Giving : Waiting, !chewing);

        swum = feeding ? Vector3.MoveTowards(swum, swimTo, SwimUnitsPerSecond * deltaSeconds) : Vector3.zero;
        painter.Root.localPosition = new Vector3(swum.x, swum.y, InFront);

        int look = (feeding ? 1 : 0) | (open ? 2 : 0) | (bread ? 4 : 0) | (fed ? 8 : 0);
        if (look == drawn) return;
        drawn = look;
        painter.Clear();
        // Toward the gardener, who kneels on the left.
        YardSceneryArt.Duck(painter, Home.x, Home.y, feeding ? -1f : 1f, open, bread);
        if (fed) YardSceneryArt.Heart(painter, Home.x + 16f, Home.y - 34f);
    }
}
