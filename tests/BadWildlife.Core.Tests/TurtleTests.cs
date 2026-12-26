using System.Numerics;
using Xunit;

namespace BadWildlife.Core.Tests;

/// <summary>Turtles with feet, and what those with flippers do on the beach. What they share with other reptiles is in AnimalTests and ReptileTests, the flippers are in SeaReptileTests.</summary>
public class TurtleTests
{
    private static readonly AnimalRecipe[] Walkers = [.. Species.All.Where(s => s.Body == BodyKind.Reptile && s.Shell > 0)];
    public static TheoryData<string> Names => [.. Walkers.Select(s => s.Species)];
    public static TheoryData<string> Shy => [.. Walkers.Where(s => s.Retract > 0).Select(s => s.Species)];
    public static TheoryData<string> Flippered => [.. Species.All.Where(s => s.Body == BodyKind.Fish && s.Shell > 0).Select(s => s.Species)];

    private static Clip Clip(Animal animal, string name) => animal.Clips.First(c => c.Name == name);
    private static Vector3[] Skin(Animal animal, Clip clip, float share, Func<string, bool>? bones = null)
    {
        var mesh = animal.Lods[0].Mesh;
        var skinned = mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * share));
        return [.. Enumerable.Range(0, mesh.Vertices.Length).Where(i => bones is null || bones(animal.Anatomy.Bones[(int)(mesh.Vertices[i].Joints & 255)].Name)).Select(i => skinned.Vertices[i].Position / animal.Individual.Size)];
    }

    /// <summary>How far outside the edge of the shell the farthest point lies, as a share of the way from the middle.</summary>
    private static float Outside(Animal animal, IEnumerable<Vector3> skin)
    {
        var (length, wide, _) = animal.Anatomy.ShellSize;
        return skin.Max(p => new Vector2(p.X / (wide * (1 - animal.Individual.ShellPear * 0.45f * p.Z / length)), p.Z / length).Length());
    }

    [Fact]
    public void AllTurtlesAreInOneGroup()
    {
        var group = SpeciesGroups.All.First(g => g.Name == "Turtles").Presets.Select(p => p.Species).ToList();
        Assert.Equal(13, group.Count);
        Assert.Contains("Sea turtle", group);
        Assert.Contains("Tortoise", group);
        Assert.All(Walkers, w => Assert.Contains(w.Species, group));
    }

    [Theory, MemberData(nameof(Names))]
    public void OnlyThoseWithRoomInsideHide(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var names = animal.Clips.Select(c => c.Name).ToList();
        foreach (string name in new[] { "Hide", "Hidden", "Emerge" }) Assert.Equal(animal.Individual.Retract > 0.02f, names.Contains(name));
        Assert.Equal(animal.Individual.Swims, names.Contains("Swim"));
        Assert.Contains("OnBack", names);
        Assert.DoesNotContain("DeathRoll", names);
    }

    /// <summary>At every age and for every seed the head, the legs and the tail end up under the shell, and come out again.</summary>
    [Theory, MemberData(nameof(Shy))]
    public void HidingLeavesNothingOutside(string species)
    {
        foreach (var (seed, youth) in new[] { (1ul, 0f), (5ul, 0f), (9ul, 0.9f) })
        {
            var recipe = Species.Get(species);
            (recipe.Seed, recipe.Youth) = (seed, youth);
            var animal = Animal.Generate(recipe);
            // Who folds its neck sideways lets the head show a little.
            float saw = 1.02f + 0.18f * animal.Individual.ShellSaw, loose = (animal.Individual.SideNeck ? 0.20f : 0) + 1.1f * (1 - animal.Individual.Retract);
            Clip hide = Clip(animal, "Hide"), hidden = Clip(animal, "Hidden"), emerge = Clip(animal, "Emerge");
            Assert.True(Outside(animal, Skin(animal, hide, 0)) > 1.2f);
            float left = Outside(animal, Skin(animal, hidden, 0));
            Assert.True(left < saw + loose, $"seed {seed}, youth {youth}: {left}");
            Assert.True(Outside(animal, Skin(animal, hidden, 0.66f)) >= left - 0.01f);
            Assert.Equal(Outside(animal, Skin(animal, hide, 1)), left, 0.03f);
            Assert.Equal(Outside(animal, Skin(animal, emerge, 0)), left, 0.03f);
            Assert.Equal(Outside(animal, Skin(animal, emerge, 1)), Outside(animal, Skin(animal, hide, 0)), 0.03f);
            Assert.False(hide.Loops || emerge.Loops);
            Assert.True(hidden.Loops);
            // It lies on its belly then, not in the ground and not above it.
            Assert.InRange(Skin(animal, hidden, 0).Min(p => p.Y), -0.02f, 0.03f);
        }
    }

    /// <summary>A shell has no holes: every edge of it has a triangle on both sides, but for the edge of its saw.</summary>
    [Theory, MemberData(nameof(Names))]
    public void TheShellIsClosed(string species)
    {
        foreach (int lod in new[] { 0, 1, 2 })
        {
            var animal = Animal.Generate(Species.Get(species));
            var mesh = animal.Lods[lod].Mesh;
            int hips = animal.Anatomy["Hips"];
            float size = animal.Individual.Size;
            // Rays from the middle of the shell in all directions leave through it.
            var (length, wide, edge) = animal.Anatomy.ShellSize;
            var from = new Vector3(0.003f, edge, 0.004f) * size;
            for (int i = 0; i < 60; i++)
            {
                float up = 1 - (i + 0.5f) / 30, around = i * 2.39996f, flat = MathF.Sqrt(1 - up * up);
                var way = new Vector3(MathF.Cos(around) * flat, up, MathF.Sin(around) * flat);
                bool hit = false;
                for (int t = 0; t < mesh.Indices.Length && !hit; t += 3)
                {
                    var (p, q, s) = (mesh.Vertices[(int)mesh.Indices[t]], mesh.Vertices[(int)mesh.Indices[t + 1]], mesh.Vertices[(int)mesh.Indices[t + 2]]);
                    if ((p.Joints & 255) == hips && (q.Joints & 255) == hips && (s.Joints & 255) == hips) hit = Crosses(from, way, p.Position, q.Position, s.Position);
                }
                Assert.True(hit, $"LOD {lod}: a hole towards {way}");
            }
        }
    }

    [Theory, MemberData(nameof(Names))]
    public void ATurtleOnItsBackPointsItsBellyUp(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var clip = Clip(animal, "OnBack");
        int hips = animal.Anatomy["Hips"];
        Assert.True(clip.Loops);
        for (int i = 0; i < 8; i++)
        {
            Assert.True(Vector3.Transform(Vector3.UnitY, clip.Frames[i * (clip.Frames.Count - 1) / 8].Rotations[hips]).Y < -0.85f);
            Assert.InRange(Skin(animal, clip, i / 8f, n => n == "Hips").Min(p => p.Y), -0.02f, 0.02f);
        }
    }

    [Theory, InlineData("Snapping turtle"), InlineData("Snake-necked turtle"), InlineData("Matamata"), InlineData("Softshell turtle")]
    public void LongNecksShootOut(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var strike = Clip(animal, "Attack");
        float hit = strike.Contact!.Value / strike.Duration;
        float Snout(float share) => Skin(animal, strike, share, n => n is "Head" or "Jaw").Max(p => p.Z);
        Assert.True(Snout(hit) > Snout(0) + 0.08f, $"{Snout(hit)} {Snout(0)}");
        Assert.True(Snout(hit * 0.7f) < Snout(0) - 0.05f, "does not draw back");
    }

    /// <summary>A number outside a slider's limits would silently become another one.</summary>
    [Theory, MemberData(nameof(Names))]
    public void EveryVarietyFitsItsSliders(string species)
    {
        var recipe = Species.Get(species);
        var names = Varieties.Of(recipe);
        Assert.True(names.Count >= 2);
        foreach (string variety in names)
        {
            recipe.Variety = variety;
            var settled = Varieties.Settle(recipe);
            foreach (var p in AnimalParameters.All.Where(p => p.Fits(settled)))
                Assert.True(p.Get(settled) >= p.Range(settled).Min - 1e-4f && p.Get(settled) <= p.Range(settled).Max + 1e-4f, $"{variety}: {p.Key} {p.Get(settled)}");
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, animal.Individual.TriangleBudget * 0.95, animal.Individual.TriangleBudget);
            foreach (var lod in animal.Lods) AnimalTests.CheckLevel(lod, animal.Anatomy.Bones.Count);
        }
    }

    /// <summary>With its mouth open, and a worm in it that moves.</summary>
    [Fact]
    public void AnAlligatorSnapperWaitsWithItsMouthOpen()
    {
        var animal = Animal.Generate(Species.Get("Alligator snapper"));
        var idle = Clip(animal, "Idle");
        int jaw = animal.Anatomy["Jaw"], tongue = animal.Anatomy["Tongue"];
        float Open(Pose p) => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(p.Rotations[jaw].W))) * 180 / MathF.PI;
        Assert.True(idle.Frames.Average(Open) > 20);
        Assert.True(idle.Frames.Select(f => f.Rotations[tongue]).Distinct().Count() > 10);
    }

    [Theory, MemberData(nameof(Flippered))]
    public void TurtlesOfTheSeaCrawlUpTheBeach(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var crawl = Clip(animal, "Crawl");
        Assert.True(crawl.Loops && crawl.Speed > 0 && crawl.Speed < Clip(animal, "Swim").Speed / 2);
        for (int i = 0; i < 10; i++) Assert.InRange(Skin(animal, crawl, i / 10f).Min(p => p.Y), -0.01f, 0.02f);
    }

    [Fact]
    public void EveryShellSliderDoesSomething()
    {
        foreach (var p in AnimalParameters.All.Where(p => p.Group == "Shell"))
        {
            var recipe = Species.Get(p.Key is "Webbed" or "Lines" or "CheekPatch" ? "Pond turtle" : "Tortoise");
            if (p.Only is not (null or BodyKind.Reptile) && !p.Fits(recipe)) continue;
            var before = Animal.Generate(recipe);
            var (least, most) = p.Range(recipe);
            float now = p.Get(recipe);
            p.Set(recipe, now - least > most - now ? least + (now - least) * 0.3f : now + (most - now) * 0.6f);
            var after = Animal.Generate(recipe);
            bool same = before.Lods[0].Mesh.Vertices.SequenceEqual(after.Lods[0].Mesh.Vertices) && Clip(before, "Idle").Frames[3].Rotations.SequenceEqual(Clip(after, "Idle").Frames[3].Rotations)
                && Clip(before, "Hide").Frames[^1].Translations.SequenceEqual(Clip(after, "Hide").Frames[^1].Translations);
            Assert.False(same, p.Key);
        }
        Assert.DoesNotContain(AnimalParameters.All, p => p.Group == "Shell" && p.Key.StartsWith("Shell") && p.Key != "Shell" && p.Fits(Species.Get("Crocodile")));
    }

    private static bool Crosses(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, h = Vector3.Cross(way, ac), s = from - a;
        float d = Vector3.Dot(ab, h);
        if (MathF.Abs(d) < 1e-14f) return false;
        float u = Vector3.Dot(s, h) / d;
        var q = Vector3.Cross(s, ab);
        float v = Vector3.Dot(way, q) / d;
        return u >= -1e-3f && v >= -1e-3f && u + v <= 1.002f && Vector3.Dot(ac, q) / d > 0;
    }
}
