using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How birds move. Their legs are solved like hind legs; the neck is aimed, so that the head can hang still in the air.</summary>
public static partial class Motion
{
    /// <summary>What a bird does with everything but its trunk and legs. Angles in radians.</summary>
    private struct Bird
    {
        /// <summary>Where the head's joint is, relative to its resting place.</summary>
        public Vector3 Head;
        public float HeadPitch, HeadYaw, HeadRoll;
        /// <summary>0 folded, 1 held well away from the body.</summary>
        public float Wings;
        public float TailLift, TailSwing;
    }

    private static IReadOnlyList<Clip> BuildBird(Anatomy a, AnimalMesh body)
    {
        var walk = new Gait { Beat = [0f, 0.5f], HindGround = 0.62f, Stride = 1.05f, Froude = 0.10f, Lift = 0.13f, Crouch = 0.03f, Bounce = 0.018f, BouncePhase = 0.31f };
        var run = new Gait { Beat = [0f, 0.5f], HindGround = 0.40f, Stride = 2.0f, Froude = 1.0f, Lift = 0.17f, Crouch = 0.09f, Bounce = 0.045f, BouncePhase = 0.45f, Aerial = true };
        return [BirdIdle(a), BirdMove(a, "Walk", walk), BirdMove(a, "Run", run), BirdEat(a), BirdLook(a), BirdDie(a, body)];
    }

    private static Clip BirdMove(Anatomy a, string name, Gait g)
    {
        var r = a.Recipe;
        float leg = LegLength(a), stride = g.Stride * leg * r.StrideLength;
        float speed = MathF.Sqrt(g.Froude * Gravity * leg * r.Size) * MathF.Sqrt(r.StrideLength), rush = g.Aerial ? 1 : 0;
        // While the head holds still over the ground, it moves back in the clip exactly as fast as the feet do.
        const float Still = 0.58f;
        float bob = MathF.Min(stride / 2 * Still * r.HeadBob * (1 - 0.75f * rush), r.NeckLength * 0.55f);
        float gather = r.NeckLength * r.HeadBob * (1 - rush); // a stretched neck has nowhere to go
        return Sample(a, name, stride * r.Size / speed, speed, t =>
        {
            float over = MathF.Cos((t - 0.31f) * MathF.Tau), waddle = r.Waddle * (1 - 0.45f * rush); // over the left foot, then over the right
            var body = new Body
            {
                Lift = (MathF.Cos((t - g.BouncePhase) * MathF.Tau * 2) * g.Bounce - g.Crouch) * leg,
                Pitch = 0.10f * rush,
                Roll = -over * 0.13f * waddle,
                Sway = over * 0.045f * waddle,
                Yaw = MathF.Sin((t - 0.06f) * MathF.Tau) * 0.09f * waddle,
            };
            float s = Wrap(t * 2 + 0.12f);
            float at = s < Still ? 0.5f - s / Still : -0.5f + Ease((s - Still) / (1 - Still));
            var bird = new Bird
            {
                Head = new Vector3(body.Sway * 0.4f, -g.Crouch * leg - rush * r.NeckLength * 0.16f - gather * 0.12f, bob * at - gather * 0.08f + rush * r.NeckLength * 0.22f),
                HeadPitch = 0.03f * rush,
                Wings = rush * (0.30f + 0.08f * MathF.Cos(t * MathF.Tau * 2)),
                TailLift = 0.05f * MathF.Cos((t - 0.1f) * MathF.Tau * 2) - 0.08f * rush,
                TailSwing = -over * 0.12f * waddle,
            };
            return Perch(a, body, bird, [.. a.Legs.Select((l, i) =>
            {
                // Short shanks: folded like a dog's, the heel would vanish into the belly.
                var foot = Step(l, Wrap(t - g.Beat[i]), g.HindGround, g.Aerial, stride * g.HindGround, leg * g.Lift * r.StepHeight);
                return foot with { Fold = foot.Fold * 0.45f, Roll = foot.Roll * 0.8f };
            })]);
        });
    }

