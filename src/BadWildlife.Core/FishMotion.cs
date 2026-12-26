using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Swimming is one wave that runs from head to tail and grows on its way: sideways for fish, up and down for whales, and
/// through the wings of a ray. Everything is posed by saying where each stretch of the spine points.
/// </summary>
public static partial class Motion
{
    /// <summary>What a swimmer's body does. Angles in radians, lengths in halves of the body.</summary>
    private sealed class Stroke(int stretches)
    {
        /// <summary>Where the middle of the body is, away from where it rests.</summary>
        public Vector3 At;
        /// <summary>Of the whole animal: nose up, to the left, and leaning over to the right.</summary>
        public float Pitch, Yaw, Roll;
        /// <summary>Each stretch of the spine, from the head to the end of the tail fin: turned left, and front end up.</summary>
        public readonly float[] Side = new float[stretches], Up = new float[stretches];
        public float Jaw, Puff, Lamp;
        /// <summary>By side (1 is left) and bone: tip up, and swept back.</summary>
        public Func<int, int, (float Up, float Back)> Fins = (_, _) => default;
        /// <summary>The same for the hind flippers, of which a seal has two bones each. A sea reptile's do what the front ones do unless told otherwise.</summary>
        public Func<int, int, (float Up, float Back)>? Hind;
        /// <summary>How far the front edges of the flippers are turned down, front and hind.</summary>
        public Func<int, float> Feather = _ => 0, HindFeather = _ => 0;
    }

    private static Stroke Drift(Anatomy a) => new(a.Chain.Count);
    /// <summary>In metres.</summary>
    private static float SwimSize(Anatomy a) => a.Recipe.Size * Anatomy.SwimLength(a.Recipe);

    private static IReadOnlyList<Clip> BuildFish(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        float pace = 0.75f * MathF.Sqrt(SwimSize(a));
        return
        [
            Hover(a), Cruise(a, "Swim", pace, 1), Cruise(a, "Dash", pace * 3, 1.25f), FishEat(a), FishLook(a), FishAttack(a),
            .. SeaRoars(r) ? [SeaRoar(a)] : Array.Empty<Clip>(), .. r.Leaps ? [Leap(a)] : Array.Empty<Clip>(), .. r.Flops ? [Flop(a, body)] : Array.Empty<Clip>(), .. a.Shelled ? [HaulOut(a, body)] : Array.Empty<Clip>(), FishDeath(a),
        ];
    }

    /// <summary>A wave that runs down the body.</summary>
    /// <param name="t">In waves.</param>
    private static void Undulate(Anatomy a, Stroke s, float t, float amount)
    {
        var r = a.Recipe;
        float w = r.Wriggle, waves = 1 / (1.5f - 0.85f * w), size = amount * (0.17f + 0.05f * w) * (r.Flukes ? 0.85f : 1) * (1 - 0.85f * r.Rowing);
        for (int k = 0; k < s.Side.Length; k++)
        {
            float slope = MathF.Atan(-(Place(a.Chain[k].At + 0.01f) - Place(a.Chain[k].At - 0.01f)) / 0.04f);
            if (r.Flukes) s.Up[k] += slope * Flex(a, k); else s.Side[k] += slope * Flex(a, k);
        }
        float middle = Place(0.46f);
        s.At += r.Flukes ? new Vector3(0, middle, 0) : new Vector3(middle, 0, 0);

        float Place(float u)
        {
            float x = MathF.Min(u, 1.3f), stiff = 0.10f + 0.90f * x * x * x, loose = 0.32f + 0.68f * x;
            return size * (stiff + (loose - stiff) * w) * MathF.Sin((t - u * waves) * MathF.Tau);
        }
    }

    /// <summary>The body in one bend: towards the left, or front and rear both up.</summary>
    private static void Curl(Anatomy a, Stroke s, float side, float up = 0, float front = 1, float rear = 1)
    {
        for (int k = 0; k < s.Side.Length; k++)
        {
            float from = 0.46f - a.Chain[k].At, x = from > 0 ? from / 0.46f * front : from / 0.60f * rear;
            x *= Flex(a, k);
            s.Side[k] += side * x; s.Up[k] += up * x;
        }
    }

