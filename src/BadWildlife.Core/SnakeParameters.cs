namespace BadWildlife.Core;

/// <summary>Which sliders do something for a snake, how far they go, and its own ones.</summary>
internal static class SnakeParameters
{
    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size ChestDepth ChestWidth NeckThickness TailThickness HeadScale HeadSize HeadFlat SnoutWidth EyesHigh EyeBulge MuzzleLength MuzzleThickness MuzzleTaper Brow Cheeks Nostrils EyeSize Pupil EyesForward " +
        "TongueLength Fangs Thorns SpikeSize SpikeCount SpikeRows SpikePlate SpikeLean SpikeTail SpikeNeck Sail Shaggy FurShare FurLength FurLift FurHang BodyFur NoseHorn HornLength HornThickness HornSplay HornTilt HornKnob HornCurl HornLift HornPairs HornSet HornTwist " +
        "BellyHeight BackStripe FaceMask NeckRing Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Net TailTip Mottle").Split(' ')];

    /// <summary>A snake is five units long, so its thickness is what makes it stout or slender.</summary>
    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["Size"] = (0.15f, 12), ["ChestDepth"] = (0.07f, 0.45f), ["ChestWidth"] = (0.07f, 0.6f), ["NeckThickness"] = (0.025f, 0.2f), ["TailThickness"] = (0.015f, 0.15f),
        ["HeadSize"] = (0.04f, 0.25f), ["MuzzleLength"] = (0.02f, 0.3f), ["MuzzleThickness"] = (0.015f, 0.15f), ["MuzzleTaper"] = (0.35f, 1.2f), ["EyeSize"] = (0.006f, 0.08f),
        ["HornTilt"] = (-90, 90), ["StripeSize"] = (0.08f, 1), ["SpikeCount"] = (3, 40), ["Fangs"] = (0, 0.2f),
    };

    public static readonly AnimalParameter[] Own =
    [
        new("Coil", "Coiled up", "Snake", 0, 1, 0.01f, 0, BodyKind.Snake),
        new("RearUp", "Rears up", "Snake", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
        new("Waviness", "Waviness", "Snake", 0.2f, 1.3f, 0.01f, 0.08f, BodyKind.Snake),
        new("Waves", "Waves", "Snake", 1, 4, 0.05f, 0.08f, BodyKind.Snake),
        new("Hood", "Hood", "Snake", 0, 0.5f, 0.005f, 0.1f, BodyKind.Snake),
        new("HoodMark", "Hood mark", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
        new("BrowRidge", "Frown", "Snake", 0, 1.5f, 0.01f, 0.1f, BodyKind.Snake),
        new("Rattle", "Rattle", "Snake", 0, 1.5f, 0.01f, 0.2f, BodyKind.Snake),
        new("Paddle", "Oar tail", "Snake", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
        new("Diamonds", "Diamonds", "Coat", 0, 1, 0.01f, 0.08f, BodyKind.Snake),
        new("Zigzag", "Zigzag", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
        new("Lines", "Long stripes", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
        new("MarkEdge", "Marking's edge", "Coat", 0, 1, 0.01f, 0.1f, BodyKind.Snake),
    ];

    /// <summary>Puts back everything a snake has no use for, and makes a hatchling of a young one.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        (r.BodyLength, r.NeckLength, r.TailLength) = (2.2f, 0.5f, 2.1f);
        (r.NeckAngle, r.HeadAngle, r.TailAngle, r.TailCurl, r.NeckDip, r.Arch) = (0, 0, 0, 0, 0, 0);
        r.WaistDepth = r.ChestDepth;
        r.HipWidth = r.ChestWidth;
        r.NeckThickness = MathF.Min(r.NeckThickness, r.ChestDepth * 0.5f);
        r.TailThickness = MathF.Min(r.TailThickness, r.ChestDepth * 0.5f);
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.25f);
        r.HeadSize *= Lerp(1.35f);
        r.EyeSize *= Lerp(1.6f);
        r.MuzzleLength *= Lerp(0.8f);
        r.NeckThickness = MathF.Min(r.NeckThickness * Lerp(1.15f), r.ChestDepth * 0.5f);
        r.Fangs *= Lerp(0.7f); r.Rattle *= Lerp(0.25f); r.Hood *= Lerp(0.85f); r.Thorns *= Lerp(0.6f); r.HornLength *= Lerp(0.5f); r.NoseHorn *= Lerp(0.3f); r.SpikeSize *= Lerp(0.3f); r.Sail *= Lerp(0.3f);

        float Lerp(float young) => 1 + (young - 1) * y;
    }
}
