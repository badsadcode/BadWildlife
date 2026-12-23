using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Long hair: a mane that falls over one side of the neck, a forelock, and a full tail. Each lock is a bent strip that
/// follows the body's surface. They share the fur's texture and material, but unlike fur they are not mirrored.
/// </summary>
internal sealed class Hair(Anatomy a, Field field, Coat coat, Func<int, int> opposite)
{
    private const int Segments = 3;
    /// <summary>Where along a lock its joints sit. The first piece is short, to get over the crest.</summary>
    private static readonly float[] Steps = [0, 0.14f, 0.52f, 1];

    private readonly AnimalRecipe _r = a.Recipe;
    private readonly bool _textured = a.Recipe.Style == AnimalStyle.Stylized;

    public static bool Wanted(AnimalRecipe r) => r.ManeLength > 0.02f || r.TailHair > 0.02f;

    /// <summary>A solid lock ends in a point, which saves a triangle.</summary>
    public int TrianglesPerLock => _textured ? Segments * 2 : Segments * 2 - 1;

    private readonly record struct Knot(Vector3 Position, Vector3 Normal, uint Joints, Vector4 Weights);

    public void Grow(int locks, Func<float, (uint, Vector4)> tailWeights, List<Vertex> vertices, List<int> indices)
    {
        bool mane = _r.ManeLength > 0.02f, tail = _r.TailHair > 0.02f;
        int inTail = tail ? mane ? (int)(locks * 0.42f) : locks : 0, inMane = locks - inTail, inForelock = mane ? Math.Max(2, inMane / 9) : 0;
        inMane -= mane ? inForelock : 0;
        var rng = new Rng(Rng.Key(_r.Seed, 6000));
        float side = new Rng(Rng.Key(_r.Seed, 6001)).Value() < 0.5f ? 1 : -1;
        for (int i = 0; i < inMane; i++) Mane(i, inMane, side, rng, vertices, indices);
        for (int i = 0; i < inForelock; i++) Forelock(i, inForelock, side, rng, vertices, indices);
        for (int i = 0; i < inTail; i++) Tail(i, inTail, rng, tailWeights, vertices, indices);
    }

    private void Mane(int i, int count, float side, Rng rng, List<Vertex> vertices, List<int> indices)
    {
        // The line inside the neck that the crest is measured from: behind the ears, along the neck, onto the withers.
        Vector3 poll = a.Skull + a.HeadForward * _r.HeadSize * 0.25f, middle = Vector3.Lerp(a[a["Neck"]], a[a["Head"]], 0.45f), withers = new(0, 1 - _r.ChestDepth * 0.3f, a.ShoulderZ + 0.02f);
        float s = (i + 0.5f + rng.Signed() * 0.3f) / count;
        var center = Line(s);
        var along = Vector3.Normalize(Line(s + 0.05f) - Line(s - 0.05f));
        var up = Vector3.Normalize(new Vector3(0, -along.Z, along.Y));
        var crest = field.Surface(center, up);
        float length = _r.ManeLength * (0.78f + 0.22f * MathF.Sin(MathF.PI * MathF.Min(1, s * 1.15f + 0.12f))) * (0.82f + 0.30f * rng.Value()) * (1 - 0.5f * Coat.Smooth(0.72f, 1, s));
        float width = Vector3.Distance(poll, middle) * 2.2f / count * 2.7f;
        width = MathF.Max(0.015f, MathF.Min(MathF.Max(width, 0.03f), _r.ManeLength * 0.6f));
        // Two layers: the upper one hides the gaps of the lower.
        float clear = i % 2 == 0 ? 0.013f : 0.024f; // the simplified skin can bulge a little beyond the exact one
        clear *= 0.45f + 0.55f * Coat.Smooth(0, 0.12f, s) * Coat.Smooth(1, 0.70f, s); // no step where the mane starts and ends
        var flow = new Vector3(side * 0.75f, -1, 0) + along * (0.22f + 0.15f * rng.Signed());
        Lay(crest - Vector3.UnitX * side * 0.018f, flow, side, length, width, clear, 0.50f + 0.25f * rng.Value(), rng, vertices, indices);

        Vector3 Line(float t) => Vector3.Lerp(Vector3.Lerp(poll, middle, t), Vector3.Lerp(middle, withers, t), t);
    }

