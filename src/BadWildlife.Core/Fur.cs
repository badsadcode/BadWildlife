using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Tufts of longer hair: flat cards rooted in the skin, coloured and lit like the skin below so that they blend in.
/// "Shingles" lie along the fur's direction and cover an area; "fins" stand on the animal's outline, where shingles are seen edge-on.
/// Tufts are one-sided: a fin's mirrored twin shows its other side, and nothing is ever lit from behind.
/// </summary>
internal sealed class Fur
{
    /// <summary>The place a tuft can grow from.</summary>
    /// <param name="Flow">Direction of the hair along the skin.</param>
    /// <param name="Opposite">Colour of the same place on the right side.</param>
    /// <param name="Weight">Relative density, 0 to 1. Hair is shorter where it is sparse.</param>
    private readonly record struct Root(Vector3 Position, Vector3 Normal, Vector3 Flow, Vector3 Color, Vector3 Opposite, uint Joints, Vector4 Weights, float Weight, bool Crest);

    private const int CandidatesPerTuft = 14;
    private readonly Anatomy _a;
    private readonly AnimalRecipe _r;
    private readonly Coat _coat;
    private readonly Field _field;
    private readonly bool _textured;
    private readonly List<Root> _roots = [];
    private float _area;
    private readonly Hair _hair;
    /// <summary>Triangles set aside for the locks of a mane or tail.</summary>
    private int _locks;

    /// <summary>A textured card needs a rectangle; a solid tuft is a single pointed triangle.</summary>
    private int TrianglesPerTuft => _textured ? 2 : 1;

    /// <param name="opposite">Finds the same bone on the other side.</param>
    public Fur(Anatomy anatomy, Field field, Coat coat, Func<int, int> opposite)
    {
        (_a, _r, _field, _coat) = (anatomy, anatomy.Recipe, field, coat);
        _textured = _r.Style == AnimalStyle.Stylized;
        _hair = new Hair(anatomy, field, coat, opposite);
    }

    /// <summary>Triangles that will be used out of a budget, for both sides of the animal together.</summary>
    public int Plan(int budget)
    {
        bool any = _r.FurLength > 0.005f && MathF.Max(MathF.Max(_r.NeckFur, _r.BackFur), MathF.Max(MathF.Max(_r.BellyFur, _r.BodyFur), MathF.Max(MathF.Max(_r.TailFur, _r.LegFur), _r.NeckCrest))) > 0.02f;
        int total = (int)(budget * _r.FurShare);
        _locks = Hair.Wanted(_r) ? (any ? _r.LionMane > 0.02f ? total * 5 / 6 : total * 3 / 5 : total) / _hair.TrianglesPerLock : 0;
        if (_locks < 8) _locks = 0;
        int locks = _locks * _hair.TrianglesPerLock, tufts = any ? (total - locks) / (2 * TrianglesPerTuft) : 0;
        return (tufts < 6 ? 0 : tufts * 2 * TrianglesPerTuft) + locks;
    }

    /// <summary>Offers one triangle of the left side of the body. Tufts are rooted on the real mesh, so they move exactly with it.</summary>
    public void AddSkin(MeshBuilder.Point a, MeshBuilder.Point b, MeshBuilder.Point c, (Vector3 A, Vector3 B, Vector3 C) right, int bones)
    {
        if (_locks > 0) _hair.AddSkin(a, b, c);
        const float spacing = 0.022f;
        float area = Vector3.Cross(b.Position - a.Position, c.Position - a.Position).Length() / 2;
        var rng = new Rng(Rng.Key(_r.Seed, 9000 + _roots.Count * 31 + (int)(a.Position.Z * 4096) * 7 + (int)(b.Position.Y * 4096)));
        int count = (int)(area / (spacing * spacing) + rng.Value());
        Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
        Span<float> unused = stackalloc float[bones], blend = stackalloc float[bones];
        for (int i = 0; i < count; i++)
        {
            float u = rng.Value(), v = rng.Value();
            if (u + v > 1) (u, v) = (1 - u, 1 - v);
            float w = 1 - u - v;
            var p = a.Position * w + b.Position * u + c.Position * v;
            var n = Geo.SafeNormalize(a.Normal * w + b.Normal * u + c.Normal * v, Vector3.UnitY);
            _field.Describe(p, unused, parts);
            var (weight, crest) = Density(p, n, parts);
            if (weight < 0.04f) continue;
            blend.Clear();
            for (int k = 0; k < 4; k++)
            {
                blend[Joint(a, k)] += a.Weights[k] * w;
                blend[Joint(b, k)] += b.Weights[k] * u;
                blend[Joint(c, k)] += c.Weights[k] * v;
            }
            var (joints, weights) = Animal.Strongest(blend);
            _roots.Add(new Root(p, n, Along(Flow(n, parts), n), a.Color * w + b.Color * u + c.Color * v, right.A * w + right.B * u + right.C * v, joints, weights, weight, crest));
            _area += spacing * spacing * weight;
        }
        static int Joint(MeshBuilder.Point p, int k) => (int)(p.Joints >> (k * 8) & 255);
    }

