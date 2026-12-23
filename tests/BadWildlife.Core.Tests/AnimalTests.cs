using System.Buffers.Binary;
using System.Numerics;
using System.Text.Json;
using Xunit;

namespace BadWildlife.Core.Tests;

public class AnimalTests
{
    public static TheoryData<string> SpeciesNames => [.. Species.All.Select(s => s.Species)];

    [Theory, MemberData(nameof(SpeciesNames))]
    public void EveryLevelFitsItsBudgetAndUsesIt(string species)
    {
        foreach (int budget in new[] { 400, 1500, 5000 })
            foreach (var style in Enum.GetValues<AnimalStyle>())
            {
                var recipe = Species.Get(species);
                (recipe.TriangleBudget, recipe.Style) = (budget, style);
                var animal = Animal.Generate(recipe);
                Assert.InRange(animal.Lods[0].Mesh.TriangleCount, budget * 0.95, budget);
                for (int i = 1; i < animal.Lods.Count; i++)
                {
                    Assert.True(animal.Lods[i].Mesh.TriangleCount < animal.Lods[i - 1].Mesh.TriangleCount * 0.6);
                    Assert.True(animal.Lods[i].MaxDistance > animal.Lods[i - 1].MaxDistance);
                }
                foreach (var lod in animal.Lods) CheckMesh(lod.Mesh, animal.Anatomy.Bones.Count);
            }
    }

    private static void CheckMesh(AnimalMesh mesh, int bones)
    {
        Assert.All(mesh.Indices, i => Assert.InRange(i, 0, mesh.Vertices.Length - 1));
        foreach (var v in mesh.Vertices)
        {
            Assert.True(float.IsFinite(v.Position.LengthSquared()));
            Assert.Equal(1, v.Normal.Length(), 0.001f);
            Assert.Equal(1, Vector4.Dot(v.Weights, Vector4.One), 0.001f);
            for (int k = 0; k < 4; k++) Assert.InRange(v.Joint(k), 0, bones - 1);
        }
    }

    [Fact]
    public void SameRecipeGivesTheSameFileAndAnotherSeedDoesNot()
    {
        var recipe = Species.Get("Fox");
        byte[] first = Encode(recipe), second = Encode(recipe);
        Assert.Equal(first, second);
        recipe.Seed++;
        Assert.NotEqual(first, Encode(recipe));

        static byte[] Encode(AnimalRecipe r) { var a = Animal.Generate(r); return GlbWriter.Encode(a, "Fox", a.Lods); }
    }

    [Theory, MemberData(nameof(SpeciesNames))]
    public void StandsOnTheGroundAtTheRequestedHeight(string species)
    {
        var recipe = Species.Get(species);
        recipe.Individuality = 0;
        var (min, max) = Animal.Preview(recipe).Lods[0].Mesh.Bounds();
        Assert.InRange(min.Y, -0.03f * recipe.Size, 0.03f * recipe.Size);
        Assert.True(max.Y > recipe.Size * 0.95f);
        Assert.Equal(-min.X, max.X, 0.02f * recipe.Size); // both sides match
    }

