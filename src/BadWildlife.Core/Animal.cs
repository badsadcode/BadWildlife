using System.Numerics;

namespace BadWildlife.Core;

/// <param name="Fur">Tufts of longer hair; null if this level has none.</param>
/// <param name="FurTexture">Cuts strands out of the tufts; null if they are solid.</param>
/// <param name="MaxDistance">Metres from the camera up to which this level looks right; infinite for the last one.</param>
public sealed record AnimalLod(string Label, AnimalMesh Mesh, AnimalMesh? Fur, Image? FurTexture, float MaxDistance)
{
    /// <summary>How polished the skin is, from 0 to 1.</summary>
    public float Gloss { get; init; }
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
    /// <summary>The farthest level gets fewer and wider stripes, because a few hundred triangles cannot show the real ones.</summary>
    private const float FarMarkings = 1.8f;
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

    /// <summary>The nearest level as it looks best: a snake rests stretched out like a stick, so it is shown lying or rearing up instead.</summary>
    public AnimalLod Portrait => Anatomy.Snake ? Lods[0].Skinned(Motion.Palette(this, Clips.First(c => c.Name == "Idle"), 0)) : Lods[0];

    public static Animal Generate(AnimalRecipe recipe) => Generate(recipe, LodShares);

    /// <summary>How finely the flesh is sampled: small heads, thin rays and long snakes need more than a cow.</summary>
    public static float CellOf(Anatomy a)
    {
        var r = a.Recipe;
        return a.Snake ? Math.Clamp(r.HeadSize / 8.5f, 0.006f, Cell) : a.Dino ? Math.Clamp(r.HeadSize / 6, 0.007f, Cell) : a.Swimmer ? Math.Clamp(MathF.Min(r.ChestDepth, r.ChestWidth) / 24, 0.006f, Cell) : Cell;
    }

    /// <summary>Only the nearest level, for pictures.</summary>
    public static Animal Preview(AnimalRecipe recipe) => Generate(recipe, [1]);

