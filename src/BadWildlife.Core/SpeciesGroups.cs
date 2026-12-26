namespace BadWildlife.Core;

/// <summary>The presets sorted into groups of a size that fits on a screen.</summary>
public static class SpeciesGroups
{
    private static readonly HashSet<string> Farm = ["Horse", "Donkey", "Cow", "Bull", "Buffalo", "Sheep", "Ram", "Goat", "Pig", "Camel", "Llama", "Alpaca", "Dog", "Cat"];
    private static readonly HashSet<string> Savanna = ["Lion", "Lioness", "Tiger", "Zebra", "Giraffe", "Rhino", "Elephant", "Asian elephant", "Mammoth"];

    /// <summary>Every preset is in exactly one group; within it they keep the order of <see cref="Species.All"/>.</summary>
    public static IReadOnlyList<(string Name, IReadOnlyList<AnimalRecipe> Presets)> All { get; } =
        [.. new[] { "Woods", "Farm", "Savanna", "Birds", "Reptiles", "Turtles", "SNEKS™", "Frogs", "Bats", "SPUDERS", "Fish", "Whales & seals", "Sea reptiles", "Dinosaurs" }
            .Select(name => (name, (IReadOnlyList<AnimalRecipe>)[.. Species.All.Where(s => Of(s) == name)]))];

    /// <summary>The group an animal belongs to, also when its recipe was changed beyond recognition.</summary>
    public static string Of(AnimalRecipe r) => r.Body switch
    {
        BodyKind.Bird => "Birds",
        BodyKind.Reptile or BodyKind.Fish when r.Shell > 0.02f => "Turtles",
        BodyKind.Reptile => "Reptiles",
        BodyKind.Snake => "SNEKS™",
        BodyKind.Frog => "Frogs",
        BodyKind.Bat => "Bats",
        BodyKind.Spider => "SPUDERS",
        BodyKind.Fish when r.HindFin > 0.02f => "Sea reptiles",
        BodyKind.Fish when !r.Flukes => "Fish",
        BodyKind.Fish or BodyKind.Seal => "Whales & seals",
        BodyKind.Dinosaur => "Dinosaurs",
        _ => Farm.Contains(r.Species) ? "Farm" : Savanna.Contains(r.Species) ? "Savanna" : "Woods",
    };
}
