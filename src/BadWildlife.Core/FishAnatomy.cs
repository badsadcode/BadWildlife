using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// The skeleton of everything that swims for a living. The body is always two units long, from the nose to where the tail fin
/// starts, whatever its thickness; places along it are given as a share u, 0 at the nose and 1 at the tail. A fish rests around
/// its own middle, because there is no ground to stand on; a seal rests on its belly.
/// </summary>
public sealed partial class Anatomy
{
    /// <summary>Fish, sharks, rays and whales.</summary>
    public bool Fish => Recipe.Body == BodyKind.Fish;
    public bool Seal => Recipe.Body == BodyKind.Seal;
    public bool Swimmer => Fish || Seal;
    public bool Ray => Fish && Recipe.Disc > 0.02f;
    public bool Shelled => (Fish || Recipe.Body == BodyKind.Reptile) && Recipe.Shell > 0.02f;
    /// <summary>Where the shell starts, its middle and half its length, as shares of the body.</summary>
    public (float Middle, float Half) ShellSpan
    {
        get
        {
            float front = (Necked ? Recipe.SeaNeck : HeadU) + 0.01f, rear = MathF.Min(0.97f, Recipe.HindPlace + 0.12f);
            return ((front + rear) / 2, (rear - front) / 2 * Recipe.Shell);
        }
    }
    /// <summary>How far the trunk has widened here, so that it stays inside its shell.</summary>
    private float UnderShell(float u)
    {
        var (middle, half) = ShellSpan;
        float z = Math.Clamp((middle - u) / half, 0, 1);
        return 0.94f * MathF.Pow(1 - z * z, 1.15f) + 0.06f * Coat.Smooth(middle - 0.1f, middle, u);
    }
    /// <summary>With a neck between its head and its trunk.</summary>
    public bool Necked => Fish && !Ray && Recipe.SeaNeck > HeadU + 0.03f;
    public const int FinBones = 3;
    /// <summary>Where the root sits.</summary>
    private const float Middle = 0.46f;

    /// <summary>The bones that bend when it swims, from head to tail, each with the middle of the stretch it holds.</summary>
    public IReadOnlyList<(int Bone, float At)> Chain { get; private set; } = [];
    /// <summary>From the shoulder to the tip of the left side fin: where its bones start, and its end.</summary>
    public IReadOnlyList<Vector3> FinLine { get; private set; } = [];
    /// <summary>The same for a sea reptile's left hind flipper.</summary>
    public IReadOnlyList<Vector3> PaddleLine { get; private set; } = [];
    /// <summary>The same for a seal's left hind flipper.</summary>
    public IReadOnlyList<Vector3> HindLine { get; private set; } = [];

    public static float SwimZ(float u) => 1 - 2 * u;
    public static float SwimU(float z) => (1 - z) / 2;

    /// <summary>From the nose to the end of the tail, without swords and tusks.</summary>
    internal static float SwimLength(AnimalRecipe r) => 2 + (r.Body == BodyKind.Fish ? r.MuzzleLength : 0) + r.TailFinLength;

    /// <summary>Where the head ends and the body begins to bend.</summary>
    public float HeadU => Seal ? (Recipe.HeadSize * 1.7f + Recipe.MuzzleLength) / 2 : Recipe.HeadSize / 2;

    /// <summary>Half the height of the body here.</summary>
    public float SwimRadius(float u)
    {
        var r = Recipe;
        float full = r.ChestDepth / 2, deepest = r.Deepest, stalk = r.Stalk / 2;
        u = Math.Clamp(u, 0, 1);
        if (Necked && u < deepest)
        {
            float neck = r.SeaNeckThickness, head = MathF.Max(neck, r.SeaHeadHeight / 2), hu = HeadU;
            if (u < hu * 0.62f)
            {
                float f = 1 - u / (hu * 0.62f);
                return MathF.Max(0.004f, head * MathF.Pow(1 - f * f, 0.22f + 0.95f * r.NosePoint));
            }
            // Behind the head it narrows to the neck, which widens slowly at first and then becomes the trunk.
            float along = MathF.Max(0, u - hu) / (deepest - hu), slim = Mix(head, neck, Coat.Smooth(hu * 0.62f, hu * 1.12f, u)) * (1 + 0.45f * along);
            return Mix(slim, full, Shelled ? UnderShell(u) : Coat.Smooth(r.SeaNeck - 0.10f * (r.SeaNeck - hu) / 0.3f, deepest, u));
        }
        if (u >= deepest)
        {
            float x = Math.Clamp((u - deepest) / (MathF.Max(deepest + 0.1f, r.TailFrom) - deepest), 0, 1);
            return stalk + (full - stalk) * MathF.Pow(1 - MathF.Pow(x, 1.35f + 2.6f * r.RearFull), 1.3f);
        }
        if (Seal)
        {
            float neck = r.NeckThickness, x = Math.Clamp((u - HeadU) / (deepest - HeadU), 0, 1);
            return neck + (full - neck) * MathF.Pow(MathF.Sin(x * MathF.PI / 2), 1.5f);
        }
        float t = 1 - u / deepest;
        return MathF.Max(0.004f, full * MathF.Pow(1 - t * t, 0.22f + 0.95f * r.NosePoint));
    }