    /// <summary>Wing beats of a ray: the tips come later and swing farther.</summary>
    private static Func<int, int, (float, float)> Flapping(Anatomy a, float t, float amount) =>
        (_, bone) => (amount * (0.22f + 0.10f * bone + 0.12f * a.Recipe.DiscSharp * bone) * MathF.Sin((t - 0.13f * bone) * MathF.Tau), 0);

    private static Clip Cruise(Anatomy a, string name, float speed, float amount)
    {
        var r = a.Recipe;
        bool fast = name == "Dash";
        float length = SwimSize(a), duration = (a.Ray ? 1.0f : 0.62f + 0.12f * r.Wriggle) * (fast ? 1.25f : 1) * length / speed;
        return Sample(a, name, duration, speed, t =>
        {
            var s = Drift(a);
            float wave = MathF.Sin(t * MathF.Tau);
            if (a.Ray)
            {
                s.Fins = Flapping(a, t, amount * 1.1f);
                s.At.Y = -0.05f * amount * MathF.Sin((t - 0.08f) * MathF.Tau);
                s.Pitch = 0.05f * amount * MathF.Cos((t - 0.05f) * MathF.Tau);
                Curl(a, s, 0, 0.06f * wave, 0, 1);
                return SolveSwim(a, s);
            }
            if (r.Rowing > 0.02f) { Row(a, s, t, amount); return SolveSwim(a, s); }
            Undulate(a, s, t, amount);
            s.Roll = r.Flukes ? 0 : 0.03f * wave;
            float fold = fast ? 0.55f : 0.10f;
            s.Fins = (side, bone) => bone == 0 ? (0.07f * MathF.Sin((t + 0.1f) * MathF.Tau) * (r.Flukes ? 1 : side) - fold * 0.2f, fold) : (0.04f * MathF.Sin(t * MathF.Tau) * side, fold * 0.15f);
            s.Lamp = 0.10f * wave;
            return SolveSwim(a, s);
        }, lively: true);
    }

    /// <summary>Hangs in the water, sculling with its side fins and breathing.</summary>
    private static Clip Hover(Anatomy a)
    {
        var r = a.Recipe;
        float length = SwimSize(a), beat = Math.Clamp(0.9f * MathF.Pow(length, 0.35f), 0.5f, 2.6f);
        int beats = Math.Max(3, (int)MathF.Round(5.5f / beat));
        return Sample(a, "Idle", beats * beat, 0, t =>
        {
            var s = Drift(a);
            float slow = MathF.Sin(t * MathF.Tau), turn = MathF.Sin(t * MathF.Tau * beats);
            s.At = new(0.02f * MathF.Sin(t * MathF.Tau * 2), 0.035f * slow, 0.02f * MathF.Cos(t * MathF.Tau));
            s.Pitch = 0.03f * MathF.Cos(t * MathF.Tau);
            s.Yaw = 0.05f * MathF.Sin(t * MathF.Tau + 1);
            s.Lamp = 0.16f * MathF.Sin(t * MathF.Tau * 2) + 0.05f * turn;
            if (a.Ray) { s.Fins = Flapping(a, t * beats / 2, 0.42f); return SolveSwim(a, s); }
            Undulate(a, s, t * beats * (beats > 5 ? 0.5f : 1), 0.38f);
            bool sculls = r.Gills == 1;
            s.Fins = (side, bone) => (0.10f * MathF.Sin((t * beats + bone * 0.12f) * MathF.Tau) * (sculls ? 1 : 0.6f), sculls ? 0.24f * MathF.Sin((t * beats + (side > 0 ? 0 : 0.5f) - bone * 0.10f) * MathF.Tau) : 0);
            if (sculls || r.Attack == AttackKind.Bite && r.Wriggle > 0.9f) s.Jaw = 0.07f + 0.07f * turn;
            return SolveSwim(a, s);
        }, lively: beats > 8);
    }

