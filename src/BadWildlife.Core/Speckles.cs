using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Pale feather tips scattered over a bird, or coloured scales on a turtle's skin. Each is a small kite of two triangles lying on a face of the finished mesh,
/// which keeps it sharp, lets it cross from body to wing, and costs less than cutting dots into the body.
/// </summary>
internal static class Speckles
{
    private const float Lift = 0.005f;
    private const int Tries = 10;

    public static int Plan(AnimalRecipe r, int budget) => r.Body == BodyKind.Bird ? (int)(r.Speckles * MathF.Min(110, budget * 0.085f)) : r.Body == BodyKind.Reptile && r.Shell > 0.02f ? (int)(r.Speckles * MathF.Min(60, budget * 0.030f)) : 0;

    public static void Scatter(MeshBuilder mesh, Anatomy a, int count, float size, Vector3 color)
    {
        if (count == 0) return;
        int[] left = a.Turtle ? [] : [a["WingL"], a.Find("HandL")], right = a.Turtle ? [] : [a["WingR"], a.Find("HandR")];
        int[] plain = a.Turtle ? [.. a.Legs.SelectMany(l => new[] { l.Upper, l.Lower, l.Shank }), .. Enumerable.Range(0, a.NeckBones).Select(i => a[a.NeckBone(i)]), a["Head"]] : [a["Hips"], a.Find("Keel"), a["Neck"], a["Neck2"]];
        if (a.Turtle) size *= 0.75f;
        var faces = new List<(int A, int B, int C, float Sum)>();
        var wings = new List<(Vector3 A, Vector3 B, Vector3 C)>();
        float total = 0;
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            var (ia, ib, ic) = mesh.Corners(i);
            MeshBuilder.Point p = mesh[ia], q = mesh[ib], s = mesh[ic];
            var cross = Vector3.Cross(q.Position - p.Position, s.Position - p.Position);
            float area = cross.Length() / 2;
            if (area < size * size * 0.6f) continue;
            if (a.Turtle && Hidden((p.Position + q.Position + s.Position) / 3)) continue;
            int bone = Main(p);
            bool wing = left.Contains(bone) || right.Contains(bone);
            if (wing) wings.Add((p.Position, q.Position, s.Position));
            // Only the outside of a wing, and no speckles on the face or under the belly.
            if (wing ? cross.X * (left.Contains(bone) ? 1 : -1) < area * 0.5f : !plain.Contains(bone) || !plain.Contains(Main(q)) || !plain.Contains(Main(s)) || cross.Y < -area * 1.5f) continue;
            faces.Add((ia, ib, ic, total += area));
        }
        if (faces.Count == 0) return;
        var rng = new Rng(Rng.Key(a.Recipe.Seed, 911));
        var taken = new List<Vector3>();
        for (int n = 0; n < count; n++)
        {
            // Of a few random spots, the one with the most room.
            (int Face, float U, float V, float Fit, Vector3 At) best = default;
            float room = -1;
            for (int k = 0; k < Tries || room < 0 && k < Tries * 20; k++)
            {
                float at = rng.Value() * total, u = rng.Value(), v = rng.Value();
                if (u + v > 1) (u, v) = (1 - u, 1 - v);
                int face = 0;
                while (face < faces.Count - 1 && faces[face].Sum < at) face++;
                Vector3 p = mesh[faces[face].A].Position, q = mesh[faces[face].B].Position, s = mesh[faces[face].C].Position;
                var center = p + (q - p) * u + (s - p) * v;
                float fit = MathF.Min(1, MathF.Min(Edge(center, p, q), MathF.Min(Edge(center, q, s), Edge(center, s, p))) / size);
                if (fit < 0.55f) continue;
                float space = taken.Count == 0 ? 1 : taken.Min(t => Vector3.DistanceSquared(t, center));
                if (space <= room) continue;
                var normal = Vector3.Normalize(Vector3.Cross(q - p, s - p));
                int bone = Main(mesh[faces[face].A]);
                if (!left.Contains(bone) && !right.Contains(bone) && wings.Any(w => Hits(center, normal, w))) continue;
                (best, room) = ((face, u, v, fit, center), space);
            }
            if (room < 0) continue;
            taken.Add(best.At);
            Kite(best.Face, best.At, size * best.Fit);
        }

        bool Hidden(Vector3 at) => new Vector2(at.X / a.ShellSize.Wide, at.Z / a.ShellSize.Long).Length() < 0.80f;

        void Kite(int face, Vector3 center, float half)
        {
            MeshBuilder.Point p = mesh[faces[face].A], q = mesh[faces[face].B], s = mesh[faces[face].C];
            var normal = Vector3.Normalize(Vector3.Cross(q.Position - p.Position, s.Position - p.Position));
            // Feathers point backwards and a little down.
            var along = Geo.SafeNormalize(new Vector3(0, -0.35f, -1) - normal * Vector3.Dot(new Vector3(0, -0.35f, -1), normal), Vector3.UnitY);
            var across = Vector3.Cross(normal, along);
            int tip = Corner(along), one = Corner(across * 0.75f + along * 0.1f), back = Corner(along * -0.7f), two = Corner(across * -0.75f + along * 0.1f);
            mesh.Triangle(tip, one, back);
            mesh.Triangle(tip, back, two);

            // Moves exactly like the face below it.
            int Corner(Vector3 offset)
            {
                var at = center + offset * half;
                var share = Geo.Closest(at, p.Position, q.Position, s.Position);
                Span<float> bones = stackalloc float[a.Bones.Count];
                bones.Clear();
                for (int k = 0; k < 4; k++)
                {
                    bones[(int)(p.Joints >> (k * 8) & 255)] += p.Weights[k] * share.X;
                    bones[(int)(q.Joints >> (k * 8) & 255)] += q.Weights[k] * share.Y;
                    bones[(int)(s.Joints >> (k * 8) & 255)] += s.Weights[k] * share.Z;
                }
                var (joints, weights) = Animal.Strongest(bones);
                var smooth = Geo.SafeNormalize(p.Normal * share.X + q.Normal * share.Y + s.Normal * share.Z, normal);
                return mesh.Add(new(at + normal * Lift, smooth, color, joints, weights));
            }
        }
    }

    private static int Main(MeshBuilder.Point p)
    {
        int best = 0;
        for (int k = 1; k < 4; k++) if (p.Weights[k] > p.Weights[best]) best = k;
        return (int)(p.Joints >> (best * 8) & 255);
    }

    private static float Edge(Vector3 p, Vector3 a, Vector3 b) => Vector3.Cross(p - a, b - a).Length() / MathF.Max((b - a).Length(), 1e-6f);

    private static bool Hits(Vector3 from, Vector3 direction, (Vector3 A, Vector3 B, Vector3 C) t)
    {
        Vector3 ab = t.B - t.A, ac = t.C - t.A, h = Vector3.Cross(direction, ac), s = from - t.A;
        float d = Vector3.Dot(ab, h);
        if (MathF.Abs(d) < 1e-9f) return false;
        float u = Vector3.Dot(s, h) / d;
        var q = Vector3.Cross(s, ab);
        float v = Vector3.Dot(direction, q) / d, far = Vector3.Dot(ac, q) / d;
        return u >= 0 && v >= 0 && u + v <= 1 && far > 0 && far < 0.3f;
    }
}
