using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How bats move: on wrists and feet over the ground, through the air, and hanging by their toes.</summary>
public static partial class Motion
{
    /// <summary>What a bat's trunk and head do. Angles in radians, lengths in units.</summary>
    private struct BatBody
    {
        public float Lift, Ahead, Pitch, Yaw, Roll;
        /// <summary>Bends the back; positive hunches it.</summary>
        public float Hunch;
        /// <summary>Lowers the neck and the head.</summary>
        public float Neck, Nod;
        public float Look, Tilt, Ear;
        /// <summary>Swings the ears apart, one each way.</summary>
        public float Listen;
        public float Tail;
    }

    /// <summary>Standing: the chest is propped up on the wrists.</summary>
    private static BatBody Perched(Anatomy a) => new() { Lift = 0.10f, Pitch = -0.20f, Neck = 0.10f, Nod = 0.06f };

    private static IReadOnlyList<Clip> BuildBat(Anatomy a, AnimalMesh body)
    {
        var clips = new List<Clip> { BatIdle(a), BatCrawl(a), BatBound(a), BatEat(a), BatLook(a), BatAttack(a), Roost(a), BatFlap(a) };
        if (a.Recipe.Flies) clips.AddRange([BatTakeOff(a), BatFly(a), BatGlide(a), BatLand(a)]);
        var death = new Death(a, body);
        var dying = death.Build(buckle =>
        {
            var stand = Perched(a);
            return OnWrists(a, stand with { Lift = stand.Lift - 0.12f * buckle, Pitch = stand.Pitch + 0.12f * buckle, Nod = stand.Nod + 0.3f * buckle }, Still, Still);
        });
        clips.Add(BatClip(a, "Death", death.Duration, 0, dying, loops: false));
        return clips;
    }

    // ---------------------------------------------------------------- on the ground

    private static Clip BatIdle(Anatomy a) => BatClip(a, "Idle", 4.6f, 0, t =>
    {
        float breath = MathF.Sin(t * MathF.Tau * 5), look = Hold(t, 0.20f, 0.45f, 0.05f) * 0.40f - Hold(t, 0.60f, 0.82f, 0.05f) * 0.32f, twitch = Bump(t, 0.33f, 0.03f) - Bump(t, 0.70f, 0.03f) + 0.7f * Bump(t, 0.90f, 0.03f);
        var body = Perched(a);
        body.Lift += 0.006f * breath; body.Hunch = 0.012f * breath;
        body.Look = look; body.Tilt = look * 0.3f; body.Listen = 0.30f * twitch;
        return OnWrists(a, body, Still, Still);
    });

    private static Clip BatLook(Anatomy a) => BatClip(a, "Look", 3.6f, 0, t =>
    {
        // Rises on its wrists and turns its ears to wherever it looks.
        float up = Hold(t, 0.03f, 0.94f, 0.10f), side = Hold(t, 0.14f, 0.40f, 0.06f) - Hold(t, 0.46f, 0.74f, 0.06f);
        var body = Perched(a);
        body.Lift += 0.10f * up; body.Pitch -= 0.16f * up; body.Look = 0.75f * side; body.Tilt = 0.10f * side; body.Neck -= 0.08f * up;
        body.Listen = 0.22f * MathF.Sin(t * MathF.Tau * 6) * up; body.Ear = -0.12f * up;
        return OnWrists(a, body, Still, Still);
    }, lively: true);

    /// <summary>Slow steps, a wrist and the opposite foot together, with the elbows high above the back.</summary>
    private static Clip BatCrawl(Anatomy a)
    {
        const float Ground = 0.64f;
        var r = a.Recipe;
        float travel = 0.52f * MathF.Min(r.LegLength, a.Arms!.Upper) * r.StrideLength, stride = travel / Ground;
        float speed = MathF.Sqrt(0.045f * Gravity * r.Size), duration = stride * r.Size / speed;
        return BatClip(a, "Walk", duration, speed, t =>
        {
            var body = Perched(a);
            body.Lift += -0.05f + 0.03f * MathF.Cos(t * MathF.Tau * 2); body.Yaw = 0.07f * MathF.Sin(t * MathF.Tau); body.Roll = 0.06f * MathF.Sin(t * MathF.Tau + 0.6f);
            body.Look = -body.Yaw; body.Nod += 0.04f * MathF.Sin(t * MathF.Tau * 2);
            Foot[] hands = [Step(t), Step(t + 0.5f)], feet = [Step(t + 0.5f), Step(t)];
            return OnWrists(a, body, hands, feet);
        });

        Foot Step(float t)
        {
            t = Wrap(t);
            if (t < Ground) return new(new(0, 0, travel * (0.5f - t / Ground)), 0, 0);
            float s = (t - Ground) / (1 - Ground), up = MathF.Sin(MathF.PI * s);
            return new(new(0, 0.22f * up * r.StepHeight, Hermite(-travel / 2, -travel / Ground * (1 - Ground), travel / 2, -travel / Ground * (1 - Ground), s)), 0, 0.7f * up * up);
        }
    }