    /// <summary>Tips its nose to the food and snaps it up, three times. The big filter feeders take the whole sea in one gulp.</summary>
    private static Clip FishEat(Anatomy a)
    {
        var r = a.Recipe;
        bool gulps = r.Grooves > 0.02f || r.Teeth <= 0.001f && SwimSize(a) > 5;
        int bites = gulps ? 1 : 3;
        float duration = gulps ? 6 : Math.Clamp(3.4f * MathF.Pow(SwimSize(a), 0.18f), 2.2f, 5), wide = gulps ? 0.85f : 0.45f;
        return Sample(a, "Eat", duration, 0, t =>
        {
            var s = Drift(a);
            float phase = Wrap(t * bites), reach = Hold(phase, gulps ? 0.12f : 0.22f, gulps ? 0.92f : 0.72f, gulps ? 0.28f : 0.18f), open = Hold(phase, gulps ? 0.14f : 0.26f, gulps ? 0.78f : 0.55f, gulps ? 0.24f : 0.13f);
            s.Pitch = gulps ? 0.14f * reach : -0.30f - 0.08f * reach;
            s.At = new(0, 0, 0.16f * reach);
            if (a.Necked) { s.Pitch *= 0.45f; Crane(a, s, 0.5f * MathF.Sin(t * MathF.Tau) * reach, -0.95f * reach); }
            s.Jaw = wide * open;
            s.Yaw = gulps ? 0 : 0.10f * MathF.Sin(t * MathF.Tau);
            if (a.Ray) s.Fins = Flapping(a, t * 3, 0.45f);
            else
            {
                Undulate(a, s, t * bites * (gulps ? 3 : 2), 0.45f);
                s.Fins = (side, bone) => (0.10f * MathF.Sin((t * bites * 2 + bone * 0.1f) * MathF.Tau), 0.18f * MathF.Sin((t * bites * 2 + (side > 0 ? 0 : 0.5f)) * MathF.Tau) - 0.15f * reach);
            }
            return SolveSwim(a, s);
        }, lively: true);
    }

    private static Clip FishLook(Anatomy a)
    {
        float duration = Math.Clamp(4 * MathF.Pow(SwimSize(a), 0.15f), 3, 7);
        return Sample(a, "Look", duration, 0, t =>
        {
            var s = Drift(a);
            float left = Hold(t, 0.05f, 0.44f, 0.12f), right = Hold(t, 0.46f, 0.90f, 0.13f), turn = left - right;
            Undulate(a, s, t * 3, 0.30f);
            Curl(a, s, 0.42f * turn, 0, 1, 0.7f);
            if (a.Necked) Crane(a, s, 0.75f * turn, 0.35f * (left + right));
            s.Yaw = 0.42f * turn * (a.Necked ? 0.3f : 1); s.Roll = -0.14f * turn;
            s.Pitch = 0.10f * (left - right);
            s.Fins = a.Ray ? (side, bone) => (0.10f * MathF.Sin(t * MathF.Tau * 3 - bone) + 0.16f * turn * side, 0) : (side, bone) => (0.10f * MathF.Sin(t * MathF.Tau * 3), -0.22f * MathF.Max(0, turn * side) + 0.12f * MathF.Sin((t * 3 + side * 0.25f) * MathF.Tau));
            s.Lamp = 0.12f * MathF.Sin(t * MathF.Tau * 3);
            return SolveSwim(a, s);
        });
    }

    // ---------------------------------------------------------------- fighting

