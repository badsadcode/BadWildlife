using System.Numerics;

namespace BadWildlife.Core;

/// <summary>A deep trunk slung between hips and shoulders, a tail as thick as the hips, a neck of any length, and a reptile's head.</summary>
internal static class DinoFlesh
{
    public static Field Build(Anatomy a)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int hips = a["Hips"], spine = a["Spine"], chest = a["Chest"], head = a["Head"];
        const int sections = 6;
        for (int i = 0; i < sections; i++)
        {
            var (p, pr, pf) = a.TrunkAt(i / (float)sections);
            var (q, qr, qf) = a.TrunkAt((i + 1f) / sections);
            f.Add(Part.Torso, p, pr, q, qr, (pf + qf) / 2, 0.05f, i < 2 ? hips : i < 4 ? spine : chest, i < 1 ? hips : i < 3 ? spine : chest);
        }
        float chestR = r.ChestDepth / 2, chestFlat = r.ChestWidth / r.ChestDepth, hipFlat = r.HipWidth / r.WaistDepth;
        var breast = a.NeckAt(0);
        f.Add(Part.Torso, a.ChestMiddle, chestR * 0.94f, Vector3.Lerp(a.ChestMiddle, breast, 0.75f) - Vector3.UnitY * chestR * 0.18f, chestR * 0.72f, chestFlat, 0.06f, chest, chest);

        const int joints = Anatomy.ReptileTailBones, pieces = 2;
        for (int i = 0; i <= joints * pieces; i++)
        {
            float t0 = i / (float)(joints * pieces + 1), t1 = (i + 1) / (float)(joints * pieces + 1);
            float flat = 1 + (r.TailFlat - 1) * Coat.Smooth(0, 0.3f, t0);
            f.Add(Part.Torso, a.TailPoint(t0), a.TailRadius(t0), a.TailPoint(t1), a.TailRadius(t1), flat + (MathF.Min(1.2f, hipFlat) - flat) * Coat.Smooth(0.25f, 0, t0), 0.012f + 0.07f * Coat.Smooth(0.2f, 0, t0), TailBone(t0), TailBone(t1));
        }
        int TailBone(float t) => t * joints < 0.3f ? hips : a[$"Tail{Math.Clamp((int)MathF.Round(t * joints + 0.5f), 1, joints)}"];

        // One cone from the middle of each neck bone to the middle of the next, so that the skin bends evenly.
        int n = a.NeckBones;
        float hs = r.HeadSize;
        int NeckBone(int k) => k < 0 ? chest : k >= n ? head : a[a.NeckBone(k)];
        float Middle(int k) => k < 0 ? 0 : k >= n ? 1 : (k + 0.5f) / n;
        for (int k = -1; k < n; k++)
        {
            const int half = 2;
            for (int j = 0; j < half; j++)
            {
                float t0 = Middle(k) + (Middle(k + 1) - Middle(k)) * j / half, t1 = Middle(k) + (Middle(k + 1) - Middle(k)) * (j + 1f) / half;
                int from = NeckBone(k), to = NeckBone(k + 1);
                float flat = Flat((t0 + t1) / 2);
                f.Add(Part.Neck, a.NeckAt(t0), a.NeckRadius(t0), a.NeckAt(t1), a.NeckRadius(t1), flat, 0.25f * a.NeckRadius(t1) + 0.05f * Coat.Smooth(0.25f, 0, t0), j == 0 ? from : to, j == 0 ? from : to);
            }
        }
        float Flat(float t) => Math.Clamp(chestFlat, 0.55f, 1.1f) * (1 - t) + Math.Clamp(r.HeadFlat, 0.6f, 1.05f) * t;
        // Ties the neck to the back of the skull.
        f.Add(Part.Neck, a.NeckAt(0.93f), MathF.Min(a.NeckRadius(0.93f), hs * 1.25f), a.HeadPoint(0, -hs * 0.05f, -hs * 0.25f), hs * 0.86f, Flat(1), 0.04f, a[a.NeckBone(n - 1)], head);

