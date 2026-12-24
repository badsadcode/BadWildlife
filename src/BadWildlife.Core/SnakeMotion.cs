using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// A snake is posed by saying where each stretch of its spine points, from the head to the tail; places follow from that, so its
/// length never changes. Slithering, every stretch goes where the one before it went, which is why nothing slides sideways.
/// </summary>
public static partial class Motion
{
    /// <summary>Directions of the spine, from behind the head to the tail. Angles in radians, lengths in units of the resting body.</summary>
    private sealed class Slink(int stretches)
    {
        /// <summary>To the left, upwards (its front end higher than its rear), and around its own axis.</summary>
        public readonly float[] Yaw = new float[stretches], Pitch = new float[stretches], Roll = new float[stretches];
        /// <summary>Height of each joint above where it would lie on the ground.</summary>
        public readonly float[] Raise = new float[stretches + 1];
        /// <summary>The head's own direction; it does not follow the neck.</summary>
        public float HeadYaw, HeadPitch, HeadRoll;
        /// <summary>Lower jaw down; the rest from 0 to 1.</summary>
        public float Jaw, Tongue, Fangs, Hood;
        /// <summary>Where the root in the middle of the body is, seen from above.</summary>
        public float X, Z;
        /// <summary>Above the ground, for all of it.</summary>
        public float Lift;

        public Slink Copy()
        {
            var c = new Slink(Yaw.Length) { HeadYaw = HeadYaw, HeadPitch = HeadPitch, HeadRoll = HeadRoll, Jaw = Jaw, Tongue = Tongue, Fangs = Fangs, Hood = Hood, X = X, Z = Z, Lift = Lift };
            Yaw.CopyTo(c.Yaw, 0); Pitch.CopyTo(c.Pitch, 0); Roll.CopyTo(c.Roll, 0); Raise.CopyTo(c.Raise, 0);
            return c;
        }
    }

    private const float MiddleZ = -0.3f;

    /// <summary>Distances along the spine, from the head: of every joint, and of the middle of every stretch between them.</summary>
    private static (float[] Joints, float[] Middles) Distances(Anatomy a)
    {
        var joints = a.CoilJoints.Select(j => a.CoilJoints[0].Z - j.Z).ToArray();
        return (joints, [.. joints.Zip(joints.Skip(1), (p, q) => (p + q) / 2)]);
    }

    private static IReadOnlyList<Clip> BuildSnake(Anatomy a)
    {
        var r = a.Recipe;
        bool side = r.Gait == GaitKind.Sidewind;
        return
        [
            SnakeIdle(a),
            side ? Sidewind(a, "Walk", 0.45f) : Slither(a, "Walk", 0.38f, 1),
            side ? Sidewind(a, "Run", 1.3f) : Slither(a, "Run", 1.35f, 0.85f),
            SnakeEat(a), SnakeLook(a), SnakeAttack(a),
            .. r.Swims ? [SnakeSwim(a)] : Array.Empty<Clip>(),
            SnakeDeath(a),
        ];
    }

    // ---------------------------------------------------------------- lying about

    /// <summary>How much of the front is held clear of the rest.</summary>
    private static float FreeFront(AnimalRecipe r) => MathF.Max(0.65f + 0.85f * r.RearUp, r.Attack == AttackKind.Constrict ? 1.45f : 0);
    private static float Rise(AnimalRecipe r) => 0.18f + 1.28f * r.RearUp;

