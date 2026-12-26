using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Dinosaurs balance: whatever the trunk does, the tail stays level behind it and the neck brings the head back up.
/// On two legs the body swings over one foot after the other; on four it walks like an elephant or trots.
/// </summary>
public static partial class Motion
{
    /// <summary>What a dinosaur's body does. Angles in radians, lengths in hip heights.</summary>
    private struct Stride
    {
        public float Lift, Ahead, Sway, Roll;
        /// <summary>Nose down about the hips; and bending of the back on top of it, over spine and chest.</summary>
        public float Pitch, Back;
        /// <summary>Where hips, shoulders and head point; positive is to the left.</summary>
        public float Hips, Chest, Head, Tilt;
        /// <summary>The whole neck down, evenly, and the head down on top of it.</summary>
        public float Neck, Nod;
        public float Jaw, Frill;
        /// <summary>Tail: a wave of this size at this point of its cycle, a steady bend to the left over its whole length, and its rise.</summary>
        public float Wave, Phase, Bend, TailUp;
        /// <summary>Arms raised ahead, and spread to the sides.</summary>
        public float ArmLeft, ArmRight, ArmsOut, Grab;
    }

    private static IReadOnlyList<Clip> BuildDino(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        bool heavy = r.Gait == GaitKind.Amble;
        float[] walk = r.Biped ? [0, 0.5f] : [0.25f, 0, 0.75f, 0.5f], trot = r.Biped ? walk : [0, 0.5f, 0.5f, 0];
        var death = new Death(a, body);
        float give = 0.22f * MathF.Min(1, a.Legs.Min(l => a[l.Upper].Y) / 0.8f); // short forelegs cannot fold as far
        return
        [
            DinoIdle(a),
            Stalk(a, "Walk", walk, r.Biped ? 1.55f : 1.25f, r.Biped ? 0.60f : 0.67f, 0.13f, 0.11f, 0.010f, false),
            heavy ? Stalk(a, "Run", walk, r.Biped ? 2.05f : 1.55f, r.Biped ? 0.52f : 0.55f, r.Biped ? 0.62f : 0.55f, 0.15f, 0.018f, false)
                : Stalk(a, "Run", trot, r.Biped ? 2.70f : 2.00f, r.Biped ? 0.37f : 0.42f, (r.Biped ? 2.1f : 1.0f) * Math.Clamp(MathF.Pow(r.Size, -0.25f), 0.7f, 1.4f), 0.24f, 0.035f, true),
            DinoEat(a), DinoLook(a), DinoAttack(a), Roar(a),
            Sample(a, "Death", death.Duration, 0, death.Build(buckle => SolveDino(a, new Stride { Lift = -give * buckle, Pitch = (r.Biped ? 0.10f : 0.03f) * buckle, Neck = 0.15f * buckle, Jaw = 0.25f * buckle, Wave = 0.05f * buckle, Phase = buckle * 3 }, Still)), loops: false),
        ];
    }

    /// <summary>A leg that pushes off rolls over its toes.</summary>
    private static float PushOff(Anatomy a, bool fast) => a.Recipe.Foot == FootKind.Pad ? 0.40f : a.Recipe.Size < 0.4f && !fast ? 0.60f : 0.75f; // tiny feet step so quickly that less will do

    /// <summary>How far the body has to sink for every foot to reach both ends of a step; the step gets shorter if that is too far.</summary>
    private static (float Travel, float Crouch) Footing(Anatomy a, float travel, bool fast)
    {
        float push = PushOff(a, fast);
        for (; ; travel *= 0.94f)
            for (float crouch = 0; crouch < 0.13f; crouch += 0.01f)
                if (travel < 0.05f || a.Legs.All(l => Reaches(l, travel / 2, 0, crouch) && Reaches(l, 0, 0, crouch) && Reaches(l, -travel / 2, push, crouch))) return (travel, crouch + 0.005f);

        bool Reaches(Leg leg, float ahead, float roll, float crouch)
        {
            Vector3 hip = a[leg.Upper] - Vector3.UnitY * crouch, knuckles = a[leg.Foot] + Vector3.UnitZ * ahead;
            var ankle = knuckles - Vector3.Transform(a[leg.Foot] - a[leg.Shank], About(Vector3.UnitX, roll));
            return Vector3.Distance(hip, ankle) < 0.985f * (Vector3.Distance(a[leg.Upper], a[leg.Lower]) + Vector3.Distance(a[leg.Lower], a[leg.Shank]));
        }
    }