    public void AddTail(Func<float, TailChain, (uint, Vector4)> weights)
    {
        if (_r.TailFur <= 0.02f) return;
        const int steps = 26, around = 14;
        var rng = new Rng(Rng.Key(_r.Seed, 8000));
        foreach (var tail in _a.Tails)
        for (int i = 0; i < steps; i++)
            for (int k = 0; k < around; k++)
            {
                float t = (i + rng.Value()) / steps, angle = (k + rng.Value()) / around * MathF.PI - MathF.PI / 2; // left half
                if (tail.Mirrored) angle *= 2; // its twin is the other half
                var axis = Vector3.Normalize(_a.TailPoint(t + 0.05f, tail) - _a.TailPoint(t - 0.05f, tail));
                var right = tail.Central ? Vector3.UnitX : Vector3.Transform(Vector3.UnitX, tail.Turn);
                var up = Vector3.Cross(axis, right);
                var n = right * MathF.Cos(angle) + up * MathF.Sin(angle);
                float radius = _a.TailRadius(t);
                var (joints, shares) = weights(t, tail);
                float weight = _r.TailFur * Coat.Smooth(_r.TailFurStart - 0.05f, _r.TailFurStart + 0.25f * (1 - _r.TailFurStart), t);
                var color = _coat.Tail(t, n.Y);
                _roots.Add(new Root(_a.TailPoint(t, tail) + n * radius * 0.82f, n, axis, color, color, joints, shares, weight, false));
                _area += radius * (tail.Mirrored ? 2 : 1) * MathF.PI / around * _r.TailLength / steps * weight;
            }
    }

    /// <summary>Hair on a thin limb that is not part of the flesh, pointing along it.</summary>
    public void AddLimb(MeshBuilder.Point a, MeshBuilder.Point b, MeshBuilder.Point c, Vector3 along)
    {
        if (_r.LegFur < 0.04f) return;
        const float spacing = 0.022f;
        float area = Vector3.Cross(b.Position - a.Position, c.Position - a.Position).Length() / 2;
        var rng = new Rng(Rng.Key(_r.Seed, 9500 + _roots.Count));
        for (int i = (int)(area / (spacing * spacing) + rng.Value()); i > 0; i--)
        {
            float u = rng.Value(), v = rng.Value();
            if (u + v > 1) (u, v) = (1 - u, 1 - v);
            float w = 1 - u - v;
            var n = Geo.SafeNormalize(a.Normal * w + b.Normal * u + c.Normal * v, Vector3.UnitY);
            var (joints, weights) = Mix(a, w, b, u, c, v);
            var color = a.Color * w + b.Color * u + c.Color * v;
            _roots.Add(new Root(a.Position * w + b.Position * u + c.Position * v, n, Along(along, n), color, color, joints, weights, _r.LegFur, false));
            _area += spacing * spacing * _r.LegFur;
        }

        // Near a knee the corners follow different bones, and hair between them follows all of those.
        static (uint, Vector4) Mix(in MeshBuilder.Point a, float wa, in MeshBuilder.Point b, float wb, in MeshBuilder.Point c, float wc)
        {
            Span<float> share = stackalloc float[256];
            share.Clear();
            foreach (var (p, w) in new[] { (a, wa), (b, wb), (c, wc) })
                for (int k = 0; k < 4; k++) share[(int)(p.Joints >> (k * 8) & 255)] += p.Weights[k] * w;
            uint joints = 0;
            var weights = Vector4.Zero;
            for (int k = 0; k < 4; k++)
            {
                int best = 0;
                for (int i = 1; i < 256; i++) if (share[i] > share[best]) best = i;
                if (share[best] < 0.01f) break;
                joints |= (uint)best << (k * 8);
                weights[k] = share[best];
                share[best] = 0;
            }
            return (joints, weights / (weights.X + weights.Y + weights.Z + weights.W));
        }
    }

