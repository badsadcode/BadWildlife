using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Seals are fish that never quite left the land. A sea lion props itself up on its front flippers and walks on them; a true
/// seal cannot, and throws its belly along the ground like a very large caterpillar.
/// </summary>
public static partial class Motion
{
    private static IReadOnlyList<Clip> BuildSeal(Anatomy a, AnimalMesh body)
    {
        bool walks = Walks(a.Recipe);
        return
        [
            SealIdle(a, body),
            walks ? Paddle(a, body, "Walk") : Galumph(a, body, "Walk"),
            walks ? Paddle(a, body, "Run") : Galumph(a, body, "Run"),
            SealEat(a, body), SealLook(a, body), SealAttack(a, body), Bark(a, body), SealSwim(a), SealDeath(a, body),
        ];
    }

    private static bool Walks(AnimalRecipe r) => r.SealUpright > 0.35f && r.SideFin > 0.2f;

    /// <summary>Raises the front: each stretch from the hips to the neck a little steeper than the last, and the head level again.</summary>
    private static void Prop(Anatomy a, Stroke s, float amount, float neck = 0, float head = 0)
    {
        // Head, two of the neck, chest, spine, hips.
        ReadOnlySpan<float> steep = [0.10f, 0.85f, 1.15f, 1.05f, 0.80f, 0.42f];
        for (int k = 0; k < steep.Length; k++) s.Up[k] += steep[k] * amount + (k is 1 or 2 ? neck : k == 0 ? head : neck * 0.3f);
    }

    /// <summary>How steeply it sits when it does nothing. As far as its flippers reach, and no farther.</summary>
    private static float Seat(Anatomy a)
    {
        var r = a.Recipe;
        return Walks(r) ? 0.95f * r.SealUpright * Math.Clamp(r.SideFin / 0.5f, 0.5f, 1.05f) : 0.10f;
    }

    /// <summary>Sets the animal down on its belly and, if it stands on its flippers, its hands on the ground.</summary>
    /// <param name="hands">Where each hand is, away from where it rests: ahead and up. Null if the flippers do as they like.</param>
    private static Pose Settled(Anatomy a, AnimalMesh body, Stroke s, float above = 0, Func<int, Vector3>? hands = null, bool flippers = false)
    {
        s.At.Y = 0;
        var pose = SolveSwim(a, s);
        s.At.Y = above + 0.004f - LowestSkin(a, body, pose, flippers);
        pose = SolveSwim(a, s);
        if (hands is not null) foreach (int side in new[] { 1, -1 }) PlantFlipper(a, pose, side, hands(side));
        return pose;
    }

    /// <summary>Upper arm and forearm reach for the ground, and the hand lies flat on it, pointing out and back.</summary>
    private static void PlantFlipper(Anatomy a, Pose pose, int side, Vector3 offset)
    {
        string end = side > 0 ? "L" : "R";
        int first = a[$"Fin1{end}"], second = a[$"Fin2{end}"], hand = a[$"Fin3{end}"], chest = a.Bones[first].Parent;
        var world = World(a, pose);
        var shoulder = Vector3.Transform(pose.Translations[first], world[chest]);
        Vector3 Rest(int i) => Anatomy.Flip(a.FinLine[i + 1] - a.FinLine[i], side);
        float upper = Rest(0).Length(), lower = Rest(1).Length(), reach = upper + lower;
        var ground = new Vector3(side * (a.FinLine[0].X + reach * 0.42f), 0.022f + 0.15f * a.Recipe.SideFinWidth, shoulder.Z - 0.02f) + offset with { X = offset.X * side };
        var way = ground - shoulder;
        float distance = Math.Clamp(way.Length(), MathF.Abs(upper - lower) + 0.02f, reach * 0.995f);
        way = Vector3.Normalize(way);
        float bend = MathF.Acos(Math.Clamp((upper * upper + distance * distance - lower * lower) / (2 * upper * distance), -1, 1));
        // The elbow goes back.
        var pole = Vector3.Normalize(new Vector3(side * 0.25f, 0, -1));
        pole = Vector3.Normalize(pole - way * Vector3.Dot(pole, way));
        var elbow = shoulder + (way * MathF.Cos(bend) + pole * MathF.Sin(bend)) * upper;
        var wrist = shoulder + way * distance;
        Matrix4x4.Decompose(world[chest], out _, out var turned, out _);
        var one = Aim(Rest(0), elbow - shoulder);
        var two = Aim(Rest(1), wrist - elbow);
        var three = Aim(Rest(2), new Vector3(side * 0.80f, -0.02f - offset.Y * 1.5f, -0.60f));
        pose.Rotations[first] = Quaternion.Normalize(Quaternion.Conjugate(turned) * one);
        pose.Rotations[second] = Quaternion.Normalize(Quaternion.Conjugate(one) * two);
        pose.Rotations[hand] = Quaternion.Normalize(Quaternion.Conjugate(two) * three);

        // Along the bone, and the rear edge of the flipper still behind.
        static Quaternion Aim(Vector3 from, Vector3 to) => Quaternion.Normalize(Frame(to) * Quaternion.Conjugate(Frame(from)));
        static Quaternion Frame(Vector3 along)
        {
            along = Vector3.Normalize(along);
            var back = Vector3.Normalize(-Vector3.UnitZ + along * along.Z);
            var up = Vector3.Cross(along, back);
            return Quaternion.CreateFromRotationMatrix(new(along.X, along.Y, along.Z, 0, back.X, back.Y, back.Z, 0, up.X, up.Y, up.Z, 0, 0, 0, 0, 1));
        }
    }

