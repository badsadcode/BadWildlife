using System.Buffers.Binary;
using System.Numerics;
using System.Text.Json;
using Xunit;

namespace BadWildlife.Core.Tests;

public class AnimalTests
{
    public static TheoryData<string> SpeciesNames => [.. Species.All.Select(s => s.Species)];
    /// <summary>All but fish and whales, which have their origin in their middle; see SeaLifeTests.</summary>
    public static TheoryData<string> LandNames => [.. Species.All.Where(s => s.Body != BodyKind.Fish).Select(s => s.Species)];

    [Theory, MemberData(nameof(SpeciesNames))]
    public void EveryLevelFitsItsBudgetAndUsesIt(string species)
    {
        foreach (int budget in new[] { 400, 1500, 5000 })
            foreach (var style in Enum.GetValues<AnimalStyle>())
            {
                var recipe = Species.Get(species);
                (recipe.TriangleBudget, recipe.Style) = (budget, style);
                var animal = Animal.Generate(recipe);
                Assert.InRange(animal.Lods[0].TriangleCount, budget * 0.95, budget);
                for (int i = 1; i < animal.Lods.Count; i++)
                {
                    Assert.True(animal.Lods[i].TriangleCount < animal.Lods[i - 1].TriangleCount * 0.6);
                    Assert.True(animal.Lods[i].MaxDistance > animal.Lods[i - 1].MaxDistance);
                }
                foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
            }
    }

    internal static void CheckLevel(AnimalLod lod, int bones)
    {
        CheckMesh(lod.Mesh, bones);
        if (lod.Fur is null) return;
        CheckMesh(lod.Fur, bones);
        Assert.All(lod.Fur.Vertices, v => Assert.True(v.Uv.X is >= 0 and <= 1 && v.Uv.Y is >= 0 and <= 1));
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

    [Theory, MemberData(nameof(LandNames))]
    public void StandsOnTheGroundAtTheRequestedHeight(string species)
    {
        var recipe = Species.Get(species);
        recipe.Individuality = 0;
        var (min, max) = Animal.Preview(recipe).Lods[0].Mesh.Bounds();
        Assert.InRange(min.Y, -0.03f * recipe.Size, 0.03f * recipe.Size);
        if (recipe.Body == BodyKind.Snake) Assert.InRange(max.Z - min.Z, recipe.Size * 0.98f, recipe.Size * 1.12f); // its whole length; a rattle comes on top
        else if (recipe.Body == BodyKind.Bat) Assert.InRange(max.X - min.X, recipe.Size * 0.95f, recipe.Size * 1.05f); // from wing tip to wing tip
        else if (recipe.Body == BodyKind.Spider) Assert.InRange(MathF.Sqrt((max.X - min.X) * (max.X - min.X) + (max.Z - min.Z) * (max.Z - min.Z)), recipe.Size * 0.98f, recipe.Size * 1.45f); // between the feet farthest apart
        else if (recipe.Body == BodyKind.Frog) Assert.InRange(max.Z - min.Z, recipe.Size * 0.8f, recipe.Size * 2.8f); // sized by the trunk
        else if (recipe.Body == BodyKind.Seal) Assert.InRange(max.Z - min.Z, recipe.Size * 0.9f, recipe.Size * 1.05f); // its whole length
        else if (recipe.Body == BodyKind.Reptile) Assert.InRange(max.Z - min.Z, recipe.Size * 1.5f, recipe.Size * 5); // sized by the trunk, not by the shoulders
        else Assert.True(max.Y > recipe.Size * 0.95f);
        Assert.Equal(-min.X, max.X, 0.02f * recipe.Size); // both sides match
    }

    /// <summary>The shortest legs taking the shortest steps still take a few frames over each.</summary>
    [Theory, InlineData("Kentrosaurus"), InlineData("Velociraptor"), InlineData("Gecko"), InlineData("Box turtle")]
    public void TinyStepsNeverFlicker(string species)
    {
        var recipe = Species.Get(species);
        foreach (var p in AnimalParameters.All.Where(p => p.Key is "StrideLength" or "LegLength" or "Size" && p.Fits(recipe))) p.Set(recipe, p.Range(recipe).Min);
        Assert.All(Animal.Generate(recipe).Clips, clip => Assert.True(clip.Duration >= 0.079f, $"{clip.Name} {clip.Duration}"));
    }

    /// <summary>Whatever the sliders say, the result must be usable: finite, inside the budget and closed at the seams.</summary>
    [Fact]
    public void WildSliderCombinationsStillGiveUsableAnimals()
    {
        for (int i = 0; i < Species.All.Count; i++)
        {
            var recipe = Species.All[i % Species.All.Count].Clone();
            var rng = new Rng((ulong)i);
            foreach (var p in AnimalParameters.All) if (rng.Value() < 0.5f) p.Set(recipe, rng.Range(p.Min, p.Max));
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, 100, recipe.TriangleBudget);
            foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
            foreach (var clip in animal.Clips)
            {
                Assert.True(clip.Duration is > 0.05f and < 20);
                foreach (var frame in clip.Frames) Assert.All(frame.Rotations, q => Assert.Equal(1, q.Length(), 0.001f));
            }
        }
    }

    // ---------------------------------------------------------------- fur

    [Theory, MemberData(nameof(SpeciesNames))]
    public void FurStaysInsideItsShareAndDisappearsFarAway(string species)
    {
        var recipe = Species.Get(species);
        if (recipe.FurShare == 0) { Assert.All(Animal.Generate(recipe).Lods, l => Assert.Null(l.Fur)); return; }
        foreach (var style in Enum.GetValues<AnimalStyle>())
        {
            recipe.Style = style;
            var animal = Animal.Generate(recipe);
            Assert.NotNull(animal.Lods[0].Fur);
            Assert.InRange(animal.Lods[0].Fur!.TriangleCount, recipe.TriangleBudget * recipe.FurShare * 0.9, recipe.TriangleBudget * recipe.FurShare);
            Assert.NotNull(animal.Lods[1].Fur);
            Assert.Null(animal.Lods[2].Fur);
            Assert.Equal(style == AnimalStyle.Stylized, animal.Lods[0].FurTexture is not null);
        }
        recipe.FurShare = 0;
        Assert.All(Animal.Generate(recipe).Lods, l => Assert.Null(l.Fur));
    }

