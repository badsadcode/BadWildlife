using System.Collections.Concurrent;
using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Turns the left half of a field into a dense mesh by marching tetrahedra. Its rim lies exactly on x = 0.</summary>
public static class Polygonizer
{
    private const int Block = 8;

    public static (List<Vector3> Vertices, List<int> Triangles) Build(Field field, float cell)
    {
        const float swell = 0.08f; // blending pulls the surface out beyond the shapes themselves
        var min = field.Min - new Vector3(swell);
        min.X = 0;
        var size = (field.Max + new Vector3(swell) - min) / cell;
        int bx = (int)(size.X / Block) + 1, by = (int)(size.Y / Block) + 1, bz = (int)(size.Z / Block) + 1;
        int nx = bx * Block + 1, ny = by * Block + 1, nz = bz * Block + 1;
        var values = new float[nx * ny * nz];
        var busy = new ConcurrentBag<int>();
        float reach = cell * Block * 0.5f * MathF.Sqrt(3) + swell;

        Parallel.For(0, bx * by * bz, b =>
        {
            int ox = b % bx * Block, oy = b / bx % by * Block, oz = b / bx / by * Block;
            float middle = field.Distance(min + new Vector3(ox + Block / 2, oy + Block / 2, oz + Block / 2) * cell);
            if (middle > reach) return;
            busy.Add(b);
        });
        var blocks = busy.Order().ToArray();
        // A block writes all its corner nodes. Neighbours share some and write the same value.
        Parallel.ForEach(blocks, b =>
        {
            int ox = b % bx * Block, oy = b / bx % by * Block, oz = b / bx / by * Block;
            for (int z = oz; z <= oz + Block; z++)
                for (int y = oy; y <= oy + Block; y++)
                    for (int x = ox; x <= ox + Block; x++)
                    {
                        float d = field.Distance(min + new Vector3(x, y, z) * cell);
                        values[(z * ny + y) * nx + x] = MathF.Abs(d) < 1e-7f ? 1e-7f : d;
                    }
        });

        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var edges = new Dictionary<long, int>();
        // Six tetrahedra per cube, each a path from corner 000 to 111. Neighbouring cubes agree on every shared face.
        int[] steps = [1, nx, nx * ny];
        int[][] orders = [[0, 1, 2], [1, 2, 0], [2, 0, 1], [0, 2, 1], [2, 1, 0], [1, 0, 2]]; // first three keep handedness
        Span<int> t = stackalloc int[4];
        Span<int> inside = stackalloc int[4];
        Span<int> outside = stackalloc int[4];
        foreach (int b in blocks)
        {
            int ox = b % bx * Block, oy = b / bx % by * Block, oz = b / bx / by * Block;
            for (int z = oz; z < oz + Block; z++)
                for (int y = oy; y < oy + Block; y++)
                    for (int x = ox; x < ox + Block; x++)
                    {
                        int origin = (z * ny + y) * nx + x;
                        foreach (var order in orders)
                        {
                            t[0] = origin;
                            for (int i = 0; i < 3; i++) t[i + 1] = t[i] + steps[order[i]];
                            int ins = 0, outs = 0;
                            for (int i = 0; i < 4; i++) if (values[t[i]] < 0) inside[ins++] = t[i]; else outside[outs++] = t[i];
                            if (ins is 0 or 4) continue;
                            if (ins == 1) Emit(Cut(inside[0], outside[0]), Cut(inside[0], outside[1]), Cut(inside[0], outside[2]), inside[0]);
                            else if (ins == 3) Emit(Cut(inside[0], outside[0]), Cut(inside[1], outside[0]), Cut(inside[2], outside[0]), inside[0]);
                            else
                            {
                                int p = Cut(inside[0], outside[0]), q = Cut(inside[0], outside[1]), r = Cut(inside[1], outside[1]), s = Cut(inside[1], outside[0]);
                                Emit(p, q, r, inside[0]);
                                Emit(p, r, s, inside[0]);
                            }
                        }
                    }
        }
        return (vertices, triangles);

        Vector3 Node(int n) => min + new Vector3(n % nx, n / nx % ny, n / nx / ny) * cell;

        int Cut(int a, int b)
        {
            if (a > b) (a, b) = (b, a);
            long key = (long)a * values.Length + b;
            if (edges.TryGetValue(key, out int v)) return v;
            float at = Math.Clamp(values[a] / (values[a] - values[b]), 0.04f, 0.96f);
            vertices.Add(Vector3.Lerp(Node(a), Node(b), at));
            return edges[key] = vertices.Count - 1;
        }

        // Turned so that the inside corner is behind it.
        void Emit(int a, int b, int c, int insideNode)
        {
            var normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
            if (Vector3.Dot(normal, vertices[a] - Node(insideNode)) < 0) (b, c) = (c, b);
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
        }
    }
}