    private static Clip FishAttack(Anatomy a)
    {
        var r = a.Recipe;
        float quick = Math.Clamp(MathF.Pow(SwimSize(a), 0.28f), 0.7f, 2.4f);
        var kind = r.Attack switch { AttackKind.Lash or AttackKind.Slash or AttackKind.Butt => r.Attack, AttackKind.Threat when r.Puff > 0.02f => AttackKind.Threat, AttackKind.Strike when a.Necked && a.Jawed => AttackKind.Strike, AttackKind.Swipe when a.PaddleLine.Count > 0 && a.FinLine.Count > 0 => AttackKind.Swipe, AttackKind.Snap when a.Jawed => AttackKind.Snap, _ when a.Jawed => AttackKind.Bite, _ => AttackKind.Butt };
        var (duration, hit) = kind switch { AttackKind.Threat => (4.0f, 0.24f), AttackKind.Lash => (1.7f * quick, 0.48f), AttackKind.Slash => (1.4f * quick, 0.46f), AttackKind.Strike => (1.5f * quick, 0.44f), AttackKind.Swipe => (1.4f * quick, 0.46f), AttackKind.Snap => (2.4f * quick, 0.30f), _ => (1.5f * quick, 0.42f) };
        return Sample(a, "Attack", duration, 0, Soft(duration, kind switch { AttackKind.Threat => Swell, AttackKind.Lash => a.Ray ? Sting : Slap, AttackKind.Slash => Slash, AttackKind.Strike => t => Strike(a, t), AttackKind.Swipe => t => Swat(a, t), AttackKind.Snap => t => GrabAndRoll(a, t), _ => Lunge }), loops: false, rate: 60) with { Contact = duration * hit };

        // Coils up, shoots ahead, and shakes what it caught.
        Pose Lunge(float t)
        {
            var s = Drift(a);
            float coil = Hold(t, 0.02f, 0.40f, 0.17f) * (1 - Ease((t - 0.27f) / 0.10f)), dash = Ease((t - 0.27f) / 0.14f) * (1 - Ease((t - 0.58f) / 0.40f)), shake = Hold(t, 0.43f, 0.72f, 0.06f) * MathF.Sin((t - 0.43f) * MathF.Tau * 9);
            bool bites = kind == AttackKind.Bite;
            s.At = new(0, -0.05f * coil, -0.22f * coil + 0.85f * dash);
            if (r.Flukes) Curl(a, s, 0, 0.45f * coil); else if (!a.Ray) Curl(a, s, 0.55f * coil, 0, 1, -1);
            if (!a.Ray) Undulate(a, s, t * 7, 1.1f * Hold(t, 0.24f, 0.98f, 0.10f));
            s.Jaw = bites ? 0.75f * Hold(t, 0.20f, 0.43f, 0.05f) + 0.10f * Hold(t, 0.42f, 0.70f, 0.03f) : 0;
            s.Pitch = 0.16f * Hold(t, 0.20f, 0.42f, 0.08f) - (bites ? 0 : 0.20f * Hold(t, 0.38f, 0.60f, 0.06f));
            Curl(a, s, (bites ? 0.34f : 0.10f) * shake, 0, 1, 0.5f);
            s.Roll = 0.25f * shake * (bites ? 1 : 0);
            float fold = 0.45f * dash;
            s.Fins = a.Ray ? (_, bone) => (0.35f * coil - (0.30f + 0.12f * bone) * Hold(t, 0.27f, 0.55f, 0.08f), 0.10f * dash) : (_, bone) => (0, bone == 0 ? fold - 0.25f * coil : 0.1f * fold);
            return SolveSwim(a, s);
        }

        // Whips its sword through a shoal: back over to one side, then across to the other.
        Pose Slash(float t)
        {
            var s = Drift(a);
            float back = Ease(t / 0.30f) * (1 - Ease((t - 0.34f) / 0.16f)), over = Ease((t - 0.36f) / 0.16f) * (1 - Ease((t - 0.60f) / 0.38f)), ahead = Hold(t, 0.28f, 0.96f, 0.18f), turn = back - over;
            s.At = new(0, 0, -0.15f * back + 0.55f * ahead);
            s.Yaw = 0.55f * turn; s.Roll = 0.22f * turn;
            Curl(a, s, 0.40f * turn, 0, 1, 1);
            Undulate(a, s, t * 5, 0.6f * Hold(t, 0.05f, 0.95f, 0.15f));
            s.Fins = (_, bone) => (0, bone == 0 ? 0.35f * ahead : 0);
            return SolveSwim(a, s);
        }

        // Stands on its head and brings the tail down.
        Pose Slap(float t)
        {
            var s = Drift(a);
            float raise = Ease(t / 0.34f) * (1 - Ease((t - 0.38f) / 0.11f)), down = Ease((t - 0.40f) / 0.10f) * (1 - Ease((t - 0.56f) / 0.42f)), tip = Hold(t, 0.02f, 0.94f, 0.26f);
            s.Pitch = -0.42f * tip;
            // The front end of each stretch goes down where the tail goes up.
            Curl(a, s, 0, 0.75f * raise - 0.55f * down, 0.35f, 1.2f);
            s.At = new(0, 0.10f * raise, 0);
            s.Fins = (_, bone) => (bone == 0 ? 0.35f * raise - 0.20f * down : 0, 0);
            return SolveSwim(a, s);
        }

        // Throws its tail forward over its own back, sting first.
        Pose Sting(float t)
        {
            var s = Drift(a);
            float draw = Hold(t, 0.02f, 0.42f, 0.18f), strike = Ease((t - 0.34f) / 0.14f) * (1 - Ease((t - 0.58f) / 0.38f));
            for (int k = 0; k < s.Up.Length; k++) s.Up[k] = (0.30f * draw * (1 - strike) + 2.35f * strike) * MathF.Max(0, a.Chain[k].At - 0.52f) / -0.48f;
            s.Pitch = 0.18f * draw - 0.42f * strike;
            s.At = new(0, 0.08f * draw, 0.10f * strike);
            s.Fins = (_, bone) => (0.25f * draw * (1 - strike) - 0.26f * strike, 0);
            return SolveSwim(a, s);
        }

        // Swallows water until nobody could swallow it.
        Pose Swell(float t)
        {
            var s = Drift(a);
            float full = Ease((t - 0.04f) / 0.20f) * (1 - Ease((t - 0.72f) / 0.26f)), held = Hold(t, 0.22f, 0.76f, 0.05f);
            s.Puff = full * (1 + 0.05f * MathF.Sin(t * MathF.Tau * 7) * held);
            s.Jaw = 0.22f * Hold(t, 0.02f, 0.24f, 0.05f) * (0.6f + 0.4f * MathF.Sin(t * MathF.Tau * 16)) + 0.12f * Hold(t, 0.74f, 0.96f, 0.06f);
            s.Roll = 0.16f * held * MathF.Sin(t * MathF.Tau * 3); s.Yaw = 0.14f * held * MathF.Sin(t * MathF.Tau * 2);
            Undulate(a, s, t * 9, 0.45f * Hold(t, 0.02f, 0.98f, 0.1f));
            float busy = Hold(t, 0.02f, 0.98f, 0.06f);
            s.Fins = (side, bone) => (0.22f * busy * MathF.Sin((t * 22 + bone * 0.1f) * MathF.Tau), 0.25f * busy * MathF.Sin((t * 22 + side * 0.25f) * MathF.Tau));
            return SolveSwim(a, s);
        }
    }

