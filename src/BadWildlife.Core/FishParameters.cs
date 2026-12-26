namespace BadWildlife.Core;

/// <summary>Which sliders do something for fish, whales and seals, how far they go, and their own ones. The body is two units long.</summary>
internal static class FishParameters
{
    private const string Both = "Individuality Youth Size ChestDepth ChestWidth HeadSize MuzzleLength MuzzleThickness EyeSize Teeth BellyHeight BackStripe Patches PatchSize Spots SpotSize SpotsHigh Net Mottle Gloss FaceMask ";
    public static readonly HashSet<string> FishShared = [.. (Both + "Arch HeadFlat EyesHigh Stripes StripeSize StripeWild Lines MarkEdge TailTip Thorns").Split(' ')];
    public static readonly HashSet<string> SealShared = [.. (Both + "NeckThickness TuskLength EarLength SideFin SideFinWidth SideFinDroop SideFinSweep TailSpan TailFinLength FinTips").Split(' ')];

    public static readonly Dictionary<string, (float Min, float Max)> FishRanges = new()
    {
        ["Size"] = (0.03f, 34), ["ChestDepth"] = (0.10f, 1.9f), ["ChestWidth"] = (0.08f, 1.5f), ["HeadSize"] = (0.15f, 0.9f), ["HeadFlat"] = (0.25f, 4), ["Arch"] = (-0.15f, 0.2f),
        ["MuzzleLength"] = (0, 0.5f), ["MuzzleThickness"] = (0.02f, 0.16f), ["EyeSize"] = (0.008f, 0.14f), ["EyesHigh"] = (-0.5f, 1), ["Teeth"] = (0, 0.16f),
        ["StripeSize"] = (0.05f, 1.2f), ["SpotSize"] = (0.03f, 0.5f), ["PatchSize"] = (0.08f, 0.8f), ["Thorns"] = (0, 0.2f),
    };
    public static readonly Dictionary<string, (float Min, float Max)> SealRanges = new()
    {
        ["Size"] = (0.3f, 8), ["ChestDepth"] = (0.25f, 0.9f), ["ChestWidth"] = (0.25f, 1.1f), ["HeadSize"] = (0.08f, 0.24f), ["MuzzleLength"] = (0.03f, 0.25f), ["MuzzleThickness"] = (0.04f, 0.16f),
        ["EyeSize"] = (0.008f, 0.05f), ["Teeth"] = (0, 0.06f), ["NeckThickness"] = (0.08f, 0.35f), ["TuskLength"] = (0, 0.6f), ["EarLength"] = (0, 0.08f), ["SpotSize"] = (0.03f, 0.4f), ["PatchSize"] = (0.08f, 0.8f),
    };

    private const BodyKind Fish = BodyKind.Fish, Seal = BodyKind.Seal;

