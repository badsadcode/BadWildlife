using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Sprawling animals swing their whole body from side to side: shoulders and hips turn against each other, which carries each
/// leg forwards, and the bend runs on down the tail as a wave.
/// </summary>
public static partial class Motion
{
    /// <summary>What a reptile's body does. Angles in radians, lengths in trunks.</summary>
    private struct Crawl
    {
        public float Lift, Ahead, Sway, Pitch, Roll;
        /// <summary>Where hips, shoulders and head point; positive is to the left. What lies between them bends evenly.</summary>
        public float Hips, Chest, Head;
        /// <summary>Nose down.</summary>
        public float Neck, Nod;
        public float Tilt;
        /// <summary>Lower jaw down.</summary>
        public float Jaw;
        /// <summary>0 in the mouth, 1 as far out as it goes.</summary>
        public float Tongue, Frill;
        /// <summary>A frog's vocal sac, 1 when full.</summary>
        public float Sac;
        /// <summary>Tail: a wave of this size at this point of its cycle, a steady bend to the left over its whole length, and its rise.</summary>
        public float Wave, Phase, Bend, TailUp;
        /// <summary>Legs folded back along the body, 0 to 1.</summary>
        public float Tuck;
    }

    /// <summary>Phase between one tail bone and the next.</summary>
    private const float TailLag = 0.62f;

    private static IReadOnlyList<Clip> BuildReptile(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        if (a.Turtle) return BuildTurtle(a, body);
        bool creep = r.Gait == GaitKind.Creep;
        var clips = new List<Clip>
        {
            ReptileIdle(a),
            CrawlOn(a, "Walk", creep ? 0.010f : 0.065f, creep ? 0.74f : 0.62f, 0.72f, creep ? 0.05f : 0.20f, creep ? 0.05f : 0.16f, 0.14f),
            CrawlOn(a, "Run", creep ? 0.060f : 0.85f, creep ? 0.62f : 0.42f, 0.95f, creep ? 0.08f : 0.30f, creep ? 0.06f : 0.30f, 0.24f),
            ReptileEat(a), ReptileLook(a),
        };
        clips.Add(ReptileAttack(a));
        if (r.Attack == AttackKind.Snap) clips.Add(DeathRoll(a));
        if (r.Swims) clips.Add(Swim(a));
        var death = new Death(a, body);
        clips.Add(Sample(a, "Death", death.Duration, 0, death.Build(buckle => SolveReptile(a, new Crawl { Lift = -MathF.Min(r.BellyClear * 0.7f, 0.2f) * buckle, TailUp = MathF.Min(r.BellyClear * 0.7f, 0.2f) * buckle, Jaw = 0.25f * buckle, Wave = 0.06f * buckle, Phase = buckle * 3 }, Still)), loops: false));
        return clips;
    }

    private static readonly Foot[] Still = new Foot[4];

    /// <summary>How far a foot can travel under its shoulder without straightening the leg.</summary>
    private static float Reach(Anatomy a) => a.Legs.Where(l => l.Left).Min(l =>
    {
        float length = Vector3.Distance(a[l.Upper], a[l.Lower]) + Vector3.Distance(a[l.Lower], a[l.Shank]);
        var d = a[l.Shank] - a[l.Upper];
        return MathF.Sqrt(MathF.Max(0.003f, length * length * 0.90f - d.X * d.X - d.Y * d.Y)) - MathF.Abs(d.Z);
    });