    // ---------------------------------------------------------------- out of the water

    /// <summary>
    /// Up through the surface, which is where the clip has its origin, in the arc of a thrown stone, and back in. A big whale
    /// does not dive back: it rolls over and falls on its side.
    /// </summary>
    private static Clip Leap(Anatomy a)
    {
        var r = a.Recipe;
        float length = SwimSize(a), high = MathF.Min(length * 0.9f, 1.1f + 0.28f * length), deep = length * 0.65f + MathF.Max(r.Sword, r.Tusk) * r.Size * 0.8f;
        float lift = MathF.Sqrt(2 * Gravity * (high + deep)), duration = 2 * lift / Gravity, speed = lift * 0.55f;
        bool falls = r.Flukes && length > 6, ray = a.Ray;
        float leaves = (lift - MathF.Sqrt(2 * Gravity * high)) / Gravity;
        return Sample(a, "Leap", duration, speed, t =>
        {
            var s = Drift(a);
            float time = t * duration, rise = lift - Gravity * time, over = Ease((t - 0.30f) / 0.50f);
            s.At.Y = (lift * time - 0.5f * Gravity * time * time - deep) / r.Size;
            float along = MathF.Atan2(rise, speed);
            s.Pitch = falls ? 1.05f * (1 - Ease((t - 0.45f) / 0.50f)) + 0.05f : ray ? along * 0.55f : along * 0.92f;
            s.Roll = falls ? 2.2f * over : 0;
            // The body follows the arc.
            Curl(a, s, 0, falls ? 0.25f * Hold(t, 0.25f, 0.85f, 0.2f) : -0.26f * Hold(t, 0.12f, 0.92f, 0.25f));
            float beat = Hold(t, -0.2f, 0.34f, 0.18f) + Hold(t, 0.80f, 1.3f, 0.14f);
            if (!ray) Undulate(a, s, t * MathF.Max(2, MathF.Round(duration * 3 / MathF.Max(0.6f, MathF.Sqrt(length)))), 0.9f * beat);
            s.Fins = ray ? (_, bone) => (0.35f * MathF.Sin((t * 2 - 0.12f * bone) * MathF.Tau), 0) : (_, bone) => (bone == 0 ? (falls ? 0.7f : 0.15f) * Hold(t, 0.2f, 0.85f, 0.2f) : 0, bone == 0 ? 0.25f * beat : 0);
            return SolveSwim(a, s);
        }, loops: false);
    }

