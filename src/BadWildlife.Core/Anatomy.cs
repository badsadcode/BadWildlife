using System.Numerics;

namespace BadWildlife.Core;

/// <param name="Position">Joint position in the rest pose. All rest rotations are identity.</param>
public sealed record Bone(string Name, int Parent, Vector3 Position);

/// <summary>Indices of one leg's bones and the resting place of its toe.</summary>
/// <param name="Upper">Shoulder or hip joint. The chain is Upper, Lower, Shank, Foot.</param>
public sealed record Leg(string Name, bool Front, bool Left, int Upper, int Lower, int Shank, int Foot, Vector3 Toe);

/// <summary>
/// Where every joint sits, in units of shoulder height: x is the animal's left, y is up, z is forwards, the ground is y = 0.
/// Flesh, ears, coat and movement are all placed relative to this, so it is the only file that knows proportions.
/// </summary>
public sealed class Anatomy
{
    public AnimalRecipe Recipe { get; }
    public IReadOnlyList<Bone> Bones { get; }
    public IReadOnlyList<Leg> Legs { get; }
    /// <summary>Extra bones that carry the tips of long hair, by the bone they hang from. Empty if there is no hair or it does not sway.</summary>
    public IReadOnlyDictionary<int, int> FurBones { get; }

    public float ShoulderZ { get; }
    public float HipZ { get; }
    /// <summary>Unit vectors of the head: towards the nose, and towards the crown.</summary>
    public Vector3 HeadForward { get; }
    public Vector3 HeadUp { get; }
    public Vector3 Skull { get; }
    public Vector3 Nose { get; }
    /// <summary>The left of the two round pads a cat's whiskers grow from.</summary>
    public (Vector3 Center, float Radius) WhiskerPad
    {
        get
        {
            float tip = Recipe.MuzzleThickness * Recipe.MuzzleTaper;
            return (Nose - HeadForward * tip * 0.95f - HeadUp * tip * 0.38f + Vector3.UnitX * tip * 0.52f, tip * 0.80f);
        }
    }
    public Vector3 TailRoot { get; }
    public Vector3 TailDirection { get; }

    public const int TailBones = 4;
    public int this[string name] => _index[name];
    private readonly Dictionary<string, int> _index = [];

