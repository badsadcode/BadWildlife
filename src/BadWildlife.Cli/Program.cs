using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using BadWildlife.Core;

// badwildlife export --species deer [--style lowpoly] [--budget 1200] [--seed 7] [--variety white] [--youth 0.8] [--fur 0] [--variants 5] [--lods together] [--name deer] [--out folder]
// badwildlife export --recipe deer.wildlife.json [...]
// badwildlife sheet  [--species deer] [--view styles|sides|lods|seeds|idle|walk|trot|run|eat|look|attack|swim|dash|leap|flop|crawl|hide|hidden|emerge|onback|deathroll|croak|bark|roar|roost|dangle|flap|takeoff|fly|glide|land|crow|death] [--size 240] [--out sheet.png]
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
try
{
    var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    for (int i = 1; i < args.Length; i += 2)
    {
        if (!args[i].StartsWith("--") || i + 1 >= args.Length) throw new ArgumentException($"Expected --option value, got '{args[i]}'.");
        options[args[i][2..]] = args[i + 1];
    }
    switch (args.FirstOrDefault())
    {
        case "export": Export(options); return 0;
        case "sheet": Sheet(options); return 0;
        default:
            Console.WriteLine("Usage: badwildlife export --species <name> | --recipe <file> [--style stylized|lowpoly] [--budget n] [--seed n] [--variety name] [--youth 0..1] [--fur 0..0.6] [--variants n] [--lods separate|together] [--name x] [--out folder]");
            Console.WriteLine("       badwildlife sheet [--species <name>] [--view styles|sides|lods|seeds|idle|walk|trot|run|eat|look|attack|swim|dash|leap|flop|crawl|hide|hidden|emerge|onback|deathroll|croak|bark|roar|roost|dangle|flap|takeoff|fly|glide|land|crow|death] [--style s] [--size pixels] [--out file.png]");
            Console.WriteLine($"Species: {string.Join(", ", Species.All.Select(s => s.Species))}");
            return args.Length == 0 ? 0 : 1;
    }
}
catch (Exception e) when (e is ArgumentException or FormatException or OverflowException or IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

static void Apply(AnimalRecipe r, Dictionary<string, string> o)
{
    if (o.TryGetValue("style", out var style)) r.Style = Enum.Parse<AnimalStyle>(style, true);
    if (o.TryGetValue("budget", out var budget)) r.TriangleBudget = int.Parse(budget);
    if (o.TryGetValue("seed", out var seed)) r.Seed = ulong.Parse(seed);
    if (o.TryGetValue("variety", out var variety)) Varieties.Choose(r, variety);
    if (o.TryGetValue("youth", out var youth)) r.Youth = float.Parse(youth);
    if (o.TryGetValue("fur", out var fur)) r.FurShare = float.Parse(fur);
}

static void Export(Dictionary<string, string> o)
{
    var recipe = o.TryGetValue("recipe", out var file) ? AnimalRecipe.FromJson(File.ReadAllText(file)) : Species.Get(o.GetValueOrDefault("species", ""));
    Apply(recipe, o);
    bool together = o.GetValueOrDefault("lods", "separate").ToLowerInvariant() switch { "together" => true, "separate" => false, var x => throw new ArgumentException($"--lods takes separate or together, not '{x}'.") };
    string name = o.GetValueOrDefault("name", recipe.Name);
    int variants = int.Parse(o.GetValueOrDefault("variants", "1"));
    for (int i = 0; i < variants; i++)
    {
        var animal = Animal.Generate(recipe);
        AnimalExporter.Export(animal, o.GetValueOrDefault("out", "."), variants == 1 ? name : $"{name}_{i + 1:00}", together);
        Console.WriteLine($"{name} seed {recipe.Seed}: {string.Join(" / ", animal.Lods.Select(l => l.TriangleCount))} triangles, {animal.Anatomy.Bones.Count} bones, {string.Join(", ", animal.Clips.Select(c => $"{c.Name} {c.Duration:0.00} s at {c.Speed:0.0} m/s"))}");
        recipe.Seed++;
    }
}

static void Sheet(Dictionary<string, string> o)
{
    const float side = MathF.PI / 2;
    int cell = int.Parse(o.GetValueOrDefault("size", "240"));
    var shown = o.TryGetValue("species", out var only) ? [Species.Get(only)] : Species.All;
    var rows = new List<List<Image>>();
    foreach (var species in shown)
    {
        var recipe = species.Clone();
        Apply(recipe, o);
        var clock = Stopwatch.StartNew();
        var animal = Animal.Generate(recipe);
        Console.WriteLine($"{species.Species,-8} {clock.ElapsedMilliseconds,4} ms  triangles {string.Join(" / ", animal.Lods.Select(l => l.TriangleCount)),-18} vertices {string.Join(" / ", animal.Lods.Select(l => l.VertexCount)),-18} up to {string.Join(" / ", animal.Lods.Select(l => $"{l.MaxDistance:0} m"))}  {string.Join(", ", animal.Clips.Select(c => $"{c.Name} {c.Duration:0.00}s {c.Speed:0.0}m/s"))}");
        var mesh = animal.Lods[0];
        string view = o.GetValueOrDefault("view", "styles").ToLowerInvariant();
        bool still = view is "styles" or "sides" or "lods" or "seeds";
        if (shown.Count > 1 && !still && Motion.ClipNames.Contains(view, StringComparer.OrdinalIgnoreCase) && !animal.Clips.Any(c => c.Name.Equals(view, StringComparison.OrdinalIgnoreCase))) continue; // not everyone flies or swims
        rows.Add(view switch
        {
            "styles" => [.. Enum.GetValues<AnimalStyle>().SelectMany(s =>
            {
                var r = recipe.Clone();
                r.Style = s;
                var m = Animal.Preview(r).Portrait;
                return new[] { Rasterizer.Draw(m, cell, side), Rasterizer.Draw(m, cell) };
            })],
            "sides" => [Rasterizer.Draw(mesh, cell, side), Rasterizer.Draw(mesh, cell, 0.8f), Rasterizer.Draw(mesh, cell, 0), Rasterizer.Draw(mesh, cell, 2.5f, 0.3f)],
            "lods" => [.. animal.Lods.SelectMany(l => new[] { Rasterizer.Draw(l, cell, side), Rasterizer.Draw(l, cell) })],
            "seeds" => [.. Enumerable.Range(0, 6).Select(i =>
            {
                var r = recipe.Clone();
                r.Seed = (ulong)i + 1;
                r.Individuality = 1;
                r.Youth = i == 5 ? 0.9f : 0;
                return Rasterizer.Draw(Animal.Preview(r).Portrait, cell, 1.2f);
            })],
            _ => Frames(animal, animal.Clips.FirstOrDefault(c => c.Name.Equals(view, StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException($"Unknown view '{view}'."), cell),
        });
    }
    var sheet = Image.Blank(rows.Max(r => r.Count) * cell, rows.Count * cell, 176, 190, 196);
    for (int y = 0; y < rows.Count; y++) for (int x = 0; x < rows[y].Count; x++) sheet.Draw(rows[y][x], x * cell, y * cell);
    string path = o.GetValueOrDefault("out", "sheet.png");
    File.WriteAllBytes(path, sheet.ToPng());

    static List<Image> Frames(Animal animal, Clip clip, int cell)
    {
        var mesh = animal.Lods[0];
        var poses = Enumerable.Range(0, 8).Select(i => mesh.Skinned(Motion.Palette(animal, clip, clip.Duration * i / (clip.Loops ? 8 : 7)))).ToList();
        var bounds = poses.Select(p => p.Bounds()).ToList();
        Vector3 min = bounds.Select(b => b.Min).Aggregate(Vector3.Min), max = bounds.Select(b => b.Max).Aggregate(Vector3.Max);
        if (animal.Anatomy.Snake) return [.. poses.Select(p => Rasterizer.Draw(p, cell, 0.8f, 0.55f, (min, max)))];
        if (animal.Anatomy.Spider) return [.. poses.Select(p => Rasterizer.Draw(p, cell, 0.9f, clip.Name == "Dangle" ? 0.1f : 0.45f, (min, max)))]; // eight legs hide each other from the side
        if (animal.Anatomy.Fish && clip.Name != "Leap") // they swim with their backs, whales with their sides
            return [.. poses.Select(p => Rasterizer.Draw(p, cell, 0.9f, clip.Name is "Swim" or "Dash" && !animal.Individual.Flukes ? 0.75f : 0.25f, (min, max)))];
        // Head turns and falls cannot be read from the side.
        var (yaw, pitch) = clip.Name switch { "Look" or "Attack" => (0.9f, 0.25f), "Swim" or "DeathRoll" => (1.2f, 0.5f), "Walk" or "Run" or "Bark" when animal.Anatomy.Seal => (1.0f, 0.12f), "Death" => (-0.9f, 0.35f), "Flap" or "Fly" => (0.6f, 0.15f), "Roost" => (0.6f, 0), "Croak" or "Roar" => (0.9f, 0.1f), "Glide" => (2.4f, 0.7f), _ => (MathF.PI / 2, 0.05f) };
        return [.. poses.Select(p => Rasterizer.Draw(p, cell, yaw, pitch, (min, max)))];
    }
}
