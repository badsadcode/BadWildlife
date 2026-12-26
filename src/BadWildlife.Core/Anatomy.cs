using System.Numerics;

namespace BadWildlife.Core;

/// <param name="Position">Joint position in the rest pose. All rest rotations are identity.</param>
public sealed record Bone(string Name, int Parent, Vector3 Position);

/// <summary>Indices of one leg's bones and the resting place of its toe.</summary>
/// <param name="Upper">Shoulder or hip joint. The chain is Upper, Lower, Shank, Foot.</param>
public sealed record Leg(string Name, bool Front, bool Left, int Upper, int Lower, int Shank, int Foot, Vector3 Toe);

/// <summary>One of the animal's tails: its bones from root to tip, and how it is turned away from the one the recipe describes.</summary>
/// <param name="Mirrored">On the left, with a twin on the right.</param>
public sealed record TailChain(int[] Bones, Quaternion Turn, bool Mirrored)
{
    public bool Central => !Mirrored;
}

/// <summary>
/// Where every joint sits, in units of shoulder height: x is the animal's left, y is up, z is forwards, the ground is y = 0.
/// Flesh, ears, coat and movement are all placed relative to this, so it is the only file that knows proportions.
/// </summary>
public sealed partial class Anatomy
{
    public AnimalRecipe Recipe { get; }
    public IReadOnlyList<Bone> Bones { get; }
    public IReadOnlyList<Leg> Legs { get; }
    /// <summary>Extra bones that carry the tips of long hair, by the bone they hang from. Empty if there is no hair or it does not sway.</summary>
    public IReadOnlyDictionary<int, int> FurBones { get; }

    public float ShoulderZ { get; private set; }
    public float HipZ { get; private set; }
    /// <summary>Unit vectors of the head: towards the nose, and towards the crown.</summary>
    public Vector3 HeadForward { get; private set; }
    public Vector3 HeadUp { get; private set; }
    public Vector3 Skull { get; private set; }
    public Vector3 Nose { get; private set; }
    /// <summary>The left of the two round pads a cat's whiskers grow from.</summary>
    public (Vector3 Center, float Radius) WhiskerPad
    {
        get
        {
            float tip = Recipe.MuzzleThickness * Recipe.MuzzleTaper;
            return (Nose - HeadForward * tip * 0.95f - HeadUp * tip * 0.38f + Vector3.UnitX * tip * 0.52f, tip * 0.80f);
        }
    }
    /// <summary>A bird's egg-shaped body: its middle, and the directions to the breast and to the back.</summary>
    public (Vector3 Center, Vector3 Ahead, Vector3 Above) Trunk { get; }
    public Vector3 TailRoot { get; }
    public Vector3 TailDirection { get; }

    /// <summary>No animal has more, so a viewer's shader can count on it.</summary>
    public const int MaxBones = 96;

    /// <summary>Tails in the middle and on the left. With an even number none is in the middle; those bones then only lead the others.</summary>
    public IReadOnlyList<TailChain> Tails { get; }
    /// <summary>Tails beside the middle one on both sides, by how far out they are.</summary>
    internal IReadOnlyList<(int[] Bones, Quaternion Turn, float Phase)> SideTails { get; }

    /// <summary>The wings of an animal that also has four legs; null if it has none.</summary>
    internal WingRig? Wings { get; }

    public bool Bird => Recipe.Body == BodyKind.Bird;
    /// <summary>A bird's tail is stiff and hangs on one bone.</summary>
    public int TailBones => Bird ? 1 : Snake ? SnakeTailBones : Frog ? FrogTailBones : Reptile ? ReptileTailBones : 4;
    public int this[string name] => _index[name];
    /// <summary>-1 if this kind of animal has no such bone.</summary>
    public int Find(string name) => _index.GetValueOrDefault(name, -1);
    private readonly Dictionary<string, int> _index = [];