    private void Forelock(int i, int count, float side, Rng rng, List<Vertex> vertices, List<int> indices)
    {
        float across = count == 1 ? 0 : (i / (count - 1f) - 0.5f) * 2;
        var root = field.Surface(a.Skull, Vector3.Normalize(a.HeadUp - a.HeadForward * 0.55f)) + Vector3.UnitX * across * _r.HeadSize * 0.22f;
        var flow = a.HeadForward + Vector3.UnitX * (across * 0.22f + side * 0.10f);
        Lay(root, flow, 0, MathF.Min(_r.ManeLength * 0.75f, _r.HeadSize * 2.3f) * (0.8f + 0.3f * rng.Value()), _r.HeadSize * 0.42f, 0.008f + 0.007f * (i % 2), 0.4f, rng, vertices, indices);
    }

    /// <summary>Lays a lock over the skin, starting from a point on it.</summary>
    /// <param name="side">The side it must fall to, 1 or -1; 0 if it stays in the middle.</param>
    private void Lay(Vector3 root, Vector3 flow, float side, float length, float width, float clear, float loose, Rng rng, List<Vertex> vertices, List<int> indices)
    {
        Span<Knot> knots = stackalloc Knot[Segments + 1];
        var p = root;
        var n = Normal(p);
        for (int k = 0; k <= Segments; k++)
        {
            if (k > 0)
            {
                // In small steps, so that a long piece cannot cut through the curve of the neck.
                const int small = 5;
                float step = length * (Steps[k] - Steps[k - 1]) / small;
                for (int i = 0; i < small; i++)
                {
                    // On top of the crest the skin may still tilt the other way: first get across.
                    bool crossing = side != 0 && p.X * side < 0.015f;
                    var up = crossing ? Geo.SafeNormalize(n with { X = 0 }, Vector3.UnitY) : n;
                    var pull = crossing ? flow * 0.4f + Vector3.UnitX * side : flow;
                    p += Geo.SafeNormalize(pull - up * Vector3.Dot(pull, up), -Vector3.UnitY) * step;
                    n = Normal(p);
                    // Lower down it swings more and needs more room.
                    float gone = Steps[k - 1] + (Steps[k] - Steps[k - 1]) * (i + 1) / small;
                    float gap = Distance(p) - clear * (1.7f - 0.4f * MathF.Min(1, gone * 3));
                    // Hair rests on the skin where that carries it, and hangs free where the neck curves away.
                    if (gap < 0 || n.Y > 0) p -= n * gap;
                }
            }
            knots[k] = new Knot(k == 0 ? p - n * 0.008f : p, n, 0, default);
        }
        Strip(knots, width, loose, rng, vertices, indices);
    }

    private void Tail(int i, int count, Rng rng, Func<float, (uint, Vector4)> weights, List<Vertex> vertices, List<int> indices)
    {
        // The golden angle never lines up, so locks cover the tail evenly from every side.
        float start = 0.50f * MathF.Pow((i + rng.Value()) / count, 0.9f), angle = i * 2.39996f + rng.Signed() * 0.3f;
        float reach = (0.50f + 0.14f * rng.Value()) * (0.6f + 0.4f * _r.TailHair);
        float flare = 1.05f + 0.35f * _r.TailHair * rng.Value();
        Span<Knot> knots = stackalloc Knot[Segments + 1];
        for (int k = 0; k <= Segments; k++)
        {
            float t = start + reach * Steps[k];
            var axis = Vector3.Normalize(a.TailPoint(t + 0.05f) - a.TailPoint(t - 0.05f));
            var n = Vector3.UnitX * MathF.Cos(angle) + Vector3.Normalize(Vector3.Cross(axis, Vector3.UnitX)) * MathF.Sin(angle);
            float radius = a.TailRadius(MathF.Min(t, 1)) * (k == 0 ? 0.8f : 1 + (flare - 1) * MathF.Sin(MathF.PI * Steps[k] * 0.8f));
            var (joints, share) = weights(MathF.Min(t, 1));
            knots[k] = new Knot(a.TailPoint(t) + n * radius, n, joints, share);
        }
        Strip(knots, MathF.Max(0.03f, _r.TailThickness * MathF.Tau * 2.4f / MathF.Sqrt(count)), null, rng, vertices, indices);
    }

