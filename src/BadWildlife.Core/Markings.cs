using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Cuts the outlines of stripes, patches and nets into the fine mesh. Every triangle is then wholly inside or outside a
/// marking, and the simplifier can treat the outline as an edge of the shape. That is how sharp markings do without a texture.
/// </summary>
internal static class Markings
{
    /// <summary>An outline this near to a corner, as a share of the edge, goes through the corner, so no slivers appear.</summary>
    private const float Snap = 0.2f;

    /// <summary>Added for the border of a marking, and for the marking itself.</summary>
    public const byte Border = 4;

    /// <returns>For each triangle: 1 if marked on the left side of the animal, plus 2 if marked on the right.</returns>
    public static byte[] Cut(List<Vector3> vertices, List<int> triangles, Field field, Coat coat, int bones, int parts)
    {
        var marks = new List<byte>(new byte[triangles.Count / 3]);
        if (!coat.Marked) return [.. marks];
        Split(vertices, triangles, marks, Values(false), 1);
        if (coat.Lopsided) Split(vertices, triangles, marks, Values(true), 2);
        else for (int i = 0; i < marks.Count; i++) marks[i] *= 3;
        if (coat.Edged) Split(vertices, triangles, marks, [.. Values(false).Select(v => v + coat.Edge)], Border);
        return [.. marks];

        List<float> Values(bool right)
        {
            var values = new float[vertices.Count];
            Parallel.For(0, values.Length, () => (new float[bones], new float[parts]), (i, _, buffer) =>
            {
                field.Describe(vertices[i], buffer.Item1, buffer.Item2);
                values[i] = coat.Mark(vertices[i], buffer.Item2, right);
                return buffer;
            }, _ => { });
            return [.. values];
        }
    }

    private static void Split(List<Vector3> vertices, List<int> triangles, List<byte> marks, List<float> values, byte bit)
    {
        var on = new HashSet<int>();
        for (int i = 0; i < triangles.Count; i++)
        {
            int a = triangles[i], b = triangles[i % 3 == 2 ? i - 2 : i + 1];
            if (values[a] > 0 == values[b] > 0) continue;
            float t = values[a] / (values[a] - values[b]);
            if (t < Snap) on.Add(a); else if (t > 1 - Snap) on.Add(b);
        }
        foreach (int i in on) values[i] = 0;

        byte before = 0;
        var cuts = new Dictionary<(int, int), int>();
        int count = marks.Count;
        for (int f = 0; f < count; f++)
        {
            int a = triangles[f * 3], b = triangles[f * 3 + 1], c = triangles[f * 3 + 2];
            // Turn the triangle until the corner that is alone on its side comes first.
            for (int turn = 0; turn < 2 && !Alone(a, b, c); turn++) (a, b, c) = (b, c, a);
            bool ab = Crosses(a, b), ac = Crosses(a, c);
            if (ab && ac)
            {
                int p = Cross(a, b), q = Cross(a, c);
                Set(f, a, p, q, values[a] > 0);
                Add(p, b, c, values[a] <= 0);
                Add(p, c, q, values[a] <= 0);
            }
            else if (ab)
            {
                int p = Cross(a, b);
                Set(f, a, p, c, values[a] > 0);
                Add(p, b, c, values[a] <= 0);
            }
            else if (ac)
            {
                int q = Cross(a, c);
                Set(f, a, b, q, values[a] > 0);
                Add(q, b, c, values[a] <= 0);
            }
            else if (values[a] + values[b] + values[c] > 0) marks[f] |= bit;
        }

        bool Crosses(int x, int y) => values[x] * values[y] < 0;
        bool Alone(int x, int y, int z) => (Crosses(x, y) || Crosses(x, z)) && !Crosses(y, z);

        int Cross(int x, int y)
        {
            var key = x < y ? (x, y) : (y, x);
            if (cuts.TryGetValue(key, out int at)) return at;
            float t = values[key.Item1] / (values[key.Item1] - values[key.Item2]);
            vertices.Add(Vector3.Lerp(vertices[key.Item1], vertices[key.Item2], t));
            values.Add(0);
            return cuts[key] = vertices.Count - 1;
        }

        void Set(int f, int x, int y, int z, bool inside)
        {
            (triangles[f * 3], triangles[f * 3 + 1], triangles[f * 3 + 2]) = (x, y, z);
            before = marks[f];
            if (inside) marks[f] |= bit;
        }

        void Add(int x, int y, int z, bool inside)
        {
            triangles.AddRange([x, y, z]);
            marks.Add(inside ? (byte)(before | bit) : before);
        }
    }
}
