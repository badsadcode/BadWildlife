namespace BadWildlife.Core;

/// <summary>Which sliders do something for a reptile, how far they go, and its own ones.</summary>
internal static class ReptileParameters
{
    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size BodyLength ChestDepth ChestWidth WaistDepth HipWidth Arch LegThickness ThighSize FootScale ClawScale FootSize Toes Claws " +
        "NeckLength NeckAngle NeckThickness HeadScale HeadSize HeadAngle MuzzleLength MuzzleThickness MuzzleTaper Brow Cheeks Nostrils EyeSize Pupil EyesForward TailLength TailThickness TailAngle TailCurl " +
        "SpikeSize SpikeCount SpikeRows SpikePlate Sail SpikeLean SpikeNeck SpikeTail Shaggy FurShare FurLength FurLift FurHang NeckFur BellyFur BodyFur NoseHorn HornLength HornThickness HornSplay HornTilt HornKnob HornCurl HornLift HornPairs HornSet HornTwist " +
        "StrideLength StepHeight BellyHeight BackStripe SockHeight FaceMask Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Net TailTip Mottle Shell ShellPlates SeaBeak Webbed Lines Speckles Snorkel").Split(' ')];

    /// <summary>Limits that differ, because a reptile is measured by its trunk.</summary>
    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["Size"] = (0.03f, 3), ["ChestDepth"] = (0.12f, 0.7f), ["ChestWidth"] = (0.12f, 0.9f), ["WaistDepth"] = (0.12f, 0.7f), ["HipWidth"] = (0.1f, 0.9f), ["TailLength"] = (0.2f, 3.2f), ["TailThickness"] = (0.02f, 0.3f),
        ["TailCurl"] = (-900, 360), ["TailAngle"] = (-60, 60), ["NeckLength"] = (0.08f, 0.8f), ["NeckAngle"] = (-20, 60), ["HeadAngle"] = (-20, 40), ["MuzzleLength"] = (0.02f, 0.8f), ["MuzzleThickness"] = (0.015f, 0.15f), ["MuzzleTaper"] = (0.35f, 1.2f),
        ["HeadSize"] = (0.04f, 0.3f), ["ThighSize"] = (0.02f, 0.2f), ["LegThickness"] = (0.015f, 0.1f), ["EyeSize"] = (0.008f, 0.1f), ["HornTilt"] = (-90, 90), ["StripeSize"] = (0.06f, 0.8f), ["SpikeCount"] = (3, 30), ["Shell"] = (0, 1.4f),
    };

    /// <summary>And for those with a shell, which is wider and higher than any lizard.</summary>
    public static readonly Dictionary<string, (float Min, float Max)> ShelledRanges = new() { ["ChestDepth"] = (0.16f, 1.1f), ["ChestWidth"] = (0.5f, 1.5f), ["WaistDepth"] = (0.16f, 1.1f), ["HipWidth"] = (0.5f, 1.5f), ["NeckLength"] = (0.12f, 1.5f) };

    public static readonly AnimalParameter[] Own =
    [
        new("BellyClear", "Belly height", "Reptile", 0.01f, 0.6f, 0.01f, 0.1f, BodyKind.Reptile),
        new("LegLength", "Leg length", "Reptile", 0.12f, 1, 0.01f, 0.08f, BodyKind.Reptile),
        new("Sprawl", "Leg splay", "Reptile", 0.1f, 0.85f, 0.01f, 0.08f, BodyKind.Reptile),
        new("ToeLength", "Toe length", "Reptile", 0.4f, 2.5f, 0.01f, 0.1f, BodyKind.Reptile),
        new("ToePads", "Sticky toes", "Reptile", 0, 1, 0.01f, 0.1f, BodyKind.Reptile),
        new("HeadFlat", "Head width", "Reptile", 0.5f, 2, 0.01f, 0.06f, BodyKind.Reptile),
        new("SnoutWidth", "Snout width", "Reptile", 0.5f, 2.5f, 0.01f, 0.06f, BodyKind.Reptile),
        new("EyesHigh", "Eyes on top", "Reptile", 0, 1, 0.01f, 0.05f, BodyKind.Reptile),
        new("EyeBulge", "Eye turrets", "Reptile", 0, 1, 0.01f, 0.05f, BodyKind.Reptile),
        new("Teeth", "Teeth", "Reptile", 0, 0.12f, 0.001f, 0.2f, BodyKind.Reptile),
        new("TongueLength", "Tongue", "Reptile", 0.02f, 2, 0.01f, 0.1f, BodyKind.Reptile),
        new("Dewlap", "Throat flap", "Reptile", 0, 0.5f, 0.005f, 0.2f, BodyKind.Reptile),
        new("Casque", "Helmet", "Reptile", 0, 2, 0.01f, 0.15f, BodyKind.Reptile),
        new("Frill", "Frill", "Reptile", 0, 0.8f, 0.01f, 0.1f, BodyKind.Reptile),
        new("Scutes", "Bony plates", "Reptile", 0, 2, 0.01f, 0.12f, BodyKind.Reptile),
        new("ScuteRows", "Rows of plates", "Reptile", 1, 6, 1, 0, BodyKind.Reptile),
        new("Thorns", "Thorns", "Reptile", 0, 0.25f, 0.005f, 0.15f, BodyKind.Reptile),
        new("Fringe", "Fringe of spines", "Reptile", 0, 0.2f, 0.005f, 0.15f, BodyKind.Reptile),
        new("TailFlat", "Tail width", "Reptile", 0.3f, 1.5f, 0.01f, 0.05f, BodyKind.Reptile),
        new("TailFat", "Fat tail", "Reptile", 0, 1, 0.01f, 0.2f, BodyKind.Reptile),
        new("ShellRim", "Edge height", "Shell", 0.15f, 0.7f, 0.01f, 0.03f, BodyKind.Reptile),
        new("ShellSteep", "Steep sides", "Shell", 0, 1, 0.01f, 0.05f, BodyKind.Reptile),
        new("ShellPear", "Wide rear", "Shell", -0.3f, 0.6f, 0.01f, 0.05f, BodyKind.Reptile),
        new("ShellKnobs", "Pyramids", "Shell", 0, 1, 0.01f, 0.15f, BodyKind.Reptile),
        new("ShellKeel", "Ridge on the back", "Shell", 0, 1, 0.01f, 0.15f, BodyKind.Reptile),
        new("ShellSaw", "Saw-toothed rear", "Shell", 0, 1, 0.01f, 0.15f, BodyKind.Reptile),
        new("ShellSaddle", "Raised front", "Shell", 0, 1, 0.01f, 0.1f, BodyKind.Reptile),
        new("ShellStar", "Rays", "Shell", 0, 1, 0.01f, 0.1f, BodyKind.Reptile),
        new("ShellBlotch", "Blotches", "Shell", 0, 1, 0.01f, 0.15f, BodyKind.Reptile),
        new("ShellEdge", "Coloured edge", "Shell", 0, 1, 0.01f, 0.1f, BodyKind.Reptile),
        new("Retract", "Hides in its shell", "Shell", 0, 1, 0.01f, 0, BodyKind.Reptile),
        new("CheekPatch", "Cheek patch", "Shell", 0, 1, 0.01f, 0.1f, BodyKind.Reptile),
    ];

    private static readonly HashSet<string> OnlyWithShell = [.. "ShellPlates SeaBeak Webbed Lines Speckles ShellRim ShellSteep ShellPear ShellKnobs ShellKeel ShellSaw ShellSaddle ShellStar ShellBlotch ShellEdge Retract Snorkel CheekPatch".Split(' ')];
    private static readonly HashSet<string> OnlyWithout = [.. "WaistDepth HipWidth Arch Scutes ScuteRows Dewlap".Split(' ')];
    public static bool Fits(string key, AnimalRecipe r) => r.Shell > 0.02f ? !OnlyWithout.Contains(key) : !OnlyWithShell.Contains(key);

    /// <summary>Puts back everything a reptile has no use for, and makes a hatchling of a young one.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        if (r.Shell > 0.02f) Fit(r);
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.22f);
        r.HeadSize *= Lerp(1.35f);
        r.EyeSize *= Lerp(1.7f);
        r.MuzzleLength *= Lerp(0.62f);
        r.MuzzleThickness *= Lerp(1.1f);
        r.NeckLength *= Lerp(0.9f);
        r.TailThickness *= Lerp(0.85f);
        r.LegThickness *= Lerp(1.1f);
        r.FootSize *= Lerp(1.15f);
        r.Teeth *= Lerp(0.6f); r.Dewlap *= Lerp(0.2f); r.Casque *= Lerp(0.35f); r.SpikeSize *= Lerp(0.3f); r.Sail *= Lerp(0.3f); r.Scutes *= Lerp(0.6f); r.Thorns *= Lerp(0.6f); r.Fringe *= Lerp(0.6f);
        r.NoseHorn *= Lerp(0.2f); r.HornLength *= Lerp(0.2f); r.Frill *= Lerp(0.85f);

        if (r.Shell > 0.02f) Fit(r);

        float Lerp(float young) => 1 + (young - 1) * y;
    }

    /// <summary>What comes out of a shell must be able to go back in.</summary>
    private static void Fit(AnimalRecipe r)
    {
        (r.WaistDepth, r.HipWidth) = (r.ChestDepth, r.ChestWidth);
        r.Shell = MathF.Max(r.Shell, 0.6f);
        r.BellyClear = MathF.Max(r.BellyClear, 0.02f);
        r.ShellRim = MathF.Max(r.ShellRim, MathF.Min(0.7f, 0.09f / r.ChestDepth));
        float opening = r.ChestDepth * r.ShellRim;
        r.NeckThickness = MathF.Min(r.NeckThickness, opening * 0.55f);
        r.ThighSize = MathF.Min(r.ThighSize, opening * 0.50f);
        r.TailThickness = MathF.Min(r.TailThickness, opening * 0.38f);
    }
}