    /// <param name="beat">When each foot lands.</param>
    /// <param name="length">Distance per cycle.</param>
    /// <param name="ground">Share of the cycle that a foot is down.</param>
    private static Clip Stalk(Anatomy a, string name, float[] beat, float length, float ground, float froude, float lift, float bounce, bool aerial)
    {
        var r = a.Recipe;
        float shortest = a.Legs.Min(l => a[l.Upper].Y);
        var (travel, crouch) = Footing(a, length * ground * shortest * r.StrideLength, name == "Run");
        float speed = MathF.Sqrt(froude * Gravity * shortest * r.Size) * MathF.Sqrt(r.StrideLength) * MathF.Min(1, MathF.Sqrt(travel / (length * ground * shortest * r.StrideLength) + 0.05f));
        // No step is quicker than a few frames, or it would flicker instead of run.
        speed = MathF.Min(speed, travel / ground * r.Size / 0.08f);
        float duration = travel / ground * r.Size / speed, push = PushOff(a, name == "Run");
        bool fast = name == "Run", two = r.Biped;
        float highest = aerial ? (ground + 0.5f) / 2 : ground / 2, first = beat[two ? 0 : 1];
        return Sample(a, name, duration, speed, t =>
        {
            float step = MathF.Cos((t - highest) * MathF.Tau * 2), over = MathF.Cos((t - first - ground / 2) * MathF.Tau), reach = MathF.Cos((t - first) * MathF.Tau);
            float turn = two ? fast ? 0.13f : 0.10f : 0.05f;
            var body = new Stride
            {
                Lift = -crouch + step * bounce, Sway = over * (two ? 0.030f : 0.018f) * (fast ? 0.5f : 1), Roll = over * (two ? -0.025f : 0.015f),
                Hips = -turn * reach, Chest = turn * 0.7f * reach, Head = 0,
                Pitch = (fast && two ? 0.10f : 0.02f) + 0.018f * MathF.Cos((t - highest - 0.12f) * MathF.Tau * 2),
                // The head pushes ahead at every step, as a pigeon's does, only less.
                Neck = (fast ? 0.10f : 0.03f) + 0.045f * MathF.Cos((t - 0.14f) * MathF.Tau * 2), Nod = (fast ? -0.08f : -0.02f) - 0.040f * MathF.Cos((t - 0.14f) * MathF.Tau * 2),
                Wave = two ? 0.045f : 0.055f, Phase = (t - first) * MathF.Tau - 0.9f, TailUp = fast ? 0.08f : 0.02f,
                Jaw = fast && r.Teeth > 0.01f ? 0.14f : 0,
                ArmLeft = 0.10f * reach + (fast ? 0.25f : 0), ArmRight = -0.10f * reach + (fast ? 0.25f : 0), ArmsOut = r.Plumes > 0.05f && fast ? 0.35f : 0,
            };
            var feet = new Foot[4];
            for (int i = 0; i < a.Legs.Count; i++)
            {
                float phase = Wrap(t - beat[i]);
                if (phase < ground)
                {
                    float s = phase / ground;
                    feet[i] = new(new(0, 0, travel * (0.5f - s)), push * Ease((s - 0.45f) / 0.55f), 0);
                }
                else
                {
                    float air = 1 - ground, s = (phase - ground) / air, slope = -travel / ground * air;
                    float high = MathF.Sin(MathF.PI * MathF.Pow(s, 0.8f));
                    // Folds up behind, swings through and comes down flat.
                    feet[i] = new(new(0, MathF.Pow(high, two ? 1.25f : 2) * lift * r.StepHeight * (fast && two ? 1.25f : 1), Hermite(-0.5f * travel, slope, 0.5f * travel, slope, s)), push * (1 - Ease(s / 0.8f)), push * 1.25f * MathF.Sin(MathF.PI * Math.Clamp(s / 0.9f, 0, 1)));
                }
            }
            return SolveDino(a, body, feet);
        });
    }

    // ---------------------------------------------------------------- at ease

