namespace BadWildlife.Core;

/// <summary>Which sliders do something for a dinosaur, how far they go, and its own ones.</summary>
internal static class DinoParameters
{
    private const BodyKind Dino = BodyKind.Dinosaur;

    /// <summary>Sliders it shares with other animals.</summary>
    public static readonly HashSet<string> Shared = [.. ("Individuality Youth Size BodyLength ChestDepth ChestWidth WaistDepth HipWidth Arch Posture LegThickness ThighSize WristHeight HockHeight HockBack HindSet KneeBend ElbowBend FootScale ClawScale FootSize Claws " +
        "NeckLength NeckAngle NeckThickness HeadScale HeadSize HeadAngle MuzzleLength MuzzleThickness MuzzleTaper Brow Cheeks HeadDome Nostrils EyeSize Pupil EyesForward TailLength TailThickness TailAngle TailCurl TailClub TailSpikes TailFin " +
        "SpikeSize SpikeCount SpikeRows SpikePlate Sail SpikeLean SpikeNeck SpikeTail Shaggy FurShare FurLength FurLift FurHang NeckFur BellyFur BodyFur NoseHorn HornLength HornThickness HornSplay HornTilt HornKnob HornCurl HornLift HornPairs HornSet HornTwist " +
        "StrideLength StepHeight BellyHeight BackStripe SockHeight FaceMask Patches PatchSize Stripes StripeSize StripeWild Spots SpotSize Net TailTip Mottle " +
        "ToeLength HeadFlat SnoutWidth EyesHigh Teeth TongueLength Dewlap Casque Frill Scutes ScuteRows Thorns Fringe TailFlat TailFat").Split(' ')];

    /// <summary>Limits that differ, because a dinosaur is measured by its hips.</summary>
    public static readonly Dictionary<string, (float Min, float Max)> Ranges = new()
    {
        ["Size"] = (0.1f, 8), ["BodyLength"] = (0.35f, 2.2f), ["ChestDepth"] = (0.15f, 0.8f), ["ChestWidth"] = (0.12f, 0.9f), ["WaistDepth"] = (0.15f, 0.8f), ["HipWidth"] = (0.12f, 0.9f), ["Posture"] = (-35, 50),
        ["NeckLength"] = (0.12f, 3.4f), ["NeckAngle"] = (-25, 80), ["NeckThickness"] = (0.025f, 0.3f), ["HeadAngle"] = (-20, 50), ["HeadSize"] = (0.03f, 0.3f), ["MuzzleLength"] = (0.02f, 0.7f), ["MuzzleThickness"] = (0.012f, 0.2f), ["MuzzleTaper"] = (0.35f, 1.3f), ["EyeSize"] = (0.006f, 0.08f),
        ["TailLength"] = (0.3f, 4.5f), ["TailThickness"] = (0.04f, 0.35f), ["TailAngle"] = (-40, 50), ["TailCurl"] = (-120, 180), ["HornTilt"] = (-90, 90), ["StripeSize"] = (0.05f, 0.8f), ["SpikeSize"] = (0, 0.9f), ["Sail"] = (0, 1.2f), ["SpikeCount"] = (3, 30),
        ["LegThickness"] = (0.02f, 0.18f), ["ThighSize"] = (0.06f, 0.36f), ["FootSize"] = (0.025f, 0.2f), ["Claws"] = (0, 0.12f), ["HockHeight"] = (0.06f, 0.5f), ["KneeBend"] = (0.08f, 0.7f), ["ElbowBend"] = (0.08f, 0.6f),
    };

