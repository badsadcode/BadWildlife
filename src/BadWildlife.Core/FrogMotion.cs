using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How frogs move. Their joints are posed like a lizard's, but the hind legs open and shut like springs.</summary>
public static partial class Motion
{
    private static IReadOnlyList<Clip> BuildFrog(Anatomy a, AnimalMesh body)
    {
        var r = a.Recipe;
        var clips = new List<Clip>
        {
            FrogIdle(a),
            // Toads would rather walk.
            r.Gait == GaitKind.Hop ? Hop(a, "Walk", 1.15f, 0.20f, 0.95f, 0.30f) : CrawlOn(a, "Walk", 0.012f, 0.68f, 0.70f, 0.10f, 0, 0.10f),
            Hop(a, "Run", r.Gait == GaitKind.Hop ? 3.3f : 2.4f, r.Gait == GaitKind.Hop ? 0.62f : 0.42f, 0.62f, 0.06f),
            ReptileEat(a), ReptileLook(a), ReptileAttack(a),
        };
        if (r.Swims) clips.Add(FrogSwim(a));
        if (r.VocalSac > 0.02f) clips.Add(Croak(a));
        var death = new Death(a, body);
        clips.Add(Sample(a, "Death", death.Duration, 0, death.Build(buckle => SolveReptile(a, new Crawl { Lift = -r.BellyClear * 0.6f * buckle, Jaw = 0.25f * buckle }, Still)), loops: false));
        return clips;
    }

    /// <summary>A sitting frog hardly moves: its throat goes up and down, it looks about, and it shuffles its feet.</summary>
    private static Clip FrogIdle(Anatomy a)
    {
        const int Breaths = 9;
        return Sample(a, "Idle", 5.2f, 0, t =>
        {
            float throat = 0.5f - 0.5f * MathF.Cos(t * MathF.Tau * Breaths), look = Hold(t, 0.18f, 0.44f, 0.04f) * 0.22f - Hold(t, 0.62f, 0.86f, 0.04f) * 0.18f, up = Hold(t, 0.40f, 0.70f, 0.08f);
            return SolveReptile(a, new Crawl { Lift = -0.012f + 0.004f * throat, Jaw = 0.035f * throat, Head = look, Chest = look * 0.4f, Tilt = look * 0.3f, Pitch = -0.05f * up, Nod = 0.02f * up }, Still);
        });
    }

