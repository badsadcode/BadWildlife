using System.Numerics;
using System.Runtime.CompilerServices;

namespace BadWildlife.Core;

public enum Part { Torso, Neck, Head, Muzzle, Leg, Foot, Udder }

/// <summary>
/// The animal's flesh as a signed distance field: rounded cones melted together. Only the left half (x ≥ 0) is described;
/// the mesh is mirrored afterwards. Distances are lower bounds, exact only near round shapes.
/// </summary>
public sealed class Field
{
    /// <param name="Flat">Width relative to height: 0.5 is half as wide as it is tall.</param>
    /// <param name="Blend">How far this shape melts into the earlier ones.</param>
    /// <param name="BoneA">Bone that moves the start; <paramref name="BoneB"/> moves the end.</param>
    private readonly record struct Cone(Vector3 A, Vector3 Axis, float RadiusA, float RadiusB, float Flat, float Blend, int BoneA, int BoneB, Part Part,
        float LengthSquared, float Slope, float A2, float InverseLengthSquared, float Scale);

    private readonly List<Cone> _cones = [];
    public int BoneCount { get; }
    public Vector3 Min { get; private set; } = new(float.MaxValue);
    public Vector3 Max { get; private set; } = new(float.MinValue);

    public Field(int boneCount) => BoneCount = boneCount;

    public void Add(Part part, Vector3 a, float radiusA, Vector3 b, float radiusB, float flat, float blend, int boneA, int boneB)
    {
        Min = Vector3.Min(Min, Vector3.Min(a - new Vector3(radiusA), b - new Vector3(radiusB)));
        Max = Vector3.Max(Max, Vector3.Max(a + new Vector3(radiusA), b + new Vector3(radiusB)));
        a.X /= flat;
        b.X /= flat;
        var axis = b - a;
        float length = MathF.Max(axis.LengthSquared(), 1e-10f), slope = radiusA - radiusB;
        _cones.Add(new Cone(a, axis, radiusA, radiusB, flat, blend, boneA, boneB, part, length, slope, length - slope * slope, 1 / length, MathF.Min(1, flat)));
    }

    public void Ball(Part part, Vector3 center, float radius, float flat, float blend, int bone) =>
        Add(part, center, radius, center + Vector3.UnitZ * 1e-4f, radius, flat, blend, bone, bone);

    public float Distance(Vector3 p)
    {
        float d = 1e6f;
        foreach (ref readonly var c in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_cones))
        {
            float e = Distance(c, p);
            float h = MathF.Max(c.Blend - MathF.Abs(d - e), 0) / c.Blend;
            d = MathF.Min(d, e) - h * h * c.Blend * 0.25f;
        }
        return d;
    }

    public Vector3 Normal(Vector3 p)
    {
        const float e = 0.004f;
        var g = new Vector3(
            Distance(p + new Vector3(e, 0, 0)) - Distance(p - new Vector3(e, 0, 0)),
            Distance(p + new Vector3(0, e, 0)) - Distance(p - new Vector3(0, e, 0)),
            Distance(p + new Vector3(0, 0, e)) - Distance(p - new Vector3(0, 0, e)));
        if (p.X < 1e-5f) g.X = 0; // the mirrored half pulls exactly the other way
        return Geo.SafeNormalize(g, Vector3.UnitY);
    }

    /// <summary>The first point of the skin on a ray that starts inside the body.</summary>
    public Vector3 Surface(Vector3 from, Vector3 direction)
    {
        float t = 0;
        for (int i = 0; i < 60; i++)
        {
            float d = Distance(from + direction * t);
            if (d > -1e-4f) break;
            t += MathF.Max(-d, 1e-4f);
        }
        return from + direction * t;
    }

    /// <summary>Which bones and body parts own the surface near a point. Both sets of shares add up to 1.</summary>
    public void Describe(Vector3 p, Span<float> bones, Span<float> parts)
    {
        bones.Clear();
        parts.Clear();
        Span<float> distances = stackalloc float[_cones.Count];
        float nearest = float.MaxValue;
        for (int i = 0; i < _cones.Count; i++) nearest = MathF.Min(nearest, distances[i] = Distance(_cones[i], p));
        float total = 0;
        for (int i = 0; i < _cones.Count; i++)
        {
            var c = _cones[i];
            float share = MathF.Exp(-(distances[i] - nearest) / (0.10f * MathF.Min(c.RadiusA, c.RadiusB) + 0.004f));
            if (share < 1e-3f) continue;
            float t = Math.Clamp(Vector3.Dot(p with { X = p.X / c.Flat } - c.A, c.Axis) * c.InverseLengthSquared, 0, 1);
            bones[c.BoneA] += share * (1 - t);
            bones[c.BoneB] += share * t;
            parts[(int)c.Part] += share;
            total += share;
        }
        foreach (ref float b in bones) b /= total;
        foreach (ref float q in parts) q /= total;
    }

    /// <summary>Rounded cone after Inigo Quilez, with everything that does not depend on the point worked out beforehand.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float Distance(in Cone c, Vector3 p)
    {
        p.X /= c.Flat;
        var pa = p - c.A;
        float y = Vector3.Dot(pa, c.Axis), z = y - c.LengthSquared;
        float x2 = (pa * c.LengthSquared - c.Axis * y).LengthSquared();
        float y2 = y * y * c.LengthSquared, z2 = z * z * c.LengthSquared;
        float k = MathF.Sign(c.Slope) * c.Slope * c.Slope * x2;
        float d;
        if (MathF.Sign(z) * c.A2 * z2 > k) d = MathF.Sqrt(x2 + z2) * c.InverseLengthSquared - c.RadiusB;
        else if (MathF.Sign(y) * c.A2 * y2 < k) d = MathF.Sqrt(x2 + y2) * c.InverseLengthSquared - c.RadiusA;
        else d = (MathF.Sqrt(x2 * c.A2 * c.InverseLengthSquared) + y * c.Slope) * c.InverseLengthSquared - c.RadiusA;
        return d * c.Scale;
    }
}