    /// <summary>A vampire's gallop: both wings push off together and reach ahead while the feet catch up below.</summary>
    private static Clip BatBound(Anatomy a)
    {
        const float Hands = 0.36f, Feet = 0.30f, Late = 0.60f;
        var r = a.Recipe;
        float travel = 0.72f * MathF.Min(r.LegLength, a.Arms!.Upper) * r.StrideLength, stride = travel / Hands;
        float speed = MathF.Sqrt(0.95f * Gravity * r.Size) * MathF.Sqrt(r.StrideLength), duration = stride * r.Size / speed;
        return BatClip(a, "Run", duration, speed, t =>
        {
            float leap = MathF.Sin((t - 0.18f) * MathF.Tau); // highest just after the hands leave
            var body = Perched(a);
            body.Lift += 0.16f + 0.17f * leap * r.StepHeight;
            body.Pitch += 0.06f - 0.17f * MathF.Sin((t - 0.02f) * MathF.Tau);
            body.Hunch = 0.16f * MathF.Cos((t - 0.55f) * MathF.Tau);
            body.Nod = 0.06f + 0.10f * MathF.Sin((t - 0.05f) * MathF.Tau); body.Ear = 0.25f;
            var hand = Step(t, Hands, 0.42f);
            var foot = Step(Wrap(t - Late), Feet, 0.32f);
            return OnWrists(a, body, [hand, hand], [foot, foot]);
        }, rate: 60);

        Foot Step(float t, float ground, float high)
        {
            float reach = stride * ground; // moves with the ground while it is down
            if (t < ground) return new(new(0, 0, reach * (0.5f - t / ground)), 0, 0);
            float s = (t - ground) / (1 - ground), up = MathF.Sin(MathF.PI * s), slope = -stride * (1 - ground);
            return new(new(0, high * up * r.StepHeight, Hermite(-reach / 2, slope * 0.6f, reach / 2, slope * 0.6f, s)), 0, 0.9f * up * up);
        }
    }

    private static Clip BatEat(Anatomy a)
    {
        // How far it has to bow for its nose to reach the ground.
        float low = 0, high = 1.6f;
        for (int i = 0; i < 20; i++)
        {
            float middle = (low + high) / 2;
            var pose = OnWrists(a, Bow(middle), Still, Still);
            if (Vector3.Transform(a.Nose - a[a["Head"]], World(a, pose)[a["Head"]]).Y > 0.05f + a.Recipe.Fangs * 0.35f) low = middle; else high = middle;
        }
        float down = low;
        return BatClip(a, "Eat", 4.0f, 0, t =>
        {
            // Laps quickly, and looks up once in the middle to make sure nobody is coming.
            float up = Hold(t, 0.62f, 0.84f, 0.09f), lap = MathF.Sin(t * MathF.Tau * 12) * (1 - up);
            var body = Bow(down * (1 - 0.75f * up) - 0.018f - 0.018f * lap);
            body.Listen = 0.25f * (Bump(t, 0.30f, 0.03f) - Bump(t, 0.75f, 0.03f)); body.Look = 0.25f * MathF.Sin((t - 0.62f) / 0.22f * MathF.PI) * up;
            return OnWrists(a, body, Still, Still);
        }, lively: true);

        BatBody Bow(float s)
        {
            var body = Perched(a);
            body.Lift -= 0.14f * s; body.Pitch += 0.26f * s; body.Neck += 0.32f * s; body.Nod += 0.22f * s;
            return body;
        }
    }

