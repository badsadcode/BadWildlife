using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What four-legged animals do with their wings. In all other clips the wings stay folded.</summary>
public static partial class Motion
{
    private static Clip[] BeastWings(Anatomy a) => a.Recipe.Flies ? [Flap(a), TakeOff(a), Fly(a), Glide(a), Land(a)] : [Flap(a)];

    /// <summary>Seconds per beat; the bigger the wing, the slower.</summary>
    private static float BeastBeat(AnimalRecipe r) => 1 / Math.Clamp(1.9f / MathF.Sqrt(r.Size * r.Wings / 1.6f), 0.9f, 5);
    private static float BeastSpeed(AnimalRecipe r) => 11 * MathF.Pow(r.Size, 0.3f);

    private static WingPose Beaten(float t, float middle, float swing, float open = 1, float level = 0)
    {
        var (stroke, falling, rising) = Beating(t);
        return new WingPose(open * (1 - 0.30f * rising), middle + swing * stroke, 0.22f * falling - 0.50f * rising, level);
    }

    /// <summary>The lowest middle and swing that keep long wings off the ground while the feet are on it.</summary>
    private static (float Middle, float Swing) OffTheGround(Anatomy a, float middle, float swing)
    {
        float lowest = -MathF.Asin(Math.Clamp(a.Wings!.Shoulder.Y * 0.55f / a.Recipe.Wings, 0, 1)), high = middle + swing, low = MathF.Max(middle - swing, lowest);
        return ((high + low) / 2, (high - low) / 2);
    }

    /// <summary>Spreads its wings and beats them a few times with all feet on the ground.</summary>
    private static Clip Flap(Anatomy a)
    {
        const int Beats = 4;
        const float Rise = 0.7f, Settle = 1.0f;
        float beat = BeastBeat(a.Recipe), duration = Rise + Beats * beat + Settle, leg = LegLength(a);
        var (middle, swing) = OffTheGround(a, 0.35f, 0.60f);
        return Sample(a, "Flap", duration, 0, t =>
        {
            float now = t * duration, beats = Math.Clamp((now - Rise) / beat, 0, Beats);
            float open = Ease(now / Rise) * (1 - Ease((now - Rise - Beats * beat) / (Settle * 0.9f)));
            var (stroke, _, _) = Beating(beats);
            var pose = Solve(a, new Body
            {
                Lift = (-0.02f - 0.025f * stroke) * leg * open,
                Pitch = -0.03f * open,
                NeckReach = -0.10f * open,
                Head = 0.04f * stroke * open,
                TailLift = 0.25f * open,
                EarBack = 0.35f * open,
            }, new Foot[4]);
            WingRig.Apply(a, pose, Beaten(beats, middle, swing, open));
            return pose;
        }, lively: true);
    }

    private static Clip Fly(Anatomy a) => Sample(a, "Fly", BeastBeat(a.Recipe), BeastSpeed(a.Recipe), t => Aloft(a, t));

    private static Pose Aloft(Anatomy a, float t)
    {
        const float Nose = -0.06f; // slightly up
        float nod = 0.035f * MathF.Sin(t * MathF.Tau);
        return Aloft(a, -0.055f * MathF.Cos((t - 0.12f) * MathF.Tau), Nose + nod, 0, 0.10f * MathF.Sin((t - 0.15f) * MathF.Tau), Beaten(t, 0.16f, 0.72f, 1, Nose + nod));
    }

    private static Clip Glide(Anatomy a) => Sample(a, "Glide", 4, BeastSpeed(a.Recipe) * 0.85f, t =>
    {
        float slow = MathF.Sin(t * MathF.Tau), quick = MathF.Sin(t * MathF.Tau * 3);
        return Aloft(a, 0.015f * MathF.Sin(t * MathF.Tau * 2), 0.02f * slow, slow * 0.06f, 0.05f * slow, new WingPose(1, 0.16f + 0.02f * quick, 0.10f + 0.03f * quick));
    });

