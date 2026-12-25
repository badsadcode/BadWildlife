using System.Numerics;
using BadWildlife.Core;
using Xunit;

namespace BadWildlife.Core.Tests;

public class DinoTests
{
    public static TheoryData<string> Names => [.. Species.All.Where(s => s.Body == BodyKind.Dinosaur).Select(s => s.Species)];

    private static Clip Clip(Animal a, string name) => a.Clips.Single(c => c.Name == name);
    private static Vector3 Bone(Animal a, Clip clip, float t, string bone) => Vector3.Transform(a.Anatomy[a.Anatomy[bone]] * a.Individual.Size, Motion.Palette(a, clip, clip.Duration * t)[a.Anatomy[bone]]) / a.Individual.Size;
    private static float Lowest(Animal a, Clip clip, float t) => a.Lods[0].Mesh.Skinned(Motion.Palette(a, clip, clip.Duration * t)).Bounds().Min.Y / a.Individual.Size;

    [Theory, MemberData(nameof(Names))]
    public void WalksOnTheLegsItShould(string species)
    {
        var a = Animal.Generate(Species.Get(species)).Anatomy;
        string[] bones = [.. a.Bones.Select(b => b.Name)];
        Assert.Equal(a.Recipe.Biped ? 2 : 4, a.Legs.Count);
        Assert.Equal(a.Recipe.Biped, bones.Contains("HandL"));
        Assert.Equal(a.NeckBones, bones.Count(b => b.StartsWith("Neck")));
        Assert.Contains("Jaw", bones);
    }

    [Fact]
    public void LongNecksGetMoreBones()
    {
        Assert.Equal(6, Animal.Generate(Species.Get("Brachiosaurus")).Anatomy.NeckBones);
        Assert.Equal(2, Animal.Generate(Species.Get("Triceratops")).Anatomy.NeckBones);
    }

    /// <summary>With all of its body on one pair of feet, a two-legged one has to stand above them, or it would fall on its face.</summary>
    [Theory, MemberData(nameof(Names))]
    public void FeetStandUnderTheBody(string species)
    {
        var a = Animal.Generate(Species.Get(species)).Anatomy;
        if (!a.Recipe.Biped) return;
        Assert.InRange(a[a.Legs[0].Foot].Z - a.HipZ, -0.05f, 0.35f);
    }

    [Theory, MemberData(nameof(Names))]
    public void FeetOnTheGroundStayPut(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        foreach (string name in new[] { "Walk", "Run" })
        {
            var clip = Clip(animal, name);
            const int steps = 60;
            foreach (var leg in animal.Anatomy.Legs)
            {
                int down = 0;
                for (int i = 0; i < steps; i++)
                {
                    Vector3 p = Toe(i / (float)steps), q = Toe((i + 1f) / steps);
                    if (MathF.Max(p.Y, q.Y) > 0.012f) continue;
                    down++;
                    // The ground runs backwards at the speed that the game moves the animal.
                    float slip = MathF.Abs(q.Z - p.Z + clip.Speed / animal.Individual.Size * clip.Duration / steps);
                    Assert.True(slip < 0.035f, $"{name}: slips {slip:0.000} at {i}");
                }
                Assert.True(down > steps * 0.12f, $"{name}: a foot is down for {down} of {steps}");

                Vector3 Toe(float t) => Vector3.Transform(leg.Toe * animal.Individual.Size, Motion.Palette(animal, clip, clip.Duration * t)[leg.Foot]) / animal.Individual.Size - Vector3.UnitY * leg.Toe.Y;
            }
        }
    }

    [Theory, MemberData(nameof(Names))]
    public void HeavyOnesNeverLeaveTheGround(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        if (animal.Individual.Gait != GaitKind.Amble) return;
        for (int i = 0; i < 40; i++) Assert.InRange(Lowest(animal, Clip(animal, "Run"), i / 40f), -0.05f, 0.04f);
    }

    [Theory, MemberData(nameof(Names))]
    public void RoarsOnceWithItsMouthOpen(string species)
    {
        var animal = Animal.Generate(Species.Get(species));
        var roar = Clip(animal, "Roar");
        Assert.False(roar.Loops);
        Assert.NotNull(roar.Contact);
        int jaw = animal.Anatomy["Jaw"];
        float Open(int f) => 2 * MathF.Acos(MathF.Min(1, MathF.Abs(roar.Frames[f].Rotations[jaw].W)));
        Assert.True(Open(roar.Frames.Count / 2) > 0.3f);
        Assert.True(Open(0) < 0.1f);
        for (int i = 0; i <= 30; i++) Assert.InRange(Lowest(animal, roar, i / 30f), -0.05f, 0.03f);
    }

