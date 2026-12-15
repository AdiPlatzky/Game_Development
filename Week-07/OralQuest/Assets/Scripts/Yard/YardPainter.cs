using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Paints flat shapes under one object, in the pixel coordinates of the approved simulation
/// (x to the right, y downward). A later shape always covers an earlier one.
/// </summary>
public sealed class YardPainter
{
    /// <summary>World units for one pixel of the simulation (a 400 pixel station is 6 units wide).</summary>
    public const float Unit = 0.015f;
    private const float DepthStep = 0.0004f;

    private readonly YardShapes shapes;
    private readonly YardPalette palette;
    private readonly Vector2 origin;
    private readonly List<GameObject> drawn = new List<GameObject>();
    private readonly List<Mesh> ownedMeshes = new List<Mesh>();
    private readonly Stack<(Vector2 offset, float scale)> frames = new Stack<(Vector2, float)>();
    private Vector2 offset;
    private float scale = 1f;

    public Transform Root { get; }

    /// <param name="origin">The pixel that lands on the position of the root object.</param>
    public YardPainter(Transform parent, string name, float depth, Vector2 origin, YardShapes shapes, YardPalette palette)
    {
        Root = new GameObject(name).transform;
        Root.SetParent(parent, false);
        Root.localPosition = new Vector3(0f, 0f, depth);
        this.origin = origin;
        this.shapes = shapes;
        this.palette = palette;
    }

    public void Clear()
    {
        foreach (GameObject item in drawn)
        {
            item.SetActive(false);
            Object.Destroy(item);
        }
        drawn.Clear();
        foreach (Mesh mesh in ownedMeshes) Object.Destroy(mesh);
        ownedMeshes.Clear();
        frames.Clear();
        offset = Vector2.zero;
        scale = 1f;
    }

    /// <summary>Following shapes are placed around this point, until <see cref="Pop"/>.</summary>
    public void Push(float x, float y, float size = 1f)
    {
        frames.Push((offset, scale));
        offset += new Vector2(x, y) * scale;
        scale *= size;
    }

    public void Pop()
    {
        (offset, scale) = frames.Pop();
    }

    /// <summary>Position of a pixel relative to the root object.</summary>
    public Vector3 Local(float x, float y)
    {
        Vector2 pixel = offset + new Vector2(x, y) * scale - origin;
        return new Vector3(pixel.x * Unit, -pixel.y * Unit, 0f);
    }

    /// <summary>A rectangle from its top left corner.</summary>
    public void Box(float x, float y, float width, float height, YardColor color) =>
        Add(shapes.Square, color, Local(x + width / 2f, y + height / 2f), new Vector2(width, height) * (scale * Unit), 0f);

    public void Ellipse(float x, float y, float radiusX, float radiusY, YardColor color, float degrees = 0f) =>
        Add(shapes.Disc, color, Local(x, y), new Vector2(radiusX, radiusY) * (2f * scale * Unit), -degrees);

    public void Circle(float x, float y, float radius, YardColor color) => Ellipse(x, y, radius, radius, color);

    public void Line(float x1, float y1, float x2, float y2, float width, YardColor color)
    {
        Vector3 a = Local(x1, y1), b = Local(x2, y2);
        Vector3 along = b - a;
        float angle = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
        Add(shapes.Square, color, (a + b) * 0.5f, new Vector2(along.magnitude, width * scale * Unit), angle);
    }

    /// <summary>A convex polygon given as x, y pairs.</summary>
    public void Polygon(YardColor color, params float[] points)
    {
        var corners = new Vector3[points.Length / 2];
        for (int i = 0; i < corners.Length; i++) corners[i] = Local(points[i * 2], points[i * 2 + 1]);
        Mesh mesh = YardShapes.Build(corners);
        ownedMeshes.Add(mesh);
        Add(mesh, color, Vector3.zero, Vector2.one, 0f);
    }

    private void Add(Mesh mesh, YardColor color, Vector3 position, Vector2 size, float degrees)
    {
        var item = new GameObject("Shape", typeof(MeshFilter), typeof(MeshRenderer));
        Transform t = item.transform;
        t.SetParent(Root, false);
        position.z = -drawn.Count * DepthStep;
        t.localPosition = position;
        t.localRotation = Quaternion.Euler(0f, 0f, degrees);
        t.localScale = new Vector3(size.x, size.y, 1f);
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = item.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = palette.Get(color);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        drawn.Add(item);
    }
}
