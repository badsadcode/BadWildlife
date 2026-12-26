using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// A dinosaur has a reptile's head, jaws, scales and tail, but stands on straight legs under its body: two or four of them.
/// Lengths are shares of the height of its hips. The back slopes by <see cref="AnimalRecipe.Posture"/>, and long necks get more joints.
/// </summary>
public sealed partial class Anatomy
{
    public bool Dino => Recipe.Body == BodyKind.Dinosaur;

    /// <summary>Joints between chest and head: a bull neck needs two, a brachiosaur six.</summary>
    public int NeckBones => Turtle ? Recipe.NeckLength < 0.42f ? 2 : 4 : !Dino || Recipe.NeckLength < 0.72f ? 2 : Recipe.NeckLength < 1.15f ? 4 : 6;
    public string NeckBone(int i) => i == 0 ? "Neck" : $"Neck{i + 1}";

    /// <summary>The bones of one arm of an animal that walks on two legs: ArmUpper, ArmLower, Hand. Those of a four-legged one are legs.</summary>
    public (Vector3 Shoulder, Vector3 Elbow, Vector3 Wrist, Vector3 Tip) Arm
    {
        get
        {
            var r = Recipe;
            float length = r.ArmLength;
            var shoulder = ChestMiddle + new Vector3(r.ChestWidth * 0.36f, -r.ChestDepth * 0.22f, r.ChestDepth * 0.10f);
            var elbow = shoulder + Vector3.Normalize(new Vector3(0.28f, -0.80f, -0.42f)) * length * 0.42f;
            var wrist = elbow + Vector3.Normalize(new Vector3(-0.04f, -0.42f, 0.90f)) * length * 0.36f;
            return (shoulder, elbow, wrist, wrist + Vector3.Normalize(new Vector3(-0.10f, -0.62f, 0.75f)) * length * 0.22f);
        }
    }

    private const int NeckSteps = 48;
    private Vector3[] _neck = [];

    private void PlaceDino(AnimalRecipe r)
    {
        // Something on two legs has its feet under its hips; with four the middle is between them.
        float slope = Radians(r.Posture), run = r.BodyLength * MathF.Cos(slope);
        HipZ = r.Biped ? 0 : -run / 2;
        ShoulderZ = HipZ + run;
        HipMiddle = new(0, 1 - r.WaistDepth / 2, HipZ);
        ChestMiddle = new(0, HipMiddle.Y + r.BodyLength * MathF.Sin(slope), ShoulderZ);
        _neck = new Vector3[NeckSteps + 1];
        var ahead = new Vector3(0, MathF.Sin(slope), MathF.Cos(slope));
        _neck[0] = ChestMiddle + ahead * r.ChestDepth * 0.26f + new Vector3(0, ahead.Z, -ahead.Y) * r.ChestDepth * 0.12f;
        for (int i = 0; i < NeckSteps; i++)
        {
            float t = (i + 0.5f) / NeckSteps;
            // Leaves the body flat, climbs in the middle and levels out behind the head: the S of a bird's neck.
            float angle = Radians(r.NeckAngle + r.NeckBow * (MathF.Sin(MathF.PI * t) - 0.6f));
            _neck[i + 1] = _neck[i] + new Vector3(0, MathF.Sin(angle), MathF.Cos(angle)) * r.NeckLength / NeckSteps;
        }
    }

    /// <summary>A point along the middle of the neck, from the chest at 0 to the head's joint at 1.</summary>
    internal Vector3 NeckAt(float t)
    {
        if (Turtle) return TurtleNeck(t);
        float at = Math.Clamp(t, 0, 1) * NeckSteps;
        int low = Math.Min((int)at, NeckSteps - 1);
        return Vector3.Lerp(_neck[low], _neck[low + 1], at - low);
    }

    /// <summary>Half the height of the neck: as thick as the chest allows at its root.</summary>
    internal float NeckRadius(float t)
    {
        float root = MathF.Max(Recipe.NeckThickness, Recipe.ChestDepth * (Recipe.Biped ? 0.36f : 0.33f));
        return Recipe.NeckThickness + (root - Recipe.NeckThickness) * MathF.Pow(1 - Math.Clamp(t, 0, 1), 1.9f);
    }

    /// <summary>The middle of the trunk between hips (0) and shoulders (1), with half its height and its width as a share of that.</summary>
    internal (Vector3 At, float Radius, float Flat) TrunkAt(float u)
    {
        var r = Recipe;
        float chest = r.ChestDepth / 2, hip = r.WaistDepth / 2, swell = MathF.Sin(MathF.PI * u);
        float radius = hip + (chest - hip) * u + MathF.Max(chest, hip) * 0.55f * r.Barrel * swell;
        var at = Vector3.Lerp(HipMiddle, ChestMiddle, u) + Vector3.UnitY * r.Arch * swell;
        at.Y = MathF.Max(at.Y - MathF.Max(chest, hip) * 0.40f * r.Barrel * swell, radius + 0.06f); // a belly hangs down rather than up
        float flat = r.HipWidth / r.WaistDepth + (r.ChestWidth / r.ChestDepth - r.HipWidth / r.WaistDepth) * u;
        return (at, radius, flat * (1 + 0.10f * r.Barrel * swell));
    }

    private void DinoLimbs(AnimalRecipe r, int hips, int chest, Func<string, int, Vector3, int> bone, Action<string, int, int, Vector3, Vector3, Vector3, Vector3, Vector3> add)
    {
        bool pad = r.Foot == FootKind.Pad;
        float ball = r.FootSize * (pad ? 0.95f : 0.42f);
        foreach (int side in new[] { 1, -1 })
        {
            if (r.Biped)
            {
                var (shoulder, elbow, wrist, _) = Arm;
                int upper = bone(Side("ArmUpper", side), chest, Flip(shoulder, side));
                bone(Side("Hand", side), bone(Side("ArmLower", side), upper, Flip(elbow, side)), Flip(wrist, side));
            }
            else
            {
                float x = r.ChestWidth * 0.33f, height = ChestMiddle.Y - r.ChestDepth * 0.14f;
                var shoulder = new Vector3(x, height, ShoulderZ + r.ChestDepth * 0.04f);
                var foot = new Vector3(x + r.FrontSplay * height * 0.25f, ball, shoulder.Z + 0.02f);
                var wrist = new Vector3(foot.X, MathF.Max(ball + 0.02f, r.WristHeight * height), foot.Z - 0.03f);
                var elbow = Bend(shoulder, wrist, 0.50f, r.ElbowBend, -1) + Vector3.UnitX * r.FrontSplay * height * 0.22f;
                add("Front", side, chest, shoulder, elbow, wrist, foot, new Vector3(0, -ball, 0));
            }
            {
                float x = r.HipWidth * 0.33f;
                var hip = HipMiddle + new Vector3(x, -r.WaistDepth * 0.06f, 0);
                var foot = new Vector3(x, ball, HipZ + r.HindSet + r.HockBack * 0.55f);
                var ankle = new Vector3(x, MathF.Max(ball + 0.02f, r.HockHeight), foot.Z - MathF.Max(0.01f, r.HockBack));
                add("Hind", side, hips, hip, Bend(hip, ankle, 0.48f, r.KneeBend, 1), ankle, foot, new Vector3(0, -ball, 0));
            }
        }
    }
}
