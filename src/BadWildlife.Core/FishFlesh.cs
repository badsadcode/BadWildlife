using System.Numerics;

namespace BadWildlife.Core;

/// <summary>One smooth body from nose to tail, and what bulges out of its front: a beak, a forehead, a hammer or a seal's head.</summary>
internal static class FishFlesh
{
    /// <param name="closed">Leaves the mouth uncut. The lower jaw is then measured against this shape, so that it fits exactly.</param>
    public static Field Build(Anatomy a, bool closed = false)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int head = a["Head"];
        const int pieces = 40;
        float first = a.Seal ? a.HeadU : 0, last = a.Ray ? r.TailFrom : 1;
        // Short pieces in front, where the outline bends most.
        float U(int i) => first + (last - first) * MathF.Pow(i / (float)pieces, 1.35f);
        for (int i = 0; i < pieces; i++)
        {
            float u = U(i), v = U(i + 1);
            f.Add(Part.Torso, a.SwimPoint(u), a.SwimRadius(u), a.SwimPoint(v), a.SwimRadius(v), (a.SwimFlat(u) + a.SwimFlat(v)) / 2, 0.0004f, head, head); // hardly any blending, which would swell every joint
        }
        f.Spine = [.. a.Chain.Select(c => (c.Bone, Anatomy.SwimZ(c.At)))];

        if (a.Seal) SealHead(a, f);
        else
        {
            var nose = a.SwimPoint(0);
            float hu = a.HeadU;
            if (r.Melon > 0.02f)
            {
                float size = a.SwimRadius(hu * 0.5f) * (0.55f + 0.35f * r.Melon);
                f.Ball(Part.Torso, a.SwimPoint(hu * 0.40f) + new Vector3(0, a.SwimRadius(hu * 0.40f) * 0.62f * r.Melon, size * 0.45f * r.Melon), size, 0.95f, 0.08f, head);
            }
            if (r.MuzzleLength > 0.01f)
            {
                float thick = r.MuzzleThickness;
                float back = MathF.Min(0.30f, r.MuzzleLength + 0.1f);
                f.Add(Part.Torso, new(0, a.Gape.Lip + thick * 0.1f, 1 - back), thick * 1.5f, new(0, a.Gape.Lip + thick * 0.1f, 1 + r.MuzzleLength - thick * 0.6f), thick * 0.6f, 1.15f, 0.05f, head, head);
            }
            if (r.Hammer > 0.02f)
            {
                // Three strands side by side, melted into a bar.
                float thick = MathF.Min(0.052f, r.ChestDepth * 0.13f);
                for (int i = -1; i <= 1; i++)
                {
                    var along = Vector3.UnitZ * i * thick * 1.15f;
                    f.Add(Part.Torso, a.SwimPoint(0.05f) with { X = 0 } + along, thick * 1.2f, a.HammerTip - Vector3.UnitX * thick * 0.7f + along, thick * (i == 0 ? 0.95f : 0.8f), 1, 0.04f, head, head);
                }
            }
        }
        if (!closed && a.Jawed) f.CutMouth(new(0, a.Gape.Lip, a.Gape.Hinge), Vector3.UnitZ, Vector3.UnitY, 3);
        return f;
    }

    private static void SealHead(Anatomy a, Field f)
    {
        var r = a.Recipe;
        int head = a["Head"];
        float hs = r.HeadSize, mt = r.MuzzleThickness;
        var skull = a.Skull;
        f.Add(Part.Head, a.SwimPoint(a.HeadU), r.NeckThickness * 0.96f, skull - Vector3.UnitZ * hs * 0.1f, hs, 0.98f, 0.06f, head, head);
        f.Add(Part.Head, skull, hs * 0.98f, new(0, a.Nose.Y + mt * 0.10f, MathF.Min(skull.Z + hs * 0.9f, 1 - mt)), mt * 1.05f, 0.95f, 0.05f, head, head);
        f.Add(Part.Muzzle, skull + new Vector3(0, a.Nose.Y - skull.Y, hs * 0.5f), mt, new(0, a.Nose.Y - mt * 0.05f, 1 - mt * 0.85f), mt * 0.85f, 1, 0.04f, head, head);
        // The pads the whiskers grow from.
        f.Ball(Part.Muzzle, WhiskerPad(a), mt * (0.62f + 0.30f * r.Whiskers), 1.05f, 0.025f, head);
        if (r.NoseBag > 0.02f)
        {
            // An elephant seal's trunk of a nose hangs over its mouth.
            float bag = hs * (0.45f + 0.35f * r.NoseBag);
            var tip = new Vector3(0, a.Nose.Y - mt * 0.25f, 1 + bag * 0.30f * r.NoseBag);
            f.Add(Part.Muzzle, skull + new Vector3(0, hs * 0.35f, hs * 0.75f), bag * 0.8f, tip + Vector3.UnitY * bag * 0.35f, bag * 0.85f, 0.85f, 0.05f, head, head);
            f.Add(Part.Muzzle, tip + Vector3.UnitY * bag * 0.35f, bag * 0.8f, tip - Vector3.UnitY * bag * 0.25f * r.NoseBag, bag * 0.62f, 0.95f, 0.03f, head, head);
        }
    }

    public static Vector3 WhiskerPad(Anatomy a)
    {
        float mt = a.Recipe.MuzzleThickness;
        return new(mt * 0.52f, a.Nose.Y - mt * 0.18f, 1 - mt * 0.95f);
    }
}
