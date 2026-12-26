using System.Numerics;

namespace BadWildlife.Core;

/// <summary>A long low body that runs on into the tail, a head with a mouth cut into it, and legs to the sides.</summary>
internal static class ReptileFlesh
{
    public static Field Build(Anatomy a)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        if (a.Snake) { Snake(a, f); return f; }
        if (a.Frog) return FrogFlesh.Build(a);
        if (a.Dino) return DinoFlesh.Build(a);
        if (a.Turtle) { Turtle(a, f); return f; }
        int hips = a["Hips"], spine = a["Spine"], chest = a["Chest"], neck = a["Neck"], neck2 = a["Neck2"], head = a["Head"];
        float chestR = r.ChestDepth / 2, hipR = r.WaistDepth / 2, chestFlat = r.ChestWidth / r.ChestDepth, hipFlat = r.HipWidth / r.WaistDepth;
        Vector3 back = a.HipMiddle, front = a.ChestMiddle;

        // The trunk in short pieces along a smooth curve, widest a little ahead of the middle.
        const int sections = 6;
        (Vector3 At, float Radius, float Flat) Section(float u)
        {
            float swell = MathF.Sin(MathF.PI * u), radius = hipR + (chestR * 0.94f - hipR) * u + MathF.Max(chestR, hipR) * 0.13f * swell;
            var at = Vector3.Lerp(back, front, u) + Vector3.UnitY * r.Arch * swell;
            at.Y = MathF.Max(at.Y, r.BellyClear + radius);
            return (at, radius, hipFlat + (chestFlat - hipFlat) * u + 0.05f * swell);
        }
        for (int i = 0; i < sections; i++)
        {
            var (p, pr, pf) = Section(i / (float)sections);
            var (q, qr, qf) = Section((i + 1f) / sections);
            f.Add(Part.Torso, p, pr, q, qr, (pf + qf) / 2, 0.05f, i < 2 ? hips : i < 4 ? spine : chest, i < 1 ? hips : i < 3 ? spine : chest);
        }
        f.Add(Part.Torso, front, chestR * 0.92f, front + Vector3.UnitZ * chestR * 0.5f, chestR * 0.70f, chestFlat, 0.06f, chest, chest);

        // One cone from the middle of each tail bone to the middle of the next, so that the skin bends evenly.
        const int joints = Anatomy.ReptileTailBones, pieces = 2;
        for (int i = 0; i <= joints * pieces; i++)
        {
            float t0 = i / (float)(joints * pieces + 1), t1 = (i + 1) / (float)(joints * pieces + 1);
            float flat0 = 1 + (r.TailFlat - 1) * Coat.Smooth(0, 0.35f, t0);
            f.Add(Part.Torso, a.TailPoint(t0), a.TailRadius(t0), a.TailPoint(t1), a.TailRadius(t1), i == 0 ? MathF.Max(flat0, MathF.Min(1.3f, hipFlat)) : flat0, 0.012f + 0.05f * Coat.Smooth(0.15f, 0, t0), Bone(t0), Bone(t1));
        }
        int Bone(float t) => t * joints < 0.3f ? hips : a[$"Tail{Math.Clamp((int)MathF.Round(t * joints + 0.5f), 1, joints)}"];

        // Neck.
        float nt = r.NeckThickness, hs = r.HeadSize, wide = r.HeadFlat;
        Vector3 neckBase = a[neck], middle = a[neck2], joint = a[head];
        float neckFlat = (chestFlat + wide) / 2;
        f.Add(Part.Neck, neckBase - Vector3.UnitZ * nt * 0.6f, MathF.Max(nt * 1.1f, chestR * 0.72f), middle, nt, neckFlat, 0.07f, neck, neck2);
        f.Add(Part.Neck, middle, nt, joint + a.HeadForward * hs * 0.1f, MathF.Min(nt * 0.95f, hs), (neckFlat + wide) / 2, 0.05f, neck2, head);
        Vector3 first = Vector3.Normalize(middle - neckBase), second = Vector3.Normalize(joint - middle);
        f.Bends =
        [
            new(chest, neck, neckBase, Vector3.Normalize(first + Vector3.UnitZ * 0.6f), MathF.Max(nt, chestR * 0.6f)),
            new(neck, neck2, middle, Vector3.Normalize(first + second), r.NeckLength * 0.40f),
            new(neck2, head, joint, second, hs * 0.7f),
        ];

        Head(a, f);
        float lip = a.Mouth.Height;
        if (r.Dewlap > 0.01f)
        {
            // Hangs under the throat like a flag.
            float deep = r.Dewlap;
            Vector3 chin = a.HeadPoint(0, lip - hs * 0.45f, hs * 0.25f), chestward = Vector3.Lerp(neckBase, front, 0.35f) - Vector3.UnitY * chestR * 0.55f;
            f.Add(Part.Neck, chin, hs * 0.16f, Vector3.Lerp(chin, chestward, 0.45f) - Vector3.UnitY * deep * 0.62f, MathF.Max(0.05f, deep * 0.38f), 0.30f, 0.03f, a["Jaw"], neck2);
            f.Add(Part.Neck, Vector3.Lerp(chin, chestward, 0.45f) - Vector3.UnitY * deep * 0.62f, MathF.Max(0.05f, deep * 0.38f), chestward, chestR * 0.4f, 0.30f, 0.03f, neck2, neck);
        }

