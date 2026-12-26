using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How sea reptiles swim and fight: with flippers that beat like wings, a stiff trunk, and necks that strike.</summary>
public static partial class Motion
{
    /// <summary>How much of a bend this stretch of the spine takes part in. Whoever rows keeps its trunk stiff; neck and tail stay loose.</summary>
    private static float Flex(Anatomy a, int k)
    {
        var r = a.Recipe;
        if (r.Rowing <= 0.02f) return 1;
        float at = a.Chain[k].At, from = a.Necked ? r.SeaNeck : a.HeadU, to = MathF.Max(r.HindPlace, from) + 0.05f;
        return at > from && at < to ? 1 - 0.95f * r.Rowing : 1;
    }

    /// <summary>Bends the neck alone, evenly from the trunk to the head, which looks where the neck ends up pointing.</summary>
    private static void Crane(Anatomy a, Stroke s, float side, float up)
    {
        float from = a.Recipe.SeaNeck, to = MathF.Min(a.HeadU, 0.42f), supple = Math.Clamp((from - to) / 0.15f, 0.4f, 1); // a short one cannot bend far
        for (int k = 0; k < s.Side.Length && a.Chain[k].At < from; k++)
        {
            float x = Math.Clamp((from - a.Chain[k].At) / (from - to), 0, 1) * supple;
            s.Side[k] += side * x; s.Up[k] += up * x;
        }
    }

    /// <summary>Beats of all four flippers, down with the front edge lowered and up with it raised, so that both push ahead. The hind ones follow half a beat later.</summary>
    private static void Row(Anatomy a, Stroke s, float t, float amount)
    {
        var r = a.Recipe;
        float w = r.Rowing, hindShare = MathF.Min(1, r.HindFin / MathF.Max(0.05f, r.SideFin) * 1.1f);
        Undulate(a, s, t, amount);
        s.At.Y -= 0.022f * amount * w * MathF.Sin((t - 0.12f) * MathF.Tau) * (1 - 0.6f * hindShare);
        s.Pitch += 0.035f * amount * w * MathF.Sin((t + 0.1f) * MathF.Tau);
        s.Fins = (_, bone) => Beat(t, bone, 1);
        s.Hind = (_, bone) => Beat(t - 0.42f, bone, 0.35f + 0.60f * hindShare);
        s.Feather = _ => Turned(t, 1);
        s.HindFeather = _ => Turned(t - 0.42f, hindShare);

        (float, float) Beat(float at, int bone, float share)
        {
            // Those that swim with their tails hold them close.
            float swing = MathF.Sin((at - 0.10f * bone) * MathF.Tau) * amount * share, sweep = MathF.Cos((at - 0.10f * bone) * MathF.Tau) * amount * share;
            return bone == 0 ? ((0.09f + 0.50f * w) * swing + 0.10f * w, 0.30f * (1 - w) * amount - 0.20f * w * sweep) : ((0.03f + 0.17f * w) * swing, 0.05f * w * sweep);
        }
        float Turned(float at, float share) => 0.38f * w * amount * share * MathF.Cos((at - 0.06f) * MathF.Tau);
    }

    /// <summary>A turtle of the sea on its way up the beach: both front flippers reach ahead, the whole weight is dragged a little further, and then it needs a breather. Here the origin is on the ground.</summary>
    private static Clip HaulOut(Anatomy a, AnimalMesh body)
    {
        float size = SwimSize(a), step = 0.24f * size, duration = Math.Clamp(1.9f * MathF.Pow(size, 0.3f), 1.0f, 3.2f);
        return Sample(a, "Crawl", duration, step / duration, t =>
        {
            var s = Drift(a);
            float reach = Hold(t, 0.06f, 0.40f, 0.16f), push = Ease((t - 0.40f) / 0.42f), pull = Hold(t, 0.38f, 0.86f, 0.18f);
            // From where the flippers are planted ahead to where they let go behind, and back through the air.
            float swept = -0.75f * Ease(t / 0.34f) + 1.35f * push - 0.60f * Ease((t - 0.84f) / 0.16f);
            s.At = new(0, 0, step / a.Recipe.Size * (push - t));
            s.Pitch = 0.09f * pull + 0.02f * reach;
            if (a.Necked) Crane(a, s, 0, 0.16f + 0.16f * pull - 0.10f * reach);
            s.Jaw = 0.10f * Hold(t, 0.80f, 0.98f, 0.08f);
            s.Fins = (_, bone) => (bone == 0 ? 0.34f * reach - 0.02f * pull : 0.10f * reach - 0.05f * pull, bone == 0 ? swept : 0.12f * swept);
            s.Hind = (_, bone) => (0.05f, bone == 0 ? 0.55f * swept : 0);
            return Grounded(a, body, s, 0);
        });
    }

    private static bool SeaRoars(AnimalRecipe r) => r.HindFin > 0.02f && r.Teeth > 0.01f && r.MouthSize > 0.05f;

