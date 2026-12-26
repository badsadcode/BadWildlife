using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How furry and feathered animals attack: each with what it has. The clips stay in place and end as they begin; <see cref="Clip.Contact"/> is the hit.</summary>
public static partial class Motion
{
    /// <summary>What an animal fights with, unless its recipe says.</summary>
    internal static AttackKind Weapon(AnimalRecipe r)
    {
        bool bird = r.Body == BodyKind.Bird;
        if (bird) return r.Attack is AttackKind.Peck or AttackKind.Talons ? r.Attack : r.Hook > 0.5f || r.Crows ? AttackKind.Talons : AttackKind.Peck;
        if (r.Attack is AttackKind.Bite or AttackKind.Swipe or AttackKind.Butt or AttackKind.Kick) return r.Attack;
        if (r.Trunked) return AttackKind.Tusks;
        if (r.HornLength > 0.04f || r.AntlerSize > 0.04f || r.NoseHorn > 0.03f || r.MiddleHorn > 0.03f || r.TuskSize > 0.2f) return AttackKind.Butt;
        return r.Foot != FootKind.Paw ? AttackKind.Kick : r.CatFace > 0.3f ? AttackKind.Swipe : AttackKind.Bite;
    }

    /// <summary>The attacks an animal with this body can be given.</summary>
    public static IReadOnlyList<AttackKind> Attacks(AnimalRecipe r) => r.Body switch
    {
        BodyKind.Bird => [AttackKind.Peck, AttackKind.Talons],
        BodyKind.Snake => [AttackKind.Strike, AttackKind.Constrict],
        BodyKind.Frog => [AttackKind.Tongue, AttackKind.Bite],
        BodyKind.Bat => [AttackKind.Bite],
        BodyKind.Fish => [AttackKind.Bite, AttackKind.Butt, AttackKind.Lash, AttackKind.Slash, AttackKind.Threat, .. r.HindFin > 0.02f ? [AttackKind.Snap, AttackKind.Swipe] : Array.Empty<AttackKind>(), .. r.SeaNeck > r.HeadSize / 2 + 0.03f ? [AttackKind.Strike] : Array.Empty<AttackKind>()],
        BodyKind.Seal => [AttackKind.Bite, AttackKind.Tusks],
        BodyKind.Spider => [AttackKind.Bite, AttackKind.Pounce, AttackKind.Threat],
        BodyKind.Dinosaur => [AttackKind.Bite, AttackKind.Butt, AttackKind.Lash, .. r.Biped ? [AttackKind.Pounce, AttackKind.Swipe, AttackKind.Kick] : new[] { AttackKind.Stomp }, .. r.Frill > 0.05f ? [AttackKind.Threat] : Array.Empty<AttackKind>()],
        BodyKind.Reptile => [AttackKind.Bite, AttackKind.Snap, AttackKind.Lash, AttackKind.Tongue, .. r.Frill > 0.05f ? [AttackKind.Threat] : Array.Empty<AttackKind>(), .. r.Shell > 0.02f ? [AttackKind.Strike, AttackKind.Butt] : Array.Empty<AttackKind>()],
        _ => r.Trunked ? [AttackKind.Tusks, AttackKind.Kick] : [AttackKind.Bite, AttackKind.Swipe, AttackKind.Butt, AttackKind.Kick],
    };

    /// <summary>Limbs that reach full stretch stop dead; a few hundredths of a second of give take the snap out of it.</summary>
    private static Func<float, Pose> Soft(float duration, Func<float, Pose> pose) => t =>
    {
        float step = 1 / 60f / duration;
        var middle = pose(t);
        var around = new[] { -2, -1, 1, 2 }.Select(k => (Pose: pose(Math.Clamp(t + k * step, 0, 1)), Weight: MathF.Abs(k) == 1 ? 0.22f : 0.12f)).ToArray();
        for (int b = 0; b < middle.Rotations.Length; b++)
        {
            Quaternion q = middle.Rotations[b], sum = q * 0.32f;
            var place = middle.Translations[b] * 0.32f;
            foreach (var (other, weight) in around)
            {
                sum += other.Rotations[b] * (Quaternion.Dot(q, other.Rotations[b]) < 0 ? -weight : weight);
                place += other.Translations[b] * weight;
            }
            (middle.Rotations[b], middle.Translations[b]) = (Quaternion.Normalize(sum), place);
        }
        return middle;
    };

