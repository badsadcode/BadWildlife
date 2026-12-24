using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Eight legs walk as two sets of four: while one set carries the body, the other swings. Within a set the hind legs start a
/// little earlier, so a wave runs forwards along each side.
/// </summary>
public static partial class Motion
{
    /// <summary>What a spider's body does. Angles in radians, lengths in shells.</summary>
    private struct Scuttle
    {
        public float Lift, Ahead, Sway;
        /// <summary>Nose down, to the left, and leaning over.</summary>
        public float Pitch, Yaw, Roll;
        /// <summary>Abdomen up, and to the left.</summary>
        public float Rump, Wag;
        /// <summary>Jaws forwards and apart; fangs unfolded.</summary>
        public float Jaws, Fangs;
        /// <summary>Feelers up, left and right.</summary>
        public float FeelerL, FeelerR;
        /// <summary>Hanging in the air or falling over: the feet do not look for the ground.</summary>
        public bool Hanging;
    }

    private static IReadOnlyList<Clip> BuildSpider(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        float span = r.Size * Anatomy.SpiderSpan(r), pace = MathF.Pow(span / 0.1f, 0.35f); // a giant one must not twitch like a small one
        var clips = new List<Clip>
        {
            SpiderIdle(a),
            Creep(a, "Walk", 0.72f * pace, 0.42f, 0.62f, 0.13f),
            Creep(a, "Run", 0.23f * pace, 0.72f, 0.52f, 0.11f),
            SpiderEat(a), SpiderLook(a), SpiderAttack(a, MathF.Sqrt(pace)),
        };
        if (r.Dangles) clips.Add(Dangle(a));
        clips.Add(SpiderDeath(a, body));
        return clips;
    }

    /// <param name="stride">Distance per cycle, in lengths of a leg.</param>
    private static Clip Creep(Anatomy a, string name, float duration, float stride, float ground, float lift)
    {
        var r = a.Recipe;
        float leg = r.LegLength, way = stride * leg * r.StrideLength, travel = way * ground;
        bool runs = name == "Run";
        return Sample(a, name, duration, way * r.Size / duration, t =>
        {
            float wave = MathF.Sin(t * MathF.Tau), twice = MathF.Sin(t * MathF.Tau * 2);
            var body = new Scuttle
            {
                Lift = 0.012f * twice - (runs ? 0.03f : 0), Yaw = 0.03f * wave, Roll = 0.015f * wave, Sway = 0.015f * wave,
                Wag = -0.05f * MathF.Sin((t - 0.12f) * MathF.Tau), Rump = 0.02f * twice + (runs ? 0.06f : 0),
                FeelerL = 0.12f * MathF.Sin(t * MathF.Tau * 2 + 1) + 0.1f, FeelerR = 0.12f * MathF.Sin(t * MathF.Tau * 2 + 3) + 0.1f,
            };
            return SolveSpider(a, body, i =>
            {
                int pair = i / 2;
                bool even = (pair + i) % 2 == 0;
                float phase = Wrap(t - (even ? 0 : 0.5f) + (pair - 1.5f) * (runs ? 0.02f : 0.035f));
                if (phase < ground) return new(0, 0, travel * (0.5f - phase / ground));
                float air = 1 - ground, s = (phase - ground) / air, slope = -way * air, up = MathF.Sin(MathF.PI * MathF.Pow(s, 0.85f));
                return new(0, up * up * lift * leg * r.StepHeight, Hermite(-0.5f * travel, slope, 0.5f * travel, slope, s));
            });
        }, rate: 60);
    }

    /// <summary>Mostly nothing at all, which is what makes people nervous. Then one leg feels about.</summary>
    private static Clip SpiderIdle(Anatomy a)
    {
        float leg = a.Recipe.LegLength;
        return Sample(a, "Idle", 5.5f, 0, t =>
        {
            float breath = MathF.Sin(t * MathF.Tau * 3), left = Hold(t, 0.20f, 0.46f, 0.06f), right = Hold(t, 0.62f, 0.80f, 0.05f);
            var body = new Scuttle
            {
                Lift = 0.008f * breath, Rump = 0.018f * breath, Yaw = 0.02f * (left - right), Pitch = -0.02f * left,
                FeelerL = Taps(t, 0.05f, 0.40f, 7), FeelerR = Taps(t, 0.08f, 0.44f, 7) + Taps(t, 0.60f, 0.90f, 6),
            };
            return SolveSpider(a, body, i => i switch
            {
                0 => new Vector3(-0.05f, 0.16f + 0.05f * MathF.Sin(t * MathF.Tau * 9), 0.08f) * leg * left,
                3 => new Vector3(0, 0.09f, 0.03f) * leg * right,
                _ => default,
            });
        });

        static float Taps(float t, float from, float to, int count) => Hold(t, from, to, 0.04f) * (0.22f - 0.22f * MathF.Cos((t - from) / (to - from) * MathF.Tau * count));
    }