    /// <summary>Rears up with its wings flung half open, throws itself ahead and bites.</summary>
    private static Clip BatAttack(Anatomy a)
    {
        const float Hit = 0.46f;
        float duration = 1.25f * Math.Clamp(MathF.Pow(a.Recipe.Size, 0.25f), 0.65f, 1.4f);
        return BatClip(a, "Attack", duration, 0, Soft(duration, t =>
        {
            float rear = Hold(t, 0.02f, 0.46f, 0.20f), lunge = Ease((t - 0.36f) / 0.10f) * (1 - Ease((t - 0.62f) / 0.30f)), shake = MathF.Sin((t - Hit) * MathF.Tau * 9) * Hold(t, Hit, 0.66f, 0.05f);
            var body = Perched(a);
            body.Lift += 0.22f * rear + 0.05f * lunge; body.Ahead = -0.18f * rear + 0.55f * lunge; body.Pitch += -0.34f * rear + 0.20f * lunge;
            body.Neck += -0.18f * rear + 0.10f * lunge; body.Nod += -0.10f * rear - 0.16f * lunge; body.Look = 0.16f * shake; body.Ear = 0.45f * MathF.Max(rear, lunge);
            float go = Math.Clamp((t - 0.34f) / 0.12f, 0, 1), home = Math.Clamp((t - 0.68f) / 0.24f, 0, 1);
            var hand = new Foot(new(0, 0.16f * MathF.Sin(MathF.PI * home), 0.45f * (Ease(go) - Ease(home))), 0, 0);
            var ground = OnWrists(a, body, [hand, hand], Still);
            float flung = 0.62f * Hold(t, 0.06f, 0.46f, 0.15f);
            if (flung > 0)
            {
                var wings = BatWing.InTheAir(0.80f, 0.75f, 0.15f);
                var open = OnWrists(a, body, [hand, hand], Still);
                BatWing.Apply(a, open, wings, 1);
                BatWing.Apply(a, open, wings, -1);
                ground = Unfold(a, ground, open, flung, 0);
            }
            return ground;
        }), loops: false, rate: 60) with { Contact = duration * Hit };
    }

    // ---------------------------------------------------------------- hanging