    /// <summary>Lies on its side on dry land and throws itself about. Here the origin is on the ground.</summary>
    private static Clip Flop(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        float beat = Math.Clamp(0.30f * MathF.Pow(SwimSize(a), 0.3f), 0.16f, 0.5f);
        int beats = 8;
        return Sample(a, "Flop", beats * beat * 1.4f, 0, t =>
        {
            var s = Drift(a);
            // Two bursts with a pause to gasp between them.
            float burst = MathF.Max(Hold(t, 0.02f, 0.44f, 0.05f), Hold(t, 0.56f, 0.90f, 0.05f)), swing = MathF.Sin(t * MathF.Tau * beats) * burst;
            s.Roll = a.Ray ? 0.10f * swing : MathF.PI / 2 + 0.22f * MathF.Sin(t * MathF.Tau * beats + 1) * burst;
            if (a.Ray) s.Fins = (side, bone) => (0.45f * swing + 0.05f, 0);
            else { Curl(a, s, 0.62f * swing + 0.10f); s.Fins = (side, bone) => (0.25f * swing, 0.1f); }
            s.Yaw = 0.35f * MathF.Sin(t * MathF.Tau) + 0.10f * swing;
            s.Jaw = 0.10f + 0.16f * (1 - burst) * (0.5f - 0.5f * MathF.Cos(t * MathF.Tau * 12)) + 0.12f * burst;
            float hop = burst * 0.24f * MathF.Pow(MathF.Abs(MathF.Sin(t * MathF.Tau * beats)), 1.5f);
            return Grounded(a, body, s, hop);
        }, lively: true, rate: 60);
    }

    /// <summary>Moves the body up or down until its lowest point is this high above the ground.</summary>
    private static Pose Grounded(Anatomy a, AnimalMesh body, Stroke s, float above)
    {
        s.At.Y = 0;
        var pose = SolveSwim(a, s);
        s.At.Y = above + 0.004f - LowestSkin(a, body, pose);
        return SolveSwim(a, s);
    }

    /// <summary>Height of the lowest point of the skin, in units of the body.</summary>
    private static float LowestSkin(Anatomy a, AnimalMesh body, Pose pose, bool flippers = true)
    {
        var world = World(a, pose);
        float size = a.Recipe.Size, low = float.MaxValue;
        for (int b = 0; b < world.Length; b++) world[b] = Matrix4x4.CreateTranslation(-a[b]) * world[b];
        foreach (var v in body.Vertices)
        {
            if (!flippers && a.Bones[(int)(v.Joints & 255)].Name.StartsWith("Fin")) continue;
            float y = 0;
            for (int k = 0; k < 4 && v.Weights[k] > 0; k++) y += Vector3.Transform(v.Position / size, world[v.Joints >> k * 8 & 255]).Y * v.Weights[k];
            low = MathF.Min(low, y);
        }
        return low;
    }