    /// <summary>Whatever the sliders say, the result must be usable: finite, inside the budget and closed at the seams.</summary>
    [Fact]
    public void WildSliderCombinationsStillGiveUsableAnimals()
    {
        for (int i = 0; i < 40; i++)
        {
            var recipe = Species.All[i % Species.All.Count].Clone();
            var rng = new Rng((ulong)i);
            foreach (var p in AnimalParameters.All) if (rng.Value() < 0.5f) p.Set(recipe, rng.Range(p.Min, p.Max));
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].Mesh.TriangleCount, 100, recipe.TriangleBudget);
            foreach (var lod in animal.Lods) CheckMesh(lod.Mesh, animal.Anatomy.Bones.Count);
            foreach (var clip in animal.Clips)
            {
                Assert.True(clip.Duration is > 0.05f and < 20);
                foreach (var frame in clip.Frames) Assert.All(frame.Rotations, q => Assert.Equal(1, q.Length(), 0.001f));
            }
        }
    }

    [Fact]
    public void RecipesSurviveJsonAndBadValuesAreHandled()
    {
        var recipe = Species.Get("Boar");
        Assert.Equal(recipe.ToJson(), AnimalRecipe.FromJson(recipe.ToJson()).ToJson());
        recipe.TriangleBudget = -5;
        recipe.BodyLength = 900;
        Assert.InRange(Animal.Generate(recipe).Lods[0].Mesh.TriangleCount, 50, AnimalParameters.MinimumBudget);
        recipe.CoatColor = "mud";
        Assert.Throws<FormatException>(() => Animal.Generate(recipe));
    }

    [Fact]
    public void LockedParametersDoNotChangeInVariations()
    {
        var source = Species.Get("Wolf");
        var locked = new HashSet<string> { "TailLength", "Seed" };
        for (ulong seed = 0; seed < 5; seed++)
        {
            var child = AnimalParameters.Mutate(source, 1, seed, locked);
            Assert.Equal(source.TailLength, child.TailLength);
            Assert.Equal(source.Seed, child.Seed);
            Assert.NotEqual(source.BodyLength, child.BodyLength);
        }
    }

    // ---------------------------------------------------------------- movement

    [Theory, MemberData(nameof(SpeciesNames))]
    public void PlantedFeetMoveExactlyWithTheGround(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        float size = animal.Individual.Size;
        foreach (var clip in animal.Clips)
        {
            int frames = clip.Frames.Count - 1;
            float step = clip.Duration / frames;
            foreach (var leg in animal.Anatomy.Legs)
            {
                int planted = 0;
                for (int f = 0; f < frames; f++)
                {
                    Vector3 a = Toe(animal, clip, leg, f * step), b = Toe(animal, clip, leg, (f + 1) * step);
                    Assert.True(a.Y > -0.02f * size, $"{clip.Name} {leg.Name} sinks {a.Y / size:0.000} into the ground at frame {f}");
                    if (a.Y > 0.004f * size || b.Y > 0.004f * size) continue;
                    planted++;
                    float slide = MathF.Abs(b.Z - a.Z + clip.Speed * step) / size;
                    Assert.True(slide < 0.02f, $"{clip.Name} {leg.Name} slides {slide:0.000} at frame {f}");
                    Assert.True(MathF.Abs(b.X - a.X) < 0.01f * size, $"{clip.Name} {leg.Name} drifts sideways at frame {f}");
                }
                Assert.True(planted >= 1, $"{clip.Name} {leg.Name} never touches the ground");
            }
        }
    }

    private static Vector3 Toe(Animal animal, Clip clip, Leg leg, float time) =>
        Vector3.Transform(leg.Toe * animal.Individual.Size, Motion.Palette(animal, clip, time)[leg.Foot]);

    [Theory, MemberData(nameof(SpeciesNames))]
    public void MovementsLoopWithoutJumps(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        Assert.Equal(["Idle", "Walk", "Run"], animal.Clips.Select(c => c.Name));
        Assert.True(animal.Clips[2].Speed > animal.Clips[1].Speed * 2);
        foreach (var clip in animal.Clips)
        {
            Assert.Same(clip.Frames[0], clip.Frames[^1]);
            for (int f = 1; f < clip.Frames.Count; f++)
                for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
                {
                    float dot = MathF.Min(1, MathF.Abs(Quaternion.Dot(clip.Frames[f - 1].Rotations[b], clip.Frames[f].Rotations[b])));
                    float degrees = 2 * MathF.Acos(dot) * 180 / MathF.PI;
                    Assert.True(degrees < (clip.Name == "Run" ? 60 : 40), $"{clip.Name}: {animal.Anatomy.Bones[b].Name} jumps {degrees:0} degrees at frame {f}");
                }
        }
    }

    // ---------------------------------------------------------------- files

    [Fact]
    public void GlbHoldsOneSkeletonAllLevelsAndLoopingClips()
    {
        var animal = Animal.Generate(Species.Get("Deer"));
        byte[] glb = GlbWriter.Encode(animal, "Deer", animal.Lods);
        Assert.Equal(glb.Length, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(8)));
        using var json = JsonDocument.Parse(glb.AsMemory(20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))));
        var root = json.RootElement;
        Assert.Equal(1, root.GetProperty("skins").GetArrayLength());
        Assert.Equal(animal.Anatomy.Bones.Count, root.GetProperty("skins")[0].GetProperty("joints").GetArrayLength());
        Assert.Equal(3, root.GetProperty("meshes").GetArrayLength());
        Assert.Equal(["Idle-loop", "Walk-loop", "Run-loop"], root.GetProperty("animations").EnumerateArray().Select(a => a.GetProperty("name").GetString()!));
        Assert.Equal(animal.Clips[1].Speed, root.GetProperty("animations")[1].GetProperty("extras").GetProperty("speed").GetSingle(), 0.001f);
    }

    [Fact]
    public void ExportWritesWhatItSays()
    {
        string folder = Path.Combine(Path.GetTempPath(), "badwildlife-" + Guid.NewGuid());
        try
        {
            var animal = Animal.Generate(Species.Get("Rabbit"));
            var separate = AnimalExporter.Export(animal, folder, "Bun");
            Assert.Equal(["Bun_LOD0.glb", "Bun_LOD1.glb", "Bun_LOD2.glb", "Bun.png", "Bun.wildlife.json"], separate.Select(p => Path.GetFileName(p)!));
            Assert.Contains(AnimalExporter.Export(animal, folder, "Bun", together: true), p => p.EndsWith("Bun.glb"));
            Assert.All(separate, p => Assert.True(File.Exists(p)));
            Assert.Throws<ArgumentException>(() => AnimalExporter.Export(animal, folder, "a/b"));
        }
        finally { Directory.Delete(folder, true); }
    }
}
