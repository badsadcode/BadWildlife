using System.Numerics;
using Xunit;

namespace BadWildlife.Core.Tests;

/// <summary>Fish, sharks, rays, whales and seals.</summary>
public class SeaLifeTests
{
    public static TheoryData<string> FishNames => [.. Species.All.Where(s => s.Body == BodyKind.Fish).Select(s => s.Species)];
    public static TheoryData<string> SealNames => [.. Species.All.Where(s => s.Body == BodyKind.Seal).Select(s => s.Species)];

    private static Clip Clip(Animal animal, string name) => animal.Clips.First(c => c.Name == name);
    private static (Vector3 Min, Vector3 Max) Bounds(Animal animal, Clip clip, float share) => animal.Lods[0].Mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * share)).Bounds();
    private static Vector3 Up(Animal animal, Pose pose) => Vector3.Transform(Vector3.UnitY, pose.Rotations[animal.Anatomy["Hips"]]);

    /// <summary>A fish is as long as its size says, sword, tusk and lamp not counted, and has its origin in its middle.</summary>
    [Theory, MemberData(nameof(FishNames))]
    public void FishFloatAroundTheirOriginAtTheRequestedLength(string species)
    {
        var recipe = Species.Get(species);
        recipe.Individuality = 0;
        var animal = Animal.Generate(recipe);
        var (min, max) = animal.Lods[0].Mesh.Bounds();
        float size = recipe.Size, spike = MathF.Max(MathF.Max(animal.Individual.Sword, animal.Individual.Tusk), animal.Individual.Lamp * 0.4f) * size / 2;
        Assert.InRange(max.Z - min.Z, size * 0.95f, size * 1.08f + spike);
        Assert.True(min.Y < 0 && max.Y > 0 && min.Z < -size * 0.3f && max.Z > size * 0.3f);
        Assert.Equal(-min.X, max.X, 0.02f * size);
        Assert.Empty(animal.Anatomy.Legs);
    }

    [Theory, MemberData(nameof(FishNames))]
    public void FishMovementsLoopWithoutJumps(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        Assert.Equal(["Idle", "Swim", "Dash", "Eat", "Look", "Attack", .. animal.Individual.HindFin > 0 && animal.Individual.Teeth > 0.01f ? ["Roar"] : Array.Empty<string>(), .. animal.Individual.Leaps ? ["Leap"] : Array.Empty<string>(), .. animal.Individual.Flops ? ["Flop"] : Array.Empty<string>(), .. animal.Individual.Shell > 0 ? ["Crawl"] : Array.Empty<string>(), "Death"], animal.Clips.Select(c => c.Name));
        Assert.True(Clip(animal, "Dash").Speed > Clip(animal, "Swim").Speed * 2);
        foreach (var clip in animal.Clips)
        {
            Assert.Contains(clip.Name, Motion.ClipNames);
            Assert.Equal(clip.Name is not ("Death" or "Attack" or "Leap" or "Roar"), clip.Loops);
            Assert.Equal(clip.Loops, ReferenceEquals(clip.Frames[0], clip.Frames[^1]));
            for (int f = 1; f < clip.Frames.Count; f++)
                for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
                {
                    float degrees = Degrees(clip.Frames[f - 1].Rotations[b], clip.Frames[f].Rotations[b]);
                    Assert.True(degrees < 40, $"{clip.Name}: {animal.Anatomy.Bones[b].Name} jumps {degrees:0} degrees at frame {f}");
                }
        }
    }

    /// <summary>Fish beat their tails from side to side, whales up and down, and rays fly.</summary>
    [Theory, MemberData(nameof(FishNames))]
    public void EveryoneSwimsWithTheRightEnd(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        var swim = Clip(animal, "Swim");
        Vector3 low = new(float.MaxValue), high = new(float.MinValue), wingLow = low, wingHigh = high;
        for (int i = 0; i < 24; i++)
        {
            var palette = Motion.Palette(animal, swim, swim.Duration * i / 24);
            var tail = Vector3.Transform(a[a["TailEnd"]] * animal.Individual.Size, palette[a["TailEnd"]]);
            (low, high) = (Vector3.Min(low, tail), Vector3.Max(high, tail));
            if (!a.Ray) continue;
            var wing = Vector3.Transform(a[a["Fin3L"]] * animal.Individual.Size, palette[a["Fin3L"]]);
            (wingLow, wingHigh) = (Vector3.Min(wingLow, wing), Vector3.Max(wingHigh, wing));
        }
        var beat = high - low;
        float size = animal.Individual.Size;
        if (a.Ray) Assert.True(wingHigh.Y - wingLow.Y > 0.06f * size);
        else if (animal.Individual.Rowing > 0.5f) return; // see SeaReptileTests
        else if (animal.Individual.Flukes) Assert.True(beat.Y > 0.08f * size && beat.X < 0.01f * size, $"{beat / size}");
        else Assert.True(beat.X > 0.08f * size && beat.Y < 0.04f * size, $"{beat / size}");
    }

    [Theory, MemberData(nameof(FishNames))]
    public void FishAttacksEndAsTheyBegin(string species)
    {
        foreach (float youth in new[] { 0, 0.9f })
        {
            var recipe = Species.Get(species);
            recipe.Youth = youth;
            foreach (var kind in Motion.Attacks(recipe).Prepend(recipe.Attack).Distinct())
            {
                recipe.Attack = kind;
                var animal = Animal.Generate(recipe);
                var clip = Clip(animal, "Attack");
                Assert.InRange(clip.Contact!.Value, clip.Duration * 0.2f, clip.Duration * 0.8f);
                for (int b = 0; b < animal.Anatomy.Bones.Count; b++)
                {
                    string bone = animal.Anatomy.Bones[b].Name;
                    Assert.True(Degrees(clip.Frames[0].Rotations[b], clip.Frames[^1].Rotations[b]) < 3, $"{kind}: {bone} does not come back");
                    Assert.True(Vector3.Distance(clip.Frames[0].Translations[b], clip.Frames[^1].Translations[b]) < 0.01f, $"{kind}: {bone} does not come back");
                }
            }
        }
    }

    [Fact]
    public void JawsOpenPuffersPuffAndStingraysStrikeForward()
    {
        foreach (string species in new[] { "Great white shark", "Orca", "Piranha", "Anglerfish", "Moray eel" })
        {
            var biter = Animal.Generate(Species.Get(species));
            Assert.True(Clip(biter, "Attack").Frames.Max(f => Degrees(f.Rotations[biter.Anatomy["Jaw"]], Quaternion.Identity)) > 25, species);
        }

        var puffer = Animal.Generate(Species.Get("Pufferfish"));
        var threat = Clip(puffer, "Attack");
        float Volume(float share) { var (min, max) = Bounds(puffer, threat, share); return (max.X - min.X) * (max.Y - min.Y); }
        Assert.True(Volume(0.5f) > Volume(0) * 1.5f);

        var ray = Animal.Generate(Species.Get("Stingray"));
        var strike = Clip(ray, "Attack");
        int end = ray.Anatomy["TailEnd"];
        float Tail(float share) => Vector3.Transform(ray.Anatomy[end] * ray.Individual.Size, Motion.Palette(ray, strike, strike.Duration * share)[end]).Z;
        Assert.True(Tail(strike.Contact!.Value / strike.Duration) > Tail(0) + 0.25f * ray.Individual.Size);
    }

    /// <summary>The origin of a leap is the surface: under it at both ends, and well clear of it in between.</summary>
    [Fact]
    public void LeapsStartAndEndUnderWater()
    {
        foreach (var recipe in Species.All.Where(s => s.Leaps))
        {
            var animal = Animal.Generate(recipe.Clone());
            var leap = Clip(animal, "Leap");
            Assert.True(leap.Speed > 0);
            Assert.True(Bounds(animal, leap, 0).Max.Y < 0.01f * recipe.Size, $"{recipe.Species} starts above the water");
            Assert.True(Bounds(animal, leap, 1).Max.Y < 0.15f * recipe.Size, $"{recipe.Species} ends above the water");
            Assert.True(Enumerable.Range(1, 9).Max(i => Bounds(animal, leap, i / 10f).Min.Y) > (recipe.Size > 6 ? -0.4f : 0) * recipe.Size, $"{recipe.Species} hardly leaves the water");
        }
    }

    /// <summary>Unlike the others, this one has its origin on the ground.</summary>
    [Fact]
    public void FloppingFishLieOnTheGround()
    {
        foreach (var recipe in Species.All.Where(s => s.Flops))
        {
            var animal = Animal.Generate(recipe.Clone());
            var flop = Clip(animal, "Flop");
            var lows = Enumerable.Range(0, 40).Select(i => Bounds(animal, flop, i / 40f).Min.Y / recipe.Size).ToList();
            Assert.True(lows.Min() > -0.02f && lows.Min() < 0.02f, $"{recipe.Species}: {lows.Min():0.000}");
            Assert.True(lows.Max() > 0.02f, $"{recipe.Species} never leaves the ground");
        }
    }

    [Theory, MemberData(nameof(FishNames))]
    public void DeadFishFloatBellyUp(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var death = Clip(animal, "Death");
        Assert.True(Up(animal, death.Frames[^1]).Y < -0.8f);
        for (int b = 0; b < animal.Anatomy.Bones.Count; b++) Assert.True(Degrees(death.Frames[^1].Rotations[b], death.Frames[^3].Rotations[b]) < 1.5f, animal.Anatomy.Bones[b].Name);
    }

    /// <summary>A flipper that carries weight stands still while the seal walks over it.</summary>
    [Theory, InlineData("Sea lion"), InlineData("Walrus")]
    public void SealsThatWalkPlantTheirFlippers(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var a = animal.Anatomy;
        float size = animal.Individual.Size, down = (0.026f + 0.15f * animal.Individual.SideFinWidth) * size; // height of a wrist whose hand lies flat
        foreach (string name in new[] { "Walk", "Run" })
        {
            var clip = Clip(animal, name);
            int frames = clip.Frames.Count - 1;
            foreach (string hand in new[] { "Fin3L", "Fin3R" })
            {
                Vector3 At(int f) => Vector3.Transform(a[a[hand]] * size, Motion.Palette(animal, clip, clip.Duration * f / frames)[a[hand]]);
                int planted = 0;
                for (int f = 0; f < frames; f++)
                {
                    Vector3 now = At(f), next = At(f + 1);
                    if (now.Y > down || next.Y > down || now.Z < next.Z) continue; // in the air
                    planted++;
                    Assert.InRange(MathF.Abs(next.Z - now.Z + clip.Speed * clip.Duration / frames) / size, 0, 0.035f);
                }
                Assert.True(planted >= frames / 4, $"{name}: {hand} carries nothing");
            }
        }
    }

    /// <summary>Nothing sinks in while they heave themselves about, and nobody hovers.</summary>
    [Theory, MemberData(nameof(SealNames))]
    public void SealsStayOnTheGround(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        foreach (var clip in animal.Clips.Where(c => c.Name != "Swim"))
            for (int i = 0; i < 24; i++)
                Assert.InRange(Bounds(animal, clip, i / 24f).Min.Y / animal.Individual.Size, -0.05f, 0.06f);
    }

    [Theory, MemberData(nameof(FishNames)), MemberData(nameof(SealNames))]
    public void EverySeaAnimalVarietyWorks(string species)
    {
        var recipe = Species.Get(species);
        var names = Varieties.Of(recipe);
        Assert.True(names.Count >= 2);
        foreach (string variety in names)
        {
            recipe.Variety = variety;
            // Nothing a slider could not show: a number outside its limits would silently become another one.
            var settled = Varieties.Settle(recipe);
            Assert.Equal(settled.ToJson(), AnimalParameters.Sanitize(settled).ToJson());
            var animal = Animal.Generate(recipe);
            Assert.InRange(animal.Lods[0].TriangleCount, animal.Individual.TriangleBudget * 0.95, animal.Individual.TriangleBudget);
            foreach (var lod in animal.Lods) AnimalTests.CheckLevel(lod, animal.Anatomy.Bones.Count);
        }
    }

    [Fact]
    public void FishSlidersBelongToFish()
    {
        AnimalRecipe tuna = Species.Get("Tuna"), seal = Species.Get("Seal"), cow = Species.Get("Cow");
        AnimalParameter Of(string key) => AnimalParameters.All.First(p => p.Key == key);
        Assert.True(Of("DorsalFin").Fits(tuna) && !Of("DorsalFin").Fits(cow) && !Of("DorsalFin").Fits(seal));
        Assert.True(Of("Whiskers").Fits(seal) && !Of("Whiskers").Fits(tuna));
        Assert.False(Of("Udder").Fits(tuna));
    }

    private static float Degrees(Quaternion p, Quaternion q) => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(Quaternion.Dot(p, q)))) * 180 / MathF.PI;
}