    /// <summary>Where the longer hair grows.</summary>
    private (float Weight, bool Crest) Density(Vector3 p, Vector3 n, ReadOnlySpan<float> parts)
    {
        float torso = parts[(int)Part.Torso], neck = parts[(int)Part.Neck], head = parts[(int)Part.Head], legs = parts[(int)Part.Leg];
        if (_a.Spider) return (_r.BodyFur * (torso + 0.45f * head * Coat.Smooth(0.36f, 0.18f, p.Z)), false); // the eyes stay clear
        // Only behind the eyes and below the ears; the face stays clean.
        var q = (p - _a.Skull) / _r.HeadSize;
        float cheek = head * Coat.Smooth(0.15f, -0.25f, Vector3.Dot(q, _a.HeadForward)) * Coat.Smooth(0.35f, -0.05f, Vector3.Dot(q, _a.HeadUp));
        float front = torso * Coat.Smooth(_a.ShoulderZ - 0.10f, _a.ShoulderZ + 0.05f, p.Z);
        float weight = _r.NeckFur * MathF.Max(MathF.Max(neck, front * 0.85f), cheek * 0.8f);

        // A lion's mane starts behind the face, where the skin has the mane's colour.
        if (_r.Collar * _r.CatFace > 0.01f)
            weight *= 1 - _r.Collar * _r.CatFace * Coat.Smooth(-0.75f, -0.45f, Vector3.Dot(q, _a.HeadForward)) * Coat.Smooth(1.9f, 1.5f, q.Length());

        float behindEars = Coat.Smooth(-0.35f, -0.75f, Vector3.Dot(q, _a.HeadForward));
        float back = _r.BackFur * (torso * Coat.Smooth(_a.HipZ - 0.05f, _a.ShoulderZ - 0.15f, p.Z) + neck + head * behindEars) * Coat.Smooth(0.75f, 0.93f, n.Y + (neck > 0.3f ? 0.12f : 0)) * Coat.Smooth(0.07f, 0.035f, p.X);
        back = MathF.Max(back, _r.NeckCrest * (torso * Coat.Smooth(_a.ShoulderZ - 0.02f, _a.ShoulderZ + 0.06f, p.Z) + neck + head * behindEars)
            * Coat.Smooth(0.35f, 0.7f, n.Y) * Coat.Smooth(0.05f, 0.03f, p.X));
        bool crest = back > weight && back > 0.04f;

        float belly = _r.BellyFur * torso * Coat.Smooth(-0.25f, -0.7f, n.Y);
        float upperLeg = legs * Coat.Smooth(MathF.Max(_r.HockHeight, _r.WristHeight) + 0.05f, MathF.Max(_r.HockHeight, _r.WristHeight) + 0.2f, p.Y);
        float body = _r.BodyFur * MathF.Max(MathF.Min(1, torso + neck + upperLeg), cheek);
        float ankle = _r.LegFur * legs * Coat.Smooth(_r.FootSize * 1.2f, _r.FootSize * 2.0f, p.Y) * Coat.Smooth(_r.WristHeight * 0.95f, _r.WristHeight * 0.55f, p.Y);
        return (Math.Clamp(MathF.Max(MathF.Max(MathF.Max(weight, back), ankle), MathF.Max(belly, body)), 0, 1), crest);
    }