    /// <param name="ground">Share of the cycle that a foot is down.</param>
    /// <param name="use">Share of the leg's reach that a step uses.</param>
    /// <param name="turn">How far shoulders and hips swing.</param>
    private static Clip CrawlOn(Anatomy a, string name, float froude, float ground, float use, float turn, float wave, float lift)
    {
        var r = a.Recipe;
        float length = r.LegLength, travel = 2 * MathF.Max(0.02f, Reach(a)) * use * MathF.Min(1.15f, r.StrideLength), stride = travel / ground;
        float speed = MathF.Sqrt(froude * Gravity * length * r.Size) * MathF.Sqrt(r.StrideLength);
        speed = MathF.Min(speed, stride * r.Size / 0.08f); // no step is quicker than a few frames
        float duration = stride * r.Size / speed;
        bool creep = r.Gait == GaitKind.Creep, fast = name == "Run";
        float[] beat = [0, 0.5f, 0.5f, 0]; // front left and hind right together
        return Sample(a, name, duration, speed, t =>
        {
            float swing = MathF.Cos((t - ground / 2 + 0.25f) * MathF.Tau), step = MathF.Cos((t - 0.1f) * MathF.Tau * 2);
            float reach = MathF.Cos(t * MathF.Tau);
            var body = new Crawl
            {
                // The left shoulder is ahead when the left foot lands, and with it the right hip.
                Chest = -turn * reach, Hips = turn * reach, Head = -turn * 0.15f * reach,
                Lift = step * 0.012f * r.LegLength + (fast && !creep ? r.LegLength * 0.05f : 0),
                Sway = swing * 0.02f * r.LegLength,
                Roll = swing * (creep ? 0.03f : 0.02f),
                Wave = wave, Phase = t * MathF.Tau - 0.5f, TailUp = fast && !creep ? 0.05f : 0,
                Tongue = r.TongueForked && !fast ? Bump(t, 0.5f, 0.22f) * 0.8f : 0,
                // A chameleon rocks to and fro before it dares to put its weight on the next foot.
                Ahead = creep ? 0.035f * MathF.Sin(t * MathF.Tau * 4) * r.LegLength : 0,
            };
            var feet = new Foot[4];
            for (int i = 0; i < 4; i++)
            {
                float phase = Wrap(t - beat[i]);
                if (phase < ground) feet[i] = new(new(0, 0, travel * (0.5f - phase / ground)), Ease((phase / ground - 0.6f) / 0.4f) * 0.7f, 0);
                else
                {
                    float air = 1 - ground, s = (phase - ground) / air, slope = -travel / ground * air;
                    float high = MathF.Sin(MathF.PI * MathF.Pow(s, 0.8f));
                    float side = a.Legs[i].Left ? 1 : -1;
                    feet[i] = new(new(side * high * 0.10f * length, high * high * lift * length * r.StepHeight, Hermite(-0.5f * travel, slope, 0.5f * travel, slope, s)), 0.7f * (1 - Ease(s / 0.4f)), 0.8f * MathF.Sin(MathF.PI * Math.Clamp(s / 0.8f, 0, 1)));
                }
            }
            return SolveReptile(a, body, feet);
        });
    }

    private static Clip ReptileIdle(Anatomy a)
    {
        var r = a.Recipe;
        bool croc = r.Attack == AttackKind.Snap, lure = a.Lure;
        float breath = Math.Clamp(2.0f * MathF.Pow(r.Size, 0.25f), 0.9f, 2.4f);
        int breaths = Math.Max(3, (int)MathF.Round(7 / breath));
        // How far the shoulders can rise before the forelegs are straight.
        float slack = a.Legs.Where(l => l.Front).Min(l => Vector3.Distance(a[l.Upper], a[l.Lower]) + Vector3.Distance(a[l.Lower], a[l.Shank]) - Vector3.Distance(a[l.Upper], a[l.Shank]));
        float rise = MathF.Min(0.07f, slack * 0.55f);
        return Sample(a, "Idle", breaths * breath, 0, t =>
        {
            float b = MathF.Sin(t * MathF.Tau * breaths);
            // Lizards bob; crocodiles lie in wait with their mouths a little open.
            float bob = croc || a.Turtle ? 0 : Hold(t, 0.55f, 0.72f, 0.04f) * (0.5f - 0.5f * MathF.Cos((t - 0.55f) / 0.17f * MathF.Tau * 3));
            float look = Hold(t, 0.12f, 0.40f, 0.05f) * 0.35f - Hold(t, 0.76f, 0.96f, 0.05f) * 0.25f;
            return SolveReptile(a, new Crawl
            {
                Lift = b * MathF.Min(0.004f, slack * 0.1f), Pitch = -bob * rise, Neck = -bob * 0.12f, Nod = b * 0.012f - (lure ? 0.42f : 0),
                Head = look, Chest = look * 0.12f, Tilt = look * 0.15f,
                Jaw = lure ? 0.62f - 0.48f * Hold(t, 0.90f, 0.97f, 0.02f) + 0.02f * b : croc ? 0.10f + 0.22f * Hold(t, 0.45f, 0.85f, 0.10f) : 0,
                Tongue = r.TongueForked ? Flick(t, 0.20f) + Flick(t, 0.50f) + Flick(t, 0.86f) : lure ? 0.10f + 0.10f * MathF.Sin(t * MathF.Tau * breaths * 4) * Hold(t, 0.05f, 0.85f, 0.05f) : 0,
                Wave = 0.05f, Phase = t * MathF.Tau,
            }, Still);
        });
    }

