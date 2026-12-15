using UnityEngine;

/// <summary>
/// The bee chore: a bee that flies from one flower to the other once for every repetition
/// (a smile, then puckered lips). The bee never hurries and nothing is lost if a repetition takes long.
/// </summary>
public class BeeChoreView : ChoreView
{
    private const int PetalCount = 8;
    private const float Half = 0.5f;
    private const float FlowerHeadHeight = 0.25f;

    [SerializeField] private Material beeBodyMaterial;
    [SerializeField] private Material beeStripeMaterial;
    [SerializeField] private Material beeWingMaterial;
    [SerializeField] private Material stemMaterial;
    [SerializeField] private Material leftPetalMaterial;
    [SerializeField] private Material rightPetalMaterial;
    [SerializeField] private Material flowerCenterMaterial;
    [Header("Movement")]
    [Tooltip("Half of the distance between the two flowers.")]
    [SerializeField, Min(0.2f)] private float flowerHalfDistance = 1.15f;
    [Tooltip("How high above a flower head the bee hovers.")]
    [SerializeField, Min(0f)] private float hoverHeight = 0.45f;
    [SerializeField, Min(0.2f)] private float flightSeconds = 1.2f;
    [SerializeField, Min(0f)] private float flightArc = 0.6f;
    [SerializeField, Min(0f)] private float bobHeight = 0.05f;
    [SerializeField, Min(0.1f)] private float bobSpeed = 3f;
    [Header("Wings")]
    [SerializeField, Min(1f)] private float wingFlapSpeed = 28f;
    [SerializeField, Range(0f, 1f)] private float wingFlapDepth = 0.4f;

    private Transform bee;
    private Transform wingLeft;
    private Transform wingRight;
    private Vector3 wingScale;
    private Vector3 flightFrom;
    private Vector3 flightTo;
    private float flightTime;
    private bool atRight;

    protected override string ChoreId => ChoreCatalog.BeeId;

    private Vector3 HoverSpot(bool right) =>
        new Vector3((right ? 1f : -1f) * flowerHalfDistance, FlowerHeadHeight + hoverHeight, -Half);

    protected override void Build(Transform parent)
    {
        BuildFlower(parent, "Flower left", -flowerHalfDistance, leftPetalMaterial);
        BuildFlower(parent, "Flower right", flowerHalfDistance, rightPetalMaterial);

        bee = new GameObject("Bee").transform;
        bee.SetParent(parent, false);
        Part(bee, PrimitiveType.Sphere, "Body", Vector3.zero, new Vector3(0.36f, 0.26f, 0.26f), beeBodyMaterial);
        Part(bee, PrimitiveType.Sphere, "Stripe 1", new Vector3(-0.05f, 0f, 0f), new Vector3(0.07f, 0.27f, 0.27f), beeStripeMaterial);
        Part(bee, PrimitiveType.Sphere, "Stripe 2", new Vector3(0.08f, 0f, 0f), new Vector3(0.07f, 0.25f, 0.25f), beeStripeMaterial);
        Part(bee, PrimitiveType.Sphere, "Head", new Vector3(-0.2f, 0.02f, 0f), Vector3.one * 0.18f, beeStripeMaterial);
        wingScale = new Vector3(0.2f, 0.14f, 0.04f);
        wingLeft = Part(bee, PrimitiveType.Sphere, "Wing 1", new Vector3(-0.04f, 0.17f, 0.06f), wingScale, beeWingMaterial, 25f).transform;
        wingRight = Part(bee, PrimitiveType.Sphere, "Wing 2", new Vector3(0.08f, 0.17f, 0.06f), wingScale, beeWingMaterial, -25f).transform;
    }

    private void BuildFlower(Transform parent, string flowerName, float x, Material petals)
    {
        Transform flower = new GameObject(flowerName).transform;
        flower.SetParent(parent, false);
        flower.localPosition = new Vector3(x, 0f, 0f);
        Part(flower, PrimitiveType.Cylinder, "Stem", new Vector3(0f, -0.25f, 0.05f), new Vector3(0.08f, 0.5f, 0.08f), stemMaterial);
        Part(flower, PrimitiveType.Sphere, "Leaf", new Vector3(0.18f, -0.3f, 0.05f), new Vector3(0.34f, 0.14f, 0.05f), stemMaterial, 30f);
        Transform head = new GameObject("Head").transform;
        head.SetParent(flower, false);
        head.localPosition = new Vector3(0f, FlowerHeadHeight, 0f);
        for (int i = 0; i < PetalCount; i++)
        {
            float angle = i * Mathf.PI * 2f / PetalCount;
            Part(head, PrimitiveType.Sphere, "Petal " + i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.27f,
                new Vector3(0.26f, 0.26f, 0.06f), petals);
        }
        Part(head, PrimitiveType.Sphere, "Center", new Vector3(0f, 0f, -0.04f), new Vector3(0.3f, 0.3f, 0.1f), flowerCenterMaterial);
    }

    protected override void OnShown()
    {
        atRight = false;
        flightTime = flightSeconds;
        flightFrom = flightTo = HoverSpot(false);
        bee.localPosition = flightTo;
    }

    protected override void OnRepetition(int count)
    {
        flightFrom = bee.localPosition;
        atRight = !atRight;
        flightTo = HoverSpot(atRight);
        flightTime = 0f;
    }

    private void Update()
    {
        if (!IsShown) return;
        flightTime = Mathf.Min(flightSeconds, flightTime + Time.deltaTime);
        float t = Mathf.SmoothStep(0f, 1f, flightTime / flightSeconds);
        Vector3 position = Vector3.Lerp(flightFrom, flightTo, t);
        position.y += Mathf.Sin(t * Mathf.PI) * flightArc + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        bee.localPosition = position;

        // The bee looks the way it flies.
        float heading = flightTo.x >= flightFrom.x ? 1f : -1f;
        Vector3 scale = bee.localScale;
        scale.x = Mathf.Abs(scale.x) * (flightTo.x == flightFrom.x ? Mathf.Sign(scale.x) : -heading);
        bee.localScale = scale;

        float flap = 1f - wingFlapDepth * Mathf.Abs(Mathf.Sin(Time.time * wingFlapSpeed));
        Vector3 flapped = new Vector3(wingScale.x, wingScale.y * flap, wingScale.z);
        wingLeft.localScale = flapped;
        wingRight.localScale = flapped;
    }
}