    /// <summary>What the snake does when it does nothing: it lies in a coil or in loose bends, its front raised as far as it likes.</summary>
    private static Slink Resting(Anatomy a)
    {
        var r = a.Recipe;
        var (joints, middles) = Distances(a);
        int count = middles.Length;
        var p = new Slink(count);
        float free = FreeFront(r), whole = joints[^1];
        var rng = new Rng(Rng.Key(r.Seed, 6200));
        float hand = rng.Value() < 0.5f ? -1 : 1, start = 1.9f;
        if (r.Coil > 0.05f)
        {
            // From the inside out, each turn as far from the last as the body is wide, and resting a little on the next one out.
            const float step = 0.01f;
            float tight = r.Coil, apart = 2.0f + (0.90f - 2.0f) * tight, turned = start, across = r.ChestWidth * (0.95f + 0.9f * (1 - tight)), turns = 0;
            var angles = new List<float>();
            for (float s = free; s <= whole + step; s += step)
            {
                angles.Add(turned);
                float turn = step / across, wide = 2 * a.SnakeRadius(s / whole) * a.SnakeFlat(s / whole);
                turned += turn;
                turns += turn / MathF.Tau;
                across += apart * wide * turn / MathF.Tau;
            }
            for (int k = 0; k < count; k++) if (middles[k] > free) p.Yaw[k] = angles[Math.Clamp((int)((middles[k] - free) / step), 0, angles.Count - 1)];
            float pile = r.ChestDepth * 0.40f * Ease((tight - 0.55f) / 0.4f);
            for (int k = 0; k <= count; k++)
            {
                float turn = joints[k] <= free ? 0 : (angles[Math.Clamp((int)((joints[k] - free) / step), 0, angles.Count - 1)] - start) / MathF.Tau;
                p.Raise[k] = pile * MathF.Max(0, turns - 1 - turn); // the outermost turn lies on the ground
            }
        }
        else
        {
            float shift = rng.Value() * 0.6f;
            for (int k = 0; k < count; k++)
                if (middles[k] > free) { float s = (middles[k] - free) / (whole - free); p.Yaw[k] = start * 0.75f * MathF.Cos(MathF.Tau * (1.65f * s + 0.25f * s * s)) * (1 - 0.25f * s) + shift * MathF.Sin(MathF.PI * s); }
            start *= 0.75f;
        }
        for (int k = 0; k < count && middles[k] <= free; k++)
        {
            float x = 1 - middles[k] / free; // 0 where it leaves the rest, 1 at the head
            p.Yaw[k] = start * (1 - Coat.Smooth(0, 0.62f, x)) - 0.55f * MathF.Sin(MathF.PI * Coat.Smooth(0.15f, 1, x)) * (1 - 0.7f * r.RearUp);
        }
        Raised(a, p, Rise(r));
        for (int k = 0; k < count; k++) p.Yaw[k] *= hand;
        if (r.Rattle > 0.02f) for (int i = 1; i <= 3; i++) p.Pitch[count - i] = -(0.95f - 0.22f * i);

        // Centred on what lies on the ground.
        var solved = Joints(a, p);
        var resting = Enumerable.Range(0, count).Where(k => middles[k] > free).Select(k => solved[k]).ToArray();
        (p.X, p.Z) = (-resting.Average(v => v.X), MiddleZ - resting.Average(v => v.Z));
        return p;
    }

    /// <summary>Lifts the front: up from the ground at this angle, and level again behind the head.</summary>
    private static void Raised(Anatomy a, Slink p, float angle, float drop = 0)
    {
        var (_, middles) = Distances(a);
        float free = FreeFront(a.Recipe);
        for (int k = 0; k < middles.Length && middles[k] <= free; k++)
        {
            float x = 1 - middles[k] / free;
            p.Pitch[k] = angle * Coat.Smooth(-0.12f, 0.24f, x) * (1 - 0.55f * Coat.Smooth(0.74f, 1.02f, x)) - drop * Coat.Smooth(0.30f, 0.80f, x);
        }
    }

    /// <summary>Adds a turn of the front, more towards the head.</summary>
    private static void Aim(Anatomy a, Slink p, float yaw, float pitch = 0)
    {
        var (_, middles) = Distances(a);
        float free = FreeFront(a.Recipe);
        for (int k = 0; k < middles.Length && middles[k] <= free; k++)
        {
            float x = 1 - middles[k] / free;
            p.Yaw[k] += yaw * x; p.Pitch[k] += pitch * MathF.Sin(MathF.PI * x);
        }
        p.HeadYaw += yaw;
    }

    /// <summary>Shakes the end of the tail from side to side.</summary>
    private static void Shake(Slink p, float cycles, float amount)
    {
        for (int i = 1; i <= 3; i++) p.Yaw[^i] += amount * (0.5f - 0.13f * i) * MathF.Sin(cycles * MathF.Tau);
    }

    private static float AtRest(AnimalRecipe r) => r.RearUp > 0.5f ? 0.80f : 0; // whoever stands up shows its hood

