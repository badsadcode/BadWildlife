using System.Numerics;

namespace BadWildlife.Core;

/// <summary>A trunk that cannot bend leaves the walking to the legs, and the hiding to everything that sticks out.</summary>
public static partial class Motion
{
    /// <summary>How far head and tail are drawn into the shell, 0 to 1, and the legs. A neck below 0 is stretched beyond its rest.</summary>
    private readonly record struct Shy(float Neck, float Legs);

    private static IReadOnlyList<Clip> BuildTurtle(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        var death = new Death(a, body);
        float drop = MathF.Max(0, r.BellyClear - 0.006f);
        var clips = new List<Clip>
        {
            ReptileIdle(a),
            CrawlOn(a, "Walk", 0.022f, 0.74f, 0.80f, 0.10f, 0.10f, 0.20f),
            CrawlOn(a, "Run", 0.16f, 0.58f, 0.95f, 0.14f, 0.16f, 0.26f),
            ReptileEat(a), ReptileLook(a), ReptileAttack(a),
        };
        if (r.Swims) clips.Add(Paddle(a));
        if (r.Retract > 0.02f)
        {
            float quick = Math.Clamp(MathF.Pow(r.Size / 0.2f, 0.25f), 0.7f, 1.8f);
            clips.Add(Sample(a, "Hide", 0.75f * quick, 0, t => Inside(Ease(t / 0.55f), Ease(t / 0.50f), Ease((t - 0.18f) / 0.75f)), loops: false));
            // Breathes, and has one careful look whether you are still there.
            clips.Add(Sample(a, "Hidden", 6 * quick, 0, t => Inside(1 - 0.015f * (0.5f - 0.5f * MathF.Cos(t * MathF.Tau * 3)) - 0.30f * Hold(t, 0.52f, 0.80f, 0.09f), 1, 1)));
            clips.Add(Sample(a, "Emerge", 2.4f * quick, 0, t => Inside(1 - 0.30f * Ease(t / 0.22f) - 0.70f * Ease((t - 0.42f) / 0.50f), 1 - Ease((t - 0.48f) / 0.40f), 1 - Ease((t - 0.30f) / 0.38f)), loops: false));
        }
        clips.Add(Sample(a, "OnBack", Math.Clamp(3.2f * MathF.Pow(r.Size, 0.2f), 1.6f, 3.6f), 0, death.OnItsBack()));
        clips.Add(Sample(a, "Death", death.Duration, 0, death.Build(buckle => SolveReptile(a, new Crawl { Lift = -drop * 0.8f * buckle, Jaw = 0.25f * buckle }, Still)), loops: false));
        return clips;

        Pose Inside(float neck, float down, float legs) => SolveTurtle(a, new Crawl { Lift = -drop * down }, Still, new(neck * r.Retract, legs * r.Retract));
    }

    /// <summary>Legs beat diagonally: broad side back, narrow side ahead.</summary>
    private static Clip Paddle(Anatomy a)
    {
        var r = a.Recipe;
        float length = r.LegLength, whole = 1.4f * r.BodyLength * r.Shell, speed = 0.20f * MathF.Sqrt(Gravity * whole * r.Size), duration = 1.1f * whole * r.Size / speed * 0.9f;
        return Sample(a, "Swim", duration, speed, t =>
        {
            float at = t * MathF.Tau;
            var feet = new Foot[4];
            for (int i = 0; i < 4; i++)
            {
                float beat = Wrap(t - (a.Legs[i].Front == a.Legs[i].Left ? 0 : 0.5f)), side = a.Legs[i].Left ? 1 : -1;
                // The stroke back is quicker than the way ahead.
                float s = beat < 0.42f ? beat / 0.42f : (beat - 0.42f) / 0.58f, sweep = MathF.Cos(MathF.PI * s) * (beat < 0.42f ? 1 : -1);
                float push = beat < 0.42f ? MathF.Sin(MathF.PI * s) : 0;
                feet[i] = new(new(side * length * (0.10f + 0.06f * push), length * (0.26f - 0.10f * push), sweep * length * 0.34f), 0.5f + 0.4f * push, 0.35f);
            }
            return SolveTurtle(a, new Crawl { Roll = 0.03f * MathF.Sin(at), Chest = 0.05f * MathF.Sin(at + 0.5f), Hips = -0.05f * MathF.Sin(at + 0.5f), Lift = 0.012f * MathF.Sin(at * 2), Neck = -0.04f, Wave = 0.18f, Phase = at }, feet, default);
        }, lively: true);
    }

