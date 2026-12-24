using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How a spider's leg is bent: where it points seen from above, and the slope of its three parts. 0 hangs straight down, a quarter turn is level.</summary>
public readonly record struct LegBend(float Heading, float Thigh, float Shin, float Foot)
{
    public static LegBend Mix(in LegBend a, in LegBend b, float t) =>
        new(a.Heading + (b.Heading - a.Heading) * t, a.Thigh + (b.Thigh - a.Thigh) * t, a.Shin + (b.Shin - a.Shin) * t, a.Foot + (b.Foot - a.Foot) * t);

    public static Vector3 Direction(float heading, float slope) => new(MathF.Sin(heading) * MathF.Sin(slope), -MathF.Cos(slope), MathF.Cos(heading) * MathF.Sin(slope));
    /// <summary>Turns a part that hangs straight down and faces ahead into place.</summary>
    public static Quaternion Frame(float heading, float slope) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, heading) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, -slope);
}

/// <summary>
/// A spider is two lumps joined by a thin stalk: the front one, which is head and chest in one stiff shell, carries the eyes,
/// the jaws, two feelers and all eight legs; the abdomen hangs behind it. It is measured by the length of that shell.
/// </summary>
public sealed partial class Anatomy
{
    public bool Spider => Recipe.Body == BodyKind.Spider;
    /// <summary>Pairs of legs, counted from the front.</summary>
    public const int SpiderPairs = 4;
    /// <summary>Resting bend of each leg, in the order of <see cref="Legs"/>.</summary>
    internal IReadOnlyList<LegBend> Bends { get; private set; } = [];

    /// <summary>Height of the middle of the shell. A fat abdomen lifts the whole spider clear of the ground.</summary>
    internal static float SpiderHeight(AnimalRecipe r)
    {
        float rise = MathF.Sin(Radians(r.AbdomenTilt)) * r.AbdomenLength;
        float needed = MathF.Max(0.05f + r.AbdomenHeight * 0.5f - rise * 0.45f, 0.08f + r.AbdomenHeight * 0.2f - rise);
        float shortest = r.LegLength * MathF.Min(0.80f, MathF.Min(r.FirstLegs, r.LastLegs));
        return MathF.Min(MathF.Max(MathF.Max(r.Stance, r.CarapaceHeight * 0.6f), needed), MathF.Max(0.45f, shortest * 0.62f));
    }

    /// <summary>One left leg: where it leaves the body, where it stands, and the lengths of its three parts.</summary>
    internal static (Vector3 Hip, Vector3 Toe, Vector3 Parts) SpiderLeg(AnimalRecipe r, int pair)
    {
        float length = r.LegLength * pair switch { 0 => r.FirstLegs, 1 => 0.94f, 2 => 0.80f, _ => r.LastLegs };
        var hip = new Vector3(r.CarapaceWidth * 0.5f * (pair is 0 or 3 ? 0.62f : 0.78f), SpiderHeight(r) - r.CarapaceHeight * 0.16f, 0.21f - 0.14f * pair);
        float heading = Radians(pair switch { 0 => 30, 1 => 66, 2 => 110, _ => 150 });
        float reach = MathF.Min(length * r.LegSpread, MathF.Sqrt(MathF.Max(0.01f, length * length * 0.92f - hip.Y * hip.Y)));
        var toe = new Vector3(hip.X + MathF.Sin(heading) * reach, 0, hip.Z + MathF.Cos(heading) * reach);
        return (hip, toe, new Vector3(0.36f, 0.31f, 0.33f) * length);
    }

    /// <summary>From the tip of a foot to that of the farthest one, in shells.</summary>
    internal static float SpiderSpan(AnimalRecipe r)
    {
        float widest = 0.1f;
        for (int i = 0; i < SpiderPairs; i++)
            for (int k = 0; k < SpiderPairs; k++)
            {
                Vector3 a = SpiderLeg(r, i).Toe, b = SpiderLeg(r, k).Toe;
                widest = MathF.Max(widest, Vector3.Distance(a, b with { X = -b.X }));
            }
        return widest;
    }

    /// <summary>Bends a leg so that its tip gets to <paramref name="to"/>, seen from its hip. The knee is always the highest point; the straighter the leg, the less it is bent anywhere.</summary>
    internal static LegBend ReachFor(Vector3 to, Vector3 parts, float arch)
    {
        float whole = parts.X + parts.Y + parts.Z, far = MathF.Max(to.Length(), 1e-4f);
        if (far > whole * 0.985f) (to, far) = (to * (whole * 0.985f / far), whole * 0.985f);
        float heading = MathF.Atan2(to.X, to.Z), out_ = MathF.Sqrt(to.X * to.X + to.Z * to.Z), slope = MathF.Atan2(out_, -to.Y);
        float stretch = far / whole, foot = slope - arch * MathF.Sqrt(1 - stretch * stretch);
        var ankle = new Vector2(out_ - parts.Z * MathF.Sin(foot), to.Y + parts.Z * MathF.Cos(foot));
        float line = Math.Clamp(ankle.Length(), MathF.Abs(parts.X - parts.Y) + 0.02f * whole, (parts.X + parts.Y) * 0.999f), towards = MathF.Atan2(ankle.X, -ankle.Y);
        float up = MathF.Acos(Math.Clamp((parts.X * parts.X + line * line - parts.Y * parts.Y) / (2 * parts.X * line), -1, 1));
        float down = MathF.Acos(Math.Clamp((parts.Y * parts.Y + line * line - parts.X * parts.X) / (2 * parts.Y * line), -1, 1));
        return new(heading, towards + up, towards - down, foot);
    }

