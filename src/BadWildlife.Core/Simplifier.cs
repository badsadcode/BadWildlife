using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Collapses edges, cheapest first, until a triangle budget is met (Garland and Heckbert's quadrics).
/// Bone weights and colours count as part of the shape: joints keep enough edges to bend and markings keep their outline.
/// Outlines between differently marked triangles are held like folds, and a triangle never changes its marking.
/// Vertices on the mirror plane x = 0 stay on it.
/// </summary>
public sealed class Simplifier
{
    private const float ColorWeight = 0.030f, BoneWeight = 0.030f; // a full change of colour or bone hurts like an error this far off the surface
    /// <summary>How firmly outlines of markings stay in place.</summary>
    private const float OutlineWeight = 0.02f;
    private const float MinFlip = 0.15f;

    private readonly Vector3[] _position;
    private readonly Vector3[] _color;
    private readonly float[] _weights;
    private readonly int _bones;
    private readonly Quadric[] _quadric;
    private readonly float[] _area;
    private readonly bool[] _rim;
    private readonly int[] _version;
    private readonly List<int>[] _faces;
    private readonly int[] _triangles;
    private readonly byte[] _marks;
    private readonly PriorityQueue<(int A, int B, int VersionA, int VersionB), float> _queue = new();

    public int TriangleCount { get; private set; }

    /// <param name="care">How much an error counts at a place; 1 if left out.</param>
    /// <param name="weights">Bone shares, <paramref name="bones"/> per vertex.</param>
    public Simplifier(List<Vector3> vertices, List<int> triangles, Vector3[] colors, float[] weights, int bones, byte[] marks, Func<Vector3, float>? care = null)
    {
        _position = [.. vertices];
        _marks = marks;
        _triangles = [.. triangles];
        (_color, _weights, _bones) = ((Vector3[])colors.Clone(), (float[])weights.Clone(), bones);
        int n = _position.Length;
        _quadric = new Quadric[n];
        _area = new float[n];
        _version = new int[n];
        _rim = [.. _position.Select(p => p.X < 1e-6f)];
        _faces = new List<int>[n];
        for (int i = 0; i < n; i++) _faces[i] = new List<int>(8);
        TriangleCount = _triangles.Length / 3;
        for (int f = 0; f < TriangleCount; f++)
        {
            Vector3 a = _position[_triangles[f * 3]], b = _position[_triangles[f * 3 + 1]], c = _position[_triangles[f * 3 + 2]];
            var cross = Vector3.Cross(b - a, c - a);
            float area = cross.Length() / 2;
            for (int k = 0; k < 3; k++) _faces[_triangles[f * 3 + k]].Add(f);
            if (area < 1e-12f) continue;
            var q = Quadric.Plane(cross / (area * 2), a, area / 3 * (care?.Invoke(a) ?? 1));
            for (int k = 0; k < 3; k++) { _quadric[_triangles[f * 3 + k]].Add(q); _area[_triangles[f * 3 + k]] += area / 3; }
        }
        HoldOutlines();
        for (int f = 0; f < TriangleCount; f++)
            for (int k = 0; k < 3; k++)
            {
                int a = _triangles[f * 3 + k], b = _triangles[f * 3 + (k + 1) % 3];
                if (a < b || _rim[a] && _rim[b]) Push(a, b);
            }
    }

    /// <summary>Adds planes that stand upright on the surface along every outline, so moving a point across the line costs like moving it off the surface.</summary>
    private void HoldOutlines()
    {
        var edges = new Dictionary<(int, int), int>();
        for (int f = 0; f < TriangleCount; f++)
            for (int k = 0; k < 3; k++)
            {
                int a = _triangles[f * 3 + k], b = _triangles[f * 3 + (k + 1) % 3];
                if (!edges.Remove((b, a), out int g)) { edges[(a, b)] = f; continue; }
                if (_marks[f] == _marks[g]) continue;
                var along = _position[b] - _position[a];
                var upright = Vector3.Cross(along, Normal(f) + Normal(g));
                if (upright.LengthSquared() < 1e-14f) continue;
                var q = Quadric.Plane(Vector3.Normalize(upright), _position[a], along.Length() * OutlineWeight);
                _quadric[a].Add(q);
                _quadric[b].Add(q);
            }

        Vector3 Normal(int f)
        {
            var n = Vector3.Cross(_position[_triangles[f * 3 + 1]] - _position[_triangles[f * 3]], _position[_triangles[f * 3 + 2]] - _position[_triangles[f * 3]]);
            return n.LengthSquared() > 1e-16f ? Vector3.Normalize(n) : default;
        }
    }

    /// <summary>Stops early only if nothing more can go without tearing or folding the surface.</summary>
    public void Reduce(int target)
    {
        while (TriangleCount > target && _queue.TryDequeue(out var e, out _))
        {
            if (_version[e.A] != e.VersionA || _version[e.B] != e.VersionB) continue;
            Collapse(e.A, e.B);
        }
    }

    public (Vector3[] Positions, float[] Weights, int[] Triangles, byte[] Marks) Snapshot()
    {
        var map = new int[_position.Length];
        Array.Fill(map, -1);
        var positions = new List<Vector3>();
        var weights = new List<float>();
        var triangles = new List<int>();
        var marks = new List<byte>();
        for (int f = 0; f < _triangles.Length / 3; f++)
        {
            if (_triangles[f * 3] < 0) continue;
            marks.Add(_marks[f]);
            for (int k = 0; k < 3; k++)
            {
                int v = _triangles[f * 3 + k];
                if (map[v] < 0)
                {
                    map[v] = positions.Count;
                    positions.Add(_position[v]);
                    weights.AddRange(_weights.AsSpan(v * _bones, _bones));
                }
                triangles.Add(map[v]);
            }
        }
        return ([.. positions], [.. weights], [.. triangles], [.. marks]);
    }

    private void Push(int a, int b)
    {
        var (_, _, cost) = Best(a, b);
        _queue.Enqueue((a, b, _version[a], _version[b]), cost);
    }

    private (Vector3 Position, float T, float Cost) Best(int a, int b)
    {
        var q = _quadric[a];
        q.Add(_quadric[b]);
        Vector3 pa = _position[a], pb = _position[b], edge = pb - pa;
        float length = edge.LengthSquared();
        bool rim = _rim[a] || _rim[b];
        Vector3 best;
        double error;
        if (q.Solve(rim, out var solved) && solved.X >= 0 && Vector3.DistanceSquared(solved, (pa + pb) / 2) < length * 0.75f) (best, error) = (solved, q.Error(solved));
        else
        {
            (best, error) = (default, double.MaxValue);
            foreach (var p in new[] { (pa + pb) / 2, pa, pb })
            {
                var candidate = rim ? p with { X = 0 } : p;
                double e = q.Error(candidate);
                if (e < error) (best, error) = (candidate, e);
            }
        }
        float bones = 0;
        for (int i = 0; i < _bones; i++) { float d = _weights[a * _bones + i] - _weights[b * _bones + i]; bones += d * d; }
        float shared = MathF.Min(_area[a], _area[b]);
        float looks = (Vector3.DistanceSquared(_color[a], _color[b]) * ColorWeight * ColorWeight + bones * BoneWeight * BoneWeight) * shared;
        float t = length < 1e-14f ? 0.5f : Math.Clamp(Vector3.Dot(best - pa, edge) / length, 0, 1);
        return (best, t, (float)Math.Max(error, 0) + looks + length * shared * 1e-5f);
    }

    private void Collapse(int a, int b)
    {
        var fa = _faces[a];
        var fb = _faces[b];
        // Two triangles may share the edge, or one on the rim. Anything else would pinch the surface.
        int common = 0;
        foreach (int f in fa) if (Has(f, b)) common++;
        if (common == 0) return;
        if (_rim[a] && _rim[b] && common != 1) return;
        var around = new HashSet<int>();
        foreach (int f in fa) for (int k = 0; k < 3; k++) around.Add(_triangles[f * 3 + k]);
        int neighbours = 0;
        var seen = new HashSet<int>();
        foreach (int f in fb)
            for (int k = 0; k < 3; k++)
            {
                int v = _triangles[f * 3 + k];
                if (v != a && v != b && seen.Add(v) && around.Contains(v)) neighbours++;
            }
        if (neighbours != common) return;

        var (target, t, _) = Best(a, b);
        if (Folds(fa, a, b, target) || Folds(fb, b, a, target)) return;
        if ((_rim[a] || _rim[b]) && Kinks(a, b, target)) return;

        _position[a] = target;
        _quadric[a].Add(_quadric[b]);
        _area[a] += _area[b];
        _rim[a] |= _rim[b];
        _color[a] = Vector3.Lerp(_color[a], _color[b], t);
        for (int i = 0; i < _bones; i++) _weights[a * _bones + i] += (_weights[b * _bones + i] - _weights[a * _bones + i]) * t;
        _version[a]++;
        _version[b] = -1;
        foreach (int f in fb)
        {
            if (Has(f, a))
            {
                for (int k = 0; k < 3; k++) { int v = _triangles[f * 3 + k]; if (v != b) _faces[v].Remove(f); }
                _triangles[f * 3] = -1;
                TriangleCount--;
                continue;
            }
            for (int k = 0; k < 3; k++) if (_triangles[f * 3 + k] == b) _triangles[f * 3 + k] = a;
            fa.Add(f);
        }
        fb.Clear();
        seen.Clear();
        foreach (int f in fa) for (int k = 0; k < 3; k++) { int v = _triangles[f * 3 + k]; if (v != a && seen.Add(v)) Push(a, v); }
    }

    private bool Has(int face, int vertex) => _triangles[face * 3] == vertex || _triangles[face * 3 + 1] == vertex || _triangles[face * 3 + 2] == vertex;

    private bool Folds(List<int> faces, int moving, int other, Vector3 target)
    {
        foreach (int f in faces)
        {
            if (Has(f, other)) continue;
            int k = _triangles[f * 3] == moving ? 0 : _triangles[f * 3 + 1] == moving ? 1 : 2;
            Vector3 p = _position[_triangles[f * 3 + (k + 1) % 3]], q = _position[_triangles[f * 3 + (k + 2) % 3]];
            var before = Vector3.Cross(p - _position[moving], q - _position[moving]);
            var after = Vector3.Cross(p - target, q - target);
            float lb = before.Length(), la = after.Length();
            if (la < 1e-10f) return true;
            if (lb > 1e-10f && Vector3.Dot(before, after) < MinFlip * lb * la) return true;
        }
        return false;
    }

    /// <summary>Whether the outline on the mirror plane would double back on itself, which no single triangle can tell.</summary>
    private bool Kinks(int a, int b, Vector3 target)
    {
        Span<Vector3> ends = stackalloc Vector3[2];
        int count = 0;
        foreach (int from in (ReadOnlySpan<int>)[a, b])
            foreach (int f in _faces[from])
                for (int k = 0; k < 3; k++)
                {
                    int v = _triangles[f * 3 + k];
                    if (v == a || v == b || !_rim[v] || !_rim[from] || Shared(from, v) != 1) continue;
                    if (count == 2) return false;
                    ends[count++] = _position[v] - target;
                }
        return count == 2 && Vector3.Dot(ends[0], ends[1]) > 0.3f * ends[0].Length() * ends[1].Length();
    }

    private int Shared(int a, int b)
    {
        int count = 0;
        foreach (int f in _faces[a]) if (Has(f, b)) count++;
        return count;
    }

    /// <summary>Sum of squared distances to a set of planes.</summary>
    private struct Quadric
    {
        private double _xx, _xy, _xz, _xw, _yy, _yz, _yw, _zz, _zw, _ww;

        public static Quadric Plane(Vector3 n, Vector3 point, double weight)
        {
            double a = n.X, b = n.Y, c = n.Z, d = -(a * point.X + b * point.Y + c * point.Z);
            return new Quadric
            {
                _xx = a * a * weight, _xy = a * b * weight, _xz = a * c * weight, _xw = a * d * weight, _yy = b * b * weight,
                _yz = b * c * weight, _yw = b * d * weight, _zz = c * c * weight, _zw = c * d * weight, _ww = d * d * weight,
            };
        }

        public void Add(in Quadric q)
        {
            _xx += q._xx; _xy += q._xy; _xz += q._xz; _xw += q._xw; _yy += q._yy;
            _yz += q._yz; _yw += q._yw; _zz += q._zz; _zw += q._zw; _ww += q._ww;
        }

        public readonly double Error(Vector3 p)
        {
            double x = p.X, y = p.Y, z = p.Z;
            return x * x * _xx + 2 * x * y * _xy + 2 * x * z * _xz + 2 * x * _xw + y * y * _yy + 2 * y * z * _yz + 2 * y * _yw + z * z * _zz + 2 * z * _zw + _ww;
        }

        /// <summary>The point with the smallest error, on the plane x = 0 if asked. False where the surface is too flat to have one.</summary>
        public readonly bool Solve(bool rim, out Vector3 best)
        {
            best = default;
            double m = _yy * _zz - _yz * _yz, scale = _xx + _yy + _zz;
            if (rim)
            {
                if (m < 1e-4 * scale * scale) return false;
                best = new Vector3(0, (float)((_yz * _zw - _zz * _yw) / m), (float)((_yz * _yw - _yy * _zw) / m));
                return true;
            }
            double c01 = _xz * _yz - _xy * _zz, c02 = _xy * _yz - _xz * _yy;
            double det = _xx * m + _xy * c01 + _xz * c02;
            if (det < 1e-5 * scale * scale * scale) return false;
            double c11 = _xx * _zz - _xz * _xz, c12 = _xy * _xz - _xx * _yz, c22 = _xx * _yy - _xy * _xy;
            best = new Vector3((float)(-(m * _xw + c01 * _yw + c02 * _zw) / det), (float)(-(c01 * _xw + c11 * _yw + c12 * _zw) / det), (float)(-(c02 * _xw + c12 * _yw + c22 * _zw) / det));
            return true;
        }
    }
}