    public Anatomy(AnimalRecipe r)
    {
        Recipe = r;
        var bones = new List<Bone>();
        if (Spider)
        {
            (Legs, Bones, Tails, SideTails, FurBones) = (SpiderBones(r, bones), bones, [], [], new Dictionary<int, int>());
            return;
        }
        if (Swimmer)
        {
            (Bones, Legs, Tails, SideTails, FurBones) = (SwimBones(r), [], [], [], new Dictionary<int, int>());
            return;
        }
        ShoulderZ = r.BodyLength / 2;
        HipZ = -r.BodyLength / 2;

        int root = Add("Root", -1, Vector3.Zero);
        var trunk = new Vector3(0, 1 - r.ChestDepth / 2, 0);
        float raised = Radians(r.Posture);
        Vector3 ahead = new(0, MathF.Sin(raised), MathF.Cos(raised)), above = new(0, ahead.Z, -ahead.Y);
        Trunk = (trunk, ahead, above);
        PlaceTrunk(r);
        int hips = Bird ? Add("Hips", root, trunk) : Reptile ? Add("Hips", root, HipMiddle) : Add("Hips", root, new(0, r.HipHeight - r.WaistDepth * 0.32f, HipZ));
        int spine = Bird || Snake ? hips : Reptile ? Add("Spine", hips, Vector3.Lerp(HipMiddle, ChestMiddle, 0.34f)) : Add("Spine", hips, new(0, (1 + r.HipHeight) / 2 - (r.ChestDepth + r.WaistDepth) * 0.15f + r.Arch, HipZ + r.BodyLength * 0.36f));
        int chest = Bird ? hips : Snake ? SnakeBody(r, hips, Add) : Reptile ? Add("Chest", spine, Vector3.Lerp(HipMiddle, ChestMiddle, 0.67f)) : Add("Chest", spine, new(0, 1 - r.ChestDepth * 0.32f + r.Arch * 0.5f, HipZ + r.BodyLength * 0.68f));

        float neckAngle = Radians(r.NeckAngle), headAngle = Radians(r.HeadAngle);
        var neckDirection = new Vector3(0, MathF.Sin(neckAngle), MathF.Cos(neckAngle));
        var neckBase = Dino || Turtle ? NeckAt(0) : Bird ? trunk + ahead * r.BodyLength * 0.34f + above * r.ChestDepth * 0.14f : Snake ? ChestMiddle : Reptile ? ChestMiddle + new Vector3(0, r.ChestDepth * 0.06f, r.ChestDepth * 0.30f) : new Vector3(0, 1 - r.ChestDepth * 0.30f, ShoulderZ + 0.05f);
        int neck = Add("Neck", chest, neckBase);
        int neck2 = Add("Neck2", neck, Snake ? SnakeAt(ShoulderZ + r.NeckLength * 0.5f) : Dino || Turtle ? NeckAt(1f / NeckBones) : neckBase + neckDirection * r.NeckLength * 0.52f - new Vector3(0, neckDirection.Z, -neckDirection.Y) * r.NeckDip);
        for (int i = 2; i < NeckBones; i++) neck2 = Add(NeckBone(i), neck2, NeckAt(i / (float)NeckBones));
        var headJoint = Snake ? SnakePoint(0) : Dino || Turtle ? NeckAt(1) : neckBase + neckDirection * r.NeckLength;
        int head = Add("Head", neck2, headJoint);
        HeadForward = new Vector3(0, -MathF.Sin(headAngle), MathF.Cos(headAngle));
        HeadUp = new Vector3(0, MathF.Cos(headAngle), MathF.Sin(headAngle));
        Skull = headJoint + HeadForward * r.HeadSize * 0.4f + HeadUp * r.HeadSize * 0.1f;
        Nose = Bird ? Skull + HeadForward * (r.HeadSize * 0.8f + r.MuzzleLength) - HeadUp * (r.HeadSize * 0.12f + r.MuzzleLength * 0.12f) : Reptile ? HeadPoint(0, Mouth.Height + r.MuzzleThickness * r.MuzzleTaper * 0.6f, r.HeadSize * 0.7f + r.MuzzleLength) : Skull + HeadForward * (r.HeadSize * 0.7f + r.MuzzleLength) - HeadUp * r.HeadSize * 0.3f;
        if (r.Trunked)
        {
            _proboscis = Proboscis(r);
            for (int i = 0, last = head; i < TrunkBones; i++) last = Add($"Trunk{i + 1}", last, TrunkPoint(i / (float)TrunkBones));
        }
        if (Reptile)
        {
            Add("Jaw", head, HeadPoint(0, Mouth.Height, Mouth.Hinge));
            if (Snake && r.Fangs > 0.005f) Add("Fangs", head, HeadPoint(0, Mouth.Height, FangsAhead));
            Add("TongueTip", Add("Tongue", Lure ? this["Jaw"] : head, HeadPoint(0, Mouth.Height, r.HeadSize * 0.25f)), HeadPoint(0, Mouth.Height, r.HeadSize * 0.45f + r.MuzzleLength * 0.45f));
            for (int i = 0; i < FrillRibs && r.Frill > 0.02f; i++)
                for (int side = 1; side >= -1; side -= 2) Add(Side($"Frill{i + 1}", side), head, Flip(FrillRib(i).At, side));
        }
        if (Frog && r.VocalSac > 0.02f) Add("Sac", chest, Sac.At);
        if (r.Crows) Add("Jaw", head, Skull + HeadForward * r.HeadSize * 0.55f - HeadUp * r.HeadSize * 0.12f);
        var (back, top) = MathF.SinCos(r.EarSet * 1.2f);
        for (int side = 1; side >= -1 && !Bird && !Reptile; side -= 2)
            Add(Side("Ear", side), head, r.EarFlap > 0.05f ? Skull + HeadUp * r.HeadSize * 0.15f - HeadForward * r.HeadSize * 0.25f + Vector3.UnitX * side * r.HeadSize * 0.70f : Skull + HeadUp * r.HeadSize * (0.66f * top - 0.12f * back) - HeadForward * r.HeadSize * (0.12f * top + 0.66f * back) + Vector3.UnitX * side * r.HeadSize * 0.52f);

        float droop = Radians(r.TailAngle);
        TailDirection = new Vector3(0, -MathF.Sin(droop), -MathF.Cos(droop));
        TailRoot = Bird ? trunk - ahead * r.BodyLength * 0.46f + above * r.ChestDepth * 0.10f : Snake ? HipMiddle : Turtle ? TurtleTailRoot : Reptile ? HipMiddle - Vector3.UnitZ * r.WaistDepth * 0.2f : new Vector3(0, r.HipHeight - r.WaistDepth * 0.27f, HipZ - r.WaistDepth * 0.38f);
        if (Reptile) _tail = Snake ? SnakeTail() : ReptileTail(r);
        // A tail with something heavy at its end is carried clear of the ground.
        float end = MathF.Max(MathF.Max(r.TailClub * 1.8f, r.TailSpikes * 0.6f), r.TailFin * 0.9f);
        for (; !Bird && !Reptile && end > 0.01f && droop > -1 && Enumerable.Range(1, 8).Min(i => TailPoint(i / 8f).Y) < end + 0.08f; TailDirection = new Vector3(0, -MathF.Sin(droop), -MathF.Cos(droop))) droop -= 0.03f;
        int previous = hips;
        for (int i = 0; i < TailBones; i++) previous = Add($"Tail{i + 1}", previous, TailPoint(i / (float)TailBones));
        int count = Bird || Reptile ? 1 : r.Tails;
        var tails = new List<TailChain>();
        var beside = new List<(int[], Quaternion, float)>();
        if (count % 2 == 1) tails.Add(new([.. Enumerable.Range(1, TailBones).Select(i => _index[$"Tail{i}"])], Quaternion.Identity, false));
        var fan = Vector3.Cross(TailDirection, Vector3.UnitX); // spreads them out like a hand
        if (fan.Y + fan.Z < 0) fan = -fan;
        float step = Radians(MathF.Min(r.TailSplay, 200f / count));
        for (int pair = 0; pair < count / 2; pair++)
            for (int side = 1; side >= -1; side -= 2)
            {
                float angle = step * (pair + (count % 2 == 1 ? 1 : 0.5f));
                var turn = Quaternion.CreateFromAxisAngle(fan, angle);
                if (Vector3.Transform(TailDirection, turn).X * side < 0) turn = Quaternion.Conjugate(turn);
                var chain = new int[TailBones];
                int last = hips;
                for (int i = 0; i < TailBones; i++) chain[i] = last = Add(Side($"Tail{(char)('A' + pair)}{i + 1}", side), last, TailRoot + Vector3.Transform(TailPoint(i / (float)TailBones) - TailRoot, turn));
                beside.Add((chain, turn, side * (pair + 1) * 0.07f));
                if (side > 0) tails.Add(new(chain, turn, true));
            }
        (Tails, SideTails) = (tails, beside);

        var legs = new List<Leg>();
        if (Bird)
        {
            for (int side = 1; side >= -1; side -= 2)
            {
                var shoulder = Flip(trunk + ahead * r.BodyLength * 0.24f + above * r.ChestDepth * 0.22f + Vector3.UnitX * r.ChestWidth * 0.40f, side);
                int wing = Add(Side("Wing", side), hips, shoulder);
                if (r.Flies)
                {
                    // The hand is the outer half of the wing; the quills slide out of both halves when it opens.
                    var wrist = shoulder - ahead * r.WingLength * Wrist;
                    Add(Side("Quills", side), wing, shoulder);
                    Add(Side("HandQuills", side), Add(Side("Hand", side), wing, wrist), wrist);
                }
                float x = r.ChestWidth * 0.25f, low = r.LegThickness * 0.55f;
                var hip = new Vector3(x, trunk.Y - r.ChestDepth * 0.08f, -r.BodyLength * 0.05f);
                var foot = new Vector3(x, low, r.HindSet);
                var ankle = new Vector3(x, r.HockHeight, foot.Z - r.HockBack);
                AddLeg("Hind", side, hips, hip, Bend(hip, ankle, 0.45f, r.KneeBend, 1), ankle, foot, new Vector3(0, -low, r.FootSize * 1.35f));
            }
            // Draws the belly up in flight, or a bird would fly as the egg it stands as.
            if (r.Flies) Add("Keel", hips, trunk - above * r.ChestDepth * 0.5f);
            FurBones = new Dictionary<int, int>();
            (Bones, Legs) = (bones, legs);
            return;
        }
        if (Reptile)
        {
            if (Snake) FinishSnake(r, bones, (name, parent, at) => Add(name, parent, at)); else if (Frog) FrogLimbs(r, hips, chest, AddLeg); else if (Dino) DinoLimbs(r, hips, chest, Add, AddLeg); else Limbs(r, hips, chest, AddLeg);
            FurBones = new Dictionary<int, int>();
            (Bones, Legs) = (bones, legs);
            return;
        }
        var (ball, tiptoe) = r.Foot switch { FootKind.Hoof => (r.FootSize * 1.9f, r.FootSize * 1.0f), FootKind.Pad => (r.FootSize * 1.0f, r.FootSize * 0.7f), _ => (r.FootSize * 0.62f, r.FootSize * 1.25f) };
        var toe = new Vector3(0, -ball, tiptoe);
        if (Bat) BatLegs(r, hips, AddLeg);
        foreach (int side in Bat ? Array.Empty<int>() : [1, -1])
        {
            float x = r.ChestWidth * 0.5f * 0.62f;
            var blade = new Vector3(x * 0.7f, 1 - r.ChestDepth * 0.2f, ShoulderZ - 0.05f);
            var shoulder = new Vector3(x, 1 - r.ChestDepth * 0.62f, ShoulderZ + 0.06f);
            var wrist = new Vector3(x * 0.92f, r.WristHeight, ShoulderZ + 0.01f);
            var elbow = Bend(shoulder, wrist, 0.44f, r.ElbowBend, -1);
            var foot = new Vector3(x * 0.92f, ball, wrist.Z + 0.005f);
            AddLeg("Front", side, Add(Side("Shoulder", side), chest, Flip(blade, side)), shoulder, elbow, wrist, foot, toe);

            x = r.HipWidth * 0.5f * 0.56f;
            var hip = new Vector3(x, r.HipHeight - r.WaistDepth * 0.42f, HipZ);
            foot = new Vector3(x, ball, HipZ + r.HindSet + r.HockBack * 0.6f);
            var hock = new Vector3(x, r.HockHeight, foot.Z - r.HockBack);
            AddLeg("Hind", side, hips, hip, Bend(hip, hock, 0.47f, r.KneeBend, 1), hock, foot, toe);
        }

        var fur = new Dictionary<int, int>();
        if (r.FurSway > 0.01f && r.FurShare > 0 && r.SwingingHair > 0.005f)
        {
            bool tufts = r.FurLength > 0.005f;
            bool front = tufts && MathF.Max(MathF.Max(r.NeckFur, r.NeckCrest), MathF.Max(r.BackFur, r.BodyFur)) > 0.02f || MathF.Max(r.ManeLength, r.LionMane) > 0.02f, rear = tufts && MathF.Max(r.BellyFur, MathF.Max(r.BackFur, r.BodyFur)) > 0.02f;
            if (rear) { Hair(hips, bones[hips].Position); Hair(spine, bones[spine].Position); }
            if (front || rear) Hair(chest, new(0, 1 - r.ChestDepth * 0.55f, ShoulderZ));
            if (front) { Hair(neck, (neckBase + bones[neck2].Position) / 2); Hair(neck2, (bones[neck2].Position + headJoint) / 2); Hair(head, Skull); }
        }
        void Hair(int parent, Vector3 at) => fur[parent] = Add("Fur" + bones[parent].Name, parent, at);
        if (r.Winged)
        {
            Wings = new WingRig(r);
            for (int side = 1; side >= -1; side -= 2)
            {
                int first = bones.Count;
                foreach (var (name, parent, at) in Wings.Bones()) Add(Side(name, side), parent < 0 ? chest : first + parent, Flip(at, side));
            }
        }
        if (Bat)
        {
            Arms = new BatWing(r);
            for (int side = 1; side >= -1; side -= 2)
                for (int i = 0, first = bones.Count; i < BatWing.Names.Length; i++) Add(Side(BatWing.Names[i], side), BatWing.Parents[i] < 0 ? chest : first + BatWing.Parents[i], Flip(Arms.At[i], side));
            Bones = bones;
            var skin = BatWing.Skin.Select((_, i) => WingSkin(i, legs[0].Shank)).ToArray();
            for (int side = 1; side >= -1; side -= 2)
                for (int i = 0; i < skin.Length; i++) Add(Side(BatWing.Skin[i], side), chest, Flip(skin[i], side));
        }
        FurBones = fur;
        Bones = bones;
        Legs = legs;

        void AddLeg(string name, int side, int parent, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toe)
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

    /// <summary>Joints of an elephant's trunk, called Trunk1 and so on.</summary>
    public const int TrunkBones = 6;
    private const int TrunkSteps = 48;
    private readonly Vector3[] _proboscis = [];

    /// <summary>A point along the hanging trunk, from the face to its tip.</summary>
    public Vector3 TrunkPoint(float t)
    {
        float at = Math.Clamp(t, 0, 1) * TrunkSteps;
        int low = Math.Min((int)at, TrunkSteps - 1);
        return Vector3.Lerp(_proboscis[low], _proboscis[low + 1], at - low);
    }

    public float TrunkRadius(float t) => Recipe.TrunkThickness * (1 - 0.66f * MathF.Pow(t, 0.75f));

    /// <summary>Leaves the face in its direction, hangs down and turns ahead at the end. Shorter than asked for if it would reach the ground.</summary>
    private Vector3[] Proboscis(AnimalRecipe r)
    {
        var points = new Vector3[TrunkSteps + 1];
        float length = r.TrunkLength, start = Radians(90 - r.HeadAngle);
        while (true)
        {
            points[0] = Nose - HeadForward * r.MuzzleThickness * 0.8f;
            for (int i = 0; i < TrunkSteps; i++)
            {
                float t = (i + 0.5f) / TrunkSteps;
                // From straight down, positive ahead.
                float angle = start * (1 - Coat.Smooth(0, 0.42f, t)) - 0.10f * Coat.Smooth(0.2f, 0.6f, t) + 0.75f * Coat.Smooth(0.74f, 1, t);
                points[i + 1] = points[i] + new Vector3(0, -MathF.Cos(angle), MathF.Sin(angle)) * length / TrunkSteps;
            }
            if (points.Min(p => p.Y) > 0.09f || length < 0.06f) return points;
            length *= 0.97f;
        }
    }

    /// <summary>Where a wing bends, as a share of its length.</summary>
    public const float Wrist = 0.45f;

    /// <summary>How far a point of a bird's trunk follows the keel: not at all at the back, all the way at the belly, so that the body gets shallower as a whole.</summary>
    public float KeelShare(Vector3 p) => Math.Clamp(0.45f - Vector3.Dot(p - Trunk.Center, Trunk.Above) / Recipe.ChestDepth * 1.1f, 0, 1);

    /// <summary>A point along the resting tail, which curls slightly back up towards its end.</summary>
    public Vector3 TailPoint(float t)
    {
        if (Reptile) return ReptileTailPoint(t);
        var up = new Vector3(0, -TailDirection.Z, TailDirection.Y); // perpendicular, upwards for a level tail
        float along = t, rise = 0, bend = Radians(Recipe.TailCurl);
        if (MathF.Abs(bend) > 0.01f) (along, rise) = (MathF.Sin(bend * t) / bend, (1 - MathF.Cos(bend * t)) / bend);
        // A full turn drifts sideways, or it would run into itself. Fur is mirrored, so a furry tail has to stay in the middle.
        var aside = Recipe.TailFur > 0.02f ? default : Vector3.UnitX * MathF.Max(0, MathF.Abs(bend) / MathF.Tau - 0.6f) * 0.14f * t;
        return TailRoot + (TailDirection * along + up * (rise + t * t * 0.16f) + aside) * Recipe.TailLength;
    }

    public Vector3 TailPoint(float t, TailChain tail) => tail.Central ? TailPoint(t) : TailRoot + Vector3.Transform(TailPoint(t) - TailRoot, tail.Turn);

    public float TailRadius(float t)
    {
        if (Reptile) return ReptileTailRadius(t);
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
    internal static Vector3 Flip(Vector3 v, int side) => v with { X = v.X * side };
    private static float Radians(float degrees) => degrees * MathF.PI / 180;
}