    private static Clip Attack(Anatomy a)
    {
        var r = a.Recipe;
        float leg = LegLength(a), quick = Math.Clamp(MathF.Pow(r.Size, 0.25f), 0.65f, 1.4f);
        var kind = Weapon(r);
        bool rears = kind == AttackKind.Swipe && r.CatFace <= 0.3f;
        var (duration, hit) = kind switch
        {
            AttackKind.Swipe => (rears ? 2.0f * quick : 1.25f * quick, rears ? 0.40f : 0.42f),
            AttackKind.Butt => (1.9f * quick, 0.52f),
            AttackKind.Kick => (1.4f * quick, 0.45f),
            AttackKind.Tusks => (2.1f * quick, 0.50f),
            _ => (1.3f * quick, 0.36f),
        };
        return Sample(a, "Attack", duration, 0, Soft(duration, t => kind switch
        {
            AttackKind.Swipe => rears ? Maul(t) : Swipe(t),
            AttackKind.Butt => Butt(t),
            AttackKind.Kick => Kick(t),
            AttackKind.Tusks => Gore(t),
            _ => Bite(t),
        }), loops: false, rate: 60) with { Contact = duration * hit };

        // The front feet hop along with a lunge and come home afterwards; the hind feet stay and push.
        Foot[] Lunging(float t, float distance, float home) => [.. a.Legs.Select(l =>
        {
            if (!l.Front) return default;
            float late = l.Left ? 0 : 0.025f, go = Math.Clamp((t - hit + 0.12f - late) / 0.11f, 0, 1), back = Math.Clamp((t - home - late) / 0.13f, 0, 1);
            float air = MathF.Sin(MathF.PI * go) + MathF.Sin(MathF.PI * back);
            return new Foot(new(0, air * 0.12f * leg, distance * (Ease(go) - Ease(back))), 0.4f * air, 0.6f * air);
        })];

        // Neck and head turned to an angle over the horizon and below it, in degrees, whatever they are at rest.
        void Aim(ref Body body, float share, float neckUp, float headDown)
        {
            float neck = (r.NeckAngle - neckUp) * MathF.PI / 180 * share, head = (headDown - r.HeadAngle) * MathF.PI / 180 * share;
            body.NeckBend += neck * 0.56f;
            body.Neck2Bend += neck * 0.44f;
            body.HeadBend += head - neck;
        }

        // Crouches, throws itself ahead, bites and shakes what it holds.
        Pose Bite(float t)
        {
            float back = Hold(t, 0, hit, 0.13f), ahead = Ease((t - hit + 0.12f) / 0.11f) * (1 - Ease((t - 0.74f) / 0.23f)), gape = Bump(t, hit - 0.06f, 0.07f), snap = Bump(t, hit + 0.03f, 0.06f);
            float shake = Hold(t, hit + 0.06f, 0.76f, 0.06f), side = MathF.Sin((t - hit - 0.06f) / (0.70f - hit) * MathF.Tau * 2.5f);
            var body = new Body
            {
                Ahead = (0.34f * ahead - 0.14f * back) * leg, Lift = (-0.10f * back - 0.06f * ahead) * leg, Pitch = 0.05f * back,
                Flex = 0.14f * back * r.SpineFlex - 0.10f * ahead * r.SpineFlex,
                NeckReach = 0.10f * ahead, NeckSwing = 0.32f * shake * side, Look = 0.22f * shake * side, Roll = 0.03f * shake * side,
                HeadBend = 0.26f * snap - 0.34f * gape, EarBack = 0.75f * Hold(t, 0.02f, 0.96f, 0.10f),
                TailLift = 0.35f * ahead, TailSwing = -0.12f * shake * side,
            };
            Aim(ref body, 0.75f * MathF.Max(back, ahead), 8, 14);
            return Solve(a, body, Lunging(t, 0.26f * leg, 0.76f));
        }

        // One paw comes up beside the head and strikes down across.
        Pose Swipe(float t)
        {
            float up = Ease((t - 0.08f) / 0.22f) * (1 - Ease((t - hit + 0.09f) / 0.12f)), strike = Ease((t - hit + 0.09f) / 0.12f) * (1 - Ease((t - 0.54f) / 0.26f)), tense = Hold(t, 0, 0.92f, 0.16f);
            float free = MathF.Max(up, strike);
            var body = new Body
            {
                Ahead = (-0.10f * up + 0.14f * strike) * leg, Lift = (0.02f * up - 0.05f * strike) * leg, Pitch = -0.10f * up + 0.02f * strike,
                Sway = -0.05f * free * leg, Yaw = 0.10f * up - 0.14f * strike, Roll = 0.05f * up,
                Head = -0.10f * up + 0.10f * strike, Look = 0.10f * up - 0.10f * strike, EarBack = 0.95f * tense,
                TailSwing = 0.35f * MathF.Sin(t * MathF.Tau * 1.5f) * tense, TailLift = 0.25f * tense,
            };
            Aim(ref body, 0.35f * tense, 20, 20);
            var feet = new Foot[4];
            for (int i = 0; i < 4; i++)
                if (a.Legs[i] is { Front: true, Left: true })
                    feet[i] = new Foot(new Vector3(0.16f * up - 0.20f * strike, 0.84f * up + 0.52f * strike, 0.36f * up + 0.74f * strike) * leg, 0.5f * up - 0.7f * strike, 0.75f * up);
            return Solve(a, body, feet);
        }

        // Rises on its hind legs and strikes with one paw and then the other.
        Pose Maul(float t)
        {
            float up = Ease((t - 0.03f) / 0.24f) * (1 - Ease((t - 0.70f) / 0.22f));
            float length = MathF.Abs(a[a["Chest"]].Z - a[a["Hips"]].Z), first = Bump(t, hit, 0.13f), second = Bump(t, 0.58f, 0.13f);
            var body = new Body
            {
                Pitch = -0.78f * up, Lift = -0.05f * up * leg, Ahead = (-0.18f * up + 0.10f * (first + second) * up) * leg,
                Yaw = (second - first) * 0.16f, Roll = (second - first) * 0.05f, EarBack = 0.8f * up, TailLift = 0.2f * up,
                Look = (second - first) * 0.12f, HeadBend = 0.12f * up,
            };
            var feet = new Foot[4];
            for (int i = 0; i < 4; i++)
            {
                if (!a.Legs[i].Front) continue;
                int side = a.Legs[i].Left ? 1 : -1;
                float now = side > 0 ? first : second, centre = side > 0 ? hit : 0.58f;
                float cock = Bump(t, centre - 0.12f, 0.11f);
                // The paws hang from raised shoulders, one after the other reaching out and down.
                float raised = MathF.Sin(0.78f * up) * length;
                feet[i] = new Foot(new Vector3(side * leg * (0.14f * cock - 0.20f * now), raised + leg * (0.30f * up + 0.28f * cock + 0.02f * now), leg * (0.16f * up + 0.42f * now)), (0.9f - 1.3f * now) * up, 0.7f * up * (1 - now));
            }
            return Solve(a, body, feet);
        }

        // Scrapes the ground, lowers its head, runs in and tosses it up.
        Pose Butt(float t)
        {
            bool low = r.NoseHorn > 0.03f || r.TuskSize > 0.01f && r.HornLength < 0.04f && r.AntlerSize < 0.04f; // weapons on the nose strike upwards
            float down = Ease((t - 0.02f) / 0.22f) * (1 - Ease((t - 0.74f) / 0.24f)), back = Hold(t, 0.06f, hit, 0.15f), ahead = Ease((t - hit + 0.11f) / 0.11f) * (1 - Ease((t - 0.74f) / 0.24f));
            float toss = Ease((t - hit) / 0.09f) * (1 - Ease((t - hit - 0.12f) / 0.14f)), jolt = Bump(t, hit + 0.025f, 0.04f);
            var body = new Body
            {
                Ahead = (0.36f * ahead - 0.12f * back - 0.04f * jolt) * leg, Lift = (-0.07f * down - 0.02f * ahead) * leg, Pitch = 0.07f * down - 0.10f * toss,
                Flex = 0.12f * (back - ahead) * r.SpineFlex, Stoop = 0.10f * down, EarBack = 0.7f * down, TailLift = 0.4f * down, TailSwing = 0.25f * MathF.Sin(t * MathF.Tau * 3) * down,
            };
            Aim(ref body, down, low ? -14 : -2, low ? 48 : 78);
            body.NeckBend -= (low ? 0.40f : 0.24f) * toss;
            body.HeadBend -= (low ? 0.55f : 0.38f) * toss;
            var feet = Lunging(t, 0.27f * leg, 0.76f);
            float scrape = Math.Clamp((t - 0.10f) / 0.24f, 0, 1);
            if (t < hit - 0.12f && scrape is > 0 and < 1)
                for (int i = 0; i < 4; i++)
                    if (a.Legs[i] is { Front: true, Left: false })
                        feet[i] = new Foot(new Vector3(0, 0.13f * MathF.Pow(MathF.Sin(MathF.PI * Math.Clamp(scrape * 1.6f, 0, 1)), 2), -0.24f * MathF.Sin(MathF.Tau * scrape)) * leg, 0.35f * MathF.Sin(MathF.PI * scrape), 0.5f * MathF.Sin(MathF.PI * scrape));
            return Solve(a, body, feet);
        }

        // Weight on the front legs, both hind feet out behind.
        Pose Kick(float t)
        {
            float gather = Bump(t, 0.20f, 0.17f), rise = Ease((t - 0.20f) / 0.20f) * (1 - Ease((t - 0.56f) / 0.24f)), kick = Bump(t, hit, 0.10f);
            float length = MathF.Abs(a[a.Legs[0].Upper].Z - a[a["Hips"]].Z), pitch = 0.32f * rise;
            var body = new Body
            {
                Pitch = pitch - 0.05f * gather, Lift = MathF.Sin(pitch) * length - (0.07f * gather + 0.05f * rise) * leg, Ahead = (0.06f * rise - 0.05f * gather) * leg,
                Flex = 0.16f * gather * r.SpineFlex, EarBack = 1.0f * Hold(t, 0.04f, 0.90f, 0.12f), Look = 0.45f * Hold(t, 0.06f, 0.62f, 0.14f), Head = 0.12f * rise,
                TailLift = 0.7f * rise, TailSwing = 0.35f * Hold(t, 0.35f, 0.75f, 0.10f), NeckReach = 0.10f * rise,
            };
            return Solve(a, body, [.. a.Legs.Select(l =>
            {
                if (l.Front) return default;
                float late = l.Left ? 0 : 0.12f, out_ = kick * (1 - late);
                return new Foot(new Vector3(0, (0.34f + 0.30f * out_) * rise, (0.18f * (1 - out_) - 0.88f * out_) * rise) * leg, (0.5f + 1.0f * out_) * rise, 0.9f * rise * (1 - out_));
            })]);
        }

        // An elephant spreads its ears, rolls its trunk out of the way, and drives its tusks up and in.
        Pose Gore(float t)
        {
            float threat = Hold(t, 0.02f, 0.94f, 0.18f), back = Hold(t, 0.04f, hit, 0.16f), ahead = Ease((t - hit + 0.13f) / 0.13f) * (1 - Ease((t - 0.72f) / 0.26f)), toss = Ease((t - hit) / 0.10f) * (1 - Ease((t - hit - 0.14f) / 0.18f));
            return Solve(a, new Body
            {
                Ahead = (0.26f * ahead - 0.10f * back) * leg, Lift = -0.04f * (ahead + back) * leg, Pitch = 0.05f * ahead - 0.06f * toss,
                NeckBend = 0.22f * back + 0.24f * ahead - 0.42f * toss, HeadBend = 0.16f * back + 0.20f * ahead - 0.40f * toss,
                TrunkCurl = 1.7f * threat - 1.2f * toss, TrunkRaise = 0.35f * threat + 1.4f * toss, TrunkSwing = 0.10f * MathF.Sin(t * MathF.Tau * 2) * threat,
                EarFan = 0.95f * threat, TailLift = 0.6f * threat,
            }, Lunging(t, 0.20f * leg, 0.74f));
        }
    }

