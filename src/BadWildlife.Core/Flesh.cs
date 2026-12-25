using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Hangs muscles and fur on the skeleton. This is where an animal gets its silhouette.</summary>
public static class Flesh
{
    public static Field Build(Anatomy a)
    {
        if (a.Bird) return BirdFlesh.Build(a);
        if (a.Reptile) return ReptileFlesh.Build(a);
        if (a.Spider) return SpiderFlesh.Build(a);
        if (a.Swimmer) return FishFlesh.Build(a);
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int hips = a["Hips"], spine = a["Spine"], chest = a["Chest"], neck = a["Neck"], neck2 = a["Neck2"], head = a["Head"];
        float chestR = r.ChestDepth / 2, waistR = r.WaistDepth / 2, chestFlat = r.ChestWidth / r.ChestDepth, hipFlat = r.HipWidth / r.WaistDepth;
        float length = r.BodyLength;

        // Torso, back to front.
        var pelvis = new Vector3(0, r.HipHeight - waistR, a.HipZ - 0.01f);
        var waist = new Vector3(0, (1 + r.HipHeight) / 2 - waistR + r.Arch, a.HipZ + length * 0.36f);
        var ribs = new Vector3(0, 1 - chestR + r.Arch * 0.4f, a.HipZ + length * 0.72f);
        var breast = new Vector3(0, 1 - chestR * 1.12f, a.ShoulderZ + 0.03f);
        f.Add(Part.Torso, pelvis, waistR * 0.94f, waist, waistR, hipFlat, 0.08f, hips, spine);
        f.Add(Part.Torso, waist, waistR * 0.98f, ribs, chestR, (hipFlat + chestFlat) / 2, 0.10f, spine, chest);
        f.Add(Part.Torso, ribs, chestR, breast, chestR * 0.80f, chestFlat, 0.10f, chest, chest);
        // Withers, or a bear's hump.
        float hump = chestR * 0.62f;
        f.Add(Part.Torso, new(0, 1.005f + r.Hump - hump, a.ShoulderZ - 0.06f), hump, new(0, 0.99f + r.Hump * 0.3f - hump, a.ShoulderZ - length * 0.42f), hump * 0.8f, 0.5f, 0.10f, chest, spine);

        if (r.CamelHump > 0.01f)
        {
            float round = MathF.Min(0.17f, length * 0.19f) * (r.CamelHumps == 2 ? 0.75f : 1);
            for (int i = 0; i < r.CamelHumps; i++)
            {
                float at = r.CamelHumps == 1 ? 0.52f : 0.30f + 0.45f * i;
                float back = r.HipHeight + (1 - r.HipHeight) * at + r.Arch;
                var bottom = new Vector3(0, back - round * 0.8f, a.HipZ + length * at);
                f.Add(Part.Torso, bottom, round * 1.15f, bottom with { Y = back + r.CamelHump - round * 0.72f }, round * 0.72f, 0.62f, 0.09f, spine, spine);
            }
        }

        if (r.Udder > 0.02f)
        {
            // Hangs between the thighs, a little ahead of them.
            float bag = 0.135f * MathF.Pow(r.Udder, 0.7f);
            float under = r.HipHeight - r.WaistDepth;
            f.Add(Part.Udder, new(bag * 0.40f, under - bag * 0.15f, a.HipZ + 0.04f), bag, new(bag * 0.35f, under + bag * 0.25f, a.HipZ + 0.04f + bag * 1.3f), bag * 0.75f, 0.9f, 0.05f, hips, hips);
        }

        // Neck.
        float nt = r.NeckThickness;
        Vector3 neckBase = a[neck], headJoint = a[head];
        var along = Vector3.Normalize(headJoint - neckBase);
        var below = new Vector3(0, -along.Z, along.Y);
        f.Add(Part.Neck, neckBase - along * nt * 0.5f + below * nt * 0.30f, MathF.Max(nt * 1.45f, chestR * 0.55f), a[neck2], nt * 1.02f, 0.72f, 0.09f, neck, neck2);
        f.Add(Part.Neck, a[neck2], nt * 1.02f, headJoint - below * r.HeadSize * 0.05f, MathF.Min(nt * 0.86f, r.HeadSize * 1.02f), 0.78f, 0.05f, neck2, head);
        if (r.Ruff > 0)
        {
            float fluff = nt * (0.95f + 0.45f * r.Ruff);
            f.Add(Part.Neck, a[neck] + below * nt * (0.55f + 0.35f * r.Ruff), fluff, Vector3.Lerp(a[neck2], headJoint, 0.45f) + below * nt * 0.25f * r.Ruff, fluff * 0.86f, 0.86f, 0.06f, neck, neck2);
        }
        if (r.Mane > 0)
        {
            float rm = 0.03f + r.Mane * 0.6f;
            var top = new Vector3(0, 1 + r.Hump * 0.8f + r.Mane - rm, a.ShoulderZ - 0.14f);
            f.Add(Part.Torso, new(0, r.HipHeight * 0.4f + 0.6f + r.Arch + r.Mane * 0.3f - rm, a.HipZ + length * 0.25f), rm * 0.7f, top, rm, 0.55f, 0.08f, spine, chest);
            f.Add(Part.Neck, top, rm, a.Skull + a.HeadUp * (r.HeadSize * 0.8f + r.Mane * 0.4f - rm) - a.HeadForward * r.HeadSize * 0.5f, rm * 0.7f, 0.55f, 0.08f, chest, head);
        }

        var first = Vector3.Normalize(a[neck2] - neckBase);
        var second = Vector3.Normalize(headJoint - a[neck2]);
        f.Bends =
        [
            new(chest, neck, neckBase, Vector3.Normalize(first + Vector3.UnitZ * 0.6f), MathF.Max(nt * 1.3f, chestR * 0.6f)),
            new(neck, neck2, a[neck2], Vector3.Normalize(first + second), r.NeckLength * 0.38f),
            new(neck2, head, headJoint, second, r.HeadSize * 0.8f),
        ];

        // Head.
        Vector3 skull = a.Skull, nose = a.Nose, forward = a.HeadForward, up = a.HeadUp;
        float hs = r.HeadSize, mt = r.MuzzleThickness, tip = mt * r.MuzzleTaper;
        f.Ball(Part.Head, skull, hs, 0.88f, 0.05f, head);
        if (r.CatFace > 0.01f)
        {
            // Pads and chin grow out of a muzzle that shrinks to the bridge of the nose.
            float cat = r.CatFace, thin = 1 - 0.38f * cat;
            var (pad, padSize) = a.WhiskerPad;
            f.Add(Part.Head, skull + forward * hs * 0.1f, hs * (0.92f - 0.34f * r.Brow), nose - forward * tip * 0.75f + up * tip * 0.30f * cat, tip * 0.95f * thin, 0.85f, 0.03f, head, head);
            f.Add(Part.Muzzle, skull + forward * hs * 0.40f - up * hs * 0.30f + new Vector3(hs * 0.28f, 0, 0), mt * 0.95f, pad, padSize, 0.95f, 0.022f, head, head);
            f.Add(Part.Muzzle, skull - up * hs * 0.52f, hs * 0.42f, nose - up * tip * 1.05f - forward * tip * 1.25f, tip * 0.60f, 1, 0.02f, head, head);
        }
        else if (r.Trunked)
        {
            // The face runs straight into the trunk; the lower lip is a small wedge behind it.
            var root = a.TrunkPoint(0);
            f.Add(Part.Head, skull + forward * hs * 0.1f, hs * 0.86f, root, r.TrunkThickness * 1.06f, 0.88f, 0.05f, head, head);
            f.Add(Part.Head, skull - up * hs * 0.55f - forward * hs * 0.05f, hs * 0.44f, root - up * (r.TrunkThickness * 1.35f) - forward * hs * 0.30f, hs * 0.13f, 0.8f, 0.03f, head, head);
            // One cone from the middle of each bone to the middle of the next, so that the skin bends evenly at every joint.
            const int joints = Anatomy.TrunkBones;
            for (int i = 0; i <= joints; i++)
            {
                float t0 = MathF.Max(0, (i - 0.5f) / joints), t1 = MathF.Min(1, (i + 0.5f) / joints);
                f.Add(Part.Trunk, a.TrunkPoint(t0), a.TrunkRadius(t0), a.TrunkPoint(t1), a.TrunkRadius(t1), 1, 0.012f, i == 0 ? head : a[$"Trunk{i}"], a[$"Trunk{Math.Min(i + 1, joints)}"]);
            }
        }
        else
        {
            f.Add(Part.Head, skull + forward * hs * 0.1f, hs * (0.92f - 0.34f * r.Brow), nose - forward * tip * 0.6f, tip * 0.95f, 0.78f, 0.03f, head, head);
            f.Add(Part.Muzzle, skull + forward * hs * 0.55f - up * hs * 0.22f, mt * 1.12f, nose - forward * tip * 0.5f, tip, 0.88f, 0.03f, head, head);
            f.Add(Part.Muzzle, skull - up * hs * 0.52f, hs * 0.42f, nose - up * tip * 0.62f - forward * tip * 1.1f, tip * 0.62f, 0.8f, 0.025f, head, head);
        }
        f.Ball(Part.Head, skull + new Vector3(hs * 0.46f, 0, 0) - up * hs * 0.34f - forward * hs * 0.12f, hs * (0.42f + 0.32f * r.Cheeks), 0.8f, 0.04f, head);
        if (r.HeadDome > 0.02f) f.Ball(Part.Head, skull + up * hs * (0.25f + 0.60f * r.HeadDome) - forward * hs * 0.22f, hs * 0.74f, 0.9f, 0.06f, head);
        // Brow bone, so the eye sits under something.
        f.Add(Part.Head, skull + new Vector3(hs * 0.42f, 0, 0) + up * hs * 0.38f + forward * hs * 0.42f, hs * 0.3f, skull + new Vector3(hs * 0.3f, 0, 0) + up * hs * 0.4f, hs * 0.36f, 1, 0.03f, head, head);

        if (r.WoolCap > 0.02f)
            f.Add(Part.Wool, skull + up * hs * 0.80f + forward * hs * 0.25f, hs * (0.35f + 0.35f * r.WoolCap), skull + up * hs * 0.35f - forward * hs * 0.6f, hs * (0.55f + 0.3f * r.WoolCap), 0.85f, 0.03f, head, head);

        // Legs: left side only, the mesh is mirrored.
        float lt = r.LegThickness;
        foreach (var leg in a.Legs.Where(l => l.Left))
        {
            Vector3 upper = a[leg.Upper], lower = a[leg.Lower], shank = a[leg.Shank], foot = a[leg.Foot];
            if (leg.Front)
            {
                int blade = a["ShoulderL"];
                float muscle = MathF.Max(lt * 2.0f, r.ChestDepth * 0.20f) * (1 + 0.6f * r.Shoulders);
                f.Add(Part.Torso, a[blade], muscle * 0.8f, upper, muscle, 0.55f, 0.06f, blade, leg.Upper);
                f.Add(Part.Leg, upper, muscle * 0.92f, lower, lt * (1.55f + 0.5f * r.Shoulders), 0.72f, 0.05f, leg.Upper, leg.Lower);
                f.Add(Part.Leg, lower, lt * 1.42f, shank, lt * 0.78f, 0.85f, 0.035f, leg.Lower, leg.Lower);
            }
            else
            {
                float thigh = r.ThighSize;
                f.Add(Part.Leg, upper - new Vector3(0, thigh * 0.18f, thigh * 0.12f), thigh * 1.02f, Vector3.Lerp(upper, lower, 0.88f), MathF.Max(thigh * 0.62f, lt * 1.5f), 0.55f, 0.06f, leg.Upper, leg.Upper);
                f.Add(Part.Leg, lower, MathF.Max(thigh * 0.52f, lt * 1.4f), shank, lt * 0.82f, 0.75f, 0.04f, leg.Lower, leg.Lower);
            }
            // Wrist and heel are bony knobs; the cannon bone between them and the foot is thin.
            f.Ball(Part.Leg, shank, lt * (leg.Front ? 0.86f : 0.90f), 0.9f, 0.04f, leg.Shank);
            f.Add(Part.Leg, shank, lt * 0.74f, foot, lt * 0.68f, 0.9f, 0.025f, leg.Shank, leg.Shank);
            float fs = r.FootSize;
            if (a.Bat) f.Add(Part.Foot, shank, lt * 0.8f, foot, MathF.Max(0.02f, fs * 0.30f), 1.4f, 0.02f, leg.Shank, leg.Foot);
            else if (r.Foot == FootKind.Hoof)
            {
                f.Ball(Part.Leg, foot - Vector3.UnitZ * lt * 0.1f, lt * 0.80f, 0.95f, 0.015f, leg.Foot);
                f.Add(Part.Foot, foot, lt * 0.66f, Vector3.Lerp(foot, leg.Toe, 0.55f), fs * 0.62f, 0.95f, 0.012f, leg.Foot, leg.Foot);
            }
            else if (r.Foot == FootKind.Pad) f.Add(Part.Foot, foot + Vector3.UnitY * fs * 0.6f, lt * 0.80f, foot - new Vector3(0, fs * 0.16f, -fs * 0.06f), fs * 0.82f, 1, 0.03f, leg.Foot, leg.Foot);
            else
            {
                // Only the palm; toes are separate shapes in front of it.
                var heel = new Vector3(foot.X, fs * 0.5f, foot.Z - fs * 0.12f);
                f.Add(Part.Foot, heel, fs * 0.5f, new(foot.X, fs * 0.42f, foot.Z + fs * 0.42f), fs * 0.42f, 1.55f, 0.03f, leg.Foot, leg.Foot);
            }
        }
        if (a.Arms is { } wing)
        {
            // The shoulder and the furry root of the upper arm.
            int arm = a["WingL"];
            f.Add(Part.Torso, wing.At[0] - Vector3.UnitX * r.ChestWidth * 0.16f, r.ChestDepth * 0.27f, Vector3.Lerp(wing.At[0], wing.At[1], 0.42f), 0.085f, 1, 0.08f, chest, arm);
        }
        if (ManeShape.Wanted(r)) ManeShape.Sculpt(a, f);
        if (r.Wool > 0.004f)
        {
            // A thin edge at the head and none below the elbows and knees.
            var upper = a.Legs.Select(l => l.Upper).ToHashSet();
            f.Fleece(r.Wool, r.WoolLumps, (part, from, to) => part switch
            {
                Part.Torso => (1, 1),
                Part.Neck => (1, to == head ? 0.35f : 1),
                Part.Leg when upper.Contains(from) => (0.9f, 0.45f),
                _ => (0, 0),
            });
        }
        return f;
    }
}