    private static Clip DinoIdle(Anatomy a)
    {
        var r = a.Recipe;
        float breath = Math.Clamp(2.2f * MathF.Pow(r.Size, 0.25f), 1.1f, 3.4f);
        int breaths = Math.Max(3, (int)MathF.Round(8 / breath));
        bool nervous = r.Size < 1.2f && r.Biped; // small ones keep turning their heads in jerks, like hens
        return Sample(a, "Idle", breaths * breath, 0, t =>
        {
            float b = MathF.Sin(t * MathF.Tau * breaths), quick = nervous ? 0.018f : 0.07f;
            float look = Hold(t, 0.10f, 0.34f, quick) * 0.38f - Hold(t, 0.40f, 0.62f, quick) * 0.30f + Hold(t, 0.70f, 0.90f, quick) * 0.16f;
            return SolveDino(a, new Stride
            {
                Lift = -0.012f + b * 0.004f, Back = b * 0.006f, Nod = b * 0.012f, Neck = -b * 0.012f + 0.05f * Hold(t, 0.40f, 0.62f, 0.07f),
                Sway = 0.012f * MathF.Sin(t * MathF.Tau), Head = look, Chest = look * 0.10f, Tilt = look * (nervous ? 0.45f : 0.15f),
                Wave = 0.055f, Phase = t * MathF.Tau * 2, Jaw = r.Teeth > 0.01f ? 0.05f + 0.03f * b : 0,
                ArmLeft = 0.05f * b, ArmRight = 0.05f * b, Grab = 0.3f * Hold(t, 0.42f, 0.58f, 0.03f),
            }, Still);
        });
    }

    private static Clip DinoEat(Anatomy a)
    {
        var r = a.Recipe;
        bool meat = r.Teeth > 0.01f, high = r.NeckLength > 0.9f && r.NeckAngle > 35;
        float chew = Math.Clamp(0.62f * MathF.Pow(r.Size, 0.2f), 0.30f, 0.95f);
        int bites = Math.Max(6, (int)MathF.Round(5.5f / chew));
        float open = meat ? 0.45f : 0.22f, down = high ? 0 : Down(0), wide = high ? 0 : Down(open);
        // Horns that point ahead would plough the ground if the face were turned right down.
        return Sample(a, "Eat", bites * chew, 0, t =>
        {
            float bite = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * bites);
            if (high)
            {
                // Leaves from the top of a tree: a bite here, a bite there.
                float side = Hold(t, 0.05f, 0.45f, 0.10f) - Hold(t, 0.55f, 0.95f, 0.10f);
                return SolveDino(a, new Stride { Neck = -0.10f - 0.10f * MathF.Abs(side) + 0.03f * bite, Nod = 0.22f - 0.10f * bite, Head = side * 0.55f, Chest = side * 0.06f, Jaw = open * bite, Wave = 0.05f, Phase = t * MathF.Tau * 2 }, Still);
            }
            // Meat is torn off with a jerk; then the head comes up to swallow.
            float tear = meat ? Hold(t, 0.34f, 0.56f, 0.04f) : 0, swallow = Hold(t, 0.66f, 0.92f, 0.08f) * (meat ? 1 : 0.35f), shake = MathF.Sin((t - 0.34f) / 0.22f * MathF.Tau * 3);
            float jaw = open * bite * (1 - tear);
            var body = Stoop(down + (wide - down) * jaw / open, jaw);
            body.Neck -= 0.40f * swallow + 0.10f * tear; body.Nod -= 0.35f * swallow; body.Pitch *= 1 - 0.35f * swallow;
            body.Head = tear * shake * 0.20f + 0.08f * MathF.Sin(t * MathF.Tau); body.Tilt = tear * shake * 0.16f;
            body.Wave = 0.05f; body.Phase = t * MathF.Tau * 2;
            return SolveDino(a, body, Still);
        });

        float Down(float jaw)
        {
            float low = -1.2f, most = 3;
            for (int i = 0; i < 18; i++)
            {
                float middle = (low + most) / 2;
                if (JawHeight(a, SolveDino(a, Stoop(middle, jaw), Still)) > 0.012f) low = middle; else most = middle;
            }
            return low;
        }

