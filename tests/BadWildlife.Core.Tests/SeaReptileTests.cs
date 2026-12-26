using System.Numerics;
using Xunit;

namespace BadWildlife.Core.Tests;

/// <summary>Mosasaurs, plesiosaurs, ichthyosaurs and turtles. What they share with fish is in SeaLifeTests.</summary>
public class SeaReptileTests
{
    private static readonly AnimalRecipe[] Reptiles = [.. Species.All.Where(s => s.HindFin > 0)];
    public static TheoryData<string> Names => [.. Reptiles.Select(s => s.Species)];
    public static TheoryData<string> Rowers => [.. Reptiles.Where(s => s.Rowing > 0.5f).Select(s => s.Species)];
    public static TheoryData<string> Shelled => [.. Reptiles.Where(s => s.Shell > 0).Select(s => s.Species)];

    private static Clip Clip(Animal animal, string name) => animal.Clips.First(c => c.Name == name);
    private static Vector3 At(Animal animal, Clip clip, string bone, float share)
    {
        int b = animal.Anatomy[bone];
        return Vector3.Transform(animal.Anatomy[b] * animal.Individual.Size, Motion.Palette(animal, clip, clip.Duration * share)[b]) / animal.Individual.Size;
    }

    [Theory, MemberData(nameof(Names))]
    public void HaveFourFlippersOnTheirOwnBones(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        foreach (string bone in new[] { "Fin1", "Fin2", "Fin3", "Paddle1", "Paddle2", "Paddle3" })
        {
            Assert.Equal(a.Find(bone + "R"), a.Opposite(a.Find(bone + "L")));
            foreach (int b in new[] { a.Find(bone + "L"), a.Find(bone + "R") })
                Assert.Contains(animal.Lods[0].Mesh.Vertices, v => (v.Joints & 255) == b);
        }
        Assert.True(a[a["Fin1L"]].Z > a[a["Paddle1L"]].Z);
        Assert.Equal(animal.Recipe.Shell > 0 ? "Turtles" : "Sea reptiles", SpeciesGroups.Of(animal.Recipe));
    }

    /// <summary>The flippers beat, the hind ones at another time than the front ones, and the trunk does not wave.</summary>
    [Theory, MemberData(nameof(Rowers))]
    public void RowersFlyUnderWater(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var swim = Clip(animal, "Swim");
        float[] Heights(string bone) => [.. Enumerable.Range(0, 24).Select(i => At(animal, swim, bone, i / 24f).Y)];
        float[] front = Heights("Fin3L"), hind = Heights("Paddle3L");
        Assert.True(front.Max() - front.Min() > 0.12f, $"{front.Max() - front.Min()}");
        Assert.True(hind.Max() - hind.Min() > 0.03f, $"{hind.Max() - hind.Min()}");
        Assert.True(Math.Abs(Array.IndexOf(front, front.Max()) - Array.IndexOf(hind, hind.Max())) is > 4 and < 20);
        for (int i = 0; i < 24; i++) // both sides together
            Assert.Equal(At(animal, swim, "Fin3L", i / 24f).Y, At(animal, swim, "Fin3R", i / 24f).Y, 0.02f);
        int chest = animal.Anatomy["Chest"];
        foreach (var frame in swim.Frames) Assert.True(Degrees(frame.Rotations[chest], Quaternion.Identity) < 4);
    }

    [Theory, InlineData("Plesiosaurus"), InlineData("Elasmosaurus")]
    public void LongNecksCoilAndStrikeAhead(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var strike = Clip(animal, "Attack");
        float hit = strike.Contact!.Value / strike.Duration;
        float coiled = Enumerable.Range(1, 9).Min(i => At(animal, strike, "Head", hit * i / 10).Z);
        Assert.True(At(animal, strike, "Head", hit).Z > coiled + 0.35f);
        Assert.True(MathF.Abs(At(animal, strike, "Head", hit).X) < 0.12f, "misses");
    }

    [Fact]
    public void AMosasaurRollsWithItsPrey()
    {
        var animal = Animal.Generate(Species.Get("Mosasaurus"));
        var attack = Clip(animal, "Attack");
        int hips = animal.Anatomy["Hips"];
        Assert.Contains(attack.Frames, f => Vector3.Transform(Vector3.UnitY, f.Rotations[hips]).Y < -0.9f);
        Assert.True(Vector3.Transform(Vector3.UnitY, attack.Frames[^1].Rotations[hips]).Y > 0.99f);
    }

    [Theory, MemberData(nameof(Names))]
    public void OnlyThoseWithTeethRoar(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var roar = animal.Clips.FirstOrDefault(c => c.Name == "Roar");
        Assert.Equal(animal.Individual.Teeth > 0.01f, roar is not null);
        if (roar is null) return;
        int jaw = animal.Anatomy["Jaw"];
        Assert.True(Degrees(roar.Frames[roar.Frames.Count / 2].Rotations[jaw], Quaternion.Identity) > 30);
        Assert.True(Degrees(roar.Frames[0].Rotations[jaw], roar.Frames[^1].Rotations[jaw]) < 2);
    }

    /// <summary>Seen from above, the trunk hides under the shell, at every age and with every seed.</summary>
    [Theory, MemberData(nameof(Shelled))]
    public void NothingPokesThroughTheShell(string species)
    {
        foreach (var (seed, youth) in new[] { (1ul, 0f), (2ul, 0f), (3ul, 0.9f), (4ul, 0.4f) })
        {
            var recipe = Species.Get(species);
            (recipe.Seed, recipe.Youth) = (seed, youth);
            var a = new Anatomy(AnimalParameters.Individual(recipe));
            var field = Flesh.Build(a);
            var (middle, half) = a.ShellSpan;
            float wide = a.Recipe.ChestWidth * 0.57f * a.Recipe.Shell, high = a.Recipe.ChestDepth * 0.60f;
            foreach (float z in new[] { -0.7f, -0.4f, 0, 0.3f, 0.5f })
                foreach (float x in new[] { 0, 0.3f, 0.6f })
                {
                    float far = x * x + z * z;
                    var on = a.SwimPoint(middle) with { X = x * wide, Z = Anatomy.SwimZ(middle) + z * half * 2 } + Vector3.UnitY * high * MathF.Pow(1 - far, 0.62f);
                    Assert.True(field.Distance(on) > 0, $"seed {seed}, youth {youth}: skin above the shell at {x}, {z}");
                }
        }
    }

    [Fact]
    public void EverySliderOfTheirsDoesSomething()
    {
        foreach (var p in AnimalParameters.All.Where(p => p.Group == "Sea reptile" || p.Group == "Shell" && p.Only == BodyKind.Fish))
        {
            string species = p.Key is "SeaBeak" or "Shell" or "ShellPlates" or "Snorkel" ? "Sea turtle" : "Plesiosaurus";
            var recipe = Species.Get(species);
            var (least, most) = p.Range(recipe);
            float now = p.Get(recipe);
            var before = Animal.Generate(recipe);
            p.Set(recipe, now - least > most - now ? now - (now - least) * 0.4f : now + (most - now) * 0.4f);
            var after = Animal.Generate(recipe);
            bool same = before.Lods[0].Mesh.Vertices.SequenceEqual(after.Lods[0].Mesh.Vertices) && Clip(before, "Swim").Frames[5].Rotations.SequenceEqual(Clip(after, "Swim").Frames[5].Rotations);
            Assert.False(same, p.Key);
        }
    }

    private static float Degrees(Quaternion p, Quaternion q) => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(Quaternion.Dot(p, q)))) * 180 / MathF.PI;
}