        Legs(a, f);
        return f;
    }

    private static void Legs(Anatomy a, Field f)
    {
        var r = a.Recipe;
        float lt = r.LegThickness, fs = r.FootSize;
        foreach (var leg in a.Legs.Where(l => l.Left))
        {
            Vector3 upper = a[leg.Upper], lower = a[leg.Lower], wrist = a[leg.Shank], knuckles = a[leg.Foot];
            float muscle = r.ThighSize * (leg.Front ? 0.78f : 1);
            f.Add(Part.Leg, upper, muscle, Vector3.Lerp(upper, lower, 0.9f), MathF.Max(lt * 1.15f, muscle * 0.62f), 0.9f, 0.045f, leg.Upper, leg.Upper);
            f.Add(Part.Leg, lower, MathF.Max(lt * 1.15f, muscle * 0.58f), wrist, lt * 0.85f, 1, 0.03f, leg.Lower, leg.Lower);
            f.Ball(Part.Leg, wrist, lt * 0.88f, 1, 0.02f, leg.Shank);
            f.Add(Part.Foot, wrist - Vector3.UnitY * fs * 0.12f, MathF.Max(0.014f, fs * 0.46f), knuckles + Vector3.UnitY * fs * 0.06f, MathF.Max(0.014f, fs * 0.34f), 1.25f, 0.02f, leg.Shank, leg.Foot);
        }
    }

    /// <summary>Only what holds head, legs and tail together: the shell hides the rest, see Features.Shell.</summary>
    private static void Turtle(Anatomy a, Field f)
    {
        var r = a.Recipe;
        int hips = a["Hips"], chest = a["Chest"], n = a.NeckBones;
        float core = r.ChestDepth * r.ShellRim * 0.36f, flat = MathF.Max(1, r.ChestWidth * 0.30f / core);
        f.Add(Part.Torso, a.HipMiddle, core, a.ChestMiddle, core, flat, 0.03f, hips, chest);
        const int joints = Anatomy.ReptileTailBones;
        f.Add(Part.Torso, a.HipMiddle, core, a.TailPoint(0), a.TailRadius(0), 1.2f, 0.03f, hips, hips);
        for (int i = 0; i <= joints; i++)
        {
            float t0 = i / (joints + 1f), t1 = (i + 1) / (joints + 1f);
            f.Add(Part.Torso, a.TailPoint(t0), a.TailRadius(t0), a.TailPoint(t1), a.TailRadius(t1), 1 + (r.TailFlat - 1) * Coat.Smooth(0, 0.35f, t0), 0.012f, Bone(t0), Bone(t1));
        }
        int Bone(float t) => t * joints < 0.3f ? hips : a[$"Tail{Math.Clamp((int)MathF.Round(t * joints + 0.5f), 1, joints)}"];

        float nt = r.NeckThickness, hs = r.HeadSize;
        f.Add(Part.Neck, a.ChestMiddle, core, a.NeckAt(0), nt * 1.08f, 1.1f, 0.03f, chest, a["Neck"]);
        const int pieces = 2;
        for (int i = 0; i < n * pieces; i++)
        {
            float t0 = i / (float)(n * pieces), t1 = (i + 1f) / (n * pieces), end = MathF.Min(nt * 0.95f, hs);
            f.Add(Part.Neck, a.NeckAt(t0), nt * 1.08f + (end - nt * 1.08f) * t0, a.NeckAt(t1), nt * 1.08f + (end - nt * 1.08f) * t1, 1.1f + (MathF.Min(r.HeadFlat, 1.4f) - 1.1f) * t1, 0.02f, Neck(t0), Neck(t1));
        }
        int Neck(float t) => t * n < 0.2f ? chest : t * n > n - 0.2f ? a["Head"] : a[a.NeckBone(Math.Clamp((int)MathF.Round(t * n - 0.5f), 0, n - 1))];
        Head(a, f);
        Legs(a, f);
    }

    /// <summary>The skull, a wedge down to the snout, and the upper jaw above the line of the mouth.</summary>
    internal static void Head(Anatomy a, Field f)
    {
        var r = a.Recipe;
        int head = a["Head"];
        float hs = r.HeadSize, wide = r.HeadFlat;
        var (hinge, lip) = a.Mouth;
        float mt = r.MuzzleThickness, tip = mt * r.MuzzleTaper, reach = hs * 0.7f + r.MuzzleLength, snout = r.SnoutWidth;
        f.Add(Part.Head, a.HeadPoint(0, 0, -hs * 0.15f), hs * 0.92f, a.HeadPoint(0, -hs * 0.02f, hs * 0.35f), hs * 0.84f, wide, 0.04f, head, head);
        f.Add(Part.Head, a.HeadPoint(0, -hs * 0.02f, hs * 0.35f), hs * 0.82f, a.HeadPoint(0, lip + mt * 0.7f, MathF.Min(reach * 0.75f, hs * (0.8f + 0.9f * (1 - r.Brow)))), mt, (wide + snout) / 2, 0.04f, head, head);
        f.Add(Part.Muzzle, a.HeadPoint(0, lip + mt * 0.62f, hs * 0.55f), mt, a.HeadPoint(0, lip + tip * 0.62f, reach - tip * MathF.Min(1, snout)), tip, snout, 0.03f, head, head);
        if (r.Nostrils > 0.05f) f.Ball(Part.Muzzle, a.HeadPoint(tip * 0.12f, lip + tip * 1.05f, reach - tip * 1.0f), tip * (0.45f + 0.35f * r.Nostrils), 1.2f, 0.02f, head);
        // The corners of the jaw.
        f.Ball(Part.Head, a.HeadPoint(hs * wide * 0.52f, -hs * (a.Snake ? 0.16f : 0.30f), -hs * 0.35f), hs * (0.38f + 0.34f * r.Cheeks), 0.9f, 0.05f, head);
        var (eye, eyeR, _) = a.EyeSpot;
        f.Ball(Part.Head, eye, eyeR, 1, 0.02f + 0.02f * (1 - r.EyesHigh), head);
        if (r.Casque > 0.01f)
        {
            // A helmet: a thin keel from the brow to a point behind the head.
            float high = hs * r.Casque;
            f.Add(Part.Head, a.HeadPoint(0, hs * 0.55f, hs * 0.30f), hs * 0.30f, a.HeadPoint(0, hs * 0.55f + high, -hs * 0.95f), hs * 0.20f, 0.62f, 0.06f, head, head);
            f.Add(Part.Head, a.HeadPoint(0, hs * 0.55f + high, -hs * 0.95f), hs * 0.20f, a.HeadPoint(0, 0, -hs * 0.75f), hs * 0.55f, 0.62f, 0.06f, head, head);
        }
        f.CutMouth(a.HeadPoint(0, lip + (a.Snake ? 0.0035f : 0), hinge), a.HeadForward, a.HeadUp, hs * 2.5f);
    }

    /// <summary>One cone from the middle of each bone to the middle of the next, a head, and a hood as flat as a leaf.</summary>
    private static void Snake(Anatomy a, Field f)
    {
        var r = a.Recipe;
        var joints = a.CoilJoints;
        int count = a.Coils.Count;
        Vector3 Middle(int k) => a.SnakePoint(a.Along((joints[k].Z + joints[k + 1].Z) / 2));
        Piece(joints[0], Middle(0), a["Head"], a.Coils[0]);
        for (int k = 0; k + 1 < count; k++) Piece(Middle(k), Middle(k + 1), a.Coils[k], a.Coils[k + 1]);
        Piece(Middle(count - 1), joints[count], a.Coils[^1], a.Coils[^1]);
        Head(a, f);
        if (r.BrowRidge > 0.02f)
        {
            // A scale like a frown over each eye.
            var (eye, size, _) = a.EyeSpot;
            var over = eye + a.HeadUp * size * 0.62f + Vector3.UnitX * size * 0.12f;
            f.Add(Part.Head, over - a.HeadForward * size * 0.9f, size * 0.50f * r.BrowRidge, over + a.HeadForward * size * 1.0f - a.HeadUp * size * 0.35f, size * 0.32f * r.BrowRidge, 1.1f, 0.012f, a["Head"], a["Head"]);
        }
        if (r.Hood <= 0.02f) return;
        // Four strands on each side, as far apart as the hood is wide there, melted into a sheet.
        const int pieces = 9, strands = 4;
        const float thick = 0.024f;
        float from = joints[Anatomy.HoodBones].Z, to = joints[0].Z;
        for (int i = 0; i < pieces; i++)
            for (int s = 1; s <= strands; s++)
            {
                Vector3 p = At(i / (float)pieces, s / (float)strands), q = At((i + 1f) / pieces, s / (float)strands);
                f.Add(Part.Neck, p, thick, q, thick, 1, 0.045f, a.Coils[1], a.Coils[1]);
            }
        Vector3 At(float t, float share)
        {
            float z = from + (to - from) * t;
            return a.SnakePoint(a.Along(z)) + Vector3.UnitY * r.NeckThickness * 0.10f + Vector3.UnitX * MathF.Max(0, a.HoodWidth(z) - thick) * share;
        }

        // The skin between two middles changes hands evenly, so it bends evenly.
        void Piece(Vector3 p, Vector3 q, int from, int to)
        {
            float u0 = a.Along(p.Z), u1 = a.Along(q.Z);
            Part part = u0 < 0.08f ? Part.Neck : Part.Torso;
            f.Add(part, p, a.SnakeRadius(u0), q, a.SnakeRadius(u1), a.SnakeFlat((u0 + u1) / 2), 0.012f, from, to);
        }
    }
}