    /// <summary>Folds its neck, and then the head is suddenly somewhere else.</summary>
    private static Pose TurtleStrike(Anatomy a, float t, float hit)
    {
        float coil = Ease((t - 0.02f) / 0.28f) * (1 - Ease((t - hit + 0.14f) / 0.12f)), out_ = Ease((t - hit + 0.05f) / 0.05f) * (1 - Ease((t - hit - 0.10f) / 0.34f));
        float open = Ease((t - 0.18f) / 0.18f) * (1 - Ease((t - hit - 0.005f) / 0.045f)), shake = Hold(t, hit + 0.06f, 0.80f, 0.06f) * MathF.Sin((t - hit) * MathF.Tau * 7);
        float length = a.Recipe.LegLength;
        return SolveTurtle(a, new Crawl
        {
            Ahead = (0.10f * out_ - 0.07f * coil) * length, Pitch = -0.05f * coil + 0.03f * out_, Jaw = 0.62f * open, Nod = -0.26f * open, Head = 0.16f * shake, Tilt = 0.12f * shake,
        }, Still, new((a.Recipe.SideNeck ? 0.55f : 0.62f) * coil - 0.42f * out_, 0));
    }

    /// <summary>Head in, a run-up as long as its legs, and the edge of the shell into the rival.</summary>
    private static Pose TurtleRam(Anatomy a, float t, float hit, float lunge)
    {
        float tucked = Hold(t, 0.06f, 0.80f, 0.14f) * MathF.Min(0.55f, a.Recipe.Retract), back = Hold(t, 0.12f, hit, 0.16f), ahead = Ease((t - hit + 0.12f) / 0.12f) * (1 - Ease((t - 0.72f) / 0.26f)), jolt = Bump(t, hit + 0.03f, 0.04f);
        float length = a.Recipe.LegLength;
        return SolveTurtle(a, new Crawl
        {
            Ahead = lunge * (ahead - 0.9f * back) - 0.05f * jolt * length, Pitch = 0.05f * back - 0.10f * ahead + 0.05f * jolt, Lift = (0.05f * ahead - 0.05f * back) * length, Jaw = 0.25f * Hold(t, 0.70f, 0.92f, 0.08f),
        }, Still, new(tucked, 0));
    }

    /// <summary>The height of the middle of a head that was drawn in. A big one goes up under the dome.</summary>
    private static float Tucked(AnimalRecipe r) => r.BellyClear + MathF.Max(r.ChestDepth * r.ShellRim * 0.55f, MathF.Max(r.HeadSize, r.NeckThickness * 1.25f) * 1.12f);

    /// <summary>Lays neck and head along the groove between belly plate and edge, for those that cannot pull them straight in.</summary>
    private static void FoldAside(Anatomy a, Pose pose, float share)
    {
        var r = a.Recipe;
        int n = a.NeckBones;
        var (length, wide, _) = a.ShellSize;
        Span<int> chain = stackalloc int[n + 1];
        for (int i = 0; i < n; i++) chain[i] = a[a.NeckBone(i)];
        chain[n] = a["Head"];
        Quaternion world = Quaternion.Identity, before = Quaternion.Identity;
        for (int i = 0; i <= n; i++)
        {
            Vector3 rest = i < n ? a[chain[i + 1]] - a[chain[i]] : a.HeadForward, way = i < n ? At(i + 1) - At(i) : Vector3.Transform(At(n) - At(n - 1), Turn(0, 0.15f)); // cheek to the flank
            world *= pose.Rotations[chain[i]];
            var aim = Quaternion.Slerp(world, Turn(MathF.Atan2(rest.Y, rest.Z), MathF.Min(3.0f, Wrapped(MathF.Atan2(way.X, way.Z)))), share);
            pose.Rotations[chain[i]] = Quaternion.Normalize(Quaternion.Inverse(before) * aim);
            before = aim;
            if (i == 0) pose.Translations[chain[0]] += (At(0) - a[chain[0]]) * share;
            // Skin wrinkles, so the neck may become shorter, but never longer.
            if (i < n) pose.Translations[chain[i + 1]] *= 1 - share * (1 - MathF.Min(1, way.Length() / rest.Length()));
        }

        // Never more than half a turn, or the head would come round the other way.
        static float Wrapped(float yaw) => yaw < -1.5f ? yaw + MathF.Tau : yaw;

        Vector3 At(int i)
        {
            float around = -0.30f + 1.55f * i / n;
            // A broad head needs to go in deeper.
            float deep = 0.74f - MathF.Max(0, r.HeadSize * MathF.Max(r.HeadFlat, r.SnoutWidth) - 0.12f) / wide * i / n;
            return new(MathF.Sin(around) * wide * deep, Tucked(r), MathF.Cos(around) * length * 0.76f);
        }
    }