    /// <summary>It has no neck, so the whole spider turns on its planted feet.</summary>
    private static Clip SpiderLook(Anatomy a)
    {
        return Sample(a, "Look", 4.5f, 0, t =>
        {
            float left = Hold(t, 0.06f, 0.40f, 0.06f), right = Hold(t, 0.42f, 0.74f, 0.07f), up = Hold(t, 0.72f, 0.96f, 0.07f);
            return SolveSpider(a, new Scuttle
            {
                Yaw = 0.38f * left - 0.36f * right + 0.05f * Bump(t, 0.28f, 0.04f), Pitch = -0.24f * up - 0.06f * (left + right), Lift = 0.06f * (left + right) + 0.08f * up,
                Wag = -0.18f * left + 0.17f * right, FeelerL = 0.3f * up + 0.12f * left, FeelerR = 0.3f * up + 0.12f * right,
            }, _ => default);
        }, lively: true);
    }

    private static Clip SpiderEat(Anatomy a)
    {
        var r = a.Recipe;
        const float Pitch = 0.16f;
        // Down until the mouth is just above the ground.
        float low = 0.05f - (a.Nose.Y - MathF.Sin(Pitch) * a.Nose.Z), down = MathF.Min(0, low);
        float floor = r.CarapaceHeight * 0.5f + 0.03f - a[a["Hips"]].Y;
        down = MathF.Max(down, floor);
        return Sample(a, "Eat", 4, 0, t =>
        {
            float chew = MathF.Sin(t * MathF.Tau * 10), tug = Bump(t, 0.35f, 0.06f) + Bump(t, 0.75f, 0.06f);
            return SolveSpider(a, new Scuttle
            {
                Pitch = Pitch - 0.05f * tug, Lift = down + 0.05f * tug, Ahead = -0.06f * tug, Rump = 0.15f, Yaw = 0.05f * MathF.Sin(t * MathF.Tau),
                Jaws = 0.12f + 0.12f * chew, Fangs = 0.10f - 0.10f * chew, FeelerL = -0.10f + 0.16f * MathF.Sin(t * MathF.Tau * 8), FeelerR = -0.10f + 0.16f * MathF.Sin(t * MathF.Tau * 8 + 2),
            }, i => i < 2 ? new Vector3(i == 0 ? -0.10f : 0.10f, 0, -0.14f) * r.LegLength : default);
        }, lively: true);
    }