    public static readonly AnimalParameter[] Own =
    [
        new("Deepest", "Thickest at", "Fish", 0.12f, 0.6f, 0.01f, 0.03f, Fish),
        new("NosePoint", "Pointed nose", "Fish", 0, 1, 0.01f, 0.05f, Fish),
        new("NoseHeight", "Nose height", "Fish", -0.8f, 0.8f, 0.01f, 0.05f, Fish),
        new("RearFull", "Thick rear", "Fish", 0, 1, 0.01f, 0.05f, Fish),
        new("TailFrom", "Tail starts at", "Fish", 0.4f, 1, 0.01f, 0, Fish),
        new("Stalk", "Tail stalk", "Fish", 0.02f, 0.5f, 0.01f, 0.05f, Fish),
        new("Wriggle", "Wriggle", "Fish", 0, 1, 0.01f, 0.03f, Fish),
        new("MouthSize", "Mouth", "Fish", 0, 0.6f, 0.01f, 0.04f, Fish),
        new("MouthLow", "Mouth below", "Fish", 0, 1, 0.01f, 0.03f, Fish),
        new("JawNarrow", "Narrow jaw", "Fish", 0, 0.8f, 0.01f, 0, Fish),
        new("EyeBack", "Eyes back", "Fish", 0, 1, 0.01f, 0.05f, Fish),
        new("Melon", "Forehead", "Fish", 0, 1, 0.01f, 0.05f, Fish),
        new("Hammer", "Hammer", "Fish", 0, 0.6f, 0.01f, 0.05f, Fish),
        new("Sword", "Sword", "Fish", 0, 1.2f, 0.01f, 0.08f, Fish),
        new("Tusk", "Spiral tusk", "Fish", 0, 1.6f, 0.01f, 0.1f, Fish),
        new("Barbels", "Barbels", "Fish", 0, 0.8f, 0.01f, 0.1f, Fish),
        new("Lamp", "Lamp", "Fish", 0, 0.8f, 0.01f, 0.08f, Fish),
        new("Gills", "Gill slits", "Fish", 0, 7, 1, 0, Fish),
        new("Grooves", "Throat grooves", "Fish", 0, 1, 0.01f, 0, Fish),
        new("Puff", "Puffs up", "Fish", 0, 1, 0.01f, 0.05f, Fish),

        new("DorsalFin", "Back fin", "Fins", 0, 1.2f, 0.01f, 0.08f, Fish),
        new("DorsalBase", "Back fin length", "Fins", 0.05f, 1.7f, 0.01f, 0.05f, Fish),
        new("DorsalPlace", "Back fin place", "Fins", 0.05f, 0.85f, 0.01f, 0.02f, Fish),
        new("DorsalFringe", "Back fin shape", "Fins", 0, 1, 0.01f, 0, Fish),
        new("SecondDorsal", "Second back fin", "Fins", 0, 0.6f, 0.01f, 0.08f, Fish),
        new("AnalFin", "Rear belly fin", "Fins", 0, 1.2f, 0.01f, 0.08f, Fish),
        new("BellyFins", "Belly fins", "Fins", 0, 1, 0.01f, 0.08f, Fish),
        new("Finlets", "Finlets", "Fins", 0, 1, 0.01f, 0, Fish),
        new("Disc", "Wings (ray)", "Fins", 0, 2.4f, 0.01f, 0.05f, Fish),
        new("DiscFrom", "Wings start", "Fins", 0, 0.3f, 0.01f, 0, Fish),
        new("DiscPoint", "Wing points", "Fins", 0, 1, 0.01f, 0.03f, Fish),
        new("DiscSharp", "Pointed wings", "Fins", 0, 1, 0.01f, 0.03f, Fish),
        new("HeadFins", "Head fins", "Fins", 0, 0.5f, 0.01f, 0.06f, Fish),
        new("SideFin", "Side fins", "Fins", 0, 1.4f, 0.01f, 0.06f, Fish),
        new("SideFinWidth", "Side fin width", "Fins", 0.04f, 0.8f, 0.01f, 0.05f, Fish),
        new("SideFinDroop", "Side fin droop", "Fins", -30, 85, 1, 0.05f, Fish),
        new("SideFinSweep", "Side fin sweep", "Fins", 0, 80, 1, 0.05f, Fish),
        new("TailSpan", "Tail width", "Fins", 0.02f, 1.6f, 0.01f, 0.06f, Fish),
        new("TailFinLength", "Tail length", "Fins", 0.03f, 1.6f, 0.01f, 0.06f, Fish),
        new("TailFork", "Tail fork", "Fins", 0, 1, 0.01f, 0.05f, Fish),
        new("TailLobe", "Upper lobe", "Fins", -0.6f, 0.6f, 0.01f, 0.05f, Fish),

        new("SeaNeck", "Neck ends at", "Sea reptile", 0, 0.62f, 0.01f, 0, Fish),
        new("SeaNeckThickness", "Neck thickness", "Sea reptile", 0.025f, 0.3f, 0.005f, 0.06f, Fish),
        new("SeaHeadHeight", "Head height", "Sea reptile", 0.05f, 0.6f, 0.01f, 0.05f, Fish),
        new("HindFin", "Hind flippers", "Sea reptile", 0, 1.2f, 0.01f, 0.05f, Fish),
        new("HindFinWidth", "Hind flipper width", "Sea reptile", 0.04f, 0.6f, 0.01f, 0.05f, Fish),
        new("HindPlace", "Hind flipper place", "Sea reptile", 0.45f, 0.92f, 0.01f, 0, Fish),
        new("Rowing", "Swims with flippers", "Sea reptile", 0, 1, 0.01f, 0, Fish),
        new("TeethOut", "Teeth show", "Sea reptile", 0, 1, 0.01f, 0, Fish),
        new("Snorkel", "Snorkel", "Shell", 0, 0.2f, 0.005f, 0.1f, Fish),
        new("SeaBeak", "Hooked beak", "Shell", 0, 1, 0.01f, 0.05f, Fish),
        new("Shell", "Shell", "Shell", 0, 1.3f, 0.01f, 0.03f, Fish),
        new("ShellPlates", "Shell plates", "Shell", 0, 1, 0.01f, 0, Fish),

        new("SealUpright", "Sits up", "Seal", 0, 1, 0.01f, 0.03f, Seal),
        new("HeadHeight", "Head height", "Seal", 0, 0.3f, 0.01f, 0.05f, Seal),
        new("Whiskers", "Whiskers", "Seal", 0, 1, 0.01f, 0.08f, Seal),
        new("NoseBag", "Nose bag", "Seal", 0, 1, 0.01f, 0.08f, Seal),

        new("BellySharp", "Sharp belly line", "Coat", 0, 1, 0.01f, 0, Fish),
        new("EyePatch", "Eye patch", "Coat", 0, 1, 0.01f, 0.05f, Fish),
        new("Saddle", "Saddle", "Coat", 0, 1, 0.01f, 0.1f, Fish),
        new("FinTips", "Fin tips", "Coat", 0, 1, 0.01f, 0.05f, Fish),
    ];