    public static readonly AnimalParameter[] Own =
    [
        new("Barrel", "Belly", "Dinosaur", 0, 1, 0.01f, 0.1f, Dino),
        new("NeckBow", "Neck's S-bend", "Dinosaur", -60, 90, 1, 0.1f, Dino),
        new("ArmLength", "Arm length", "Dinosaur", 0.1f, 1.1f, 0.01f, 0.08f, Dino),
        new("ArmThickness", "Arm thickness", "Dinosaur", 0.012f, 0.1f, 0.001f, 0.1f, Dino),
        new("HandFingers", "Fingers", "Dinosaur", 1, 4, 1, 0, Dino),
        new("HandClaws", "Hand claws", "Dinosaur", 0, 0.5f, 0.005f, 0.1f, Dino),
        new("Sickle", "Sickle claw", "Dinosaur", 0, 0.25f, 0.005f, 0.1f, Dino),
        new("ThumbSpike", "Thumb spike", "Dinosaur", 0, 0.3f, 0.005f, 0.1f, Dino),
        new("FrontSplay", "Elbows out", "Dinosaur", 0, 1, 0.01f, 0.1f, Dino),
        new("FrontStrength", "Foreleg thickness", "Dinosaur", 0.4f, 1.4f, 0.01f, 0.05f, Dino),
        new("Shield", "Neck shield", "Dinosaur", 0, 0.9f, 0.01f, 0.08f, Dino),
        new("ShieldWidth", "Shield's width", "Dinosaur", 0.5f, 1.5f, 0.01f, 0.08f, Dino),
        new("ShieldSpikes", "Shield's spikes", "Dinosaur", 0, 0.7f, 0.01f, 0.1f, Dino),
        new("CrestTube", "Crest, backwards", "Dinosaur", 0, 0.9f, 0.01f, 0.1f, Dino),
        new("CrestPair", "Crests, paired", "Dinosaur", 0, 0.4f, 0.005f, 0.1f, Dino),
        new("HornBeak", "Horny beak", "Dinosaur", 0, 1, 0.01f, 0.1f, Dino),
        new("Plumes", "Long feathers", "Dinosaur", 0, 1.5f, 0.01f, 0.1f, Dino),
    ];

    /// <summary>Sliders for arms mean nothing on four legs, and the other way round.</summary>
    public static bool Fits(string key, AnimalRecipe r) => key switch
    {
        "ArmLength" or "ArmThickness" or "HandFingers" or "HandClaws" => r.Biped,
        "FrontSplay" or "FrontStrength" or "WristHeight" or "ElbowBend" => !r.Biped,
        "ThumbSpike" => !r.Biped && r.Foot != FootKind.Pad,
        "Sickle" => r.Foot != FootKind.Pad,
        _ => true,
    };

    /// <summary>Puts back everything a dinosaur has no use for, and makes a hatchling of a young one.</summary>
    public static void Settle(AnimalRecipe r)
    {
        var plain = new AnimalRecipe();
        foreach (var p in AnimalParameters.All) if (!p.Fits(r)) p.Set(r, p.Get(plain));
        r.FurSway = 0;
        float y = r.Youth;
        if (y <= 0) return;
        r.Size *= Lerp(0.24f);
        r.HeadSize *= Lerp(1.55f);
        r.EyeSize *= Lerp(1.9f);
        r.MuzzleLength *= Lerp(0.62f);
        r.MuzzleThickness *= Lerp(1.15f);
        r.NeckLength *= Lerp(0.82f);
        r.NeckThickness *= Lerp(1.15f);
        r.BodyLength *= Lerp(0.90f);
        r.TailLength *= Lerp(0.80f);
        r.LegThickness *= Lerp(1.12f);
        r.FootSize *= Lerp(1.15f);
        r.Teeth *= Lerp(0.6f); r.Claws *= Lerp(0.7f); r.HandClaws *= Lerp(0.6f); r.Sickle *= Lerp(0.6f); r.ThumbSpike *= Lerp(0.3f);
        r.Shield *= Lerp(0.55f); r.ShieldSpikes *= Lerp(0.15f); r.HornLength *= Lerp(0.18f); r.NoseHorn *= Lerp(0.2f);
        r.CrestTube *= Lerp(0.2f); r.CrestPair *= Lerp(0.25f); r.Casque *= Lerp(0.25f); r.HeadDome *= Lerp(0.5f);
        r.SpikeSize *= Lerp(0.4f); r.Sail *= Lerp(0.35f); r.TailClub *= Lerp(0.5f); r.TailSpikes *= Lerp(0.3f); r.Scutes *= Lerp(0.6f); r.Fringe *= Lerp(0.4f); r.Thorns *= Lerp(0.5f); r.Plumes *= Lerp(0.6f);

        float Lerp(float young) => 1 + (young - 1) * y;
    }
}