        // Feathered arms are spread over the meal, as a hawk does it: mine.
        // First the neck, then the body tips over the hips, and last the legs give.
        Stride Stoop(float s, float jaw)
        {
            float neck = MathF.Min(s, 1), tip = Math.Clamp(s - 1, 0, 1), crouch = Math.Clamp(s - 2, 0, 1), tuck = r.HornLength > 0.05f || r.NoseHorn > 0.05f ? -0.35f : 0.12f, hold = r.Plumes > 0.05f ? 1.0f : 0.3f, limber = 0.55f + 0.45f * MathF.Min(1.6f, r.NeckLength);
            return r.Biped
                ? new Stride { Neck = neck * limber + tip * 0.25f, Nod = neck * tuck - jaw * 0.4f, Pitch = neck * 0.10f + tip * 0.62f, Lift = -tip * 0.08f - crouch * 0.26f, Jaw = jaw, ArmLeft = tip * hold, ArmRight = tip * hold, ArmsOut = r.Plumes > 0.05f ? tip * 1.25f : 0 }
                : new Stride { Neck = neck * limber + tip * 0.35f, Nod = neck * tuck - jaw * 0.4f, Pitch = tip * 0.10f + crouch * 0.12f, Lift = -crouch * 0.12f, Jaw = jaw };
        }
    }

    private static Clip DinoLook(Anatomy a)
    {
        var r = a.Recipe;
        return Sample(a, "Look", Math.Clamp(5.5f * MathF.Pow(r.Size, 0.12f), 4, 7), 0, t =>
        {
            float left = Hold(t, 0.06f, 0.42f, 0.09f), right = Hold(t, 0.46f, 0.88f, 0.10f), alert = Hold(t, 0, 0.98f, 0.12f), breath = MathF.Sin(t * MathF.Tau * 4);
            return SolveDino(a, new Stride
            {
                Head = left * 1.0f - right * 0.95f, Chest = (left - right) * 0.14f, Hips = (left - right) * -0.05f, Tilt = (left - right) * -0.12f,
                Pitch = r.Biped ? -0.20f * alert : 0, Neck = (r.Biped ? -0.12f : -0.20f) * alert, Nod = 0.10f * alert, Lift = breath * 0.003f - 0.012f,
                Bend = (left - right) * -0.35f, Wave = 0.04f, Phase = t * MathF.Tau, Frill = 0.10f * alert, ArmLeft = 0.15f * alert, ArmRight = 0.15f * alert,
            }, Still);
        });
    }

    /// <summary>Draws breath with the head thrown back, then lets the whole valley know. Contact is where the noise starts.</summary>
    private static Clip Roar(Anatomy a)
    {
        var r = a.Recipe;
        float duration = 3.0f * Math.Clamp(MathF.Pow(r.Size, 0.25f), 0.6f, 1.4f);
        bool tall = r.NeckLength > 1;
        return Sample(a, "Roar", duration, 0, t =>
        {
            float breathe = Hold(t, 0.02f, 0.30f, 0.12f), roar = Hold(t, 0.24f, 0.80f, 0.08f), shake = MathF.Sin(t * duration * MathF.Tau * 5) * roar, slow = MathF.Sin((t - 0.24f) / 0.56f * MathF.Tau) * roar;
            return SolveDino(a, new Stride
            {
                Pitch = r.Biped ? -0.16f * breathe + 0.14f * roar : -0.03f * breathe, Lift = -0.02f + 0.01f * breathe - 0.05f * roar, Ahead = -0.05f * breathe + 0.07f * roar,
                Neck = tall ? -0.25f * roar : -0.25f * breathe + 0.02f * roar, Nod = -0.05f * breathe - (r.CrestTube > 0.05f || tall ? 0.45f : 0.40f) * roar,
                Jaw = 0.08f * breathe + (0.80f + 0.05f * shake) * roar * MathF.Min(1, 0.45f + r.Teeth * 20), Head = slow * 0.28f + shake * 0.012f, Tilt = slow * 0.08f + shake * 0.015f,
                TailUp = 0.10f * roar, Wave = 0.05f + 0.05f * roar, Phase = t * MathF.Tau * 2, Frill = roar * 0.6f,
                ArmLeft = 0.35f * roar, ArmRight = 0.35f * roar, ArmsOut = (r.Plumes > 0.05f ? 1.0f : 0.25f) * roar, Grab = 0.4f * roar,
            }, Still);
        }, loops: false) with { Contact = duration * 0.28f };
    }

    // ---------------------------------------------------------------- quarrels

    private static Clip DinoAttack(Anatomy a)
    {
        var r = a.Recipe;
        float quick = Math.Clamp(MathF.Pow(r.Size, 0.25f), 0.65f, 1.45f), leg = a.Legs.Min(l => a[l.Upper].Y);
        var (duration, hit) = r.Attack switch
        {
            AttackKind.Butt => (2.0f * quick, 0.50f),
            AttackKind.Lash => (1.6f * quick, 0.46f),
            AttackKind.Stomp => (3.0f * quick, 0.58f),
            AttackKind.Pounce => (1.7f * quick, 0.47f),
            AttackKind.Swipe => (2.0f * quick, 0.36f),
            AttackKind.Kick => (1.3f * quick, 0.42f),
            AttackKind.Threat => (3.2f * quick, 0.74f),
            _ => (1.7f * quick, 0.40f),
        };
        return Sample(a, "Attack", duration, 0, Soft(duration, t => r.Attack switch
        {
            AttackKind.Butt => Ram(t),
            AttackKind.Lash => Whip(t),
            AttackKind.Stomp => Stomp(t),
            AttackKind.Pounce => Pounce(t),
            AttackKind.Swipe => Slash(t),
            AttackKind.Kick => Boot(t),
            AttackKind.Threat => Hiss(t),
            _ => Chomp(t),
        }), loops: false) with { Contact = duration * hit };

        // One foot after the other goes ahead with the body, and home again.
        Foot[] Follow(float t, float far) => [.. Enumerable.Range(0, 4).Select(i =>
        {
            float late = i is 0 or 3 ? 0 : 0.05f, go = Math.Clamp((t - hit + 0.17f - late) / 0.12f, 0, 1), home = Math.Clamp((t - 0.76f - late * 1.6f) / 0.12f, 0, 1);
            float air = MathF.Sin(MathF.PI * go) + MathF.Sin(MathF.PI * home);
            return new Foot(new(0, air * 0.10f * leg, far * (Ease(go) - Ease(home))), 0.2f * air, 0.35f * air);
        })];

        // Two steps, jaws like a trap, and then the shaking starts.
        Pose Chomp(float t)
        {
            float back = Hold(t, 0, hit - 0.02f, 0.14f), ahead = Ease((t - hit + 0.16f) / 0.15f) * (1 - Ease((t - 0.76f) / 0.18f));
            float open = Ease((t - 0.06f) / 0.16f) * (1 - Ease((t - hit + 0.03f) / 0.035f)), shake = Hold(t, hit + 0.05f, 0.76f, 0.06f), side = MathF.Sin((t - hit - 0.05f) / (0.71f - hit) * MathF.Tau * 2.5f);
            const float far = 0.26f;
            return SolveDino(a, new Stride
            {
                Ahead = far * leg * (ahead - 0.30f * back), Lift = -0.05f - 0.05f * ahead, Pitch = r.Biped ? -0.14f * back + 0.26f * ahead : 0,
                Neck = -0.35f * back + 0.30f * ahead, Nod = 0.10f * back - 0.42f * open - 0.08f * ahead, Jaw = open * 0.72f + 0.05f * shake,
                Head = shake * side * 0.32f, Chest = shake * side * 0.08f, Hips = shake * side * -0.05f, Tilt = shake * side * 0.20f,
                TailUp = 0.05f * ahead, Bend = shake * side * -0.25f, Wave = 0.05f, Phase = t * MathF.Tau * 2, ArmLeft = 0.3f * ahead, ArmRight = 0.3f * ahead, Grab = ahead,
            }, Follow(t, far * leg));
        }

        // Head down, charge, and for those with horns a toss upwards.
        Pose Ram(float t)
        {
            float low = Hold(t, 0.02f, 0.70f, 0.20f), back = Hold(t, 0.10f, hit - 0.10f, 0.12f), ahead = Ease((t - hit + 0.14f) / 0.14f) * (1 - Ease((t - 0.74f) / 0.20f));
            bool horns = r.HornLength > 0.04f || r.NoseHorn > 0.03f || r.Shield > 0.05f;
            float toss = horns ? Bump(t, hit + 0.09f, 0.13f) : 0, jolt = Bump(t, hit + 0.03f, 0.05f);
            float far = (r.Biped ? 0.36f : 0.30f) * leg;
            return SolveDino(a, new Stride
            {
                Ahead = far * (ahead - 0.35f * back) - 0.04f * jolt, Lift = -0.05f - 0.05f * low + 0.03f * toss, Pitch = r.Biped ? 0.22f * low : 0.05f * low - 0.06f * toss,
                Neck = (r.Biped ? 0.10f : 0.30f) * low - 0.55f * toss + 0.10f * jolt, Nod = (r.Biped ? 0.85f : 0.42f) * low - 0.45f * toss, Tilt = toss * 0.18f,
                TailUp = 0.10f * low, Wave = 0.05f, Phase = t * MathF.Tau * 2, ArmLeft = -0.2f * low, ArmRight = -0.2f * low,
            }, Follow(t, far));
        }

        // The tail is wound up to one side and comes round. Whoever stood there does not any more.
        Pose Whip(float t)
        {
            float wind = Ease(t / 0.32f), strike = Ease((t - 0.36f) / 0.17f), home = Ease((t - 0.66f) / 0.32f), side = (wind - 2.0f * strike) * (1 - home), aim = wind * (1 - home);
            return SolveDino(a, new Stride
            {
                Hips = side * -0.24f, Chest = side * 0.10f, Head = aim * 0.60f, Lift = -0.04f * aim, Roll = side * 0.03f, Bend = side * 1.55f, Wave = 0.10f * Bump(t, 0.52f, 0.16f), Phase = t * MathF.Tau * 2,
                TailUp = (r.TailClub > 0.01f ? -0.04f : 0.05f) * aim, Jaw = 0.25f * Hold(t, 0.12f, 0.70f, 0.12f) * MathF.Min(1, r.Teeth * 30 + 0.4f), Nod = -0.1f * aim,
            }, Still);
        }

        // Up on the hind legs, a moment of doubt for everyone below, and down.
        Pose Stomp(float t)
        {
            float up = Ease((t - 0.10f) / 0.30f) * (1 - MathF.Pow(Math.Clamp((t - 0.46f) / (hit - 0.46f), 0, 1), 2)), thud = Bump(t, hit + 0.04f, 0.07f), gather = Bump(t, 0.09f, 0.09f);
            float tip = -0.62f * up;
            var hip = a.HipMiddle;
            var feet = new Foot[4];
            for (int i = 0; i < a.Legs.Count; i++)
            {
                if (!a.Legs[i].Front) continue;
                // The forefeet go where the rising shoulders take them, and dangle.
                var at = a.Legs[i].Toe;
                feet[i] = new(Vector3.Transform(at - hip, About(Vector3.UnitX, tip)) + hip - at + new Vector3(0, -0.06f * up, 0.10f * up * (a.Legs[i].Left ? 1 : 0.4f)), 0.3f * up, 0.5f * up);
            }
            return SolveDino(a, new Stride
            {
                Pitch = tip + 0.03f * thud, Lift = -0.04f * gather - 0.05f * up - 0.05f * thud, Ahead = -0.10f * up, Neck = 0.10f * gather - 0.12f * up + 0.18f * thud, Nod = 0.10f * up, TailUp = -0.05f * up,
                Jaw = 0.4f * up, Wave = 0.04f, Phase = t * MathF.Tau * 2,
            }, feet);
        }

        // Crouch, leap, both sickles first; it lands biting.
        Pose Pounce(float t)
        {
            float crouch = Hold(t, 0.02f, 0.27f, 0.12f), air = Math.Clamp((t - 0.25f) / 0.32f, 0, 1), arc = 4 * air * (1 - air), kick = Bump(t, hit, 0.17f), land = Hold(t, 0.55f, 0.80f, 0.07f), side = MathF.Sin((t - 0.6f) / 0.2f * MathF.Tau * 2);
            var foot = new Foot(new(0, arc * 0.62f + 0.12f * kick, 0.46f * kick - 0.18f * arc * (1 - kick)), -0.55f * kick + 0.4f * arc * (1 - kick), -0.45f * kick);
            return SolveDino(a, new Stride
            {
                Lift = -0.24f * crouch + 0.50f * arc - 0.14f * land, Ahead = -0.10f * crouch + 0.10f * arc, Pitch = 0.16f * crouch - 0.52f * kick + 0.38f * land, Neck = -0.30f * crouch + 0.15f * kick + 0.45f * land, Nod = 0.15f * crouch - 0.15f * land,
                Jaw = 0.55f * Hold(t, 0.22f, 0.60f, 0.08f) + 0.12f * land, Head = land * side * 0.22f, Tilt = land * side * 0.15f, TailUp = 0.25f * arc, Wave = 0.05f, Phase = t * MathF.Tau * 2,
                ArmLeft = 0.9f * arc + 0.5f * land, ArmRight = 0.9f * arc + 0.5f * land, ArmsOut = 0.9f * arc, Grab = land,
            }, [foot, foot with { Offset = foot.Offset * 0.94f }, default, default]);
        }

        // Arms wide, then the left scythe and the right one.
        Pose Slash(float t)
        {
            float up = Hold(t, 0.02f, 0.84f, 0.16f), left = Ease((t - hit + 0.07f) / 0.09f) * (1 - Ease((t - 0.74f) / 0.2f)), right = Ease((t - hit - 0.13f) / 0.09f) * (1 - Ease((t - 0.78f) / 0.2f));
            return SolveDino(a, new Stride
            {
                Pitch = -0.20f * up + 0.10f * (left + right), Lift = -0.04f * up, Ahead = 0.05f * (left + right), Chest = -0.22f * left + 0.40f * right, Hips = -0.05f * left + 0.10f * right, Neck = -0.12f * up, Nod = 0.15f * up,
                ArmLeft = 1.75f * up - 1.45f * left, ArmRight = 1.75f * up - 1.45f * right, ArmsOut = 0.55f * up * (1 - 0.6f * MathF.Max(left, right)), Grab = -0.3f * up, Jaw = 0.35f * up, Wave = 0.05f, Phase = t * MathF.Tau * 2, TailUp = 0.05f * up,
            }, Still);
        }

        Pose Boot(float t)
        {
            float lean = Hold(t, 0, 0.72f, 0.16f), knee = Bump(t, hit - 0.13f, 0.14f), kick = Bump(t, hit, 0.12f);
            float high = MathF.Max(knee, kick);
            return SolveDino(a, new Stride
            {
                Sway = -0.10f * lean, Roll = 0.05f * lean, Pitch = -0.22f * lean, Lift = -0.04f * lean, Neck = -0.05f * lean, Nod = 0.1f * lean, Hips = -0.10f * kick, ArmsOut = 0.6f * lean, ArmLeft = 0.3f * lean, ArmRight = 0.3f * lean,
                Wave = 0.04f, Phase = t * MathF.Tau * 2, TailUp = 0.06f * lean,
            }, [new(new(0, 0.30f * high + 0.22f * kick, 0.05f * knee + 0.62f * kick), 0.5f * knee - 0.5f * kick, 0.4f * knee - 0.3f * kick), default, default, default]);
        }

        // Tall, frill open, rattling; and then it spits, or snaps.
        Pose Hiss(float t)
        {
            float up = Hold(t, 0.03f, 0.92f, 0.12f), show = Ease((t - 0.12f) / 0.07f) * (1 - Ease((t - 0.86f) / 0.11f)), snap = Bump(t, hit, 0.07f), sway = MathF.Sin((t - 0.2f) * MathF.Tau * 2.5f) * Hold(t, 0.2f, 0.66f, 0.1f);
            return SolveDino(a, new Stride
            {
                Pitch = -0.22f * up + 0.30f * snap, Lift = -0.02f * up, Ahead = 0.08f * snap - 0.04f * up, Neck = -0.18f * up + 0.35f * snap, Nod = 0.22f * up - 0.22f * show, Frill = show, Jaw = show * 0.60f * (1 - 0.85f * Bump(t, hit + 0.03f, 0.05f)),
                Head = sway * 0.24f, Chest = sway * 0.08f, Tilt = 0.12f * sway, Bend = sway * -0.3f, Wave = 0.05f, Phase = t * MathF.Tau * 2, ArmLeft = 0.5f * up, ArmRight = 0.5f * up, ArmsOut = 0.6f * up,
            }, Still);
        }
    }

    // ---------------------------------------------------------------- posing

    private static Pose SolveDino(Anatomy a, in Stride body, Foot[] feet)
    {
        int n = a.Bones.Count, hips = a["Hips"], necks = a.NeckBones;
        var pose = new Pose(n);
        var local = pose.Rotations;
        for (int i = 1; i < n; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        pose.Translations[hips] += new Vector3(body.Sway, body.Lift, body.Ahead);
        local[hips] = Turn(body.Pitch, body.Hips) * About(Vector3.UnitZ, body.Roll);
        float twist = (body.Chest - body.Hips) / 2, face = body.Head - body.Chest, level = -body.Pitch - body.Back;
        local[a["Spine"]] = Turn(body.Back / 2, twist);
        local[a["Chest"]] = Turn(body.Back / 2, twist);
        for (int i = 0; i < necks; i++) local[a[a.NeckBone(i)]] = Turn((level + body.Neck) / necks, face * 0.70f / necks);
        local[a["Head"]] = Turn(body.Nod, face * 0.30f) * About(a.HeadForward, body.Tilt);
        Mouthparts(a, pose, body.Jaw, 0, body.Frill);
        for (int i = 1; i <= a.TailBones; i++)
        {
            float along = i / (float)a.TailBones, wave = body.Wave * (0.45f + 0.75f * along) * MathF.Sin(body.Phase - i * TailLag);
            local[a[$"Tail{i}"]] = Turn(i <= 2 ? (-body.Pitch + body.TailUp) / 2 : 0, wave + body.Bend * (0.5f + along) / a.TailBones / 1.06f - (i <= 2 ? body.Hips * 0.4f : 0));
        }
        if (a.Recipe.Biped)
            for (int side = 1; side >= -1; side -= 2)
            {
                string which = side > 0 ? "L" : "R";
                float raise = (side > 0 ? body.ArmLeft : body.ArmRight) + body.Pitch * 0.5f;
                local[a["ArmUpper" + which]] = About(Vector3.UnitZ, side * body.ArmsOut) * Turn(-raise, 0);
                local[a["ArmLower" + which]] = Turn(raise * 0.35f - body.Grab * 0.35f, 0);
                local[a["Hand" + which]] = Turn(body.Grab * 0.5f, 0);
            }
        if (a.Recipe.Biped) RaiseArms(a, pose);
        RaiseTail(a, pose);
        PlantLegs(a, pose, feet, 0);
        return pose;
    }

    /// <summary>Lifts each arm just as far as its claws and feathers need to clear the ground, however low the body goes.</summary>
    private static void RaiseArms(Anatomy a, Pose pose)
    {
        var r = a.Recipe;
        var (_, elbow, wrist, tip) = a.Arm;
        var claws = tip + Vector3.Normalize(tip - wrist) * r.HandClaws * 0.8f;
        float quill = r.Plumes > 0.05f ? r.ArmLength * r.Plumes : 0;
        foreach (bool left in (ReadOnlySpan<bool>)[true, false])
        {
            string which = left ? "L" : "R";
            int upper = a["ArmUpper" + which], lower = a["ArmLower" + which], hand = a["Hand" + which];
            var side = new Vector3(left ? 1 : -1, 1, 1);
            var hanging = pose.Rotations[upper];
            const float clear = 0.015f;
            if (Low(0) >= clear) continue;
            float least = 0, most = 0;
            while (most < 2.2f && Low(most) < clear) (least, most) = (most, most + 0.2f);
            for (int i = 0; i < 8; i++)
            {
                float middle = (least + most) / 2;
                if (Low(middle) < clear) least = middle; else most = middle;
            }
            Low(most);

            float Low(float raise)
            {
                pose.Rotations[upper] = Turn(-raise, 0) * hanging;
                var world = World(a, pose);
                float low = MathF.Min(Height(hand, claws), Height(lower, elbow));
                if (quill > 0) // where the longest feathers of the forearm and the hand end
                    low = MathF.Min(low, MathF.Min(Height(lower, Vector3.Lerp(elbow, wrist, 0.7f) + Vector3.Normalize(new Vector3(0.34f, -0.60f, -0.75f)) * quill), Height(hand, tip + Vector3.Normalize(new Vector3(0.40f, -0.40f, -0.95f)) * quill)));
                return low;
                float Height(int bone, Vector3 at) => Vector3.Transform((at - a.Arm.Shoulder) * side + a[upper] - a[bone], world[bone]).Y;
            }
        }
    }

    /// <summary>A long tail bends upwards at its root before it would be pushed into the ground.</summary>
    private static void RaiseTail(Anatomy a, Pose pose)
    {
        int first = a["Tail1"], second = a["Tail2"], last = a[$"Tail{a.TailBones}"];
        var tip = a.TailPoint(1);
        float allowed = MathF.Min(0.05f, tip.Y);
        for (int i = 2; i <= a.TailBones; i++) allowed = MathF.Min(allowed, a[a[$"Tail{i}"]].Y);
        Quaternion one = pose.Rotations[first], two = pose.Rotations[second];
        if (Low(0) >= allowed) return;
        float least = 0, most = 0;
        while (most < 1.2f && Low(most) < allowed) (least, most) = (most, most + 0.1f);
        for (int i = 0; i < 8; i++)
        {
            float middle = (least + most) / 2;
            if (Low(middle) < allowed) least = middle; else most = middle;
        }
        Low(most);

        float Low(float raise)
        {
            pose.Rotations[first] = Turn(raise / 2, 0) * one;
            pose.Rotations[second] = Turn(raise / 2, 0) * two;
            var world = World(a, pose);
            float low = Vector3.Transform(tip - a[last], world[last]).Y;
            for (int i = 3; i <= a.TailBones; i++) low = MathF.Min(low, Vector3.Transform(Vector3.Zero, world[a[$"Tail{i}"]]).Y);
            return low;
        }
    }
}
