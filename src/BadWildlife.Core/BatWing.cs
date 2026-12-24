using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// A bat's left arm: upper arm, forearm, thumb and three long fingers of two bones each, with skin between them. The skeleton
/// rests with the wing spread out level. In the wing's plane x is outwards and z ahead; angles start at x and turn towards z.
/// </summary>
internal sealed class BatWing
{
    public static readonly string[] Names = ["Wing", "Forearm", "Thumb", "Digit3", "Digit3Tip", "Digit4", "Digit4Tip", "Digit5", "Digit5Tip"];
    /// <summary>As an index into <see cref="Names"/>; -1 is the chest.</summary>
    public static readonly int[] Parents = [-1, 0, 1, 1, 3, 1, 5, 1, 7];
    private static readonly float[] Open = Turns(-28, 20, 62, -8, -20, -42, -62, -80, -98);
    /// <summary>Folded, relative to the forearm: the fingers lie back along it, and their outer halves double up. Each joint turns by less than 180°, so that opening always takes the same way round.</summary>
    private static readonly float[] Shut = Turns(-128, 0, 40, -176, -17, -172, -16, -168, -12);
    /// <summary>Where the forearm points in a wing that is folded in the air.</summary>
    private const float ShutForearm = 52 * MathF.PI / 180;
    /// <summary>A shut wing hangs down the flank instead of lying level.</summary>
    private const float Hanging = -1.15f;

    /// <summary>Where each bone starts, and where the last one of each chain ends.</summary>
    public Vector3[] At { get; } = new Vector3[Names.Length];
    public Vector3[] End { get; } = new Vector3[Names.Length];
    public float Upper { get; }
    public float Fore { get; }

    public BatWing(AnimalRecipe r)
    {
        float size = r.Wings, broad = r.WingsWidth;
        (Upper, Fore) = (0.92f * size, 1.50f * size);
        float fingers = r.Fingers * size, palm = MathF.Min(fingers * 0.48f, Fore * 0.92f); // so that it can lie along the forearm
        // The fifth finger makes the wing broad.
        float[] lengths = [Upper, Fore, 0.36f * size, palm, fingers - palm, fingers * 0.42f, fingers * 0.42f, fingers * 0.38f * broad, fingers * 0.34f * broad];
        var shoulder = new Vector3(r.ChestWidth * 0.36f, 1 - r.ChestDepth * 0.30f, r.BodyLength / 2 - 0.05f);
        for (int i = 0; i < Names.Length; i++)
        {
            At[i] = Parents[i] < 0 ? shoulder : End[Parents[i]];
            End[i] = At[i] + new Vector3(MathF.Cos(Open[i]), 0, MathF.Sin(Open[i])) * lengths[i];
        }
    }

    /// <summary>Two bones in the middle of the skin between arm, flank and fifth finger; there the skin would follow neither side well.</summary>
    public static readonly string[] Skin = ["SkinA", "SkinB"];
    /// <summary>How far down the skin each of them is: 0 at the elbow, 1 at the rear edge.</summary>
    public static readonly float[] SkinAt = [0.5f, 1];

    /// <summary>A point of the skin between arm, flank and fifth finger, stretched between its four edges. Works for any pose.</summary>
    /// <param name="u">0 at the flank, 1 at the finger.</param>
    /// <param name="v">0 at the arm, 1 at the rear edge.</param>
    /// <param name="slack">How far the rear edge is drawn in.</param>
    public static Vector3 Stretched(float u, float v, Vector3 shoulder, Vector3 elbow, Vector3 wrist, Vector3 hip, Vector3 ankle, Vector3 knuckle, Vector3 tip, float slack = 0.20f)
    {
        var arm = u < 0.5f ? Vector3.Lerp(shoulder, elbow, u * 2) : Vector3.Lerp(elbow, wrist, u * 2 - 1);
        var flank = v < 0.5f ? Vector3.Lerp(shoulder, hip, v * 2) : Vector3.Lerp(hip, ankle, v * 2 - 1);
        var finger = v < 0.5f ? Vector3.Lerp(wrist, knuckle, v * 2) : Vector3.Lerp(knuckle, tip, v * 2 - 1);
        var rim = Vector3.Lerp(ankle, tip, u) + (elbow - (ankle + tip) / 2) * slack * MathF.Sin(MathF.PI * u);
        return arm * (1 - v) + rim * v + flank * (1 - u) + finger * u - (shoulder * (1 - u) + wrist * u) * (1 - v) - (ankle * (1 - u) + tip * u) * v;
    }

