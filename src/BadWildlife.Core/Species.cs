namespace BadWildlife.Core;

public static class Species
{
    public static IReadOnlyList<AnimalRecipe> All { get; } =
    [
        new()
        {
            Name = "Deer", Species = "Deer", Size = 1.2f, TriangleBudget = 1800,
            BodyLength = 0.72f, ChestDepth = 0.42f, ChestWidth = 0.27f, WaistDepth = 0.33f, HipHeight = 0.99f, HipWidth = 0.25f, Arch = -0.01f,
            LegThickness = 0.042f, ThighSize = 0.135f, WristHeight = 0.32f, HockHeight = 0.39f, HockBack = 0.05f, HindSet = -0.06f, KneeBend = 0.34f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.040f,
            NeckLength = 0.50f, NeckAngle = 56, NeckThickness = 0.09f, Ruff = 0.25f,
            HeadSize = 0.092f, HeadAngle = 32, MuzzleLength = 0.185f, MuzzleThickness = 0.056f, MuzzleTaper = 0.72f, Brow = 0.25f, Cheeks = 0.25f, EyeSize = 0.024f, EyesForward = 0.1f,
            EarLength = 0.19f, EarWidth = 0.062f, EarSplay = 68, EarTilt = 22, EarRoundness = 0.35f,
            TailLength = 0.18f, TailThickness = 0.036f, TailAngle = 70, AntlerSize = 0.56f, AntlerPoints = 5,
            SpineFlex = 0.45f,
            FurShare = 0.2f, FurLength = 0.11f, FurLift = 0.3f, NeckFur = 0.9f, TailFur = 0.6f, FurSway = 1,
            CoatColor = "#9A6238", BackColor = "#74452A", BellyColor = "#D9C3A0", LegColor = "#7A5335", MuzzleColor = "#C7A987", TailTipColor = "#E8DCC4",
            InnerEarColor = "#D8BDA2", HornColor = "#BFA680", FootColor = "#2B2420",
            BellyHeight = 0.22f, BackStripe = 0.35f, SockHeight = 0.34f, FaceMask = 0.25f, Bib = 0.3f, RumpPatch = 0.55f, TailTip = 0.4f,
        },
        new()
        {
            Name = "Fox", Species = "Fox", Size = 0.40f, TriangleBudget = 1500,
            BodyLength = 0.9f, ChestDepth = 0.43f, ChestWidth = 0.30f, WaistDepth = 0.34f, HipHeight = 0.99f, HipWidth = 0.27f, Arch = 0.02f,
            LegThickness = 0.050f, ThighSize = 0.13f, WristHeight = 0.22f, HockHeight = 0.29f, HockBack = 0.09f, HindSet = -0.08f, KneeBend = 0.42f, ElbowBend = 0.27f,
            Foot = FootKind.Paw, FootSize = 0.055f,
            NeckLength = 0.32f, NeckAngle = 38, NeckThickness = 0.125f, Ruff = 0.45f,
            HeadSize = 0.15f, HeadAngle = 24, MuzzleLength = 0.2f, MuzzleThickness = 0.066f, MuzzleTaper = 0.5f, Brow = 0.45f, Cheeks = 0.75f, EyeSize = 0.029f, EyesForward = 0.85f,
            EarLength = 0.26f, EarWidth = 0.105f, EarSplay = 20, EarTilt = 8, EarRoundness = 0.05f,
            TailLength = 0.98f, TailThickness = 0.125f, TailAngle = 38, TailBrush = 0.75f,
            SpineFlex = 0.9f, StepHeight = 1.0f,
            FurShare = 0.25f, FurLength = 0.12f, FurLift = 0.35f, NeckFur = 0.85f, BellyFur = 0.4f, TailFur = 0.9f, FurSway = 1,
            CoatColor = "#D26A22", BackColor = "#B04F18", BellyColor = "#F2E8DA", LegColor = "#2B211E", MuzzleColor = "#F5EDE0", TailTipColor = "#F7F1E6",
            InnerEarColor = "#E9D3BE", FootColor = "#1E1816",
            BellyHeight = 0.22f, BackStripe = 0.3f, SockHeight = 0.36f, FaceMask = 0.62f, Bib = 0.8f, TailTip = 0.28f,
        },
        new()
        {
            Name = "Wolf", Species = "Wolf", Size = 0.80f, TriangleBudget = 1700,
            BodyLength = 0.86f, ChestDepth = 0.45f, ChestWidth = 0.29f, WaistDepth = 0.32f, HipHeight = 0.97f, HipWidth = 0.25f, Hump = 0.03f,
            LegThickness = 0.048f, ThighSize = 0.135f, WristHeight = 0.25f, HockHeight = 0.30f, HockBack = 0.09f, HindSet = -0.08f, KneeBend = 0.42f, ElbowBend = 0.26f,
            Foot = FootKind.Paw, FootSize = 0.062f, Claws = 0.02f,
            NeckLength = 0.4f, NeckAngle = 36, NeckThickness = 0.125f, Ruff = 0.75f, Mane = 0.02f,
            HeadSize = 0.135f, HeadAngle = 22, MuzzleLength = 0.22f, MuzzleThickness = 0.072f, MuzzleTaper = 0.72f, Brow = 0.45f, Cheeks = 0.6f, EyeSize = 0.021f, EyesForward = 0.9f,
            EarLength = 0.17f, EarWidth = 0.08f, EarSplay = 22, EarTilt = 8, EarRoundness = 0.2f,
            TailLength = 0.60f, TailThickness = 0.08f, TailAngle = 66, TailBrush = 0.5f,
            SpineFlex = 0.8f,
            FurShare = 0.3f, FurLength = 0.14f, FurLift = 0.35f, NeckFur = 1, BackFur = 0.7f, BellyFur = 0.4f, TailFur = 0.8f, FurSway = 1,
            CoatColor = "#86817A", BackColor = "#2F2D2F", BellyColor = "#CFC8BC", LegColor = "#A79E91", MuzzleColor = "#D8D1C4", TailTipColor = "#2B292A",
            InnerEarColor = "#A3958A", EyeColor = "#B07A1E", FootColor = "#2A2726",
            BellyHeight = 0.28f, BackStripe = 0.9f, SockHeight = 0.4f, FaceMask = 0.5f, Bib = 0.35f, TailTip = 0.25f, Mottle = 0.3f,
        },
        new()
        {
            Name = "Bear", Species = "Bear", Size = 1.05f, TriangleBudget = 1700,
            BodyLength = 0.92f, ChestDepth = 0.60f, ChestWidth = 0.50f, WaistDepth = 0.58f, HipHeight = 0.97f, HipWidth = 0.50f, Hump = 0.09f, Arch = 0.02f,
            LegThickness = 0.105f, ThighSize = 0.21f, WristHeight = 0.13f, HockHeight = 0.13f, HockBack = 0.17f, HindSet = 0.06f, KneeBend = 0.30f, ElbowBend = 0.24f,
            Foot = FootKind.Paw, FootSize = 0.105f, Claws = 0.06f,
            NeckLength = 0.33f, NeckAngle = 12, NeckThickness = 0.215f, Ruff = 0.4f,
            HeadSize = 0.19f, HeadAngle = 26, MuzzleLength = 0.17f, MuzzleThickness = 0.105f, MuzzleTaper = 0.82f, Brow = 0.8f, Cheeks = 0.6f, EyeSize = 0.023f, EyesForward = 0.9f,
            EarLength = 0.125f, EarWidth = 0.072f, EarSplay = 38, EarTilt = 10, EarRoundness = 1,
            TailLength = 0.09f, TailThickness = 0.04f, TailAngle = 60,
            SpineFlex = 0.5f, StrideLength = 0.95f, StepHeight = 0.8f,
            FurShare = 0.35f, FurLength = 0.13f, FurLift = 0.3f, NeckFur = 1, BackFur = 1, BellyFur = 0.8f, BodyFur = 0.45f, FurSway = 1,
            CoatColor = "#6A4327", BackColor = "#54331E", BellyColor = "#4B2E1C", LegColor = "#3C2517", MuzzleColor = "#A98358", TailTipColor = "#54331E",
            InnerEarColor = "#8E6A4A", FootColor = "#2A1D14", HornColor = "#3A3028",
            BellyHeight = 0.2f, BackStripe = 0.3f, SockHeight = 0.42f, FaceMask = 0.3f, Bib = 0,
        },
        new()
        {
            Name = "Boar", Species = "Boar", Size = 0.85f, TriangleBudget = 1600,
            BodyLength = 0.8f, ChestDepth = 0.62f, ChestWidth = 0.40f, WaistDepth = 0.48f, HipHeight = 0.88f, HipWidth = 0.33f, Hump = 0.06f, Arch = 0.02f,
            LegThickness = 0.05f, ThighSize = 0.15f, WristHeight = 0.22f, HockHeight = 0.27f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.32f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.043f,
            NeckLength = 0.24f, NeckAngle = -4, NeckThickness = 0.215f, Mane = 0.06f,
            HeadSize = 0.185f, HeadAngle = 38, MuzzleLength = 0.3f, MuzzleThickness = 0.11f, MuzzleTaper = 0.68f, Brow = 0.05f, Cheeks = 0.35f, Snout = 0.9f, EyeSize = 0.019f, EyesForward = 0.35f,
            EarLength = 0.18f, EarWidth = 0.075f, EarSplay = 40, EarTilt = 12, EarRoundness = 0.25f,
            TailLength = 0.32f, TailThickness = 0.016f, TailAngle = 78, TailBrush = 0.5f, TuskSize = 0.10f,
            SpineFlex = 0.35f, StrideLength = 0.95f,
            FurShare = 0.28f, FurLength = 0.15f, FurLift = 0.3f, BackFur = 1, TailFur = 0.5f, BellyFur = 0.35f, FurSway = 1,
            CoatColor = "#5A4738", BackColor = "#2E2420", BellyColor = "#6E5A48", LegColor = "#2A211D", MuzzleColor = "#7A6450", TailTipColor = "#231B18",
            InnerEarColor = "#7D6353", NoseColor = "#8A6258", FootColor = "#1C1715", HornColor = "#E8DEC6",
            BellyHeight = 0.2f, BackStripe = 0.6f, SockHeight = 0.36f, FaceMask = 0.4f, Bib = 0, TailTip = 0.35f, Mottle = 0.35f,
        },
        new()
        {
            Name = "Rabbit", Species = "Rabbit", Size = 0.20f, TriangleBudget = 1200,
            BodyLength = 0.68f, ChestDepth = 0.8f, ChestWidth = 0.56f, WaistDepth = 1.0f, HipHeight = 1.16f, HipWidth = 0.7f, Arch = 0.08f,
            LegThickness = 0.062f, ThighSize = 0.33f, WristHeight = 0.13f, HockHeight = 0.12f, HockBack = 0.33f, HindSet = 0.04f, KneeBend = 0.7f, ElbowBend = 0.35f,
            Foot = FootKind.Paw, FootSize = 0.075f,
            NeckLength = 0.33f, NeckAngle = 50, NeckThickness = 0.2f, Ruff = 0.3f,
            HeadSize = 0.23f, HeadAngle = 28, MuzzleLength = 0.15f, MuzzleThickness = 0.115f, MuzzleTaper = 0.72f, Brow = 0.15f, Cheeks = 0.5f, EyeSize = 0.05f, EyesForward = 0.05f,
            EarLength = 0.72f, EarWidth = 0.11f, EarSplay = 10, EarTilt = 42, EarRoundness = 0.6f,
            TailLength = 0.17f, TailThickness = 0.13f, TailAngle = 10, TailBrush = 0.5f,
            Gait = GaitKind.Hop, SpineFlex = 1.0f,
            FurShare = 0.12f, FurLength = 0.1f, FurLift = 0.35f, TailFur = 1, FurSway = 1,
            CoatColor = "#9C7F60", BackColor = "#7A5F45", BellyColor = "#EFE6D8", LegColor = "#A98C6C", MuzzleColor = "#CDB698", TailTipColor = "#FAF6EE",
            InnerEarColor = "#E0AFA0", NoseColor = "#B8776E", FootColor = "#D8C6AC",
            BellyHeight = 0.25f, BackStripe = 0.35f, SockHeight = 0.12f, FaceMask = 0.3f, Bib = 0.5f, TailTip = 0.75f, Mottle = 0.3f,
        },
        new()
        {
            Name = "Horse", Species = "Horse", Size = 1.55f, TriangleBudget = 2200,
            BodyLength = 0.80f, ChestDepth = 0.45f, ChestWidth = 0.31f, WaistDepth = 0.41f, HipHeight = 1.0f, HipWidth = 0.35f, Hump = 0.02f, Arch = -0.015f,
            LegThickness = 0.044f, ThighSize = 0.18f, WristHeight = 0.30f, HockHeight = 0.36f, HockBack = 0.07f, HindSet = -0.07f, KneeBend = 0.32f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.052f,
            NeckLength = 0.57f, NeckAngle = 47, NeckThickness = 0.118f, Mane = 0.03f,
            HeadSize = 0.094f, HeadAngle = 48, MuzzleLength = 0.30f, MuzzleThickness = 0.070f, MuzzleTaper = 0.84f, Brow = 0, Cheeks = 0.9f, Nostrils = 1, EyeSize = 0.021f, EyesForward = 0.12f,
            EarLength = 0.125f, EarWidth = 0.034f, EarSplay = 16, EarTilt = 38, EarSet = 0.55f, EarRoundness = 0.1f,
            TailLength = 0.66f, TailThickness = 0.045f, TailAngle = 78, TailBrush = 0.6f,
            SpineFlex = 0.3f, StrideLength = 1.1f,
            FurShare = 0.28f, ManeLength = 0.42f, TailHair = 0.9f, FurSway = 1,
            CoatColor = "#7C4326", BackColor = "#5E301A", BellyColor = "#8C5836", LegColor = "#1F1715", MuzzleColor = "#3A241B", TailTipColor = "#1E1715",
            InnerEarColor = "#6B4734", NoseColor = "#0E0A09", HairColor = "#1E1715", FootColor = "#2B2522",
            BellyHeight = 0.12f, BackStripe = 0.3f, SockHeight = 0.40f, FaceMask = 0.28f, Blaze = 0.55f, Bib = 0, Mottle = 0.12f,
        },
        new()
        {
            Name = "Cow", Species = "Cow", Size = 1.42f, TriangleBudget = 2200,
            BodyLength = 0.92f, ChestDepth = 0.56f, ChestWidth = 0.42f, WaistDepth = 0.53f, HipHeight = 1.0f, HipWidth = 0.44f, Hump = 0, Arch = -0.01f, Udder = 0.85f,
            LegThickness = 0.048f, ThighSize = 0.17f, WristHeight = 0.27f, HockHeight = 0.34f, HockBack = 0.07f, HindSet = -0.05f, KneeBend = 0.28f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.054f,
            NeckLength = 0.46f, NeckAngle = 24, NeckThickness = 0.135f, Ruff = 0.35f,
            HeadSize = 0.115f, HeadAngle = 44, MuzzleLength = 0.195f, MuzzleThickness = 0.088f, MuzzleTaper = 1.0f, Brow = 0.1f, Cheeks = 0.35f, Nostrils = 1.1f, EyeSize = 0.023f, EyesForward = 0.1f,
            EarLength = 0.17f, EarWidth = 0.052f, EarSplay = 92, EarTilt = 25, EarSet = 0.3f, EarRoundness = 0.6f,
            HornLength = 0.25f, HornThickness = 0.025f, HornSplay = 72, HornTilt = 5, HornCurl = -45, HornLift = 60,
            TailLength = 0.70f, TailThickness = 0.020f, TailAngle = 88,
            SpineFlex = 0.2f, StrideLength = 0.92f, StepHeight = 0.85f,
            FurShare = 0.06f, FurLength = 0.13f, FurLift = 0.15f, TailFur = 1, TailFurStart = 0.75f, FurSway = 1,
            CoatColor = "#231E1C", BackColor = "#1C1817", BellyColor = "#EFE9DD", LegColor = "#EAE3D6", MuzzleColor = "#B98A7D", TailTipColor = "#EFE9DD",
            InnerEarColor = "#D9A596", NoseColor = "#4A2F2B", HornColor = "#DCCFB2", FootColor = "#2B2522",
            BellyHeight = 0.12f, BackStripe = 0, SockHeight = 0.42f, FaceMask = 0, MuzzleBand = 0.20f, Blaze = 0.6f, Bib = 0, TailTip = 0.35f, Mottle = 0.1f, Patches = 0.45f, PatchSize = 0.34f,
        },
        Sheep("Sheep", 0.70f, r => { }),
        Sheep("Ram", 0.78f, r =>
        {
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl) = (0.92f, 0.062f, 27, 30, 385);
            (r.NeckThickness, r.ChestWidth, r.HeadSize, r.EarTilt) = (0.15f, 0.40f, 0.135f, 20);
        }),
    ];

    private static AnimalRecipe Sheep(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 2000,
            BodyLength = 0.88f, ChestDepth = 0.48f, ChestWidth = 0.36f, WaistDepth = 0.46f, HipHeight = 1.0f, HipWidth = 0.36f,
            LegThickness = 0.042f, ThighSize = 0.14f, WristHeight = 0.26f, HockHeight = 0.33f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.30f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.048f,
            NeckLength = 0.42f, NeckAngle = 42, NeckThickness = 0.125f,
            HeadSize = 0.125f, HeadAngle = 38, MuzzleLength = 0.20f, MuzzleThickness = 0.074f, MuzzleTaper = 0.82f, Brow = 0.1f, Cheeks = 0.3f, Nostrils = 1, EyeSize = 0.026f, EyesForward = 0.15f,
            EarLength = 0.19f, EarWidth = 0.052f, EarSplay = 98, EarTilt = 30, EarSet = 0.2f, EarRoundness = 0.5f,
            TailLength = 0.20f, TailThickness = 0.055f, TailAngle = 82, TailBrush = 0.5f,
            SpineFlex = 0.4f, StrideLength = 0.95f,
            FurShare = 0, Wool = 0.085f, WoolLumps = 0.13f,
            CoatColor = "#2B2523", BackColor = "#2B2523", BellyColor = "#2B2523", LegColor = "#2B2523", MuzzleColor = "#1F1A19",
            InnerEarColor = "#6B4F48", NoseColor = "#0E0B0A", EyeColor = "#2E1D0E", HornColor = "#B9A17A", FootColor = "#171312",
            BellyHeight = 0, BackStripe = 0, SockHeight = 0, FaceMask = 0, Bib = 0, Mottle = 0.12f,
        };
        change(r);
        return r;
    }

    public static AnimalRecipe Get(string name) =>
        All.FirstOrDefault(s => s.Species.Equals(name, StringComparison.OrdinalIgnoreCase))?.Clone()
        ?? throw new ArgumentException($"Unknown species '{name}'. Known: {string.Join(", ", All.Select(s => s.Species))}");
}