    /// <summary>Only the tips of tufts swing: their roots stay at the skin, in the rest pose and at a gallop.</summary>
    [Theory, MemberData(nameof(SpeciesNames))]
    public void TuftsStayRootedWhileRunning(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        if (animal.Individual.FurShare == 0) { Assert.Null(animal.Lods[0].Fur); return; } // wool is part of the body
        var run = Clip(animal, "Run");
        for (int f = 0; f < 4; f++)
        {
            var lod = animal.Lods[0].Skinned(Motion.Palette(animal, run, run.Duration * f / 4));
            // A lock of a mane or tail has more joints than a tuft.
            bool locks = animal.Individual.ManeLength > 0 || animal.Individual.LionMane > 0;
            for (int i = 0; i < lod.Fur!.Vertices.Length; i += locks ? 8 : 4)
            {
                var v = lod.Fur.Vertices;
                if (!locks) Assert.Equal((v[i].Joints, v[i].Weights), (v[i + 1].Joints, v[i + 1].Weights));
                if (!locks) Assert.Equal((v[i + 2].Joints, v[i + 2].Weights), (v[i + 3].Joints, v[i + 3].Weights));
                var root = (v[i].Position + v[i + 1].Position) / 2;
                float nearest = float.MaxValue;
                for (int t = 0; t < lod.Mesh.Indices.Length; t += 3)
                    nearest = MathF.Min(nearest, ToTriangle(root, Corner(t), Corner(t + 1), Corner(t + 2)));
                Assert.True(nearest < 0.05f * animal.Individual.Size, $"tuft {i / 4} is {nearest / animal.Individual.Size:0.000} away from the skin");
            }
            Vector3 Corner(int i) => lod.Mesh.Vertices[lod.Mesh.Indices[i]].Position;
        }

        static float ToTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            // Straight above the inside it is the height, elsewhere the distance to the nearest edge.
            var n = Vector3.Cross(b - a, c - a);
            if (n.LengthSquared() > 1e-20f && Inside(a, b) && Inside(b, c) && Inside(c, a)) return MathF.Abs(Vector3.Dot(p - a, Vector3.Normalize(n)));
            return MathF.Min(ToEdge(a, b), MathF.Min(ToEdge(b, c), ToEdge(c, a)));

            bool Inside(Vector3 from, Vector3 to) => Vector3.Dot(Vector3.Cross(to - from, p - from), n) >= 0;
            float ToEdge(Vector3 from, Vector3 to) =>
                Vector3.Distance(p, Vector3.Lerp(from, to, Math.Clamp(Vector3.Dot(p - from, to - from) / MathF.Max((to - from).LengthSquared(), 1e-20f), 0, 1)));
        }
    }

    /// <summary>Patches differ between left and right and between seeds; every other coat is symmetrical.</summary>
    [Fact]
    public void PatchesAreNeverTheSameTwice()
    {
        var recipe = Species.Get("Cow");
        float first = Lopsided(recipe);
        Assert.InRange(first, 0.1f, 0.9f);
        recipe.Seed = 2;
        Assert.NotEqual(first, Lopsided(recipe));
        recipe.Patches = 0;
        Assert.Equal(0, Lopsided(recipe));

        // Share of mirrored vertex pairs with clearly different colours.
        static float Lopsided(AnimalRecipe r)
        {
            var colors = new Dictionary<Vector3, Vector3>();
            foreach (var v in Animal.Preview(r).Lods[0].Mesh.Vertices) colors[v.Position] = v.Color;
            var pairs = colors.Where(c => c.Key.X > 1e-4f && colors.ContainsKey(c.Key with { X = -c.Key.X })).ToList();
            Assert.True(pairs.Count > 200);
            return pairs.Count(c => Vector3.Distance(c.Value, colors[c.Key with { X = -c.Key.X }]) > 0.2f) / (float)pairs.Count;
        }
    }

    [Theory]
    [InlineData(60, 0, 0)] // cow
    [InlineData(0, 70, 0)] // goat
    [InlineData(0, 400, 20)] // ram
    public void HornsGrowOnAdultsOnly(float lift, float curl, float splay)
    {
        var recipe = Species.Get("Cow");
        (recipe.HornLift, recipe.HornCurl, recipe.HornSplay, recipe.HornLength) = (lift, curl, splay + 40, 0.6f);
        var horned = Animal.Generate(recipe);
        Assert.All(horned.Lods, l => Assert.True(l.TriangleCount <= recipe.TriangleBudget));
        recipe.Youth = 1;
        Assert.Equal(0, AnimalParameters.Individual(recipe).HornLength);
        recipe.Youth = 0;
        recipe.HornLength = 0;
        Assert.NotEqual(horned.Lods[0].Bounds(), Animal.Preview(recipe).Lods[0].Bounds());
    }

    /// <summary>Skin that follows a neck bone before reaching its joint gets levered up into a hunch when the neck goes down.</summary>
    [Theory]
    [InlineData("Horse")]
    [InlineData("Cow")]
    [InlineData("Llama")]
    [InlineData("Dog")]
    public void NeckBendsAtItsJoints(string species)
    {
        var a = Animal.Generate(Species.Get(species)).Anatomy;
        var field = Flesh.Build(a);
        Span<float> bones = stackalloc float[a.Bones.Count], parts = stackalloc float[Enum.GetValues<Part>().Length];
        Vector3 start = a[a["Neck"]], middle = a[a["Neck2"]], end = a[a["Head"]];
        field.Describe(field.Surface(Vector3.Lerp(start, middle, 0.25f), Vector3.UnitX), bones, parts);
        Assert.True(bones[a["Neck2"]] + bones[a["Head"]] < 0.1f, "follows the upper neck too early");
        field.Describe(field.Surface(middle, Vector3.UnitX), bones, parts);
        Assert.InRange(bones[a["Neck2"]] + bones[a["Head"]], 0.3f, 0.7f);
        field.Describe(field.Surface(Vector3.Lerp(middle, end, 0.5f), Vector3.UnitX), bones, parts);
        Assert.True(bones[a["Neck2"]] + bones[a["Head"]] > 0.8f, "stays with the lower neck too long");
    }

    [Fact]
    public void CamelsHaveOneHumpOrTwo()
    {
        var recipe = Species.Get("Camel");
        recipe.Individuality = 0;
        Assert.Equal(1, Humps());
        recipe.CamelHumps = 2;
        Assert.Equal(2, Humps());

        int Humps()
        {
            var animal = Animal.Preview(recipe);
            var field = Flesh.Build(animal.Anatomy);
            float hips = animal.Anatomy.HipZ, length = recipe.BodyLength;
            var back = Enumerable.Range(0, 60).Select(i => field.Surface(new Vector3(0, 0.75f, hips + length * i / 59), Vector3.UnitY).Y).ToList();
            return Enumerable.Range(1, 58).Count(i => back[i] > back[i - 1] && back[i] >= back[i + 1] && back[i] > 1.08f);
        }
    }

    /// <summary>Without a texture, a stripe is only sharp if no triangle blends from its dark into its pale colour.</summary>
    [Theory]
    [InlineData("Zebra")]
    [InlineData("Tiger")]
    [InlineData("Giraffe")]
    [InlineData("Cow")]
    public void MarkingsHaveSharpEdges(string species)
    {
        var recipe = Species.Get(species);
        (recipe.CoatColor, recipe.BackColor, recipe.BellyColor, recipe.LegColor, recipe.MuzzleColor, recipe.TailTipColor) = ("#FF0000", "#FF0000", "#FF0000", "#FF0000", "#FF0000", "#FF0000");
        (recipe.StripeColor, recipe.PatchColor) = ("#0000FF", "#0000FF");
        (recipe.InnerEarColor, recipe.FootColor, recipe.FurShare, recipe.Blaze, recipe.NeckCrest) = ("#FF0000", "#FF0000", 0, 0, 0);
        // Soft colours on belly, legs, muzzle and udder fade over the markings on purpose.
        (recipe.CatFace, recipe.SockHeight, recipe.MuzzleBand, recipe.FaceMask, recipe.Bib, recipe.Udder, recipe.TailTip, recipe.BellyHeight, recipe.TailLength) = (0, 0, 0, 0, 0, 0, 0, 0, 0.08f);
        var animal = Animal.Generate(recipe);
        var tail = animal.Anatomy.TailRoot * animal.Individual.Size;
        foreach (var lod in animal.Lods)
        {
            var mesh = lod.Mesh;
            int red = 0, blue = 0, mixed = 0;
            for (int i = 0; i < mesh.Indices.Length; i += 3)
            {
                if (Vector3.Distance(mesh.Vertices[mesh.Indices[i]].Position, tail) < 0.12f * animal.Individual.Size) continue; // banded in rings, not cut
                if (Enumerable.Range(i, 3).Any(k => mesh.Vertices[mesh.Indices[k]].Position.Y < 1.3f * recipe.FootSize * animal.Individual.Size)) continue; // fades into the hoof
                int blues = Enumerable.Range(i, 3).Count(k => mesh.Vertices[mesh.Indices[k]].Color is var c && c.Z > c.X);
                if (blues == 0) red++; else if (blues == 3) blue++; else mixed++;
            }
            Assert.True(red > 0 && blue > 0, $"{lod.Label}: {red} plain, {blue} marked");
            Assert.True(mixed <= mesh.Indices.Length / 3 * 0.015f, $"{lod.Label}: {mixed} of {mesh.Indices.Length / 3} triangles blend");
        }
    }

    /// <summary>Whisker pads make the muzzle wide close to the nose, where a dog's is narrow.</summary>
    [Fact]
    public void CatsHaveABroadShortMuzzle()
    {
        var recipe = Species.Get("Lion");
        recipe.Individuality = 0;
        float cat = Width();
        recipe.CatFace = 0;
        Assert.True(cat > Width() * 1.25f, $"{cat} against {Width()}");

        float Width()
        {
            var a = new Anatomy(AnimalParameters.Individual(recipe));
            var at = a.WhiskerPad.Center with { X = 0 };
            return Flesh.Build(a).Surface(at, Vector3.UnitX).X;
        }
    }

    [Fact]
    public void SpotsShowUpCloseAndNotFarAway()
    {
        var recipe = Species.Get("Lynx");
        (recipe.StripeColor, recipe.FurShare) = ("#0000FF", 0);
        var blue = Animal.Generate(recipe).Lods.Select(l => l.Mesh.Vertices.Count(v => v.Color.Z > v.Color.X * 1.5f)).ToList();
        Assert.True(blue[0] > 200 && blue[1] > 50 && blue[2] == 0, string.Join(" ", blue));
    }

    [Fact]
    public void NoseHornStandsOnTheNoseOfAdultsOnly()
    {
        var recipe = Species.Get("Rhino");
        recipe.Individuality = 0;
        float with = Tip(), young;
        recipe.Youth = 1;
        young = Tip();
        recipe.Youth = 0;
        recipe.NoseHorn = 0;
        Assert.True(with > Tip() + 0.15f, $"{with} against {Tip()}");
        recipe.Youth = 1;
        Assert.Equal(young, Tip(), 3);

        float Tip() => Animal.Preview(recipe).Lods[0].Mesh.Vertices.Max(v => v.Position.Z);
    }

    /// <summary>A fleece makes the body bigger but leaves face and lower legs bare, and costs no extra triangles or draw call.</summary>
    [Fact]
    public void WoolCoversTheBodyButNotTheFace()
    {
        var recipe = Species.Get("Sheep");
        recipe.Individuality = 0;
        var woolly = Animal.Preview(recipe);
        recipe.Wool = 0;
        var shorn = Animal.Preview(recipe);
        Assert.Null(woolly.Lods[0].Fur);
        Assert.True(woolly.Lods[0].TriangleCount <= recipe.TriangleBudget);
        float size = recipe.Size;
        float nose = woolly.Anatomy.Nose.Z * size - 0.02f, hips = woolly.Anatomy.HipZ * size;
        Assert.InRange(Width(woolly, p => MathF.Abs(p.Z - hips) < 0.1f && p.Y > size * 0.6f) / Width(shorn, p => MathF.Abs(p.Z - hips) < 0.1f && p.Y > size * 0.6f), 1.1f, 1.9f);
        Assert.InRange(Width(woolly, p => p.Z > nose) / Width(shorn, p => p.Z > nose), 0.8f, 1.2f);
        Assert.InRange(Width(woolly, p => p.Y < size * 0.2f) / Width(shorn, p => p.Y < size * 0.2f), 0.9f, 1.1f);

        static float Width(Animal animal, Func<Vector3, bool> where) => animal.Lods[0].Mesh.Vertices.Where(v => where(v.Position)).Max(v => v.Position.X);
    }

    [Theory]
    [InlineData(0.01f)]
    [InlineData(0.03f)]
    [InlineData(0.7f)]
    public void ManesOfAnyLengthWork(float length)
    {
        var recipe = Species.Get("Horse");
        (recipe.ManeLength, recipe.Individuality) = (length, 0);
        Assert.NotNull(Animal.Preview(recipe).Lods[0].Fur);
    }

    /// <summary>A mane falls to one side of the neck, and which side depends on the seed.</summary>
    [Fact]
    public void ManeFallsToOneSide()
    {
        var recipe = Species.Get("Horse");
        recipe.TailHair = 0;
        var sides = new HashSet<bool>();
        for (ulong seed = 1; seed <= 8; seed++)
        {
            recipe.Seed = seed;
            var animal = Animal.Generate(recipe);
            float skull = animal.Anatomy.Skull.Z * animal.Individual.Size;
            // Tips behind the head; the forelock hangs in front.
            var tips = animal.Lods[0].Fur!.Vertices.Where((_, i) => i % 8 >= 6).Select(v => v.Position).Where(p => p.Z < skull - 0.05f).ToList();
            Assert.True(tips.Count > 40);
            bool left = tips[0].X > 0;
            Assert.All(tips, t => Assert.True(left == t.X > 0, $"seed {seed}: a lock lies on the wrong side"));
            sides.Add(left);
        }
        Assert.Equal(2, sides.Count);
    }

    [Fact]
    public void OnlyCutOutFurBringsATexture()
    {
        var recipe = Species.Get("Wolf");
        Assert.Equal((2, 1), Count(recipe));
        recipe.Style = AnimalStyle.LowPoly;
        Assert.Equal((2, 0), Count(recipe));
        recipe.FurShare = 0;
        Assert.Equal((1, 0), Count(recipe));

        static (int Materials, int Textures) Count(AnimalRecipe r)
        {
            var animal = Animal.Generate(r);
            byte[] glb = GlbWriter.Encode(animal, "Wolf", animal.Lods);
            using var json = JsonDocument.Parse(glb.AsMemory(20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))));
            return (json.RootElement.GetProperty("materials").GetArrayLength(), json.RootElement.TryGetProperty("textures", out var t) ? t.GetArrayLength() : 0);
        }
    }

    /// <summary>Recipe files from before fur existed must give the same animal as before: without any.</summary>
    [Fact]
    public void RecipesWithoutFurSettingsHaveNone() =>
        Assert.All(Animal.Generate(AnimalRecipe.FromJson("{\"Species\":\"Old\"}")).Lods, l => Assert.Null(l.Fur));

    [Fact]
    public void RecipesSurviveJsonAndBadValuesAreHandled()
    {
        var recipe = Species.Get("Boar");
        Assert.Equal(recipe.ToJson(), AnimalRecipe.FromJson(recipe.ToJson()).ToJson());
        recipe.TriangleBudget = -5;
        recipe.BodyLength = 900;
        Assert.InRange(Animal.Generate(recipe).Lods[0].TriangleCount, 50, AnimalParameters.MinimumBudget);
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
        foreach (var clip in animal.Clips.Where(c => c.Loops && c.Name is not ("Fly" or "Glide" or "Swim" or "DeathRoll" or "Roost" or "Dangle" or "Hidden" or "OnBack")))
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
                    if (a.Y > 0.002f * size || b.Y > 0.002f * size) continue; // still landing
                    planted++;
                    float slide = MathF.Abs(b.Z - a.Z + clip.Speed * step) / size;
                    Assert.True(slide < 0.02f, $"{clip.Name} {leg.Name} slides {slide:0.000} at frame {f}");
                    Assert.True(MathF.Abs(b.X - a.X) < 0.01f * size, $"{clip.Name} {leg.Name} drifts sideways at frame {f}");
                }
                Assert.True(planted >= 1, $"{clip.Name} {leg.Name} never touches the ground");
            }
        }
    }

    private static Clip Clip(Animal animal, string name) => animal.Clips.First(c => c.Name == name);

    private static Vector3 Toe(Animal animal, Clip clip, Leg leg, float time) =>
        Vector3.Transform(leg.Toe * animal.Individual.Size, Motion.Palette(animal, clip, time)[leg.Foot]);

    [Theory, MemberData(nameof(LandNames))]
    public void MovementsLoopWithoutJumps(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        string[] trot = animal.Individual.Trots ? ["Trot"] : [];
        Assert.Equal(["Idle", "Walk", .. trot, "Run", "Eat", "Look", "Attack", .. animal.Individual.Attack == AttackKind.Snap && !animal.Anatomy.Turtle ? ["DeathRoll"] : Array.Empty<string>(), .. animal.Anatomy.Seal ? ["Bark"] : Array.Empty<string>(), .. animal.Anatomy.Dino ? ["Roar"] : Array.Empty<string>(), .. animal.Individual.Swims ? ["Swim"] : Array.Empty<string>(), .. animal.Anatomy.Turtle && animal.Individual.Retract > 0 ? ["Hide", "Hidden", "Emerge"] : Array.Empty<string>(), .. animal.Anatomy.Turtle ? ["OnBack"] : Array.Empty<string>(), .. animal.Individual.Trumpets ? ["Trumpet"] : Array.Empty<string>(), .. animal.Anatomy.Frog && animal.Individual.VocalSac > 0 ? ["Croak"] : Array.Empty<string>(), .. animal.Anatomy.Bat ? ["Roost"] : Array.Empty<string>(), .. animal.Anatomy.Spider && animal.Individual.Dangles ? ["Dangle"] : Array.Empty<string>(), .. animal.Anatomy.Bird || animal.Anatomy.Bat ? ["Flap"] : Array.Empty<string>(), .. animal.Individual.Flies ? ["TakeOff", "Fly", "Glide", "Land"] : Array.Empty<string>(), .. animal.Individual.Crows ? ["Crow"] : Array.Empty<string>(), "Death"], animal.Clips.Select(c => c.Name));
        if (trot.Length > 0) Assert.InRange(Clip(animal, "Trot").Speed, Clip(animal, "Walk").Speed * 1.3f, Clip(animal, "Run").Speed * 0.8f);
        Assert.True(Clip(animal, "Run").Speed > Clip(animal, "Walk").Speed * 2);
        foreach (var clip in animal.Clips)
        {
            Assert.Equal(clip.Name is not ("Death" or "TakeOff" or "Land" or "Attack" or "Roar" or "Hide" or "Emerge"), clip.Loops);
            Assert.Contains(clip.Name, Motion.ClipNames);
            Assert.Equal(clip.Loops, ReferenceEquals(clip.Frames[0], clip.Frames[^1]));
            for (int f = 1; f < clip.Frames.Count; f++)
                for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
                {
                    float dot = MathF.Min(1, MathF.Abs(Quaternion.Dot(clip.Frames[f - 1].Rotations[b], clip.Frames[f].Rotations[b])));
                    float degrees = 2 * MathF.Acos(dot) * 180 / MathF.PI;
                    Assert.True(degrees < (clip.Name == "Run" || animal.Anatomy.Frog || animal.Anatomy.Bat ? 62 : 40), $"{clip.Name}: {animal.Anatomy.Bones[b].Name} jumps {degrees:0} degrees at frame {f}");
                }
        }
    }

    [Theory, MemberData(nameof(LandNames))]
    public void AttacksHitStayAboveTheGroundAndEndAsTheyBegin(string species)
    {
        foreach (float youth in new[] { 0, 0.9f })
        {
            var recipe = Species.Get(species);
            recipe.Youth = youth;
            Assert.All(youth > 0 || species is not ("Wolf" or "Cow" or "Rabbit" or "Elephant" or "Goose" or "Eagle" or "Horned frog" or "Tree frog" or "Iguana" or "Frilled lizard" or "Rattlesnake" or "Wolf spider" or "Walrus" or "Dilophosaurus" or "Triceratops") ? [recipe.Attack] : Motion.Attacks(recipe).Prepend(recipe.Attack).Distinct(), kind =>
            {
                recipe.Attack = kind;
                CheckAttack(Animal.Generate(recipe), $"{kind} at youth {youth}");
            });
        }
    }

    private static void CheckAttack(Animal animal, string what)
    {
        var clip = Clip(animal, "Attack");
        float size = animal.Individual.Size;
        Assert.InRange(clip.Contact!.Value, clip.Duration * 0.2f, clip.Duration * 0.8f);
        for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
        {
            Assert.True(MathF.Abs(Quaternion.Dot(clip.Frames[0].Rotations[b], clip.Frames[^1].Rotations[b])) > 0.999f, $"{what}: {animal.Anatomy.Bones[b].Name} does not come back");
            Assert.True(Vector3.Distance(clip.Frames[0].Translations[b], clip.Frames[^1].Translations[b]) < 0.01f, $"{what}: {animal.Anatomy.Bones[b].Name} does not come back");
        }
        foreach (var leg in animal.Anatomy.Legs)
            foreach (float at in new[] { 0, clip.Duration }) Assert.True(MathF.Abs(Toe(animal, clip, leg, at).Y) < 0.02f * size, $"{what}: {leg.Name} starts or ends off the ground");
        var mesh = animal.Lods[1].Mesh;
        for (int i = 0; i <= 24; i++)
        {
            float low = mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * i / 24)).Bounds().Min.Y / size;
            Assert.True(low > -0.06f, $"{what}: {low:0.00} into the ground at {i / 24f:0.00}");
        }
    }

    [Theory, InlineData("Wolf", AttackKind.Bite), InlineData("Lion", AttackKind.Swipe), InlineData("Bear", AttackKind.Swipe), InlineData("Deer", AttackKind.Butt), InlineData("Rhino", AttackKind.Butt), InlineData("Horse", AttackKind.Kick), InlineData("Elephant", AttackKind.Tusks), InlineData("Goose", AttackKind.Peck), InlineData("Eagle", AttackKind.Talons)]
    public void EveryKindOfAnimalFightsItsOwnWay(string species, AttackKind own)
    {
        // Its own way is the same movement as asking for it by name.
        var recipe = Species.Get(species);
        recipe.Attack = AttackKind.None;
        if (species == "Bear") recipe.Attack = own;
        var free = Clip(Animal.Generate(recipe), "Attack");
        recipe.Attack = own == AttackKind.Tusks ? AttackKind.None : own;
        var named = Clip(Animal.Generate(recipe), "Attack");
        Assert.Equal(named.Duration, free.Duration);
        Assert.Equal(named.Frames[20].Rotations, free.Frames[20].Rotations);
    }

    [Fact]
    public void ReptilesOpenTheirMouthsShootTheirTonguesAndSpreadTheirFrills()
    {
        var croc = Animal.Generate(Species.Get("Crocodile"));
        Assert.True(Clip(croc, "Attack").Frames.Max(f => Degrees(f.Rotations[croc.Anatomy["Jaw"]])) > 25);

        var chameleon = Animal.Generate(Species.Get("Chameleon"));
        var shot = Clip(chameleon, "Attack");
        float Front(float time) => chameleon.Lods[0].Mesh.Skinned(Motion.Palette(chameleon, shot, time)).Bounds().Max.Z / chameleon.Individual.Size;
        Assert.True(Front(shot.Contact!.Value) > Front(0) + 1, "the tongue falls short");

        var frilled = Animal.Generate(Species.Get("Frilled lizard"));
        var threat = Clip(frilled, "Attack");
        float Wide(float share) { var (min, max) = frilled.Lods[0].Mesh.Skinned(Motion.Palette(frilled, threat, threat.Duration * share)).Bounds(); return max.Y - min.Y; }
        Assert.True(Wide(0.4f) > Wide(0) * 1.4f, "the frill stays shut");

        static float Degrees(Quaternion q) => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(q.W))) * 180 / MathF.PI;
    }

    [Theory, MemberData(nameof(LandNames))]
    public void EatingBringsTheMouthToTheGroundButNotIntoIt(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var eat = Clip(animal, "Eat");
        var a = animal.Anatomy;
        float size = animal.Individual.Size, nearest = float.MaxValue;
        for (int i = 0; i < 60; i++)
        {
            var palette = Motion.Palette(animal, eat, eat.Duration * i / 60);
            // An elephant's nose is the tip of its trunk.
            var nose = animal.Individual.Trumpets ? Vector3.Transform(a.TrunkPoint(1) * size, palette[a["Trunk6"]]) : Vector3.Transform(a.Nose * size, palette[a["Head"]]);
            // A snake eats with its mouth wide open: the tip of its lower jaw goes down, and the nose stays up.
            if (a.Snake) nose = Vector3.Transform(a.HeadPoint(0, a.Mouth.Height, a.Recipe.HeadSize * 0.7f + a.Recipe.MuzzleLength) * size, palette[a["Jaw"]]);
            // So does a frog's chin.
            if (a.Frog) nose.Y = animal.Lods[0].Mesh.Skinned(palette).Vertices.Where(v => v.Joint(0) == a["Jaw"]).Min(v => v.Position.Y);
            // A walrus stands on its tusks before its nose gets there, and an elephant seal on its nose bag.
            if (a.Seal) nose.Y = animal.Lods[0].Mesh.Skinned(palette).Vertices.Where(v => v.Joint(0) == a["Head"] || v.Joint(0) == a["Jaw"]).Min(v => v.Position.Y);
            nearest = MathF.Min(nearest, nose.Y / size);
            Assert.True(animal.Lods[0].Mesh.Skinned(palette).Bounds().Min.Y > -0.04f * size, $"sinks into the ground at {i / 60f:0.00}");
        }
        // The tallest dinosaurs eat what others cannot reach.
        if (a.Dino && a.Recipe.NeckLength > 0.9f && a.Recipe.NeckAngle > 35) Assert.True(nearest > 1);
        else Assert.InRange(nearest, a.Frog || a.Seal ? -0.04f : 0, 0.16f);
    }

    [Theory, InlineData("Elephant"), InlineData("Asian elephant"), InlineData("Mammoth")]
    public void TrunksHangClearOfTheGroundFeedTheMouthAndRiseToTrumpet(string species)
    {
        for (ulong seed = 1; seed <= 4; seed++)
        {
            var recipe = Species.Get(species);
            (recipe.Seed, recipe.Youth) = (seed, seed == 4 ? 0.8f : 0);
            var animal = Animal.Generate(recipe);
            var a = animal.Anatomy;
            float size = animal.Individual.Size;
            Assert.InRange(a.TrunkPoint(1).Y, 0.05f, 0.35f);
            Vector3 Tip(Clip clip, float t) => Vector3.Transform(a.TrunkPoint(1) * size, Motion.Palette(animal, clip, clip.Duration * t)[a["Trunk6"]]) / size;
            var eat = Clip(animal, "Eat");
            float reach = Enumerable.Range(0, 60).Min(i => Vector3.Distance(Tip(eat, i / 60f), a.TrunkPoint(0)));
            Assert.True(reach < 0.45f, $"the trunk stays {reach:0.00} away from the mouth");
            Assert.True(Tip(Clip(animal, "Trumpet"), 0.5f).Y > a.TrunkPoint(0).Y + 0.05f, "the trunk is not raised");
        }
    }

    [Fact]
    public void OneSliderCoversAnyAnimalInFur()
    {
        foreach (string species in Species.All.Where(s => s.Body is not (BodyKind.Fish or BodyKind.Seal)).Select(s => s.Species)) // swimmers stay sleek
        {
            var recipe = Species.Get(species);
            var plain = Animal.Generate(recipe).Lods[0];
            recipe.Shaggy = 1;
            var furry = Animal.Generate(recipe).Lods[0];
            Assert.True(furry.Fur is not null, $"{recipe.Species} stays bare");
            Assert.True(furry.Fur!.TriangleCount >= Math.Max(80, plain.Fur?.TriangleCount * 0.8 ?? 0), $"{recipe.Species} has only {furry.Fur.TriangleCount} fur triangles");
            Assert.True(furry.TriangleCount <= recipe.TriangleBudget);
        }
    }

    [Theory, InlineData("Dog", 4), InlineData("Bear", 5), InlineData("Camel", 2)]
    public void PawsHaveSeparateToes(string species, int toes)
    {
        var recipe = Species.Get(species);
        Assert.Equal(toes, recipe.Toes);
        int Count(int wanted)
        {
            recipe.Toes = wanted;
            return Animal.Generate(recipe).Lods[0].TriangleCount;
        }
        for (int wanted = 2; wanted <= 5; wanted++) Assert.InRange(Count(wanted), recipe.TriangleBudget * 0.95, recipe.TriangleBudget);
    }

    [Theory, MemberData(nameof(LandNames))]
    public void DeathEndsLyingStillOnTheGround(string species)
    {
        var recipe = Species.Get(species);
        for (ulong seed = 1; seed <= 3; seed++)
        {
            recipe.Seed = seed;
            recipe.Individuality = 1;
            var animal = Animal.Generate(recipe);
            var death = Clip(animal, "Death");
            float size = animal.Individual.Size;
            int hips = animal.Anatomy["Hips"];
            for (int f = 0; f < death.Frames.Count; f++)
            {
                float lowest = animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, death, death.Duration * f / (death.Frames.Count - 1))).Bounds().Min.Y / size;
                Assert.True(lowest is > -0.12f and < 0.06f, $"seed {seed}: lowest point at {lowest:0.000} in frame {f}");
            }
            if (!animal.Anatomy.Seal && !animal.Anatomy.Reptile && !animal.Anatomy.Bat && !animal.Anatomy.Spider) Assert.True(death.Frames[^1].Translations[hips].Y < animal.Anatomy[hips].Y * 0.6f); // low to begin with
            float upright = Vector3.Dot(Vector3.Transform(Vector3.UnitY, death.Frames[^1].Rotations[hips]), Vector3.UnitY);
            Assert.True(upright < (animal.Anatomy.Seal ? 0.4f : 0.2f), // a fat seal does not roll all the way over
                $"hips still upright: {upright:0.00}");
            for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
            {
                Assert.True(MathF.Abs(Quaternion.Dot(death.Frames[^1].Rotations[b], death.Frames[^3].Rotations[b])) > 0.9999f, $"{animal.Anatomy.Bones[b].Name} still moves");
                Assert.True(Vector3.Distance(death.Frames[^1].Translations[b], death.Frames[^3].Translations[b]) < 0.005f, $"{animal.Anatomy.Bones[b].Name} still moves");
            }
            // It plays once: later times hold the last frame.
            Assert.Equal(Motion.Palette(animal, death, death.Duration), Motion.Palette(animal, death, death.Duration * 3));
        }
    }

    /// <summary>Hair tips trail the body, but never farther than their own length, and only if asked to.</summary>
    [Theory, MemberData(nameof(SpeciesNames))]
    public void HairSwaysWithinLimits(string species)
    {
        var recipe = Species.Get(species);
        var loose = Animal.Generate(recipe);
        recipe.FurSway = 0;
        var stiff = Animal.Generate(recipe);
        Assert.Empty(stiff.Anatomy.FurBones);
        Assert.Equal(loose.Lods[0].TriangleCount, stiff.Lods[0].TriangleCount);
        var a = loose.Anatomy;
        float hair = MathF.Max(recipe.FurLength, recipe.ManeLength * 0.6f) * 1.2f; // individuals differ a little
        foreach (var clip in loose.Clips)
            foreach (var (parent, fur) in a.FurBones)
            {
                float far = clip.Frames.Max(f => Vector3.Distance(f.Translations[fur], a[fur] - a[parent]));
                Assert.InRange(far, hair * 0.02f, hair * 0.46f);
            }
    }

    // ---------------------------------------------------------------- birds

    public static TheoryData<string> Birds => [.. Species.All.Where(s => s.Body == BodyKind.Bird).Select(s => s.Species)];

    [Theory, MemberData(nameof(Birds))]
    public void BirdsHaveTwoLegsTwoWingsAndASmallSkeleton(string species)
    {
        var a = Animal.Generate(Species.Get(species)).Anatomy;
        Assert.Equal(2, a.Legs.Count);
        Assert.Equal(a["WingR"], a.Opposite(a["WingL"]));
        Assert.Equal(-1, a.Find("EarL"));
        Assert.True(a.Bones.Count <= (a.Recipe.Crows ? 24 : 23));
    }

    /// <summary>A walking hen's head hangs still over the ground for more than half of each step.</summary>
    [Fact]
    public void AWalkingHensHeadHoldsStill()
    {
        var hen = Animal.Generate(Species.Get("Chicken"));
        var walk = Clip(hen, "Walk");
        float size = hen.Individual.Size, step = walk.Duration / 60;
        int still = Enumerable.Range(0, 60).Count(i => MathF.Abs(Head(i + 1).Z - Head(i).Z + walk.Speed * step) < 0.25f * walk.Speed * step);
        Assert.InRange(still, 25, 45);
        Assert.InRange(Enumerable.Range(0, 60).Max(i => Head(i).Y) - Enumerable.Range(0, 60).Min(i => Head(i).Y), 0, 0.03f * size);

        Vector3 Head(int i) => Vector3.Transform(hen.Anatomy.Skull * size, Motion.Palette(hen, walk, i * step)[hen.Anatomy["Head"]]);
    }

    [Fact]
    public void ChicksWearDownAndNoComb()
    {
        var recipe = Species.Get("Rooster");
        recipe.Youth = 1;
        var chick = Animal.Generate(recipe);
        Assert.Equal(recipe.DownColor, chick.Individual.CoatColor);
        Assert.Equal(0, chick.Individual.Comb + chick.Individual.Wattles + chick.Individual.Sickles);
        Assert.True(chick.Individual.Size < recipe.Size / 2);
    }

    /// <summary>Beak, comb and toes stand clear of the body, so inside-out ones would show.</summary>
    [Theory, MemberData(nameof(Birds))]
    public void PartsOfBirdsAreNotInsideOut(string species)
    {
        var recipe = Species.Get(species);
        recipe.Style = AnimalStyle.LowPoly;
        var mesh = Animal.Generate(recipe).Lods[0].Mesh;
        var groups = Enumerable.Range(0, mesh.TriangleCount).Select(i => (A: mesh.Vertices[mesh.Indices[i * 3]], B: mesh.Vertices[mesh.Indices[i * 3 + 1]], C: mesh.Vertices[mesh.Indices[i * 3 + 2]]))
            .Where(t => Vector3.Max(t.A.Position, Vector3.Max(t.B.Position, t.C.Position)).Y < recipe.Size * (recipe.Talons > 0 ? 0.10f : 0.05f)).ToList();
        Assert.NotEmpty(groups);
        // Upward faces of the feet must lie above downward ones.
        float up = groups.Where(t => t.A.Normal.Y > 0.7f).Average(t => t.A.Position.Y), down = groups.Where(t => t.A.Normal.Y < -0.7f).Select(t => t.A.Position.Y).DefaultIfEmpty(0).Average();
        Assert.True(up > down);
    }

    /// <summary>Games draw only the outside of a triangle, so its corners must run the way its normals point.</summary>
    [Theory, MemberData(nameof(ReptileNames))]
    public void PartsOfReptilesFrogsBatsSpidersAndSwimmersAreNotInsideOut(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        Assert.All(animal.Lods.Take(2), lod =>
        {
            var mesh = lod.Mesh;
            int wrong = 0;
            for (int i = 0; i < mesh.Indices.Length; i += 3)
            {
                Vertex a = mesh.Vertices[mesh.Indices[i]], b = mesh.Vertices[mesh.Indices[i + 1]], c = mesh.Vertices[mesh.Indices[i + 2]];
                var face = Vector3.Cross(b.Position - a.Position, c.Position - a.Position);
                if (face.Length() > 1e-9f && Vector3.Dot(Vector3.Normalize(face), Vector3.Normalize(a.Normal + b.Normal + c.Normal)) < -0.3f) wrong++;
            }
            Assert.InRange(wrong, 0, mesh.TriangleCount / 100);
        });
    }

    public static TheoryData<string> ReptileNames => [.. Species.All.Where(s => s.Body is BodyKind.Dinosaur or BodyKind.Reptile or BodyKind.Snake or BodyKind.Frog or BodyKind.Bat or BodyKind.Spider or BodyKind.Fish or BodyKind.Seal).Select(s => s.Species)];

    // ---------------------------------------------------------------- frogs

    public static TheoryData<string> FrogNames => [.. Species.All.Where(s => s.Body == BodyKind.Frog).Select(s => s.Species)];

    [Theory, MemberData(nameof(FrogNames))]
    public void FrogsLeaveTheGroundWithAllFeetWhenTheyHop(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var run = Clip(animal, "Run");
        float highest = Enumerable.Range(0, 40).Max(i => animal.Anatomy.Legs.Min(l => Toe(animal, run, l, run.Duration * i / 40).Y)) / animal.Individual.Size;
        Assert.True(highest > 0.05f, $"only {highest:0.000}");
    }

    [Theory, MemberData(nameof(FrogNames))]
    public void CroakingBlowsUpTheThroat(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        if (animal.Individual.VocalSac <= 0) return;
        var croak = Clip(animal, "Croak");
        int sac = animal.Anatomy["Sac"];
        var spread = Enumerable.Range(0, 40).Select(i => animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, croak, croak.Duration * i / 40)).Vertices.Where(v => v.Joint(0) == sac).Min(v => v.Position.Y)).ToList();
        Assert.True(spread.Max() - spread.Min() > 0.03f * animal.Individual.Size, $"{(spread.Max() - spread.Min()) / animal.Individual.Size:0.000}");
    }

    // ---------------------------------------------------------------- bats

    public static TheoryData<string> BatNames => [.. Species.All.Where(s => s.Body == BodyKind.Bat).Select(s => s.Species)];

    [Theory, MemberData(nameof(BatNames))]
    public void RoostingBatsHangByTheirToesBelowTheOrigin(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var roost = Clip(animal, "Roost");
        float size = animal.Individual.Size;
        for (int i = 0; i < 20; i++)
        {
            float time = roost.Duration * i / 20;
            foreach (var leg in animal.Anatomy.Legs) Assert.InRange(Toe(animal, roost, leg, time).Y / size, 0, 0.09f);
            var (min, max) = animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, roost, time)).Bounds();
            Assert.InRange(max.Y / size, -0.01f, 0.04f);
            Assert.True(max.X - min.X < (max.Y - min.Y) * 1.1f, "the wings are not wrapped");
            Assert.True(Vector3.Transform(animal.Anatomy[animal.Anatomy["Head"]] * size, Motion.Palette(animal, roost, time)[animal.Anatomy["Head"]]).Y < Toe(animal, roost, animal.Anatomy.Legs[0], time).Y - 0.1f * size);
        }
    }

    [Theory, MemberData(nameof(BatNames))]
    public void BatsFoldTheirWingsKeepThemOffTheGroundAndFly(string species)
    {
        var recipe = Species.Get(species);
        recipe.Individuality = 0;
        var animal = Animal.Generate(recipe);
        float size = animal.Individual.Size;
        Assert.True(Wide("Idle", 0) < Wide("Glide", 0) * 0.55f, $"folded {Wide("Idle", 0) / size:0.00}, open {Wide("Glide", 0) / size:0.00}");
        Assert.True(High("Fly", 0) > High("Fly", 0.5f) + 0.2f * size);
        foreach (string name in new[] { "Idle", "Walk", "Run", "Eat", "Look", "Attack", "Flap" })
            for (int i = 0; i < 24; i++)
            {
                float low = Skinned(name, i / 24f).Bounds().Min.Y / size;
                Assert.True(low > -0.06f, $"{name} at {i}/24: {low:0.000}");
            }
        Same("TakeOff", 0.9999f, "Fly", 0);
        Same("Land", 0, "Fly", 0);
        Same("Land", 0.9999f, "Idle", 0);

        AnimalMesh Skinned(string name, float t) => animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, Clip(animal, name), t * Clip(animal, name).Duration));
        float Wide(string name, float t) => Skinned(name, t).Bounds().Max.X;
        float High(string name, float t) => Skinned(name, t).Vertices.MaxBy(v => v.Position.X).Position.Y;
        void Same(string one, float at, string other, float then) =>
            Assert.True(Skinned(one, at).Vertices.Zip(Skinned(other, then).Vertices).Max(p => Vector3.Distance(p.First.Position, p.Second.Position)) < 0.06f * size, $"{one} does not meet {other}");
    }

    /// <summary>Between the clips' poses the skin must neither tear away nor balloon.</summary>
    [Theory, MemberData(nameof(BatNames))]
    public void WingSkinNeverStretchesFar(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var mesh = animal.Lods[0].Mesh;
        var skin = Enumerable.Range(0, mesh.Indices.Length / 3).Select(i => mesh.Indices[(i * 3)..(i * 3 + 3)])
            .Where(t => t.Any(v => animal.Anatomy.Bones[mesh.Vertices[v].Joint(0)].Name.StartsWith("Skin"))).ToList();
        Assert.NotEmpty(skin);
        float rest = skin.Sum(t => Area(mesh, t));
        foreach (var clip in animal.Clips)
            for (int i = 0; i < 12; i++)
            {
                var posed = mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * i / 12));
                Assert.True(skin.Sum(t => Area(posed, t)) < rest * 1.35f, $"{clip.Name} at {i}/12: {skin.Sum(t => Area(posed, t)) / rest:0.00} times");
            }
        static float Area(AnimalMesh m, int[] t) => Vector3.Cross(m.Vertices[t[1]].Position - m.Vertices[t[0]].Position, m.Vertices[t[2]].Position - m.Vertices[t[0]].Position).Length() / 2;
    }

    [Theory, MemberData(nameof(FrogNames)), MemberData(nameof(BatNames)), MemberData(nameof(SpiderNames))]
    public void EveryFrogBatAndSpiderVarietyWorks(string species)
    {
        var recipe = Species.Get(species);
        var names = Varieties.Of(recipe);
        Assert.True(names.Count >= 2);
        foreach (string variety in names)
        {
            recipe.Variety = variety;
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, animal.Individual.TriangleBudget * 0.95, animal.Individual.TriangleBudget);
            foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
        }
    }

    // ---------------------------------------------------------------- spiders

    public static TheoryData<string> SpiderNames => [.. Species.All.Where(s => s.Body == BodyKind.Spider).Select(s => s.Species)];

    /// <summary>At any moment of a walk or run at least three feet carry the spider, and some of them on each side.</summary>
    [Theory, MemberData(nameof(SpiderNames))]
    public void SpidersAlwaysStandOnFeetOfBothSides(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        Assert.Equal(8, animal.Anatomy.Legs.Count);
        foreach (string name in new[] { "Walk", "Run" })
            for (int i = 0; i < 32; i++)
            {
                var clip = Clip(animal, name);
                var down = animal.Anatomy.Legs.Where(l => Toe(animal, clip, l, clip.Duration * i / 32).Y < 0.01f * animal.Individual.Size).ToList();
                Assert.True(down.Count >= 3 && down.Any(l => l.Left) && down.Any(l => !l.Left), $"{name}: {down.Count} feet down at {i / 32f:0.00}");
            }
    }

    /// <summary>The knees of a spider are the highest part of its legs, and no abdomen drags over the ground.</summary>
    [Theory, MemberData(nameof(SpiderNames))]
    public void SpidersKeepTheirKneesUpAndTheirAbdomensOffTheGround(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        foreach (var leg in a.Legs) Assert.True(a[leg.Lower].Y > a[leg.Upper].Y && a[leg.Lower].Y > a[leg.Shank].Y);
        var mesh = animal.Lods[0].Mesh;
        int abdomen = a["Abdomen"];
        foreach (var clip in animal.Clips.Where(c => c.Name is not ("Death" or "Dangle")))
            for (int i = 0; i < 16; i++)
            {
                float low = mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * i / 16)).Vertices.Where(v => v.Joint(0) == abdomen).Min(v => v.Position.Y);
                Assert.True(low > -0.01f * animal.Individual.Size, $"{clip.Name} drags its abdomen at {i / 16f:0.00}");
            }
    }

    [Fact]
    public void ADanglingSpiderHangsBelowItsThreadAndADeadOneLiesOnItsBack()
    {
        var animal = Animal.Generate(Species.Get("Black widow"));
        var a = animal.Anatomy;
        var dangle = Clip(animal, "Dangle");
        for (int i = 0; i < 12; i++)
        {
            var palette = Motion.Palette(animal, dangle, dangle.Duration * i / 12);
            Assert.True(Vector3.Transform(a.AbdomenAt(1) * animal.Individual.Size, palette[a["Abdomen"]]).Length() < 0.02f * animal.Individual.Size);
            Assert.True(Vector3.Transform(a.Skull * animal.Individual.Size, palette[a["Hips"]]).Y < -animal.Individual.Size);
        }
        var death = Clip(animal, "Death");
        Assert.True(Vector3.Transform(Vector3.UnitY, death.Frames[^1].Rotations[a["Hips"]]).Y < -0.8f);
        Assert.False(Species.Get("Tarantula").Dangles);
    }

    /// <summary>Only a polished animal gets another material, so files of the others stay as they were.</summary>
    [Fact]
    public void ShineMakesTheExportedMaterialSmoother()
    {
        Assert.Contains("\"roughnessFactor\":0.85", Json("House spider"));
        Assert.Contains("\"roughnessFactor\":0.2", Json("Black widow"));

        static string Json(string species)
        {
            var animal = Animal.Generate(Species.Get(species));
            return System.Text.Encoding.ASCII.GetString(GlbWriter.Encode(animal, "Spider", animal.Lods));
        }
    }

    // ---------------------------------------------------------------- snakes

    public static TheoryData<string> SnakeNames => [.. Species.All.Where(s => s.Body == BodyKind.Snake).Select(s => s.Species)];

    /// <summary>A slithering body follows its own track: every part moves the way it points, never sideways.</summary>
    [Theory, MemberData(nameof(SnakeNames))]
    public void SnakesDoNotSlideSideways(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        float size = animal.Individual.Size;
        foreach (string name in new[] { "Walk", "Run" })
        {
            var clip = Clip(animal, name);
            const int steps = 60;
            float dt = clip.Duration / steps, slip = 0, travel = 0, still = float.MaxValue;
            for (int i = 0; i < steps; i++)
            {
                var (before, after) = (Motion.Palette(animal, clip, i * dt), Motion.Palette(animal, clip, (i + 1) * dt));
                for (int k = 4; k < a.Coils.Count; k++) // the front is carried
                {
                    int bone = a.Coils[k];
                    var middle = (a.CoilJoints[k] + a.CoilJoints[k + 1]) / 2 * size;
                    var moved = Vector3.Transform(middle, after[bone]) - Vector3.Transform(middle, before[bone]) + Vector3.UnitZ * clip.Speed * dt;
                    var ahead = Vector3.TransformNormal(Vector3.UnitZ, before[bone]);
                    slip += MathF.Abs(moved.X * ahead.Z - moved.Z * ahead.X);
                    travel += moved.Length();
                    still = MathF.Min(still, moved.Length() / (clip.Speed * dt));
                }
            }
            if (animal.Recipe.Gait == GaitKind.Sidewind) Assert.True(still < 0.05f, $"{name}: nothing lies still, {still:0.00}");
            else Assert.True(slip < 0.08f * travel, $"{name}: {slip / travel:0.00} of the way is sideways");
        }
    }

    [Theory, MemberData(nameof(SnakeNames))]
    public void StrikesReachAheadWithOpenJaws(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var clip = Clip(animal, "Attack");
        float hit = clip.Contact!.Value, size = animal.Individual.Size;
        // From where it drew back to, in shares of its own length.
        float back = Enumerable.Range(0, 20).Min(i => Nose(hit * i / 20).Z), reach = (Nose(hit).Z - back) / animal.Recipe.Size;
        Assert.True(reach > 0.12f, $"only {reach:0.000} of its length");
        Assert.True(clip.Frames.Max(f => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(f.Rotations[animal.Anatomy["Jaw"]].W)))) > 0.6f);
        Assert.Equal(animal.Individual.Fangs > 0.005f, animal.Anatomy.Find("Fangs") >= 0);

        Vector3 Nose(float time) => Vector3.Transform(animal.Anatomy.Nose * size, Motion.Palette(animal, clip, time)[animal.Anatomy["Head"]]);
    }

    [Fact]
    public void CobrasFoldTheirHoodsToSlither()
    {
        var cobra = Animal.Generate(Species.Get("Cobra"));
        float open = Wide("Attack", Clip(cobra, "Attack").Contact!.Value), shut = Wide("Walk", 0);
        Assert.True(open > shut * 1.8f, $"{open:0.00} open, {shut:0.00} folded");

        // Between the outermost points of the skin around the neck, across the neck.
        float Wide(string name, float time)
        {
            var a = cobra.Anatomy;
            var mesh = cobra.Lods[0].Mesh;
            var posed = mesh.Skinned(Motion.Palette(cobra, Clip(cobra, name), time));
            int left = Far(1), right = Far(-1);
            return Vector3.Distance(posed.Vertices[left].Position, posed.Vertices[right].Position);
            int Far(int side) => Enumerable.Range(0, mesh.Vertices.Length).Where(i => mesh.Vertices[i].Position.Z > a.ShoulderZ * cobra.Individual.Size).MaxBy(i => mesh.Vertices[i].Position.X * side);
        }
    }

    [Theory, MemberData(nameof(SnakeNames))]
    public void EverySnakeVarietyWorks(string species)
    {
        var recipe = Species.Get(species);
        foreach (string variety in Varieties.Of(recipe))
        {
            Varieties.Choose(recipe, variety);
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, recipe.TriangleBudget * 0.95, recipe.TriangleBudget);
            foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
        }
    }

    [Fact]
    public void SlidersOnlyShowUpWhereTheyDoSomething()
    {
        AnimalRecipe hen = Species.Get("Chicken"), cow = Species.Get("Cow");
        AnimalParameter Of(string key) => AnimalParameters.All.First(p => p.Key == key);
        Assert.True(Of("Udder").Fits(cow) && !Of("Udder").Fits(hen));
        Assert.True(Of("Comb").Fits(hen) && !Of("Comb").Fits(cow));
        Assert.True(Of("NeckLength").Fits(hen) && Of("NeckLength").Fits(cow));
    }

    // ---------------------------------------------------------------- flapping and crowing

    [Theory, InlineData("Chicken"), InlineData("Rooster"), InlineData("Duck"), InlineData("Goose"), InlineData("Turkey"), InlineData("Pigeon"), InlineData("Eagle"), InlineData("Owl"), InlineData("Crow"), InlineData("Seagull")]
    public void FlappingOpensBothWingsAndKeepsTheFeetDown(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var flap = Clip(animal, "Flap");
        var mesh = animal.Lods[0].Mesh;
        float size = animal.Individual.Size, widest = 0;
        int wing = animal.Anatomy["WingL"];
        int tip = Enumerable.Range(0, mesh.Vertices.Length).Where(i => mesh.Vertices[i].Joint(0) == wing || mesh.Vertices[i].Joint(0) == animal.Anatomy["HandL"]).MinBy(i => mesh.Vertices[i].Position.Z);
        float rest = mesh.Vertices[tip].Position.X, high = float.MinValue, low = float.MaxValue;
        for (int i = 0; i <= 120; i++)
        {
            var posed = mesh.Skinned(Motion.Palette(animal, flap, flap.Duration * i / 120));
            var (min, max) = posed.Bounds();
            Assert.InRange(min.Y, -0.02f * size, 0.02f * size);
            Assert.Equal(-min.X, max.X, 0.03f * size);
            widest = MathF.Max(widest, posed.Vertices[tip].Position.X);
            high = MathF.Max(high, posed.Vertices[tip].Position.Y);
            low = MathF.Min(low, posed.Vertices[tip].Position.Y);
        }
        Assert.True(widest > rest + animal.Individual.WingLength * size * 0.5f, $"{rest / size:0.00} to {widest / size:0.00}");
        Assert.True(high - low > animal.Individual.WingLength * size * 0.7f);
    }

    [Fact]
    public void OnlyGrownRoostersCrowAndTheyOpenTheirBeaks()
    {
        Assert.Equal(["Rooster"], Species.All.Where(s => s.Crows).Select(s => s.Species));
        var animal = Animal.Generate(Species.Get("Rooster"));
        var crow = Clip(animal, "Crow");
        int jaw = animal.Anatomy["Jaw"];
        float widest = crow.Frames.Max(f => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(f.Rotations[jaw].W))));
        Assert.InRange(widest, 0.5f, 1);
        Assert.All(animal.Clips.Where(c => c.Name is not ("Crow" or "Attack")), c => Assert.All(c.Frames, f => Assert.True(MathF.Abs(f.Rotations[jaw].W) > 0.9999f)));
        var chick = Species.Get("Rooster");
        chick.Youth = 0.9f;
        Assert.DoesNotContain(Animal.Generate(chick).Clips, c => c.Name == "Crow");
    }

    // ---------------------------------------------------------------- flying

    [Theory, MemberData(nameof(Birds))]
    public void FlyingBirdsTuckUpTheirFeetAndLieLevel(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        float size = animal.Individual.Size;
        foreach (string name in new[] { "Fly", "Glide" })
        {
            var clip = Clip(animal, name);
            Assert.InRange(clip.Speed, 6, 20);
            for (int i = 0; i < 24; i++)
            {
                var palette = Motion.Palette(animal, clip, clip.Duration * i / 24);
                foreach (var leg in a.Legs)
                {
                    Vector3 toe = Vector3.Transform(leg.Toe * size, palette[leg.Foot]), hip = Vector3.Transform(a[leg.Upper] * size, palette[leg.Upper]);
                    Assert.True(toe.Z < hip.Z - 0.1f * size, "feet trail behind");
                    Assert.True(toe.Y > leg.Toe.Y * size + 0.04f * size, "and are pulled up");
                }
                Vector3 head = Vector3.Transform(a.Skull * size, palette[a["Head"]]), hips = Vector3.Transform(a[a["Hips"]] * size, palette[a["Hips"]]);
                Assert.True(head.Z - hips.Z > MathF.Abs(head.Y - hips.Y));
            }
        }
    }

    /// <summary>A game can play stand, take-off, flight, landing and stand one after the other without a jump.</summary>
    [Theory, MemberData(nameof(Birds))]
    public void TakeOffAndLandingJoinStandingAndFlight(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        Pose stand = Clip(animal, "Idle").Frames[0], flight = Clip(animal, "Fly").Frames[0];
        Clip up = Clip(animal, "TakeOff"), down = Clip(animal, "Land");
        Same(stand, up.Frames[0]);
        Same(flight, up.Frames[^1]);
        Same(flight, down.Frames[0]);
        Same(stand, down.Frames[^1]);

        // Up to 1.5 degrees: a tail still swings a little in flight, and has settled when a clip that plays once begins or ends.
        void Same(Pose expected, Pose actual)
        {
            for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
            {
                Assert.True(MathF.Abs(Quaternion.Dot(expected.Rotations[b], actual.Rotations[b])) > 0.9999f, animal.Anatomy.Bones[b].Name);
                Assert.True(Vector3.Distance(expected.Translations[b], actual.Translations[b]) < 0.001f, animal.Anatomy.Bones[b].Name);
            }
        }
    }

    [Theory, MemberData(nameof(Birds))]
    public void FeetStandStillUntilTakeOffAndAfterLanding(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        float size = animal.Individual.Size;
        foreach (string name in new[] { "TakeOff", "Land" })
        {
            var clip = Clip(animal, name);
            float contact = Assert.NotNull(clip.Contact);
            Assert.InRange(contact, 0.2f * clip.Duration, 0.8f * clip.Duration);
            for (int i = 0; i <= 60; i++)
            {
                float time = clip.Duration * i / 60;
                var palette = Motion.Palette(animal, clip, time);
                // In the air the game holds the bird high enough for its wings.
                float lowest = name == "TakeOff" == time <= contact ? animal.Lods[0].Mesh.Skinned(palette).Bounds().Min.Y : animal.Anatomy.Legs.Min(l => Vector3.Transform(l.Toe * size, palette[l.Foot]).Y);
                Assert.True(lowest > -0.025f * size, $"{name} sinks {lowest / size:0.000} into the ground at {time:0.00} s");
                if (name == "TakeOff" ? time < contact : time > contact)
                    foreach (var leg in animal.Anatomy.Legs)
                        Assert.True(Vector3.Distance(Vector3.Transform(leg.Toe * size, palette[leg.Foot]), leg.Toe * size) < 0.012f * size, $"{name} {leg.Name} moves at {time:0.00} s");
            }
        }
        Assert.All(animal.Clips.Where(c => c.Name is not ("TakeOff" or "Land" or "Attack")), c => Assert.Null(c.Contact));
    }

    [Theory, MemberData(nameof(Birds))]
    public void WingsBeatOnTheGroundWithoutHittingIt(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var flap = Clip(animal, "Flap");
        for (int i = 0; i < 80; i++)
            Assert.True(animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, flap, flap.Duration * i / 80)).Bounds().Min.Y > -0.02f * animal.Individual.Size);
    }

    /// <summary>Long wings unfold to nearly twice their length, and the hand bends when they rise.</summary>
    [Theory, InlineData("Eagle", 1.7f), InlineData("Seagull", 1.7f), InlineData("Crow", 1.4f), InlineData("Chicken", 0.8f)]
    public void OpenWingsReachFartherThanFoldedOnes(string species, float times)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        float size = animal.Individual.Size, folded = animal.Individual.WingLength * size;
        var glide = animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, Clip(animal, "Glide"), 0));
        float reach = glide.Vertices.Where(v => v.Joint(0) == a["HandL"]).Max(v => v.Position.X) - a[a["WingL"]].X * size;
        Assert.InRange(reach / folded, times, times + 0.5f);
        var bends = Clip(animal, "Fly").Frames.Select(f => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(f.Rotations[a["HandL"]].W)))).ToList();
        Assert.True(bends.Max() - bends.Min() > 0.25f);
    }

    /// <summary>An egg on legs is fine on the ground, but not in the air. Nothing may change while the bird stands.</summary>
    [Theory, MemberData(nameof(Birds))]
    public void BodiesGetSlimmerInFlight(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        int hips = a["Hips"], keel = a["Keel"];
        foreach (var lod in animal.Lods)
        {
            var body = Enumerable.Range(0, lod.Mesh.Vertices.Length).Where(i => lod.Mesh.Vertices[i].Joint(0) == hips || lod.Mesh.Vertices[i].Joint(0) == keel).ToList();
            var glide = Motion.Palette(animal, Clip(animal, "Glide"), 0);
            float before = Depth(lod.Mesh), after = Depth(lod.Mesh.Skinned(glide), glide[hips]);
            Assert.InRange(after / before, 0.55f, 0.85f);

            // Measured along the trunk's own axis.
            float Depth(AnimalMesh mesh, Matrix4x4? turn = null)
            {
                var up = turn is { } m ? Vector3.TransformNormal(a.Trunk.Above, m) : a.Trunk.Above;
                var heights = body.Select(i => Vector3.Dot(mesh.Vertices[i].Position, up)).ToList();
                return heights.Max() - heights.Min();
            }
        }
        foreach (string name in new[] { "Idle", "Walk", "Run", "Eat", "Look", "Flap", "Death" })
            Assert.All(Clip(animal, name).Frames, f => Assert.True(Vector3.Distance(f.Translations[keel], a[keel] - a[hips]) < 1e-5f));
    }

    [Fact]
    public void ExportTellsWhenTheFeetLeaveAndTouchTheGround()
    {
        var animal = Animal.Generate(Species.Get("Duck"));
        byte[] glb = GlbWriter.Encode(animal, "Duck", animal.Lods);
        using var json = JsonDocument.Parse(glb.AsMemory(20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))));
        foreach (var node in json.RootElement.GetProperty("animations").EnumerateArray())
        {
            string name = node.GetProperty("name").GetString()!;
            bool told = node.GetProperty("extras").TryGetProperty("contact", out var contact);
            Assert.Equal(name is "TakeOff" or "Land" or "Attack", told);
            if (told) Assert.Equal(Clip(animal, name).Contact!.Value, contact.GetSingle(), 0.001f);
        }
    }

    /// <summary>A bone without a track stays at rest in the engine, so it has to rest in the clip as well, not just hold still.</summary>
    [Theory, InlineData("Eagle"), InlineData("Rooster"), InlineData("Deer"), InlineData("Bear")]
    public void ExportOnlyLeavesOutBonesAtRest(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var bones = animal.Anatomy.Bones;
        byte[] glb = GlbWriter.Encode(animal, species, animal.Lods);
        using var json = JsonDocument.Parse(glb.AsMemory(20, BinaryPrimitives.ReadInt32LittleEndian(glb.AsSpan(12))));
        foreach (var node in json.RootElement.GetProperty("animations").EnumerateArray())
        {
            var clip = Clip(animal, node.GetProperty("name").GetString()!.Replace("-loop", ""));
            var tracks = node.GetProperty("channels").EnumerateArray().Select(c => c.GetProperty("target")).Select(t => (t.GetProperty("node").GetInt32(), t.GetProperty("path").GetString())).ToHashSet();
            for (int b = 1; b < bones.Count; b++)
            {
                var rest = bones[b].Position - bones[bones[b].Parent].Position;
                if (!tracks.Contains((b, "translation"))) Assert.All(clip.Frames, f => Assert.True(Vector3.Distance(f.Translations[b], rest) < 1e-5f, $"{clip.Name} {bones[b].Name}"));
                if (!tracks.Contains((b, "rotation"))) Assert.All(clip.Frames, f => Assert.True(MathF.Abs(f.Rotations[b].W) > 0.99999f, $"{clip.Name} {bones[b].Name}"));
            }
        }
    }

    /// <summary>The flight feathers hide in the folded wing and make the open one broader.</summary>
    [Theory, MemberData(nameof(Birds))]
    public void QuillsHideInTheFoldedWingAndSlideOut(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        int[] wing = [animal.Anatomy["WingL"], animal.Anatomy["HandL"]], quills = [animal.Anatomy["QuillsL"], animal.Anatomy["HandQuillsL"]];
        float size = animal.Individual.Size;
        foreach (var lod in animal.Lods)
        {
            var (wingMin, wingMax) = Box(lod.Mesh, wing);
            var (min, max) = Box(lod.Mesh, quills);
            Assert.True(Vector3.Min(min - wingMin, wingMax - max) is var room && MathF.Min(room.X, MathF.Min(room.Y, room.Z)) > -0.002f * size, $"{lod.Label} {room / size}");
            var glide = lod.Mesh.Skinned(Motion.Palette(animal, Clip(animal, "Glide"), 0));
            // Along the inner wing; the tip is swept back.
            float inner = 0.6f * glide.Vertices.Max(v => v.Position.X);
            Assert.True(Back(wing) - Back(quills) > 0.06f * size, $"{lod.Label} {(Back(wing) - Back(quills)) / size}");
            float Back(int[] bones) => glide.Vertices.Where(v => bones.Contains(v.Joint(0)) && v.Position.X < inner).Min(v => v.Position.Z);
        }

        static (Vector3 Min, Vector3 Max) Box(AnimalMesh mesh, int[] bones)
        {
            var points = mesh.Vertices.Where(v => bones.Contains(v.Joint(0))).Select(v => v.Position).ToList();
            return (points.Aggregate(Vector3.Min), points.Aggregate(Vector3.Max));
        }
    }

    [Fact]
    public void ChicksDoNotFly()
    {
        Assert.Equal(10, Species.All.Count(s => s.Flies && s.Body == BodyKind.Bird));
        var chick = Species.Get("Duck");
        chick.Youth = 0.9f;
        var animal = Animal.Generate(chick);
        Assert.DoesNotContain(animal.Clips, c => c.Name is "TakeOff" or "Fly" or "Glide" or "Land");
        Assert.Equal(-1, animal.Anatomy.Find("QuillsL"));
    }

    // ---------------------------------------------------------------- varieties

    [Fact]
    public void TheSeedPicksAHensVarietyAndNamingOneFixesIt()
    {
        var recipe = Species.Get("Chicken");
        int kinds = Varieties.Of(recipe).Count;
        var coats = new HashSet<(string, float)>();
        for (int seed = 0; seed <= kinds; seed++)
        {
            recipe.Seed = (ulong)seed;
            var r = Varieties.Settle(recipe);
            if (seed > 0) coats.Add((r.CoatColor, r.Speckles));
            recipe.Variety = "white";
            Assert.Equal("#F0ECE2", AnimalParameters.Individual(recipe).CoatColor);
            recipe.Variety = Varieties.BySeed;
        }
        Assert.Equal(kinds, coats.Count);
        recipe.Seed = ulong.MaxValue;
        Varieties.Settle(recipe);
    }

    [Fact]
    public void SettledColoursGiveTheSameAnimalAndCanBeChanged()
    {
        var recipe = Species.Get("Chicken");
        recipe.Seed = 4;
        var settled = Varieties.Settle(recipe);
        Assert.Equal("", settled.Variety);
        Assert.Equal(Animal.Preview(recipe).Lods[0].Mesh.Vertices, Animal.Preview(settled).Lods[0].Mesh.Vertices);
        settled.CoatColor = "#112233";
        Assert.Equal("#112233", AnimalParameters.Individual(settled).CoatColor);
    }

    [Fact]
    public void UnknownVarietiesAreRefusedAndOldRecipesKeepTheirColours()
    {
        var recipe = Species.Get("Chicken");
        recipe.Variety = "Tartan";
        Assert.Throws<FormatException>(() => AnimalRecipe.FromJson(recipe.ToJson()));
        var cow = Species.Get("Cow");
        cow.Variety = "White";
        Assert.Throws<FormatException>(() => Animal.Preview(cow));
        // Saved before there were varieties.
        var old = AnimalRecipe.FromJson("""{ "Species": "Chicken", "Body": "Bird", "Seed": 3, "CoatColor": "#A5602E" }""");
        Assert.Equal("#A5602E", AnimalParameters.Individual(old).CoatColor);
    }

    [Fact]
    public void EveryVarietyFitsItsBudgetAtEverySize()
    {
        var recipe = Species.Get("Chicken");
        foreach (string variety in Varieties.Of(recipe))
            foreach (int budget in new[] { 400, 1000, 4000 })
            {
                (recipe.Variety, recipe.TriangleBudget) = (variety, budget);
                var animal = Animal.Generate(recipe);
                Assert.InRange(animal.Lods[0].TriangleCount, budget * 0.95, budget);
                foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
            }
    }

    /// <summary>Seed 1 must keep giving the preset, so old projects do not change.</summary>
    [Theory, InlineData("Horse"), InlineData("Dog"), InlineData("Cat"), InlineData("Cow")]
    public void BreedsStartWithThePresetAndAllWork(string species)
    {
        var recipe = Species.Get(species);
        var preset = Species.Get(species);
        preset.Variety = "";
        Assert.Equal(Varieties.BySeed, recipe.Variety);
        Assert.Equal(preset.ToJson(), Varieties.Settle(recipe).ToJson());
        var looks = new HashSet<string>();
        foreach (string breed in Varieties.Of(recipe))
        {
            recipe.Variety = breed;
            var settled = Varieties.Settle(recipe);
            Assert.True(looks.Add(settled.ToJson()), breed);
            // Nothing a slider could not show: a number outside its limits would silently become another one.
            Assert.Equal(settled.ToJson(), AnimalParameters.Sanitize(settled).ToJson());
            var animal = Animal.Generate(recipe);
            Assert.True(animal.Lods[0].TriangleCount <= settled.TriangleBudget, breed);
        }
    }

    [Fact]
    public void ANewBreedLeavesNothingOfTheLastOne()
    {
        var dog = Species.Get("Dog");
        Varieties.Choose(dog, "Dachshund");
        Assert.True(Varieties.Settle(dog).BodyLength > 1.5f);
        Varieties.Write(dog); // its own look now, as after moving a slider
        (dog.Seed, dog.Youth, dog.TriangleBudget) = (7, 0.2f, 900);
        Varieties.Choose(dog, "Husky");
        var expected = Species.Get("Dog");
        (expected.Variety, expected.Seed, expected.Youth, expected.TriangleBudget) = ("Husky", 7, 0.2f, 900);
        Assert.Equal(Varieties.Settle(expected).ToJson(), Varieties.Settle(dog).ToJson());
    }

    [Fact]
    public void ALionsManeSurroundsTheNeckAndIsPalestAtTheFace()
    {
        var lion = Species.Get("Lion");
        lion.Individuality = 0;
        var animal = Animal.Generate(lion);
        var hair = animal.Lods[0].Fur!.Vertices.Where(v => v.Position.Z > 0).ToArray();
        var skull = animal.Anatomy.Skull * lion.Size;
        Assert.Contains(hair, v => v.Position.Y > skull.Y);
        Assert.Contains(hair, v => v.Position.Y < 0.55f * lion.Size);
        Assert.InRange(hair.Count(v => v.Position.X > 0) / (float)hair.Length, 0.4f, 0.6f);
        var sorted = hair.OrderBy(v => Vector3.Distance(v.Position, skull)).Select(v => v.Color.X).ToArray();
        int part = sorted.Length / 4;
        Assert.True(sorted[..part].Average() > 1.5f * sorted[^part..].Average());
        lion.Youth = 1;
        Assert.Equal(0, Animal.Generate(lion).Individual.LionMane);
    }

    [Fact]
    public void ALionsManeKeepsItsShapeWithoutLocks()
    {
        var lion = Species.Get("Lion");
        (lion.Individuality, lion.FurShare) = (0, 0);
        var bare = Species.Get("Lion");
        (bare.Individuality, bare.FurShare, bare.LionMane) = (0, 0, 0);
        var skull = Animal.Preview(lion).Anatomy.Skull * lion.Size;
        foreach (int lod in new[] { 0, 1, 2 })
        {
            var (with, without) = (Head(lion, lod), Head(bare, lod));
            Assert.True(with.Max(p => p.Y) > without.Max(p => p.Y) + 0.02f, $"LOD{lod} has a bare crown");
            Assert.True(with.Max(p => p.X) > without.Max(p => p.X) + 0.02f, $"LOD{lod} has bare cheeks");
        }
        // Skin only: what is behind the forehead, without the ears' own mesh parts being any higher than the crown.
        Vector3[] Head(AnimalRecipe r, int lod) => Animal.Generate(r).Lods[lod].Mesh.Vertices.Select(v => v.Position).Where(p => p.Z > skull.Z - r.HeadSize * r.Size && p.Z < skull.Z && p.Y > skull.Y - r.HeadSize * r.Size).ToArray();
    }

    [Theory]
    [InlineData("ManeFullness")]
    [InlineData("ManeCrown")]
    [InlineData("ManeCheeks")]
    [InlineData("ManeChest")]
    [InlineData("ManeDark")]
    [InlineData("ManeWild")]
    public void EveryManeSliderShowsAndOnlyOnAMane(string property)
    {
        var parameter = AnimalParameters.All.Single(p => p.Key == property);
        Assert.NotEqual(Json("Lion", 0), Json("Lion", 1));
        Assert.Equal(Json("Wolf", 0), Json("Wolf", 1));

        string Json(string species, float value)
        {
            var r = Species.Get(species);
            r.Individuality = 0;
            parameter.Set(r, value);
            var lod = Animal.Preview(r).Lods[0];
            return string.Join(" ", lod.Mesh.Vertices.Concat(lod.Fur?.Vertices ?? []).Select(v => $"{v.Position}{v.Color}"));
        }
    }

    // ---------------------------------------------------------------- creatures that never were

    public static TheoryData<string> Creatures() => [.. Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "examples"), "*.json").Select(f => Path.GetFileName(f).Split('.')[0])];
    private static AnimalRecipe Creature(string name) => AnimalRecipe.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "examples", name + ".wildlife.json")));

    [Theory, MemberData(nameof(Creatures))]
    public void ExampleCreaturesFitTheirBudgetAndStayAboveTheGround(string name)
    {
        var recipe = Creature(name);
        for (int size = 0; size < 3; size++, recipe.TriangleBudget /= 2)
        {
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, 100, recipe.TriangleBudget);
            foreach (var lod in animal.Lods) CheckLevel(lod, animal.Anatomy.Bones.Count);
            if (size > 0) continue;
            foreach (var clip in animal.Clips.Where(c => c.Name is not ("Fly" or "Glide" or "TakeOff" or "Land"))) // the ground is far below
                for (int i = 0; i <= 8; i++)
                    Assert.True(animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * i / 8)).Bounds().Min.Y > -0.07f * animal.Individual.Size, $"{clip.Name} at {i}/8");
        }
    }

    [Theory]
    [InlineData("Sail", 0.4f, 0f)]
    [InlineData("SpikeSize", 0.3f, 0f)]
    [InlineData("SpikeSize", 0.3f, 1f)]
    public void BackOrnamentsFaceOutwards(string property, float size, float plate)
    {
        var recipe = Species.Get("Pig");
        (recipe.Style, recipe.SpikeColor, recipe.SpikePlate, recipe.Individuality) = (AnimalStyle.LowPoly, "#00FF00", plate, 0);
        typeof(AnimalRecipe).GetProperty(property)!.SetValue(recipe, size);
        var mesh = Animal.Generate(recipe).Lods[0].Mesh;
        var green = mesh.Vertices.Where(v => v.Color.Y > 0.3f && v.Color.X < 0.2f * v.Color.Y).ToList();
        Assert.True(green.Count > 20);
        Assert.True(green.Where(v => v.Normal.X > 0.7f).Average(v => v.Position.X) > green.Where(v => v.Normal.X < -0.7f).Average(v => v.Position.X));
    }

    [Theory]
    [InlineData("HornPairs", 3f, "Goat")]
    [InlineData("HornSet", 0.6f, "Goat")]
    [InlineData("HornTwist", 1f, "Goat")]
    [InlineData("MiddleHorn", 0.4f, "Horse")]
    [InlineData("Fangs", 0.2f, "Lynx")]
    [InlineData("SpikeSize", 0.2f, "Boar")]
    [InlineData("Sail", 0.3f, "Boar")]
    [InlineData("Tails", 9f, "Fox")]
    [InlineData("TailClub", 0.1f, "Wolf")]
    [InlineData("TailSpikes", 0.2f, "Wolf")]
    [InlineData("TailFin", 0.3f, "Wolf")]
    [InlineData("FrontLegs", 1.5f, "Horse")]
    [InlineData("HindLegs", 0.6f, "Horse")]
    [InlineData("HeadScale", 1.7f, "Dog")]
    [InlineData("FootScale", 2f, "Bear")]
    [InlineData("ClawScale", 3f, "Bear")]
    [InlineData("Wings", 1.5f, "Horse")]
    public void EveryFantasySliderChangesTheAnimalAndDefaultsToNothing(string property, float value, string species)
    {
        var recipe = Species.Get(species);
        var slider = AnimalParameters.All.Single(p => p.Key == property);
        float plain = slider.Get(recipe);
        Assert.Equal(plain, slider.Get(new AnimalRecipe()));
        var before = Animal.Preview(recipe).Lods[0].Mesh.Vertices.Select(v => v.Position).ToArray();
        slider.Set(recipe, value);
        Assert.NotEqual(before, Animal.Preview(recipe).Lods[0].Mesh.Vertices.Select(v => v.Position).ToArray());
        slider.Set(recipe, plain);
        Assert.Equal(before, Animal.Preview(recipe).Lods[0].Mesh.Vertices.Select(v => v.Position).ToArray());
    }

    [Theory]
    [InlineData("Horse", 1.7f, 0)]
    [InlineData("Wolf", 1.7f, 1)]
    [InlineData("Rabbit", 2.6f, 1)]
    [InlineData("Giraffe", 2.6f, 0)]
    public void WingedBeastsFoldTheirWingsAndFly(string species, float length, int skin)
    {
        var recipe = Species.Get(species);
        (recipe.Wings, recipe.WingsSkin, recipe.Individuality) = (length, skin, 0);
        var animal = Animal.Generate(recipe);
        int first = animal.Anatomy["WingL"];
        float size = animal.Individual.Size, width = Wide("Idle", 0);
        Assert.Equal(["Flap", "TakeOff", "Fly", "Glide", "Land"], animal.Clips.Select(c => c.Name).Where(n => n is "Flap" or "TakeOff" or "Fly" or "Glide" or "Land"));
        Assert.True(width < length * size * 0.65f, $"folded {width / size:0.00}");
        Assert.InRange(Wide("Glide", 0) / size, length * 0.9f, length * 1.35f);
        // Down in the second half of a beat's fall, up again at its start.
        Assert.True(High("Fly", 0) > High("Fly", 0.5f) + length * size * 0.5f);
        foreach (var name in new[] { "Idle", "Walk", "Run", "Eat", "Flap", "TakeOff", "Land" })
        {
            var clip = Clip(animal, name);
            for (int i = 0; i < 24; i++)
            {
                float time = clip.Duration * i / 24;
                if (name == "TakeOff" && time > clip.Contact || name == "Land" && time < clip.Contact) continue;
                float low = Wing(clip, time).Min(v => v.Position.Y);
                Assert.True(low > 0, $"{name} at {i}/24: a wing is {low / size:0.00} below the ground");
            }
        }
        // Starts and ends where the neighbouring clips do.
        Same("TakeOff", 0.9999f, "Fly", 0);
        Same("Land", 0, "Fly", 0);
        Same("Land", 0.9999f, "Idle", 0);

        IEnumerable<Vertex> Wing(Clip clip, float time) => animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, clip, time)).Vertices.Where(v => v.Joint(0) >= first);
        float Wide(string name, float t) => Wing(Clip(animal, name), t * Clip(animal, name).Duration).Max(v => v.Position.X);
        float High(string name, float t) => Wing(Clip(animal, name), t * Clip(animal, name).Duration).Max(v => v.Position.Y);
        void Same(string one, float at, string other, float then)
        {
            var (a, b) = (Wing(Clip(animal, one), at * Clip(animal, one).Duration).ToList(), Wing(Clip(animal, other), then * Clip(animal, other).Duration).ToList());
            Assert.True(a.Zip(b).Max(p => Vector3.Distance(p.First.Position, p.Second.Position)) < 0.12f * size, $"{one} does not meet {other}");
        }
    }

    [Fact]
    public void ShortWingsOnlyFlapAndTheYoungCannotFly()
    {
        var recipe = Species.Get("Horse");
        recipe.Wings = 0.6f;
        Assert.DoesNotContain(Animal.Preview(recipe).Clips, c => c.Name == "Fly");
        Assert.Contains(Animal.Preview(recipe).Clips, c => c.Name == "Flap");
        (recipe.Wings, recipe.Youth) = (1.7f, 1);
        Assert.False(AnimalParameters.Individual(recipe).Flies);
        var duck = Species.Get("Duck");
        duck.Wings = 2; // a bird has its own
        Assert.Equal(-1, new Anatomy(AnimalParameters.Individual(duck)).Find("FanAL"));
    }

    [Fact]
    public void LongerLegsLeaveTheBodyItsSize()
    {
        var recipe = Species.Get("Horse");
        recipe.Individuality = 0;
        var plain = AnimalParameters.Individual(recipe);
        (recipe.FrontLegs, recipe.HindLegs) = (1.5f, 1.5f);
        var tall = AnimalParameters.Individual(recipe);
        Assert.Equal(plain.BodyLength * plain.Size, tall.BodyLength * tall.Size, 0.001f);
        Assert.Equal(plain.HeadSize * plain.Size, tall.HeadSize * tall.Size, 0.001f);
        Assert.Equal(1.5f * (1 - plain.ChestDepth) * plain.Size, (1 - tall.ChestDepth) * tall.Size, 0.001f);
        Assert.Equal(1.5f * (plain.HipHeight - plain.WaistDepth) * plain.Size, (tall.HipHeight - tall.WaistDepth) * tall.Size, 0.001f);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(9)]
    public void EveryTailHasItsOwnBonesATwinAndMoves(int tails)
    {
        var recipe = Species.Get("Fox");
        (recipe.Tails, recipe.TriangleBudget) = (tails, 3000);
        var animal = Animal.Generate(recipe);
        var a = animal.Anatomy;
        Assert.Equal(tails, a.Tails.Sum(t => t.Mirrored ? 2 : 1));
        var used = animal.Lods[0].Mesh.Vertices.SelectMany(v => Enumerable.Range(0, 4).Where(k => v.Weights[k] > 0.5f).Select(v.Joint)).ToHashSet();
        var walk = animal.Clips.First(c => c.Name == "Walk");
        foreach (var tail in a.Tails)
        {
            Assert.Contains(tail.Bones[^1], used);
            Assert.Contains(walk.Frames, f => MathF.Abs(Quaternion.Dot(f.Rotations[tail.Bones[1]], walk.Frames[0].Rotations[tail.Bones[1]])) < 0.9999f);
            if (!tail.Mirrored) continue;
            int twin = a.Opposite(tail.Bones[^1]);
            Assert.NotEqual(tail.Bones[^1], twin);
            Assert.Contains(twin, used);
        }
    }

    [Fact]
    public void NineTailsStillFitTheViewersBones()
    {
        foreach (var species in Species.All)
        {
            var recipe = species.Clone();
            (recipe.Tails, recipe.TriangleBudget, recipe.FurSway) = (9, 600, 1);
            if (recipe.Body == BodyKind.Beast) recipe.Wings = 2;
            Assert.InRange(Animal.Preview(recipe).Anatomy.Bones.Count, 1, Anatomy.MaxBones);
        }
    }

    [Fact]
    public void YoungstersHaveSmallerWeapons()
    {
        var recipe = Species.Get("Lynx");
        (recipe.Fangs, recipe.SpikeSize, recipe.Individuality) = (0.2f, 0.2f, 0);
        var old = AnimalParameters.Individual(recipe);
        recipe.Youth = 1;
        var young = AnimalParameters.Individual(recipe);
        Assert.True(young.Fangs < old.Fangs * 0.5f && young.SpikeSize < old.SpikeSize * 0.5f);
    }

    [Theory, MemberData(nameof(Birds))]
    public void EveryBirdHasVarietiesAndTheFirstIsItsPreset(string species)
    {
        var recipe = Species.Get(species);
        var names = Varieties.Of(recipe);
        Assert.True(names.Count >= 3);
        Assert.Equal(names.Count, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        var looks = new HashSet<string>();
        foreach (string name in names)
        {
            recipe.Variety = name;
            var settled = Varieties.Settle(recipe);
            Assert.True(looks.Add(settled.ToJson()), $"{name} looks like another one");
            Assert.InRange(Animal.Preview(recipe).Lods[0].TriangleCount, recipe.TriangleBudget * 0.95, recipe.TriangleBudget);
        }
        var preset = Species.Get(species);
        preset.Variety = "";
        recipe.Variety = names[0];
        Assert.Equal(preset.ToJson(), Varieties.Settle(recipe).ToJson());
        Assert.Equal(preset.ToJson(), Varieties.Settle(Species.Get(species)).ToJson());
    }

    /// <summary>A flock on a farm is mixed, but a new seed must not turn one wild species into another.</summary>
    [Fact]
    public void OnlyFarmBirdsAreMixedByTheSeed()
    {
        string[] wild = ["Eagle", "Owl", "Crow", "Seagull"];
        foreach (var recipe in Species.All.Where(s => s.Body == BodyKind.Bird).Select(s => s.Clone()))
        {
            recipe.Seed = 1;
            string first = Look();
            recipe.Seed = 2;
            Assert.Equal(wild.Contains(recipe.Species), first == Look());
            string Look() { var r = Varieties.Settle(recipe); return r.CoatColor + r.WingColor; }
        }
        Assert.Equal(Varieties.Of(Species.Get("Chicken")), Varieties.Of(Species.Get("Rooster"))); // so that they can be paired
    }

    [Fact]
    public void SpecklesLieOnBodyAndWingsButNotOnTheFace()
    {
        var recipe = Species.Get("Chicken");
        (recipe.Variety, recipe.Individuality) = ("Speckled", 0);
        var animal = Animal.Generate(recipe);
        var white = Geo.Color(Varieties.Settle(recipe).StripeColor);
        int wing = animal.Anatomy["WingL"], head = animal.Anatomy["Head"];
        for (int l = 0; l < 3; l++)
        {
            var specks = animal.Lods[l].Mesh.Vertices.Where(v => v.Color == white).ToList();
            if (l == 2) { Assert.Empty(specks); continue; }
            Assert.Contains(specks, v => v.Joint(0) == wing);
            Assert.Contains(specks, v => v.Joint(0) == animal.Anatomy["Hips"]);
            Assert.DoesNotContain(specks, v => v.Joint(0) == head && v.Weights.X > 0.6f);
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
        Assert.Equal(["Idle-loop", "Walk-loop", "Trot-loop", "Run-loop", "Eat-loop", "Look-loop", "Attack", "Death"], root.GetProperty("animations").EnumerateArray().Select(a => a.GetProperty("name").GetString()!));
        Assert.Equal(Clip(animal, "Walk").Speed, root.GetProperty("animations")[1].GetProperty("extras").GetProperty("speed").GetSingle(), 0.001f);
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