    private static Clip SnakeIdle(Anatomy a)
    {
        var r = a.Recipe;
        var rest = Resting(a);
        float duration = Math.Clamp(6.5f * MathF.Pow(r.Size * 3, 0.15f), 5, 9);
        return Sample(a, "Idle", duration, 0, t =>
        {
            var p = rest.Copy();
            float sway = MathF.Sin(t * MathF.Tau * 2), look = Hold(t, 0.30f, 0.52f, 0.07f) * 0.40f - Hold(t, 0.62f, 0.86f, 0.07f) * 0.35f;
            Aim(a, p, look * 0.8f + sway * 0.06f * r.RearUp, 0.02f * MathF.Sin(t * MathF.Tau * 3));
            p.Hood = AtRest(r) * (1 + 0.08f * MathF.Sin(t * MathF.Tau * 3));
            p.Tongue = Flick(t, 0.08f) + Flick(t, 0.18f) + Flick(t, 0.44f) + Flick(t, 0.74f) + Flick(t, 0.92f);
            return Solve(a, p);
        });
    }

    private static Clip SnakeLook(Anatomy a)
    {
        var r = a.Recipe;
        var rest = Resting(a);
        const float duration = 5;
        return Sample(a, "Look", duration, 0, t =>
        {
            var p = rest.Copy();
            float left = Hold(t, 0.12f, 0.44f, 0.08f), right = Hold(t, 0.48f, 0.86f, 0.10f), alert = Hold(t, 0, 0.98f, 0.10f);
            Raised(a, p, MathF.Min(1.5f, Rise(r) + 0.35f * alert));
            Aim(a, p, (left - right) * 0.85f);
            p.Hood = AtRest(r) + (1 - AtRest(r)) * alert;
            p.Tongue = Flick(t, 0.05f) + Flick(t, 0.24f) + Flick(t, 0.33f) + Flick(t, 0.60f) + Flick(t, 0.72f);
            if (r.Rattle > 0.02f) Shake(p, t * duration * 13, alert);
            return Solve(a, p);
        }, lively: r.Rattle > 0.02f, rate: r.Rattle > 0.02f ? 60 : FramesPerSecond);
    }

    /// <summary>Down over its own coils to the food, and then the jaws walk over it, one side after the other.</summary>
    private static Clip SnakeEat(Anatomy a)
    {
        var r = a.Recipe;
        var rest = Resting(a);
        const int gulps = 7;
        float down = 0, high = 3.2f;
        for (int i = 0; i < 22; i++)
        {
            float middle = (down + high) / 2;
            if (JawHeight(a, Solve(a, Stoop(middle, 0.5f, 0))) > 0.012f) down = middle; else high = middle;
        }
        return Sample(a, "Eat", 6, 0, t =>
        {
            float gulp = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * gulps), side = MathF.Sin(t * MathF.Tau * 3), swallow = Hold(t, 0.70f, 0.96f, 0.08f);
            var p = Stoop(down * (1 - 0.45f * swallow), 0.18f + 0.62f * gulp * (1 - 0.7f * swallow), 1);
            Aim(a, p, side * 0.10f * (1 - swallow));
            p.HeadRoll = side * 0.16f;
            p.Fangs = gulp * 0.6f * (1 - swallow);
            return Solve(a, p);
        });

