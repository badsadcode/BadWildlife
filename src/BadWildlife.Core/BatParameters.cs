namespace BadWildlife.Core;

/// <summary>Which sliders do something for a bat, how far they go, and its own ones.</summary>
internal static class BatParameters
{
    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size BodyLength ChestDepth ChestWidth WaistDepth HipHeight HipWidth Arch LegThickness ThighSize FootScale FootSize Toes LegLength " +
        "NeckLength NeckAngle NeckThickness Ruff HeadScale HeadSize HeadAngle MuzzleLength MuzzleThickness MuzzleTaper Brow Cheeks Snout Nostrils HeadDome EyeSize Pupil EyesForward " +
        "EarLength EarWidth EarSplay EarTilt EarSet EarTuft EarRoundness TailLength TailThickness Wings WingsWidth Fangs " +
        "SpikeSize SpikeCount SpikeRows SpikePlate SpikeLean SpikeNeck HornLength HornThickness HornSplay HornTilt HornKnob HornCurl HornLift HornPairs HornSet HornTwist " +
        "Shaggy FurShare FurLength FurLift FurHang FurSway NeckFur BackFur BellyFur BodyFur StrideLength StepHeight " +
        "BellyHeight BackStripe FaceMask Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Net Collar Bib EyeRing Mottle").Split(' ')];

    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["BodyLength"] = (0.9f, 1.9f), ["ChestDepth"] = (0.45f, 0.85f), ["ChestWidth"] = (0.4f, 1.1f), ["WaistDepth"] = (0.35f, 0.75f), ["HipHeight"] = (0.7f, 1.05f), ["HipWidth"] = (0.25f, 0.8f), ["LegLength"] = (0.7f, 1.6f),
        ["NeckLength"] = (0.1f, 0.7f), ["NeckThickness"] = (0.1f, 0.4f), ["HeadSize"] = (0.2f, 0.5f), ["MuzzleLength"] = (0.05f, 0.7f), ["MuzzleThickness"] = (0.05f, 0.3f), ["EyeSize"] = (0.015f, 0.16f),
        ["EarLength"] = (0.1f, 1.8f), ["EarWidth"] = (0.08f, 0.6f), ["TailLength"] = (0.03f, 1.6f), ["TailThickness"] = (0.01f, 0.12f), ["Wings"] = (0.4f, 1.6f), ["FootSize"] = (0.04f, 0.2f), ["LegThickness"] = (0.03f, 0.15f), ["Fangs"] = (0, 0.3f),
    };

    public static readonly AnimalParameter[] Own =
    [
        new("Fingers", "Finger length", "Wings", 1.4f, 3.2f, 0.01f, 0.04f, BodyKind.Bat),
        new("TailSkin", "Skin between the legs", "Wings", 0, 1, 0.01f, 0.05f, BodyKind.Bat),
        new("NoseLeaf", "Nose leaf", "Head", 0, 1.2f, 0.01f, 0.1f, BodyKind.Bat),
        new("Tragus", "Spike in the ear", "Ears", 0, 1, 0.01f, 0.1f, BodyKind.Bat),
    ];

    /// <summary>Puts back everything a bat has no use for. Pups are furry handfuls with wings too short to fly.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        (r.SockHeight, r.TailAngle, r.WingsSkin, r.Foot) = (0, 22, 1, FootKind.Paw);
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.36f);
        r.Wings *= Lerp(0.62f);
        r.HeadSize *= Lerp(1.22f); r.MuzzleLength *= Lerp(0.75f); r.EyeSize *= Lerp(1.4f); r.EarLength *= Lerp(0.8f);
        r.BodyLength *= Lerp(0.9f); r.NeckLength *= Lerp(0.85f);
        r.Ruff *= 1 - y; r.FurLength *= Lerp(0.6f); r.Fangs *= Lerp(0.2f); r.NoseLeaf *= Lerp(0.7f); r.HornLength *= MathF.Max(0, 1 - y * 1.6f); r.SpikeSize *= Lerp(0.35f);

        float Lerp(float young) => 1 + (young - 1) * y;
    }
}