    /// <summary>The line through the abdomen: 0 at the stalk, 1 at the end, where the silk comes out.</summary>
    public Vector3 AbdomenAt(float t) => AbdomenRoot + AbdomenAxis * Recipe.AbdomenLength * t;
    public Vector3 AbdomenRoot { get; private set; }
    public Vector3 AbdomenAxis { get; private set; }
    public Vector3 AbdomenUp => new(0, -AbdomenAxis.Z, AbdomenAxis.Y);
    /// <summary>Half its height at a point of that line. A pointed one is like a drop, a round one like a ball.</summary>
    public float AbdomenRadius(float t)
    {
        float front = MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((0.45f - t) / 0.45f, 2))), back = MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((t - 0.45f) / 0.55f, 2)));
        return Recipe.AbdomenHeight * 0.5f * (t < 0.45f ? front : back + (MathF.Max(0, 1 - (t - 0.45f) / 0.55f) - back) * Recipe.AbdomenPoint * 0.8f);
    }

    /// <summary>Where the jaws leave the face, and which way they point.</summary>
    internal (Vector3 At, Vector3 Way, float Length, float Radius) Jaw
    {
        get
        {
            float wide = HeadWidth;
            var at = new Vector3(wide * 0.20f, Skull.Y - Recipe.CarapaceHeight * 0.12f, 0.5f - Recipe.CarapaceHeight * 0.16f);
            return (at, Vector3.Normalize(new Vector3(0.05f, -1, 0.50f)), 0.36f * Recipe.Jaws, MathF.Min(wide * 0.19f, 0.105f * MathF.Sqrt(Recipe.Jaws)));
        }
    }
    /// <summary>Width of the front of the shell, where the eyes are.</summary>
    internal float HeadWidth => Recipe.CarapaceWidth * (0.56f + 0.34f * Recipe.HeadHigh);

    private List<Leg> SpiderBones(AnimalRecipe r, List<Bone> bones)
    {
        (ShoulderZ, HipZ) = (0.5f, -0.5f);
        float y = SpiderHeight(r), h = r.CarapaceHeight;
        (HeadForward, HeadUp, Skull) = (Vector3.UnitZ, Vector3.UnitY, new Vector3(0, y + h * 0.14f * r.HeadHigh, 0.5f - h * 0.5f));
        int root = Add("Root", -1, default), body = Add("Hips", root, new(0, y, 0));
        _index["Head"] = _index["Neck"] = body; // one stiff shell
        float tilt = Radians(r.AbdomenTilt);
        (AbdomenRoot, AbdomenAxis) = (new(0, y + h * 0.04f, -0.5f), new(0, MathF.Sin(tilt), -MathF.Cos(tilt)));
        Add("Abdomen", body, AbdomenRoot);

        var jaw = Jaw;
        Nose = (jaw.At + jaw.Way * jaw.Length * 1.05f) with { X = 0 };
        for (int side = 1; side >= -1; side -= 2)
        {
            Add(Side("Fang", side), Add(Side("Jaw", side), body, Flip(jaw.At, side)), Flip(jaw.At + jaw.Way * jaw.Length * 0.9f, side));
            var (at, elbow, _) = Feeler;
            Add(Side("FeelerTip", side), Add(Side("Feeler", side), body, Flip(at, side)), Flip(elbow, side));
        }
        var legs = new List<Leg>();
        var bends = new List<LegBend>();
        for (int i = 0; i < SpiderPairs; i++)
            for (int side = 1; side >= -1; side -= 2)
            {
                var (hip, toe, parts) = SpiderLeg(r, i);
                var bend = ReachFor(Flip(toe - hip, side), parts, r.KneeArch);
                Vector3 a = Flip(hip, side), knee = a + LegBend.Direction(bend.Heading, bend.Thigh) * parts.X, ankle = knee + LegBend.Direction(bend.Heading, bend.Shin) * parts.Y;
                string name = $"Leg{i + 1}";
                int upper = Add(Side(name + "Upper", side), body, a), lower = Add(Side(name + "Lower", side), upper, knee), shank = Add(Side(name + "Shank", side), lower, ankle);
                int foot = Add(Side(name + "Foot", side), shank, Vector3.Lerp(ankle, Flip(toe, side), 0.6f));
                legs.Add(new Leg(Side(name, side), i < 2, side > 0, upper, lower, shank, foot, Flip(toe, side)));
                bends.Add(bend);
            }
        Bends = bends;
        return legs;

        int Add(string name, int parent, Vector3 position)
        {
            _index[name] = bones.Count;
            bones.Add(new Bone(name, parent, position));
            return bones.Count - 1;
        }
    }

    /// <summary>The left feeler, a small leg that never walks: its root, its bend and its end.</summary>
    internal (Vector3 At, Vector3 Elbow, Vector3 End) Feeler
    {
        get
        {
            float length = Recipe.Feelers;
            var at = new Vector3(HeadWidth * 0.40f, Skull.Y - Recipe.CarapaceHeight * 0.26f, 0.5f - Recipe.CarapaceHeight * 0.34f);
            var elbow = at + new Vector3(0.22f, 0.16f, 0.52f) * length;
            var end = elbow + new Vector3(-0.04f, -0.42f, 0.30f) * length;
            end.Y = MathF.Max(end.Y, 0.06f);
            return (at, elbow, end);
        }
    }
}
