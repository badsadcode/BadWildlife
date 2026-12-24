using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Everything about a spider that is not one of its two lumps: legs, feelers, jaws with fangs, eight eyes and the spinnerets.</summary>
internal sealed partial class Features
{
    /// <summary>Triangles of the left legs and which way each points, for the hair on them.</summary>
    private readonly List<(int Triangle, Vector3 Along)> _hairy = [];

    private void BuildSpider()
    {
        if (_r.PaleCross > 0.05f && detail >= 2) PaleCross();
        var left = mesh.Mark;
        for (int i = 0; i < Anatomy.SpiderPairs; i++) SpiderLeg(a.Legs[i * 2], a.Bends[i * 2]);
        if (detail >= 1 && !scant) { SpiderJaw(); if (detail >= 2) Feeler(); }
        if (detail >= 1) SpiderEyes();
        if (_r.Spinnerets > 0.05f && detail >= 2) Spinneret();
        mesh.Mirror(left, Opposite);
    }

    public void GrowOnLegs(Fur fur)
    {
        foreach (var (triangle, along) in _hairy)
        {
            var (p, q, s) = mesh.Corners(triangle);
            fur.AddLimb(mesh[p], mesh[q], mesh[s], along);
        }
    }

    private void SpiderLeg(Leg leg, LegBend bend)
    {
        Vector3 hip = a[leg.Upper], knee = a[leg.Lower], ankle = a[leg.Shank], toe = leg.Toe;
        float thick = _r.LegThickness;
        uint upper = (uint)leg.Upper, lower = (uint)leg.Lower, shank = (uint)leg.Shank, foot = (uint)leg.Foot;
        var side = new Vector3(MathF.Cos(bend.Heading), 0, -MathF.Sin(bend.Heading));
        if (scant) { Ribbon(); return; }

        var rings = new List<Ring>();
        var colors = new List<Vector3>();
        var ways = new List<Vector3>();
        bool ringed = _r.LegRings > 0.05f, kneed = _r.Knees > 0.05f;
        // Positions run from 0 to 1 along the thigh, on to 2 along the shin and to 3 at the toe.
        At(-0.10f, 0.95f, false, false);
        if (detail >= 3)
        {
            At(0.40f, 1.12f, false, false);
            if (ringed) At(0.80f, 0.96f, false, false);
            At(ringed ? 0.82f : 0.95f, ringed ? 0.95f : 0.88f, false, true);
            At(1.06f, 0.92f, true, true);
            if (ringed && !kneed) At(1.08f, 0.92f, false, false);
            At(1.34f, 0.96f, true, false);
            if (kneed) At(1.36f, 0.96f, false, false);
            if (ringed) { At(1.74f, 0.74f, false, false); At(1.76f, 0.74f, false, true); }
            At(1.95f, 0.66f, false, true);
            At(2.08f, 0.62f, false, ringed);
            if (ringed) At(2.10f, 0.62f, false, false);
            At(2.62f, 0.48f, false, false);
        }
        else if (detail == 2)
        {
            At(1.0f, 1.0f, true, false);
            At(1.35f, 0.94f, true, false);
            At(2.0f, 0.66f, false, ringed);
            At(2.62f, 0.48f, false, false);
        }
        else
        {
            At(1.0f, 1.15f, true, false);
            At(2.0f, 0.75f, false, false);
        }
        int first = mesh.TriangleCount, sides = detail >= 3 ? 5 : detail == 2 ? 4 : 3;
        // A corner on top gives the leg a ridge that catches the light.
        Tube(rings, sides, (s, _) => colors[s], toe, coat.SpiderLeg(false, false, 1), foot, Whole);
        // No tufts on the claws.
        for (int i = first; i < mesh.TriangleCount - sides; i++) _hairy.Add((i, ways[Math.Min((i - first) / (sides * 2), ways.Count - 1)]));

        void At(float u, float width, bool onKnee, bool inRing)
        {
            var (p, q, slope) = u < 1 ? (hip, knee, bend.Thigh) : u < 2 ? (knee, ankle, bend.Shin) : (ankle, toe, bend.Foot);
            float along = u < 1 ? u : u < 2 ? u - 1 : u - 2;
            // Rings close to a joint lean with it, or they would cut through each other on its inner side.
            slope = Lean(1, (bend.Thigh + bend.Shin) / 2, Lean(2, (bend.Shin + bend.Foot) / 2, slope));
            float Lean(int joint, float both, float own) => both + (own - both) * MathF.Min(1, MathF.Abs(u - joint) / 0.3f);
            // Bends evenly over a short stretch around each joint.
            var (joints, weights) = u < 0.8f ? (upper, Whole) : u < 1.2f ? Blend(upper, lower, Share(1)) : u < 1.8f ? (lower, Whole) : u < 2.2f ? Blend(lower, shank, Share(2)) : u < 2.5f ? (shank, Whole) : (foot, Whole);
            var up = Vector3.Cross(LegBend.Direction(bend.Heading, slope), side);
            rings.Add(new Ring(Vector3.Lerp(p, q, along), up * thick * width, -side * thick * width, joints, weights));
            // Too few rings for sharp bands far away: their average has to do.
            var color = coat.SpiderLeg(onKnee, inRing, MathF.Max(0, u - 1) / 2);
            colors.Add(detail < 2 ? Vector3.Lerp(color, coat.SpiderLeg(false, true, 0), 0.3f) : color);
            ways.Add(LegBend.Direction(bend.Heading, slope));
            float Share(int joint) => Coat.Smooth(joint - 0.2f, joint + 0.2f, u);
        }

        static (uint, Vector4) Blend(uint one, uint two, float share) => share < 0.01f ? (one, Whole) : share > 0.99f ? (two, Whole) : (one | two << 8, new Vector4(1 - share, share, 0, 0));

        // Three flat pieces seen from above and below: all a tiny far spider needs.
        void Ribbon()
        {
            Vector3 wide = side * thick * 1.3f, tip = toe;
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                int p = Point(hip - wide, upper, 0), q = Point(hip + wide, upper, 0), s = Point(knee - wide, lower, 0), t = Point(knee + wide, lower, 0), e = Point(tip, foot, 1);
                foreach (var (x, y, z) in (ReadOnlySpan<(int, int, int)>)[(p, q, t), (p, t, s), (s, t, e)])
                    if (Vector3.Cross(mesh[y].Position - mesh[x].Position, mesh[z].Position - mesh[x].Position).Y * face > 0) mesh.Triangle(x, y, z); else mesh.Triangle(x, z, y);
                mesh.SmoothNormals(mark.Points, mark.Indices);
            }
            int Point(Vector3 at, uint bone, float along) => mesh.Add(new(at, default, coat.SpiderLeg(false, false, along), bone, Whole));
        }
    }

    private void Feeler()
    {
        var (at, elbow, end) = a.Feeler;
        uint root = (uint)a["FeelerL"], tip = (uint)a["FeelerTipL"];
        float thick = _r.LegThickness * 0.72f;
        int sides = detail >= 3 ? 5 : 4;
        var one = Vector3.Normalize(elbow - at);
        var two = Vector3.Normalize(end - elbow);
        Vector3 color = coat.SpiderLeg(false, false, 0.2f);
        Tube([Across(at - one * 0.08f, one, thick * 0.9f, root, Whole), Across(elbow, one + two, thick, root | tip << 8, new(0.5f, 0.5f, 0, 0)), Across(Vector3.Lerp(elbow, end, 0.82f), two, thick * 0.95f, tip, Whole)],
            sides, (_, _) => color, end, color * 0.8f, tip, Whole);
    }

    /// <summary>A ring around a line that points away from the body.</summary>
    private static Ring Across(Vector3 at, Vector3 axis, float radius, uint joints, Vector4 weights)
    {
        axis = Vector3.Normalize(axis);
        var right = Vector3.Normalize(Vector3.Cross(MathF.Abs(axis.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitZ, axis));
        return new(at, right * radius, Vector3.Cross(axis, right) * radius, joints, weights);
    }

    private void SpiderJaw()
    {
        var (at, way, length, radius) = a.Jaw;
        uint jaw = (uint)a["JawL"], fang = (uint)a["FangL"];
        Vector3 End(float t) => at + way * length * t;
        var color = coat.Horn;
        if (detail == 1) { Tube([Across(End(-0.2f), way, radius * 1.1f, jaw, Whole)], 3, (_, _) => color, End(1.05f), color, jaw, Whole); return; }
        Tube([Across(End(-0.25f), way, radius * 0.8f, jaw, Whole), Across(End(0.30f), way, radius * 1.05f, jaw, Whole), Across(End(0.86f), way, radius * 0.75f, jaw, Whole)],
            detail >= 3 ? 6 : 4, (_, _) => color, End(1.02f), color * 0.7f, jaw, Whole);
        if (_r.SpiderFangs < 0.05f) return;
        // Folded in under the jaw, where it points down and back.
        float size = 0.17f * _r.SpiderFangs;
        var root = a[a["FangL"]];
        var dark = new Vector3(0.010f, 0.006f, 0.005f);
        Limb([root + Vector3.UnitZ * radius * 0.35f, root + new Vector3(-0.05f, -0.55f, 0.02f) * size, root + new Vector3(-0.22f, -0.95f, -0.40f) * size], MathF.Min(radius * 0.42f, size * 0.28f), size * 0.05f, detail >= 3 ? 4 : 3, dark, dark * 3, fang);
    }

    /// <summary>Two rows of four. Which pair is the big one tells the kinds apart.</summary>
    private void SpiderEyes()
    {
        float front = MathF.Max(0, _r.BigEyes), upper = MathF.Max(0, -_r.BigEyes), size = _r.EyeSize;
        // Direction from the middle of the face, and size.
        var eyes = new (Vector3 Way, float Size, bool Main)[]
        {
            (Vector3.Lerp(new(0.22f, 0.42f, 1), new(0.32f, 0.18f, 1), front), 1 + 1.35f * front, front > 0.3f),
            (Vector3.Lerp(new(0.55f, 0.95f, 0.85f), new(0.46f, 0.95f, 1), upper), 1 + 1.1f * upper - 0.35f * front, upper > 0.3f),
            (Vector3.Lerp(new(0.62f, 0.42f, 0.9f), new(1.05f, 0.30f, 0.85f), front), 1 + 0.45f * front, false),
            (Vector3.Lerp(new(0.95f, 0.95f, 0.45f), new(0.75f, 1.0f, -0.25f), MathF.Max(front, upper * 0.7f)), 1 + 0.45f * upper, false),
        };
        foreach (var (way, share, main) in eyes)
        {
            if (detail == 1 && !main) continue;
            float s = size * share;
            var at = Surface(a.Skull, Vector3.Normalize(way with { X = way.X * a.HeadWidth / _r.CarapaceHeight }));
            var n = field.Normal(at);
            if (main) n = Vector3.Normalize(n + Vector3.UnitZ * 1.5f);
            var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, n));
            var up = Vector3.Cross(n, right);
            Vector3 dark = coat.Eye, black = new(0.004f);
            if (detail < 3 || !main)
            {
                Tube([new(at - n * s * 0.15f, right * s, up * s, _head, Whole)], detail >= 3 ? 5 : 4, (_, k) => dark * 0.6f, at + n * s * 0.75f, Vector3.Lerp(dark, Vector3.One, 0.025f), _head, Whole);
                continue;
            }
            Tube([new(at - n * s * 0.4f, right * s, up * s, _head, Whole), new(at + n * s * 0.35f, right * s * 0.78f, up * s * 0.78f, _head, Whole)], 8, (i, _) => i == 0 ? dark * 0.3f : dark, at + n * s * 0.72f, black, _head, Whole);
            var glint = at + n * s * 0.62f + up * s * 0.34f + right * s * 0.22f;
            Tube([new(glint - n * s * 0.25f, right * s * 0.24f, up * s * 0.24f, _head, Whole)], 4, (_, _) => Vector3.One, glint + n * s * 0.08f, Vector3.One, _head, Whole);
        }
    }

    private void Spinneret()
    {
        uint bone = (uint)a["Abdomen"];
        float size = 0.20f * _r.Spinnerets;
        var end = Surface(a.AbdomenAt(0.7f), Vector3.Normalize(a.AbdomenAxis * 0.94f - a.AbdomenUp * 0.34f));
        var way = Vector3.Normalize(a.AbdomenAxis * 1.0f - a.AbdomenUp * 0.25f + Vector3.UnitX * 0.35f);
        Tube([Across(end + Vector3.UnitX * size * 0.22f - way * size * 0.3f, way, size * 0.24f, bone, Whole)], 4, (_, _) => coat.Leg * 0.8f, end + Vector3.UnitX * size * 0.22f + way * size, coat.Leg * 0.6f, bone, Whole);
    }

    /// <summary>The garden spider's badge: pale drops in the shape of a cross, laid flat on the skin.</summary>
    private void PaleCross()
    {
        uint bone = (uint)a["Abdomen"];
        float size = _r.AbdomenWidth * 0.075f * (0.5f + 0.5f * _r.PaleCross);
        foreach (var (t, across, stretch) in (ReadOnlySpan<(float, float, float)>)[(0.20f, 0, 1.5f), (0.33f, 0, 1.2f), (0.46f, 0, 1.0f), (0.60f, 0, 0.8f), (0.34f, 0.24f, 1), (0.34f, -0.24f, 1), (0.36f, 0.44f, 0.8f), (0.36f, -0.44f, 0.8f)])
        {
            if (detail < 3 && t > 0.5f) continue;
            // The field only knows the left half.
            var from = a.AbdomenAt(t);
            var at = Surface(from, Vector3.Normalize(a.AbdomenUp * _r.AbdomenHeight + Vector3.UnitX * MathF.Abs(across) * _r.AbdomenWidth * 1.3f));
            var n = field.Normal(at);
            if (across < 0) (at, n) = (at with { X = -at.X }, n with { X = -n.X });
            var ahead = Vector3.Normalize(a.AbdomenAxis - n * Vector3.Dot(a.AbdomenAxis, n));
            var side = Vector3.Cross(ahead, n);
            at += n * 0.012f;
            int first = mesh.Add(new(at - ahead * size * stretch, n, coat.Blaze, bone, Whole));
            mesh.Add(new(at + side * size * 0.75f, n, coat.Blaze, bone, Whole));
            mesh.Add(new(at + ahead * size * stretch, n, coat.Blaze, bone, Whole));
            mesh.Add(new(at - side * size * 0.75f, n, coat.Blaze, bone, Whole));
            bool right = Vector3.Dot(Vector3.Cross(mesh[first + 1].Position - mesh[first].Position, mesh[first + 2].Position - mesh[first].Position), n) > 0;
            mesh.Triangle(first, first + (right ? 1 : 2), first + (right ? 2 : 1));
            mesh.Triangle(first, first + (right ? 2 : 3), first + (right ? 3 : 2));
        }
    }
}
