using System.Numerics;

namespace BadWildlife.Core;

/// <summary>The two lumps of a spider. Its legs are too thin to be melted on; they are built as tubes.</summary>
internal static class SpiderFlesh
{
    public static Field Build(Anatomy a)
    {
        var r = a.Recipe;
        var f = new Field(a.Bones.Count);
        int body = a["Hips"], abdomen = a["Abdomen"];
        float h = r.CarapaceHeight, w = r.CarapaceWidth, y = a[body].Y;

        // The shell: widest between the second and third legs, with the head as a step at its front.
        float back = h * 0.36f, front = h * (0.38f + 0.14f * r.HeadHigh), wide = a.HeadWidth / (2 * front);
        Vector3 rear = new(0, y, -0.5f + back), middle = new(0, y, -0.10f), neck = new(0, y + h * 0.02f, 0.14f), face = a.Skull with { Z = 0.5f - front };
        f.Add(Part.Head, rear, back, middle, h * 0.48f, w / h, 0.05f, body, body);
        f.Add(Part.Head, middle, h * 0.48f, neck, h * 0.46f, w / h * 0.94f, 0.10f, body, body);
        f.Add(Part.Head, neck + Vector3.UnitY * (face.Y - y) * 0.8f, front * 0.94f, face, front, wide, 0.09f, body, body);

        // The stalk, and an egg made of slices.
        f.Add(Part.Head, rear, 0.07f, a.AbdomenAt(0.12f), 0.08f, 1, 0.05f, body, abdomen);
        const int slices = 5;
        float flat = r.AbdomenWidth / r.AbdomenHeight;
        for (int i = 0; i < slices; i++)
        {
            float t0 = 0.14f + 0.72f * i / slices, t1 = 0.14f + 0.72f * (i + 1) / slices;
            f.Add(Part.Torso, Inside(t0), Round(t0), Inside(t1), Round(t1), flat, 0.05f, abdomen, abdomen);
        }
        f.Widen(MathF.Max(r.AbdomenWidth, w) * 0.5f + 0.1f);
        return f;

        // The balls at both ends must not stick out of the egg.
        float Round(float t) => MathF.Max(0.03f, a.AbdomenRadius(t) * 0.98f);
        Vector3 Inside(float t)
        {
            float room = Round(t) / r.AbdomenLength, from = MathF.Min(room * 0.95f, 0.45f), to = MathF.Max(1 - room * 0.95f, 0.45f);
            return a.AbdomenAt(Math.Clamp(t, from, to));
        }
    }
}