    /// <summary>Neck and tail stretched, front legs folded under the chest and hind legs trailing.</summary>
    private static Pose Aloft(Anatomy a, float lift, float pitch, float roll, float paddle, WingPose wings)
    {
        var r = a.Recipe;
        // An upright neck is carried lower in the air.
        float reach = Math.Clamp((r.NeckAngle - 15) * MathF.PI / 180 * 0.45f, 0, 0.45f);
        var pose = Solve(a, new Body
        {
            Lift = lift, Pitch = pitch, Roll = roll, NeckReach = reach * 0.6f, HeadBend = 0.10f,
            TailLift = 0.75f, EarBack = 0.45f, Flex = -0.02f,
        }, new Foot[4]);
        foreach (var leg in a.Legs)
        {
            float own = leg.Left ? paddle : -paddle;
            // Angles in the side view; positive swings a foot backwards.
            ReadOnlySpan<float> turns = leg.Front ? [-0.55f + own, 0.75f + own, 1.75f + own * 1.5f, 2.2f + own] : [0.42f + own, 0.70f + own, 0.95f + own, 1.65f + own];
            if (leg.Front) pose.Rotations[a.Bones[leg.Upper].Parent] = Quaternion.Identity;
            pose.Rotations[leg.Upper] = Turn(turns[0], 0);
            pose.Rotations[leg.Lower] = Turn(turns[1] - turns[0], 0);
            pose.Rotations[leg.Shank] = Turn(turns[2] - turns[1], 0);
            pose.Rotations[leg.Foot] = Turn(turns[3] - turns[2], 0);
        }
        WingRig.Apply(a, pose, wings);
        return pose;
    }

    /// <summary>Both front feet off the ground and tucked, or on it.</summary>
    private static Foot[] Reared(Anatomy a, float up, float heels) =>
        [.. a.Legs.Select(l => l.Front ? new Foot(new Vector3(0, 0.55f * up * LegLength(a), 0.10f * up), 0.8f * up, 0.7f * up) : new Foot(default, 0.5f * heels, 0))];

    /// <summary>Crouches with its wings going up, rears, and leaps off its hind legs on the first downstroke.</summary>
    private static Clip TakeOff(Anatomy a)
    {
        const int Beats = 3;
        const float Leave = 0.42f; // of the first beat
        var r = a.Recipe;
        float leg = LegLength(a), beat = BeastBeat(r), ready = 0.75f * MathF.Pow(r.Size, 0.3f), duration = ready + Beats * beat;
        var (middle, swing) = OffTheGround(a, 0.22f, 0.75f);
        return Sample(a, "TakeOff", duration, 0, t =>
        {
            float now = t * duration, beats = MathF.Max(0, (now - ready) / beat);
            float crouch = Ease(now / (0.7f * ready)), push = Ease((now - 0.70f * ready) / (0.30f * ready + Leave * beat)), air = Ease((beats - Leave) / 1.6f);
            var body = new Body
            {
                Lift = (-0.22f * crouch * (1 - push) + 0.06f * push) * leg - 0.006f * (1 - crouch),
                Pitch = 0.05f * crouch * (1 - push) - 0.42f * push,
                NeckReach = 0.12f * crouch,
                TailLift = 0.5f * push,
                EarBack = 0.4f * crouch,
            };
            var ground = Solve(a, body, Reared(a, push, push));
            WingRig.Apply(a, ground, Beaten(beats, middle, swing, Ease(now / (0.9f * ready)), body.Pitch * 0.6f));
            return Mix(a, ground, Aloft(a, beats), air, 0.12f * leg * MathF.Sin(MathF.PI * air));
        }, loops: false) with { Contact = ready + Leave * beat };
    }

    /// <summary>Rears back and brakes with its wings, comes down on its hind legs, then on its front legs, and folds up.</summary>
    private static Clip Land(Anatomy a)
    {
        const int Beats = 3;
        var r = a.Recipe;
        float leg = LegLength(a), beat = BeastBeat(r), touch = Beats * beat, settle = 1.5f * MathF.Pow(r.Size, 0.2f), duration = touch + settle;
        var (middle, swing) = OffTheGround(a, 0.26f, 0.70f);
        return Sample(a, "Land", duration, 0, t =>
        {
            float now = t * duration, beats = MathF.Min(now / beat, Beats), flare = Ease(beats / 2.2f), after = MathF.Max(0, (now - touch) / settle);
            float rear = 1 - Ease(after / 0.35f), sink = MathF.Sin(MathF.PI * Math.Clamp((after - 0.05f) / 0.6f, 0, 1));
            var body = new Body
            {
                Lift = (0.05f * rear - 0.14f * sink) * leg - 0.006f * Ease(after),
                Pitch = -0.45f * rear + 0.04f * sink,
                NeckReach = 0.06f * rear,
                TailLift = 0.5f * (1 - Ease(after)),
                EarBack = 0.35f * (1 - Ease(after)),
            };
            var ground = Solve(a, body, Reared(a, rear, rear * 0.7f));
            WingRig.Apply(a, ground, Beaten(beats, middle, swing, 1 - Ease((after - 0.15f) / 0.75f), body.Pitch * 0.6f));
            return Mix(a, Aloft(a, beats), ground, flare, 0.12f * leg * MathF.Sin(MathF.PI * flare));
        }, loops: false) with { Contact = touch };
    }
}
