using System.Numerics;

namespace BadWildlife.Core;

/// <summary>A pear with a wide head at its thin end, and two pairs of legs.</summary>
internal static class FrogFlesh
{
    public static Field Build(Anatomy a)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int hips = a["Hips"], spine = a["Spine"], chest = a["Chest"], neck = a["Neck"], neck2 = a["Neck2"], head = a["Head"];
        float chestR = r.ChestDepth / 2, hipR = r.WaistDepth / 2, chestFlat = r.ChestWidth / r.ChestDepth, hipFlat = r.HipWidth / r.WaistDepth;
        Vector3 back = a.HipMiddle, front = a.ChestMiddle;

        // The belly sags: widest and deepest just ahead of the middle.
        const int sections = 5;
        (Vector3 At, float Radius, float Flat) Section(float u)
        {
            float swell = MathF.Sin(MathF.PI * MathF.Pow(u, 0.85f)), radius = hipR * 0.92f + (chestR * 0.90f - hipR * 0.92f) * u + MathF.Max(chestR, hipR) * 0.22f * swell;
            var at = Vector3.Lerp(back, front, u) + Vector3.UnitY * (r.Arch - 0.10f * chestR) * swell;
            at.Y = MathF.Max(at.Y, r.BellyClear + radius);
            return (at, radius, hipFlat + (chestFlat - hipFlat) * u + 0.10f * swell);
        }
        for (int i = 0; i < sections; i++)
        {
            var (p, pr, pf) = Section(i / (float)sections);
            var (q, qr, qf) = Section((i + 1f) / sections);
            f.Add(Part.Torso, p, pr, q, qr, (pf + qf) / 2, 0.07f, i < 1 ? hips : i < 3 ? spine : chest, i < 1 ? hips : i < 2 ? spine : chest);
        }
        // The rump runs out into a blunt point, or into what is left of the tadpole's tail.
        const int joints = Anatomy.FrogTailBones, pieces = 3;
        for (int i = 0; i < joints * pieces; i++)
        {
            float t0 = i / (float)(joints * pieces), t1 = (i + 1f) / (joints * pieces);
            f.Add(Part.Torso, a.TailPoint(t0), a.TailRadius(t0), a.TailPoint(t1), a.TailRadius(t1), 1 + (r.TailFlat - 1) * Coat.Smooth(0, 0.3f, t0), 0.10f * (1 - t0) + 0.01f, Tail(t0), Tail(t1));
        }
        int Tail(float t) => t < 0.12f ? hips : a[t < 0.55f ? "Tail1" : "Tail2"];

        float nt = r.NeckThickness, hs = r.HeadSize, wide = r.HeadFlat;
        Vector3 neckBase = a[neck], middle = a[neck2], joint = a[head];
        f.Add(Part.Neck, neckBase - Vector3.UnitZ * nt * 0.5f, chestR * 0.90f, joint, MathF.Min(chestR * 0.90f, hs * 0.96f), (chestFlat + wide) / 2, 0.10f, neck, head);
        Vector3 first = Vector3.Normalize(middle - neckBase), second = Vector3.Normalize(joint - middle);
        f.Bends =
        [
            new(chest, neck, neckBase, Vector3.Normalize(first + Vector3.UnitZ * 0.6f), nt * 0.7f),
            new(neck, neck2, middle, Vector3.Normalize(first + second), nt * 0.6f),
            new(neck2, head, joint, second, hs * 0.6f),
        ];
        ReptileFlesh.Head(a, f);
        if (r.Warts > 0.05f)
        {
            // The poison glands behind a toad's eyes.
            var gland = f.Surface(a.HeadPoint(0, 0, -hs * 0.55f), Vector3.Normalize(Vector3.UnitX * 0.75f + a.HeadUp));
            f.Add(Part.Head, gland + a.HeadForward * hs * 0.10f, hs * 0.20f * r.Warts, gland - Vector3.UnitZ * hs * 0.65f - Vector3.UnitY * hs * 0.12f, hs * 0.16f * r.Warts, 1.1f, 0.03f, head, chest);
        }

        float lt = r.LegThickness, fs = r.FootSize;
        foreach (var leg in a.Legs.Where(l => l.Left))
        {
            Vector3 upper = a[leg.Upper], lower = a[leg.Lower], heel = a[leg.Shank], knuckles = a[leg.Foot];
            float muscle = leg.Front ? r.ThighSize * 0.62f : r.ThighSize;
            f.Add(Part.Leg, upper, muscle, Vector3.Lerp(upper, lower, 0.92f), MathF.Max(lt * 1.05f, muscle * 0.55f), 0.95f, leg.Front ? 0.06f : 0.035f, leg.Upper, leg.Upper);
            // The calf is thickest near the knee.
            var calf = Vector3.Lerp(lower, heel, 0.30f);
            f.Add(Part.Leg, lower, MathF.Max(lt, muscle * 0.50f), calf, MathF.Max(lt * 1.1f, muscle * 0.58f), 1, 0.02f, leg.Lower, leg.Lower);
            f.Add(Part.Leg, calf, MathF.Max(lt * 1.1f, muscle * 0.58f), heel, lt * 0.72f, 1, 0.02f, leg.Lower, leg.Lower);
            f.Ball(Part.Leg, heel, lt * 0.74f, 1, 0.02f, leg.Shank);
            f.Add(Part.Foot, heel, lt * 0.70f, knuckles + Vector3.UnitY * fs * 0.05f, MathF.Max(0.02f, fs * 0.30f), 1.2f, 0.02f, leg.Shank, leg.Foot);
        }
        return f;
    }
}