    /// <summary>A last shiver, and then it turns its belly to the sky.</summary>
    private static Clip FishDeath(Anatomy a)
    {
        var r = a.Recipe;
        float duration = Math.Clamp(3.4f * MathF.Pow(SwimSize(a), 0.15f), 2.6f, 6);
        return Sample(a, "Death", duration, 0, t =>
        {
            var s = Drift(a);
            float limp = Ease((t - 0.10f) / 0.75f), over = Ease((t - 0.22f) / 0.62f), shiver = Hold(t, 0, 0.34f, 0.06f);
            Undulate(a, s, t * 6, 0.9f * shiver * (1 - t));
            s.Roll = (MathF.PI - 0.12f) * over + 0.08f * MathF.Sin(t * MathF.Tau * 1.5f) * over * (1 - t);
            s.Pitch = 0.16f * MathF.Sin(MathF.PI * t) - 0.10f * limp;
            s.At.Y = -0.12f * MathF.Sin(MathF.PI * MathF.Min(1, t * 1.2f)) + 0.10f * limp;
            Curl(a, s, r.Flukes ? 0.06f * limp : 0.16f * limp, -0.12f * limp);
            s.Jaw = 0.24f * limp + 0.10f * shiver;
            s.Fins = (_, bone) => ((a.Ray ? -0.20f : -0.12f) * limp, 0.10f * limp);
            return SolveSwim(a, s);
        }, loops: false);
    }

    // ---------------------------------------------------------------- posing

    private static Pose SolveSwim(Anatomy a, Stroke s)
    {
        var r = a.Recipe;
        int n = a.Bones.Count, hips = a["Hips"];
        var pose = new Pose(n);
        var world = new Quaternion[n];
        var known = new bool[n];
        for (int i = 1; i < n; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        pose.Translations[hips] += s.At;
        var frame = Quaternion.CreateFromAxisAngle(Vector3.UnitY, s.Yaw) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, -s.Pitch) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -s.Roll);
        for (int k = 0; k < a.Chain.Count; k++)
        {
            int bone = a.Chain[k].Bone;
            world[bone] = frame * Turn(-s.Up[k], s.Side[k]);
            known[bone] = true;
        }
        world[0] = Quaternion.Identity;
        for (int i = 1; i < n; i++)
        {
            int parent = a.Bones[i].Parent;
            if (known[i]) { pose.Rotations[i] = Quaternion.Normalize(Quaternion.Conjugate(world[parent]) * world[i]); continue; }
            pose.Rotations[i] = Own(i);
            world[i] = world[parent] * pose.Rotations[i];
        }
        if (s.Puff > 0 && a.Find("PuffUp") is >= 0 and var puff)
        {
            float wide = s.Puff * r.Puff * 0.55f;
            for (int k = 0; k < 8; k++) pose.Translations[puff + k] += new Vector3(MathF.Sin(k * MathF.Tau / 8), MathF.Cos(k * MathF.Tau / 8), 0) * wide;
            // The side fins sit on the skin.
            if (a.Find("Fin1L") is >= 0 and var left) { pose.Translations[left] += Vector3.UnitX * wide * 0.75f; pose.Translations[a["Fin1R"]] -= Vector3.UnitX * wide * 0.75f; }
        }
        return pose;

        Quaternion Own(int i)
        {
            string name = a.Bones[i].Name;
            if (name == "Jaw") return Turn(s.Jaw, 0);
            if (name is "Rod" or "Lamp") return Turn(s.Lamp * 1.2f, s.Lamp * 0.5f);
            bool fin = name.StartsWith("Fin"), hind = name.StartsWith("Hind");
            bool paddle = name.StartsWith("Paddle");
            if (!fin && !hind && !paddle) return Quaternion.Identity;
            int side = name[^1] == 'L' ? 1 : -1, bone = fin ? name[3] - '1' : paddle ? name[6] - '1' : name.Length > 5 ? 1 : 0;
            var (up, back) = fin ? s.Fins(side, bone) : paddle ? (s.Hind ?? s.Fins)(side, bone) : s.Hind?.Invoke(side, bone) ?? default;
            var turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, back * side) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, up * side);
            float feather = bone > 0 || hind ? 0 : fin ? s.Feather(side) : s.HindFeather(side);
            if (feather == 0) return turn;
            var axis = (fin ? a.FinFrame : a.HindFrame).Out;
            return turn * Quaternion.CreateFromAxisAngle(axis with { X = axis.X * side }, feather * side);
        }
    }
}