    /// <summary>Sits, crouches, leaps with its legs trailing behind, and lands on its hands.</summary>
    /// <param name="far">Length of a leap in leg lengths, and <paramref name="high"/> its height.</param>
    /// <param name="seconds">For a frog of ordinary size. Real ones are quicker than the eye.</param>
    /// <param name="sit">Share of the cycle spent sitting still.</param>
    private static Clip Hop(Anatomy a, string name, float far, float high, float seconds, float sit)
    {
        var r = a.Recipe;
        float leg = r.LegLength, stride = far * leg * r.StrideLength, top = high * leg * r.StepHeight, duration = seconds * MathF.Pow(r.Size / 0.05f, 0.3f) * MathF.Sqrt(r.StrideLength);
        // The moments of a cycle: the push begins, hands and feet leave the ground, hands and feet come down.
        float push = sit, leave = sit + (1 - sit) * 0.26f, touch = sit + (1 - sit) * 0.74f, land = sit + (1 - sit) * 0.88f, hands = push + (leave - push) * 0.45f;
        float strong = MathF.Min(1, far / 2.4f), before = leg * (0.30f + 0.32f * strong), after = leg * 0.22f, raised = leg * (0.10f + 0.16f * strong), steep = r.SitUp * MathF.PI / 180;
        float quick = (stride - before - after) / (touch - leave); // speed through the air, per cycle
        float middle = Enumerable.Range(0, 100).Average(i => Way(i / 100f) - stride * i / 100);

        return Sample(a, name, duration, stride * r.Size / duration, t =>
        {
            float ahead = Way(t) - stride * t - middle;
            float crouch = Bump(t, push, MathF.Max(0.06f, (leave - push) * 0.9f)), sprung = Ease((t - push) / (leave - push)), air = Math.Clamp((t - leave) / (touch - leave), 0, 1), down = Ease((t - touch) / (1 - touch));
            float level = (steep + 0.16f * strong) * Ease((air - 0.1f) / 0.75f) * (1 - Ease((t - touch) / (land - touch)));
            float flying = MathF.Sin(MathF.PI * air), dip = MathF.Sin(MathF.PI * Math.Clamp((t - touch) / (1 - touch), 0, 1));
            var body = new Crawl
            {
                Ahead = ahead,
                Lift = -0.05f * leg * crouch + raised * sprung * (1 - Ease((air - 0.35f) / 0.65f)) + top * 4 * air * (1 - air) - 0.04f * leg * dip * strong + 0.55f * r.BodyLength * MathF.Sin(level), // the arms catch it, not the chin
                // The body lines up with the way it flies: up at first, and down at the end.
                Pitch = -(0.10f + 0.22f * strong) * sprung * (1 - Ease(air / 0.6f)) + level + 0.05f * crouch,
                Neck = -0.10f * flying, Nod = -0.12f * Ease((air - 0.3f) / 0.6f) * (1 - down),
            };
            Vector3 trunk = new(0, body.Lift, body.Ahead);
            return SolveReptile(a, body, [.. a.Legs.Select(l => l.Front ? Hand(l) : Sole(l))]);

            Foot Hand(Leg l)
            {
                if (t < hands) return new(new(0, 0, -stride * t - middle), 0.9f * Ease((t - push) / (hands - push)), 0);
                if (t >= touch) return new(new(0, 0, stride * (1 - t) - middle), 0, 0);
                float s = (t - hands) / (touch - hands), side = l.Left ? 1 : -1;
                // Folded back along the belly, then stretched out to meet the ground.
                var tucked = trunk + new Vector3(side * 0.02f, 0.10f, -r.Arms * 0.75f);
                var from = new Vector3(0, 0, -stride * hands - middle);
                var to = new Vector3(0, 0, stride * (1 - touch) - middle);
                float go = Ease(s / 0.35f), reach = Ease((s - 0.45f) / 0.55f);
                var at = Vector3.Lerp(Vector3.Lerp(from, tucked, go), Vector3.Lerp(tucked, to, reach), reach);
                return new(at, 0.9f * (1 - Ease(s / 0.3f)), 1.5f * go * (1 - reach));
            }

            Foot Sole(Leg l)
            {
                float side = l.Left ? 1 : -1, peel = 2.05f * MathF.Pow(Math.Clamp((t - push) / (leave - push), 0, 1), 1.6f);
                if (t < leave) return new(new(0, 0, -stride * t - middle), peel, 0);
                if (t >= land) return new(new(0, 0, stride * (1 - t) - middle), 0, 0);
                float s = (t - leave) / (land - leave);
                var behind = Behind(a, l, body, 1);
                var from = new Vector3(0, 0, -stride * leave - middle);
                var to = new Vector3(0, 0, stride * (1 - land) - middle);
                float go = Ease(s / 0.22f), home = Ease((s - 0.38f) / 0.62f);
                var at = Vector3.Lerp(Vector3.Lerp(from, behind, go), to, home);
                // On its way back to the front the foot is drawn up beside the body.
                at += new Vector3(side * 0.22f, 0.10f, 0) * leg * MathF.Sin(MathF.PI * home) + Vector3.UnitY * 0.06f * leg * MathF.Sin(MathF.PI * home);
                at.Y = MathF.Max(at.Y, 0.035f * leg * MathF.Min(1, s / 0.02f) * MathF.Min(1, (1 - s) / 0.15f)); // it never drags
                return new(at, 2.05f * (1 - go), 2.5f * go * (1 - home));
            }
        }, rate: 60);

        // How far the body has come over the ground.
        float Way(float t)
        {
            if (t < push) return 0;
            if (t < leave)
            {
                float u = (t - push) / (leave - push), sharp = MathF.Max(1.4f, quick * (leave - push) / before);
                return before * MathF.Pow(u, sharp);
            }
            if (t < touch) return before + quick * (t - leave);
            float rest = (t - touch) / (1 - touch), soft = MathF.Max(1.4f, quick * (1 - touch) / after);
            return stride - after * MathF.Pow(1 - rest, soft);
        }
    }

