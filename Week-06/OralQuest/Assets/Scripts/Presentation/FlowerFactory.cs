using UnityEngine;

/// <summary>Builds flower parts from simple shapes, so every flower in the game looks the same.</summary>
public static class FlowerFactory
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    /// <summary>One colored shape without a collider (plants must not block the breeze).</summary>
    public static Transform Part(PrimitiveType type, Transform parent, Material material, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        Object.Destroy(part.GetComponent<Collider>());
        part.transform.SetParent(parent, false);
        var renderer = part.GetComponent<Renderer>();
        if (material != null) renderer.sharedMaterial = material;
        var block = new MaterialPropertyBlock();
        block.SetColor(BaseColor, color);
        renderer.SetPropertyBlock(block);
        return part.transform;
    }

    /// <summary>A thin vertical stem standing on the parent's origin.</summary>
    public static Transform Stem(Transform parent, Material material, Color color, float height, float radius)
    {
        Transform stem = Part(PrimitiveType.Cylinder, parent, material, color);
        stem.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
        stem.localPosition = Vector3.up * (height / 2f);
        return stem;
    }

    /// <summary>Petals in a ring with a round center, facing the camera.</summary>
    public static Transform Blossom(Transform parent, Material material, Color petalColor, Color centerColor,
        int petalCount, float petalSize, float ringRadius, float centerSize)
    {
        var flower = new GameObject("Flower").transform;
        flower.SetParent(parent, false);
        for (int i = 0; i < petalCount; i++)
        {
            float angle = i * Mathf.PI * 2f / petalCount;
            Transform petal = Part(PrimitiveType.Sphere, flower, material, petalColor);
            petal.localScale = Vector3.one * petalSize;
            petal.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * ringRadius;
        }
        Transform center = Part(PrimitiveType.Sphere, flower, material, centerColor);
        center.localScale = Vector3.one * centerSize;
        center.localPosition = Vector3.back * 0.05f;
        return flower;
    }
}