    /// <param name="loose">Set if the lock lies on the skin: each edge then follows the skin below it, so that locks spread with a stretching neck instead of parting.</param>
    private void Strip(ReadOnlySpan<Knot> knots, float width, float? loose, Rng rng, List<Vertex> vertices, List<int> indices)
    {
        int first = vertices.Count;
        int cell = (int)(rng.Next() % FurTexture.Cells);
        float left = cell % 2 * 0.5f, right = left + 0.5f, bottom = cell / 2;
        if (rng.Value() < 0.5f) (left, right) = (right, left);
        var color = coat.Hair * (0.82f + 0.36f * rng.Value());
        width *= 0.85f + 0.3f * rng.Value();
        for (int k = 0; k <= Segments; k++)
        {
            var (position, _, joints, weights) = knots[k];
            var direction = knots[Math.Min(k + 1, Segments)].Position - knots[Math.Max(k - 1, 0)].Position;
            var across = Geo.SafeNormalize(Vector3.Cross(direction, knots[k].Normal), Vector3.UnitZ);
            float v = bottom + (0.5f - bottom) * Steps[k];
            var c = Vector3.Clamp(color * (0.85f + 0.25f * Steps[k]) * (_textured ? 1 / FurTexture.Brightness : 1), default, Vector3.One);
            var light = Vector3.Normalize(knots[k].Normal + Vector3.UnitY * 0.25f);
            if (!_textured && k == Segments) { Add(0, 0); break; }
            float half = width / 2 * (_textured ? 1 : 1 - 0.45f * Steps[k]);
            Add(-half, left);
            Add(half, right);

            void Add(float offset, float u)
            {
                var p = position + across * offset;
                var (bones, shares) = loose is { } l ? Skin(p, l * Steps[k]) : (joints, weights);
                vertices.Add(new Vertex(p * _r.Size, light, c, bones, shares, _textured ? new Vector2(u, v) : default));
            }
        }
        for (int k = 0; k < Segments; k++)
        {
            int at = first + k * 2;
            Face(at, at + 1, _textured || k < Segments - 1 ? at + 3 : at + 2);
            if (_textured || k < Segments - 1) Face(at, at + 3, at + 2);
        }

        void Face(int x, int y, int z) { indices.Add(x); indices.Add(y); indices.Add(z); }
    }

    private readonly List<(MeshBuilder.Point A, MeshBuilder.Point B, MeshBuilder.Point C)> _skin = [];

    /// <summary>Offers one triangle of the left side of the finished body.</summary>
    public void AddSkin(MeshBuilder.Point x, MeshBuilder.Point y, MeshBuilder.Point z) => _skin.Add((x, y, z));

    /// <summary>
    /// The bones of the nearest spot on the finished skin, so that a lock bends exactly like the neck below it, with part
    /// of the weight handed to the bones that swing.
    /// </summary>
    private (uint, Vector4) Skin(Vector3 p, float loose)
    {
        var q = Left(p);
        float nearest = float.MaxValue;
        Vector3 share = default;
        int best = 0;
        for (int i = 0; i < _skin.Count; i++)
        {
            var (x, y, z) = _skin[i];
            var s = Geo.Closest(q, x.Position, y.Position, z.Position);
            float d = Vector3.DistanceSquared(q, x.Position * s.X + y.Position * s.Y + z.Position * s.Z);
            if (d < nearest) (nearest, share, best) = (d, s, i);
        }
        Span<float> blend = stackalloc float[a.Bones.Count];
        Take(_skin[best].A, share.X, blend);
        Take(_skin[best].B, share.Y, blend);
        Take(_skin[best].C, share.Z, blend);
        // A vertex has room for four bones. Only the strongest one shares with its swinging twin, or others would drop out.
        int main = -1;
        foreach (int bone in a.FurBones.Keys) if (main < 0 || blend[bone] > blend[main]) main = bone;
        if (main >= 0)
        {
            blend[a.FurBones[main]] = blend[main] * loose;
            blend[main] *= 1 - loose;
        }
        return Animal.Strongest(blend);

        void Take(MeshBuilder.Point v, float part, Span<float> into)
        {
            for (int k = 0; k < 4; k++)
            {
                int bone = (int)(v.Joints >> (k * 8) & 255);
                into[p.X < 0 ? opposite(bone) : bone] += v.Weights[k] * part;
            }
        }
    }

    private static Vector3 Left(Vector3 p) => p with { X = MathF.Abs(p.X) }; // the field only knows the left side
    private float Distance(Vector3 p) => field.Distance(Left(p));
    private Vector3 Normal(Vector3 p)
    {
        var n = field.Normal(Left(p));
        return p.X < 0 ? n with { X = -n.X } : n;
    }
}
