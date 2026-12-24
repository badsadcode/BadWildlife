using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// A lion's mane as part of the body: a mass over crown, cheeks, jaw, neck and breast, with sculpted clumps on top. It gives
/// the silhouette on its own; the locks of <see cref="Hair"/> only refine it, and grow the same way as the clumps.
/// </summary>
internal static class ManeShape
{
    public static bool Wanted(AnimalRecipe r) => r.LionMane > 0.02f;

    /// <summary>A place around the head, in skull radii: to the side, up and ahead.</summary>
    private static Vector3 At(Anatomy a, float side, float up, float ahead) =>
        a.Skull + (Vector3.UnitX * side + a.HeadUp * up + a.HeadForward * ahead) * a.Recipe.HeadSize;

    /// <summary>Adds the mane to the flesh. Call it after everything it grows over.</summary>
    public static void Sculpt(Anatomy a, Field f)
    {
        var r = a.Recipe;
        int head = a["Head"], neck = a["Neck"], neck2 = a["Neck2"], chest = a["Chest"];
        float hs = r.HeadSize, full = r.ManeFullness, crown = r.ManeCrown, cheeks = r.ManeCheeks, bib = r.ManeChest;
        float grown = 0.55f + 0.45f * Coat.Smooth(0.02f, 0.2f, r.LionMane);

        // The mass: behind the face, over the crown, down the cheeks, along the neck and over the breast.
        f.Add(Part.Mane, At(a, 0, 0.25f, -0.62f), hs * (0.74f + 0.60f * full) * grown, At(a, 0, -0.15f, -1.0f), hs * (0.85f + 0.75f * full) * grown, 1.04f, 0.03f, head, head);
        f.Ball(Part.Mane, At(a, 0, 0.12f + 1.16f * crown, -0.52f), hs * (0.70f + 0.16f * full) * grown, 1.15f, 0.05f, head);
        f.Add(Part.Mane, At(a, 0.62f, 0.30f, -0.42f), hs * (0.18f + 0.80f * cheeks) * grown, At(a, 0.52f, -0.72f, -0.32f), hs * (0.20f + 0.82f * cheeks) * grown, 1, 0.05f, head, head);
        f.Add(Part.Mane, At(a, 0, -0.95f, -0.20f), hs * (0.36f + 0.30f * full) * grown, At(a, 0, -1.20f, -0.75f), hs * (0.68f + 0.34f * full) * grown, 1.35f, 0.05f, head, neck2);
        f.Add(Part.Mane, At(a, 0, -0.10f, -1.0f), hs * (0.85f + 0.75f * full) * grown, new(0, 1 - r.ChestDepth * 0.46f, a.ShoulderZ + 0.03f), r.ChestDepth * (0.40f + 0.24f * full), 1.0f, 0.06f, neck2, chest);
        f.Add(Part.Mane, At(a, 0, -1.2f, -0.65f), hs * (0.68f + 0.28f * full) * grown, new(0, 1 - r.ChestDepth * (0.66f + 0.34f * bib), a.ShoulderZ + 0.10f), r.ChestDepth * (0.28f + 0.10f * full), 1.45f, 0.06f, neck2, chest);

        // Clumps in rows, each row rooted under the one before it. They are placed on the mass as it is now, then all added.
        var rng = new Rng(Rng.Key(r.Seed, 6100));
        var clumps = new List<(Vector3 From, float Thick, Vector3 To, float Thin, int A, int B)>();
        for (int row = 0; row < 3; row++)
        {
            int count = 7 - row;
            for (int i = 0; i < count; i++)
            {
                float angle = (i + (row % 2 == 0 ? 0.1f : 0.55f) + rng.Signed() * 0.3f * r.ManeWild) / count * MathF.PI;
                var (sin, cos) = MathF.SinCos(MathF.Min(angle, MathF.PI));
                var center = At(a, 0.02f, -0.1f * row - (cos < 0 ? 0.35f * row : 0), -0.45f - 0.62f * row);
                var outward = Vector3.Normalize(Vector3.UnitX * MathF.Max(0.001f, sin) + a.HeadUp * cos + a.HeadForward * (row == 0 ? 0.25f : 0));
                var from = f.Surface(center, outward);
                if (Low(from)) continue;
                var n = f.Normal(from);
                float thick = hs * (0.24f + 0.10f * full) * (1 + 0.55f * r.ManeWild * rng.Signed()) * grown, length = hs * (0.95f + 0.25f * row) * (1 + 0.4f * r.ManeWild * rng.Signed());
                var to = from;
                for (int k = 0; k < 4; k++)
                {
                    var on = f.Normal(to);
                    var flow = Flow(a, to);
                    if (Low(to) || to.Z < a.ShoulderZ - r.ChestDepth * 0.12f) break; // nor along the back
                    to += Geo.SafeNormalize(flow - on * Vector3.Dot(flow, on), -Vector3.UnitY) * length / 4;
                    to -= on * f.Distance(to);
                }
                to = to with { X = MathF.Max(0, to.X) };
                int bone = row == 0 ? head : row == 1 ? neck2 : neck;
                clumps.Add((from - n * thick * 0.55f, thick, to + f.Normal(to) * thick * 0.18f, thick * 0.30f, bone, row == 0 ? bone : row == 1 ? neck : chest));
            }
        }
        foreach (var c in clumps) f.Add(Part.Mane, c.From, c.Thick, c.To, c.Thin, 1, 0.014f, c.A, c.B);

        bool Low(Vector3 p) => p.Y < 1 - r.ChestDepth * 0.72f && p.X > r.ChestWidth * 0.2f; // on the forelegs
    }

    /// <summary>Which way the hair grows: back over the crown, out and down at the cheeks, straight down below the jaw.</summary>
    public static Vector3 Flow(Anatomy a, Vector3 p)
    {
        var q = (p - a.Skull) / a.Recipe.HeadSize;
        float up = Vector3.Dot(q, a.HeadUp), ahead = Vector3.Dot(q, a.HeadForward), around = up / MathF.Max(0.2f, MathF.Sqrt(q.X * q.X + up * up));
        float top = Coat.Smooth(0.15f, 0.85f, around), low = Coat.Smooth(-0.25f, -0.85f, around), side = 1 - top - low, rim = Coat.Smooth(-0.9f, 0, ahead);
        var away = Vector3.UnitX * MathF.Sign(p.X);
        return top * (Vector3.Normalize(new Vector3(0, -0.15f, -1)) + away * 0.18f)
            + side * (away * (0.25f + 0.35f * rim) - Vector3.UnitY * 0.85f - Vector3.UnitZ * 0.55f)
            - low * new Vector3(0, 1, 0.12f);
    }
}