    private static Animal Generate(AnimalRecipe recipe, float[] shares)
    {
        var r = AnimalParameters.Individual(recipe);
        var anatomy = new Anatomy(r);
        var field = Flesh.Build(anatomy);
        var closed = anatomy.Swimmer && anatomy.Jawed ? FishFlesh.Build(anatomy, closed: true) : null;
        var coat = new Coat(anatomy);
        int bones = anatomy.Bones.Count, parts = Enum.GetValues<Part>().Length;

        var (skin, faces) = Polygonizer.Build(field, CellOf(anatomy));
        var simplifier = Prepare();

        // The fine mesh with its colours, bone shares and the outlines of its markings, ready to be reduced.
        Simplifier Prepare()
        {
            List<Vector3> vertices = [.. skin];
            List<int> triangles = [.. faces];
            var marks = Markings.Cut(vertices, triangles, field, coat, bones, parts);
            var colors = new Vector3[vertices.Count];
            var weights = new float[vertices.Count * bones];
            Parallel.For(0, vertices.Count, i =>
            {
                Span<float> part = stackalloc float[parts];
                field.Describe(vertices[i], weights.AsSpan(i * bones, bones), part);
                colors[i] = coat.Pattern(vertices[i], field.Normal(vertices[i]), part, inside: false); // markings keep their outline by themselves
            });
            return new Simplifier(vertices, triangles, colors, Diffuse(weights, bones, triangles, vertices.Count), bones, marks, anatomy.Snake ? Care : anatomy.Swimmer ? Face : anatomy.Dino ? Skull : null);
            float Skull(Vector3 p) => r.TriangleBudget < 700 ? 1 : 1 + MathF.Min(6, 0.35f / r.HeadSize) * Coat.Smooth(r.HeadSize * 1.6f, r.HeadSize * 0.6f, (anatomy.Skull - p).Length() - r.MuzzleLength * 0.6f);
            float Face(Vector3 p) => anatomy.Ray ? 1 : 1 + 4 * Coat.Smooth(Anatomy.SwimZ(anatomy.HeadU * 1.2f), Anatomy.SwimZ(anatomy.HeadU * 0.7f), p.Z);
            float Care(Vector3 p) => p.Z > anatomy.CoilJoints[0].Z - r.HeadSize * 0.5f ? 12 * MathF.Max(1, 0.08f / r.HeadSize) : 1; // its head is small, but it is what everyone looks at
        }

        var meshes = new List<(AnimalMesh Mesh, AnimalMesh? Fur, float Error)>();
        foreach (float share in shares)
        {
            int budget = Math.Max(60, (int)(r.TriangleBudget * share));
            if (meshes.Count == FurryLods && coat.Fine)
            {
                coat = new Coat(anatomy, FarMarkings);
                simplifier = Prepare();
            }
            var fur = new Fur(anatomy, field, coat, anatomy.Opposite);
            int furBudget = meshes.Count < FurryLods ? fur.Plan(budget) : 0;
            var builder = new MeshBuilder();
            Features features;
            // A bird is a plain egg with elaborate extras, so those get more of the triangles.
            int full = anatomy.Bird ? 650 : 1000;
            float extras = anatomy.Bird ? 0.66f : anatomy.Turtle ? 0.72f : anatomy.Reptile ? 0.58f : r.Winged ? 0.55f : anatomy.Bat ? 0.58f : anatomy.Spider ? 0.80f : anatomy.Ray || anatomy.Shelled ? 0.72f : anatomy.Swimmer ? 0.56f : 0.42f;
            int detail = budget >= full ? 3 : budget >= full * 0.42f ? 2 : budget >= full * 0.18f ? 1 : 0;
            int trim = 0;
            int room = anatomy.Spider ? budget - furBudget : budget; // a spider's hair and legs would leave nothing for its body
            while (true)
            {
                builder = new MeshBuilder();
                features = new Features(anatomy, field, coat, builder, detail, budget < 130, trim);
                features.Build();
                if (detail == 0 || builder.TriangleCount <= room * extras) break;
                if (trim < 2 && trim < detail && Features.Ornate(r)) { trim++; continue; }
                (detail, trim) = (detail - 1, 0);
            }
            if (anatomy.Spider) furBudget = Math.Min(furBudget, Math.Max(0, budget - builder.TriangleCount - budget / 6)) & ~1;
            int speckles = meshes.Count < 2 ? Speckles.Plan(r, budget) : 0; // too small to see farther away
            int half = (budget - furBudget - speckles * 2 - builder.TriangleCount) / 2;
            simplifier.Reduce(anatomy.Dino || anatomy.Shelled ? Math.Max(half, anatomy.Turtle ? 24 : 28) : half); // plates, shells and horns must leave something to wear them
            var body = simplifier.Snapshot();
            // Some extreme shapes cannot shrink that far; then the fur gives way.
            int excess = builder.TriangleCount + simplifier.TriangleCount * 2 + speckles * 2 + furBudget - budget;
            if (excess > 0 && furBudget > 0) furBudget = fur.Plan((int)(MathF.Max(0, furBudget - excess) / r.FurShare));
            AddBody(builder, anatomy, body, field, coat, bones, parts, features.Opposite, furBudget > 0 ? fur : null, closed);
            if (furBudget > 0) features.GrowOnLegs(fur);
            Speckles.Scatter(builder, anatomy, speckles, meshes.Count == 0 ? 0.026f : 0.036f, coat.Speckle);
            if (furBudget > 0) fur.AddTail(features.TailWeights);
            var tufts = furBudget > 0 ? fur.Build(furBudget, features.Opposite, features.TailWeights) : null;
            float error = Deviation(field, body);
            if (tufts is null && meshes.Count > 0 && meshes[^1].Fur is not null) error = MathF.Max(error, r.SwingingHair * FurError);
            meshes.Add((builder.Build(r.Style, r.Size), tufts, error * r.Size));
        }
        var lods = meshes.Select((m, i) => new AnimalLod($"LOD{i}", m.Mesh, m.Fur, m.Fur is not null && r.Style == AnimalStyle.Stylized ? FurTexture.Image : null, i == meshes.Count - 1 ? float.PositiveInfinity : MathF.Round(meshes[i + 1].Error * ErrorToDistance, 1)) { Gloss = r.Gloss }).ToList();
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

    private static void AddBody(MeshBuilder builder, Anatomy anatomy, (Vector3[] Positions, float[] Weights, int[] Triangles, byte[] Marks) body, Field field, Coat coat, int bones, int parts, Func<int, int> opposite, Fur? fur, Field? closed)
    {
        int count = body.Positions.Length, first = builder.Mark.Points, hips = anatomy["Hips"], keel = anatomy.Find("Keel"), hood = anatomy.Find("Hood1L"), puff = anatomy.Find("PuffUp");
        var left = new int[count];
        var right = new int[count];
        // The same points once more, for the triangles inside a marking: two colours can then meet at an edge without blending.
        int[] left2 = new int[count], right2 = new int[count], left3 = new int[count], right3 = new int[count];
        Span<float> bone = stackalloc float[bones];
        Span<float> unused = stackalloc float[bones];
        Span<float> part = stackalloc float[parts];
        for (int i = 0; i < count; i++)
        {
            var p = body.Positions[i];
            bool rim = p.X < 1e-6f;
            body.Weights.AsSpan(i * bones, bones).CopyTo(bone);
            if (rim) for (int b = 0; b < bones; b++) { int o = opposite(b); if (o > b) bone[b] = bone[o] = (bone[b] + bone[o]) / 2; }
            if (keel >= 0)
            {
                bone[keel] = bone[hips] * anatomy.KeelShare(p);
                bone[hips] -= bone[keel];
            }
            if (hood > 0 && anatomy.HoodWidth(p.Z) > 0)
                for (int h = 0; h < Anatomy.HoodBones; h++)
                {
                    int from = anatomy.Coils[h];
                    bone[hood + h * 2] = bone[from] * anatomy.HoodShare(p);
                    bone[from] -= bone[hood + h * 2];
                }
            // The corner of a mouth must not show while it is shut.
            var n = closed is not null && MathF.Abs(closed.Distance(p)) < 0.004f ? closed.Normal(p) : field.Normal(p);
            if (puff >= 0)
            {
                // Each part of the skin goes with the bones it faces.
                float share = anatomy.PuffShare(Anatomy.SwimU(p.Z));
                foreach (ref float b in bone) b *= 1 - share * (1 - n.Z * n.Z);
                anatomy.Puffed(bone, rim ? n with { X = 0 } : n, share * (1 - n.Z * n.Z));
            }
            var (joints, weights) = Strongest(bone);
            field.Describe(p, unused, part);
            float shade = coat.Mottle(p) * Shade(closed ?? field, p, n);
            float wool = part[(int)Part.Wool];
            if (wool > 0.3f) shade *= 1 - 0.45f * wool * Coat.Smooth(0.15f, 0.6f, field.Crease(p));
            var color = coat.Pattern(p, n, part) * shade;
            left[i] = right[i] = builder.Add(new(p, n, color, joints, weights));
            if (coat.Marked)
            {
                left2[i] = right2[i] = builder.Add(new(p, n, coat.Pattern(p, n, part, inside: true) * shade, joints, weights));
                builder[left[i]] = builder[left[i]] with { Color = coat.Pattern(p, n, part, inside: false) * shade };
            }
            if (coat.Edged) left3[i] = right3[i] = builder.Add(new(p, n, coat.Pattern(p, n, part, inside: false, border: true) * shade, joints, weights));
            if (rim) continue;
            uint mirrored = 0;
            for (int k = 0; k < 4; k++) mirrored |= (uint)opposite((int)(joints >> (k * 8) & 255)) << (k * 8);
            right[i] = builder.Add(builder[left[i]] with { Position = p with { X = -p.X }, Normal = n with { X = -n.X }, Joints = mirrored });
            if (coat.Marked) right2[i] = builder.Add(builder[left2[i]] with { Position = p with { X = -p.X }, Normal = n with { X = -n.X }, Joints = mirrored });
            if (coat.Edged) right3[i] = builder.Add(builder[left3[i]] with { Position = p with { X = -p.X }, Normal = n with { X = -n.X }, Joints = mirrored });
        }
        for (int i = 0; i < body.Triangles.Length; i += 3)
        {
            int a = body.Triangles[i], b = body.Triangles[i + 1], c = body.Triangles[i + 2];
            bool border = coat.Edged && (body.Marks[i / 3] & Markings.Border) != 0;
            var l = coat.Marked && (body.Marks[i / 3] & 1) != 0 ? left2 : border ? left3 : left;
            var r = coat.Marked && (body.Marks[i / 3] & 2) != 0 ? right2 : border ? right3 : right;
            builder.Triangle(l[a], l[b], l[c]);
            builder.Triangle(r[a], r[c], r[b]);
            fur?.AddSkin(builder[l[a]], builder[l[b]], builder[l[c]], (builder[r[a]].Color, builder[r[b]].Color, builder[r[c]].Color), bones);
        }
        builder.DropUnused(first);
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
    private static float Deviation(Field field, (Vector3[] Positions, float[] Weights, int[] Triangles, byte[] Marks) body)
    {
        var errors = new List<float>();
        for (int i = 0; i < body.Triangles.Length; i += 3)
            errors.Add(MathF.Abs(field.Distance((body.Positions[body.Triangles[i]] + body.Positions[body.Triangles[i + 1]] + body.Positions[body.Triangles[i + 2]]) / 3)));
        errors.Sort();
        return errors.Count == 0 ? 0 : errors[(int)(errors.Count * 0.95f)];
    }
}
