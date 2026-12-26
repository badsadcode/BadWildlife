using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Bone transforms at one moment, relative to each bone's parent.</summary>
public sealed class Pose(int bones)
{
    public Quaternion[] Rotations { get; } = [.. Enumerable.Repeat(Quaternion.Identity, bones)];
    public Vector3[] Translations { get; } = new Vector3[bones];
}

/// <summary>A movement, sampled at even steps. If it loops, the first and last frames are the same pose.</summary>
/// <param name="Speed">Metres per second the animal must travel for its feet to stay planted. The clip itself stays in place.</param>
/// <param name="Contact">Seconds until the moment that matters: the feet leave the ground or come down on it, or an attack hits.</param>
public sealed record Clip(string Name, float Duration, float Speed, IReadOnlyList<Pose> Frames, bool Loops = true, float? Contact = null);

public static partial class Motion
{
    /// <summary>Every movement there is; each animal has those it can do.</summary>
    public static IReadOnlyList<string> ClipNames { get; } = ["Idle", "Walk", "Trot", "Run", "Eat", "Look", "Attack", "DeathRoll", "Hide", "Hidden", "Emerge", "OnBack", "Crawl", "Swim", "Trumpet", "Croak", "Bark", "Roar", "Dash", "Leap", "Flop", "Roost", "Dangle", "Flap", "TakeOff", "Fly", "Glide", "Land", "Crow", "Death"];

    private const float FramesPerSecond = 30;
    /// <summary>Standing around is slow, and those clips are long; fewer keys keep the files small.</summary>
    private const float CalmFramesPerSecond = 16;
    private const float Gravity = 9.81f;

    /// <summary>The recipe for a way of moving. Times are shares of the cycle, lengths are leg lengths, angles are radians.</summary>
    private sealed record Gait
    {
        /// <summary>When each foot lands: front left, hind left, front right, hind right.</summary>
        public required float[] Beat { get; init; }
        /// <summary>How long a foot stays planted.</summary>
        public float FrontGround { get; init; }
        public float HindGround { get; init; }
        /// <summary>Distance covered per cycle.</summary>
        public float Stride { get; init; }
        /// <summary>Speed² over gravity and leg length: animals of any size change gait at the same value.</summary>
        public float Froude { get; init; }
        public float Lift { get; init; }
        public float Crouch { get; init; }
        /// <summary>Rise and fall of the body, highest at <see cref="BouncePhase"/>.</summary>
        public float Bounce { get; init; }
        public float BouncePhase { get; init; }
        /// <summary>Rocking, nose lowest at <see cref="PitchPhase"/>, which should be while the front feet are down.</summary>
        public float Pitch { get; init; }
        public float PitchPhase { get; init; }
        /// <summary>Bending of the back, rounded most half a cycle away from <see cref="FlexPhase"/>.</summary>
        public float Flex { get; init; }
        public float FlexPhase { get; init; }
        public float Nod { get; init; }
        /// <summary>The body rises and falls twice per cycle, once for each pair of legs.</summary>
        public bool Paired { get; init; }
        /// <summary>Has a moment with no foot on the ground, so the body moves once per cycle instead of twice.</summary>
        public bool Aerial { get; init; }
    }