    private Vector3 Flow(Vector3 n, ReadOnlySpan<float> parts)
    {
        if (_a.Spider) return parts[(int)Part.Torso] * _a.AbdomenAxis + parts[(int)Part.Head] * new Vector3(0, -0.2f, -1);
        var neck = Vector3.Normalize(_a[_a["Neck"]] - _a[_a["Head"]]);
        float legs = parts[(int)Part.Leg] + parts[(int)Part.Foot];
        var down = new Vector3(0, -1, -0.12f);
        return parts[(int)Part.Torso] * Vector3.Lerp(new Vector3(0, -0.35f - 1.5f * MathF.Max(0, n.Z), -1), down, _r.FurHang)
            + parts[(int)Part.Neck] * Vector3.Lerp(neck + new Vector3(0, -0.45f, 0), down, _r.FurHang)
            + (parts[(int)Part.Head] + parts[(int)Part.Muzzle]) * (new Vector3(0, -0.4f, 0) - _a.HeadForward)
            + legs * new Vector3(0, -1, -0.25f);
    }

    private static Vector3 Along(Vector3 flow, Vector3 n) => Geo.SafeNormalize(flow - n * Vector3.Dot(flow, n), Geo.Frame(n).N);

    /// <summary>Grows tufts on both sides. <paramref name="triangles"/> comes from <see cref="Plan"/>.</summary>
    public AnimalMesh? Build(int triangles, Func<int, int> opposite, Func<float, TailChain, (uint, Vector4)> tailWeights)
    {
        int wanted = (triangles - _locks * _hair.TrianglesPerLock) / (2 * TrianglesPerTuft);
        List<Root> chosen = wanted == 0 || _roots.Count == 0 ? [] : Spread(wanted);
        if (chosen.Count + _locks == 0) return null;
        // Fewer tufts get wider, so that the same skin stays covered.
        float share = _area / Math.Max(1, chosen.Count) * 2.6f;
        var vertices = new List<Vertex>();
        var indices = new List<int>();
        for (int i = 0; i < chosen.Count; i++) Tuft(chosen[i], new Rng(Rng.Key(_r.Seed, 5000 + i)), share, vertices, indices, opposite);
        if (_locks > 0) _hair.Grow(_locks, tailWeights, vertices, indices);
        return new AnimalMesh([.. vertices], [.. indices]);
    }

    /// <summary>Picks evenly spread roots, denser where the weight is higher: always the candidate farthest from those already taken.</summary>
    private List<Root> Spread(int wanted)
    {
        var rng = new Rng(Rng.Key(_r.Seed, 7000));
        var pool = _roots.OrderBy(_ => rng.Next()).Take(wanted * CandidatesPerTuft).ToArray();
        var distance = new float[pool.Length];
        Array.Fill(distance, float.MaxValue);
        var chosen = new List<Root>();
        int next = 0;
        while (chosen.Count < Math.Min(wanted, pool.Length))
        {
            var root = pool[next];
            chosen.Add(root);
            distance[next] = -1;
            int best = 0;
            float most = -2;
            for (int i = 0; i < pool.Length; i++)
            {
                if (distance[i] >= 0) distance[i] = MathF.Min(distance[i], Vector3.DistanceSquared(pool[i].Position, root.Position) * pool[i].Weight * (pool[i].Crest ? 2.5f : 1));
                if (distance[i] > most) (most, best) = (distance[i], i);
            }
            next = best;
        }
        return chosen;
    }

    /// <summary>Hands part of a tip's weight over to the fur bones beside the bones that carry its root.</summary>
    private (uint Joints, Vector4 Weights) Loose(in Root root, float share)
    {
        if (_a.FurBones.Count == 0) return (root.Joints, root.Weights);
        Span<float> blend = stackalloc float[_a.Bones.Count];
        for (int k = 0; k < 4; k++)
        {
            int bone = (int)(root.Joints >> (k * 8) & 255);
            float weight = root.Weights[k];
            float loose = _a.FurBones.TryGetValue(bone, out int fur) ? share : 0;
            blend[bone] += weight * (1 - loose);
            if (loose > 0) blend[fur] += weight * loose;
        }
        return Animal.Strongest(blend);
    }