    /// <summary>Where a hind foot is when the leg trails straight behind the hips, relative to where it rests.</summary>
    /// <param name="stretch">1 for a straight leg.</param>
    private static Vector3 Behind(Anatomy a, Leg l, in Crawl body, float stretch)
    {
        float leg = a.Recipe.LegLength, side = l.Left ? 1 : -1, reach = (leg * 0.97f + Vector3.Distance(a[l.Shank], a[l.Foot])) * stretch;
        var hip = a[a["Hips"]] + new Vector3(body.Sway, body.Lift, body.Ahead) + Vector3.Transform(a[l.Upper] - a[a["Hips"]], Turn(body.Pitch, 0));
        float steep = a.Recipe.SitUp * MathF.PI / 180 - body.Pitch; // of the back
        return hip + Vector3.Normalize(new Vector3(side * 0.16f, -MathF.Sin(steep) * 0.8f, -1)) * reach - l.Toe;
    }

    /// <summary>Kicks with both legs at once, glides with them straight, and draws them up again.</summary>
    private static Clip FrogSwim(Anatomy a)
    {
        var r = a.Recipe;
        float leg = r.LegLength, duration = 1.1f * MathF.Pow(r.Size / 0.05f, 0.3f), speed = 1.5f * leg * r.Size / duration;
        return Sample(a, "Swim", duration, speed, t =>
        {
            // 0 drawn up, 1 straight.
            float kick = t < 0.24f ? Ease(t / 0.24f) : 1 - Ease((t - 0.52f) / 0.46f), surge = MathF.Sin((t - 0.12f) * MathF.Tau);
            var body = new Crawl { Pitch = r.SitUp * MathF.PI / 180 * 0.9f + 0.05f * MathF.Sin(t * MathF.Tau), Ahead = 0.08f * leg * surge, Nod = -0.12f, Neck = -0.12f, Lift = leg * 0.12f };
            return SolveReptile(a, body, [.. a.Legs.Select(l =>
            {
                float side = l.Left ? 1 : -1;
                if (l.Front)
                {
                    // The arms lie along the sides and steer a little.
                    var back = new Vector3(side * (0.06f + 0.10f * (1 - kick)), 0.16f, -r.Arms * (0.60f + 0.35f * kick)) + new Vector3(0, body.Lift, body.Ahead);
                    return new Foot(back, 0.2f, 1.3f);
                }
                var drawn = Vector3.Lerp(new Vector3(side * 0.10f * leg, body.Lift + 0.10f, body.Ahead - 0.10f * leg), Behind(a, l, body, 1), kick);
                // Outwards on the way back, so that the soles push against the water.
                drawn += new Vector3(side * 0.38f * leg * MathF.Sin(MathF.PI * kick) * (t < 0.24f ? 1 : 0.5f), 0, 0);
                return new Foot(drawn, 0, 0.5f + 2.0f * kick - (t < 0.24f ? 0.6f * MathF.Sin(MathF.PI * kick) : 0));
            })]);
        }, lively: true, rate: 60);
    }

    /// <summary>Four calls: the bubble under the throat fills as the flanks fall in, and shrinks again.</summary>
    private static Clip Croak(Anatomy a)
    {
        const int Calls = 4;
        return Sample(a, "Croak", 3.6f, 0, t =>
        {
            float open = Hold(t, 0.05f, 0.92f, 0.08f), beat = 0.5f - 0.5f * MathF.Cos(Math.Clamp((t - 0.13f) / 0.72f, 0, 1) * MathF.Tau * Calls);
            return SolveReptile(a, new Crawl { Pitch = -0.16f * open, Nod = -0.05f * open - 0.05f * beat, Lift = 0.02f * open - 0.012f * beat, Sac = open * (0.62f + 0.38f * MathF.Pow(beat, 0.6f)) }, Still);
        }, lively: true);
    }
}