    public static IReadOnlyList<Clip> Build(Anatomy a, AnimalMesh body)
    {
        if (a.Bird) return BuildBird(a, body);
        if (a.Snake) return BuildSnake(a);
        if (a.Bat) return BuildBat(a, body);
        if (a.Spider) return BuildSpider(a, body);
        if (a.Fish) return BuildFish(a, body);
        if (a.Seal) return BuildSeal(a, body);
        if (a.Frog) return BuildFrog(a, body);
        if (a.Dino) return BuildDino(a, body);
        if (a.Reptile) return BuildReptile(a, body);
        bool hop = a.Recipe.Gait == GaitKind.Hop;
        // Walk: lateral sequence, hind foot leading the front foot of the same side by a quarter.
        // Run: gallop, hind pair then front pair, with a gathered flight in between.
        var walk = hop
            ? new Gait { Beat = [0.50f, 0.02f, 0.57f, 0f], HindGround = 0.46f, FrontGround = 0.24f, Stride = 1.15f, Froude = 0.13f, Lift = 0.20f, Crouch = 0.03f, Bounce = 0.05f, BouncePhase = 0.42f, Pitch = 0.13f, PitchPhase = 0.66f, Flex = 0.16f, FlexPhase = 0.55f, Nod = 0.5f, Aerial = true }
            : new Gait { Beat = [0.25f, 0f, 0.75f, 0.5f], HindGround = 0.64f, FrontGround = 0.62f, Stride = 1.05f, Froude = 0.09f, Lift = 0.12f, Crouch = 0.035f, Bounce = 0.010f, Pitch = 0.008f, PitchPhase = 0.18f, Nod = 1 };
        // Trot: diagonal pairs, with a short flight between them.
        var trot = new Gait { Beat = [0f, 0.5f, 0.5f, 0f], HindGround = 0.41f, FrontGround = 0.41f, Stride = 1.75f, Froude = 0.62f, Lift = 0.17f, Crouch = 0.055f, Bounce = 0.018f, BouncePhase = 0.455f, Pitch = 0.010f, PitchPhase = 0.2f, Nod = 0.35f, Aerial = true, Paired = true };
        var run = hop
            ? new Gait { Beat = [0.44f, 0.02f, 0.50f, 0f], HindGround = 0.28f, FrontGround = 0.14f, Stride = 2.8f, Froude = 1.7f, Lift = 0.28f, Crouch = 0.02f, Bounce = 0.09f, BouncePhase = 0.36f, Pitch = 0.20f, PitchPhase = 0.58f, Flex = 0.32f, FlexPhase = 0.52f, Nod = 0.6f, Aerial = true }
            : new Gait { Beat = [0.42f, 0f, 0.53f, 0.10f], HindGround = 0.27f, FrontGround = 0.24f, Stride = 2.7f, Froude = 2.6f, Lift = 0.24f, Crouch = 0.07f, Bounce = 0.05f, BouncePhase = 0.93f, Pitch = 0.08f, PitchPhase = 0.58f, Flex = 0.24f, FlexPhase = 0.45f, Nod = 0.7f, Aerial = true };
        bool amble = a.Recipe.Gait == GaitKind.Amble;
        // Too heavy to leave the ground: the walk's order of steps, only quicker and longer.
        if (amble) run = walk with { HindGround = 0.50f, FrontGround = 0.48f, Stride = 1.45f, Froude = 0.55f, Lift = 0.13f, Crouch = 0.05f, Bounce = 0.014f };
        return [Idle(a), Move(a, "Walk", walk), .. hop || amble ? Array.Empty<Clip>() : [Move(a, "Trot", trot)], Move(a, "Run", run), a.Recipe.Trunked ? TrunkEat(a) : Eat(a), Look(a), Attack(a), .. a.Recipe.Trumpets ? [Trumpet(a)] : Array.Empty<Clip>(), .. a.Wings is null ? Array.Empty<Clip>() : BeastWings(a), Die(a, body)];
    }

    private static float LegLength(Anatomy a) => (a[a.Legs[0].Upper].Y + a[a.Legs[1].Upper].Y) / 2;

    // ---------------------------------------------------------------- clips