    private static Pose SolveTurtle(Anatomy a, in Crawl body, Foot[] feet, Shy shy)
    {
        var r = a.Recipe;
        int count = a.Bones.Count, hips = a["Hips"], head = a["Head"], n = a.NeckBones;
        var pose = new Pose(count);
        var local = pose.Rotations;
        for (int i = 1; i < count; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        pose.Translations[hips] += new Vector3(body.Sway, body.Lift, body.Ahead);
        float yaw = (body.Chest - body.Hips) * 0.35f + (body.Chest + body.Hips) * 0.25f;
        // Turns about the middle of the shell, not about the hips.
        float arm = -a[hips].Z;
        pose.Translations[hips] += new Vector3(-MathF.Sin(yaw) * arm, MathF.Sin(body.Pitch) * arm, 0);
        local[hips] = Turn(body.Pitch, yaw) * About(Vector3.UnitZ, body.Roll);

        float tuck = Math.Clamp(shy.Neck, 0, 1), aside = r.SideNeck ? tuck : 0, inside = tuck - aside, face = (body.Head - yaw) / (n + 1);
        for (int i = 0; i < n; i++)
        {
            int bone = a[a.NeckBone(i)];
            local[bone] = Turn((-body.Pitch + body.Neck) / n * (1 - tuck), face * (1 - tuck));
            if (i > 0) pose.Translations[bone] *= 1 - 0.80f * inside + MathF.Max(0, -shy.Neck);
        }
        local[head] = Turn(body.Nod * (1 - inside), face * (1 - tuck)) * About(a.HeadForward, body.Tilt);
        pose.Translations[head] *= 1 - 0.80f * inside + MathF.Max(0, -shy.Neck);
        if (inside > 0)
        {
            var root = a[a["Neck"]];
            Vector3 joint = root + (a[head] - root) * 0.20f, nose = joint + a.Nose + a.HeadForward * r.Snorkel - a[head], middle = joint + a.Skull - a[head];
            float front = a.UnderTurtle(Vector2.UnitY).Z * 0.88f;
            pose.Translations[a["Neck"]] += new Vector3(0, Tucked(r) - middle.Y, front - nose.Z) * inside;
        }
        if (aside > 0) FoldAside(a, pose, aside);
        Mouthparts(a, pose, body.Jaw, body.Tongue, body.Frill);

        for (int i = 1; i <= a.TailBones; i++)
        {
            float along = i / (float)a.TailBones, wave = body.Wave * (0.45f + 0.75f * along) * MathF.Sin(body.Phase - i * TailLag);
            int bone = a[$"Tail{i}"];
            local[bone] = Turn(i == 1 ? -body.Pitch + body.TailUp : 0, (wave + body.Bend * (0.5f + along) / a.TailBones / 1.06f) * (1 - shy.Legs));
            if (shy.Legs <= 0) continue;
            pose.Translations[bone] = i == 1 ? pose.Translations[bone] + Vector3.UnitZ * a.ShellSize.Long * 0.30f * shy.Legs : pose.Translations[bone] * (1 - 0.85f * shy.Legs);
        }

        PlantLegs(a, pose, feet, body.Tuck);
        if (shy.Legs <= 0) return pose;
        foreach (var leg in a.Legs)
        {
            // Each leg shrinks into the opening it comes out of.
            var joint = a[leg.Upper];
            var target = new Vector3(joint.X * 0.42f, r.BellyClear + r.ChestDepth * r.ShellRim * 0.70f, joint.Z * 0.66f);
            pose.Translations[leg.Upper] += (target - joint) * shy.Legs;
            foreach (int bone in new[] { leg.Lower, leg.Shank, leg.Foot }) pose.Translations[bone] *= 1 - 0.88f * shy.Legs;
        }
        return pose;
    }
}