    [Fact]
    public void ASickleClawStaysOffTheGround()
    {
        var with = Species.Get("Velociraptor");
        with.Sickle = 0.2f;
        var animal = Animal.Generate(with);
        Assert.True(animal.Lods[0].Mesh.Bounds().Min.Y > -0.02f * with.Size);
    }

    [Fact]
    public void StompingLiftsBothForefeetAndBringsThemDownAtContact()
    {
        var animal = Animal.Generate(Species.Get("Brachiosaurus"));
        var attack = Clip(animal, "Attack");
        float down = attack.Contact!.Value / attack.Duration, rest = Bone(animal, attack, 0, "FrontFootL").Y;
        Assert.True(Bone(animal, attack, 0.45f, "FrontFootL").Y > rest + 0.25f);
        Assert.InRange(Bone(animal, attack, down + 0.01f, "FrontFootL").Y, rest - 0.03f, rest + 0.05f);
        Assert.InRange(Bone(animal, attack, 0.45f, "HindFootL").Y, 0, 0.12f);
    }

    [Fact]
    public void AClubSwingsFromOneSideToTheOther()
    {
        var animal = Animal.Generate(Species.Get("Ankylosaurus"));
        var attack = Clip(animal, "Attack");
        float before = Bone(animal, attack, 0.33f, "Tail8").X, after = Bone(animal, attack, 0.55f, "Tail8").X;
        Assert.True(before * after < 0 && MathF.Abs(before - after) > 1, $"{before:0.00} to {after:0.00}");
    }

    [Fact]
    public void APounceLeavesTheGround()
    {
        var animal = Animal.Generate(Species.Get("Velociraptor"));
        Assert.True(Enumerable.Range(0, 40).Max(i => Lowest(animal, Clip(animal, "Attack"), i / 40f)) > 0.15f);
    }

    /// <summary>Therizinosaurs and long necks browse; the others bring their mouths to the ground.</summary>
    [Fact]
    public void ABrachiosaurEatsFromTheTreetops()
    {
        var animal = Animal.Generate(Species.Get("Brachiosaurus"));
        for (int i = 0; i < 20; i++) Assert.True(Bone(animal, Clip(animal, "Eat"), i / 20f, "Head").Y > 1.8f);
    }

    [Fact]
    public void HatchlingsHaveBigEyesAndHardlyAnyArmour()
    {
        var recipe = Species.Get("Triceratops");
        recipe.Individuality = 0;
        var old = AnimalParameters.Individual(recipe);
        recipe.Youth = 1;
        var young = AnimalParameters.Individual(recipe);
        Assert.True(young.Size < old.Size * 0.3f && young.EyeSize > old.EyeSize * 1.5f);
        Assert.True(young.HornLength < old.HornLength * 0.3f && young.Shield < old.Shield * 0.7f);
    }

    [Fact]
    public void DinosaurSlidersLeaveOtherAnimalsAlone()
    {
        foreach (var r in Species.All.Where(s => s.Body != BodyKind.Dinosaur))
            Assert.DoesNotContain(AnimalParameters.All, p => p.Only == BodyKind.Dinosaur && p.Fits(r));
        var rex = Species.Get("T. rex");
        Assert.Contains(AnimalParameters.All, p => p.Key == "ArmLength" && p.Fits(rex)); // laugh, but from far away
        Assert.DoesNotContain(AnimalParameters.All, p => p.Key == "FrontSplay" && p.Fits(rex));
    }

    /// <summary>Every slider of its own changes the animal it is offered for.</summary>
    [Theory, InlineData("Velociraptor"), InlineData("Triceratops")]
    public void EverySliderOfItsOwnDoesSomething(string species)
    {
        var recipe = Species.Get(species);
        (recipe.Individuality, recipe.Shield) = (0, 0.3f); // or there is nothing to widen
        var before = Animal.Preview(recipe).Lods[0].Mesh.Vertices.Select(v => v.Position).ToArray();
        foreach (var p in AnimalParameters.All.Where(p => p.Only == BodyKind.Dinosaur && p.Fits(recipe)))
        {
            var changed = recipe.Clone();
            var (least, most) = p.Range(changed);
            p.Set(changed, p.Get(recipe) > (least + most) / 2 ? least : most);
            Assert.False(before.SequenceEqual(Animal.Preview(changed).Lods[0].Mesh.Vertices.Select(v => v.Position)), p.Key);
        }
    }
}