    /// <summary>On land a sea lion turns its hind flippers forward under itself; a seal just drags them.</summary>
    private static Func<int, int, (float, float)> Tucked(Anatomy a, float wag = 0) =>
        Walks(a.Recipe) ? (side, bone) => (0, (bone == 0 ? -1.25f : -0.55f) * a.Recipe.SealUpright + wag * side) : (side, bone) => (0, wag * side);

    private static Clip SealIdle(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        float breath = Math.Clamp(2.4f * MathF.Pow(r.Size * 2, 0.3f), 1.8f, 4), seat = Seat(a);
        bool walks = Walks(r);
        int breaths = (int)MathF.Round(8 / breath);
        return Sample(a, "Idle", breaths * breath, 0, t =>
        {
            var s = Drift(a);
            float b = MathF.Sin(t * MathF.Tau * breaths), look = Hold(t, 0.16f, 0.40f, 0.08f) - Hold(t, 0.56f, 0.78f, 0.08f), stretch = walks ? 0 : Hold(t, 0.44f, 0.96f, 0.14f);
            // Every seal does this now and then: head and tail in the air at once, like a banana.
            Prop(a, s, seat + 0.012f * b + 0.42f * stretch, 0.02f * b, -0.05f * b + 0.10f * stretch);
            Curl(a, s, 0, 0.62f * stretch, 0, 1);
            Curl(a, s, 0.30f * look, 0, 1, 0);
            s.Side[0] += 0.25f * look;
            s.Hind = Tucked(a, 0.12f * MathF.Sin(t * MathF.Tau * 2) * (walks ? 0.4f : 1) + 0.20f * stretch);
            if (!walks) s.Fins = (side, bone) => (bone == 0 ? 0.03f * b : 0, bone == 0 ? 0.35f + (side > 0 ? -0.5f * Bump(t, 0.24f, 0.09f) * MathF.Abs(MathF.Sin(t * MathF.Tau * 12)) : 0) : 0);
            return Settled(a, body, s, hands: walks ? _ => default : null);
        });
    }

    private static Clip SealLook(Anatomy a, AnimalMesh body)
    {
        bool walks = Walks(a.Recipe);
        return Sample(a, "Look", 5, 0, t =>
        {
            var s = Drift(a);
            float left = Hold(t, 0.06f, 0.44f, 0.09f), right = Hold(t, 0.46f, 0.88f, 0.11f), alert = Hold(t, 0, 0.98f, 0.12f), turn = left - right;
            Prop(a, s, Seat(a) + (walks ? 0.08f : 0.34f) * alert, 0.10f * alert, -0.05f * alert);
            Curl(a, s, 0.55f * turn, 0, 1, 0);
            s.Side[0] += 0.40f * turn;
            s.Hind = Tucked(a);
            if (!walks) s.Fins = (_, bone) => (0, bone == 0 ? 0.35f * (1 - alert) : 0);
            return Settled(a, body, s, hands: walks ? _ => default : null);
        });
    }

    // ---------------------------------------------------------------- getting about