    private static Clip BirdIdle(Anatomy a) => Sample(a, "Idle", 5, 0, t =>
    {
        float breath = MathF.Sin(t * MathF.Tau * 5), shuffle = Bump(t, 0.64f, 0.07f);
        var body = new Body { Lift = -0.008f + breath * 0.004f, Sway = MathF.Sin(t * MathF.Tau) * 0.012f, Roll = -MathF.Sin(t * MathF.Tau) * 0.02f };
        return Perch(a, body, new Bird
        {
            Head = new Vector3(0, breath * 0.004f - 0.02f * shuffle, -0.015f * shuffle),
            HeadYaw = Glances(t, [0, 0.35f, 0.35f, -0.15f, -0.45f, -0.45f, 0.1f]),
            HeadRoll = Glances(t, [0, 0, 0.12f, 0, 0, -0.15f, 0]),
            HeadPitch = Glances(t, [0, 0.05f, 0.18f, 0, -0.05f, 0.1f, 0]),
            Wings = shuffle * (0.22f + 0.08f * MathF.Sin(t * MathF.Tau * 20)),
            TailLift = breath * 0.015f,
            TailSwing = Hold(t, 0.80f, 0.98f, 0.04f) * MathF.Sin(t * MathF.Tau * 15) * 0.22f,
        }, new Foot[2]);
    });

    /// <summary>Birds see to the side, so they look with quick turns of the head and long stares.</summary>
    private static Clip BirdLook(Anatomy a) => Sample(a, "Look", 4.5f, 0, t =>
    {
        float alert = Hold(t, 0, 1, 0.1f), breath = MathF.Sin(t * MathF.Tau * 5);
        return Perch(a, new Body { Lift = breath * 0.003f - 0.005f, Yaw = Glances(t, [0, 0.1f, 0.1f, 0, -0.1f, -0.1f, 0]) }, new Bird
        {
            Head = new Vector3(0, a.Recipe.NeckLength * 0.10f, 0.01f) * alert,
            HeadYaw = Glances(t, [0, 0.55f, 1.05f, 0.35f, -0.5f, -1.05f, -0.3f]),
            HeadRoll = Glances(t, [0, 0.05f, 0.22f, 0, 0, -0.22f, 0]),
            HeadPitch = -0.08f * alert,
            TailLift = 0.10f * alert,
        }, new Foot[2]);
    });

    /// <summary>Quick peck after peck, with a glance around in between. The body tips forward only as far as the neck needs.</summary>
    private static Clip BirdEat(Anatomy a)
    {
        var r = a.Recipe;
        float leg = LegLength(a), neck = r.NeckLength * 0.95f, bend = (68 - r.HeadAngle) * MathF.PI / 180;
        int joint = a["Neck"], head = a["Head"], hips = a["Hips"];
        float tip = Vector3.Transform(a.Nose - a[head], Turn(bend, 0)).Y;
        float low = 0.012f - tip; // height of the head's joint when the beak touches the ground
        var body = new Body();
        Vector3 down = default;
        for (float s = 0.15f; s <= 1.6f; s += 0.05f)
        {
            body.Pitch = MathF.Min(s, 1.1f) * 0.85f;
            body.Lift = -s * 0.10f * leg;
            var from = a[hips] + new Vector3(0, body.Lift, 0) + Vector3.Transform(a[joint] - a[hips], Turn(body.Pitch, 0));
            float drop = from.Y - low, reach = MathF.Sqrt(MathF.Max(0, neck * neck - drop * drop));
            down = new Vector3(0, low, from.Z + MathF.Min(reach, neck * 0.8f)) - a[head];
            if (reach > neck * 0.45f) break;
        }
        const int Pecks = 8;
        return Sample(a, "Eat", 4.6f, 0, t =>
        {
            float glance = Hold(t, 0.47f, 0.76f, 0.08f);
            float up = MathF.Max(0.15f * MathF.Pow(MathF.Abs(MathF.Sin(t * MathF.PI * Pecks)), 1.5f), glance * 0.62f);
            var stoop = body;
            stoop.Pitch *= 1 - 0.72f * glance;
            stoop.Lift *= 1 - 0.72f * glance;
            return Perch(a, stoop, new Bird
            {
                // Around the breast, not through it.
                Head = down * (1 - up) + Vector3.UnitZ * MathF.Sin(MathF.PI * up) * r.NeckLength * 0.35f,
                HeadPitch = bend * (1 - MathF.Min(1, up * 1.5f)),
                HeadYaw = MathF.Sin(t * MathF.Tau) * 0.10f + Hold(t, 0.52f, 0.62f, 0.03f) * 0.5f - Hold(t, 0.61f, 0.72f, 0.03f) * 0.5f,
                TailLift = 0.12f,
                TailSwing = MathF.Sin(t * MathF.Tau * 3) * 0.06f,
            }, new Foot[2]);
        });
    }

