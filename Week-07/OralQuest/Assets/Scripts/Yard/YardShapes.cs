using System;
using UnityEngine;

/// <summary>The two flat meshes every yard shape is made of.</summary>
public sealed class YardShapes : IDisposable
{
    private const int DiscSegments = 24;

    public Mesh Square { get; }
    public Mesh Disc { get; }

    public YardShapes()
    {
        Square = Build(new[]
        {
            new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f),
        });
        var circle = new Vector3[DiscSegments];
        for (int i = 0; i < DiscSegments; i++)
        {
            // Clockwise, so the face looks at the camera.
            float angle = -i * Mathf.PI * 2f / DiscSegments;
            circle[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.5f;
        }
        Disc = Build(circle);
    }

    /// <summary>A convex polygon. The corners may be given in either direction.</summary>
    public static Mesh Build(Vector3[] corners)
    {
        float area = 0f;
        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 a = corners[i], b = corners[(i + 1) % corners.Length];
            area += a.x * b.y - b.x * a.y;
        }
        if (area > 0f) Array.Reverse(corners);

        var normals = new Vector3[corners.Length];
        for (int i = 0; i < normals.Length; i++) normals[i] = Vector3.back;
        var triangles = new int[(corners.Length - 2) * 3];
        for (int i = 0; i < corners.Length - 2; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        var mesh = new Mesh { vertices = corners, normals = normals, triangles = triangles };
        mesh.RecalculateBounds();
        return mesh;
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(Square);
        UnityEngine.Object.Destroy(Disc);
    }
}
