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
        /// <summary>1 opens the wings out to the sides, at <see cref="Beat"/> above level.</summary>
        public float Spread, Beat;
        /// <summary>The open wing's outer half: raised above the inner one, and swept back.</summary>
        public float Tip, Sweep;
        /// <summary>Pitch of the trunk that open wings do not follow.</summary>
        public float Level;
        public float Jaw;
        public float TailLift, TailSwing;
    }

    private static IReadOnlyList<Clip> BuildBird(Anatomy a, AnimalMesh body)
    {
        var walk = new Gait { Beat = [0f, 0.5f], HindGround = 0.62f, Stride = 1.05f, Froude = 0.10f, Lift = 0.13f, Crouch = 0.03f, Bounce = 0.018f, BouncePhase = 0.31f };
        var run = new Gait { Beat = [0f, 0.5f], HindGround = 0.40f, Stride = 2.0f, Froude = 1.0f, Lift = 0.17f, Crouch = 0.09f, Bounce = 0.045f, BouncePhase = 0.45f, Aerial = true };
        return [BirdIdle(a), BirdMove(a, "Walk", walk), BirdMove(a, "Run", run), BirdEat(a), BirdLook(a), BirdAttack(a), BirdFlap(a), .. a.Recipe.Flies ? [BirdTakeOff(a), BirdFly(a), BirdGlide(a), BirdLand(a)] : Array.Empty<Clip>(), .. a.Recipe.Crows ? [BirdCrow(a)] : Array.Empty<Clip>(), BirdDie(a, body)];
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
        var body = new Body { Lift = Standing + breath * 0.004f, Sway = MathF.Sin(t * MathF.Tau) * 0.012f, Roll = -MathF.Sin(t * MathF.Tau) * 0.02f };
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
        int pecks = r.Hook > 0.6f ? 4 : 8; // birds of prey pull at their food instead of picking up grains
        return Sample(a, "Eat", 4.6f, 0, t =>
        {
            float glance = Hold(t, 0.47f, 0.76f, 0.08f);
            float up = MathF.Max(0.15f * MathF.Pow(MathF.Abs(MathF.Sin(t * MathF.PI * pecks)), 1.5f), glance * 0.62f);
            var stoop = body;
            stoop.Pitch *= 1 - 0.72f * glance;
            stoop.Lift *= 1 - 0.72f * glance;
            return Perch(a, stoop, new Bird
            {
                // Around the breast, not through it; a short neck under an upright body needs more room.
                Head = down * (1 - up) + Vector3.UnitZ * MathF.Sin(MathF.PI * up) * r.NeckLength * (0.35f + 0.9f * Math.Clamp((r.Posture - 26) / 12, 0, 1)),
                HeadPitch = bend * (1 - MathF.Min(1, up * 1.5f)),
                HeadYaw = MathF.Sin(t * MathF.Tau) * 0.10f + Hold(t, 0.52f, 0.62f, 0.03f) * 0.5f - Hold(t, 0.61f, 0.72f, 0.03f) * 0.5f,
                TailLift = 0.12f,
                TailSwing = MathF.Sin(t * MathF.Tau * 3) * 0.06f,
            }, new Foot[2]);
        });
    }

    /// <summary>Rears up on its toes and beats its wings a few times without leaving the ground, then folds them and shakes its tail.</summary>
    private static Clip BirdFlap(Anatomy a)
    {
        const int Beats = 5;
        const float Rise = 0.45f, Settle = 1.0f;
        float beat = 1 / Math.Clamp(2.9f * MathF.Pow(a.Recipe.Size, -0.25f), 2.5f, 4.2f), duration = Rise + Beats * beat + Settle; // big wings beat slower
        return Sample(a, "Flap", duration, 0, t =>
        {
            float now = t * duration, count = (now - Rise) / beat, after = (now - Rise - Beats * beat) / Settle;
            float up = Ease(now / Rise) * (1 - Ease(after / 0.45f)), spread = Ease((now - Rise * 0.45f) / (Rise * 0.55f)) * (1 - Ease(after / 0.35f));
            var (sin, stroke) = MathF.SinCos(MathF.Tau * Math.Clamp(count, 0, Beats));
            var flex = Wrist(MathF.Max(0, sin), MathF.Max(0, -sin));
            var body = new Body { Pitch = -0.30f * up, Lift = (0.05f * up - 0.02f * stroke * spread) * LegLength(a) - 0.10f * Bump(t, 0.05f, 0.05f) * LegLength(a) };
            return Perch(a, body, new Bird
            {
                Head = Carried(a, body) + new Vector3(0, 0.04f, 0.10f) * a.Recipe.NeckLength * up,
                HeadPitch = -0.06f * up,
                Spread = spread,
                Beat = Grounded(a, 0.30f, 0.66f, stroke), Tip = flex.Tip, Sweep = flex.Sweep,
                TailLift = 0.20f * up,
                TailSwing = Hold(after, 0.40f, 0.95f, 0.12f) * MathF.Sin(after * MathF.Tau * 4) * 0.25f,
            }, Tiptoe(up));
        }, lively: true);
    }

    /// <summary>One beat of the wings. The clip stays where the bird stands; the game carries it into the air.</summary>
    private static Clip BirdFly(Anatomy a) => Sample(a, "Fly", WingBeat(a.Recipe), FlightSpeed(a.Recipe), t => Flying(a, t));

    /// <summary>The angle of beating wings while the bird stands: long ones stop before they hit the ground.</summary>
    private static float Grounded(Anatomy a, float middle, float swing, float stroke)
    {
        var r = a.Recipe;
        float high = middle + swing, lowest = -MathF.Asin(Math.Clamp(a[a["WingL"]].Y * 0.62f / (r.WingLength * (1 + r.WingReach) * 1.05f), 0, 1));
        return high + (MathF.Max(middle - swing, lowest) - high) * (1 - stroke) / 2;
    }

    /// <summary>Seconds per beat; small birds beat faster, long wings slower.</summary>
    private static float WingBeat(AnimalRecipe r) => 1 / Math.Clamp(2.6f / MathF.Sqrt(r.Size) / (1 + 0.5f * r.WingReach), 2, 7);

    /// <summary>Starts with the wings up. Down slowly with the wing wide, up quickly with it drawn in.</summary>
    private static (float Stroke, float Falling, float Rising) Beating(float t)
    {
        t = Wrap(t);
        float turn = t < 0.56f ? t / 0.56f / 2 : 0.5f + (t - 0.56f) / 0.44f / 2;
        return (MathF.Cos(turn * MathF.Tau), MathF.Max(0, MathF.Sin(turn * MathF.Tau)), MathF.Max(0, -MathF.Sin(turn * MathF.Tau)));
    }

    private static Pose Flying(Anatomy a, float t)
    {
        var (stroke, falling, rising) = Beating(t);
        return Airborne(a, -0.05f * MathF.Cos((t - 0.12f) * MathF.Tau), 0.03f * MathF.Sin(t * MathF.Tau), 0, 1 - 0.22f * rising, 0.16f + 0.80f * stroke, 0.04f * stroke, Wrist(falling, rising));
    }

    /// <summary>The air bends the tips up on the way down; on the way up the hand hangs and folds back.</summary>
    private static (float Tip, float Sweep) Wrist(float falling, float rising) => (0.20f * falling - 0.60f * rising, 0.45f * rising);

    /// <summary>From standing to the first frame of flight: crouch with the wings up, jump on the first downstroke, then tuck the feet.</summary>
    private static Clip BirdTakeOff(Anatomy a)
    {
        const int Beats = 3;
        const float Leave = 0.40f; // of the first beat
        var r = a.Recipe;
        float leg = LegLength(a), beat = WingBeat(r), ready = 0.40f * MathF.Pow(r.Size / 0.3f, 0.2f), duration = ready + Beats * beat;
        return Sample(a, "TakeOff", duration, 0, t =>
        {
            float now = t * duration, beats = (now - ready) / beat;
            float crouch = Ease(now / (0.75f * ready)), push = Ease((now - 0.80f * ready) / (0.20f * ready + Leave * beat)), air = Ease((beats - Leave) / 1.9f);
            var (stroke, falling, rising) = Beating(MathF.Max(0, beats));
            var flex = Wrist(falling, rising);
            var body = new Body { Lift = Standing * (1 - crouch) + (-0.30f * crouch * (1 - push) + 0.10f * push) * leg, Pitch = 0.22f * crouch * (1 - push) - 0.38f * push };
            var ground = Perch(a, body, new Bird
            {
                Head = Carried(a, body) + new Vector3(0, -0.10f * crouch * (1 - push), 0.16f * crouch) * r.NeckLength - Vector3.UnitY * Standing * (1 - crouch),
                Spread = Ease((now - 0.25f * ready) / (0.75f * ready)),
                Beat = Grounded(a, 0.16f, 0.80f, stroke), Tip = flex.Tip, Sweep = flex.Sweep,
                TailLift = -0.15f * push,
            }, Tiptoe(1.6f * push));
            return Mix(a, ground, Flying(a, MathF.Max(0, beats)), air, Clearance(a, air));
        }, loops: false, rate: 60) with { Contact = ready + Leave * beat };
    }

    /// <summary>From the first frame of flight to standing: rears up and brakes with its wings, reaches for the ground, and folds up.</summary>
    private static Clip BirdLand(Anatomy a)
    {
        const int Beats = 3;
        var r = a.Recipe;
        float leg = LegLength(a), beat = WingBeat(r), settle = 0.75f * MathF.Pow(r.Size / 0.3f, 0.2f), touch = Beats * beat, duration = touch + settle;
        return Sample(a, "Land", duration, 0, t =>
        {
            float now = t * duration, beats = now / beat, flare = Ease(beats / 1.7f), after = MathF.Max(0, (now - touch) / settle);
            float rear = 1 - Ease(after / 0.45f), sink = MathF.Sin(MathF.PI * Math.Clamp(after / 0.6f, 0, 1));
            var (stroke, falling, rising) = Beating(MathF.Min(beats, Beats));
            var flex = Wrist(falling, rising);
            var body = new Body { Lift = Standing * Ease(after / 0.5f) + (0.08f * rear - 0.24f * sink) * leg, Pitch = -0.50f * rear + 0.10f * sink };
            var ground = Perch(a, body, new Bird
            {
                Head = Carried(a, body) * (1 - 0.35f * rear) + new Vector3(0, -0.04f * sink, 0.10f * sink) * r.NeckLength - Vector3.UnitY * Standing * Ease(after / 0.5f),
                Spread = 1 - Ease((after - 0.12f) / 0.50f),
                Beat = Grounded(a, 0.20f, 0.76f, stroke), Tip = flex.Tip, Sweep = flex.Sweep,
                TailLift = -0.25f * rear,
                TailSwing = Hold(after, 0.62f, 1, 0.10f) * MathF.Sin(after * MathF.Tau * 5) * 0.16f,
            }, Tiptoe(1.2f * (1 - Ease(after / 0.15f))));
            return Mix(a, Flying(a, MathF.Min(beats, Beats)), ground, flare, Clearance(a, 1 - flare));
        }, loops: false, rate: 60) with { Contact = touch };
    }

    /// <summary>How far a bird at rest hangs in its knees, as at the start of <see cref="BirdIdle"/>; its head stays up.</summary>
    private const float Standing = -0.008f;

    /// <summary>Feet that swing between standing and trailing pass below both, soon after leaving the ground; the body makes room for them.</summary>
    private static float Clearance(Anatomy a, float air) => MathF.Pow(MathF.Sin(MathF.PI * MathF.Sqrt(air)), 2) * a.Recipe.FootSize * 1.2f;

    private static Pose Mix(Anatomy a, Pose from, Pose to, float share, float lift)
    {
        var pose = new Pose(a.Bones.Count);
        for (int i = 0; i < a.Bones.Count; i++)
        {
            pose.Rotations[i] = Quaternion.Slerp(from.Rotations[i], to.Rotations[i], share);
            pose.Translations[i] = Vector3.Lerp(from.Translations[i], to.Translations[i], share);
        }
        pose.Translations[a["Hips"]].Y += lift;
        return pose;
    }

    /// <summary>Wings held out, rocking a little from side to side.</summary>
    private static Clip BirdGlide(Anatomy a) => Sample(a, "Glide", 4, FlightSpeed(a.Recipe) * 0.85f, t =>
    {
        float rock = MathF.Sin(t * MathF.Tau);
        return Airborne(a, 0.015f * MathF.Sin(t * MathF.Tau * 2), 0.02f * MathF.Sin(t * MathF.Tau + 1), rock * 0.07f, 1, 0.17f + 0.02f * MathF.Sin(t * MathF.Tau * 3), 0, (-0.12f + 0.03f * MathF.Sin(t * MathF.Tau * 2), 0.10f));
    });

    /// <summary>Metres per second. Bigger birds are faster, long wings carry a bird at lower speed.</summary>
    private static float FlightSpeed(AnimalRecipe r) => 18 * MathF.Pow(r.Size, 1 / 6f) * MathF.Min(r.WingLength, 1.1f) / (1 + 0.15f * r.WingReach);

    private static Pose Airborne(Anatomy a, float lift, float nod, float roll, float spread, float beat, float tail, (float Tip, float Sweep) wrist)
    {
        var r = a.Recipe;
        float level = r.Posture * MathF.PI / 180 * 0.9f;
        var body = new Body { Pitch = level + nod, Lift = lift, Roll = roll };
        int neck = a["Neck"], hips = a["Hips"], head = a["Head"];
        // Waterfowl stretch their necks out in front; the others carry the head higher.
        var (up, ahead) = MathF.SinCos(0.65f - 0.50f * r.Webbed);
        var joint = a[hips] + new Vector3(0, lift, 0) + Vector3.Transform(a[neck] - a[hips], Turn(body.Pitch, 0));
        var pose = Perch(a, body, new Bird
        {
            Head = joint + new Vector3(0, up, ahead) * Vector3.Distance(a[neck], a[head]) * 0.97f - a[head] - Vector3.UnitY * lift * 0.7f,
            HeadPitch = 0.02f,
            HeadRoll = -roll * 0.8f,
            Spread = spread,
            Beat = beat, Tip = wrist.Tip, Sweep = wrist.Sweep,
            Level = body.Pitch,
            TailLift = 0.05f + r.TailAngle * MathF.PI / 180 - body.Pitch + tail,
        }, new Foot[2]);
        // The belly is drawn up, thighs and all, and the rump runs out into the tail.
        if (a.Find("Keel") is >= 0 and var keel)
        {
            var (_, forwards, above) = a.Trunk;
            var tuck = above * r.ChestDepth * Tuck;
            pose.Translations[keel] += tuck;
            foreach (var leg in a.Legs) pose.Translations[leg.Upper] += tuck;
            pose.Translations[a["Tail1"]] -= forwards * r.BodyLength * 0.10f;
        }
        // Legs trail behind, toes last.
        foreach (var leg in a.Legs)
        {
            var parent = pose.Rotations[hips];
            foreach (var (bone, pitch) in (ReadOnlySpan<(int, float)>)[(leg.Upper, -0.35f), (leg.Lower, 0.75f), (leg.Shank, 1.72f), (leg.Foot, 2.80f)])
            {
                var world = Turn(pitch, 0);
                pose.Rotations[bone] = Quaternion.Conjugate(parent) * world;
                parent = world;
            }
        }
        return pose;
    }

    /// <summary>Two beats of the wings, then cock-a-doodle-doo with the neck stretched and the beak open.</summary>
    private static Clip BirdCrow(Anatomy a) => Sample(a, "Crow", 4, 0, t =>
    {
        float neck = a.Recipe.NeckLength, leg = LegLength(a);
        float flourish = Hold(t, 0.04f, 0.29f, 0.065f), stand = Hold(t, 0.06f, 0.86f, 0.10f), stretch = Hold(t, 0.27f, 0.82f, 0.07f);
        float cock = Hold(t, 0.34f, 0.39f, 0.02f), doodle = Hold(t, 0.41f, 0.45f, 0.02f) * 0.7f + Hold(t, 0.47f, 0.53f, 0.02f) * 0.85f, doo = Hold(t, 0.55f, 0.77f, 0.03f);
        float call = MathF.Max(cock, MathF.Max(doodle, doo));
        var body = new Body { Pitch = -0.26f * stand + 0.10f * doo, Lift = 0.03f * stand * leg };
        return Perch(a, body, new Bird
        {
            Head = Carried(a, body) + new Vector3(0, 0.16f * stretch + 0.06f * call, 0.06f * stretch + 0.10f * call + 0.24f * doo) * neck,
            HeadPitch = -0.12f * stretch - 0.62f * call + MathF.Sin(t * MathF.Tau * 36) * 0.03f * doo,
            Jaw = call,
            Spread = flourish,
            Beat = 0.30f + 0.62f * MathF.Cos(MathF.Tau * (t - 0.09f) / 0.075f),
            Wings = 0.12f * stretch,
            TailLift = 0.10f * stand - 0.12f * doo,
            TailSwing = Hold(t, 0.86f, 0.98f, 0.03f) * MathF.Sin(t * MathF.Tau * 16) * 0.2f,
        }, Tiptoe(0.6f * stand));
    }, lively: true);

    /// <summary>Where the trunk takes the head if the neck stays as it is.</summary>
    private static Vector3 Carried(Anatomy a, in Body body)
    {
        var arm = a[a["Head"]] - a[a["Hips"]];
        return new Vector3(body.Sway, body.Lift, body.Ahead) + Vector3.Transform(arm, Turn(body.Pitch, body.Yaw)) - arm;
    }

    private static Foot[] Tiptoe(float up) => [new(default, 0.30f * up, 0), new(default, 0.30f * up, 0)];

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

        // A tail that points at the ground is held just above it.
        int tail = a["Tail1"];
        float room = pose.Translations[hips].Y + Vector3.Transform(a[tail] - a[hips], trunk).Y - 0.04f;
        var along = Vector3.Transform(a.TailDirection, trunk);
        float low = MathF.Atan2(-along.Y, -along.Z) - MathF.Asin(Math.Clamp(room / MathF.Max(a.Recipe.TailLength, 0.01f), 0, 1));
        pose.Rotations[tail] = Turn(MathF.Max(bird.TailLift, low), bird.TailSwing);
        foreach (int sign in (ReadOnlySpan<int>)[1, -1])
        {
            var turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -0.75f * sign * bird.Wings) * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, 1.1f * sign * bird.Wings);
            if (bird.Spread > 0) turn = Quaternion.Slerp(turn, Turn(-bird.Level, 0) * Open(a, bird.Beat, sign), bird.Spread);
            int wing = a[sign > 0 ? "WingL" : "WingR"];
            pose.Rotations[wing] = turn;
            if (a.Find(sign > 0 ? "QuillsL" : "QuillsR") is >= 0 and var quills && bird.Spread > 0)
            {
                // Backwards out of the open wing and a little past its tip, but less at the tip, where the wing is narrow.
                var (_, ahead, above) = a.Trunk;
                pose.Rotations[quills] = Turn(-0.23f * bird.Spread, 0);
                var slide = (above * a.Recipe.WingDepth * 0.58f - ahead * a.Recipe.WingLength * 0.09f) * bird.Spread;
                pose.Translations[quills] += slide;
                // The hand moves outwards and stretches the inner half. Its quills go where the inner ones would take them.
                int hand = a[sign > 0 ? "HandL" : "HandR"], outer = a[sign > 0 ? "HandQuillsL" : "HandQuillsR"];
                var arm = a[hand] - a[wing];
                pose.Translations[hand] -= ahead * a.Recipe.WingLength * a.Recipe.WingReach * bird.Spread;
                pose.Rotations[hand] = Quaternion.Slerp(Quaternion.Identity, Quaternion.CreateFromAxisAngle(above, -sign * (bird.Tip + Uncurl)) * Turn(bird.Sweep, 0), bird.Spread);
                pose.Rotations[outer] = pose.Rotations[quills];
                pose.Translations[outer] += slide + Vector3.Transform(arm, pose.Rotations[quills]) - arm;
            }
        }
        if (a.Find("Jaw") is >= 0 and var jaw) pose.Rotations[jaw] = Turn(0.80f * bird.Jaw, 0);
        return pose;
    }

    /// <summary>How much shallower a flying bird's body is, as a share of its depth.</summary>
    private const float Tuck = 0.34f;

    /// <summary>A folded wing curves inwards around the body; this straightens the open one.</summary>
    private const float Uncurl = 0.26f;

    /// <summary>Turns the folded wing, which points back along the flank, straight out: its outside becomes the top, its lower edge the front.</summary>
    private static Quaternion Open(Anatomy a, float beat, int sign)
    {
        var (_, ahead, above) = a.Trunk;
        var (sin, cos) = MathF.SinCos(beat);
        var along = Vector3.Normalize(new Vector3(cos, sin, 0) - ahead * 0.18f);
        // The front edge leads: down in the downstroke, up in the upstroke.
        var top = Geo.SafeNormalize(new Vector3(-sin, cos, 0) + ahead * 0.12f - along * Vector3.Dot(new Vector3(-sin, cos, 0) + ahead * 0.12f, along), Vector3.UnitY);
        var edge = Vector3.Cross(-along, top);
        // Rows of a matrix are where the axes go: first from the folded wing's axes to the world's, then to the open wing's.
        var folded = new Matrix4x4(1, 0, 0, 0, 0, above.Y, above.Z, 0, 0, ahead.Y, ahead.Z, 0, 0, 0, 0, 1);
        var open = new Matrix4x4(top.X, top.Y, top.Z, 0, edge.X, edge.Y, edge.Z, 0, -along.X, -along.Y, -along.Z, 0, 0, 0, 0, 1);
        var q = Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(Matrix4x4.Transpose(folded) * open));
        return sign > 0 ? q : new Quaternion(q.X, -q.Y, -q.Z, q.W);
    }
}