    private static Clip SpiderAttack(Anatomy a, float quick)
    {
        var r = a.Recipe;
        var kind = r.Attack is AttackKind.Pounce or AttackKind.Threat ? r.Attack : AttackKind.Bite;
        quick = Math.Clamp(quick, 0.8f, 1.7f);
        var (duration, hit) = kind switch { AttackKind.Pounce => (1.5f * quick, 0.46f), AttackKind.Threat => (2.6f * quick, 0.26f), _ => (1.6f * quick, 0.50f) };
        float leg = r.LegLength;
        return Sample(a, "Attack", duration, 0, Soft(duration, kind == AttackKind.Pounce ? Pounce : kind == AttackKind.Threat ? Threat : Bite), loops: false, rate: 60) with { Contact = duration * hit };

        // Rears up with its front legs spread, then comes down on whatever is there.
        Pose Bite(float t)
        {
            float rear = Hold(t, 0.04f, 0.50f, 0.20f) * (t > 0.40f ? 1 - Ease((t - 0.40f) / 0.10f) : 1), stab = Ease((t - 0.40f) / 0.10f) * (1 - Ease((t - 0.64f) / 0.26f));
            return SolveSpider(a, new Scuttle
            {
                Pitch = -0.62f * rear + 0.20f * stab, Lift = 0.16f * rear - 0.10f * stab, Ahead = -0.20f * rear + 0.42f * stab, Rump = -0.10f * rear + 0.10f * stab,
                Jaws = 0.55f * rear + 0.15f * stab, Fangs = 1.3f * rear + 0.5f * stab, FeelerL = 0.8f * rear, FeelerR = 0.8f * rear,
            }, i => Arms(i, rear, stab, 0));
        }

        // Stands there with everything it has and lets you think about it.
        Pose Threat(float t)
        {
            float rear = Hold(t, 0.02f, 0.96f, 0.22f), swing = MathF.Sin((t - 0.26f) * MathF.Tau * 3) * Hold(t, 0.26f, 0.78f, 0.08f);
            return SolveSpider(a, new Scuttle
            {
                Pitch = -0.66f * rear, Lift = 0.18f * rear, Ahead = -0.16f * rear, Roll = 0.06f * swing, Yaw = 0.05f * swing,
                Jaws = 0.55f * rear, Fangs = 1.3f * rear, FeelerL = 0.8f * rear, FeelerR = 0.8f * rear,
            }, i => Arms(i, rear, 0, swing));
        }

        Vector3 Arms(int i, float rear, float stab, float swing)
        {
            if (i > 3) return default;
            float side = i % 2 == 0 ? 1 : -1;
            var toe = a.Legs[i].Toe;
            float high = a[a["Hips"]].Y;
            var raised = i < 2 ? new Vector3(side * 0.42f * leg, high + (0.72f + 0.05f * side * swing) * leg, 0.38f * leg) : new Vector3(side * 0.70f * leg, high + (0.42f - 0.05f * side * swing) * leg, 0.26f * leg);
            var grabbing = i < 2 ? new Vector3(side * 0.10f * leg, 0.05f * leg, 0.5f + 0.42f * leg) : new Vector3(side * 0.24f * leg, 0.03f * leg, 0.4f + 0.34f * leg);
            return (raised - toe) * rear + (grabbing - toe) * stab;
        }

        // Crouches, leaps, lands with its front legs around the prey, and hops back.
        Pose Pounce(float t)
        {
            float crouch = Ease(t / 0.16f) * (1 - Ease((t - 0.20f) / 0.08f)), out_ = Math.Clamp((t - 0.24f) / 0.22f, 0, 1), back = Math.Clamp((t - 0.66f) / 0.24f, 0, 1);
            float far = 1.7f + 0.55f * leg, way = far * (out_ - Ease(back)), high = 4 * (0.70f * out_ * (1 - out_) + 0.22f * back * (1 - back)), land = Bump(t, 0.50f, 0.06f), hold = Hold(t, 0.40f, 0.72f, 0.07f), after = Bump(t, 0.93f, 0.05f);
            float push = Ease(out_ / 0.35f) * (1 - Ease((out_ - 0.6f) / 0.4f));
            return SolveSpider(a, new Scuttle
            {
                Lift = -0.14f * crouch + high - 0.08f * land - 0.05f * after, Ahead = way - 0.14f * crouch, Pitch = -0.10f * crouch - 0.30f * MathF.Sin(MathF.PI * out_) + 0.10f * land, Rump = 0.10f * crouch + 0.12f * high,
                Jaws = 0.45f * hold, Fangs = 1.1f * Hold(t, 0.28f, 0.52f, 0.05f) + 0.3f * hold, FeelerL = 0.5f * push + 0.3f * hold, FeelerR = 0.5f * push + 0.3f * hold,
            }, i =>
            {
                int pair = i / 2;
                float side = i % 2 == 0 ? 1 : -1;
                // The last legs push off and trail; the first reach ahead.
                var air = new Vector3(0, high, way) + pair switch { 0 => new Vector3(-side * 0.08f, 0.18f, 0.10f), 1 => new(0, 0.12f, 0.12f), 2 => new(0, 0.06f, -0.08f), _ => new Vector3(-side * 0.05f, -0.02f, -0.22f) } * leg * push;
                air.Y = MathF.Max(0, air.Y);
                return air + new Vector3(-side * 0.16f, 0.05f, 0.02f) * leg * hold * (pair < 2 ? 1 : 0);
            });
        }
    }