    /// <summary>Hangs by its toes, wrapped in its wings. The origin is where the toes hold on, and the bat is below it.</summary>
    private static Clip Roost(Anatomy a)
    {
        var r = a.Recipe;
        return BatClip(a, "Roost", 6, 0, t =>
        {
            // A long sleep, a look around, and a shrug that settles the cape.
            float awake = Hold(t, 0.30f, 0.66f, 0.06f), shrug = Hold(t, 0.72f, 0.90f, 0.07f), breath = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * 4), sway = MathF.Sin(t * MathF.Tau);
            float look = Hold(t, 0.36f, 0.46f, 0.04f) - Hold(t, 0.50f, 0.62f, 0.04f);
            var body = new BatBody
            {
                Hunch = 0.05f + 0.02f * breath, Neck = 0.42f - 0.10f * awake, Nod = 0.75f - 0.05f * awake, Look = 0.55f * look, Listen = 0.30f * (Bump(t, 0.40f, 0.03f) - Bump(t, 0.56f, 0.03f) + 0.6f * Bump(t, 0.12f, 0.02f)), Ear = 0.15f * (1 - awake),
            };
            var pose = Trunk(a, body, out var world);
            int hips = a["Hips"];
            // Head down, its belly to the front.
            pose.Rotations[hips] = About(Vector3.UnitZ, 0.02f * sway) * About(Vector3.UnitX, 0.035f * MathF.Sin(t * MathF.Tau * 2)) * About(Vector3.UnitY, MathF.PI) * About(Vector3.UnitX, MathF.PI / 2);
            world.Update();
            foreach (var leg in a.Legs)
            {
                float side = leg.Left ? 1 : -1;
                Trail(a, world, leg, new(side * 0.16f, -0.10f, -1), new(side * -0.06f, 0.16f, -1), new(side * 0.05f, 0.75f, -1));
            }
            var cape = a.Arms!.Cape(r, 0.10f * breath + 0.55f * shrug);
            BatWing.Apply(a, pose, cape, 1);
            BatWing.Apply(a, pose, cape, -1);
            var toes = (world.Point(a.Legs[0].Foot, a.Legs[0].Toe) + world.Point(a.Legs[1].Foot, a.Legs[1].Toe)) / 2;
            pose.Translations[hips] += new Vector3(0, 0.53f * r.FootSize, 0) - toes; // the hooks reach over the edge, the toes' ends are above it
            return pose;
        }, lively: true);
    }

    // ---------------------------------------------------------------- in the air

    /// <summary>Small bats flutter, big ones row.</summary>
    private static float BatBeat(AnimalRecipe r) => 1 / Math.Clamp(3.3f * MathF.Pow(r.Size * Anatomy.BatSpan(r) / 1.2f, -0.75f), 2.4f, 13);
    private static float BatSpeed(AnimalRecipe r) => 8.5f * MathF.Pow(r.Size * Anatomy.BatSpan(r), 0.35f);

    /// <summary>One wing beat. On the way up the wing is half folded and led by the wrist.</summary>
    private static Quaternion[] Rowing(float t, float middle, float swing, float open = 1)
    {
        var (stroke, falling, rising) = Beating(t);
        return BatWing.InTheAir(open * (1 - 0.42f * rising), middle + swing * stroke, 0.24f * falling - 0.42f * rising);
    }

    private static Pose Airborne(Anatomy a, Quaternion[] wings, float lift, float ahead, float pitch, float roll, float paddle)
    {
        // An upright head is held level with the body.
        float neck = Math.Clamp((a.Recipe.NeckAngle - 8) * MathF.PI / 180 * 0.5f, -0.2f, 0.4f);
        var pose = Trunk(a, new BatBody { Lift = lift, Ahead = ahead, Pitch = pitch, Roll = roll, Neck = neck, Nod = -neck * 1.6f - pitch * 0.5f, Ear = 0.10f, Tail = -0.18f }, out var world);
        world.Update();
        foreach (var leg in a.Legs)
        {
            float side = leg.Left ? 1 : -1;
            Trail(a, world, leg, new(side * 0.42f, -0.06f + paddle, -1), new(side * 0.30f, -0.10f + paddle, -1), new(side * 0.15f, -0.15f + paddle * 0.5f, -1));
        }
        BatWing.Apply(a, pose, wings, 1);
        BatWing.Apply(a, pose, wings, -1);
        return pose;
    }

    private static Pose BatAloft(Anatomy a, float t) => Airborne(a, Rowing(t, 0.16f, 0.78f), -0.16f * MathF.Cos((t - 0.12f) * MathF.Tau), 0, -0.10f + 0.06f * MathF.Sin(t * MathF.Tau), 0, 0.10f * MathF.Sin((t - 0.2f) * MathF.Tau));
    private static Clip BatFly(Anatomy a) => BatClip(a, "Fly", BatBeat(a.Recipe), BatSpeed(a.Recipe), t => BatAloft(a, t), rate: 60);

    private static Clip BatGlide(Anatomy a) => BatClip(a, "Glide", 3.2f, BatSpeed(a.Recipe) * 0.85f, t =>
    {
        float slow = MathF.Sin(t * MathF.Tau), quick = MathF.Sin(t * MathF.Tau * 4);
        return Airborne(a, BatWing.InTheAir(1, 0.10f + 0.03f * quick, 0.16f + 0.05f * quick), 0.03f * slow, 0, -0.03f + 0.02f * slow, 0.09f * slow, 0.03f * quick);
    });

    /// <summary>Rises on its feet and beats its wings, which are too long to be swung below the shoulders.</summary>
    private static Clip BatFlap(Anatomy a)
    {
        const int Beats = 5;
        float beat = MathF.Max(0.22f, BatBeat(a.Recipe) * 1.25f), rise = 0.50f, settle = 0.65f, duration = rise + Beats * beat + settle;
        return BatClip(a, "Flap", duration, 0, t =>
        {
            float now = t * duration, beats = Math.Clamp((now - rise) / beat, 0, Beats), open = Ease(now / rise) * (1 - Ease((now - rise - Beats * beat) / (settle * 0.92f)));
            var (stroke, _, _) = Beating(beats);
            return Unfold(a, OnWrists(a, Perched(a), Still, Still), Risen(a, beats, 0.04f * -stroke), open, 0);
        }, lively: true, rate: 60);
    }

    /// <summary>On its feet with the chest up and the wings beating above the ground.</summary>
    private static Pose Risen(Anatomy a, float beats, float bob)
    {
        var body = Perched(a);
        body.Lift += 0.22f + bob; body.Pitch -= 0.42f; body.Neck += 0.20f; body.Nod += 0.12f; body.Ear = 0.2f;
        var pose = OnWrists(a, body, Still, Still);
        var wings = Rowing(beats, 0.62f, 0.50f);
        BatWing.Apply(a, pose, wings, 1);
        BatWing.Apply(a, pose, wings, -1);
        return pose;
    }

    /// <summary>Crouches, throws itself up with its arms, and catches the air on the first downstroke.</summary>
    private static Clip BatTakeOff(Anatomy a)
    {
        const int Beats = 4;
        const float Leave = 0.30f; // of the first beat
        float beat = BatBeat(a.Recipe), ready = 0.55f * MathF.Pow(a.Recipe.Size * Anatomy.BatSpan(a.Recipe), 0.2f), duration = ready + Beats * beat;
        return BatClip(a, "TakeOff", duration, 0, t =>
        {
            float now = t * duration, beats = MathF.Max(0, (now - ready) / beat);
            float crouch = Ease(now / (0.45f * ready)), spread = Ease((now - 0.25f * ready) / (0.75f * ready)), air = Ease((beats - Leave) / 1.3f);
            var body = Perched(a);
            body.Lift -= 0.14f * crouch; body.Pitch += 0.08f * crouch; body.Nod -= 0.12f * crouch;
            var ground = Unfold(a, OnWrists(a, body, Still, Still), Risen(a, beats, 0), spread, 0);
            return Unfold(a, ground, BatAloft(a, beats), air, 1.1f * MathF.Sin(MathF.PI * Ease((beats - Leave) / (Beats - Leave))));
        }, loops: false, rate: 90) with { Contact = ready + Leave * beat };
    }

    /// <summary>Brakes with its chest up, comes down on its feet and folds its wings into legs again.</summary>
    private static Clip BatLand(Anatomy a)
    {
        const int Beats = 4;
        float beat = BatBeat(a.Recipe), touch = Beats * beat, settle = 0.75f * MathF.Pow(a.Recipe.Size * Anatomy.BatSpan(a.Recipe), 0.15f), duration = touch + settle;
        return BatClip(a, "Land", duration, 0, t =>
        {
            float now = t * duration, beats = MathF.Min(now / beat, Beats), flare = Ease(beats / 3.2f), after = MathF.Max(0, (now - touch) / settle);
            float down = Ease(after / 0.62f), sink = MathF.Sin(MathF.PI * Math.Clamp((after - 0.35f) / 0.6f, 0, 1));
            var body = Perched(a);
            body.Lift -= 0.10f * sink; body.Nod += 0.08f * sink;
            var ground = Unfold(a, Risen(a, beats, 0), OnWrists(a, body, Still, Still), down, 0);
            return Unfold(a, BatAloft(a, beats), ground, flare, 1.1f * MathF.Sin(MathF.PI * Ease(now / touch)));
        }, loops: false, rate: 90) with { Contact = touch };
    }

    // ---------------------------------------------------------------- posing

    /// <summary>Where the bones of a pose are, kept up to date while limbs are fitted to it.</summary>
    private sealed class Placement(Anatomy a, Pose pose)
    {
        private readonly Quaternion[] _turn = new Quaternion[a.Bones.Count];
        private readonly Vector3[] _at = new Vector3[a.Bones.Count];

        public Quaternion Turn(int bone) => _turn[bone];
        public Vector3 At(int bone) => _at[bone];
        /// <summary>Where a point of the resting animal goes with a bone.</summary>
        public Vector3 Point(int bone, Vector3 rest) => _at[bone] + Vector3.Transform(rest - a[bone], _turn[bone]);

        public void Update() { for (int i = 0; i < _at.Length; i++) Update(i); }
        private void Update(int i)
        {
            int parent = a.Bones[i].Parent;
            _turn[i] = parent < 0 ? pose.Rotations[i] : _turn[parent] * pose.Rotations[i];
            _at[i] = parent < 0 ? pose.Translations[i] : _at[parent] + Vector3.Transform(pose.Translations[i], _turn[parent]);
        }

        /// <summary>Turns a bone in space. Its parent has to be in place; <paramref name="next"/> is put in place too.</summary>
        public void Set(int bone, Quaternion turn, int next = -1)
        {
            pose.Rotations[bone] = Quaternion.Normalize(Quaternion.Conjugate(_turn[a.Bones[bone].Parent]) * turn);
            Update(bone);
            if (next >= 0) Update(next);
        }
    }

    private static Pose Trunk(Anatomy a, in BatBody body, out Placement world)
    {
        int n = a.Bones.Count;
        var pose = new Pose(n);
        for (int i = 1; i < n; i++) pose.Translations[i] = a[i] - a[a.Bones[i].Parent];
        var turn = pose.Rotations;
        pose.Translations[a["Hips"]] += new Vector3(0, body.Lift, body.Ahead);
        turn[a["Hips"]] = Turn(body.Pitch, body.Yaw) * About(Vector3.UnitZ, body.Roll);
        turn[a["Spine"]] = turn[a["Chest"]] = Turn(body.Hunch / 2, -body.Yaw * 0.3f);
        // The head stays level whatever the trunk does.
        turn[a["Neck"]] = Turn(body.Neck * 0.55f - body.Pitch * 0.5f, body.Look * 0.30f);
        turn[a["Neck2"]] = Turn(body.Neck * 0.45f - body.Pitch * 0.3f, body.Look * 0.30f);
        turn[a["Head"]] = Turn(body.Nod - body.Pitch * 0.2f - body.Hunch * 0.5f, body.Look * 0.40f) * About(a.HeadForward, body.Tilt);
        turn[a["EarL"]] = Turn(-body.Ear, body.Listen);
        turn[a["EarR"]] = Turn(-body.Ear, body.Listen * 0.7f);
        turn[a["Tail1"]] = Turn(body.Tail, 0);
        world = new Placement(a, pose);
        return pose;
    }

    /// <summary>A clip in which the skin of the wings hangs between arm, body and fingers, wherever those are.</summary>
    private static Clip BatClip(Anatomy a, string name, float duration, float speed, Func<float, Pose> pose, bool loops = true, bool lively = false, float rate = FramesPerSecond)
    {
        // In flight the origin is not on the ground, and when roosting it is above.
        bool grounded = name is not ("Fly" or "Glide" or "TakeOff" or "Land" or "Roost");
        return Sample(a, name, duration, speed, t =>
        {
            var p = pose(t);
            Drape(a, p, grounded ? 0.03f : float.MinValue);
            return p;
        }, loops, lively, rate);
    }

    /// <summary>
    /// Between two poses, like <see cref="Mix"/>. A folding finger turns by almost half a circle, where the shortest way
    /// round can change from one frame to the next, so its turn in the plane of the wing is mixed as an angle.
    /// </summary>
    private static Pose Unfold(Anatomy a, Pose from, Pose to, float share, float lift)
    {
        var pose = Mix(a, from, to, share, lift);
        for (int side = 1; side >= -1; side -= 2)
            for (int i = 3; i < BatWing.Names.Length; i++)
            {
                int bone = a[BatWing.Names[i] + (side > 0 ? "L" : "R")];
                // The inner half folds back, the outer half folds the other way.
                float middle = (i % 2 == 1 ? 1 : -1) * side * MathF.PI / 2;
                var (one, tilt) = Split(from.Rotations[bone], middle);
                var (two, other) = Split(to.Rotations[bone], middle);
                pose.Rotations[bone] = Quaternion.Normalize(Quaternion.Slerp(tilt, other, share) * About(Vector3.UnitY, one + (two - one) * share));
            }
        return pose;

        // The turn about the wing's normal, within half a circle of the middle, and what is left.
        static (float Angle, Quaternion Tilt) Split(Quaternion q, float middle)
        {
            float angle = middle + MathF.IEEERemainder(2 * MathF.Atan2(q.Y, q.W) - middle, MathF.Tau);
            return (angle, Quaternion.Normalize(q * About(Vector3.UnitY, -angle)));
        }
    }

    private static void Drape(Anatomy a, Pose pose, float ground)
    {
        var world = new Placement(a, pose);
        world.Update();
        var arms = a.Arms!;
        int chest = a["Chest"];
        foreach (var leg in a.Legs)
        {
            string side = leg.Left ? "L" : "R";
            float mirror = leg.Left ? 1 : -1;
            Vector3 At(string bone) => world.At(a[bone + side]);
            var tip = world.Point(a["Digit5Tip" + side], arms.End[8] with { X = arms.End[8].X * mirror });
            var hip = world.Point(a["Hips"], a.WingHip with { X = a.WingHip.X * mirror });
            for (int i = 0; i < BatWing.Skin.Length; i++)
            {
                var p = BatWing.Stretched(0.5f, BatWing.SkinAt[i], At("Wing"), At("Forearm"), At("Thumb"), hip, world.At(leg.Shank), At("Digit5Tip"), tip);
                p.Y = MathF.Max(p.Y, ground);
                pose.Translations[a[BatWing.Skin[i] + side]] = Vector3.Transform(p - world.At(chest), Quaternion.Conjugate(world.Turn(chest)));
            }
        }
    }

    /// <summary>Stands on the wrists of its folded wings and on its feet; offsets move those from where they stand.</summary>
    private static Pose OnWrists(Anatomy a, in BatBody body, Foot[] hands, Foot[] feet)
    {
        const float Wrist = 0.235f; // its height
        var r = a.Recipe;
        var arms = a.Arms!;
        var pose = Trunk(a, body, out var world);
        world.Update();
        int chest = a["Chest"];
        var trunk = world.Turn(chest);
        for (int k = 0; k < 2; k++)
        {
            float side = k == 0 ? 1 : -1;
            // A little ahead of the shoulders and well out to the sides.
            var wrist = new Vector3((arms.At[0].X + 0.34f * r.Wings) * side, Wrist, arms.At[0].Z + 0.42f * r.Wings) + hands[k].Offset;
            var shoulder = world.At(a[side > 0 ? "WingL" : "WingR"]);
            var back = Quaternion.Conjugate(trunk);
            Vector3 reach = Vector3.Transform(wrist - shoulder, back), pole = Vector3.Transform(new Vector3(side * 0.45f, 1, -0.75f), back);
            reach.X *= side; pole.X *= side;
            var turned = arms.OnTheGround(reach, pole);
            // The thumb reaches down to the ground, ahead and a little inwards.
            float steep = Math.Clamp((Wrist - 0.07f) / Vector3.Distance(arms.At[2], arms.End[2]), 0, 0.9f);
            Vector3 thumb = Vector3.Transform(new Vector3(side * -0.35f, -steep / MathF.Sqrt(1 - steep * steep), 0.94f), back), above = Vector3.Transform(Vector3.UnitY, back);
            thumb.X *= side; above.X *= side;
            arms.PointThumb(turned, thumb, above);
            BatWing.Apply(a, pose, turned, (int)side);
        }
        for (int k = 0; k < 2; k++)
        {
            var leg = a.Legs[k];
            float side = leg.Left ? 1 : -1;
            Vector3 hip = a[leg.Upper], knee = a[leg.Lower], ankle = a[leg.Shank];
            // Closer to the body than in flight.
            var target = ankle + new Vector3(side * 0.08f, 0, 0.36f * r.LegLength) + feet[k].Offset;
            var start = world.At(leg.Upper);
            var pole = new Vector3(side * 0.75f, 0.9f, 0.1f);
            var middle = Anatomy.Elbow(start, target, Vector3.Distance(hip, knee), Vector3.Distance(knee, ankle), pole);
            Vector3 hinge = Vector3.Cross(target - start, pole), resting = Vector3.Cross(ankle - hip, knee - (hip + ankle) / 2);
            world.Set(leg.Upper, Frame(middle - start, hinge) * Quaternion.Conjugate(Frame(knee - hip, resting)), leg.Lower);
            world.Set(leg.Lower, Frame(target - world.At(leg.Lower), hinge) * Quaternion.Conjugate(Frame(ankle - knee, resting)), leg.Shank);
            var droop = About(new Vector3(-1, 0, 0), feet[k].Fold);
            world.Set(leg.Shank, droop, leg.Foot);
            world.Set(leg.Foot, droop);
        }
        return pose;
    }

    /// <summary>Points the parts of a leg in directions given relative to the hips.</summary>
    private static void Trail(Anatomy a, Placement world, Leg leg, Vector3 thigh, Vector3 shin, Vector3 foot)
    {
        var trunk = world.Turn(a["Hips"]);
        var sole = Between(a[leg.Foot] - a[leg.Shank], foot);
        world.Set(leg.Upper, trunk * Between(a[leg.Lower] - a[leg.Upper], thigh), leg.Lower);
        world.Set(leg.Lower, trunk * Between(a[leg.Shank] - a[leg.Lower], shin), leg.Shank);
        world.Set(leg.Shank, trunk * sole, leg.Foot);
        world.Set(leg.Foot, trunk * sole);
    }
}
