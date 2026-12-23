using System.Numerics;

namespace BadWildlife.Core;

/// <param name="Fur">Tufts of longer hair; null if this level has none.</param>
/// <param name="FurTexture">Cuts strands out of the tufts; null if they are solid.</param>
/// <param name="MaxDistance">Metres from the camera up to which this level looks right; infinite for the last one.</param>
public sealed record AnimalLod(string Label, AnimalMesh Mesh, AnimalMesh? Fur, Image? FurTexture, float MaxDistance)
{
    public int TriangleCount => Mesh.TriangleCount + (Fur?.TriangleCount ?? 0);
    public int VertexCount => Mesh.Vertices.Length + (Fur?.Vertices.Length ?? 0);

    public (Vector3 Min, Vector3 Max) Bounds()
    {
        var (min, max) = Mesh.Bounds();
        if (Fur is null) return (min, max);
        var (a, b) = Fur.Bounds();
        return (Vector3.Min(min, a), Vector3.Max(max, b));
    }

    public AnimalLod Skinned(ReadOnlySpan<Matrix4x4> palette) => this with { Mesh = Mesh.Skinned(palette), Fur = Fur?.Skinned(palette) };
}

/// <summary>A finished animal: one skeleton, a few levels of detail that share it, and its movements. Lengths are metres.</summary>
public sealed class Animal
{
    private static readonly float[] LodShares = [1, 0.45f, 0.20f];
    private const float Cell = 1 / 84f; // shoulder heights
    private const int WeightSmoothing = 7;
    /// <summary>Levels with fur; farther ones do without.</summary>
    private const int FurryLods = 2;
    /// <summary>Losing the fur counts as an error of this share of its length.</summary>
    private const float FurError = 0.2f;
    /// <summary>Pixels per radian at 1080p with a 40° view, divided by the 1.5 pixels of error we let pass.</summary>
    private const float ErrorToDistance = 1480 / 1.5f;

    /// <summary>What the user asked for.</summary>
    public required AnimalRecipe Recipe { get; init; }
    /// <summary>The recipe after seed and age were applied.</summary>
    public required AnimalRecipe Individual { get; init; }
    public required Anatomy Anatomy { get; init; }
    public required IReadOnlyList<AnimalLod> Lods { get; init; }
    public required IReadOnlyList<Clip> Clips { get; init; }

    public static Animal Generate(AnimalRecipe recipe) => Generate(recipe, LodShares);

    /// <summary>Only the nearest level, for pictures.</summary>
    public static Animal Preview(AnimalRecipe recipe) => Generate(recipe, [1]);

    private static Animal Generate(AnimalRecipe recipe, float[] shares)
    {
        var r = AnimalParameters.Individual(recipe);
        var anatomy = new Anatomy(r);
        var field = Flesh.Build(anatomy);
        var coat = new Coat(anatomy);
        int bones = anatomy.Bones.Count, parts = Enum.GetValues<Part>().Length;

        var (vertices, triangles) = Polygonizer.Build(field, Cell);
        var colors = new Vector3[vertices.Count];
        var weights = new float[vertices.Count * bones];
        Parallel.For(0, vertices.Count, i =>
        {
            Span<float> part = stackalloc float[parts];
            field.Describe(vertices[i], weights.AsSpan(i * bones, bones), part);
            var normal = field.Normal(vertices[i]);
            colors[i] = coat.Pattern(vertices[i], normal, part);
            if (!coat.Lopsided) return;
            // One half stands for both sides, so it has to respect the edges of either.
            var other = coat.Pattern(vertices[i], normal, part, right: true);
            colors[i] = new Vector3(colors[i].X, other.X, (colors[i].Y + other.Y) / 2);
        });
        weights = Diffuse(weights, bones, triangles, vertices.Count);
        var simplifier = new Simplifier(vertices, triangles, colors, weights, bones);

        var meshes = new List<(AnimalMesh Mesh, AnimalMesh? Fur, float Error)>();
        foreach (float share in shares)
        {
            int budget = Math.Max(60, (int)(r.TriangleBudget * share));
            var fur = new Fur(anatomy, field, coat, anatomy.Opposite);
            int furBudget = meshes.Count < FurryLods ? fur.Plan(budget) : 0;
            var builder = new MeshBuilder();
            Features features;
            int detail = budget >= 1000 ? 3 : budget >= 420 ? 2 : budget >= 180 ? 1 : 0;
            while (true)
            {
                builder = new MeshBuilder();
                features = new Features(anatomy, field, coat, builder, detail);
                features.Build();
                if (detail == 0 || builder.TriangleCount <= budget * 0.42f) break;
                detail--;
            }
            simplifier.Reduce((budget - furBudget - builder.TriangleCount) / 2);
            var body = simplifier.Snapshot();
            AddBody(builder, body, field, coat, bones, parts, features.Opposite, furBudget > 0 ? fur : null);
            if (furBudget > 0) fur.AddTail(features.TailWeights);
            var tufts = furBudget > 0 ? fur.Build(furBudget, features.Opposite, features.TailWeights) : null;
            float error = Deviation(field, body);
            if (tufts is null && meshes.Count > 0 && meshes[^1].Fur is not null) error = MathF.Max(error, r.SwingingHair * FurError);
            meshes.Add((builder.Build(r.Style, r.Size), tufts, error * r.Size));
        }
        var lods = meshes.Select((m, i) => new AnimalLod($"LOD{i}", m.Mesh, m.Fur, m.Fur is not null && r.Style == AnimalStyle.Stylized ? FurTexture.Image : null, i == meshes.Count - 1 ? float.PositiveInfinity : MathF.Round(meshes[i + 1].Error * ErrorToDistance, 1))).ToList();
        for (int i = 1; i < lods.Count - 1; i++) // switches must come in order
            if (lods[i].MaxDistance < lods[i - 1].MaxDistance * 1.3f) lods[i] = lods[i] with { MaxDistance = lods[i - 1].MaxDistance * 1.3f };
        return new Animal { Recipe = recipe.Clone(), Individual = r, Anatomy = anatomy, Lods = lods, Clips = Motion.Build(anatomy, meshes[0].Mesh) };
    }