    private static Clip Move(Anatomy a, string name, Gait g)
    {
        var r = a.Recipe;
        float leg = LegLength(a);
        float stride = g.Stride * leg * r.StrideLength; // shoulder heights
        float speed = MathF.Sqrt(g.Froude * Gravity * leg * r.Size) * MathF.Sqrt(r.StrideLength); // metres per second
        float duration = stride * r.Size / speed;
        int rises = g.Aerial && !g.Paired ? 1 : 2;
        float rush = g.Paired ? 0.35f : g.Aerial ? 1 : 0; // how much the animal stretches out
        return Sample(a, name, duration, speed, t =>
        {
            var body = new Body();
            float bounce = MathF.Cos((t - g.BouncePhase) * MathF.Tau * rises);
            body.Lift = (bounce * g.Bounce - g.Crouch) * leg;
            body.Pitch = MathF.Cos((t - g.PitchPhase) * MathF.Tau * rises) * g.Pitch;
            float flex = MathF.Cos((t - g.FlexPhase) * MathF.Tau) * g.Flex * r.SpineFlex;
            body.Flex = flex;
            if (!g.Aerial)
            {
                body.Sway = MathF.Sin((t + 0.08f) * MathF.Tau) * 0.012f;
                body.Yaw = MathF.Sin((t + 0.2f) * MathF.Tau) * 0.035f;
            }
            // The head stays level and nods a little: twice per walk or trot cycle, once per bound.
            body.Head = -body.Pitch * 0.7f + MathF.Cos((t - 0.3f) * MathF.Tau * rises) * 0.045f * g.Nod;
            body.NeckReach = 0.03f + 0.09f * rush;
            body.TailLift = 0.1f + 0.45f * rush;
            body.TailSwing = MathF.Sin(t * MathF.Tau) * (0.13f - 0.08f * rush);
            body.TailWave = MathF.Sin((t - 0.2f) * MathF.Tau * (g.Paired ? 2 : 1)) * (0.02f + 0.14f * rush);
            body.EarBack = 0.06f + rush * (0.29f + 0.08f * bounce);
            body.EarFlick = 0;
            body.TrunkSwing = MathF.Sin((t - 0.12f) * MathF.Tau) * 0.16f;
            body.TrunkCurl = 0.10f + 0.07f * MathF.Sin((t - 0.2f) * MathF.Tau * 2);
            body.EarFan = 0.12f + 0.10f * MathF.Sin((t - 0.1f) * MathF.Tau * 2);

            var feet = new Foot[4];
            for (int i = 0; i < 4; i++)
            {
                var side = a.Legs[i];
                float phase = Wrap(t - g.Beat[i]);
                float ground = side.Front ? g.FrontGround : g.HindGround;
                feet[i] = Step(side, phase, ground, g.Aerial, stride * ground, leg * g.Lift * r.StepHeight);
            }
            return Solve(a, body, feet);
        });
    }

    /// <summary>Planted: the toe moves back at exactly the ground's speed. In the air: it swings forward and meets the ground at that same speed.</summary>
    private static Foot Step(Leg leg, float phase, float ground, bool fast, float travel, float lift)
    {
        float reach = leg.Front ? -0.07f : -0.04f; // feet push back further than they reach ahead
        if (phase < ground)
        {
            float s = phase / ground;
            float push = Ease((s - 0.62f) / 0.38f);
            return new Foot(new Vector3(0, 0, travel * (0.5f + reach - s)), push * (fast ? 0.75f : 0.5f), 0);
        }
        else
        {
            float air = 1 - ground, s = (phase - ground) / air;
            float slope = -travel / ground * air; // ground speed, per unit of s
            float z = Hermite(-0.5f * travel, slope, 0.5f * travel, slope, s) + reach * travel;
            float height = MathF.Sin(MathF.PI * MathF.Pow(s, 0.8f));
            float peel = fast ? 0.75f : 0.5f;
            float roll = peel * (1 - Ease(s / 0.30f)) + 0.85f * MathF.Sin(MathF.PI * Math.Clamp(s / 0.85f, 0, 1)) * (1 - s * 0.6f);
            float unfold = 1 - Ease((s - 0.55f) / 0.45f); // straight in good time, so that the knee does not snap open on landing
            float fold = MathF.Sin(MathF.PI * MathF.Pow(s, 0.75f)) * (0.35f + 0.65f * unfold) * (leg.Front ? 1.05f : 0.55f) * (fast ? 1.1f : 0.75f);
            return new Foot(new Vector3(0, height * height * lift, z), roll, fold);
        }
    }