    /// <summary>Out, twice up and down, and in again.</summary>
    private static float Flick(float t, float at) => Hold(t, at, at + 0.07f, 0.018f);

    private static float JawHeight(Anatomy a, Pose pose)
    {
        var world = World(a, pose);
        int head = a["Head"], jaw = a["Jaw"];
        float deep = a.Recipe.MuzzleThickness * a.Recipe.MuzzleTaper;
        float low = Vector3.Transform(a.Nose - a.HeadUp * deep - a[head], world[head]).Y;
        foreach (float along in (ReadOnlySpan<float>)[0.35f, 0.7f, 1])
        {
            var chin = Vector3.Lerp(a[jaw] - a.HeadUp * a.Recipe.HeadSize * 0.6f, a.HeadPoint(0, a.Mouth.Height - deep, a.Recipe.HeadSize * 0.7f + a.Recipe.MuzzleLength), along);
            low = MathF.Min(low, Vector3.Transform(chin - a[jaw], world[jaw]).Y);
        }
        // A dewlap is soft and may crumple a little.
        if (a.Recipe.Dewlap > 0.01f)
        {
            var hem = a.HeadPoint(0, a.Mouth.Height - a.Recipe.HeadSize * 0.45f, a.Recipe.HeadSize * 0.1f) - Vector3.UnitY * a.Recipe.Dewlap * 0.75f;
            low = MathF.Min(low, Vector3.Transform(hem - a[jaw], world[jaw]).Y + 0.03f);
        }
        return low;
    }

    /// <summary>Head to the ground, three snaps at the food, and a shake.</summary>
    private static Clip ReptileEat(Anatomy a)
    {
        var r = a.Recipe;
        float chew = Math.Clamp(0.55f * MathF.Pow(r.Size, 0.25f), 0.25f, 0.7f);
        int bites = Math.Max(6, (int)MathF.Round(5 / chew));
        float down = Down(0), open = Down(0.45f);
        return Sample(a, "Eat", bites * chew, 0, t =>
        {
            float bite = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * bites), shake = Hold(t, 0.42f, 0.62f, 0.04f);
            float jaw = 0.45f * bite * (1 - shake);
            // Now and then the head comes up to swallow.
            float swallow = Hold(t, 0.72f, 0.94f, 0.07f);
            var body = Stoop(down + (open - down) * jaw / 0.45f, jaw);
            body.Neck -= 0.25f * swallow; body.Nod -= 0.30f * swallow;
            body.Head = shake * 0.22f * MathF.Sin((t - 0.42f) / 0.20f * MathF.Tau * 3) + 0.08f * MathF.Sin(t * MathF.Tau);
            body.Tilt = shake * 0.2f * MathF.Sin((t - 0.42f) / 0.20f * MathF.Tau * 3);
            body.Wave = 0.05f; body.Phase = t * MathF.Tau * 2;
            return SolveReptile(a, body, Still);
        });

        float Down(float jaw)
        {
            float low = -1.2f, high = 3;
            for (int i = 0; i < 18; i++)
            {
                float middle = (low + high) / 2;
                if (JawHeight(a, SolveReptile(a, Stoop(middle, jaw), Still)) > 0.012f) low = middle; else high = middle;
            }
            return low;
        }