    /// <summary>From one wing tip to the other.</summary>
    public float Span => 2 * End[4].X;

    /// <summary>How the bones are turned in a chest that lies level, for a wing in the air.</summary>
    /// <param name="open">1 stretched, 0 folded against the flank.</param>
    /// <param name="beat">Radians above level.</param>
    /// <param name="tip">How far the hand bends up from the arm.</param>
    public static Quaternion[] InTheAir(float open, float beat, float tip)
    {
        var turned = new Quaternion[Names.Length];
        float swing = MathF.Sin(Math.Clamp(open, 0, 1) * MathF.PI / 2);
        var plane = Roll(Hanging + (beat - Hanging) * swing);
        for (int i = 0; i < turned.Length; i++)
        {
            float shut = Shut[i] + ShutForearm, bend = i switch { 0 => 0, 1 or 2 => 0.30f, 4 or 6 or 8 => 1.35f, _ => 0.9f } * tip * swing;
            turned[i] = Quaternion.Normalize(plane * Roll(bend) * InPlane((shut - Open[i]) * (1 - open)));
        }
        return turned;
    }

    /// <summary>A folded wing that is used as a front leg.</summary>
    /// <param name="wrist">Relative to the shoulder.</param>
    /// <param name="pole">The side to which the elbow points.</param>
    public Quaternion[] OnTheGround(Vector3 wrist, Vector3 pole)
    {
        var elbow = Anatomy.Elbow(default, wrist, Upper, Fore, pole);
        Vector3 upper = Vector3.Normalize(elbow), fore = Vector3.Normalize(wrist - elbow);
        // Upper arm and forearm span the plane of the wing.
        var ahead = -Geo.SafeNormalize(upper - fore * Vector3.Dot(upper, fore), Vector3.UnitZ);
        var above = Vector3.Cross(ahead, fore);
        var plane = Basis(fore, above);
        var turned = new Quaternion[Names.Length];
        for (int i = 0; i < turned.Length; i++)
            turned[i] = Quaternion.Normalize(plane * InPlane((i == 0 ? MathF.Atan2(Vector3.Dot(upper, ahead), Vector3.Dot(upper, fore)) : Shut[i]) - Open[i]));
        return turned;
    }

    /// <summary>Lays the thumb of a wing that is used as a leg on the ground.</summary>
    public void PointThumb(Quaternion[] turned, Vector3 along, Vector3 above) =>
        turned[2] = Quaternion.Normalize(Basis(Vector3.Normalize(along), Geo.SafeNormalize(above, Vector3.UnitY)) * InPlane(-Open[2]));

    /// <summary>Wrapped around the body like a cape: wrists in front of the neck, fingers running back over flank and belly.</summary>
    /// <param name="loose">0 tight; at 1 the cape stands off the body by a chest's width.</param>
    public Quaternion[] Cape(AnimalRecipe r, float loose)
    {
        float wide = r.ChestWidth / 2 * (1.10f + 0.6f * loose), deep = r.ChestDepth * (0.62f + 0.4f * loose), back = -r.BodyLength - r.LegLength * 0.35f;
        var wrist = new Vector3(wide * 0.45f - At[0].X, -deep * 1.05f, 0.42f);
        var turned = OnTheGround(wrist, new Vector3(0.9f, 0.15f, -1));
        Aim(2, new(-0.2f, -0.2f, 1), new(0.5f, -1, 0));
        Finger(3, new(-0.02f - At[0].X, -deep * 1.12f, back), new(0.15f, -1, 0));
        Finger(5, new(wide * 0.75f - At[0].X, -deep * 0.85f, back), new(0.75f, -0.8f, 0));
        Finger(7, new(wide * 1.08f - At[0].X, -deep * 0.10f, back * 0.9f), new(1, -0.1f, 0));
        return turned;

        void Finger(int i, Vector3 towards, Vector3 outside)
        {
            var knuckle = Vector3.Normalize(towards - wrist) * Vector3.Distance(At[i], End[i]);
            Aim(i, knuckle, outside);
            Aim(i + 1, towards - wrist - knuckle + new Vector3(0, deep * 0.12f, 0), outside);
        }
        void Aim(int i, Vector3 along, Vector3 above) =>
            turned[i] = Quaternion.Normalize(Basis(Vector3.Normalize(along), Geo.SafeNormalize(above, Vector3.UnitY)) * InPlane(-Open[i]));
    }

