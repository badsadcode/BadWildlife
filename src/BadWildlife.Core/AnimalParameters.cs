using System.Reflection;

namespace BadWildlife.Core;

/// <summary>One adjustable number of <see cref="AnimalRecipe"/>. Sliders, locks, limits and random variation all come from this table.</summary>
/// <param name="Key">The name of the recipe property.</param>
/// <param name="Jitter">How strongly the seed may change it, relative to its value.</param>
/// <param name="Only">The kind of body it does something for; null for all.</param>
public sealed record AnimalParameter(string Key, string Label, string Group, float Min, float Max, float Step, float Jitter, BodyKind? Only = null)
{
    private readonly PropertyInfo _property = typeof(AnimalRecipe).GetProperty(Key) ?? throw new ArgumentException($"No recipe property '{Key}'.");

    /// <summary>Bodies that have only some of the sliders in common with the others, and their own limits.</summary>
    private static (HashSet<string> Shared, Dictionary<string, (float Min, float Max)> Ranges)? Special(BodyKind body) => body switch
    {
        BodyKind.Reptile => (ReptileParameters.Shared, ReptileParameters.Ranges),
        BodyKind.Dinosaur => (DinoParameters.Shared, DinoParameters.Ranges),
        BodyKind.Snake => (SnakeParameters.Shared, SnakeParameters.Ranges),
        BodyKind.Frog => (FrogParameters.Shared, FrogParameters.Ranges),
        BodyKind.Bat => (BatParameters.Shared, BatParameters.Ranges),
        BodyKind.Spider => (SpiderParameters.Shared, SpiderParameters.Ranges),
        BodyKind.Fish => (FishParameters.FishShared, FishParameters.FishRanges),
        BodyKind.Seal => (FishParameters.SealShared, FishParameters.SealRanges),
        _ => null,
    };

    public bool Fits(AnimalRecipe r) => (r.Body != BodyKind.Dinosaur || DinoParameters.Fits(Key, r)) && (r.Body != BodyKind.Reptile || ReptileParameters.Fits(Key, r)) && (Only == r.Body || (Special(r.Body) is { } special ? special.Shared.Contains(Key) : Only is null));

    /// <summary>What the lengths mean differs between kinds of body, so their limits do too.</summary>
    public (float Min, float Max) Range(AnimalRecipe r) => r.Body == BodyKind.Reptile && r.Shell > 0.02f && ReptileParameters.ShelledRanges.TryGetValue(Key, out var shelled) ? shelled : Special(r.Body)?.Ranges.TryGetValue(Key, out var own) == true ? own : (Min, Max);
    public string LabelFor(AnimalRecipe r) => (Key, r.Body) switch { ("ChestDepth", BodyKind.Reptile) when r.Shell > 0.02f => "Shell height", ("ChestWidth", BodyKind.Reptile) when r.Shell > 0.02f => "Shell width", ("Shell", BodyKind.Reptile) => "Shell length", ("Size", BodyKind.Dinosaur) => "Hip height", ("Posture", BodyKind.Dinosaur) => "Back slopes up", ("ElbowBend", BodyKind.Dinosaur) => "Elbow bend", ("Size", BodyKind.Reptile or BodyKind.Frog) => "Trunk length", ("Size", BodyKind.Snake or BodyKind.Fish or BodyKind.Seal) => "Length", ("ChestDepth", BodyKind.Fish or BodyKind.Seal) => "Body height", ("ChestWidth", BodyKind.Fish or BodyKind.Seal) => "Body width", ("HeadSize", BodyKind.Fish) => "Head length", ("Arch", BodyKind.Fish) => "Humped back", ("MuzzleLength", BodyKind.Fish) => "Beak", ("MuzzleThickness", BodyKind.Fish) => "Beak thickness", ("TailSpan", BodyKind.Seal) => "Hind width", ("TailFinLength", BodyKind.Seal) => "Hind length", ("SideFin", BodyKind.Seal) => "Front length", ("SideFinWidth", BodyKind.Seal) => "Front width", ("SideFinDroop", BodyKind.Seal) => "Front droop", ("SideFinSweep", BodyKind.Seal) => "Front sweep", ("Size", BodyKind.Bat) => "Wingspan", ("Size", BodyKind.Spider) => "Leg span", ("LegFur", BodyKind.Spider) => "Legs", ("BodyFur", BodyKind.Spider) => "Body", ("ChestDepth", BodyKind.Snake) => "Thickness", ("ChestWidth", BodyKind.Snake) => "Width", _ => Label };

    public float Get(AnimalRecipe r) => Convert.ToSingle(_property.GetValue(r));