        // First the neck and head, then the forelegs give.
        Crawl Stoop(float s, float jaw)
        {
            float bend = MathF.Min(s, 1), crouch = MathF.Max(0, s - 1);
            return new Crawl { Neck = bend * 0.55f + crouch * 0.12f, Nod = bend * 0.35f - jaw * 0.45f, Pitch = crouch * 0.16f, Lift = -crouch * MathF.Min(0.05f, r.BellyClear * 0.25f), Jaw = jaw, TailUp = crouch * 0.09f };
        }
    }

    private static Clip ReptileLook(Anatomy a)
    {
        var r = a.Recipe;
        return Sample(a, "Look", Math.Clamp(5.5f * MathF.Pow(r.Size, 0.15f), 4, 6.5f), 0, t =>
        {
            float left = Hold(t, 0.06f, 0.42f, 0.09f), right = Hold(t, 0.46f, 0.88f, 0.10f), alert = Hold(t, 0, 0.98f, 0.12f), breath = MathF.Sin(t * MathF.Tau * 4);
            return SolveReptile(a, new Crawl
            {
                Head = left * 0.95f - right * 0.9f, Chest = (left - right) * 0.16f, Hips = (left - right) * -0.05f, Tilt = (left - right) * -0.12f,
                Pitch = -0.08f * alert, Neck = -0.20f * alert, Nod = 0.12f * alert, Lift = breath * 0.003f + 0.02f * r.LegLength * alert,
                Bend = (left - right) * -0.25f, Wave = 0.03f, Phase = t * MathF.Tau,
                Tongue = r.TongueForked ? Flick(t, 0.24f) + Flick(t, 0.66f) : 0, Frill = 0.12f * alert,
            }, Still);
        });
    }

    /// <summary>Legs folded back, the whole body behind the head one travelling wave.</summary>
    private static Clip Swim(Anatomy a)
    {
        var r = a.Recipe;
        float whole = r.BodyLength + r.TailLength, speed = 0.75f * MathF.Sqrt(Gravity * whole * r.Size) * 0.28f, duration = whole * r.Size * 0.42f / speed;
        return Sample(a, "Swim", duration, speed, t =>
        {
            float at = t * MathF.Tau;
            return SolveReptile(a, new Crawl
            {
                Chest = 0.06f * MathF.Sin(at + 1.4f), Hips = 0.17f * MathF.Sin(at + 0.5f), Head = 0.02f * MathF.Sin(at + 2),
                Roll = 0.03f * MathF.Sin(at), Wave = 0.27f, Phase = at, Tuck = 1, Neck = -0.05f,
            }, Still);
        }, lively: true);
    }

    /// <summary>What a crocodile does with something it cannot swallow whole: hold on and spin. Loops, one turn at a time.</summary>
    private static Clip DeathRoll(Anatomy a)
    {
        var r = a.Recipe;
        float duration = Math.Clamp(1.0f * MathF.Sqrt(r.Size), 0.7f, 1.4f), radius = MathF.Max(r.ChestWidth, r.HipWidth) * 0.5f;
        return Sample(a, "DeathRoll", duration, 0, t => SolveReptile(a, new Crawl
        {
            Roll = t * MathF.Tau, Tuck = 1, Jaw = 0.16f,
            // Turns about its own middle, lifted enough to clear the ground with its sides.
            Lift = radius - a.HipMiddle.Y + 0.05f + 0.06f * r.ChestDepth, Wave = 0.10f, Phase = t * MathF.Tau, Bend = 0.25f * MathF.Sin(t * MathF.Tau),
        }, Still), lively: true);
    }

    private static Clip ReptileAttack(Anatomy a)
    {
        var r = a.Recipe;
        float length = r.LegLength, quick = MathF.Pow(r.Size, 0.22f);
        var (duration, hit) = r.Attack switch
        {
            AttackKind.Snap => (1.9f * quick, 0.34f),
            AttackKind.Lash => (1.5f * quick, 0.46f),
            AttackKind.Tongue => (1.9f, 0.43f),
            AttackKind.Threat => (3.4f * quick, 0.72f),
            AttackKind.Strike => (1.5f * quick, 0.46f),
            AttackKind.Butt => (2.2f * quick, 0.50f),
            _ => (1.3f * quick, 0.38f),
        };
        // A lunge goes as far as the legs allow with the feet planted; then the front feet follow.
        float lunge = MathF.Max(0.02f, Reach(a)) * 0.85f;
        return Sample(a, "Attack", duration, 0, t => r.Attack switch
        {
            AttackKind.Lash => Lash(t),
            AttackKind.Tongue => Shoot(t),
            AttackKind.Threat => Threaten(t),
            AttackKind.Strike when a.Turtle => TurtleStrike(a, t, hit),
            AttackKind.Butt when a.Turtle => TurtleRam(a, t, hit, lunge),
            _ => Bite(t, r.Attack == AttackKind.Snap),
        }, loops: false, rate: a.Turtle ? 60 : FramesPerSecond) with { Contact = duration * hit };

        // Draws back, throws itself ahead with its mouth open, shuts it, and shakes what it caught.
        Pose Bite(float t, bool croc)
        {
            float back = Hold(t, 0, hit, 0.14f), ahead = Ease((t - hit + 0.13f) / 0.12f) * (1 - Ease((t - 0.74f) / 0.24f));
            float open = Ease((t - 0.06f) / 0.18f) * (1 - Ease((t - hit + 0.035f) / 0.035f)), shake = Hold(t, hit + 0.06f, 0.78f, 0.06f), side = MathF.Sin((t - hit - 0.06f) / (0.72f - hit) * MathF.Tau * (croc ? 3 : 2));
            float wide = croc ? 1.15f : 0.70f;
            return SolveReptile(a, new Crawl
            {
                Ahead = lunge * (ahead - 0.45f * back), Lift = 0.02f * length * ahead - 0.05f * length * back,
                Jaw = open * wide * 0.55f, Nod = -open * wide * 0.45f + 0.10f * ahead, Neck = -0.10f * back + 0.06f * ahead,
                Head = shake * side * (croc ? 0.45f : 0.30f), Chest = shake * side * 0.10f, Hips = shake * side * -0.08f, Tilt = shake * side * 0.25f,
                Bend = back * 0.7f - ahead * 0.35f, Wave = 0.06f + 0.10f * ahead, Phase = t * MathF.Tau * 2, TailUp = 0.05f * ahead,
            }, Follow(t));
        }

        Foot[] Follow(float t) => [.. a.Legs.Select(l =>
        {
            if (!l.Front) return default;
            // Up and ahead with the lunge, one foot just after the other, and back again.
            float late = l.Left ? 0 : 0.03f, go = Ease((t - hit + 0.12f - late) / 0.10f), home = Ease((t - 0.76f - late) / 0.12f);
            float air = MathF.Sin(MathF.PI * Math.Clamp((t - hit + 0.12f - late) / 0.10f, 0, 1)) + MathF.Sin(MathF.PI * Math.Clamp((t - 0.76f - late) / 0.12f, 0, 1));
            return new Foot(new(0, air * 0.12f * length, lunge * 0.8f * (go - home)), 0, 0.5f * air);
        })];

        // The tail is wound up to one side and comes round like a whip. It is the only weapon an iguana needs.
        Pose Lash(float t)
        {
            float wind = Ease(t / 0.32f), strike = Ease((t - 0.36f) / 0.17f), home = Ease((t - 0.64f) / 0.34f);
            float side = wind - 2.0f * strike; // one side to the other
            side *= 1 - home;
            return SolveReptile(a, new Crawl
            {
                Hips = side * -0.35f, Chest = side * 0.25f, Head = wind * (1 - home) * 0.55f, Lift = 0.07f * length * wind * (1 - home), Roll = side * 0.06f,
                Bend = side * 3.0f, TailUp = 0.10f * wind * (1 - home), Jaw = 0.35f * Hold(t, 0.10f, 0.72f, 0.12f), Nod = -0.12f * Hold(t, 0.10f, 0.72f, 0.12f),
            }, Still);
        }

        // Takes aim for a long moment; then the tongue is out and back before the prey has noticed.
        Pose Shoot(float t)
        {
            float aim = Hold(t, 0.02f, 0.80f, 0.16f), shot = Ease((t - hit + 0.045f) / 0.045f) * (1 - Ease((t - hit - 0.05f) / 0.14f)), gulp = Bump(t, 0.72f, 0.05f) + Bump(t, 0.82f, 0.05f);
            return SolveReptile(a, new Crawl
            {
                Ahead = 0.25f * lunge * aim, Neck = -0.05f * aim, Jaw = 0.42f * Hold(t, 0.26f, 0.68f, 0.08f) + 0.16f * gulp, Nod = -0.14f * Hold(t, 0.26f, 0.68f, 0.08f), Tongue = shot, Wave = 0.02f,
            }, Still);
        }

        // Up on stiff legs, mouth and frill wide open, swaying; and only then a snap.
        Pose Threaten(float t)
        {
            float up = Hold(t, 0.04f, 0.90f, 0.12f), show = Ease((t - 0.12f) / 0.07f) * (1 - Ease((t - 0.84f) / 0.12f)), snap = Bump(t, hit, 0.07f), sway = MathF.Sin((t - 0.2f) * MathF.Tau * 2.5f) * Hold(t, 0.2f, 0.64f, 0.1f);
            return SolveReptile(a, new Crawl
            {
                Pitch = -0.22f * up, Lift = 0.10f * length * up, Ahead = lunge * (0.9f * snap - 0.25f * up), Neck = -0.10f * up + 0.25f * snap, Nod = 0.10f * up - 0.25f * show,
                Frill = show, Jaw = show * 0.75f * (1 - 0.9f * Bump(t, hit + 0.02f, 0.05f)), Head = sway * 0.22f, Chest = sway * 0.12f, Bend = sway * -0.5f, Wave = 0.04f, Phase = t * MathF.Tau * 2,
            }, Still);
        }
    }

    // ---------------------------------------------------------------- posing

    private static Pose SolveReptile(Anatomy a, in Crawl body, Foot[] feet)
    {
        if (a.Turtle) return SolveTurtle(a, body, feet, default);
        var r = a.Recipe;
        int n = a.Bones.Count, hips = a["Hips"], chest = a["Chest"];
        var pose = new Pose(n);
        var local = pose.Rotations;
        for (int i = 1; i < n; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];

        pose.Translations[hips] += new Vector3(body.Sway, body.Lift, body.Ahead);
        // Rolls about the middle of the trunk rather than about the hips.
        local[hips] = Turn(body.Pitch, body.Hips) * About(Vector3.UnitZ, body.Roll);
        float twist = (body.Chest - body.Hips) / 2;
        local[a["Spine"]] = Turn(0, twist);
        local[chest] = Turn(0, twist);
        float face = body.Head - body.Chest;
        local[a["Neck"]] = Turn(-body.Pitch * 0.6f + body.Neck * 0.55f, face * 0.32f);
        local[a["Neck2"]] = Turn(-body.Pitch * 0.4f + body.Neck * 0.45f, face * 0.33f);
        local[a["Head"]] = Turn(body.Nod, face * 0.35f) * About(a.HeadForward, body.Tilt);
        Mouthparts(a, pose, body.Jaw, body.Tongue, body.Frill);
        if (body.Sac > 0) pose.Translations[a["Sac"]] += a.Sac.Out * body.Sac;
        // The tail starts out straight behind the resting animal, whatever the hips do, and then bends bone by bone.
        for (int i = 1; i <= a.TailBones; i++)
        {
            float along = i / (float)a.TailBones, wave = body.Wave * (0.45f + 0.75f * along) * MathF.Sin(body.Phase - i * TailLag);
            local[a[$"Tail{i}"]] = Turn(i == 1 ? -body.Pitch + body.TailUp : 0, wave + body.Bend * (0.5f + along) / a.TailBones / 1.06f - (i <= 2 ? body.Hips * 0.4f : 0));
        }

        PlantLegs(a, pose, feet, body.Tuck);
        return pose;
    }

    /// <summary>What a head with a reptile's jaws can do.</summary>
    /// <param name="jaw">Lower jaw down.</param>
    private static void Mouthparts(Anatomy a, Pose pose, float jaw, float tongue, float frill)
    {
        var r = a.Recipe;
        var local = pose.Rotations;
        local[a["Jaw"]] = About(Vector3.UnitX, jaw);

        if (a.Lure) local[a["Tongue"]] = tongue > 0 ? About(a.HeadForward, (tongue - 0.10f) * 4) : Quaternion.Identity;
        else if (tongue > 0)
        {
            int root = a["Tongue"], tip = a["TongueTip"];
            float mouth = r.HeadSize * 0.6f + r.MuzzleLength;
            bool shoots = r.Attack == AttackKind.Tongue;
            // A flicking tongue slides out as a whole; a shooting one stays rooted and stretches.
            pose.Translations[root] += a.HeadForward * mouth * (shoots ? 0.3f : 0.55f) * tongue;
            pose.Translations[tip] += a.HeadForward * (shoots ? r.TongueLength : r.TongueLength * 0.6f) * tongue;
            if (!shoots) local[root] = About(Vector3.UnitX, 0.12f * tongue);
        }
        if (r.Frill > 0.02f)
            for (int i = 0; i < Anatomy.FrillRibs; i++)
            {
                var (_, folded, open) = a.FrillRib(i);
                var axis = Geo.SafeNormalize(Vector3.Cross(folded, open), Vector3.UnitX);
                float angle = MathF.Acos(Math.Clamp(Vector3.Dot(folded, open), -1, 1)) * frill;
                local[a[$"Frill{i + 1}L"]] = About(axis, angle);
                local[a[$"Frill{i + 1}R"]] = About(axis with { Y = -axis.Y, Z = -axis.Z }, angle);
            }
    }

    /// <summary>Turns every leg so that its foot is where it should be, whatever the body does.</summary>
    private static void PlantLegs(Anatomy a, Pose pose, Foot[] feet, float legsBack)
    {
        int n = a.Bones.Count;
        var local = pose.Rotations;
        var world = new Quaternion[n];
        var place = new Vector3[n];
        for (int i = 0; i < n; i++) Place(i);
        for (int i = 0; i < a.Legs.Count; i++) PlaceLeg(a.Legs[i], feet[i], legsBack);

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

        // The knee is free to point anywhere, so the two long bones are turned in space, always bending in the plane they rest in.
        void PlaceLeg(Leg leg, Foot foot, float tuck)
        {
            Vector3 hip = a[leg.Upper], knee = a[leg.Lower], heel = a[leg.Shank], knuckles = a[leg.Foot];
            var trunk = world[a.Bones[leg.Upper].Parent];
            float side = leg.Left ? 1 : -1;
            Place(leg.Upper);
            if (tuck > 0)
            {
                Vector3 thigh = Vector3.Normalize(new Vector3(side * 0.30f, -0.10f, -1)), shin = Vector3.Normalize(new Vector3(side * 0.05f, -0.06f, -1));
                SetWorld(leg.Upper, trunk * Between(knee - hip, thigh)); Place(leg.Lower);
                SetWorld(leg.Lower, trunk * Between(heel - knee, shin)); Place(leg.Shank);
                SetWorld(leg.Shank, trunk * Turn(1.35f, 0)); Place(leg.Foot);
                SetWorld(leg.Foot, trunk * Turn(1.5f, 0));
                return;
            }
            var pointing = Geo.SafeNormalize((knuckles - heel) with { Y = 0 }, Vector3.UnitZ);
            var across = Vector3.Cross(Vector3.UnitY, pointing);
            var droop = About(across, foot.Fold);
            var peel = About(across, foot.Roll + foot.Fold);
            var ball = leg.Toe + foot.Offset - Vector3.Transform(leg.Toe - knuckles, droop);
            var target = ball - Vector3.Transform(knuckles - heel, peel);

            var start = place[leg.Upper];
            float upper = Vector3.Distance(hip, knee), lower = Vector3.Distance(knee, heel);
            var rest = knee - (hip + heel) / 2;
            var pole = Vector3.Transform(Geo.SafeNormalize(rest, Vector3.UnitY), trunk);
            if (a.Frog && leg.Front)
            {
                // A frog's hand swings back past its own elbow; the elbow then turns outwards instead of flipping over.
                float before = Vector3.Dot(Vector3.Normalize(heel - hip), Vector3.Normalize(rest)), now = Vector3.Dot(Geo.SafeNormalize(target - start, Vector3.UnitZ), pole);
                pole += new Vector3(side * 2.5f * MathF.Max(0, now - before), 0, 0);
            }
            var middle = Anatomy.Elbow(start, target, upper, lower, pole);
            // The line across that plane is square to both bones, so neither can flip over.
            Vector3 hinge = Vector3.Cross(target - start, pole), resting = Vector3.Cross(heel - hip, rest);
            SetWorld(leg.Upper, Frame(middle - start, hinge) * Quaternion.Conjugate(Frame(knee - hip, resting))); Place(leg.Lower);
            SetWorld(leg.Lower, Frame(target - place[leg.Lower], hinge) * Quaternion.Conjugate(Frame(heel - knee, resting))); Place(leg.Shank);
            SetWorld(leg.Shank, peel); Place(leg.Foot);
            SetWorld(leg.Foot, droop);
        }
    }

    private static Quaternion About(Vector3 axis, float angle) => Quaternion.CreateFromAxisAngle(axis, angle);

    /// <summary>The shortest turn from one direction to another.</summary>
    private static Quaternion Between(Vector3 from, Vector3 to)
    {
        (from, to) = (Vector3.Normalize(from), Vector3.Normalize(to));
        return Quaternion.Normalize(new Quaternion(Vector3.Cross(from, to), 1 + Vector3.Dot(from, to)));
    }

    /// <summary>The orientation whose x axis points along a bone, with its y axis as close to <paramref name="towards"/> as that allows.</summary>
    private static Quaternion Frame(Vector3 along, Vector3 towards)
    {
        var x = Geo.SafeNormalize(along, Vector3.UnitX);
        var y = Geo.SafeNormalize(towards - x * Vector3.Dot(towards, x), Vector3.UnitY);
        var z = Vector3.Cross(x, y);
        return Quaternion.CreateFromRotationMatrix(new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1));
    }
}