    /// <summary>
    /// Hangs head down on its own thread, turning slowly, one hind leg on the silk. The origin is the end of the abdomen, where
    /// a game attaches the thread.
    /// </summary>
    private static Clip Dangle(Anatomy a)
    {
        var silk = a.AbdomenAt(1) - a[a["Hips"]];
        return Sample(a, "Dangle", 6, 0, t =>
        {
            float swing = MathF.Sin(t * MathF.Tau), twist = MathF.Sin(t * MathF.Tau + 0.8f), paddle = t * MathF.Tau * 4;
            var body = new Scuttle { Hanging = true, Pitch = 1.42f + 0.04f * swing, Yaw = 0.7f * twist, Roll = 0.04f * swing, FeelerL = 0.15f * MathF.Sin(paddle), FeelerR = 0.15f * MathF.Sin(paddle + 2) };
            var held = Vector3.Transform(silk, SpiderTurn(body));
            (body.Sway, body.Lift, body.Ahead) = (-held.X, -held.Y - a[a["Hips"]].Y, -held.Z);
            return SolveSpider(a, body, _ => default, i =>
            {
                float side = i % 2 == 0 ? 1 : -1, move = MathF.Sin(paddle + i * 1.7f) * 0.10f;
                return (i / 2) switch
                {
                    0 => new(side * (0.50f + move * 0.6f), 1.75f + move, 0.75f + move, 0.30f),
                    1 => new(side * (1.15f + move * 0.6f), 1.70f + move, 0.55f + move, 0.15f),
                    2 => new(side * (1.95f - move * 0.6f), 1.60f + move, 0.40f, 0.05f),
                    _ => new(side * 2.70f, 2.05f + move, 1.45f + move, 1.20f + move),
                };
            }, 1);
        }, lively: true);
    }

    /// <summary>The legs draw in, and it rolls onto its back: without blood pressure a spider cannot stretch them.</summary>
    private static Clip SpiderDeath(Anatomy a, AnimalMesh body)
    {
        var death = new Death(a, body);
        int hips = a["Hips"];
        return Sample(a, "Death", 2.2f, 0, t =>
        {
            float shake = Hold(t, 0.02f, 0.30f, 0.05f) * MathF.Sin(t * 60) * 0.03f, sag = Ease(t / 0.16f), curl = Ease((t - 0.14f) / 0.46f), over = Math.Clamp((t - 0.20f) / 0.30f, 0, 1);
            float roll = over * over * (3 - 2 * over) * (MathF.PI - 0.12f) + 0.06f * Bump(t, 0.66f, 0.06f), last = Bump(t, 0.80f, 0.06f);
            var pose = SolveSpider(a, new Scuttle { Hanging = true, Roll = roll + shake, Pitch = 0.10f * curl, Rump = 0.10f * curl, FeelerL = -0.5f * curl, FeelerR = -0.5f * curl, Fangs = 0.3f * curl }, _ => default, i =>
            {
                float side = i % 2 == 0 ? 1 : -1, uneven = 0.12f * MathF.Sin(i * 2.4f) + 0.10f * last * (i % 3 == 0 ? 1 : 0);
                float heading = (i / 2) switch { 0 => 0.60f, 1 => 1.20f, 2 => 1.85f, _ => 2.45f };
                // First they give way and slide apart, then they close over the belly.
                var spread = a.Bends[i] with { Thigh = a.Bends[i].Thigh + 0.30f, Shin = a.Bends[i].Shin + 0.38f, Foot = a.Bends[i].Foot + 0.45f };
                return LegBend.Mix(LegBend.Mix(a.Bends[i], spread, sag), new(side * heading, 1.12f + uneven, -0.40f + uneven, -1.55f + uneven), curl);
            }, 1);
            pose.Translations[hips].Y -= death.Lowest(pose);
            return pose;
        }, loops: false);
    }