        ReptileFlesh.Head(a, f);
        if (r.HeadDome > 0.02f)
            f.Add(Part.Head, a.HeadPoint(0, hs * (0.30f + 0.42f * r.HeadDome), -hs * 0.34f), hs * (0.55f + 0.26f * r.HeadDome), a.HeadPoint(0, hs * (0.25f + 0.70f * r.HeadDome), hs * 0.12f), hs * (0.50f + 0.28f * r.HeadDome), MathF.Min(1, r.HeadFlat), 0.03f, head, head);
        if (r.Dewlap > 0.01f)
        {
            var chin = a.HeadPoint(0, a.Mouth.Height - hs * 0.45f, 0);
            var under = a.NeckAt(0.45f) - Vector3.UnitY * (a.NeckRadius(0.45f) * 0.7f + r.Dewlap * 0.5f);
            f.Add(Part.Neck, chin, hs * 0.25f, under, MathF.Max(0.03f, r.Dewlap * 0.4f), 0.35f, 0.04f, a["Jaw"], a[a.NeckBone(n / 2)]);
        }

        float lt = r.LegThickness, fs = r.FootSize;
        bool pad = r.Foot == FootKind.Pad;
        foreach (var leg in a.Legs.Where(l => l.Left))
        {
            Vector3 upper = a[leg.Upper], lower = a[leg.Lower], ankle = a[leg.Shank], knuckles = a[leg.Foot];
            float muscle = r.ThighSize * (leg.Front ? 0.72f : 1), thin = leg.Front ? lt * r.FrontStrength : lt;
            // The thigh lies flat against the hips and reaches up into them.
            f.Add(Part.Leg, upper + Vector3.UnitY * muscle * 0.15f, muscle, Vector3.Lerp(upper, lower, 0.92f), MathF.Max(thin * 1.25f, muscle * 0.46f), 0.68f, 0.05f, leg.Upper, leg.Upper);
            // The calf, thickest just below the knee.
            var calf = Vector3.Lerp(lower, ankle, 0.30f) - Vector3.UnitZ * thin * (pad ? 0 : 0.25f);
            f.Add(Part.Leg, lower, MathF.Max(thin * 1.2f, muscle * 0.40f), calf, MathF.Max(thin * 1.15f, muscle * 0.36f), 0.85f, 0.03f, leg.Lower, leg.Lower);
            f.Add(Part.Leg, calf, MathF.Max(thin * 1.15f, muscle * 0.36f), ankle, thin * 0.95f, 0.9f, 0.03f, leg.Lower, leg.Lower);
            f.Ball(Part.Leg, ankle, thin * 0.97f, 1, 0.02f, leg.Shank);
            float end = pad ? fs * 0.92f : MathF.Max(fs * 0.42f, thin * 0.85f);
            f.Add(Part.Foot, ankle, thin * 0.92f, knuckles, end, pad ? 1 : 1.05f, 0.02f, leg.Shank, leg.Foot);
        }
        if (r.Biped)
        {
            int upperBone = a["ArmUpperL"], lowerBone = a["ArmLowerL"], hand = a["HandL"];
            var (shoulder, elbow, wrist, tip) = a.Arm;
            float at = r.ArmThickness;
            f.Add(Part.Leg, shoulder + Vector3.UnitY * at * 0.3f, at * 1.5f, elbow, at * 0.95f, 0.8f, 0.03f, upperBone, upperBone);
            f.Add(Part.Leg, elbow, at * 0.98f, wrist, at * 0.62f, 0.9f, 0.015f, lowerBone, lowerBone);
            f.Add(Part.Foot, wrist, at * 0.62f, Vector3.Lerp(wrist, tip, 0.42f), at * 0.58f, 1.1f, 0.01f, hand, hand);
        }
        return f;
    }
}
