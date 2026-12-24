using System.Numerics;

namespace BadWildlife.Core;

/// <summary>A bird's body: an egg with a neck and two drumsticks. Everything thinner is added by <see cref="BirdFeatures"/>.</summary>
internal static class BirdFlesh
{
    public static Field Build(Anatomy a)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int hips = a["Hips"], neck = a["Neck"], neck2 = a["Neck2"], head = a["Head"], tail = a["Tail1"];
        var (center, ahead, above) = a.Trunk;
        float depth = r.ChestDepth, length = r.BodyLength, flat = r.ChestWidth / depth;

        var rump = center - ahead * length * 0.30f + above * depth * 0.06f;
        var breast = center + ahead * length * 0.25f - above * depth * 0.05f;
        f.Add(Part.Torso, rump, depth * 0.33f, center, depth * 0.49f, flat, 0.08f, hips, hips);
        f.Add(Part.Torso, center, depth * 0.49f, breast, depth * 0.42f, flat, 0.10f, hips, hips);
        f.Add(Part.Torso, rump, depth * 0.28f, a.TailRoot, depth * 0.13f, MathF.Min(1, flat), 0.08f, hips, tail);

        float nt = r.NeckThickness, hs = r.HeadSize;
        Vector3 start = a[neck], middle = a[neck2], end = a[head];
        Vector3 first = Vector3.Normalize(middle - start), second = Vector3.Normalize(end - middle);
        f.Add(Part.Neck, start - first * nt * 0.8f, MathF.Max(nt * 1.7f, depth * 0.27f), middle, nt * 1.05f, 0.9f, 0.10f, neck, neck2);
        f.Add(Part.Neck, middle, nt * 1.05f, end, MathF.Min(nt * 0.95f, hs * 0.95f), 0.9f, 0.05f, neck2, head);
        f.Bends =
        [
            new(hips, neck, start, Vector3.Normalize(first + ahead * 0.4f), MathF.Max(nt * 1.3f, depth * 0.22f)),
            new(neck, neck2, middle, Vector3.Normalize(first + second), r.NeckLength * 0.36f),
            new(neck2, head, end, second, hs * 0.7f),
        ];
        f.Ball(Part.Head, a.Skull, hs, 0.86f, 0.04f, head);
        f.Add(Part.Head, a.Skull + a.HeadForward * hs * 0.25f, hs * 0.80f, a.Skull + a.HeadForward * hs * (0.80f - 0.45f * MathF.Min(1, r.FaceDisc)) - a.HeadUp * hs * 0.12f, MathF.Max(hs * 0.42f, r.MuzzleThickness * 0.95f), 0.86f, 0.03f, head, head);

        var leg = a.Legs.First(l => l.Left);
        float thigh = r.ThighSize;
        Vector3 upper = a[leg.Upper], knee = a[leg.Lower], ankle = a[leg.Shank];
        f.Add(Part.Leg, upper, thigh, knee, thigh * 0.95f, 0.75f, 0.06f, leg.Upper, leg.Lower);
        f.Add(Part.Leg, knee, thigh * 0.85f, Vector3.Lerp(knee, ankle, 0.82f), MathF.Max(0.026f, r.LegThickness * 1.15f), 0.85f, 0.05f, leg.Lower, leg.Lower);
        return f;
    }
}