    private static Quaternion SpiderTurn(in Scuttle body) => Turn(body.Pitch, body.Yaw) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, body.Roll);

    /// <param name="step">How far each foot is from where it rests, by the order of the legs.</param>
    /// <param name="bent">Legs that are bent some way instead of reaching for the ground, as seen from the body.</param>
    /// <param name="share">How much of that applies.</param>
    private static Pose SolveSpider(Anatomy a, in Scuttle body, Func<int, Vector3> step, Func<int, LegBend>? bent = null, float share = 0)
    {
        var pose = new Pose(a.Bones.Count);
        for (int i = 1; i < a.Bones.Count; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        int hips = a["Hips"];
        var turn = SpiderTurn(body);
        var at = a[hips] + new Vector3(body.Sway, body.Lift, body.Ahead);
        // Neither jaws nor fangs go into the ground.
        if (!body.Hanging) at.Y += MathF.Max(0, 0.02f - MouthLow(body));
        (pose.Rotations[hips], pose.Translations[hips]) = (turn, at);

        // The abdomen is lifted as far as it must be to stay off the ground.
        float rump = body.Rump;
        if (!body.Hanging && Clearance(rump) < 0.02f)
        {
            float low = rump, high = rump + 1.6f;
            for (int i = 0; i < 14; i++) { float middle = (low + high) / 2; if (Clearance(middle) < 0.02f) low = middle; else high = middle; }
            rump = high;
        }
        pose.Rotations[a["Abdomen"]] = Turn(rump, body.Wag);
        foreach (int side in (ReadOnlySpan<int>)[1, -1])
        {
            char end = side > 0 ? 'L' : 'R';
            pose.Rotations[a["Jaw" + end]] = Turn(-body.Jaws, side * 0.35f * MathF.Max(0, body.Jaws));
            pose.Rotations[a["Fang" + end]] = Turn(-body.Fangs, 0);
            float feeler = side > 0 ? body.FeelerL : body.FeelerR;
            if (!body.Hanging) while (feeler < 1.5f && FeelerLow(feeler, side) < 0.03f) feeler += 0.02f;
            pose.Rotations[a["Feeler" + end]] = Turn(-feeler, side * 0.2f * feeler);
            pose.Rotations[a["FeelerTip" + end]] = Turn(-feeler * 0.5f, 0);
        }

        var back = Quaternion.Conjugate(turn);
        for (int i = 0; i < a.Legs.Count; i++)
        {
            var leg = a.Legs[i];
            var rest = a.Bends[i];
            var parts = new Vector3(Vector3.Distance(a[leg.Upper], a[leg.Lower]), Vector3.Distance(a[leg.Lower], a[leg.Shank]), Vector3.Distance(a[leg.Shank], leg.Toe));
            var bend = rest;
            if (share < 1 && !body.Hanging)
            {
                var to = Vector3.Transform(leg.Toe + step(i) - at, back) - (a[leg.Upper] - a[hips]);
                bend = Anatomy.ReachFor(to, parts, a.Recipe.KneeArch);
                // The hind feet can cross behind the body; the shorter way round is the right one.
                if (bend.Heading - rest.Heading > MathF.PI) bend = bend with { Heading = bend.Heading - MathF.Tau };
                if (bend.Heading - rest.Heading < -MathF.PI) bend = bend with { Heading = bend.Heading + MathF.Tau };
            }
            if (share > 0) bend = LegBend.Mix(bend, bent!(i), share);
            var thigh = Part(bend.Thigh, rest.Thigh);
            var shin = Part(bend.Shin, rest.Shin);
            var foot = Part(bend.Foot, rest.Foot);
            pose.Rotations[leg.Upper] = thigh;
            pose.Rotations[leg.Lower] = Quaternion.Conjugate(thigh) * shin;
            pose.Rotations[leg.Shank] = Quaternion.Conjugate(shin) * foot;

            Quaternion Part(float slope, float from) => LegBend.Frame(bend.Heading, slope) * Quaternion.Conjugate(LegBend.Frame(rest.Heading, from));
        }
        return pose;

        float MouthLow(in Scuttle body)
        {
            var (from, way, length, radius) = a.Jaw;
            var jaw = Turn(-body.Jaws, 0.35f * MathF.Max(0, body.Jaws));
            var fang = a[a["FangL"]];
            float size = a.Recipe.SpiderFangs < 0.05f ? 0 : 0.17f * a.Recipe.SpiderFangs, lowest = Height(from + Vector3.Transform(way * length * 0.95f, jaw)) - radius * 0.7f;
            foreach (var point in (ReadOnlySpan<Vector3>)[new(-0.05f, -0.55f, 0.02f), new(-0.22f, -0.95f, -0.40f)])
                lowest = MathF.Min(lowest, Height(from + Vector3.Transform(fang - from + Vector3.Transform(point * size, Turn(-body.Fangs, 0)), jaw)));
            return lowest;
        }

        float FeelerLow(float lift, int side)
        {
            var (from, elbow, end) = a.Feeler;
            (from, elbow, end) = (Anatomy.Flip(from, side), Anatomy.Flip(elbow, side), Anatomy.Flip(end, side));
            var root = Turn(-lift, side * 0.2f * lift);
            return Height(from + Vector3.Transform(elbow - from + Vector3.Transform(end - elbow, Turn(-lift * 0.5f, 0)), root)) - a.Recipe.LegThickness * 0.3f;
        }

        float Height(Vector3 p) => at.Y + Vector3.Transform(p - a[hips], turn).Y;

        float Clearance(float up)
        {
            var root = at + Vector3.Transform(a.AbdomenRoot - a[hips], turn);
            var way = turn * Turn(up, 0);
            float lowest = float.MaxValue;
            for (int i = 0; i <= 6; i++)
            {
                float t = 0.15f + 0.85f * i / 6;
                lowest = MathF.Min(lowest, root.Y + Vector3.Transform(a.AbdomenAt(t) - a.AbdomenRoot, way).Y - a.AbdomenRadius(t));
            }
            return lowest;
        }
    }
}