    /// <summary>Width of the body relative to its height.</summary>
    public float SwimFlat(float u)
    {
        var r = Recipe;
        float body = r.ChestWidth / r.ChestDepth;
        if (Necked && u < r.Deepest) return Mix(Mix(r.HeadFlat, 1, Coat.Smooth(HeadU * 0.5f, HeadU * 1.1f, u)), body, Shelled ? UnderShell(u) : Coat.Smooth(MathF.Max(HeadU, r.SeaNeck - 0.08f), r.Deepest, u));
        float front = Mix(r.HeadFlat, body, Coat.Smooth(0.02f, MathF.Max(0.1f, r.Deepest), u));
        return Mix(front, r.Flukes ? 0.62f : Ray ? 1 : MathF.Min(body, 0.75f), Coat.Smooth(MathF.Min(r.Deepest + 0.1f, 0.6f), 0.95f, u));
    }

    /// <summary>The middle of the resting body.</summary>
    public Vector3 SwimPoint(float u)
    {
        var r = Recipe;
        float x = Math.Clamp(u, 0, 1), radius = SwimRadius(x);
        if (Seal) return new(0, radius + 0.004f + r.HeadHeight * Coat.Smooth(r.Deepest, HeadU * 0.8f, x), SwimZ(u));
        float t = MathF.Max(0, 1 - x / r.Deepest);
        return new(0, r.Arch * MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(x, 0.75f)), 2) + r.NoseHeight * r.ChestDepth * 0.5f * t * t, SwimZ(u));
    }

    /// <summary>Bones that hold the skin at this distance from the nose. Two neighbours share it evenly, so that it bends evenly.</summary>
    internal (uint Joints, Vector4 Weights) SwimShare(float u)
    {
        int k = 1;
        while (k < Chain.Count - 1 && Chain[k].At < u) k++;
        var (a, b) = (Chain[k - 1], Chain[k]);
        float t = Math.Clamp((u - a.At) / (b.At - a.At), 0, 1);
        return t < 0.01f ? ((uint)a.Bone, new(1, 0, 0, 0)) : t > 0.99f ? ((uint)b.Bone, new(1, 0, 0, 0)) : ((uint)(a.Bone | b.Bone << 8), new(1 - t, t, 0, 0));
    }

    /// <summary>The line where the jaws meet: how far back it starts, how high it lies, and how far ahead the lower jaw reaches.</summary>
    public (float Hinge, float Lip) Gape { get; private set; }
    public bool Jawed => Recipe.MouthSize > 0.02f;
    /// <summary>The nose of a seal or the tip of a fish, where the beak starts.</summary>
    private Vector3 Front => SwimPoint(0);

    /// <summary>The left eye: a point inside the head and the direction it looks.</summary>
    public (Vector3 From, Vector3 Look) SwimEye
    {
        get
        {
            var r = Recipe;
            if (r.Hammer > 0.02f) return (HammerTip - Vector3.UnitX * 0.03f, Vector3.Normalize(new(1, 0.05f, 0.35f)));
            if (Seal) return (Skull + new Vector3(0, r.HeadSize * 0.10f, r.HeadSize * 0.15f), Vector3.Normalize(new(0.80f, 0.42f, 0.66f)));
            float u = HeadU * Mix(0.15f, 0.95f, r.EyeBack);
            var p = SwimPoint(u);
            float high = r.EyesHigh * SwimRadius(u);
            return (p + Vector3.UnitY * high * 0.75f, Vector3.Normalize(new(1, 0.10f + 0.9f * MathF.Max(0, r.EyesHigh - 0.55f), 0.16f)));
        }
    }
    public Vector3 HammerTip => SwimPoint(0.055f) + new Vector3(Recipe.Hammer, 0, -Recipe.Hammer * 0.16f);

    /// <summary>Lengths of the side fin along its front edge, and the directions along it and across it, towards the tail.</summary>
    public (Vector3 Out, Vector3 Back) FinFrame => Frame(Recipe.SideFinDroop, Recipe.SideFinSweep);

    /// <summary>The same for the hind flippers, which are swept back a little more.</summary>
    public (Vector3 Out, Vector3 Back) HindFrame => Frame(Recipe.SideFinDroop, MathF.Min(75, Recipe.SideFinSweep + 10));

    private static (Vector3, Vector3) Frame(float drooping, float swept)
    {
        float droop = Radians(drooping), sweep = Radians(swept);
        var along = new Vector3(MathF.Cos(droop) * MathF.Cos(sweep), -MathF.Sin(droop) * MathF.Cos(sweep), -MathF.Sin(sweep));
        return (along, Vector3.Normalize(-Vector3.UnitZ - along * Vector3.Dot(-Vector3.UnitZ, along)));
    }

    private List<Bone> SwimBones(AnimalRecipe r)
    {
        var bones = new List<Bone>();
        float neck = MathF.Min(HeadU, 0.42f), throat = Necked ? r.SeaNeck : neck; // where the head ends, and where the trunk begins
        int root = Add("Root", -1, Vector3.Zero), hips = Add("Hips", root, SwimPoint(MathF.Max(Middle, throat + 0.12f)));
        float middle = MathF.Max(Middle, throat + 0.12f), front = middle - 0.08f, rear = middle + 0.08f;
        // Towards the head every bone starts at its rear end, towards the tail at its front end.
        string[] ahead = Seal ? ["Spine", "Chest", "Neck", "Neck2"] : ["Chest"];
        var chain = new List<(int, float)>();
        int last = hips;
        for (int i = 0; i < ahead.Length; i++)
        {
            float from = Mix(front, throat, i / (float)ahead.Length), to = Mix(front, throat, (i + 1f) / ahead.Length);
            last = Add(ahead[i], last, SwimPoint(from));
            chain.Insert(0, (last, (from + to) / 2));
        }
        if (Necked)
        {
            int joints = Math.Clamp((int)MathF.Round((throat - neck) / 0.07f), 1, 6);
            for (int i = 0; i < joints; i++)
            {
                float from = Mix(throat, neck, i / (float)joints), to = Mix(throat, neck, (i + 1f) / joints);
                last = Add(i == 0 ? "Neck" : $"Neck{i + 1}", last, SwimPoint(from));
                chain.Insert(0, (last, (from + to) / 2));
            }
        }
        else if (Fish) _index["Neck"] = last;
        int head = Add("Head", last, SwimPoint(neck));
        chain.Insert(0, (head, neck * 0.55f));
        chain.Add((hips, middle));
        // A thin body bends in more places.
        int count = Seal ? 4 : r.Wriggle > 0.6f ? 10 : 5;
        last = hips;
        for (int i = 0; i < count; i++)
        {
            float from = Mix(rear, 1, i / (float)count), to = Mix(rear, 1, (i + 1f) / count);
            last = Add($"Tail{i + 1}", last, SwimPoint(from));
            chain.Add((last, (from + to) / 2));
        }
        TailCount = count;

        (HeadForward, HeadUp) = (Vector3.UnitZ, Vector3.UnitY);
        (ShoulderZ, HipZ) = (SwimZ(front), SwimZ(rear));
        if (Seal)
        {
            Skull = SwimPoint(neck) + new Vector3(0, r.HeadSize * 0.10f, r.HeadSize * 0.7f);
            Nose = new(0, Skull.Y - r.HeadSize * 0.30f + r.MuzzleThickness * 0.35f, 1);
            Gape = (Skull.Z + r.HeadSize * 0.25f, Nose.Y - r.MuzzleThickness * 0.62f);
        }
        else
        {
            Skull = SwimPoint(neck * 0.5f);
            Nose = Front + Vector3.UnitZ * r.MuzzleLength;
            float hinge = MathF.Max(0.01f, r.MouthSize) / 2;
            var at = SwimPoint(hinge);
            Gape = (at.Z, Mix(Front.Y - 0.004f, at.Y - SwimRadius(hinge) * 0.92f, r.MouthLow));
        }
        if (Jawed) Add("Jaw", head, new(0, Gape.Lip, Gape.Hinge));

        // Side fins: arm, middle and tip.
        if (r.SideFin > 0.02f || Ray)
        {
            float u = Ray ? 0.5f * (r.DiscFrom + r.TailFrom) : Seal ? r.Deepest - 0.04f : throat + 0.03f + r.SideFinWidth * 0.25f;
            var at = SwimPoint(u);
            float radius = SwimRadius(u), wide = radius * SwimFlat(u), low = Ray ? 0 : Seal ? 0.38f : 0.42f;
            var shoulder = at + new Vector3(wide * MathF.Sqrt(1 - low * low) * (Ray ? 0.5f : 0.82f), -radius * low, 0);
            var (along, _) = FinFrame;
            float length = Ray ? r.Disc - shoulder.X : r.SideFin;
            if (Ray) along = Vector3.UnitX;
            var line = new Vector3[FinBones + 1];
            for (int i = 0; i <= FinBones; i++) line[i] = shoulder + along * length * i / FinBones;
            // Hands lie on the ground.
            if (Seal) for (int i = 1; i <= FinBones; i++) line[i].Y = MathF.Max(line[i].Y, 0.022f);
            FinLine = line;
            foreach (int side in new[] { 1, -1 })
                for (int i = 0, parent = Ray ? hips : _index["Chest"]; i < FinBones; i++) parent = Add(Side($"Fin{i + 1}", side), parent, Flip(line[i], side));
        }
        if (Fish && r.HindFin > 0.02f)
        {
            var at = SwimPoint(r.HindPlace);
            float radius = SwimRadius(r.HindPlace);
            var hip = at + new Vector3(radius * SwimFlat(r.HindPlace) * 0.72f, -radius * 0.42f, 0);
            var (along, _) = HindFrame;
            PaddleLine = [.. Enumerable.Range(0, FinBones + 1).Select(i => hip + along * r.HindFin * i / FinBones)];
            int holds = chain.MinBy(c => MathF.Abs(c.Item2 - r.HindPlace)).Item1;
            foreach (int side in new[] { 1, -1 })
                for (int i = 0, parent = holds; i < FinBones; i++) parent = Add(Side($"Paddle{i + 1}", side), parent, Flip(PaddleLine[i], side));
        }
        int tail = _index[$"Tail{count}"];
        if (Fish)
        {
            int fin = Add("TailFin", tail, SwimPoint(1)), end = Add("TailEnd", fin, SwimPoint(1) - Vector3.UnitZ * r.TailFinLength * 0.5f);
            chain.Add((fin, 1 + r.TailFinLength * 0.12f));
            chain.Add((end, 1 + r.TailFinLength * 0.38f));
        }
        else
        {
            var from = SwimPoint(0.965f) + new Vector3(SwimRadius(0.965f) * 0.45f, 0, 0);
            var along = Vector3.Normalize(new Vector3(0.28f, 0, -1));
            HindLine = [from, from + along * r.TailFinLength * 0.45f, from + along * r.TailFinLength];
            foreach (int side in new[] { 1, -1 })
                Add(Side("HindEnd", side), Add(Side("Hind", side), tail, Flip(HindLine[0], side)), Flip(HindLine[1], side));
        }
        if (Fish && r.Puff > 0.02f)
        {
            // Bones that move apart when it swallows water, one for every eighth of a turn.
            foreach (string name in PuffBones) Add(name, hips, SwimPoint(0.45f));
        }
        if (Fish && r.Lamp > 0.02f)
        {
            int rod = Add("Rod", head, LampLine[0]);
            Add("Lamp", rod, LampLine[1]);
        }
        Chain = chain;
        return bones;

        int Add(string name, int parent, Vector3 position)
        {
            _index[name] = bones.Count;
            bones.Add(new Bone(name, parent, position));
            return bones.Count - 1;
        }
    }

    /// <summary>Bones between the hips and the tail fin.</summary>
    public int TailCount { get; private set; }

    /// <summary>An anglerfish's rod: from the forehead up and over the mouth, and the lamp at its end.</summary>
    internal Vector3[] LampLine
    {
        get
        {
            float u = HeadU * 0.55f, size = Recipe.Lamp;
            var root = SwimPoint(u) + Vector3.UnitY * SwimRadius(u) * 0.9f;
            return [root, root + new Vector3(0, 0.80f, 0.42f) * size, root + new Vector3(0, 0.78f, 0.95f) * size];
        }
    }

    internal static readonly string[] PuffBones = ["PuffUp", "PuffHighL", "PuffL", "PuffLowL", "PuffDown", "PuffLowR", "PuffR", "PuffHighR"];

    /// <summary>Shares skin that faces this way between the two nearest of those bones.</summary>
    internal void Puffed(Span<float> bones, Vector3 n, float share)
    {
        float turn = MathF.Atan2(n.X, n.Y) / MathF.Tau * 8;
        if (turn < 0) turn += 8;
        int first = (int)turn & 7, puff = _index["PuffUp"];
        bones[puff + first] += share * (1 - (turn - MathF.Floor(turn)));
        bones[puff + (first + 1 & 7)] += share * (turn - MathF.Floor(turn));
    }

    /// <summary>How far skin follows the bones that blow the body up: as a ball bulges.</summary>
    internal float PuffShare(float u) => 0.92f * MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((u - 0.47f) / 0.44f, 2)));

    private static float Mix(float a, float b, float t) => a + (b - a) * t;
}