    private void Tuft(in Root root, Rng rng, float area, List<Vertex> vertices, List<int> indices, Func<int, int> opposite)
    {
        Vector3 n = root.Normal, flow = root.Flow;
        float length = _r.FurLength * (0.35f + 0.65f * root.Weight) * (0.8f + 0.4f * rng.Value());
        float widest = _textured ? 1.25f : 0.7f;
        float width = length * Math.Clamp(area / (length * length), root.Crest ? widest * 0.8f : 0.35f, widest);
        float lift = (0.10f + 0.75f * _r.FurLift) * (0.8f + 0.4f * rng.Value()); // radians
        bool fin = root.Crest || !(_a.Spider && _a.Bones[(int)(root.Joints & 255)].Name.StartsWith("Leg")) && MathF.Abs(n.X) < 0.4f && rng.Value() < 0.65f;
        Vector3 direction, side, light = n;
        if (fin)
        {
            float lean = MathF.PI / 2 - MathF.Min(1.35f, lift * (root.Crest ? 2.2f : 1.4f) + 0.15f);
            direction = n * MathF.Cos(lean) + flow * MathF.Sin(lean);
            side = flow * MathF.Cos(lean) - n * MathF.Sin(lean);
            light = Vector3.Normalize(n + Vector3.UnitX * 0.35f);
        }
        else
        {
            direction = flow * MathF.Cos(lift) + n * MathF.Sin(lift);
            var across = Vector3.Cross(direction, n);
            var (sin, cos) = MathF.SinCos(rng.Signed() * 0.7f);
            side = Vector3.Normalize(across) * cos + Vector3.Cross(direction, Vector3.Normalize(across)) * sin;
        }
        var outward = fin ? Vector3.UnitX : n;
        if (Vector3.Dot(Vector3.Cross(side, direction), outward) < 0) side = -side;

        var start = root.Position - n * (0.006f + width * 0.05f) - direction * length * 0.06f;
        var end = start + direction * length - Vector3.UnitY * length * 0.08f;
        // Where the body curves up under a tuft, bend the tuft away: half-buried tips look like dirt.
        float clearance = length * MathF.Sin(lift) * 0.9f;
        for (int i = 0; i < 2; i++) end += n * MathF.Max(0, clearance - _field.Distance(end with { X = MathF.Abs(end.X) }));
        // The strands of the texture are a little darker than white; this makes up for it.
        float glow = (0.94f + 0.14f * rng.Value()) * (_textured ? 1 / FurTexture.Brightness : 1);
        var color = root.Color * glow;
        var tip = Vector3.Clamp(color * 1.10f, default, Vector3.One);
        color = Vector3.Clamp(color, default, Vector3.One);

        int first = vertices.Count;
        var (joints, weights) = (root.Joints, root.Weights);
        // Shorter hair swings less, and no two tufts quite the same.
        var (tipJoints, tipWeights) = Loose(root, (0.65f + 0.35f * rng.Value()) * MathF.Min(1, length / _r.FurLength));
        if (_textured)
        {
            int cell = (int)(rng.Next() % FurTexture.Cells);
            bool flip = rng.Value() < 0.5f;
            float left = cell % 2 * 0.5f, right = left + 0.5f, bottom = cell / 2, top = 0.5f; // roots at the picture's edge, tips at its middle
            if (flip) (left, right) = (right, left);
            Add(start - side * width / 2, color, new(left, bottom));
            Add(start + side * width / 2, color, new(right, bottom));
            AddTip(end + side * width * 0.55f, tip, new(right, top));
            AddTip(end - side * width * 0.55f, tip, new(left, top));
            Face(0, 1, 2);
            Face(0, 2, 3);
        }
        else
        {
            Add(start - side * width / 2, color, default);
            Add(start + side * width / 2, color, default);
            AddTip(end, color, default);
            Face(0, 1, 2);
        }
        int count = vertices.Count - first, faces = TrianglesPerTuft * 3;
        for (int i = 0; i < count; i++)
        {
            var v = vertices[first + i];
            uint mirrored = 0;
            for (int k = 0; k < 4; k++) mirrored |= (uint)opposite(v.Joint(k)) << (k * 8);
            var other = Vector3.Clamp(root.Opposite * glow * (_textured && i >= 2 ? 1.10f : 1), default, Vector3.One);
            vertices.Add(v with { Position = v.Position with { X = -v.Position.X }, Color = other, Normal = v.Normal with { X = -v.Normal.X }, Joints = mirrored });
        }
        int begin = indices.Count - faces;
        for (int i = 0; i < faces; i += 3) { indices.Add(indices[begin + i] + count); indices.Add(indices[begin + i + 2] + count); indices.Add(indices[begin + i + 1] + count); }

        void Add(Vector3 p, Vector3 c, Vector2 uv) => vertices.Add(new Vertex(p * _r.Size, light, c, joints, weights, uv));
        void AddTip(Vector3 p, Vector3 c, Vector2 uv) => vertices.Add(new Vertex(p * _r.Size, light, c, tipJoints, tipWeights, uv));
        void Face(int a, int b, int c) { indices.Add(first + a); indices.Add(first + b); indices.Add(first + c); }
    }
}