    private static Clip BirdDie(Anatomy a, AnimalMesh body)
    {
        var death = new Death(a, body);
        return Sample(a, "Death", death.Duration, 0, death.Build(buckle => Perch(a,
            new Body { Lift = -0.22f * buckle * LegLength(a), Pitch = 0.15f * buckle },
            new Bird { Head = new Vector3(0, -0.25f, 0.05f) * a.Recipe.NeckLength * buckle, HeadPitch = 0.4f * buckle, Wings = 0.35f * buckle }, new Foot[2])), loops: false);
    }

    /// <summary>Holds each value for a while and snaps to the next. The last one leads back to the first.</summary>
    private static float Glances(float t, ReadOnlySpan<float> values)
    {
        float at = t * values.Length;
        int i = Math.Min((int)at, values.Length - 1);
        return values[i] + (values[(i + 1) % values.Length] - values[i]) * Ease((at - i - 0.62f) / 0.38f);
    }

    /// <summary>Trunk and legs from <see cref="Solve"/>, then the neck bent so that the head is where it should be.</summary>
    private static Pose Perch(Anatomy a, in Body body, in Bird bird, Foot[] feet)
    {
        var pose = Solve(a, body, feet);
        int hips = a["Hips"], neck = a["Neck"], neck2 = a["Neck2"], head = a["Head"];
        var trunk = pose.Rotations[hips];
        var start = pose.Translations[hips] + Vector3.Transform(a[neck] - a[hips], trunk);
        Vector3 lower = a[neck2] - a[neck], upper = a[head] - a[neck2], gap = a[head] + bird.Head - start;
        float l1 = Flat(lower), l2 = Flat(upper), distance = Math.Clamp(Flat(gap), MathF.Abs(l1 - l2) * 1.05f + 0.01f, (l1 + l2) * 0.998f);
        float side = MathF.IEEERemainder(Angle(lower) - Angle(a[head] - a[neck]), MathF.Tau) < 0 ? -1 : 1;
        float corner = MathF.Acos(Math.Clamp((l1 * l1 + distance * distance - l2 * l2) / (2 * l1 * distance), -1, 1));
        var first = Turn(Angle(lower) - (Angle(gap) + side * corner), 0);
        var end = start + gap * (distance / MathF.Max(Flat(gap), 1e-5f));
        var second = Turn(Angle(upper) - Angle(end - start - Vector3.Transform(lower, first)), 0);
        var aim = Quaternion.CreateFromAxisAngle(Vector3.UnitY, bird.HeadYaw) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, bird.HeadRoll) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, bird.HeadPitch);
        // The neck shares a head's turn, or its skin would wring.
        var half = Quaternion.CreateFromAxisAngle(Vector3.UnitY, bird.HeadYaw * 0.35f);
        pose.Rotations[neck] = Quaternion.Conjugate(trunk) * first;
        pose.Rotations[neck2] = Quaternion.Conjugate(first) * half * second;
        pose.Rotations[head] = Quaternion.Conjugate(half * second) * aim;

        pose.Rotations[a["Tail1"]] = Turn(bird.TailLift, bird.TailSwing);
        foreach (int sign in (ReadOnlySpan<int>)[1, -1])
            pose.Rotations[a[sign > 0 ? "WingL" : "WingR"]] = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -0.75f * sign * bird.Wings) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 1.1f * sign * bird.Wings);
        return pose;
    }
}