    private static Clip BirdAttack(Anatomy a)
    {
        var r = a.Recipe;
        float leg = LegLength(a), quick = Math.Clamp(MathF.Pow(r.Size / 0.3f, 0.25f), 0.7f, 1.4f);
        bool talons = Weapon(r) == AttackKind.Talons;
        float duration = (talons ? 1.35f : 1.15f) * quick, hit = talons ? 0.46f : 0.34f;
        return Sample(a, "Attack", duration, 0, Soft(duration, t => talons ? Strike(t) : Stab(t)), loops: false, rate: 60) with { Contact = duration * hit };

        // Wings half open, head drawn back, and two quick stabs.
        Pose Stab(float t)
        {
            float angry = Hold(t, 0, 0.98f, 0.18f), first = Bump(t, hit, 0.10f), second = Bump(t, 0.60f, 0.10f), stab = MathF.Max(first, second), cock = angry * (1 - stab);
            var body = new Body { Lift = Standing * (1 - angry) - 0.08f * angry * leg, Pitch = 0.10f * angry + 0.20f * stab, Ahead = (0.18f * stab - 0.06f * cock) * leg };
            return Perch(a, body, new Bird
            {
                Head = Carried(a, body) - Vector3.UnitY * Standing * (1 - angry) + new Vector3(0, -0.16f * stab - 0.04f * cock, 0.42f * stab - 0.26f * cock) * r.NeckLength,
                HeadPitch = 0.16f * stab - 0.05f * cock, HeadRoll = 0.10f * (first - second), Jaw = 0.5f * cock,
                Wings = angry * (0.62f + 0.18f * MathF.Sin(t * MathF.Tau * 5)), TailLift = 0.20f * angry,
            }, new Foot[2]);
        }

        // Leaps up beating its wings and strikes with both feet.
        Pose Strike(float t)
        {
            float crouch = Bump(t, 0.13f, 0.13f), air = Math.Clamp((t - 0.20f) / 0.56f, 0, 1), up = MathF.Sin(MathF.PI * air), land = Bump(t, 0.80f, 0.09f);
            float strike = Bump(t, hit, 0.17f), spread = Ease((t - 0.08f) / 0.14f) * (1 - Ease((t - 0.76f) / 0.19f)), settled = MathF.Max(0, 1 - 8 * MathF.Min(t, 1 - t));
            var (sin, stroke) = MathF.SinCos(MathF.Tau * Math.Clamp((t - 0.20f) / 0.56f * 2, 0, 2));
            var flex = Wrist(MathF.Max(0, sin), MathF.Max(0, -sin));
            var body = new Body { Lift = Standing * settled + (0.85f * up - 0.26f * crouch - 0.24f * land) * leg, Pitch = 0.14f * crouch - 0.62f * strike - 0.22f * up, Ahead = 0.10f * strike * leg };
            var foot = new Vector3(0, 0.85f * up + 0.24f * strike, 0.72f * strike) * leg;
            return Perch(a, body, new Bird
            {
                Head = Carried(a, body) - Vector3.UnitY * Standing * settled + new Vector3(0, -0.08f, 0.20f) * r.NeckLength * strike,
                HeadPitch = 0.12f * strike, Jaw = 0.8f * strike,
                Spread = spread, Beat = Grounded(a, 0.30f, 0.62f, stroke), Tip = flex.Tip, Sweep = flex.Sweep,
                TailLift = -0.15f * up,
            }, [new Foot(foot, 0.25f * up - 1.0f * strike, 0), new Foot(foot * 0.94f, 0.25f * up - 0.9f * strike, 0)]);
        }
    }
}