    /// <summary>Walks on its hands, one after the other, and swings its behind along; in a hurry both hands go together.</summary>
    private static Clip Paddle(Anatomy a, AnimalMesh body, string name)
    {
        var r = a.Recipe;
        bool fast = name == "Run";
        float stride = (fast ? 0.62f : 0.34f) * MathF.Min(1.2f, r.SideFin / 0.5f), ground = fast ? 0.46f : 0.62f, step = stride * ground;
        float leg = r.SideFin * r.Size, speed = MathF.Sqrt((fast ? 0.46f : 0.10f) * Gravity * leg), duration = stride * r.Size / speed;
        float seat = Seat(a);
        return Sample(a, name, duration, speed, t =>
        {
            var s = Drift(a);
            float wave = MathF.Sin(t * MathF.Tau), twice = MathF.Sin(t * MathF.Tau * 2);
            if (fast)
            {
                Prop(a, s, seat * (0.92f + 0.16f * MathF.Sin((t - 0.55f) * MathF.Tau)), 0.06f * wave, -0.10f * wave);
                Curl(a, s, 0, 0.16f * MathF.Sin((t - 0.10f) * MathF.Tau), 0, 1);
                s.At.Z = 0.03f * MathF.Sin((t - 0.2f) * MathF.Tau);
            }
            else
            {
                Prop(a, s, seat + 0.02f * twice, 0.03f * twice, -0.03f * twice);
                Curl(a, s, 0.12f * wave, 0, 0.6f, -1);
                s.Side[0] -= 0.06f * wave;
                s.Roll = 0.07f * MathF.Sin((t + 0.12f) * MathF.Tau);
                s.At.X = 0.02f * MathF.Sin((t + 0.12f) * MathF.Tau);
            }
            s.Hind = Tucked(a, 0.10f * wave);
            float bounce = fast ? 0.05f * MathF.Pow(0.5f + 0.5f * MathF.Sin((t - 0.45f) * MathF.Tau), 2) : 0;
            return Settled(a, body, s, bounce, side =>
            {
                float phase = Wrap(t + (side > 0 ? 0 : fast ? 0.06f : 0.5f));
                if (phase < ground) return new(0, 0, step * (0.5f - phase / ground));
                float air = 1 - ground, x = (phase - ground) / air, slope = -stride * air, up = MathF.Sin(MathF.PI * x);
                return new(0.05f * up, (fast ? 0.10f : 0.07f) * up * up, Hermite(-0.5f * step, slope, 0.5f * step, slope, x));
            });
        });
    }

    /// <summary>A wave from behind: the hips come forward, the chest is thrown ahead, and the belly never quite leaves the ground.</summary>
    private static Clip Galumph(Anatomy a, AnimalMesh body, string name)
    {
        var r = a.Recipe;
        bool fast = name == "Run";
        float length = SwimSize(a), speed = (fast ? 1.35f : 0.42f) * MathF.Sqrt(length), way = (fast ? 0.46f : 0.24f) * length, duration = way / speed, amount = fast ? 1 : 0.62f;
        return Sample(a, name, duration, speed, t =>
        {
            var s = Drift(a);
            for (int k = 0; k < s.Up.Length; k++)
            {
                float u = a.Chain[k].At;
                s.Up[k] = amount * (0.03f + 0.30f * MathF.Sin((t + u * 0.95f) * MathF.Tau)) * (k == 0 ? 0.25f : 1);
            }
            s.At.Z = 0.05f * amount * MathF.Sin((t + 0.05f) * MathF.Tau);
            s.Fins = (side, bone) => (bone == 0 ? -0.10f * amount * MathF.Sin((t + 0.35f) * MathF.Tau) : 0, bone == 0 ? 0.25f + 0.30f * amount * MathF.Sin((t + 0.25f) * MathF.Tau) : 0);
            s.Hind = (side, bone) => (0.25f * amount * MathF.Max(0, MathF.Sin((t + 0.8f) * MathF.Tau)), -0.06f);
            return Settled(a, body, s, fast ? 0.03f * MathF.Max(0, MathF.Sin((t + 0.3f) * MathF.Tau)) : 0);
        }, lively: true);
    }

