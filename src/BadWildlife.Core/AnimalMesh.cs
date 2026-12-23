using System.Numerics;
using System.Runtime.InteropServices;

namespace BadWildlife.Core;

/// <param name="Joints">Four bone indices, one byte each, lowest byte first.</param>
/// <param name="Color">Linear RGB.</param>
/// <param name="Uv">Only used by fur; the body has no texture.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector3 Color, uint Joints, Vector4 Weights, Vector2 Uv = default)
{
    public int Joint(int i) => (int)(Joints >> (i * 8) & 255);
}

public sealed record AnimalMesh(Vertex[] Vertices, int[] Indices)
{
    public int TriangleCount => Indices.Length / 3;

    public (Vector3 Min, Vector3 Max) Bounds()
    {
        Vector3 min = new(float.MaxValue), max = new(float.MinValue);
        foreach (var v in Vertices) { min = Vector3.Min(min, v.Position); max = Vector3.Max(max, v.Position); }
        return (min, max);
    }

    /// <summary>The mesh with a pose applied, the way a game engine's vertex shader does it.</summary>
    public AnimalMesh Skinned(ReadOnlySpan<Matrix4x4> palette)
    {
        var result = new Vertex[Vertices.Length];
        for (int i = 0; i < result.Length; i++)
        {
            var v = Vertices[i];
            Vector3 p = default, n = default;
            for (int k = 0; k < 4; k++)
            {
                float w = v.Weights[k];
                if (w == 0) continue;
                p += Vector3.Transform(v.Position, palette[v.Joint(k)]) * w;
                n += Vector3.TransformNormal(v.Normal, palette[v.Joint(k)]) * w;
            }
            result[i] = v with { Position = p, Normal = Geo.SafeNormalize(n, Vector3.UnitY) };
        }
        return new AnimalMesh(result, Indices);
    }
}

/// <summary>Collects surfaces in rest-pose units and writes them out in the chosen style.</summary>
internal sealed class MeshBuilder
{
    public readonly record struct Point(Vector3 Position, Vector3 Normal, Vector3 Color, uint Joints, Vector4 Weights);

    private readonly List<Point> _points = [];
    private readonly List<int> _indices = [];

    public int TriangleCount => _indices.Count / 3;
    public (int A, int B, int C) Corners(int triangle) => (_indices[triangle * 3], _indices[triangle * 3 + 1], _indices[triangle * 3 + 2]);
    public Point this[int i] { get => _points[i]; set => _points[i] = value; }

    /// <summary>Removes points added since a mark that no triangle uses.</summary>
    public void DropUnused(int firstPoint)
    {
        var used = new bool[_points.Count];
        foreach (int i in _indices) used[i] = true;
        var map = new int[_points.Count];
        int next = firstPoint;
        for (int i = 0; i < map.Length; i++)
        {
            if (i < firstPoint) { map[i] = i; continue; }
            if (!used[i]) continue;
            _points[next] = _points[i];
            map[i] = next++;
        }
        _points.RemoveRange(next, _points.Count - next);
        for (int i = 0; i < _indices.Count; i++) _indices[i] = map[_indices[i]];
    }
    public int Add(Point p) { _points.Add(p); return _points.Count - 1; }
    public void Triangle(int a, int b, int c) { _indices.Add(a); _indices.Add(b); _indices.Add(c); }

    /// <summary>Fills in smooth normals for everything from <paramref name="firstPoint"/> on, weighted by area.</summary>
    public void SmoothNormals(int firstPoint, int firstIndex)
    {
        var sum = new Vector3[_points.Count - firstPoint];
        for (int i = firstIndex; i < _indices.Count; i += 3)
        {
            Vector3 a = _points[_indices[i]].Position, n = Vector3.Cross(_points[_indices[i + 1]].Position - a, _points[_indices[i + 2]].Position - a);
            for (int k = 0; k < 3; k++) sum[_indices[i + k] - firstPoint] += n;
        }
        for (int i = 0; i < sum.Length; i++) _points[firstPoint + i] = _points[firstPoint + i] with { Normal = Geo.SafeNormalize(sum[i], Vector3.UnitY) };
    }

    public (int Points, int Indices) Mark => (_points.Count, _indices.Count);

    /// <summary>Copies everything since a mark to the animal's right side.</summary>
    public void Mirror((int Points, int Indices) since, Func<int, int> opposite)
    {
        int endPoint = _points.Count, endIndex = _indices.Count;
        for (int i = since.Points; i < endPoint; i++)
        {
            var p = _points[i];
            uint joints = 0;
            for (int k = 0; k < 4; k++) joints |= (uint)opposite((int)(p.Joints >> (k * 8) & 255)) << (k * 8);
            _points.Add(p with { Position = p.Position with { X = -p.Position.X }, Normal = p.Normal with { X = -p.Normal.X }, Joints = joints });
        }
        int shift = endPoint - since.Points;
        for (int i = since.Indices; i < endIndex; i += 3) Triangle(_indices[i] + shift, _indices[i + 2] + shift, _indices[i + 1] + shift);
    }

    public AnimalMesh Build(AnimalStyle style, float size)
    {
        if (style == AnimalStyle.Stylized)
            return new AnimalMesh([.. _points.Select(p => new Vertex(p.Position * size, p.Normal, Vector3.Clamp(p.Color, default, Vector3.One), p.Joints, p.Weights))], [.. _indices]);
        // One flat colour and direction per face, so corners cannot be shared.
        var vertices = new Vertex[_indices.Count];
        for (int i = 0; i < _indices.Count; i += 3)
        {
            Point a = _points[_indices[i]], b = _points[_indices[i + 1]], c = _points[_indices[i + 2]];
            var n = Geo.SafeNormalize(Vector3.Cross(b.Position - a.Position, c.Position - a.Position), a.Normal);
            var color = Vector3.Clamp((a.Color + b.Color + c.Color) / 3, default, Vector3.One);
            for (int k = 0; k < 3; k++)
            {
                var p = _points[_indices[i + k]];
                vertices[i + k] = new Vertex(p.Position * size, n, color, p.Joints, p.Weights);
            }
        }
        return new AnimalMesh(vertices, [.. Enumerable.Range(0, vertices.Length)]);
    }
}