        Slink Stoop(float drop, float jaw, float hood)
        {
            var p = rest.Copy();
            // A tall one leans over as well.
            Raised(a, p, Rise(r) * (1 - 0.35f * MathF.Min(1, drop)) + 0.15f, drop);
            for (int k = 0; k < p.Yaw.Length && p.Pitch[k] < 0; k++) p.Yaw[k] *= 0.4f;
            p.HeadPitch = -MathF.Min(0.55f, drop * 0.35f) + jaw * 0.45f;
            p.Jaw = jaw;
            p.Hood = AtRest(r) * 0.4f * hood;
            return p;
        }
    }

    // ---------------------------------------------------------------- getting about

    /// <summary>The path a snake follows: a row of even bends. Returns the place this far along it, for paths up to one wave long.</summary>
    private static (Func<float, Vector2> At, Vector2 PerWave) Path(float wave, float swing)
    {
        const int steps = 512;
        var points = new Vector2[steps + 1];
        for (int i = 0; i < steps; i++)
        {
            var (x, z) = MathF.SinCos(swing * MathF.Cos((i + 0.5f) / steps * MathF.Tau));
            points[i + 1] = points[i] + new Vector2(x, z) * wave / steps;
        }
        return (u =>
        {
            float t = u / wave, whole = MathF.Floor(t), at = (t - whole) * steps;
            int low = Math.Min((int)at, steps - 1);
            return whole * points[steps] + Vector2.Lerp(points[low], points[low + 1], at - low);
        }, points[steps]);
    }

    /// <summary>Metres per second for a snake of this length; long ones are faster, but not in proportion.</summary>
    private static float Pace(Anatomy a, float share) => share * MathF.Sqrt(a.Recipe.Size * 5);

    private static Clip Slither(Anatomy a, string name, float pace, float width)
    {
        var r = a.Recipe;
        var (joints, middles) = Distances(a);
        float whole = joints[^1], wave = whole / r.Waves, swing = r.Waviness * width, root = joints[Anatomy.SnakeBodyBones + 3];
        var (path, per) = Path(wave, swing);
        float speed = Pace(a, pace), duration = per.Y * r.Size / speed;
        bool fast = name == "Run";
        return Sample(a, name, duration, speed, t =>
        {
            var p = new Slink(middles.Length);
            for (int k = 0; k < middles.Length; k++) p.Yaw[k] = Heading(middles[k]);
            // The head is held up and looks where the snake is going, not where its neck is.
            float up = fast ? 0.32f : 0.16f;
            for (int k = 0; k < 4; k++) p.Pitch[k] = up * (k == 0 ? 0.4f : k == 3 ? 0.5f : 1);
            for (int k = 0; k < 2; k++) p.Yaw[k] *= k == 0 ? 0.62f : 0.85f;
            p.HeadYaw = p.Yaw[0] * 0.35f;
            var at = path(t * wave - root) - per * t;
            var middle = path(-root) + per * root / wave;
            (p.X, p.Z) = (at.X - middle.X, at.Y - middle.Y + root / wave * per.Y + MiddleZ);
            p.Tongue = fast ? 0 : Bump(t, 0.3f, 0.16f) + Bump(t, 0.75f, 0.16f);
            return Solve(a, p);

            float Heading(float s) => swing * MathF.Cos((t - s / wave) * MathF.Tau);
        }, lively: true);
    }

    /// <summary>
    /// How a viper crosses loose sand: loops of the body are lifted and set down farther on, while the parts on the ground lie still.
    /// It travels almost sideways, so the whole animal is turned until that way is ahead.
    /// </summary>
    private static Clip Sidewind(Anatomy a, string name, float pace)
    {
        var r = a.Recipe;
        var (joints, middles) = Distances(a);
        float whole = joints[^1], wave = whole / r.Waves, swing = MathF.Max(0.6f, r.Waviness * 1.15f), root = joints[Anatomy.SnakeBodyBones + 3];
        var (path, per) = Path(wave, swing);
        // Where the bends are steepest the body lies still; everything else moves past those places.
        var still = new Vector2(MathF.Sin(swing), MathF.Cos(swing)) * wave;
        var travel = per - still;
        float turn = -MathF.Atan2(travel.X, travel.Y), speed = Pace(a, pace), duration = travel.Length() * r.Size / speed, high = r.ChestDepth * 1.1f;
        var (sin, cos) = MathF.SinCos(turn);
        Vector2 Turned(Vector2 v) => new(v.X * cos + v.Y * sin, v.Y * cos - v.X * sin);
        var middle = Enumerable.Range(0, 32).Select(i => Turned(path(i / 32f * wave - root) - per * (i / 32f))).Aggregate((p, q) => p + q) / 32;
        return Sample(a, name, duration, speed, t =>
        {
            var p = new Slink(middles.Length);
            for (int k = 0; k < middles.Length; k++) p.Yaw[k] = turn + swing * MathF.Cos((t - middles[k] / wave) * MathF.Tau);
            for (int k = 0; k < joints.Length; k++) p.Raise[k] = high * MathF.Pow(0.5f - 0.5f * MathF.Cos((t - joints[k] / wave) * MathF.Tau), 1.5f);
            p.Pitch[0] = 0.10f; p.Pitch[1] = 0.25f; p.Pitch[2] = 0.15f;
            p.HeadYaw = p.Yaw[0] * 0.45f;
            var at = Turned(path(t * wave - root) - per * t) - middle;
            var lying = Turned(per) * ((root - whole / 2) / wave); // the middle of the body in the middle
            (p.X, p.Z) = (at.X - lying.X, at.Y - lying.Y);
            p.Tongue = name == "Run" ? 0 : Bump(t, 0.4f, 0.12f);
            return Solve(a, p);
        }, lively: true);
    }

    /// <summary>The same bends, but wider towards the tail, which pushes against the water.</summary>
    private static Clip SnakeSwim(Anatomy a)
    {
        var r = a.Recipe;
        var (joints, middles) = Distances(a);
        float whole = joints[^1], wave = whole / MathF.Max(1.2f, r.Waves * 0.85f), speed = Pace(a, 0.6f), duration = wave * r.Size * 0.62f / speed;
        return Sample(a, "Swim", duration, speed, t =>
        {
            var p = new Slink(middles.Length) { Z = MiddleZ, Lift = 0.001f };
            for (int k = 0; k < middles.Length; k++) p.Yaw[k] = r.Waviness * (0.35f + 0.85f * middles[k] / whole) * MathF.Cos((t - middles[k] / wave) * MathF.Tau);
            p.Pitch[1] = p.Pitch[2] = 0.10f;
            p.HeadYaw = p.Yaw[0] * 0.3f;
            // The middle stays in the middle.
            var solved = Joints(a, p);
            p.X = -solved.Average(v => v.X);
            return Solve(a, p);
        }, lively: true);
    }

    // ---------------------------------------------------------------- hunting

    /// <summary>
    /// Draws its neck into an S, throws its head ahead with the mouth wide open, bites and is back before anyone has seen it.
    /// A constrictor holds on, and lays a loop of itself around what it caught.
    /// </summary>
    private static Clip SnakeAttack(Anatomy a)
    {
        var r = a.Recipe;
        var rest = Resting(a);
        var (_, middles) = Distances(a);
        bool wraps = r.Attack == AttackKind.Constrict;
        float free = FreeFront(r), duration = (wraps ? 4.2f : 1.9f) * Math.Clamp(MathF.Pow(r.Size * 3, 0.2f), 0.75f, 1.35f), hit = wraps ? 0.24f : 0.44f, fast = 0.13f / duration;
        int seen = Enumerable.Range(0, middles.Length).First(k => middles[k] > free);
        float coy = 1 - r.RearUp, hand = MathF.Sign(rest.Yaw[seen]), loop = 2.2f, from = rest.Yaw[Enumerable.Range(0, middles.Length).First(k => middles[k] > loop)];
        return Sample(a, "Attack", duration, 0, Soft(duration, t =>
        {
            var p = rest.Copy();
            float warn = Ease(t / (hit * 0.55f)), strike = Ease((t - hit + fast) / fast), home = wraps ? Ease((t - 0.80f) / 0.20f) : Ease((t - hit - 0.06f) / 0.40f);
            float wind = warn * (1 - strike), wrap = wraps ? Ease((t - hit - 0.04f) / 0.20f) * (1 - home) : 0;
            float open = Ease((t - hit + fast * 1.5f) / fast) * (1 - Ease((t - hit - fast * 0.1f) / (fast * 0.6f)));
            for (int k = 0; k < middles.Length && middles[k] <= free; k++)
            {
                float x = 1 - middles[k] / free;
                // Drawn back: higher, and in a tighter S; whoever lies low has to pull in more to reach anywhere.
                float pitch = p.Pitch[k] + wind * (0.45f + 0.30f * coy) * MathF.Sin(MathF.PI * MathF.Min(1, x * 1.25f)), yaw = p.Yaw[k] + hand * wind * (0.75f + 1.0f * coy) * MathF.Sin(MathF.Tau * x);
                float ahead = strike * (1 - home), low = 0.20f - 0.34f * x;
                p.Pitch[k] = Mix(pitch, low, ahead);
                p.Yaw[k] = Mix(yaw, rest.Yaw[seen] * 0.5f * (1 - Coat.Smooth(0, 0.3f, x)), ahead);
            }
            if (wrap > 0)
                for (int k = 0; k < middles.Length && middles[k] <= loop; k++)
                {
                    float x = 1 - middles[k] / loop, squeeze = 1 + 0.10f * MathF.Sin((t - hit) / (0.8f - hit) * MathF.Tau * 3) * Hold(t, hit + 0.2f, 0.80f, 0.05f);
                    p.Yaw[k] = Mix(p.Yaw[k], from - hand * 1.30f * MathF.Tau * squeeze * x, wrap);
                    p.Pitch[k] = Mix(p.Pitch[k], 0.24f * MathF.Sin(MathF.PI * MathF.Min(1, x * 1.6f)) + 0.05f, wrap);
                }
            p.HeadYaw = Mix(0, p.Yaw[0], wrap);
            p.HeadPitch = 0.55f * open - 0.10f * wrap;
            p.Jaw = 0.85f * open + 0.16f * wrap;
            p.Fangs = open;
            p.Hood = Mix(AtRest(r), 1, warn * (1 - home));
            if (r.Rattle > 0.02f) Shake(p, t * duration * 14, Hold(t, 0, 0.92f, 0.08f));
            return Solve(a, p);
        }), loops: false, rate: 60) with { Contact = duration * hit };
    }

    /// <summary>Writhes, loosens its coils, rolls over from the head on and lies still, belly up.</summary>
    private static Clip SnakeDeath(Anatomy a)
    {
        var r = a.Recipe;
        var rest = Resting(a);
        var (joints, middles) = Distances(a);
        float whole = joints[^1], duration = Math.Clamp(3.2f * MathF.Pow(r.Size * 3, 0.2f), 2.6f, 4.5f);
        return Sample(a, "Death", duration, 0, t =>
        {
            var p = rest.Copy();
            float loose = Ease((t - 0.08f) / 0.70f), writhe = Hold(t, 0, 0.86f, 0.10f) * (1 - 0.6f * t), sink = Ease((t - 0.10f) / 0.42f);
            for (int k = 0; k < middles.Length; k++)
            {
                float s = middles[k] / whole;
                p.Yaw[k] = Mix(p.Yaw[k], p.Yaw[k] * 0.42f + 0.30f * MathF.Sin(9 * s), loose) + writhe * 0.55f * MathF.Sin(MathF.Tau * (t * 3.5f - s * 1.6f));
                p.Pitch[k] = p.Pitch[k] * (1 - sink) + writhe * (1 - sink) * 0.18f * MathF.Sin(MathF.Tau * (t * 3 - s * 2));
                p.Roll[k] = MathF.PI * Turned(s, t);
            }
            for (int k = 0; k < joints.Length; k++)
            {
                // On its side a flat body stands higher than on its belly.
                float s = joints[k] / whole, radius = a.SnakeRadius(s), flat = a.SnakeFlat(s), roll = MathF.PI * Turned(s, t);
                p.Raise[k] = p.Raise[k] * (1 - loose) + radius * (MathF.Sqrt(MathF.Pow(MathF.Cos(roll), 2) + MathF.Pow(flat * MathF.Sin(roll), 2)) - 1);
            }
            p.HeadRoll = MathF.PI * Turned(0, t);
            p.Raise[0] += r.HeadSize * (0.15f + 0.3f * (r.HeadFlat - 1) * MathF.Sin(p.HeadRoll)) * Turned(0, t);
            p.HeadYaw = p.Yaw[0] * loose;
            p.Jaw = 0.42f * Ease((t - 0.1f) / 0.3f);
            p.Tongue = 0.55f * Ease((t - 0.5f) / 0.3f);
            p.Hood = AtRest(r) * (1 - sink) + 0.15f;
            return Solve(a, p);
        }, loops: false);

        // A share of a half turn; the end of the tail stays on its belly.
        static float Turned(float s, float t) => Ease((t - 0.34f - s * 0.30f) / 0.30f) * Coat.Smooth(0.92f, 0.62f, s);
    }

    private static float Mix(float a, float b, float t) => a + (b - a) * t;

    // ---------------------------------------------------------------- posing

    private static Vector3 Heading(float yaw, float pitch)
    {
        var (sy, cy) = MathF.SinCos(yaw);
        var (sp, cp) = MathF.SinCos(pitch);
        return new(sy * cp, sp, cy * cp);
    }

    /// <summary>Which way each stretch points: what the pose asks for, on top of the slope that keeps the belly on the ground.</summary>
    private static (float Yaw, float Pitch, float Slope)[] Slopes(Anatomy a, Slink p)
    {
        var joints = a.CoilJoints;
        return [.. Enumerable.Range(0, joints.Count - 1).Select(k =>
        {
            var rest = joints[k] - joints[k + 1];
            float length = rest.Length(), climb = MathF.Asin(Math.Clamp((p.Raise[k] - p.Raise[k + 1]) / length, -0.95f, 0.95f)), slope = MathF.Asin(rest.Y / length);
            // Held upright, a stretch no longer has a belly on the ground.
            return (p.Yaw[k], p.Pitch[k] + climb + slope * MathF.Cos(MathF.Min(1.57f, MathF.Abs(p.Pitch[k]))), slope);
        })];
    }

    /// <summary>The joints of a pose from the head to the tail, the lowest one lying on the ground.</summary>
    private static Vector3[] Joints(Anatomy a, Slink p)
    {
        var rest = a.CoilJoints;
        var slopes = Slopes(a, p);
        var places = new Vector3[rest.Count];
        const int root = Anatomy.SnakeBodyBones + 3;
        for (int k = root - 1; k >= 0; k--) places[k] = places[k + 1] + Heading(slopes[k].Yaw, slopes[k].Pitch) * Vector3.Distance(rest[k], rest[k + 1]);
        for (int k = root; k + 1 < rest.Count; k++) places[k + 1] = places[k] - Heading(slopes[k].Yaw, slopes[k].Pitch) * Vector3.Distance(rest[k], rest[k + 1]);
        float drop = Enumerable.Range(0, rest.Count).Min(k => places[k].Y - rest[k].Y);
        var move = new Vector3(p.X, p.Lift - drop, p.Z);
        for (int k = 0; k < places.Length; k++) places[k] += move;
        return places;
    }

    private static Pose Solve(Anatomy a, Slink p)
    {
        var r = a.Recipe;
        int n = a.Bones.Count, head = a["Head"], hips = a["Hips"];
        var pose = new Pose(n);
        var local = pose.Rotations;
        for (int i = 1; i < n; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        pose.Translations[hips] = Joints(a, p)[Anatomy.SnakeBodyBones + 3];

        var slopes = Slopes(a, p);
        var world = new Dictionary<int, Quaternion> { [a["Root"]] = Quaternion.Identity };
        // Bones come before those that hang from them.
        foreach (var (bone, k) in a.Coils.Select((bone, k) => (bone, k)).OrderBy(c => c.bone))
        {
            var (yaw, pitch, rest) = slopes[k];
            world[bone] = Turn(-pitch, yaw) * About(Vector3.UnitZ, p.Roll[k]) * Turn(rest, 0);
            local[bone] = Quaternion.Conjugate(world[a.Bones[bone].Parent]) * world[bone];
        }
        // The head turns freely, but only so far from the neck.
        var neck = world[a.Coils[0]];
        float aside = Math.Clamp(p.HeadYaw - p.Yaw[0], -0.75f, 0.75f);
        local[head] = Quaternion.Conjugate(neck) * Turn(-p.HeadPitch, p.Yaw[0] + aside) * About(Vector3.UnitZ, p.HeadRoll);
        local[a["Jaw"]] = About(Vector3.UnitX, p.Jaw);
        if (a.Find("Fangs") is >= 0 and var fangs) local[fangs] = About(Vector3.UnitX, -1.45f * Math.Clamp(p.Fangs, 0, 1));
        if (p.Tongue > 0)
        {
            float mouth = r.HeadSize * 0.6f + r.MuzzleLength;
            pose.Translations[a["Tongue"]] += a.HeadForward * mouth * 0.55f * p.Tongue;
            pose.Translations[a["TongueTip"]] += a.HeadForward * r.TongueLength * 0.6f * p.Tongue;
            local[a["Tongue"]] = About(Vector3.UnitX, 0.12f * p.Tongue);
        }
        if (a.Find("Hood1L") >= 0)
        {
            // Folded, the skin lies along the neck.
            float fold = MathF.Max(0, r.Hood - r.NeckThickness * 1.15f) * (1 - Math.Clamp(p.Hood, 0, 1.05f));
            for (int i = 1; i <= Anatomy.HoodBones; i++)
            {
                pose.Translations[a[$"Hood{i}L"]].X -= fold;
                pose.Translations[a[$"Hood{i}R"]].X += fold;
            }
        }
        return pose;
    }
}
