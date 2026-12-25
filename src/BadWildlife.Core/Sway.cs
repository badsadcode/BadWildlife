using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Loose parts lag behind the body and swing back: long hair, and the tail. Each is a weight on a damped spring that is
/// dragged along by the body's movement. The movement repeats, so the spring's answer is worked out frequency by frequency
/// instead of step by step, and the result loops exactly.
/// </summary>
internal static class Sway
{
    private const int Harmonics = 8;
    private const float Damping = 0.30f;
    /// <summary>Small movements are exaggerated by this much; large ones run into <see cref="HairLimit"/>.</summary>
    private const float Gain = 2.4f;
    /// <summary>Farthest a hair tip moves, as a share of the hair length.</summary>
    private const float HairLimit = 0.45f;
    private const float TailLimit = 0.55f; // radians, for the whole tail

    /// <param name="frames">One cycle without the repeated last frame, or the whole clip if it plays once. Changed in place.</param>
    public static void Apply(Anatomy a, IReadOnlyList<Pose> frames, float duration, float speed, bool loops)
    {
        var r = a.Recipe;
        if (r.FurSway <= 0.01f || a.Reptile || a.Spider || a.Swimmer) return; // a reptile moves its tail itself
        int count = frames.Count;
        float natural = MathF.Tau * 2.2f * MathF.Pow(r.Size, -0.4f); // small animals are quicker to settle
        var world = frames.Select(f => Motion.World(a, f)).ToArray();

        // The tail bends more towards its end, and its end answers more slowly.
        int hips = a["Hips"];
        var tailPoint = a.TailRoot + a.TailDirection * r.TailLength * 0.5f - a[hips];
        var root = world.Select(w => Vector3.Transform(tailPoint, w[hips])).ToArray();
        for (int i = 1; i <= a.TailBones; i++)
        {
            var lag = Trail(root, natural * (1.25f - 0.17f * i));
            float share = r.FurSway * (0.4f + 0.4f * i) / 4 / MathF.Max(r.TailLength, a.Bat ? 0.8f : 0.25f); // a bat's is held by the skin
            float limit = TailLimit / a.TailBones;
            for (int f = 0; f < count; f++)
            {
                float pitch = Soft((lag[f].Z * a.TailDirection.Y - lag[f].Y * a.TailDirection.Z) * share, limit), yaw = Soft(-lag[f].X * share, limit);
                ref var bone = ref frames[f].Rotations[a[$"Tail{i}"]];
                bone = Quaternion.Normalize(bone * Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch) * Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw));
            }
        }

        Vector3[] Trail(Vector3[] path, float frequency) => loops ? Respond(path, duration, frequency) : Follow(path, duration, frequency);

        float reach = r.SwingingHair * HairLimit;
        foreach (var (parent, fur) in a.FurBones)
        {
            var path = world.Select(w => Vector3.Transform(a[fur] - a[parent], w[parent])).ToArray();
            var lag = Trail(path, natural * 1.3f);
            for (int f = 0; f < count; f++)
            {
                float t = f / (float)count * MathF.Tau;
                var offset = lag[f] * r.FurSway * Gain;
                // Standing still there is a faint breeze; at speed the air pushes the hair back.
                if (!loops) { }
                else if (speed == 0) offset += new Vector3(MathF.Sin(t * 2 + a[fur].Z * 4), 0.3f * MathF.Sin(t * 3 + a[fur].Z * 3), 0.7f * MathF.Sin(t * 3 - a[fur].Z * 4)) * r.SwingingHair * 0.10f * r.FurSway;
                else offset.Z -= r.SwingingHair * 0.12f * r.FurSway * MathF.Min(1, speed / 3);
                float length = offset.Length();
                if (length > 1e-6f) offset *= Soft(length, reach) / length;
                Matrix4x4.Invert(world[f][parent], out var back);
                frames[f].Translations[fur] += Vector3.TransformNormal(offset, back);
            }
        }
    }

    /// <summary>Steps the same spring through a path that does not repeat, starting at rest and settled again by the end.</summary>
    private static Vector3[] Follow(Vector3[] path, float duration, float natural)
    {
        const int Steps = 16;
        var result = new Vector3[path.Length];
        float dt = duration / (path.Length - 1);
        Vector3 x = default, v = default;
        for (int f = 1; f < path.Length; f++)
        {
            var push = f < path.Length - 1 ? (path[f + 1] - 2 * path[f] + path[f - 1]) / (dt * dt) : default;
            for (int i = 0; i < Steps; i++)
            {
                v += (-push - 2 * Damping * natural * v - natural * natural * x) * (dt / Steps);
                x += v * (dt / Steps);
            }
            result[f] = x * MathF.Min(1, (path.Length - 1 - f) / (0.2f * path.Length));
        }
        return result;
    }

    /// <summary>Follows small values closely and never exceeds the limit.</summary>
    private static float Soft(float x, float limit) => limit * MathF.Tanh(x / limit);

    /// <summary>How far a weight on a spring trails the point it hangs from, for a path that repeats.</summary>
    /// <param name="natural">The spring's own frequency, in radians per second.</param>
    internal static Vector3[] Respond(Vector3[] path, float duration, float natural)
    {
        int count = path.Length;
        var result = new Vector3[count];
        for (int h = 1; h <= Math.Min(Harmonics, (count - 1) / 2); h++)
        {
            Vector3 cosine = default, sine = default;
            for (int f = 0; f < count; f++)
            {
                var (s, c) = MathF.SinCos(MathF.Tau * h * f / count);
                cosine += path[f] * c * 2 / count;
                sine += path[f] * s * 2 / count;
            }
            // x'' + 2·damping·natural·x' + natural²·x = -path''
            float w = MathF.Tau * h / duration, stiff = natural * natural - w * w, drag = 2 * Damping * natural * w;
            float scale = w * w / (stiff * stiff + drag * drag);
            var c2 = (cosine * stiff - sine * drag) * scale;
            var s2 = (sine * stiff + cosine * drag) * scale;
            for (int f = 0; f < count; f++)
            {
                var (s, c) = MathF.SinCos(MathF.Tau * h * f / count);
                result[f] += c2 * c + s2 * s;
            }
        }
        return result;
    }

}