/// <summary>
/// One small grey picture with four different tufts, shared by every animal. The coat colour comes from the vertices.
/// The upper two hang upside down: solid roots next to another tuft's tips would leave stray lines in the smaller mipmaps.
/// </summary>
public static class FurTexture
{
    public const int Size = 256, Cells = 4;
    /// <summary>Average linear brightness of a strand.</summary>
    public const float Brightness = 0.80f;
    /// <summary>Alpha below this is a hole.</summary>
    public const float Cutoff = 0.4f;

    public static Image Image { get; } = Paint();

    private static Image Paint()
    {
        const int cell = Size / 2;
        var light = new float[Size * Size];
        var alpha = new float[Size * Size];
        Array.Fill(light, Brightness); // holes keep the strands' colour, so blurred edges do not turn dark
        for (int c = 0; c < Cells; c++)
        {
            var rng = new Rng(Rng.Key(4242, c));
            for (int s = 0; s < 46; s++)
            {
                float u = rng.Signed() * 0.86f; // across the tuft
                float height = (0.38f + 0.60f * MathF.Sqrt(1 - u * u)) * (0.62f + 0.38f * rng.Value());
                float from = cell * (0.5f + 0.5f * u), drift = cell * (0.07f * rng.Signed() - 0.10f * u), curl = cell * 0.09f * rng.Signed();
                float thick = cell * (0.030f + 0.020f * rng.Value()), shade = Brightness * (0.72f + 0.50f * rng.Value());
                int rows = (int)(height * (cell - 5));
                for (int y = 0; y < rows; y++)
                {
                    float t = y / (float)rows, x = from + drift * t + curl * t * t, half = thick * (1 - t * t) + 0.35f;
                    for (int px = Math.Max(3, (int)(x - half - 1)); px <= Math.Min(cell - 4, (int)(x + half + 1)); px++)
                    {
                        float off = MathF.Abs(px + 0.5f - x), cover = Math.Clamp(half - off + 0.5f, 0, 1);
                        if (cover <= 0) continue;
                        int at = (c < 2 ? y : Size - 1 - y) * Size + c % 2 * cell + px;
                        float glow = MathF.Min(1, shade * (1.08f - 0.30f * off / half) * (0.84f + 0.22f * t));
                        light[at] += (glow - light[at]) * cover;
                        alpha[at] = MathF.Max(alpha[at], cover);
                    }
                }
            }
        }
        var pixels = new byte[Size * Size * 4];
        for (int i = 0; i < light.Length; i++)
        {
            pixels[i * 4] = pixels[i * 4 + 1] = pixels[i * 4 + 2] = (byte)(Geo.LinearToSrgb(light[i]) * 255 + 0.5f);
            pixels[i * 4 + 3] = (byte)(alpha[i] * 255 + 0.5f);
        }
        return new Image(Size, Size, pixels);
    }
}
