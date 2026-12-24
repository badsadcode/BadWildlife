using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// A frog has a lizard's head and a body all its own: a short trunk that slopes down to the hips, no neck, and hind legs
/// folded up beside it like two springs. It is measured by the distance from hips to shoulders.
/// </summary>
public sealed partial class Anatomy
{
    public bool Frog => Recipe.Body == BodyKind.Frog;
    /// <summary>Carry a young frog's tail; a grown one has them in its rump.</summary>
    public const int FrogTailBones = 2;

    /// <summary>Where a frog's vocal sac is hidden, how big it is, and where it goes when the frog croaks.</summary>
    public (Vector3 At, float Radius, Vector3 Out) Sac
    {
        get
        {
            float hs = Recipe.HeadSize, size = hs * (0.35f + 0.65f * Recipe.VocalSac);
            var throat = HeadPoint(0, Mouth.Height - hs * 0.30f, -hs * 0.15f);
            var hidden = Vector3.Lerp(ChestMiddle, HipMiddle, 0.18f);
            size = MathF.Min(size, MathF.Min(Recipe.ChestDepth * 0.42f, Recipe.ChestWidth * 0.40f)); // it has to fit in there
            var full = throat - HeadUp * size * 0.55f + HeadForward * size * 0.45f;
            full.Y = MathF.Max(full.Y, size + 0.02f);
            return (hidden, size, full - hidden);
        }
    }

    private void PlaceFrog(AnimalRecipe r)
    {
        HipMiddle = new(0, r.BellyClear + r.WaistDepth / 2, HipZ);
        ChestMiddle = new(0, r.BellyClear + r.ChestDepth / 2 + MathF.Tan(Radians(r.SitUp)) * r.BodyLength, ShoulderZ);
    }

    /// <summary>Arms with the hands turned in, and long legs folded twice: the knee beside the belly, the heel back at the hip.</summary>
    private void FrogLimbs(AnimalRecipe r, int hips, int chest, Action<string, int, int, Vector3, Vector3, Vector3, Vector3, Vector3> add)
    {
        float fs = r.FootSize, low = fs * 0.42f;
        foreach (int side in new[] { 1, -1 })
        {
            var shoulder = ChestMiddle + new Vector3(r.ChestWidth * 0.34f, -r.ChestDepth * 0.20f, 0.02f);
            float drop = shoulder.Y - low, arm = MathF.Max(r.Arms, drop * 1.12f);
            float aside = MathF.Min(arm * 0.30f, MathF.Sqrt(MathF.Max(0.0004f, arm * arm * 0.80f - drop * drop)));
            var wrist = new Vector3(shoulder.X + aside * 0.8f, low, shoulder.Z + aside * 0.5f);
            Limb("Front", chest, shoulder, wrist, arm, new(0.75f, 0.10f, -0.70f), -0.30f, fs * 0.75f);

            var hip = HipMiddle + new Vector3(r.HipWidth * 0.30f, -r.WaistDepth * 0.02f, -0.02f);
            float leg = r.LegLength;
            var heel = new Vector3(hip.X + leg * 0.20f + r.ThighSize * 0.3f, low, hip.Z - leg * 0.03f);
            Limb("Hind", hips, hip, heel, leg, new(0.62f, 0.62f, 0.78f), 0.55f, leg * 0.27f);

            void Limb(string name, int parent, Vector3 joint, Vector3 end, float length, Vector3 pole, float turnedOut, float palm)
            {
                var pointing = new Vector3(MathF.Sin(turnedOut), 0, MathF.Cos(turnedOut));
                var bend = Elbow(joint, end, length / 2, length / 2, pole);
                var knuckles = (end + pointing * palm) with { Y = low * 0.8f };
                add(name, side, parent, joint, bend, end, knuckles, new Vector3(0, -knuckles.Y, 0));
            }
        }
    }
}
