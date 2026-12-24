using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How a four-legged animal holds its wings.</summary>
/// <param name="Open">0 folded on the flank, 1 stretched out.</param>
/// <param name="Beat">Radians above level, for the open wing.</param>
/// <param name="Tip">How far the outer half bends up from the inner half.</param>
/// <param name="Level">Pitch of the chest that open wings do not follow.</param>
internal readonly record struct WingPose(float Open, float Beat = 0, float Tip = 0, float Level = 0);

/// <summary>
/// The left wing of a four-legged animal: upper arm, forearm and five fan bones that carry feathers or skin. One fan bone sits
/// at the shoulder, one at the elbow, and three at the wrist. All of them turn within the wing's own plane when it opens, and
/// the plane itself swings from the flank out to the side. The skeleton rests with the wing folded.
/// In the plane, x is outwards, z is ahead and y is the wing's upper side; angles start at x and turn towards z.
/// </summary>
internal sealed class WingRig
{
    public const int Fans = 5;
    /// <summary>The plane of a folded wing hangs down, its lower edge a little further out.</summary>
    private const float Hanging = -1.36f;
    private const float UpperArm = 0.20f, Forearm = 0.27f;
    private static readonly (float Folded, float Open) UpperTurn = Turns(-102, -14), ForeTurn = Turns(74, 26);
    private static readonly (float Folded, float Open)[] FanTurns = [Turns(-108, -100), Turns(-103, -88), Turns(-97, -58), Turns(-92, -30), Turns(-87, -5)];
    private static readonly string[] Names = ["Wing", "Forearm", "FanA", "FanB", "FanC", "FanD", "FanE"];
    private static readonly int[] Parents = [-1, 0, 0, 1, 1, 1, 1];

    public Vector3 Shoulder { get; }
    public Vector3 Elbow { get; }
    public Vector3 Wrist { get; }
    /// <summary>Length of each fan bone's feather or finger, in shoulder heights.</summary>
    public float[] Lengths { get; }
    public static Vector3 Upper { get; } = Vector3.Transform(Vector3.UnitY, Plane(Hanging));

    public WingRig(AnimalRecipe r)
    {
        float broad = r.WingsWidth, half = MathF.Sqrt(broad);
        Shoulder = new Vector3(r.ChestWidth * 0.27f, 1 - r.ChestDepth * 0.22f, r.BodyLength / 2 - 0.12f);
        Elbow = Shoulder + Direction(UpperTurn.Folded) * UpperArm * r.Wings;
        Wrist = Elbow + Direction(ForeTurn.Folded) * Forearm * r.Wings;
        Lengths = [0.34f * broad * r.Wings, 0.42f * broad * r.Wings, 0.50f * half * r.Wings, 0.57f * r.Wings, 0.58f * r.Wings];
    }

    /// <summary>Names, parents (as an index into this list, -1 for the chest) and places of the bones.</summary>
    public IEnumerable<(string Name, int Parent, Vector3 At)> Bones()
    {
        for (int i = 0; i < Names.Length; i++) yield return (Names[i], Parents[i], i switch { 0 or 2 => Shoulder, 1 or 3 => Elbow, _ => Wrist });
    }

    /// <summary>Where a fan bone is hinged.</summary>
    public Vector3 Hinge(int fan) => fan switch { 0 => Shoulder, 1 => Elbow, _ => Wrist };

    /// <summary>A place in the fan of the folded wing; whole numbers are on a fan bone, others between two.</summary>
    /// <param name="along">0 at the hinge, 1 at the tip.</param>
    /// <param name="ahead">Sideways within the wing's plane, towards its front edge.</param>
    public Vector3 Fan(float u, float along, float ahead = 0)
    {
        var (low, share) = Between(u);
        float angle = Mix(FanTurns[low].Folded, FanTurns[low + 1].Folded, share);
        return Vector3.Lerp(Hinge(low), Hinge(low + 1), share) + Direction(angle) * along * Length(u) + Direction(angle + MathF.PI / 2) * ahead;
    }

    public float Length(float u) { var (low, share) = Between(u); return Mix(Lengths[low], Lengths[low + 1], share); }
    public static (int Low, float Share) Between(float u) { int low = Math.Clamp((int)u, 0, Fans - 2); return (low, u - low); }

    /// <summary>Turns the bones of both wings; everything else in the pose stays.</summary>
    public static void Apply(Anatomy a, Pose pose, WingPose wings)
    {
        // The wing is lifted off the flank before it stretches, or it would sweep the ground.
        float open = Math.Clamp(wings.Open, 0, 1), swing = MathF.Sin(open * MathF.PI / 2), stretch = MathF.Pow(open, 1.5f);
        var level = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -wings.Level * swing);
        Span<Quaternion> turned = stackalloc Quaternion[Names.Length];
        for (int i = 0; i < turned.Length; i++)
        {
            var (folded, wide) = i switch { 0 => UpperTurn, 1 => ForeTurn, _ => FanTurns[i - 2] };
            // What grows next to the body stays with it.
            float beat = i == 2 ? wings.Beat * 0.35f : wings.Beat, tip = i switch { 0 or 2 => 0, 1 or 3 => 0.35f, _ => 1 } * wings.Tip * swing;
            var now = level * Plane(Mix(Hanging, beat, swing)) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, tip) * InPlane(Mix(folded, wide, stretch));
            turned[i] = Quaternion.Normalize(now * Quaternion.Conjugate(Plane(Hanging) * InPlane(folded)));
        }
        foreach (char side in "LR")
            for (int i = 0; i < turned.Length; i++)
            {
                var q = Parents[i] < 0 ? turned[i] : Quaternion.Conjugate(turned[Parents[i]]) * turned[i];
                pose.Rotations[a[Names[i] + side]] = side == 'L' ? q : new Quaternion(q.X, -q.Y, -q.Z, q.W);
            }
    }

    private static Vector3 Direction(float angle) => Vector3.Transform(new Vector3(MathF.Cos(angle), 0, MathF.Sin(angle)), Plane(Hanging));
    private static Quaternion Plane(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, angle);
    private static Quaternion InPlane(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, -angle);
    private static (float, float) Turns(float folded, float open) => (folded * MathF.PI / 180, open * MathF.PI / 180);
    private static float Mix(float x, float y, float t) => x + (y - x) * t;
}