    private static Clip Idle(Anatomy a)
    {
        var r = a.Recipe;
        float breath = Math.Clamp(1.6f * MathF.Pow(r.Size, 0.3f), 0.7f, 2.2f); // seconds; small animals breathe faster
        int breaths = (int)MathF.Round(6 / breath);
        return Sample(a, "Idle", breaths * breath, 0, t =>
        {
            float b = MathF.Sin(t * MathF.Tau * breaths);
            var body = new Body
            {
                Lift = -0.006f + b * 0.004f,
                Sway = MathF.Sin(t * MathF.Tau) * 0.010f,
                Flex = b * 0.010f,
                Head = b * 0.012f + Bump(t, 0.62f, 0.14f) * 0.10f,
                Look = Bump(t, 0.24f, 0.17f) * 0.20f - Bump(t, 0.66f, 0.17f) * 0.16f,
                TailSwing = MathF.Sin(t * MathF.Tau * 2) * 0.10f,
                TailWave = MathF.Sin(t * MathF.Tau) * 0.03f,
                EarFlick = Bump(t, 0.46f, 0.03f) * 0.5f + Bump(t, 0.53f, 0.03f) * 0.35f,
                EarBack = Bump(t, 0.85f, 0.08f) * 0.3f,
                TrunkSwing = MathF.Sin(t * MathF.Tau * 2) * 0.10f,
                TrunkCurl = Bump(t, 0.40f, 0.16f) * 0.7f + Bump(t, 0.80f, 0.13f) * 0.45f,
                EarFan = Fanning(t, 0.12f) + Fanning(t, 0.58f),
            };
            return Solve(a, body, new Foot[4]);
        });
    }

    /// <summary>Head on the ground, tearing and chewing. Each animal finds its own way down: first the neck, then shoulders and head reach further, and only then the front legs give.</summary>
    private static Clip Eat(Anatomy a)
    {
        var r = a.Recipe;
        const float Clearance = 0.015f, Reach = 1.8f;
        float low = 0, high = 2.8f;
        for (int i = 0; i < 16; i++)
        {
            float middle = (low + high) / 2;
            if (Muzzle(middle) > Clearance) low = middle; else high = middle;
        }
        float down = low;

        float chew = Math.Clamp(0.55f * MathF.Pow(r.Size, 0.25f), 0.25f, 0.7f); // seconds per bite
        int bites = Math.Max(6, (int)MathF.Round(5 / chew));
        return Sample(a, "Eat", bites * chew, 0, t =>
        {
            var body = Graze(down);
            float tug = Bump(t, 0.22f, 0.05f) + Bump(t, 0.52f, 0.05f) + Bump(t, 0.83f, 0.05f);
            float bite = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * bites);
            body.HeadBend -= bite * 0.045f + tug * 0.14f;
            body.NeckBend -= bite * 0.008f + tug * 0.06f;
            body.NeckSwing = MathF.Sin(t * MathF.Tau) * 0.16f;
            body.Sway = MathF.Sin(t * MathF.Tau) * 0.008f;
            body.TailSwing = MathF.Sin(t * MathF.Tau * 3) * 0.14f;
            body.EarBack = 0.12f;
            body.EarFlick = Bump(t, 0.36f, 0.025f) * 0.5f + Bump(t, 0.68f, 0.025f) * 0.4f;
            return Solve(a, body, Stance(down));
        });

        // One front foot a little ahead of the other, as grazing animals stand.
        Foot[] Stance(float s)
        {
            float wide = 1 + 0.9f * MathF.Max(0, s - Reach);
            return [.. a.Legs.Select(l => new Foot(l.Front ? new Vector3(0, 0, (l.Left ? 0.08f : -0.05f) * wide) : default, 0, 0))];
        }