    /// <summary>A sea lion flies through the water with its front flippers; a seal sculls with its rear end.</summary>
    private static Clip SealSwim(Anatomy a)
    {
        var r = a.Recipe;
        float fly = Math.Clamp(r.SealUpright * 1.2f, 0, 1), length = SwimSize(a), speed = 1.5f * MathF.Sqrt(length), duration = Mix(0.62f, 1.25f, fly) * length / speed;
        return Sample(a, "Swim", duration, speed, t =>
        {
            var s = Drift(a);
            float wave = MathF.Sin(t * MathF.Tau);
            Undulate(a, s, t, 1 - 0.75f * fly);
            Curl(a, s, 0, 0.07f * fly * MathF.Sin((t - 0.2f) * MathF.Tau));
            // The head is carried lower in the water than on land.
            s.Up[0] += 0.10f; s.Up[1] -= 0.12f; s.Up[2] -= 0.08f;
            s.At.Y = 0.05f * fly * MathF.Sin((t - 0.05f) * MathF.Tau);
            s.Fins = (side, bone) => (fly * (0.10f + (bone == 0 ? 0.55f : 0.28f) * MathF.Sin((t - 0.09f * bone) * MathF.Tau)), bone == 0 ? (1 - fly) * 0.45f + fly * (0.10f - 0.40f * MathF.Cos((t - 0.05f) * MathF.Tau)) : 0);
            s.Hind = (side, bone) => (0.10f * wave * side, 0.06f + 0.16f * (1 - fly) * MathF.Sin((t - 0.35f - 0.1f * bone) * MathF.Tau) * side);
            return SolveSwim(a, s);
        }, lively: true);
    }

    // ---------------------------------------------------------------- food, noise and quarrels

    /// <summary>Height of the lowest point of the head, tusks included.</summary>
    private static float SealChin(Anatomy a, AnimalMesh body, Pose pose)
    {
        int head = a["Head"], jaw = a.Find("Jaw");
        var world = World(a, pose);
        Matrix4x4 skull = Matrix4x4.CreateTranslation(-a[head]) * world[head], chin = jaw < 0 ? skull : Matrix4x4.CreateTranslation(-a[jaw]) * world[jaw];
        float low = float.MaxValue;
        foreach (var v in body.Vertices)
        {
            int bone = (int)(v.Joints & 255);
            if (v.Weights.X > 0.95f && (bone == head || bone == jaw)) low = MathF.Min(low, Vector3.Transform(v.Position / a.Recipe.Size, bone == head ? skull : chin).Y);
        }
        return low;
    }

    /// <summary>How far the neck has to bend down until the mouth is just above the ground.</summary>
    private static float Reach(Anatomy a, AnimalMesh body, Func<float, Pose> pose)
    {
        float low = 0, high = 1.6f;
        for (int i = 0; i < 14; i++)
        {
            float middle = (low + high) / 2;
            if (SealChin(a, body, pose(middle)) > 0.014f) low = middle; else high = middle;
        }
        return low;
    }

    private static Clip SealEat(Anatomy a, AnimalMesh body)
    {
        bool walks = Walks(a.Recipe);
        float seat = Seat(a), down = Reach(a, body, x => Bent(x, 0.30f, 0));
        return Sample(a, "Eat", 4.5f, 0, t =>
        {
            float gulp = Hold(t, 0.62f, 0.94f, 0.09f), chew = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * 9);
            return Bent(down * (1 - 0.75f * gulp), 0.06f + 0.24f * chew * (1 - 0.5f * gulp), 0.10f * MathF.Sin(t * MathF.Tau * 3) * (1 - gulp), 0.35f * gulp);
        });