    public void Set(AnimalRecipe r, float value)
    {
        var (least, most) = Range(r);
        value = Math.Clamp(value, least, most);
        _property.SetValue(r, _property.PropertyType == typeof(int) ? (object)(int)MathF.Round(value) : value);
    }

    public void SetRounded(AnimalRecipe r, float value) => Set(r, MathF.Round(value / Step) * Step);
}

public static class AnimalParameters
{
    public const int MinimumBudget = 150, MaximumBudget = 12000;

    /// <summary>To add a slider: add a recipe property and a row here.</summary>
    public static IReadOnlyList<AnimalParameter> All { get; } =
    [
        new("Individuality", "Individuality", "Animal", 0, 1, 0.01f, 0),
        new("Youth", "Youth", "Animal", 0, 1, 0.01f, 0),
        new("Size", "Shoulder height", "Animal", 0.08f, 4, 0.01f, 0.25f),

        new("BodyLength", "Length", "Body", 0.5f, 1.8f, 0.01f, 0.12f),
        new("ChestDepth", "Chest depth", "Body", 0.25f, 0.8f, 0.01f, 0.12f),
        new("ChestWidth", "Chest width", "Body", 0.15f, 0.8f, 0.01f, 0.2f),
        new("WaistDepth", "Waist depth", "Body", 0.18f, 0.8f, 0.01f, 0.2f, BodyKind.Beast),
        new("HipHeight", "Hip height", "Body", 0.75f, 1.4f, 0.01f, 0.05f, BodyKind.Beast),
        new("HipWidth", "Hip width", "Body", 0.15f, 0.8f, 0.01f, 0.2f, BodyKind.Beast),
        new("Hump", "Shoulder hump", "Body", 0, 0.25f, 0.01f, 0.5f, BodyKind.Beast),
        new("Arch", "Back arch", "Body", -0.12f, 0.25f, 0.01f, 0.3f, BodyKind.Beast),
        new("Udder", "Udder", "Body", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("CamelHump", "Camel hump", "Body", 0, 0.4f, 0.01f, 0.2f, BodyKind.Beast),
        new("CamelHumps", "Camel humps", "Body", 1, 2, 1, 0, BodyKind.Beast),

        new("LegThickness", "Leg thickness", "Legs", 0.025f, 0.15f, 0.001f, 0.2f),
        new("Shoulders", "Shoulder muscle", "Legs", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("ThighSize", "Thighs", "Legs", 0.08f, 0.32f, 0.01f, 0.15f),
        new("WristHeight", "Wrist height", "Legs", 0.08f, 0.42f, 0.01f, 0.08f, BodyKind.Beast),
        new("HockHeight", "Hock height", "Legs", 0.06f, 0.48f, 0.01f, 0.08f),
        new("HockBack", "Heel length", "Legs", 0, 0.45f, 0.01f, 0.05f),
        new("HindSet", "Hind foot position", "Legs", -0.3f, 0.3f, 0.01f, 0.05f),
        new("KneeBend", "Knee bend", "Legs", 0.1f, 0.8f, 0.01f, 0.1f),
        new("ElbowBend", "Elbow bend", "Legs", 0.1f, 0.6f, 0.01f, 0.1f, BodyKind.Beast),
        new("FrontLegs", "Front leg length", "Legs", 0.4f, 2, 0.01f, 0, BodyKind.Beast),
        new("HindLegs", "Hind leg length", "Legs", 0.4f, 2, 0.01f, 0, BodyKind.Beast),
        new("FootScale", "Oversized paws", "Legs", 0.5f, 2.5f, 0.01f, 0),
        new("ClawScale", "Oversized claws", "Legs", 0.5f, 3, 0.01f, 0),
        new("FootSize", "Foot size", "Legs", 0.02f, 0.15f, 0.001f, 0.15f),
        new("Toes", "Toes", "Legs", 2, 5, 1, 0, BodyKind.Beast),
        new("Claws", "Claws", "Legs", 0, 0.12f, 0.005f, 0.2f, BodyKind.Beast),

        new("NeckLength", "Length", "Neck", 0.1f, 1.2f, 0.01f, 0.15f),
        new("NeckAngle", "Angle", "Neck", -20, 85, 1, 0.12f),
        new("NeckThickness", "Thickness", "Neck", 0.05f, 0.35f, 0.005f, 0.2f),
        new("NeckDip", "Dip", "Neck", -0.15f, 0.25f, 0.005f, 0.15f),
        new("Ruff", "Neck fur", "Neck", 0, 1, 0.01f, 0.5f, BodyKind.Beast),
        new("Mane", "Bristle ridge", "Neck", 0, 0.2f, 0.005f, 0.5f, BodyKind.Beast),

        new("HeadScale", "Whole head", "Head", 0.5f, 2.5f, 0.01f, 0),
        new("HeadSize", "Skull", "Head", 0.05f, 0.35f, 0.005f, 0.1f),
        new("HeadAngle", "Angle", "Head", -20, 80, 1, 0.2f),
        new("MuzzleLength", "Muzzle length", "Head", 0.03f, 0.6f, 0.005f, 0.15f),
        new("MuzzleThickness", "Muzzle thickness", "Head", 0.02f, 0.2f, 0.005f, 0.12f),
        new("MuzzleTaper", "Nose width", "Head", 0.3f, 1.2f, 0.01f, 0.15f),
        new("Brow", "Forehead step", "Head", 0, 1, 0.01f, 0.3f, BodyKind.Beast),
        new("Cheeks", "Cheeks", "Head", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("Snout", "Snout disc", "Head", 0, 1, 0.01f, 0.1f, BodyKind.Beast),
        new("Nostrils", "Nostrils", "Head", 0, 1.5f, 0.01f, 0.1f, BodyKind.Beast),
        new("CatFace", "Cat muzzle", "Head", 0, 1, 0.01f, 0.05f, BodyKind.Beast),
        new("HeadDome", "High forehead", "Head", 0, 1, 0.01f, 0.1f, BodyKind.Beast),
        new("TrunkLength", "Trunk", "Head", 0, 1.4f, 0.01f, 0.04f, BodyKind.Beast),
        new("TrunkThickness", "Trunk thickness", "Head", 0.03f, 0.2f, 0.005f, 0.08f, BodyKind.Beast),
        new("Beard", "Beard", "Head", 0, 0.4f, 0.005f, 0.3f, BodyKind.Beast),
        new("EyeSize", "Eyes", "Head", 0.008f, 0.08f, 0.001f, 0.1f),
        new("Pupil", "Pupils", "Head", -1, 1, 0.01f, 0),
        new("EyesForward", "Eyes forward", "Head", 0, 1, 0.01f, 0),

        new("EarLength", "Length", "Ears", 0.03f, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("EarWidth", "Width", "Ears", 0.02f, 0.25f, 0.005f, 0.2f, BodyKind.Beast),
        new("EarSplay", "Splay", "Ears", 0, 160, 1, 0.12f, BodyKind.Beast),
        new("EarTilt", "Lean back", "Ears", -30, 90, 1, 0.3f, BodyKind.Beast),
        new("EarSet", "Set back", "Ears", 0, 1, 0.01f, 0.05f, BodyKind.Beast),
        new("EarTuft", "Tip brush", "Ears", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("EarRoundness", "Roundness", "Ears", 0, 1, 0.01f, 0.2f, BodyKind.Beast),

        new("EarFlap", "Elephant ears", "Ears", 0, 1.2f, 0.01f, 0.06f, BodyKind.Beast),

        new("TailLength", "Length", "Tail", 0.03f, 1.4f, 0.01f, 0.2f),
        new("TailThickness", "Thickness", "Tail", 0.01f, 0.25f, 0.005f, 0.25f, BodyKind.Beast),
        new("TailAngle", "Droop", "Tail", -60, 100, 1, 0.15f),
        new("TailCurl", "Curl", "Tail", -180, 720, 1, 0.2f, BodyKind.Beast),
        new("TailBrush", "Brush", "Tail", 0, 1, 0.01f, 0.2f, BodyKind.Beast),

        new("Tails", "Tails", "Tail", 1, 9, 1, 0, BodyKind.Beast),
        new("TailSplay", "Spread of tails", "Tail", 5, 70, 1, 0.1f, BodyKind.Beast),
        new("TailClub", "Club", "Tail", 0, 0.3f, 0.005f, 0.2f, BodyKind.Beast),
        new("TailSpikes", "Spikes at the end", "Tail", 0, 0.5f, 0.005f, 0.2f, BodyKind.Beast),
        new("TailFin", "Arrowhead", "Tail", 0, 0.6f, 0.01f, 0.2f, BodyKind.Beast),

        new("SpikeSize", "Spikes, plates", "Back", 0, 0.6f, 0.005f, 0.2f, BodyKind.Beast),
        new("SpikeCount", "Number", "Back", 3, 24, 1, 0, BodyKind.Beast),
        new("SpikeRows", "Rows", "Back", 1, 2, 1, 0, BodyKind.Beast),
        new("SpikePlate", "Spike to plate", "Back", 0, 1, 0.01f, 0.1f, BodyKind.Beast),
        new("Sail", "Sail", "Back", 0, 0.8f, 0.01f, 0.2f, BodyKind.Beast),
        new("SpikeLean", "Lean back", "Back", -30, 70, 1, 0.1f, BodyKind.Beast),
        new("SpikeNeck", "Up the neck", "Back", 0, 1, 0.01f, 0.1f, BodyKind.Beast),
        new("SpikeTail", "Down the tail", "Back", 0, 1, 0.01f, 0.1f, BodyKind.Beast),

        new("Wings", "Length", "Wings", 0, 2.6f, 0.01f, 0.05f, BodyKind.Beast),
        new("WingsWidth", "Width", "Wings", 0.5f, 1.6f, 0.01f, 0.05f, BodyKind.Beast),
        new("WingsSkin", "Leathery", "Wings", 0, 1, 1, 0, BodyKind.Beast),

        new("Shaggy", "Furry all over", "Fur", 0, 1, 0.01f, 0),
        new("FurShare", "Share of triangles", "Fur", 0, 0.6f, 0.01f, 0),
        new("FurLength", "Length", "Fur", 0, 0.4f, 0.005f, 0.25f),
        new("FurLift", "Fluffed up", "Fur", 0, 1, 0.01f, 0.25f),
        new("FurHang", "Hangs down", "Fur", 0, 1, 0.01f, 0.1f),
        new("FurSway", "Bounce, with tail", "Fur", 0, 2, 0.01f, 0.2f),
        new("Wool", "Wool", "Fur", 0, 0.25f, 0.005f, 0.3f, BodyKind.Beast),
        new("WoolLumps", "Wool lumps", "Fur", 0.06f, 0.3f, 0.005f, 0.1f, BodyKind.Beast),
        new("WoolCap", "Wool on the head", "Fur", 0, 1, 0.01f, 0.3f, BodyKind.Beast),
        new("ManeLength", "Long mane", "Fur", 0, 0.7f, 0.01f, 0.25f, BodyKind.Beast),
        new("TailHair", "Long tail hair", "Fur", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("NeckFur", "Neck", "Fur", 0, 1, 0.01f, 0.2f),
        new("BackFur", "Back crest", "Fur", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("NeckCrest", "Standing mane", "Fur", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("BellyFur", "Belly", "Fur", 0, 1, 0.01f, 0.2f),
        new("TailFur", "Tail", "Fur", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("TailFurStart", "Tail tassel", "Fur", 0, 0.9f, 0.01f, 0.05f, BodyKind.Beast),
        new("LegFur", "Above the feet", "Fur", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("BodyFur", "Whole body", "Fur", 0, 1, 0.01f, 0.2f),

        new("LionMane", "Length", "Lion's mane", 0, 0.7f, 0.01f, 0.15f, BodyKind.Beast),
        new("ManeFullness", "Fullness", "Lion's mane", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("ManeCrown", "Crown height", "Lion's mane", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("ManeCheeks", "Cheek volume", "Lion's mane", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("ManeChest", "Chest length", "Lion's mane", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("ManeDark", "Darkness", "Lion's mane", 0, 1, 0.01f, 0.6f, BodyKind.Beast),
        new("ManeWild", "Irregularity", "Lion's mane", 0, 1, 0.01f, 0.3f, BodyKind.Beast),

        new("AntlerSize", "Antler size", "Weapons", 0, 1.6f, 0.01f, 0.4f),
        new("AntlerPoints", "Antler points", "Weapons", 1, 8, 1, 0.5f),
        new("AntlerPalm", "Antler shovels", "Weapons", 0, 1, 0.01f, 0.2f),
        new("AntlerForward", "Antlers sweep ahead", "Weapons", 0, 1, 0.01f, 0.1f),
        new("AntlerUpright", "Shovels upright", "Weapons", 0, 1, 0.01f, 0.1f),
        new("NoseHorn", "Nose horn", "Weapons", 0, 0.6f, 0.005f, 0.3f, BodyKind.Beast),
        new("TuskSize", "Tusks", "Weapons", 0, 0.3f, 0.005f, 0.4f, BodyKind.Beast),
        new("TuskLength", "Elephant tusks", "Weapons", 0, 1.6f, 0.01f, 0.2f, BodyKind.Beast),
        new("TuskCurl", "Tusks curl up", "Weapons", -60, 300, 1, 0.1f, BodyKind.Beast),
        new("TuskSpread", "Tusk spread", "Weapons", 0, 60, 1, 0.1f, BodyKind.Beast),
        new("HornLength", "Horn length", "Weapons", 0, 1.5f, 0.01f, 0.3f),
        new("HornThickness", "Horn thickness", "Weapons", 0.01f, 0.12f, 0.001f, 0.2f),
        new("HornSplay", "Horn splay", "Weapons", 0, 110, 1, 0.1f),
        new("HornTilt", "Horns lean back", "Weapons", -45, 90, 1, 0.2f),
        new("HornKnob", "Horn knobs", "Weapons", 0, 1, 0.01f, 0.1f),
        new("HornCurl", "Horns curl back", "Weapons", -180, 540, 1, 0.2f),
        new("HornLift", "Horns bend up", "Weapons", -90, 180, 1, 0.2f),

        new("HornPairs", "Horn pairs", "Weapons", 1, 3, 1, 0),
        new("HornSet", "Horns set back", "Weapons", -1, 1, 0.01f, 0.1f),
        new("HornTwist", "Horn ridges", "Weapons", 0, 1, 0.01f, 0.1f),
        new("MiddleHorn", "Middle horn", "Weapons", 0, 1.5f, 0.01f, 0.2f, BodyKind.Beast),
        new("MiddleHornTilt", "Points ahead", "Weapons", -30, 100, 1, 0.1f, BodyKind.Beast),
        new("Fangs", "Fangs", "Weapons", 0, 0.4f, 0.005f, 0.2f, BodyKind.Beast),

        new("Posture", "Breast up", "Bird", -20, 60, 1, 0.15f, BodyKind.Bird),
        new("Bill", "Flat bill", "Bird", 0, 1, 0.01f, 0.05f, BodyKind.Bird),
        new("Hook", "Hooked beak", "Bird", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("Talons", "Talons", "Bird", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("FaceDisc", "Owl face", "Bird", 0, 1.2f, 0.01f, 0.05f, BodyKind.Bird),
        new("EarTufts", "Ear tufts", "Bird", 0, 1.5f, 0.01f, 0.2f, BodyKind.Bird),
        new("Frown", "Frown", "Bird", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("Comb", "Comb", "Bird", 0, 1.5f, 0.01f, 0.25f, BodyKind.Bird),
        new("Wattles", "Wattles", "Bird", 0, 1.5f, 0.01f, 0.25f, BodyKind.Bird),
        new("Snood", "Snood", "Bird", 0, 1, 0.01f, 0.3f, BodyKind.Bird),
        new("WingLength", "Wing length", "Bird", 0.2f, 1.4f, 0.01f, 0.06f, BodyKind.Bird),
        new("WingDepth", "Wing depth", "Bird", 0.1f, 0.6f, 0.01f, 0.08f, BodyKind.Bird),
        new("WingReach", "Wing unfolds", "Bird", 0, 1.2f, 0.01f, 0.06f, BodyKind.Bird),
        new("TailFan", "Tail spread", "Bird", 0, 240, 1, 0.15f, BodyKind.Bird),
        new("TailTent", "Tail folded up", "Bird", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("Sickles", "Sickle feathers", "Bird", 0, 1.2f, 0.01f, 0.15f, BodyKind.Bird),
        new("Webbed", "Webbed feet", "Bird", 0, 1, 1, 0, BodyKind.Bird),

        new("StrideLength", "Stride", "Movement", 0.4f, 1.6f, 0.01f, 0.08f),
        new("StepHeight", "Step height", "Movement", 0.2f, 2.5f, 0.01f, 0.15f),
        new("SpineFlex", "Back flex", "Movement", 0, 1.5f, 0.01f, 0.15f, BodyKind.Beast),

        new("HeadBob", "Head bob", "Movement", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("Waddle", "Waddle", "Movement", 0, 1.5f, 0.01f, 0.2f, BodyKind.Bird),

        new("BellyHeight", "Belly reach", "Coat", 0, 1, 0.01f, 0.25f),
        new("BackStripe", "Back stripe", "Coat", 0, 1, 0.01f, 0.4f),
        new("SockHeight", "Socks", "Coat", 0, 0.8f, 0.01f, 0.3f, BodyKind.Beast),
        new("FaceMask", "Face mask", "Coat", 0, 1, 0.01f, 0.3f, BodyKind.Beast),
        new("MuzzleBand", "Muzzle band", "Coat", 0, 1, 0.01f, 0.15f, BodyKind.Beast),
        new("Patches", "Patches", "Coat", 0, 1, 0.01f, 0.4f),
        new("PatchSize", "Patch size", "Coat", 0.08f, 0.8f, 0.01f, 0.25f),
        new("Stripes", "Stripes", "Coat", 0, 1, 0.01f, 0.15f),
        new("StripeSize", "Stripe distance", "Coat", 0.06f, 0.5f, 0.005f, 0.12f),
        new("StripeWild", "Ragged stripes", "Coat", 0, 1, 0.01f, 0.3f),
        new("Spots", "Spots", "Coat", 0, 1, 0.01f, 0.1f),
        new("SpotSize", "Spot distance", "Coat", 0.06f, 0.4f, 0.005f, 0.1f),
        new("SpotsHigh", "Spots on back only", "Coat", 0, 1, 1, 0, BodyKind.Beast),
        new("Net", "Net", "Coat", 0, 1, 0.01f, 0.15f, BodyKind.Beast),
        new("Collar", "Mane colour", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Beast),
        new("Belt", "Belt", "Coat", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("Blaze", "Blaze", "Coat", 0, 1, 0.01f, 0.5f, BodyKind.Beast),
        new("EyeRing", "Eye rings", "Coat", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("Cross", "Shoulder cross", "Coat", 0, 1, 0.01f, 0.2f, BodyKind.Beast),
        new("Bib", "Bib", "Coat", 0, 1, 0.01f, 0.4f, BodyKind.Beast),
        new("RumpPatch", "Rump patch", "Coat", 0, 1, 0.01f, 0.3f, BodyKind.Beast),
        new("TailTip", "Tail tip", "Coat", 0, 1, 0.01f, 0.3f),
        new("Mottle", "Mottling", "Coat", 0, 1, 0.01f, 0.3f),
        new("HeadCap", "Head colour", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("NeckRing", "Neck ring", "Coat", 0, 0.5f, 0.01f, 0.15f, BodyKind.Bird),
        new("Hackle", "Neck colour", "Coat", 0, 1, 0.01f, 0.15f, BodyKind.Bird),
        new("BreastPatch", "Breast colour", "Coat", 0, 1, 0.01f, 0.15f, BodyKind.Bird),
        new("BareFace", "Bare face", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("Speckles", "Speckles", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        new("BeakTip", "Beak tip", "Coat", 0, 1, 1, 0, BodyKind.Bird),
        new("WingTip", "Wing tips", "Coat", 0, 1, 0.01f, 0.15f, BodyKind.Bird),
        new("WingBar", "Wing bar", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Bird),
        .. ReptileParameters.Own, .. SnakeParameters.Own, .. FrogParameters.Own, .. BatParameters.Own, .. SpiderParameters.Own,
        .. FishParameters.Own, .. DinoParameters.Own, // last, so that variations of older animals stay the same
    ];

    /// <summary>Throws if a number cannot be used. Recipes are edited by hand, so out-of-range values are clamped, not refused.</summary>
    public static AnimalRecipe Sanitize(AnimalRecipe recipe)
    {
        var r = recipe.Clone();
        foreach (var p in All)
        {
            float value = p.Get(r);
            if (!float.IsFinite(value)) throw new FormatException($"{p.Key} is not a number.");
            p.Set(r, value);
        }
        r.TriangleBudget = Math.Clamp(r.TriangleBudget, MinimumBudget, MaximumBudget);
        return r;
    }

    /// <summary>The one animal this seed stands for: the preset with small personal differences, then its age applied.</summary>
    public static AnimalRecipe Individual(AnimalRecipe recipe)
    {
        var r = Sanitize(Varieties.Settle(recipe));
        for (int i = 0; i < All.Count; i++)
        {
            var p = All[i];
            float jitter = new Rng(Rng.Key(r.Seed, p.Key.Aggregate(17, (h, c) => h * 31 + c))).Signed() * p.Jitter * r.Individuality;
            if (jitter != 0) p.Set(r, p.Get(r) * (1 + jitter));
        }
        float y = r.Youth;
        if (r.Shaggy > 0.01f)
        {
            r.BodyFur = MathF.Max(r.BodyFur, 0.4f + 0.6f * r.Shaggy);
            r.BellyFur = MathF.Max(r.BellyFur, 0.8f * r.Shaggy);
            r.FurLength = MathF.Max(r.FurLength, 0.05f + 0.13f * r.Shaggy);
            // Birds already spend much of their budget on feathers and need the rest for a round body.
            r.FurShare = MathF.Max(r.FurShare, r.Body != BodyKind.Beast ? 0.10f + 0.12f * r.Shaggy : 0.24f + 0.26f * r.Shaggy);
        }
        if (r.Body == BodyKind.Bird)
        {
            // Nothing of a mammal's manes or underside.
            r.BackFur = r.NeckCrest = r.TailFur = r.LegFur = r.ManeLength = r.LionMane = r.TailHair = r.Wool = r.WoolCap = r.Udder = r.CamelHump = r.Hump = r.Arch = r.Net = 0;
            r.HipHeight = 1;
            r.WaistDepth = r.ChestDepth;
            r.HipWidth = r.ChestWidth;
            if (y > 0) Chick(r, y);
        }
        else if (r.Body == BodyKind.Reptile) ReptileParameters.Settle(r);
        else if (r.Body == BodyKind.Dinosaur) DinoParameters.Settle(r);
        else if (r.Body == BodyKind.Snake) SnakeParameters.Settle(r);
        else if (r.Body == BodyKind.Frog) FrogParameters.Settle(r);
        else if (r.Body == BodyKind.Bat) BatParameters.Settle(r);
        else if (r.Body == BodyKind.Spider) SpiderParameters.Settle(r);
        else if (r.Body is BodyKind.Fish or BodyKind.Seal) FishParameters.Settle(r);
        else if (y > 0)
        {
            r.Size *= Lerp(1, 0.42f);
            r.HeadSize *= Lerp(1, 1.4f);
            r.MuzzleLength *= Lerp(1, 0.72f);
            r.Brow = Lerp(r.Brow, MathF.Max(r.Brow, 0.6f));
            r.EyeSize *= Lerp(1, 1.6f);
            r.EarLength *= Lerp(1, 1.15f);
            r.NeckLength *= Lerp(1, 0.85f);
            r.BodyLength *= Lerp(1, 0.88f);
            r.ChestDepth *= Lerp(1, 0.86f);
            r.WaistDepth *= Lerp(1, 0.9f);
            r.LegThickness *= Lerp(1, 1.12f);
            r.TailLength *= Lerp(1, 0.75f);
            r.Hump *= 1 - y; r.Ruff *= 1 - y; r.Mane *= 1 - y; r.BackFur *= 1 - y; r.FurLength *= Lerp(1, 0.7f); r.ManeLength *= Lerp(1, 0.4f);
            r.AntlerSize *= MathF.Max(0, 1 - y * 1.6f);
            r.NoseHorn *= MathF.Max(0, 1 - y * 1.6f);
            r.Collar *= MathF.Max(0, 1 - y * 1.6f);
            r.LionMane *= MathF.Max(0, 1 - y * 1.6f);
            r.TuskSize *= MathF.Max(0, 1 - y * 1.6f);
            r.HornLength *= MathF.Max(0, 1 - y * 1.6f);
            r.TuskLength *= MathF.Max(0, 1 - y * 1.6f); r.TrunkLength *= Lerp(1, 0.75f); r.EarFlap *= Lerp(1, 0.9f);
            r.MiddleHorn *= Lerp(1, 0.25f); r.Fangs *= Lerp(1, 0.25f); r.SpikeSize *= Lerp(1, 0.35f); r.Sail *= Lerp(1, 0.4f); r.TailClub *= Lerp(1, 0.5f); r.TailSpikes *= Lerp(1, 0.3f); r.Wings *= Lerp(1, 0.45f);
            r.Wool *= Lerp(1, 0.4f);
            r.Beard *= MathF.Max(0, 1 - y * 1.6f);
            r.CamelHump *= Lerp(1, 0.35f);
            r.Udder *= MathF.Max(0, 1 - y * 2);
        }
        Proportions(r);
        if (r.Body == BodyKind.Snake) r.Size /= Anatomy.SnakeLength(r); // from its whole length to the size of a unit
        if (r.Body == BodyKind.Bat) r.Size /= Anatomy.BatSpan(r);
        if (r.Body == BodyKind.Spider) r.Size /= Anatomy.SpiderSpan(r);
        if (r.Body is BodyKind.Fish or BodyKind.Seal) r.Size /= Anatomy.SwimLength(r);
        return r;
        float Lerp(float a, float b) => a + (b - a) * y;
    }

    private static readonly System.Reflection.PropertyInfo[] HeadLengths = Lengths("TrunkLength TrunkThickness EarFlap TuskLength HeadSize MuzzleLength MuzzleThickness EyeSize EarLength EarWidth Beard AntlerSize TuskSize NoseHorn HornLength HornThickness MiddleHorn Fangs");
    private static readonly System.Reflection.PropertyInfo[] OtherLengths = Lengths("BodyLength ChestDepth ChestWidth WaistDepth HipWidth Hump Arch CamelHump LegThickness ThighSize HindSet FootSize Claws NeckLength NeckThickness NeckDip Mane TailLength TailThickness TailClub TailSpikes TailFin FurLength Wool WoolLumps ManeLength LionMane SpikeSize Sail Wings PatchSize StripeSize SpotSize");
    private static System.Reflection.PropertyInfo[] Lengths(string names) => [.. names.Split(' ').Select(n => typeof(AnimalRecipe).GetProperty(n)!)];

    /// <summary>
    /// Works the proportion sliders into the other numbers. All of those are in shoulder heights, so longer front legs mean a
    /// taller animal of which everything else is a smaller part.
    /// </summary>
    private static void Proportions(AnimalRecipe r)
    {
        if (r.HeadScale != 1) Scale(HeadLengths, r.HeadScale);
        r.FootSize *= r.FootScale;
        r.Claws *= r.ClawScale;
        r.HeadScale = r.FootScale = r.ClawScale = 1;
        if (r.Body == BodyKind.Beast && (r.FrontLegs != 1 || r.HindLegs != 1))
        {
            float front = r.FrontLegs, hind = r.HindLegs, tall = 1 + (front - 1) * (1 - r.ChestDepth);
            r.HipHeight = (r.HipHeight + (hind - 1) * (r.HipHeight - r.WaistDepth)) / tall;
            r.WristHeight *= front / tall;
            r.HockHeight *= hind / tall;
            r.HockBack *= hind / tall;
            Scale(HeadLengths, 1 / tall);
            Scale(OtherLengths, 1 / tall);
            r.Size *= tall;
        }
        r.FrontLegs = r.HindLegs = 1;

        void Scale(System.Reflection.PropertyInfo[] lengths, float by) { foreach (var p in lengths) p.SetValue(r, (float)p.GetValue(r)! * by); }
    }

    /// <summary>A ball of down on big feet, with stubs for wings and no tail to speak of.</summary>
    private static void Chick(AnimalRecipe r, float y)
    {
        r.Size *= Lerp(1, 0.34f);
        r.HeadSize *= Lerp(1, 1.75f);
        r.EyeSize *= Lerp(1, 1.9f);
        r.MuzzleLength *= Lerp(1, 1.2f);
        r.MuzzleThickness *= Lerp(1, 1.25f);
        r.EyeColor = Geo.MixHex(r.EyeColor, "#1A100A", y);
        r.NeckLength *= Lerp(1, 0.62f);
        r.NeckThickness *= Lerp(1, 1.25f);
        r.BodyLength *= Lerp(1, 0.85f);
        r.WingLength *= Lerp(1, 0.5f);
        r.WingDepth *= Lerp(1, 0.62f);
        r.TailLength *= Lerp(1, 0.25f);
        r.LegThickness *= Lerp(1, 1.25f);
        r.TailFan = Lerp(r.TailFan, 20);
        float grown = MathF.Max(0, 1 - y * 1.6f), feathered = MathF.Min(1, y * 1.5f);
        r.Comb *= grown; r.Wattles *= grown; r.Snood *= grown; r.Sickles *= grown; r.BareFace *= grown; r.NeckRing *= grown; r.WingBar *= grown; r.Spots *= grown; r.Speckles *= grown;
        r.Hook *= Lerp(1, 0.6f); r.Talons *= grown; r.EarTufts *= grown; r.Frown *= grown;
        (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor) = (Down(r.CoatColor), Down(r.BackColor), Down(r.BellyColor), Down(r.HeadColor), Down(r.NeckColor));
        (r.BreastColor, r.WingColor, r.WingTipColor, r.TailColor, r.TailTipColor) = (Down(r.BreastColor), Down(r.WingColor), Down(r.WingTipColor), Down(r.TailColor), Down(r.TailTipColor));

        float Lerp(float a, float b) => a + (b - a) * y;
        string Down(string color) => Geo.MixHex(color, r.DownColor, feathered);
    }

    /// <summary>A sibling recipe: new seed and every unlocked shape nudged. Strength 0 only changes the seed.</summary>
    public static AnimalRecipe Mutate(AnimalRecipe source, float strength, ulong seed, IReadOnlySet<string>? locked = null)
    {
        var rng = new Rng(seed);
        var result = source.Clone();
        if (locked?.Contains("Seed") != true) result.Seed = rng.Next() % 1_000_000;
        foreach (var p in All)
        {
            float amount = rng.Signed(); // always drawn, so a lock never changes the other parameters
            if (p.Jitter == 0 || locked?.Contains(p.Key) == true) continue;
            p.SetRounded(result, p.Get(source) * (1 + amount * p.Jitter * strength * 2));
        }
        return result;
    }
}
