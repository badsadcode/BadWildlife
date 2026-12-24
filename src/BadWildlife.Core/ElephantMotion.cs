using System.Numerics;

namespace BadWildlife.Core;

/// <summary>How a trunk hangs, feeds the mouth and is raised to trumpet.</summary>
public static partial class Motion
{
    /// <summary>How much each joint takes of raising the trunk, and of rolling it in.</summary>
    private static readonly float[] RaiseShare = [0.42f, 0.28f, 0.18f, 0.12f, 0, 0], CurlShare = [0, 0.08f, 0.17f, 0.25f, 0.27f, 0.23f];

    private static void PoseTrunk(Anatomy a, in Body body, Quaternion[] local)
    {
        // Whatever the head does, the trunk keeps hanging down.
        var head = local[a["Hips"]] * local[a["Spine"]] * local[a["Chest"]] * local[a["Neck"]] * local[a["Neck2"]] * local[a["Head"]];
        float tilt = -MathF.Asin(Math.Clamp(Vector3.Transform(Vector3.UnitZ, head).Y, -1, 1));
        for (int i = 0; i < Anatomy.TrunkBones; i++)
            local[a[$"Trunk{i + 1}"]] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, body.TrunkSwing * (0.25f + 0.17f * i))
                * Turn(-(body.TrunkRaise + tilt * 0.85f) * RaiseShare[i] + body.TrunkCurl * CurlShare[i], 0);
    }

    /// <summary>Two slow beats of the ears.</summary>
    private static float Fanning(float t, float start) => 0.55f * (Bump(t, start, 0.06f) + Bump(t, start + 0.11f, 0.06f));

    /// <summary>The trunk picks something from the ground, rolls it up to the mouth and comes back for more.</summary>
    private static Clip TrunkEat(Anatomy a)
    {
        var r = a.Recipe;
        int last = a[$"Trunk{Anatomy.TrunkBones}"], head = a["Head"];
        float radius = a.TrunkRadius(1);
        var mouth = a.TrunkPoint(0) - a.HeadUp * r.TrunkThickness * 1.5f - a.HeadForward * r.HeadSize * 0.15f;

        // How far the head has to go down for the trunk to reach the ground.
        float low = 0, high = 1.3f;
        for (int i = 0; i < 14; i++)
        {
            float middle = (low + high) / 2;
            if (Tip(Reach(middle)).Tip.Y > radius * 1.1f) low = middle; else high = middle;
        }
        float down = low;
        // And how far it has to roll up to reach the mouth.
        float best = float.MaxValue, raise = 0, curl = 0;
        for (float lift = -0.6f; lift <= 1.21f; lift += 0.1f)
            for (float roll = 1; roll <= 5.5f; roll += 0.1f)
            {
                var (tip, goal) = Tip(Feed(lift, roll));
                float miss = Vector3.Distance(tip, goal) + 0.01f * roll;
                if (miss < best) (best, raise, curl) = (miss, lift, roll);
            }

        float duration = Math.Clamp(5.5f * MathF.Pow(r.Size, 0.15f), 4, 7.5f);
        return Sample(a, "Eat", duration, 0, t =>
        {
            float up = Hold(t, 0.34f, 0.92f, 0.22f), grasp = Bump(t, 0.26f, 0.13f), chew = MathF.Sin(t * MathF.Tau * 6);
            Body reach = Reach(down), feed = Feed(raise, curl);
            var body = new Body
            {
                NeckBend = Mix(reach.NeckBend, feed.NeckBend), HeadBend = Mix(reach.HeadBend, feed.HeadBend) + 0.02f * chew * up,
                Lift = -0.005f, Sway = MathF.Sin(t * MathF.Tau) * 0.008f,
                TrunkRaise = Mix(0, feed.TrunkRaise), TrunkCurl = Mix(0, feed.TrunkCurl) + grasp * 0.55f,
                TrunkSwing = MathF.Sin(t * MathF.Tau * 2) * 0.10f * (1 - up),
                EarFan = Fanning(t, 0.10f) + Fanning(t, 0.62f), TailSwing = MathF.Sin(t * MathF.Tau * 3) * 0.14f,
            };
            return Solve(a, body, new Foot[4]);
            float Mix(float from, float to) => from + (to - from) * up;
        });

        static Body Reach(float s) => new() { NeckBend = s * 0.6f, HeadBend = s * 0.25f, Stoop = s * 0.15f };
        static Body Feed(float lift, float roll) => new() { NeckBend = -0.04f, HeadBend = -0.06f, TrunkRaise = lift, TrunkCurl = roll };

        (Vector3 Tip, Vector3 Mouth) Tip(Body body)
        {
            var world = World(a, Solve(a, body, new Foot[4]));
            return (Vector3.Transform(a.TrunkPoint(1) - a[last], world[last]), Vector3.Transform(mouth - a[head], world[head]));
        }
    }

    /// <summary>Head up, ears wide, trunk raised in an S, and a long blast.</summary>
    private static Clip Trumpet(Anatomy a) => Sample(a, "Trumpet", Math.Clamp(3.6f * MathF.Pow(a.Recipe.Size, 0.12f), 3, 4.8f), 0, t =>
    {
        float up = Hold(t, 0.04f, 0.94f, 0.20f), blast = Hold(t, 0.28f, 0.74f, 0.08f), shake = MathF.Sin(t * MathF.Tau * 14);
        return Solve(a, new Body
        {
            Lift = 0.004f * up, Pitch = -0.035f * up,
            NeckBend = -0.16f * up + 0.10f * Bump(t, 0.16f, 0.12f), HeadBend = -0.20f * up - 0.05f * blast,
            TrunkRaise = 2.1f * up + 0.15f * blast, TrunkCurl = -1.0f * up + 0.8f * Bump(t, 0.14f, 0.13f) + 0.05f * shake * blast,
            TrunkSwing = 0.04f * shake * blast,
            EarFan = 0.95f * up + 0.06f * shake * blast,
            TailLift = 0.5f * up,
            Look = 0.12f * MathF.Sin(t * MathF.Tau) * up,
        }, new Foot[4]);
    }, lively: true);
}