        Pose Bent(float neck, float jaw, float turn, float raise = 0)
        {
            var s = Drift(a);
            Prop(a, s, seat * (1 - 0.35f * MathF.Min(1, neck)), -neck, -0.30f * neck + raise);
            s.Side[0] = turn; s.Side[1] = turn * 0.6f;
            s.Jaw = jaw;
            s.Hind = Tucked(a);
            if (!walks) s.Fins = (_, bone) => (0, bone == 0 ? 0.30f : 0);
            return Settled(a, body, s, hands: walks ? _ => default : null);
        }
    }

    /// <summary>Arf.</summary>
    private static Clip Bark(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        bool walks = Walks(r);
        int barks = r.NoseBag > 0.1f ? 3 : 6;
        return Sample(a, "Bark", r.NoseBag > 0.1f ? 4.2f : 3.2f, 0, t =>
        {
            var s = Drift(a);
            float up = Hold(t, 0, 1, 0.14f), beat = Wrap(t * barks), arf = Hold(t, 0.06f, 0.96f, 0.04f) * MathF.Pow(MathF.Sin(MathF.PI * MathF.Min(1, beat * 1.5f)), 2);
            Prop(a, s, Seat(a) + (walks ? 0.10f : 0.42f) * up, 0.12f * up + 0.06f * arf, 0.28f * up + 0.16f * arf);
            s.Jaw = 0.55f * arf;
            s.Side[0] = 0.16f * MathF.Sin(t * MathF.Tau * 2) * up;
            s.Hind = Tucked(a);
            if (!walks) s.Fins = (_, bone) => (0, bone == 0 ? 0.35f * (1 - up) : 0);
            return Settled(a, body, s, hands: walks ? _ => default : null);
        }, lively: true);
    }

    private static Clip SealAttack(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        bool walks = Walks(r), stabs = r.Attack == AttackKind.Tusks && r.TuskLength > 0.05f;
        float quick = Math.Clamp(MathF.Pow(SwimSize(a) / 2, 0.3f), 0.8f, 1.6f), duration = (stabs ? 1.7f : 1.35f) * quick, hit = stabs ? 0.52f : 0.44f, seat = Seat(a);
        float down = Reach(a, body, x => Struck(1, x, 0));
        float share = stabs ? 1 : 0.45f; // a bite goes ahead rather than down
        return Sample(a, "Attack", duration, 0, Soft(duration, t =>
        {
            float rear = Ease(t / 0.26f) * (1 - Ease((t - hit + 0.14f) / 0.13f)), strike = Ease((t - hit + 0.14f) / 0.14f) * (1 - Ease((t - hit - 0.14f) / 0.34f));
            return Struck(strike, down * share * strike, rear);
        }), loops: false, rate: 60) with { Contact = duration * hit };

        Pose Struck(float strike, float neck, float rear)
        {
            var s = Drift(a);
            Prop(a, s, seat + 0.42f * rear * (stabs ? 1.2f : 0.8f) - seat * 0.25f * strike, 0.25f * rear - neck, 0.25f * rear + (stabs ? -0.35f * neck : 0.55f * neck));
            s.At.Z = -0.06f * rear + 0.16f * strike;
            s.Jaw = stabs ? 0.30f * rear : 0.60f * MathF.Max(rear, 4 * strike * (1 - strike)) * (strike > 0.98f ? 0 : 1);
            s.Hind = Tucked(a);
            if (!walks) s.Fins = (_, bone) => (0, bone == 0 ? 0.30f * strike : 0);
            return Settled(a, body, s, hands: walks ? _ => new(0, 0, 0.05f * strike) : null);
        }
    }

    /// <summary>Its arms give way, it lies down, and rolls onto its side.</summary>
    private static Clip SealDeath(Anatomy a, AnimalMesh body)
    {
        bool walks = Walks(a.Recipe);
        return Sample(a, "Death", Math.Clamp(2.6f * MathF.Pow(SwimSize(a) / 2, 0.2f), 2.2f, 4), 0, t =>
        {
            var s = Drift(a);
            float sink = Ease(t / 0.42f), over = Ease((t - 0.34f) / 0.46f);
            Prop(a, s, Seat(a) * (1 - sink), -0.06f * sink, 0.25f * Hold(t, 0, 0.40f, 0.15f));
            s.Roll = 1.22f * over;
            Curl(a, s, -0.14f * over, -0.05f * over);
            s.Jaw = 0.28f * Ease((t - 0.2f) / 0.5f);
            var tucked = Tucked(a);
            s.Hind = (side, bone) => { var (up, back) = tucked(side, bone); return (up, back * (1 - sink)); };
            // From standing on them to lying along the body.
            s.Fins = (side, bone) => bone == 0 ? (-0.15f * over, 0.75f * sink) : (0, 0.05f * sink);
            var lying = Settled(a, body, s, flippers: true);
            if (!walks || sink >= 1) return lying;
            s.Fins = (_, _) => default;
            var standing = Settled(a, body, s, hands: _ => default);
            foreach (string end in new[] { "L", "R" })
                for (int i = 1; i <= Anatomy.FinBones; i++)
                {
                    int bone = a[$"Fin{i}{end}"];
                    lying.Rotations[bone] = Quaternion.Slerp(standing.Rotations[bone], lying.Rotations[bone], Ease(t / 0.30f));
                }
            lying.Translations[a["Hips"]].Y += 0.004f - LowestSkin(a, body, lying);
            return lying;
        }, loops: false);
    }
}