        Body Graze(float s)
        {
            // The shoulders sink first, so that back, withers and neck make one line; the neck does the rest.
            float crouch = MathF.Max(0, s - Reach), more = Math.Clamp(s - 1, 0, Reach - 1), stoop = MathF.Min(s, 1) * 0.16f + more * 0.22f + crouch * 0.12f;
            float neck = MathF.Min(s, 1) * (r.NeckAngle + 64) * MathF.PI / 180 + more * 0.45f + crouch * 0.30f - stoop;
            float head = MathF.Min(s, 1) * (62 - r.HeadAngle) * MathF.PI / 180 + more * 0.35f + crouch * 0.15f - stoop;
            return new Body { Pitch = crouch * 0.24f, Lift = -0.01f - crouch * 0.10f, Stoop = stoop, NeckBend = neck * 0.56f, Neck2Bend = neck * 0.44f, HeadBend = head - neck };
        }

        float Muzzle(float s)
        {
            int head = a["Head"];
            var world = World(a, Solve(a, Graze(s), Stance(s)))[head];
            // The nose, and the chin below it.
            var tip = a.Nose - a[head];
            return MathF.Min(Vector3.Transform(tip, world).Y, Vector3.Transform(tip - a.HeadUp * r.MuzzleThickness, world).Y) - r.MuzzleThickness * 0.35f;
        }
    }

    /// <summary>Head up and ears forward: a long look to one side, then to the other.</summary>
    private static Clip Look(Anatomy a)
    {
        float duration = Math.Clamp(5.5f * MathF.Pow(a.Recipe.Size, 0.15f), 4, 6.5f);
        int breaths = 4;
        return Sample(a, "Look", duration, 0, t =>
        {
            float left = Hold(t, 0.06f, 0.42f, 0.09f), right = Hold(t, 0.44f, 0.86f, 0.11f), alert = Hold(t, 0.0f, 0.98f, 0.12f);
            float breath = MathF.Sin(t * MathF.Tau * breaths);
            return Solve(a, new Body
            {
                Lift = breath * 0.003f - 0.004f,
                Flex = breath * 0.008f,
                Sway = (left - right) * 0.008f,
                Yaw = (left - right) * 0.03f,
                Look = left * 0.95f - right * 0.85f + Bump(t, 0.31f, 0.06f) * 0.12f,
                NeckReach = -0.13f * alert,
                Head = -0.03f * alert + breath * 0.006f,
                EarBack = -0.12f * alert,
                EarFlick = Bump(t, 0.24f, 0.03f) * 0.4f + Bump(t, 0.66f, 0.03f) * 0.4f,
                TailSwing = MathF.Sin(t * MathF.Tau * 2) * 0.05f,
                EarFan = 0.75f * alert,
                TrunkCurl = 0.5f * alert + 0.1f * breath,
            }, new Foot[4]);
        });
    }

    private static Clip Die(Anatomy a, AnimalMesh body)
    {
        var death = new Death(a, body);
        return Sample(a, "Death", death.Duration, 0, death.Build(buckle => Solve(a, new Body
        {
            Lift = -0.15f * buckle * LegLength(a) / 0.7f,
            Pitch = 0.12f * buckle,
            Head = 0.35f * buckle,
            EarBack = 0.4f * buckle,
        }, new Foot[4])), loops: false);
    }

    private static Clip Sample(Anatomy a, string name, float duration, float speed, Func<float, Pose> pose, bool loops = true, bool lively = false, float rate = FramesPerSecond)
    {
        int count = Math.Max(24, (int)MathF.Ceiling(duration * (loops && speed == 0 && !lively ? CalmFramesPerSecond : rate)));
        var frames = Enumerable.Range(0, loops ? count : count + 1).Select(i => pose(i / (float)count)).ToList();
        Sway.Apply(a, frames, duration, speed, loops);
        // Tails beside the middle one do what it does, each a moment earlier or later.
        if (loops)
            foreach (var (bones, turn, phase) in a.SideTails)
                for (int f = 0; f < count; f++)
                    for (int i = 0; i < bones.Length; i++)
                    {
                        int from = i == 0 ? f : (int)MathF.Round(f + phase * count + count) % count;
                        frames[f].Rotations[bones[i]] = turn * frames[from].Rotations[a[$"Tail{i + 1}"]] * Quaternion.Conjugate(turn);
                    }
        foreach (var frame in frames)
            for (int b = 0; b < a.Bones.Count; b++) frame.Rotations[b] = Quaternion.Normalize(frame.Rotations[b]);
        if (loops) frames.Add(frames[0]);
        for (int f = 1; f < frames.Count; f++) // neighbouring keys must take the short way round
            for (int b = 0; b < a.Bones.Count; b++)
                if ((!loops || f < frames.Count - 1) && Quaternion.Dot(frames[f].Rotations[b], frames[f - 1].Rotations[b]) < 0) frames[f].Rotations[b] = -frames[f].Rotations[b];
        return new Clip(name, duration, speed, frames, loops);
    }

    // ---------------------------------------------------------------- posing

    /// <summary>What the trunk does. Angles in radians, lengths in shoulder heights.</summary>
    private struct Body
    {
        public float Lift, Sway, Pitch, Yaw, Flex, Head, Look, NeckReach, TailLift, TailSwing, TailWave, EarBack, EarFlick;
        /// <summary>Moved forwards over the feet.</summary>
        public float Ahead;
        /// <summary>Leaning to the right.</summary>
        public float Roll;
        /// <summary>Extra bends of the neck and head, on top of what they do to stay level.</summary>
        public float Stoop, NeckBend, Neck2Bend, HeadBend, NeckSwing;
        /// <summary>An elephant's trunk: raised from its root, rolled in towards the mouth, swinging sideways. Its ears spread out.</summary>
        public float TrunkRaise, TrunkCurl, TrunkSwing, EarFan;
    }

    /// <param name="Offset">Toe position relative to where it rests.</param>
    /// <param name="Roll">Heel up, toe down.</param>
    /// <param name="Fold">Extra bend at the wrist or heel while the foot is in the air.</param>
    private readonly record struct Foot(Vector3 Offset, float Roll, float Fold);

    private static Pose Solve(Anatomy a, in Body body, Foot[] feet)
    {
        int n = a.Bones.Count;
        var pose = new Pose(n);
        var local = pose.Rotations;
        var world = new Quaternion[n];
        var place = new Vector3[n];
        for (int i = 0; i < n; i++) pose.Translations[i] = i == 0 ? default : a[i] - a[a.Bones[i].Parent];

        int hips = a["Hips"];
        pose.Translations[hips] += new Vector3(body.Sway, body.Lift, body.Ahead);
        local[hips] = Turn(body.Pitch - body.Flex * 0.9f, body.Yaw);
        if (body.Roll != 0) local[hips] *= Quaternion.CreateFromAxisAngle(Vector3.UnitZ, body.Roll);
        Bend("Spine", Turn(body.Flex * 0.9f, -body.Yaw));
        Bend("Chest", Turn(body.Flex * 0.7f + body.Stoop, -body.Yaw));
        float trunk = body.Pitch + body.Flex * 0.7f;
        local[a["Neck"]] = Turn(-trunk * 0.5f + body.NeckReach + body.Head * 0.4f + body.NeckBend, body.Yaw * 0.5f + body.Look * 0.35f + body.NeckSwing);
        local[a["Neck2"]] = Turn(-trunk * 0.3f + body.NeckReach * 0.5f + body.Neck2Bend, body.Look * 0.35f);
        local[a["Head"]] = Turn(-trunk * 0.2f - body.NeckReach * 1.5f + body.Head * 0.6f + body.HeadBend, body.Yaw * 0.5f + body.Look * 0.4f);
        if (a.Recipe.EarFlap > 0.05f)
        {
            Bend("EarL", Turn(0, body.EarBack * 0.2f - body.EarFan - body.EarFlick * 0.4f));
            Bend("EarR", Turn(0, body.EarFan - body.EarBack * 0.2f));
        }
        else
        {
            Bend("EarL", Turn(-body.EarBack - body.EarFlick, 0));
            Bend("EarR", Turn(-body.EarBack, 0));
        }
        if (a.Recipe.Trunked) PoseTrunk(a, body, local);
        for (int i = 1; i <= a.TailBones; i++)
            local[a[$"Tail{i}"]] = Turn((i == 1 ? body.TailLift * MathF.Max(0, a.Recipe.TailAngle) / 90 - body.Pitch + body.Flex * 0.9f : 0) + body.TailWave * (i == 1 ? 0.6f : 1), body.TailSwing * (0.5f + 0.35f * i));

        foreach (var (bones, turn, _) in a.SideTails)
            for (int i = 0; i < bones.Length; i++) local[bones[i]] = turn * local[a[$"Tail{i + 1}"]] * Quaternion.Conjugate(turn);

        for (int i = 0; i < n; i++) Place(i);
        for (int i = 0; i < a.Legs.Count; i++) PlaceLeg(a.Legs[i], feet[i]);
        return pose;

        void Bend(string bone, Quaternion turn) { if (a.Find(bone) is >= 0 and var i) local[i] = turn; }

        void Place(int i)
        {
            int parent = a.Bones[i].Parent;
            world[i] = parent < 0 ? local[i] : world[parent] * local[i];
            place[i] = parent < 0 ? pose.Translations[i] : place[parent] + Vector3.Transform(pose.Translations[i], world[parent]);
        }

        void SetWorld(int i, Quaternion rotation)
        {
            local[i] = Quaternion.Normalize(Quaternion.Conjugate(world[a.Bones[i].Parent]) * rotation);
            Place(i);
        }

        // All bending happens in the side view, so the bones can be worked out as a flat linkage:
        // toe → ankle → wrist or heel are given by the step, and the two long bones close the gap.
        void PlaceLeg(Leg leg, Foot foot)
        {
            if (leg.Front)
            {
                // The shoulder blade slides along with the leg and gives it extra reach.
                int blade = a.Bones[leg.Upper].Parent;
                SetWorld(blade, world[a["Chest"]] * Turn(foot.Offset.Z * -0.55f, 0));
                Place(leg.Upper);
            }
            Place(leg.Upper);
            Vector3 upper = a[leg.Lower] - a[leg.Upper], lower = a[leg.Shank] - a[leg.Lower], shank = a[leg.Foot] - a[leg.Shank], toe = leg.Toe - a[leg.Foot];
            var start = place[leg.Upper];
            var ankle = leg.Toe + foot.Offset - Vector3.Transform(toe, Turn(foot.Roll, 0));

            float l1 = Flat(upper), l2 = Flat(lower), longest = (l1 + l2) * 0.995f, shortest = MathF.Abs(l1 - l2) * 1.05f + 0.01f;
            float lean = Angle(a[leg.Foot] - a[leg.Upper]) - Angle(ankle - start); // how far the whole leg has turned backwards
            float wanted = lean * 0.75f + foot.Fold + foot.Roll * 0.25f;
            // The smallest change that makes the bones long enough, or failing that the one that comes closest.
            float bend = wanted, miss = Miss(wanted);
            for (float step = 0.005f; miss > 0 && step < 1.4f; step += 0.005f)
                foreach (float candidate in (ReadOnlySpan<float>)[wanted + step, wanted - step])
                    if (Miss(candidate) is var m && m < miss) (bend, miss) = (candidate, m);
            var knee = ankle - Vector3.Transform(shank, Turn(bend, 0));
            var gap = knee - start;
            float distance = Math.Clamp(Flat(gap), shortest, longest);
            // Law of cosines; the joint keeps bending the way it does at rest.
            float side = MathF.Sign(Angle(upper) - Angle(a[leg.Shank] - a[leg.Upper]));
            float corner = MathF.Acos(Math.Clamp((l1 * l1 + distance * distance - l2 * l2) / (2 * l1 * distance), -1, 1));
            float upperTurn = Angle(upper) - (Angle(gap) + side * corner);
            var middle = start + Vector3.Transform(upper, Turn(upperTurn, 0));
            float lowerTurn = Angle(lower) - Angle(knee - middle);

            // Sideways, the leg swings as a whole to stay over its footprint.
            float drift = leg.Toe.X + foot.Offset.X - (start.X + leg.Toe.X - a[leg.Upper].X);
            var sideways = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, drift / MathF.Max(start.Y, 0.1f));
            SetWorld(leg.Upper, sideways * Turn(upperTurn, 0));
            Place(leg.Lower);
            SetWorld(leg.Lower, sideways * Turn(lowerTurn, 0));
            Place(leg.Shank);
            SetWorld(leg.Shank, sideways * Turn(bend, 0));
            Place(leg.Foot);
            SetWorld(leg.Foot, Turn(foot.Roll, 0));

            float Miss(float angle)
            {
                float d = Flat(ankle - Vector3.Transform(shank, Turn(angle, 0)) - start);
                return MathF.Max(0, MathF.Max(d - longest, shortest - d));
            }
        }
    }

    /// <summary>Where each bone is in a pose, in shoulder heights.</summary>
    internal static Matrix4x4[] World(Anatomy a, Pose pose)
    {
        var world = new Matrix4x4[a.Bones.Count];
        for (int i = 0; i < world.Length; i++)
        {
            var local = Matrix4x4.CreateFromQuaternion(pose.Rotations[i]) * Matrix4x4.CreateTranslation(pose.Translations[i]);
            world[i] = a.Bones[i].Parent < 0 ? local : local * world[a.Bones[i].Parent];
        }
        return world;
    }

    /// <summary>Bone matrices for a moment in a clip: rest pose in, posed metres out.</summary>
    public static Matrix4x4[] Palette(Animal animal, Clip? clip, double seconds)
    {
        var bones = animal.Anatomy.Bones;
        float size = animal.Individual.Size;
        var result = new Matrix4x4[bones.Count];
        if (clip is null) { Array.Fill(result, Matrix4x4.Identity); return result; }
        double at = seconds / clip.Duration;
        at = (clip.Loops ? at - Math.Floor(at) : Math.Clamp(at, 0, 1)) * (clip.Frames.Count - 1);
        int first = Math.Min((int)at, clip.Frames.Count - 2);
        float share = (float)(at - first);
        Pose a = clip.Frames[first], b = clip.Frames[first + 1];
        var world = new Matrix4x4[bones.Count];
        for (int i = 0; i < bones.Count; i++)
        {
            var local = Matrix4x4.CreateFromQuaternion(Quaternion.Slerp(a.Rotations[i], b.Rotations[i], share))
                * Matrix4x4.CreateTranslation(Vector3.Lerp(a.Translations[i], b.Translations[i], share) * size);
            world[i] = bones[i].Parent < 0 ? local : local * world[bones[i].Parent];
            result[i] = Matrix4x4.CreateTranslation(-bones[i].Position * size) * world[i];
        }
        return result;
    }

    // ---------------------------------------------------------------- small maths

    /// <summary>Nose down and right-to-left turn. For a leg, a positive pitch swings the foot backwards.</summary>
    private static Quaternion Turn(float pitch, float yaw) =>
        Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch);

    /// <summary>Direction in the side view: 0 points down, positive forwards.</summary>
    private static float Angle(Vector3 v) => MathF.Atan2(v.Z, -v.Y);
    private static float Flat(Vector3 v) => MathF.Sqrt(v.Y * v.Y + v.Z * v.Z);
    private static float Wrap(float x) => x - MathF.Floor(x);
    private static float Ease(float x) { x = Math.Clamp(x, 0, 1); return x * x * (3 - 2 * x); }
    private static float Bump(float t, float center, float width) { float d = MathF.Abs(t - center) / width; return d >= 1 ? 0 : Ease(1 - d); }
    /// <summary>Rises after <paramref name="from"/>, stays at 1 and is back at 0 by <paramref name="to"/>.</summary>
    private static float Hold(float t, float from, float to, float ease) => Ease((t - from) / ease) * Ease((to - t) / ease);
    private static float Hermite(float a, float slopeA, float b, float slopeB, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return a * (2 * t3 - 3 * t2 + 1) + slopeA * (t3 - 2 * t2 + t) + b * (3 * t2 - 2 * t3) + slopeB * (t3 - t2);
    }
}