    /// <summary>Puts back everything a swimmer has no use for, and makes the young ones look young.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        (r.BodyLength, r.FurShare, r.FurLength, r.FurSway, r.Shaggy) = (2, 0, 0, 0, 0);
        bool seal = r.Body == BodyKind.Seal;
        if (seal) (r.MouthSize, r.Deepest, r.TailFrom) = (0.1f, 0.42f, 1);
        float y = r.Youth;
        if (y > 0)
        {
            // Big head and eyes, small fins, no weapons.
            r.Size *= Lerp(seal || r.Flukes ? 0.42f : 0.25f);
            r.EyeSize *= Lerp(1.5f); r.HeadSize *= Lerp(seal ? 1.28f : 1.15f); r.MuzzleLength *= Lerp(0.72f);
            r.Sword *= Lerp(0.3f); r.Tusk *= MathF.Max(0, 1 - y * 1.4f); r.TuskLength *= MathF.Max(0, 1 - y * 1.4f); r.NoseBag *= MathF.Max(0, 1 - y * 1.4f); r.Teeth *= Lerp(0.6f);
            r.DorsalFin *= Lerp(0.85f); r.Disc *= Lerp(0.9f); r.TailFinLength *= Lerp(0.85f); r.Melon *= Lerp(0.8f); r.Barbels *= Lerp(0.7f);
            if (seal) { r.NeckThickness *= Lerp(1.12f); r.ChestDepth *= Lerp(0.95f); }
        }
        // Whatever the sliders say, the parts have to fit on each other.
        if (r.Disc > 0.02f) r.Disc = MathF.Max(r.Disc, r.ChestWidth * 0.5f + 0.15f);
        if (seal) r.HeadHeight = MathF.Max(r.HeadHeight, r.TuskLength + 0.07f - r.NeckThickness + r.HeadSize * 0.15f + r.MuzzleThickness * 0.3f);
        if (r.SeaNeck > 0.01f)
        {
            r.SeaNeck = MathF.Max(r.SeaNeck, MathF.Min(r.HeadSize / 2, 0.42f) + 0.04f); // a big head must not swallow it
            r.SeaNeckThickness = MathF.Min(r.SeaNeckThickness, r.ChestDepth * 0.45f);
            r.Deepest = MathF.Max(r.Deepest, r.SeaNeck + 0.10f);
            r.HindPlace = MathF.Max(r.HindPlace, r.SeaNeck + 0.20f);
        }
        r.Stalk = MathF.Min(r.Stalk, r.ChestDepth * 0.9f);
        r.DorsalBase = MathF.Min(r.DorsalBase, 2 * (0.98f - r.DorsalPlace));

        float Lerp(float young) => 1 + (young - 1) * y;
    }
}