    /// <summary>Averages bone shares with their neighbours on the surface, so joints bend over a stretch of skin instead of one edge.</summary>
    private static float[] Diffuse(float[] weights, int bones, List<int> triangles, int count)
    {
        var neighbours = new List<int>[count];
        for (int i = 0; i < count; i++) neighbours[i] = [];
        for (int i = 0; i < triangles.Count; i++)
        {
            int a = triangles[i], b = triangles[i % 3 == 2 ? i - 2 : i + 1];
            neighbours[a].Add(b);
        }
        for (int pass = 0; pass < WeightSmoothing; pass++)
        {
            var source = weights;
            var next = new float[weights.Length];
            Parallel.For(0, count, i =>
            {
                var target = next.AsSpan(i * bones, bones);
                source.AsSpan(i * bones, bones).CopyTo(target);
                foreach (int n in neighbours[i]) for (int b = 0; b < bones; b++) target[b] += source[n * bones + b];
                foreach (ref float w in target) w /= neighbours[i].Count + 1;
            });
            weights = next;
        }
        return weights;
    }

    private static void AddBody(MeshBuilder builder, (Vector3[] Positions, float[] Weights, int[] Triangles) body, Field field, Coat coat, int bones, int parts, Func<int, int> opposite, Fur? fur)
    {
        int count = body.Positions.Length;
        var left = new int[count];
        var right = new int[count];
        Span<float> bone = stackalloc float[bones];
        Span<float> unused = stackalloc float[bones];
        Span<float> part = stackalloc float[parts];
        for (int i = 0; i < count; i++)
        {
            var p = body.Positions[i];
            bool rim = p.X < 1e-6f;
            body.Weights.AsSpan(i * bones, bones).CopyTo(bone);
            if (rim) for (int b = 0; b < bones; b++) { int o = opposite(b); if (o > b) bone[b] = bone[o] = (bone[b] + bone[o]) / 2; }
            var (joints, weights) = Strongest(bone);
            var n = field.Normal(p);
            field.Describe(p, unused, part);
            float shade = coat.Mottle(p) * Shade(field, p, n);
            float wool = part[(int)Part.Wool];
            if (wool > 0.3f) shade *= 1 - 0.45f * wool * Coat.Smooth(0.15f, 0.6f, field.Crease(p));
            var color = coat.Pattern(p, n, part) * shade;
            left[i] = right[i] = builder.Add(new(p, n, color, joints, weights));
            if (rim) continue;
            uint mirrored = 0;
            for (int k = 0; k < 4; k++) mirrored |= (uint)opposite((int)(joints >> (k * 8) & 255)) << (k * 8);
            var other = coat.Lopsided ? coat.Pattern(p, n, part, right: true) * shade : color;
            right[i] = builder.Add(new(p with { X = -p.X }, n with { X = -n.X }, other, mirrored, weights));
        }
        for (int i = 0; i < body.Triangles.Length; i += 3)
        {
            int a = body.Triangles[i], b = body.Triangles[i + 1], c = body.Triangles[i + 2];
            builder.Triangle(left[a], left[b], left[c]);
            builder.Triangle(right[a], right[c], right[b]);
            fur?.AddSkin(builder[left[a]], builder[left[b]], builder[left[c]], (builder[right[a]].Color, builder[right[b]].Color, builder[right[c]].Color), bones);
        }
    }

    /// <summary>Soft darkening in folds and between the legs.</summary>
    private static float Shade(Field field, Vector3 p, Vector3 n)
    {
        float blocked = 0, weight = 1;
        foreach (float h in (ReadOnlySpan<float>)[0.04f, 0.09f, 0.18f])
        {
            blocked += MathF.Max(0, h - field.Distance(p + n * h)) / h * weight;
            weight *= 0.6f;
        }
        return 1 - 0.55f * MathF.Min(1, blocked * 0.7f);
    }

    internal static (uint Joints, Vector4 Weights) Strongest(ReadOnlySpan<float> shares)
    {
        Span<float> rest = stackalloc float[shares.Length];
        shares.CopyTo(rest);
        uint joints = 0;
        Vector4 weights = default;
        for (int k = 0; k < 4; k++)
        {
            int best = 0;
            for (int b = 1; b < rest.Length; b++) if (rest[b] > rest[best]) best = b;
            if (rest[best] < 0.02f && k > 0) break;
            joints |= (uint)best << (k * 8);
            weights[k] = rest[best];
            rest[best] = 0;
        }
        return (joints, weights / (weights.X + weights.Y + weights.Z + weights.W));
    }

    /// <summary>How far the faces are from the true surface; the worst 5% are ignored.</summary>
    private static float Deviation(Field field, (Vector3[] Positions, float[] Weights, int[] Triangles) body)
    {
        var errors = new List<float>();
        for (int i = 0; i < body.Triangles.Length; i += 3)
            errors.Add(MathF.Abs(field.Distance((body.Positions[body.Triangles[i]] + body.Positions[body.Triangles[i + 1]] + body.Positions[body.Triangles[i + 2]]) / 3)));
        errors.Sort();
        return errors.Count == 0 ? 0 : errors[(int)(errors.Count * 0.95f)];
    }
}