    /// <summary>Rears back, opens its mouth as far as it goes, and shakes the water. Sounds travel well down there.</summary>
    private static Clip SeaRoar(Anatomy a)
    {
        float duration = Math.Clamp(2.6f * MathF.Pow(SwimSize(a), 0.15f), 2.2f, 4.5f);
        return Sample(a, "Roar", duration, 0, Soft(duration, t =>
        {
            var s = Drift(a);
            float draw = Hold(t, 0.02f, 0.34f, 0.15f), roar = Hold(t, 0.24f, 0.86f, 0.13f), shake = roar * MathF.Sin(t * MathF.Tau * 7);
            s.At = new(0, 0, -0.10f * draw + 0.10f * roar);
            s.Pitch = 0.12f * draw + 0.20f * roar;
            if (a.Necked) Crane(a, s, 0.10f * shake, 0.55f * draw + 0.20f * roar); else Curl(a, s, 0.07f * shake, 0.22f * roar, 1, 0.4f);
            Undulate(a, s, t * 3, 0.5f * Hold(t, 0.02f, 0.98f, 0.12f));
            s.Jaw = 0.72f * roar + 0.05f * shake;
            s.Fins = (_, bone) => (bone == 0 ? 0.22f * roar - 0.12f * draw : 0.05f * roar, bone == 0 ? -0.28f * roar : 0);
            return SolveSwim(a, s);
        }), loops: false, rate: 60) with { Contact = duration * 0.36f };
    }

    /// <summary>Draws its neck back into a bow and lets it fly, while the rest of it hardly moves.</summary>
    private static Pose Strike(Anatomy a, float t)
    {
        var s = Drift(a);
        float coil = Ease(t / 0.30f) * (1 - Ease((t - 0.33f) / 0.11f)), reach = Ease((t - 0.35f) / 0.10f) * (1 - Ease((t - 0.62f) / 0.36f)), shake = Hold(t, 0.47f, 0.72f, 0.06f) * MathF.Sin((t - 0.47f) * MathF.Tau * 9);
        // An S: the root of the neck to one side, its front back again, so that the head keeps looking at its victim.
        float from = a.Recipe.SeaNeck, to = MathF.Min(a.HeadU, 0.42f);
        for (int k = 0; k < s.Side.Length && a.Chain[k].At < from; k++)
        {
            float x = Math.Clamp((from - a.Chain[k].At) / (from - to), 0, 1);
            s.Side[k] += coil * 1.15f * MathF.Sin(x * MathF.Tau * 0.94f) * (x < 0.5f ? 1 : 1.15f) + 0.22f * shake * x;
            s.Up[k] += 0.30f * coil * MathF.Sin(x * MathF.PI) - 0.10f * reach * x;
        }
        s.At = new(0, 0, -0.10f * coil + 0.34f * reach);
        s.Jaw = 0.80f * Hold(t, 0.24f, 0.46f, 0.07f) + 0.08f * Hold(t, 0.45f, 0.74f, 0.04f);
        Undulate(a, s, t * 5, 0.7f * Hold(t, 0.28f, 0.98f, 0.12f));
        s.Fins = (_, bone) => (bone == 0 ? 0.25f * coil - 0.15f * reach : 0, bone == 0 ? 0.50f * reach - 0.35f * coil : 0.08f * reach);
        return SolveSwim(a, s);
    }

    /// <summary>Leans over and brings one front flipper down and across.</summary>
    private static Pose Swat(Anatomy a, float t)
    {
        var s = Drift(a);
        float raise = Ease(t / 0.32f) * (1 - Ease((t - 0.36f) / 0.13f)), hit = Ease((t - 0.38f) / 0.11f) * (1 - Ease((t - 0.60f) / 0.38f)), busy = Hold(t, 0.02f, 0.98f, 0.18f);
        s.Roll = -0.42f * raise + 0.38f * hit;
        s.Yaw = 0.18f * raise - 0.42f * hit;
        s.At = new(0, 0.05f * raise, -0.08f * raise + 0.26f * hit);
        if (a.Necked) Crane(a, s, 0.30f * raise - 0.10f * hit, 0.20f * busy);
        Undulate(a, s, t * 3, 0.5f * busy);
        s.Jaw = 0.35f * Hold(t, 0.28f, 0.72f, 0.10f);
        s.Fins = (side, bone) => side > 0
            ? (bone == 0 ? 0.75f * raise - 0.95f * hit : 0.16f * raise - 0.20f * hit, bone == 0 ? 0.30f * raise - 0.75f * hit : -0.12f * hit)
            : (bone == 0 ? -0.20f * raise + 0.25f * hit : 0, bone == 0 ? 0.35f * hit : 0);
        s.Hind = (side, bone) => (bone == 0 ? -0.18f * side * raise + 0.22f * side * hit : 0, 0);
        return SolveSwim(a, s);
    }

    /// <summary>Bites and holds on, then turns once around itself to tear off a piece.</summary>
    private static Pose GrabAndRoll(Anatomy a, float t)
    {
        var s = Drift(a);
        float coil = Hold(t, 0.01f, 0.30f, 0.13f) * (1 - Ease((t - 0.19f) / 0.08f)), dash = Ease((t - 0.19f) / 0.11f) * (1 - Ease((t - 0.74f) / 0.25f)), roll = Ease((t - 0.36f) / 0.40f), rolling = Hold(t, 0.34f, 0.78f, 0.10f);
        s.At = new(0, -0.04f * coil, -0.20f * coil + 0.70f * dash);
        Curl(a, s, 0.50f * coil + 0.26f * rolling, 0, 1, -1);
        Undulate(a, s, t * 7, 1.0f * Hold(t, 0.16f, 0.98f, 0.10f));
        s.Roll = MathF.Tau * roll;
        s.Pitch = 0.14f * Hold(t, 0.14f, 0.31f, 0.06f);
        s.Jaw = 0.80f * Hold(t, 0.13f, 0.32f, 0.05f) + 0.12f * Hold(t, 0.30f, 0.80f, 0.04f);
        s.Fins = (side, bone) => (bone == 0 ? 0.30f * rolling * side : 0, bone == 0 ? 0.50f * dash * (1 - 0.5f * rolling) - 0.25f * coil : 0.05f * dash);
        return SolveSwim(a, s);
    }
}
