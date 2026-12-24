namespace BadWildlife.Core;

/// <summary>Which sliders do something for a spider, how far they go, and its own ones. Lengths are in lengths of the front body.</summary>
internal static class SpiderParameters
{
    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size LegLength LegThickness EyeSize StrideLength StepHeight " +
        "Shaggy FurShare FurLength FurLift BodyFur LegFur BellyHeight Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Mottle").Split(' ')];

    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["Size"] = (0.01f, 8), ["LegLength"] = (1.4f, 7), ["LegThickness"] = (0.02f, 0.24f), ["EyeSize"] = (0.015f, 0.12f), ["FurLength"] = (0, 0.5f), ["StripeSize"] = (0.1f, 0.8f), ["SpotSize"] = (0.1f, 0.8f),
    };

    private const BodyKind Spider = BodyKind.Spider;

    public static readonly AnimalParameter[] Own =
    [
        new("CarapaceWidth", "Front width", "Spider", 0.4f, 1.2f, 0.01f, 0.05f, Spider),
        new("CarapaceHeight", "Front height", "Spider", 0.2f, 0.9f, 0.01f, 0.06f, Spider),
        new("HeadHigh", "Square head", "Spider", 0, 1, 0.01f, 0.05f, Spider),
        new("AbdomenLength", "Rear length", "Spider", 0.4f, 3, 0.01f, 0.08f, Spider),
        new("AbdomenWidth", "Rear width", "Spider", 0.3f, 2.5f, 0.01f, 0.08f, Spider),
        new("AbdomenHeight", "Rear height", "Spider", 0.3f, 2.2f, 0.01f, 0.08f, Spider),
        new("AbdomenPoint", "Rear pointed", "Spider", 0, 1, 0.01f, 0.1f, Spider),
        new("AbdomenTilt", "Rear raised", "Spider", -20, 80, 1, 0.1f, Spider),
        new("Spinnerets", "Spinnerets", "Spider", 0, 1, 0.01f, 0.1f, Spider),
        new("Stance", "Standing height", "Spider", 0.15f, 2.5f, 0.01f, 0.06f, Spider),
        new("LegSpread", "Legs spread", "Spider", 0.35f, 0.92f, 0.01f, 0.03f, Spider),
        new("KneeArch", "Bent feet", "Spider", 0, 1.4f, 0.01f, 0.05f, Spider),
        new("FirstLegs", "First legs", "Spider", 0.6f, 1.8f, 0.01f, 0.02f, Spider),
        new("LastLegs", "Last legs", "Spider", 0.6f, 1.6f, 0.01f, 0.02f, Spider),
        new("Jaws", "Jaws", "Spider", 0.3f, 2.5f, 0.01f, 0.08f, Spider),
        new("SpiderFangs", "Fangs", "Spider", 0, 2.5f, 0.01f, 0.08f, Spider),
        new("Feelers", "Feelers", "Spider", 0.2f, 2, 0.01f, 0.06f, Spider),
        new("BigEyes", "Big eyes", "Spider", -1, 1, 0.01f, 0.05f, Spider),
        new("Gloss", "Shine", "Coat", 0, 1, 0.01f, 0.05f, Spider),
        new("Knees", "Knees", "Coat", 0, 1, 0.01f, 0.1f, Spider),
        new("LegRings", "Leg rings", "Coat", 0, 1, 0.01f, 0.1f, Spider),
        new("ShellBand", "Pale band", "Coat", 0, 1, 0.01f, 0.1f, Spider),
        new("Leaf", "Leaf", "Coat", 0, 1, 0.01f, 0.06f, Spider),
        new("BackLine", "Line", "Coat", 0, 1, 0.01f, 0.1f, Spider),
        new("Hourglass", "Hourglass", "Coat", 0, 1, 0.01f, 0.08f, Spider),
        new("PaleCross", "Pale cross", "Coat", 0, 1, 0.01f, 0.2f, Spider),
    ];

    /// <summary>Puts back everything a spider has no use for. Spiderlings are pale, big-eyed and short-legged, with a small abdomen.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        (r.BodyLength, r.FurHang, r.FurSway) = (1, 0, 0);
        r.LegFur = MathF.Max(r.LegFur, 0.8f * r.Shaggy);
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.30f);
        r.LegLength = MathF.Max(1.4f, r.LegLength * Lerp(0.78f)); r.LegThickness *= Lerp(1.15f);
        r.AbdomenLength *= Lerp(0.80f); r.AbdomenWidth *= Lerp(0.82f); r.AbdomenHeight *= Lerp(0.82f);
        r.EyeSize *= Lerp(1.35f); r.Jaws *= Lerp(0.8f); r.SpiderFangs *= Lerp(0.5f); r.FurLength *= Lerp(0.7f);
        r.CoatColor = Pale(r.CoatColor); r.BackColor = Pale(r.BackColor); r.LegColor = Pale(r.LegColor);

        float Lerp(float young) => 1 + (young - 1) * y;
        string Pale(string color) => Geo.MixHex(color, "#D8C6A4", 0.45f * y);
    }
}