    public Anatomy(AnimalRecipe r)
    {
        Recipe = r;
        var bones = new List<Bone>();
        ShoulderZ = r.BodyLength / 2;
        HipZ = -r.BodyLength / 2;

        int root = Add("Root", -1, Vector3.Zero);
        int hips = Add("Hips", root, new(0, r.HipHeight - r.WaistDepth * 0.32f, HipZ));
        int spine = Add("Spine", hips, new(0, (1 + r.HipHeight) / 2 - (r.ChestDepth + r.WaistDepth) * 0.15f + r.Arch, HipZ + r.BodyLength * 0.36f));
        int chest = Add("Chest", spine, new(0, 1 - r.ChestDepth * 0.32f + r.Arch * 0.5f, HipZ + r.BodyLength * 0.68f));

        float neckAngle = Radians(r.NeckAngle), headAngle = Radians(r.HeadAngle);
        var neckDirection = new Vector3(0, MathF.Sin(neckAngle), MathF.Cos(neckAngle));
        var neckBase = new Vector3(0, 1 - r.ChestDepth * 0.30f, ShoulderZ + 0.05f);
        int neck = Add("Neck", chest, neckBase);
        int neck2 = Add("Neck2", neck, neckBase + neckDirection * r.NeckLength * 0.52f - new Vector3(0, neckDirection.Z, -neckDirection.Y) * r.NeckDip);
        var headJoint = neckBase + neckDirection * r.NeckLength;
        int head = Add("Head", neck2, headJoint);
        HeadForward = new Vector3(0, -MathF.Sin(headAngle), MathF.Cos(headAngle));
        HeadUp = new Vector3(0, MathF.Cos(headAngle), MathF.Sin(headAngle));
        Skull = headJoint + HeadForward * r.HeadSize * 0.4f + HeadUp * r.HeadSize * 0.1f;
        Nose = Skull + HeadForward * (r.HeadSize * 0.7f + r.MuzzleLength) - HeadUp * r.HeadSize * 0.3f;
        var (back, top) = MathF.SinCos(r.EarSet * 1.2f);
        for (int side = 1; side >= -1; side -= 2)
            Add(Side("Ear", side), head, Skull + HeadUp * r.HeadSize * (0.66f * top - 0.12f * back) - HeadForward * r.HeadSize * (0.12f * top + 0.66f * back) + Vector3.UnitX * side * r.HeadSize * 0.52f);

        float droop = Radians(r.TailAngle);
        TailDirection = new Vector3(0, -MathF.Sin(droop), -MathF.Cos(droop));
        TailRoot = new Vector3(0, r.HipHeight - r.WaistDepth * 0.27f, HipZ - r.WaistDepth * 0.38f);
        int previous = hips;
        for (int i = 0; i < TailBones; i++) previous = Add($"Tail{i + 1}", previous, TailPoint(i / (float)TailBones));

        var legs = new List<Leg>();
        float ball = r.Foot == FootKind.Hoof ? r.FootSize * 1.9f : r.FootSize * 0.62f;
        var toe = r.Foot == FootKind.Hoof ? new Vector3(0, -ball, r.FootSize * 1.0f) : new Vector3(0, -ball, r.FootSize * 1.5f);
        foreach (int side in new[] { 1, -1 })
        {
            float x = r.ChestWidth * 0.5f * 0.62f;
            var blade = new Vector3(x * 0.7f, 1 - r.ChestDepth * 0.2f, ShoulderZ - 0.05f);
            var shoulder = new Vector3(x, 1 - r.ChestDepth * 0.62f, ShoulderZ + 0.06f);
            var wrist = new Vector3(x * 0.92f, r.WristHeight, ShoulderZ + 0.01f);
            var elbow = Bend(shoulder, wrist, 0.44f, r.ElbowBend, -1);
            var foot = new Vector3(x * 0.92f, ball, wrist.Z + 0.005f);
            AddLeg("Front", side, Add(Side("Shoulder", side), chest, Flip(blade, side)), shoulder, elbow, wrist, foot);

            x = r.HipWidth * 0.5f * 0.56f;
            var hip = new Vector3(x, r.HipHeight - r.WaistDepth * 0.42f, HipZ);
            foot = new Vector3(x, ball, HipZ + r.HindSet + r.HockBack * 0.6f);
            var hock = new Vector3(x, r.HockHeight, foot.Z - r.HockBack);
            AddLeg("Hind", side, hips, hip, Bend(hip, hock, 0.47f, r.KneeBend, 1), hock, foot);
        }

        var fur = new Dictionary<int, int>();
        if (r.FurSway > 0.01f && r.FurShare > 0 && r.SwingingHair > 0.005f)
        {
            bool tufts = r.FurLength > 0.005f;
            bool front = tufts && MathF.Max(MathF.Max(r.NeckFur, r.NeckCrest), MathF.Max(r.BackFur, r.BodyFur)) > 0.02f || r.ManeLength > 0.02f, rear = tufts && MathF.Max(r.BellyFur, MathF.Max(r.BackFur, r.BodyFur)) > 0.02f;
            if (rear) { Hair(hips, bones[hips].Position); Hair(spine, bones[spine].Position); }
            if (front || rear) Hair(chest, new(0, 1 - r.ChestDepth * 0.55f, ShoulderZ));
            if (front) { Hair(neck, (neckBase + bones[neck2].Position) / 2); Hair(neck2, (bones[neck2].Position + headJoint) / 2); Hair(head, Skull); }
        }
        void Hair(int parent, Vector3 at) => fur[parent] = Add("Fur" + bones[parent].Name, parent, at);
        FurBones = fur;
        Bones = bones;
        Legs = legs;

        void AddLeg(string name, int side, int parent, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int upper = Add(Side(name + "Upper", side), parent, Flip(a, side));
            int lower = Add(Side(name + "Lower", side), upper, Flip(b, side));
            int shank = Add(Side(name + "Shank", side), lower, Flip(c, side));
            int end = Add(Side(name + "Foot", side), shank, Flip(d, side));
            legs.Add(new Leg(Side(name, side), name == "Front", side > 0, upper, lower, shank, end, Flip(d + toe, side)));
        }
        int Add(string name, int parent, Vector3 position)
        {
            _index[name] = bones.Count;
            bones.Add(new Bone(name, parent, position));
            return bones.Count - 1;
        }
    }

    /// <summary>A point along the resting tail, which curls slightly back up towards its end.</summary>
    public Vector3 TailPoint(float t)
    {
        var up = new Vector3(0, -TailDirection.Z, TailDirection.Y); // perpendicular, upwards for a level tail
        float along = t, rise = 0, bend = Radians(Recipe.TailCurl);
        if (MathF.Abs(bend) > 0.01f) (along, rise) = (MathF.Sin(bend * t) / bend, (1 - MathF.Cos(bend * t)) / bend);
        // A full turn drifts sideways, or it would run into itself. Fur is mirrored, so a furry tail has to stay in the middle.
        var aside = Recipe.TailFur > 0.02f ? default : Vector3.UnitX * MathF.Max(0, MathF.Abs(bend) / MathF.Tau - 0.6f) * 0.14f * t;
        return TailRoot + (TailDirection * along + up * (rise + t * t * 0.16f) + aside) * Recipe.TailLength;
    }

    public float TailRadius(float t)
    {
        float thin = 1 - 0.72f * t, brush = 0.40f + 0.60f * MathF.Sin(MathF.PI * MathF.Pow(t, 0.9f) * 0.90f);
        return Recipe.TailThickness * (thin + (brush - thin) * Recipe.TailBrush);
    }

    /// <summary>The same bone on the other side of the body.</summary>
    public int Opposite(int bone)
    {
        string name = Bones[bone].Name;
        return name[^1] switch { 'L' => this[name[..^1] + "R"], 'R' => this[name[..^1] + "L"], _ => bone };
    }

    public Vector3 this[int bone] => Bones[bone].Position;

    private static Vector3 Bend(Vector3 a, Vector3 b, float at, float amount, int forward)
    {
        var line = b - a;
        var sideways = Vector3.Normalize(new Vector3(0, line.Z, -line.Y)) * forward; // for a leg pointing down this is ±z
        return a + line * at + sideways * line.Length() * amount * 0.6f;
    }

    private static string Side(string name, int side) => name + (side > 0 ? "L" : "R");
    private static Vector3 Flip(Vector3 v, int side) => v with { X = v.X * side };
    private static float Radians(float degrees) => degrees * MathF.PI / 180;
}
