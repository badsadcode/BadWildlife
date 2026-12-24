namespace BadWildlife.Core;

/// <summary>Which sliders do something for a frog, how far they go, and its own ones.</summary>
internal static class FrogParameters
{
    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size ChestDepth ChestWidth WaistDepth HipWidth Arch LegThickness ThighSize FootScale FootSize Toes " +
        "HeadScale HeadSize HeadAngle MuzzleLength MuzzleThickness MuzzleTaper Brow Cheeks Nostrils EyeSize Pupil EyesForward TailLength TailThickness " +
        "BellyClear LegLength ToeLength ToePads HeadFlat SnoutWidth EyesHigh EyeBulge TongueLength Teeth Thorns Webbed " +
        "SpikeSize SpikeCount SpikeRows SpikePlate Sail SpikeLean SpikeNeck Shaggy FurShare FurLength FurLift FurHang BellyFur BodyFur NoseHorn HornLength HornThickness HornSplay HornTilt HornKnob HornCurl HornLift HornPairs HornSet HornTwist " +
        "StrideLength StepHeight BellyHeight BackStripe SockHeight FaceMask Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Net Mottle").Split(' ')];

    /// <summary>Limits that differ, because a frog is measured by its short trunk.</summary>
    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["Size"] = (0.01f, 3), ["ChestDepth"] = (0.25f, 0.9f), ["ChestWidth"] = (0.35f, 1.5f), ["WaistDepth"] = (0.2f, 0.8f), ["HipWidth"] = (0.3f, 1.3f), ["LegLength"] = (0.7f, 2.2f), ["BellyClear"] = (0.01f, 0.3f),
        ["HeadSize"] = (0.18f, 0.5f), ["HeadAngle"] = (-20, 40), ["MuzzleLength"] = (0.05f, 0.6f), ["MuzzleThickness"] = (0.05f, 0.3f), ["MuzzleTaper"] = (0.4f, 1.2f), ["EyeSize"] = (0.03f, 0.2f),
        ["ThighSize"] = (0.06f, 0.35f), ["LegThickness"] = (0.03f, 0.18f), ["FootSize"] = (0.05f, 0.3f), ["TailLength"] = (0.05f, 1.6f), ["TailThickness"] = (0.05f, 0.3f), ["StripeSize"] = (0.06f, 0.8f), ["HornTilt"] = (-90, 90), ["Webbed"] = (0, 1),
    };

    public static readonly AnimalParameter[] Own =
    [
        new("SitUp", "Sits up", "Frog", -5, 50, 1, 0.1f, BodyKind.Frog),
        new("Arms", "Arm length", "Frog", 0.45f, 1.3f, 0.01f, 0.06f, BodyKind.Frog),
        new("Warts", "Warts", "Frog", 0, 1, 0.01f, 0.15f, BodyKind.Frog),
        new("VocalSac", "Vocal sac", "Frog", 0, 1, 0.01f, 0.1f, BodyKind.Frog),
        new("LegBars", "Bars on the legs", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Frog),
        new("EyeMask", "Mask behind the eye", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Frog),
        new("Flank", "Colour of the flanks", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Frog),
    ];

    /// <summary>Puts back everything a frog has no use for. A young one has just left the water and still has its tadpole's tail.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        (r.BodyLength, r.NeckLength, r.NeckAngle, r.NeckDip, r.TailAngle, r.TailCurl, r.TailFlat) = (1, 0.12f, r.SitUp * 0.6f, 0, 10, 0, 1);
        r.NeckThickness = MathF.Min(r.ChestDepth * 0.5f, r.HeadSize * 0.95f);
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.28f);
        r.HeadSize *= Lerp(1.12f);
        r.EyeSize *= Lerp(1.4f);
        r.LegLength *= Lerp(0.82f);
        r.LegThickness *= Lerp(0.9f);
        r.TailLength += (1.25f - r.TailLength) * y;
        r.TailThickness += (0.17f - r.TailThickness) * y;
        r.TailFlat = 1 - 0.55f * y;
        r.Warts *= Lerp(0.2f); r.VocalSac *= MathF.Max(0, 1 - y * 1.6f); r.Teeth *= Lerp(0.5f); r.HornLength *= Lerp(0.4f); r.NoseHorn *= Lerp(0.3f); r.SpikeSize *= Lerp(0.3f); r.Sail *= Lerp(0.3f); r.Thorns *= Lerp(0.5f);

        float Lerp(float young) => 1 + (young - 1) * y;
    }
}