    /// <summary>Writes the turns, all relative to the chest, into both wings or one.</summary>
    public static void Apply(Anatomy a, Pose pose, Quaternion[] turned, int side)
    {
        for (int i = 0; i < Names.Length; i++)
        {
            var q = Parents[i] < 0 ? turned[i] : Quaternion.Conjugate(turned[Parents[i]]) * turned[i];
            pose.Rotations[a[Names[i] + (side > 0 ? "L" : "R")]] = Quaternion.Normalize(side > 0 ? q : new Quaternion(q.X, -q.Y, -q.Z, q.W));
        }
    }

    /// <summary>Turns x to <paramref name="along"/> and y as close to <paramref name="above"/> as that allows.</summary>
    private static Quaternion Basis(Vector3 along, Vector3 above)
    {
        var y = Geo.SafeNormalize(above - along * Vector3.Dot(above, along), Vector3.UnitY);
        var z = Vector3.Cross(along, y);
        return Quaternion.CreateFromRotationMatrix(new Matrix4x4(along.X, along.Y, along.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1));
    }
    private static Quaternion Roll(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, angle);
    private static Quaternion InPlane(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, -angle);
    private static float[] Turns(params float[] degrees) => [.. degrees.Select(d => d * MathF.PI / 180)];
}

public sealed partial class Anatomy
{
    public bool Bat => Recipe.Body == BodyKind.Bat;
    internal BatWing? Arms { get; }

    /// <summary>Where the wing's skin leaves the body at the left hip, a little inside it.</summary>
    internal Vector3 WingHip => new(Recipe.HipWidth * 0.34f, Recipe.HipHeight - Recipe.WaistDepth * 0.45f, HipZ);
    /// <summary>Resting place of one of the two bones in the skin of the left wing.</summary>
    private Vector3 WingSkin(int i, int ankle) => BatWing.Stretched(0.5f, BatWing.SkinAt[i], Arms!.At[0], Arms.At[1], Arms.At[2], WingHip, this[ankle], Arms.At[8], Arms.End[8]);

    /// <summary>A bat's size is its wingspan; everything else is measured in shoulder heights, as for other animals.</summary>
    internal static float BatSpan(AnimalRecipe r) => new BatWing(r).Span;

    /// <summary>Thin legs that trail behind, feet flat on the ground with the toes pointing back and out.</summary>
    private void BatLegs(AnimalRecipe r, int hips, Action<string, int, int, Vector3, Vector3, Vector3, Vector3, Vector3> add)
    {
        float leg = r.LegLength, low = r.LegThickness * 0.8f;
        foreach (int side in new[] { 1, -1 })
        {
            var hip = new Vector3(r.HipWidth * 0.26f, r.HipHeight - r.WaistDepth * 0.55f, HipZ - r.WaistDepth * 0.10f);
            float drop = hip.Y - low, reach = MathF.Sqrt(MathF.Max(0.05f, leg * leg * 0.90f - drop * drop));
            var ankle = new Vector3(hip.X + reach * 0.34f, low, hip.Z - reach * 0.90f);
            var knee = Elbow(hip, ankle, leg / 2, leg / 2, new(0.5f, 0.8f, 0));
            var toes = Vector3.Normalize(new Vector3(0.35f, 0, -1)) * r.FootSize;
            add("Hind", side, hips, hip, knee, ankle, ankle + toes * 1.1f, toes * 1.6f - Vector3.UnitY * low);
        }
    }
}
