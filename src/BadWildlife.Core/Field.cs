using System.Numerics;
using System.Runtime.CompilerServices;

namespace BadWildlife.Core;

public enum Part { Torso, Neck, Head, Muzzle, Leg, Foot, Udder, Wool, Mane, Trunk }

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
    /// <summary>A mouth: everything ahead of the hinge and below the lip is taken away from the shapes added before it.</summary>
    private (int After, Vector3 Hinge, Vector3 Ahead, Vector3 Up, float Deep) _mouth = (-1, default, default, default, 0);
    public void CutMouth(Vector3 hinge, Vector3 ahead, Vector3 up, float deep) => _mouth = (_cones.Count, hinge, ahead, up, deep);
    /// <summary>Depth and size of the lumps in the wool; no wool if 0.</summary>
    private float _lumpDepth, _lumpSize;
    public int BoneCount { get; }

    /// <summary>A joint of the neck. The skin bends evenly over <paramref name="Reach"/> to both sides of it.</summary>
    public sealed record Bend(int Before, int Bone, Vector3 Joint, Vector3 Along, float Reach);

    /// <summary>
    /// The neck's joints from chest to head. If skin followed the next bone before it reaches that bone's joint, a lowered
    /// neck would lever it up into a hunch.
    /// </summary>
    public IReadOnlyList<Bend> Bends { get; set; } = [];
    /// <summary>A snake's bones and the middles of the stretches they hold, from head to tail. Skin between two middles is shared by how near it is to each.</summary>
    public IReadOnlyList<(int Bone, float Middle)> Spine { get; set; } = [];
    public Vector3 Min { get; private set; } = new(float.MaxValue);
    public Vector3 Max { get; private set; } = new(float.MinValue);

    public Field(int boneCount) => BoneCount = boneCount;

    /// <summary>Makes sure that the flesh is searched for as far to the side as this. Shapes much wider than tall need it.</summary>
    public void Widen(float x) => Max = Max with { X = MathF.Max(Max.X, x) };

    public void Add(Part part, Vector3 a, float radiusA, Vector3 b, float radiusB, float flat, float blend, int boneA, int boneB)
    {
        Min = Vector3.Min(Min, Vector3.Min(a - new Vector3(radiusA), b - new Vector3(radiusB)));
        Max = Vector3.Max(Max, Vector3.Max(a + new Vector3(radiusA), b + new Vector3(radiusB)));
        if (flat > 1) Widen(MathF.Max(a.X + radiusA * flat, b.X + radiusB * flat)); // a ray's head or an ankylosaur's back would be cut off at the sides
        a.X /= flat;
        b.X /= flat;
        var axis = b - a;
        float length = MathF.Max(axis.LengthSquared(), 1e-10f), slope = radiusA - radiusB;
        _cones.Add(new Cone(a, axis, radiusA, radiusB, flat, blend, boneA, boneB, part, length, slope, length - slope * slope, 1 / length, MathF.Min(1, flat)));
    }

    public void Ball(Part part, Vector3 center, float radius, float flat, float blend, int bone) =>
        Add(part, center, radius, center + Vector3.UnitZ * 1e-4f, radius, flat, blend, bone, bone);

    /// <summary>Wraps the flesh that <paramref name="covers"/> picks (by part and bones) in a lumpy fleece. Call it last.</summary>
    /// <param name="covers">Share of the thickness at both ends of a shape; 0 for a bare one.</param>
    public void Fleece(float thickness, float lumpSize, Func<Part, int, int, (float A, float B)> covers)
    {
        (_lumpDepth, _lumpSize) = (MathF.Min(thickness * 0.8f, lumpSize * 0.35f), lumpSize);
        foreach (var c in _cones.ToArray())
        {
            var (a, b) = covers(c.Part, c.BoneA, c.BoneB);
            if (a <= 0) continue;
            float ra = c.RadiusA + thickness * a, rb = c.RadiusB + thickness * b;
            // As thick at the sides as on top, although the shape is flattened.
            float flat = ((c.RadiusA + c.RadiusB) * c.Flat + thickness * (a + b)) / (ra + rb);
            Vector3 from = c.A with { X = c.A.X * c.Flat }, to = c.A + c.Axis;
            Add(Part.Wool, from, ra, to with { X = to.X * c.Flat }, rb, flat, 0.05f, c.BoneA, c.BoneB);
        }
    }

    /// <summary>How far a point lies in the creases of the wool: 0 on top of a lump, 1 between lumps.</summary>
    public float Crease(Vector3 p)
    {
        // Round lumps around one random point per grid cell.
        p = p with { X = MathF.Abs(p.X) } / _lumpSize;
        int x0 = (int)MathF.Floor(p.X), y0 = (int)MathF.Floor(p.Y), z0 = (int)MathF.Floor(p.Z);
        float nearest = 1;
        for (int z = z0 - 1; z <= z0 + 1; z++)
            for (int y = y0 - 1; y <= y0 + 1; y++)
                for (int x = x0 - 1; x <= x0 + 1; x++)
                {
                    uint h = (uint)(x * 73856093 ^ y * 19349663 ^ z * 83492791);
                    h = (h ^ h >> 15) * 0x2C1B3C6D;
                    h = (h ^ h >> 12) * 0x297A2D39;
                    h ^= h >> 15;
                    var point = new Vector3(x + 0.15f + 0.7f * (h & 1023) / 1023f, y + 0.15f + 0.7f * (h >> 10 & 1023) / 1023f, z + 0.15f + 0.7f * (h >> 20 & 1023) / 1023f);
                    nearest = MathF.Min(nearest, Vector3.DistanceSquared(p, point));
                }
        return nearest;
    }

    public float Distance(Vector3 p)
    {
        float d = 1e6f;
        float crease = -1;
        int index = 0;
        foreach (ref readonly var c in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_cones))
        {
            if (index++ == _mouth.After) d = Cut(d, p);
            float e = Distance(c, p);
            if (c.Part == Part.Wool)
            {
                // Farther away the shallowest answer is good enough, and much quicker.
                if (MathF.Abs(e) < 0.08f) e += _lumpDepth * (crease < 0 ? crease = Crease(p) : crease);
            }
            float h = MathF.Max(c.Blend - MathF.Abs(d - e), 0) / c.Blend;
            d = MathF.Min(d, e) - h * h * c.Blend * 0.25f;
        }
        return index == _mouth.After ? Cut(d, p) : d; // nothing was added after the mouth

        float Cut(float d, Vector3 p)
        {
            var q = p - _mouth.Hinge;
            float ahead = Vector3.Dot(q, _mouth.Ahead), below = -Vector3.Dot(q, _mouth.Up);
            return MathF.Max(d, MathF.Min(MathF.Min(ahead, below), _mouth.Deep - below));
        }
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
        float ofNeck = 0;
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
            if (Spine.Count > 0 && (c.Part is Part.Neck or Part.Torso)) ofNeck += share;
            else if (Bends.Any(b => b.Bone != Bends[^1].Bone && (b.Bone == c.BoneA || b.Bone == c.BoneB))) ofNeck += share;
            else
            {
                bones[c.BoneA] += share * (1 - t);
                bones[c.BoneB] += share * t;
            }
            parts[(int)c.Part] += share;
            total += share;
        }
        if (Spine.Count > 0)
        {
            int k = 1;
            while (k < Spine.Count - 1 && Spine[k].Middle > p.Z) k++;
            float t = Math.Clamp((Spine[k - 1].Middle - p.Z) / (Spine[k - 1].Middle - Spine[k].Middle), 0, 1);
            bones[Spine[k - 1].Bone] += ofNeck * (1 - t);
            bones[Spine[k].Bone] += ofNeck * t;
        }
        foreach (var b in Bends)
        {
            // What is beyond this joint follows its bone; the rest stays with the bones before it.
            float beyond = Coat.Smooth(-b.Reach, b.Reach, Vector3.Dot(p - b.Joint, b.Along));
            bones[b.Before] += ofNeck * (1 - beyond);
            ofNeck *= beyond;
            if (b == Bends[^1]) bones[b.Bone] += ofNeck;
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
