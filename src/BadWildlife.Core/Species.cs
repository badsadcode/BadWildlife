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
            Name = "Bear", Species = "Bear", Attack = AttackKind.Swipe, Size = 1.05f, TriangleBudget = 1700,
            BodyLength = 0.92f, ChestDepth = 0.60f, ChestWidth = 0.50f, WaistDepth = 0.58f, HipHeight = 0.97f, HipWidth = 0.50f, Hump = 0.09f, Arch = 0.02f,
            LegThickness = 0.105f, ThighSize = 0.21f, WristHeight = 0.13f, HockHeight = 0.13f, HockBack = 0.17f, HindSet = 0.06f, KneeBend = 0.30f, ElbowBend = 0.24f,
            Foot = FootKind.Paw, FootSize = 0.105f, Claws = 0.06f, Toes = 5,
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
            Name = "Boar", Species = "Boar", Attack = AttackKind.Butt, Size = 0.85f, TriangleBudget = 1600,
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
            Name = "Rabbit", Species = "Rabbit", Attack = AttackKind.Swipe, Size = 0.20f, TriangleBudget = 1200,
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
            Name = "Polar bear", Species = "Polar bear", Attack = AttackKind.Swipe, Size = 1.35f, TriangleBudget = 1700,
            BodyLength = 0.92f, ChestDepth = 0.60f, ChestWidth = 0.50f, WaistDepth = 0.58f, HipHeight = 0.97f, HipWidth = 0.50f, Hump = 0.02f, Arch = 0.02f,
            LegThickness = 0.105f, ThighSize = 0.21f, WristHeight = 0.13f, HockHeight = 0.13f, HockBack = 0.17f, HindSet = 0.06f, KneeBend = 0.30f, ElbowBend = 0.24f,
            Foot = FootKind.Paw, FootSize = 0.105f, Claws = 0.06f, Toes = 5,
            NeckLength = 0.46f, NeckAngle = 14, NeckThickness = 0.185f, Ruff = 0.4f,
            HeadSize = 0.155f, HeadAngle = 26, MuzzleLength = 0.18f, MuzzleThickness = 0.105f, MuzzleTaper = 0.82f, Brow = 0.8f, Cheeks = 0.6f, EyeSize = 0.023f, EyesForward = 0.9f,
            EarLength = 0.085f, EarWidth = 0.055f, EarSplay = 38, EarTilt = 10, EarRoundness = 1,
            TailLength = 0.09f, TailThickness = 0.04f, TailAngle = 60,
            SpineFlex = 0.5f, StrideLength = 0.95f, StepHeight = 0.8f,
            FurShare = 0.35f, FurLength = 0.10f, FurLift = 0.3f, NeckFur = 1, BackFur = 1, BellyFur = 0.8f, BodyFur = 0.45f, FurSway = 1,
            CoatColor = "#D9D0BA", BackColor = "#DED7C5", BellyColor = "#C9BD9F", LegColor = "#D2C7AD", MuzzleColor = "#DDD6C5", TailTipColor = "#EAE3D2",
            InnerEarColor = "#B9A892", FootColor = "#D8CEB8", HornColor = "#2A2624", NoseColor = "#1A1615",
            BellyHeight = 0.2f, BackStripe = 0.3f, SockHeight = 0.42f, FaceMask = 0.3f, Bib = 0,
        },
        new()
        {
            Name = "Reindeer", Species = "Reindeer", Size = 1.10f, TriangleBudget = 2000,
            BodyLength = 0.80f, ChestDepth = 0.48f, ChestWidth = 0.33f, WaistDepth = 0.42f, HipHeight = 0.98f, HipWidth = 0.30f, Hump = 0.02f,
            LegThickness = 0.048f, ThighSize = 0.145f, WristHeight = 0.28f, HockHeight = 0.35f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.34f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.054f,
            NeckLength = 0.44f, NeckAngle = 24, NeckThickness = 0.122f, Ruff = 0.6f,
            HeadSize = 0.100f, HeadAngle = 34, MuzzleLength = 0.20f, MuzzleThickness = 0.072f, MuzzleTaper = 0.86f, Brow = 0.2f, Cheeks = 0.3f, Nostrils = 1, EyeSize = 0.021f, EyesForward = 0.1f,
            EarLength = 0.13f, EarWidth = 0.046f, EarSplay = 74, EarTilt = 20, EarRoundness = 0.5f,
            TailLength = 0.15f, TailThickness = 0.04f, TailAngle = 70, AntlerSize = 0.88f, AntlerPoints = 7,
            SpineFlex = 0.4f,
            FurShare = 0.24f, FurLength = 0.14f, FurLift = 0.3f, NeckFur = 1, BellyFur = 0.4f, TailFur = 0.6f, FurSway = 1,
            CoatColor = "#7A6350", BackColor = "#584535", BellyColor = "#CFC2AE", LegColor = "#5A4638", MuzzleColor = "#8F7C69", TailTipColor = "#EEE7DA", HairColor = "#E6DDCE",
            InnerEarColor = "#C4B09C", HornColor = "#A48A68", FootColor = "#24201D", NoseColor = "#2A2320",
            BellyHeight = 0.24f, BackStripe = 0.3f, SockHeight = 0.34f, FaceMask = 0.1f, Bib = 0.3f, RumpPatch = 0.6f, TailTip = 0.5f, Collar = 0.95f,
        },
        new()
        {
            Name = "Moose", Species = "Moose", Size = 1.95f, TriangleBudget = 2300,
            BodyLength = 0.70f, ChestDepth = 0.44f, ChestWidth = 0.31f, WaistDepth = 0.38f, HipHeight = 0.90f, HipWidth = 0.28f, Hump = 0.09f,
            LegThickness = 0.044f, ThighSize = 0.14f, WristHeight = 0.33f, HockHeight = 0.38f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.30f, ElbowBend = 0.22f,
            Foot = FootKind.Hoof, FootSize = 0.046f,
            NeckLength = 0.34f, NeckAngle = 22, NeckThickness = 0.130f, Ruff = 0.35f, Beard = 0.17f,
            HeadSize = 0.095f, HeadAngle = 38, MuzzleLength = 0.27f, MuzzleThickness = 0.080f, MuzzleTaper = 1.0f, Brow = 0, Cheeks = 0.2f, Nostrils = 1.2f, EyeSize = 0.017f, EyesForward = 0.1f,
            EarLength = 0.15f, EarWidth = 0.050f, EarSplay = 48, EarTilt = 34, EarSet = 0.4f, EarRoundness = 0.4f,
            TailLength = 0.09f, TailThickness = 0.03f, TailAngle = 75, AntlerSize = 0.72f, AntlerPoints = 7, AntlerPalm = 0.8f,
            SpineFlex = 0.3f,
            FurShare = 0.2f, FurLength = 0.11f, FurLift = 0.3f, NeckFur = 0.8f, BackFur = 0.7f, BellyFur = 0.3f, FurSway = 1,
            CoatColor = "#4A3527", BackColor = "#36261C", BellyColor = "#3B2B21", LegColor = "#A39482", MuzzleColor = "#6A5444", TailTipColor = "#36261C", HairColor = "#33241B",
            InnerEarColor = "#A08B78", HornColor = "#B29468", FootColor = "#1E1916", NoseColor = "#1C1613",
            BellyHeight = 0.15f, BackStripe = 0.3f, SockHeight = 0.50f, FaceMask = 0, MuzzleBand = 0.2f, Bib = 0,
        },
        new()
        {
            Name = "Bison", Species = "Bison", Size = 1.75f, TriangleBudget = 2300,
            BodyLength = 0.80f, ChestDepth = 0.66f, ChestWidth = 0.42f, WaistDepth = 0.44f, HipHeight = 0.80f, HipWidth = 0.32f, Hump = 0.10f,
            LegThickness = 0.046f, ThighSize = 0.15f, WristHeight = 0.22f, HockHeight = 0.28f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.28f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.046f,
            NeckLength = 0.38f, NeckAngle = -8, NeckThickness = 0.185f, Ruff = 0.55f,
            HeadSize = 0.145f, HeadAngle = 48, MuzzleLength = 0.22f, MuzzleThickness = 0.090f, MuzzleTaper = 0.85f, Brow = 0.2f, Cheeks = 0.4f, Nostrils = 1.1f, EyeSize = 0.017f, EyesForward = 0.15f,
            EarLength = 0.10f, EarWidth = 0.045f, EarSplay = 92, EarTilt = 10, EarSet = 0.6f, EarRoundness = 0.5f,
            HornLength = 0.20f, HornThickness = 0.032f, HornSplay = 72, HornLift = 95, HornTilt = 5,
            TailLength = 0.36f, TailThickness = 0.018f, TailAngle = 82,
            SpineFlex = 0.3f, StrideLength = 0.95f,
            FurShare = 0.32f, FurLength = 0.13f, FurLift = 0.3f, NeckFur = 1, BackFur = 0.6f, TailFur = 0.8f, TailFurStart = 0.7f, FurSway = 1,
            CoatColor = "#4E3423", BackColor = "#80593A", BellyColor = "#3E2A1D", LegColor = "#2C1E16", MuzzleColor = "#2A1C15", TailTipColor = "#241812", HairColor = "#2F1F16",
            InnerEarColor = "#5A4030", HornColor = "#7A6C5C", FootColor = "#1A1412", NoseColor = "#15100E",
            BellyHeight = 0.2f, BackStripe = 1, SockHeight = 0.40f, FaceMask = 1, MuzzleBand = 1, Bib = 0, TailTip = 0.35f, Collar = 0.95f,
        },
        new()
        {
            Name = "Ibex", Species = "Ibex", Size = 0.90f, TriangleBudget = 1900,
            BodyLength = 0.82f, ChestDepth = 0.49f, ChestWidth = 0.34f, WaistDepth = 0.45f, HipHeight = 1.0f, HipWidth = 0.31f,
            LegThickness = 0.050f, ThighSize = 0.15f, WristHeight = 0.26f, HockHeight = 0.32f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.34f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.050f,
            NeckLength = 0.38f, NeckAngle = 48, NeckThickness = 0.125f, Ruff = 0.2f, Beard = 0.09f,
            HeadSize = 0.105f, HeadAngle = 38, MuzzleLength = 0.16f, MuzzleThickness = 0.062f, MuzzleTaper = 0.80f, Brow = 0.1f, Cheeks = 0.3f, Nostrils = 0.9f, EyeSize = 0.021f, Pupil = -0.7f, EyesForward = 0.1f,
            EarLength = 0.13f, EarWidth = 0.042f, EarSplay = 78, EarTilt = 20, EarRoundness = 0.4f,
            HornLength = 1.0f, HornThickness = 0.056f, HornSplay = 14, HornTilt = 5, HornCurl = 165,
            TailLength = 0.13f, TailThickness = 0.032f, TailAngle = 30,
            SpineFlex = 0.5f,
            FurShare = 0.12f, FurLength = 0.09f, FurLift = 0.3f, NeckFur = 0.6f, BackFur = 0.5f, TailFur = 0.6f, FurSway = 1,
            CoatColor = "#8C7460", BackColor = "#5C4838", BellyColor = "#D8CAB6", LegColor = "#4A3A30", MuzzleColor = "#A38C76", TailTipColor = "#3A2C24", HairColor = "#4A392D",
            InnerEarColor = "#C9B29C", EyeColor = "#C09030", HornColor = "#7A6A58", FootColor = "#26201C",
            BellyHeight = 0.22f, BackStripe = 0.6f, SockHeight = 0.42f, FaceMask = 0.15f, Bib = 0, TailTip = 0.5f,
        },
        BigCat("Lynx", 0.62f, r =>
        {
            (r.HipHeight, r.LegThickness, r.FootSize, r.ThighSize, r.BodyLength) = (1.08f, 0.060f, 0.085f, 0.17f, 0.82f);
            (r.HeadSize, r.MuzzleLength, r.Cheeks, r.Ruff, r.EarLength, r.EarWidth, r.EarTuft, r.EarRoundness) = (0.160f, 0.065f, 1, 0.45f, 0.17f, 0.085f, 1, 0.05f);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailCurl, r.TailTip, r.TailFur) = (0.17f, 0.050f, 45, 0, 0.5f, 0);
            (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur) = (0.22f, 0.12f, 1, 0.4f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#A98A66", "#7F6247", "#EFE6D6", "#B99C78", "#EFE6D6", "#1E1815");
            (r.EyeColor, r.NoseColor, r.SockHeight, r.Bib, r.Mottle) = ("#B09A3A", "#6A4038", 0.25f, 0.7f, 0.4f);
            (r.TriangleBudget, r.Spots, r.SpotSize, r.StripeColor) = (2200, 0.50f, 0.13f, "#5E4630");
        }),
        BigCat("Lion", 1.10f, r =>
        {
            (r.Ruff, r.FurShare, r.FurLength, r.FurLift, r.NeckFur, r.LionMane) = (0.3f, 0.36f, 0.24f, 0.4f, 0, 0.26f);
            (r.ManeColor, r.ManeMiddleColor, r.HairColor) = ("#BC8040", "#7E4526", "#38221A");
            (r.MuzzleThickness, r.Brow, r.FootSize, r.Shoulders, r.LegThickness) = (0.103f, 0.42f, 0.092f, 0.35f, 0.068f);
            (r.EarLength, r.EarWidth, r.EarSplay) = (0.105f, 0.070f, 40);
            (r.TailFur, r.TailFurStart, r.TailTip) = (0.9f, 0.82f, 0.14f);
            r.TriangleBudget = 2600;
        }),
        BigCat("Lioness", 1.0f, r => (r.ChestWidth, r.NeckThickness, r.HeadSize, r.TailFur, r.TailFurStart, r.FurShare, r.TailTip) = (0.29f, 0.135f, 0.158f, 0.9f, 0.82f, 0.08f, 0.14f)),
        BigCat("Tiger", 1.0f, r =>
        {
            (r.TriangleBudget, r.Stripes, r.StripeSize, r.StripeWild) = (2400, 0.30f, 0.135f, 0.40f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#CE7327", "#B75E1B", "#F5EDE0", "#D5813A", "#F5EDE0", "#1C1614");
            (r.EyeColor, r.Bib, r.BellyHeight, r.FurShare, r.Ruff, r.TailTip) = ("#C8A030", 0.6f, 0.28f, 0, 0.3f, 0.1f);
        }),
        new()
        {
            Name = "Rhino", Species = "Rhino", Size = 1.65f, TriangleBudget = 1900,
            BodyLength = 1.05f, ChestDepth = 0.68f, ChestWidth = 0.52f, WaistDepth = 0.68f, HipHeight = 1.0f, HipWidth = 0.52f, Hump = 0.05f, Arch = -0.02f,
            LegThickness = 0.092f, ThighSize = 0.20f, WristHeight = 0.19f, HockHeight = 0.23f, HockBack = 0.05f, HindSet = -0.03f, KneeBend = 0.28f, ElbowBend = 0.30f,
            Foot = FootKind.Hoof, FootSize = 0.095f,
            NeckLength = 0.36f, NeckAngle = -8, NeckThickness = 0.215f,
            HeadSize = 0.140f, HeadAngle = 34, MuzzleLength = 0.31f, MuzzleThickness = 0.108f, MuzzleTaper = 0.95f, Brow = 0.2f, Cheeks = 0.3f, Nostrils = 0.8f, EyeSize = 0.014f, EyesForward = 0.1f,
            EarLength = 0.13f, EarWidth = 0.052f, EarSplay = 32, EarTilt = 12, EarSet = 0.6f, EarRoundness = 0.8f,
            NoseHorn = 0.36f,
            TailLength = 0.38f, TailThickness = 0.022f, TailAngle = 85, TailBrush = 0.2f,
            SpineFlex = 0.15f, StrideLength = 0.85f, StepHeight = 0.7f,
            FurShare = 0,
            CoatColor = "#827C75", BackColor = "#8E8880", BellyColor = "#6E6862", LegColor = "#6A645E", MuzzleColor = "#746E67", TailTipColor = "#2A2624",
            InnerEarColor = "#8D7B70", HornColor = "#6B5F50", FootColor = "#4A443F", NoseColor = "#3A3431",
            BellyHeight = 0.15f, BackStripe = 0.2f, SockHeight = 0.2f, FaceMask = 0, Bib = 0, TailTip = 0.2f, Mottle = 0.4f,
        },
        new()
        {
            Name = "Zebra", Species = "Zebra", Size = 1.30f, TriangleBudget = 2400,
            BodyLength = 0.80f, ChestDepth = 0.47f, ChestWidth = 0.33f, WaistDepth = 0.45f, HipHeight = 1.0f, HipWidth = 0.36f, Arch = -0.01f,
            LegThickness = 0.044f, ThighSize = 0.175f, WristHeight = 0.29f, HockHeight = 0.35f, HockBack = 0.07f, HindSet = -0.07f, KneeBend = 0.32f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.050f,
            NeckLength = 0.50f, NeckAngle = 45, NeckThickness = 0.122f,
            HeadSize = 0.100f, HeadAngle = 46, MuzzleLength = 0.28f, MuzzleThickness = 0.072f, MuzzleTaper = 0.84f, Cheeks = 0.8f, Nostrils = 1, Brow = 0, EyeSize = 0.022f, EyesForward = 0.12f,
            EarLength = 0.16f, EarWidth = 0.045f, EarSplay = 18, EarTilt = 32, EarSet = 0.5f, EarRoundness = 0.6f,
            TailLength = 0.52f, TailThickness = 0.022f, TailAngle = 84,
            SpineFlex = 0.3f,
            FurShare = 0.10f, FurLength = 0.11f, FurLift = 0.8f, NeckCrest = 1, TailFur = 0.9f, TailFurStart = 0.55f, FurSway = 1,
            CoatColor = "#E9E4DA", BackColor = "#E9E4DA", BellyColor = "#F0ECE4", LegColor = "#E9E4DA", MuzzleColor = "#2A2422", TailTipColor = "#1E1917", StripeColor = "#1C1816",
            InnerEarColor = "#C9BBAE", NoseColor = "#0E0B0A", HairColor = "#231D1A", FootColor = "#2B2522",
            BellyHeight = 0.12f, BackStripe = 0, SockHeight = 0, FaceMask = 0, MuzzleBand = 0.25f, Bib = 0, TailTip = 0.42f, Mottle = 0.08f, Stripes = 0.5f, StripeSize = 0.14f, StripeWild = 0.1f,
        },
        new()
        {
            Name = "Giraffe", Species = "Giraffe", Attack = AttackKind.Kick, Size = 2.90f, TriangleBudget = 2600,
            BodyLength = 0.52f, ChestDepth = 0.36f, ChestWidth = 0.23f, WaistDepth = 0.28f, HipHeight = 0.86f, HipWidth = 0.21f, Hump = 0.02f,
            LegThickness = 0.031f, ThighSize = 0.105f, WristHeight = 0.33f, HockHeight = 0.36f, HockBack = 0.05f, HindSet = -0.03f, KneeBend = 0.22f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.040f,
            NeckLength = 1.12f, NeckAngle = 66, NeckThickness = 0.064f,
            HeadSize = 0.058f, HeadAngle = 34, MuzzleLength = 0.135f, MuzzleThickness = 0.036f, MuzzleTaper = 0.85f, Brow = 0.2f, Cheeks = 0.4f, Nostrils = 1, EyeSize = 0.014f, EyesForward = 0.12f,
            EarLength = 0.085f, EarWidth = 0.025f, EarSplay = 78, EarTilt = 25, EarSet = 0.4f, EarRoundness = 0.4f,
            HornLength = 0.070f, HornThickness = 0.0135f, HornSplay = 14, HornTilt = 12, HornKnob = 1,
            TailLength = 0.42f, TailThickness = 0.012f, TailAngle = 86,
            SpineFlex = 0.2f,
            FurShare = 0.08f, FurLength = 0.036f, FurLift = 0.8f, NeckCrest = 1, TailFur = 0.9f, TailFurStart = 0.65f, FurSway = 1,
            CoatColor = "#A0642F", BackColor = "#8A5226", BellyColor = "#E8D5AE", LegColor = "#E6D3AC", MuzzleColor = "#CDAF82", TailTipColor = "#241A14", PatchColor = "#E8D3A6",
            InnerEarColor = "#D9BC98", NoseColor = "#3A2A1F", HairColor = "#7A4522", HornColor = "#A87F50", FootColor = "#3A2E26",
            BellyHeight = 0.1f, BackStripe = 0, SockHeight = 0.36f, FaceMask = 0.45f, EyeRing = 0.25f, Bib = 0, TailTip = 0.35f, Mottle = 0.1f, Net = 0.30f, PatchSize = 0.20f,
        },
        new()
        {
            Name = "Horse", Species = "Horse", Variety = Varieties.BySeed, Size = 1.55f, TriangleBudget = 2200,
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
        Cattle("Cow", 1.42f, r => r.Variety = Varieties.BySeed),
        Cattle("Bull", 1.50f, r =>
        {
            (r.Udder, r.Hump, r.NeckThickness, r.Ruff) = (0, 0.07f, 0.18f, 0.6f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HeadSize, r.LegThickness) = (0.60f, 0.50f, 0.50f, 0.13f, 0.054f);
            (r.HornLength, r.HornThickness, r.HornCurl, r.HornLift) = (0.32f, 0.036f, -18, 75);
            (r.Patches, r.Blaze, r.MuzzleBand, r.BellyHeight, r.SockHeight, r.BackStripe) = (0, 0, 0.16f, 0.15f, 0.3f, 0.3f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#5A3222", "#40241A", "#6A4230", "#3C231A", "#A08070", "#2E1A14");
        }),
        Cattle("Buffalo", 1.35f, r =>
        {
            (r.Udder, r.Hump, r.NeckAngle, r.NeckThickness) = (0, 0.03f, 14, 0.15f);
            (r.ChestDepth, r.ChestWidth, r.HeadAngle, r.MuzzleLength, r.LegThickness) = (0.60f, 0.48f, 32, 0.22f, 0.054f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl, r.HornLift) = (0.75f, 0.045f, 88, 45, 70, 75);
            (r.Patches, r.Blaze, r.MuzzleBand, r.BellyHeight, r.SockHeight, r.Mottle) = (0, 0, 0, 0.15f, 0.25f, 0.25f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.TailTipColor) = ("#3B3836", "#2A2827", "#4B4542", "#5C5550", "#1E1C1B");
            (r.InnerEarColor, r.NoseColor, r.HornColor) = ("#6E5D55", "#141211", "#5A524A");
        }),
        Sheep("Sheep", 0.70f, r => { }),
        Sheep("Ram", 0.78f, r =>
        {
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl) = (0.92f, 0.062f, 27, 30, 385);
            (r.NeckThickness, r.ChestWidth, r.HeadSize, r.EarTilt) = (0.15f, 0.40f, 0.135f, 20);
        }),
        Sheep("Goat", 0.72f, r =>
        {
            (r.Wool, r.TriangleBudget, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0, 1900, 0.86f, 0.47f, 0.31f, 0.45f, 0.31f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.HeadAngle, r.MuzzleLength) = (0.48f, 50, 0.105f, 0.112f, 42, 0.21f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl) = (0.46f, 0.028f, 16, 42, 95);
            (r.Beard, r.EarSplay, r.EarTilt, r.EarLength, r.Udder) = (0.15f, 86, 25, 0.20f, 0.35f);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailFur) = (0.17f, 0.035f, -25, 0.8f);
            (r.FurShare, r.FurLength, r.FurLift, r.FurSway, r.BellyFur, r.BackFur, r.NeckFur) = (0.16f, 0.11f, 0.2f, 1, 0.9f, 0.6f, 0.3f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#A67C52", "#3A2A20", "#E6D8C0", "#33261E", "#E6D8C0", "#3A2A20");
            (r.InnerEarColor, r.HairColor, r.HornColor, r.EyeColor, r.BlazeColor) = ("#C99F8A", "#3E2C21", "#8A7A66", "#A87B2C", "#3A2A20");
            r.Pupil = -1;
            (r.BellyHeight, r.BackStripe, r.SockHeight, r.MuzzleBand, r.Blaze) = (0.2f, 0.45f, 0.36f, 0.25f, 0.5f);
        }),
        new()
        {
            Name = "Pig", Species = "Pig", Attack = AttackKind.Bite, Size = 0.80f, TriangleBudget = 1500,
            BodyLength = 1.02f, ChestDepth = 0.62f, ChestWidth = 0.50f, WaistDepth = 0.63f, HipHeight = 1.0f, HipWidth = 0.50f, Arch = 0.04f,
            LegThickness = 0.056f, ThighSize = 0.18f, WristHeight = 0.18f, HockHeight = 0.24f, HockBack = 0.06f, HindSet = -0.04f, KneeBend = 0.28f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.046f,
            NeckLength = 0.27f, NeckAngle = 4, NeckThickness = 0.22f,
            HeadSize = 0.195f, HeadAngle = 34, MuzzleLength = 0.22f, MuzzleThickness = 0.115f, MuzzleTaper = 0.78f, Brow = 0.4f, Cheeks = 0.8f, Snout = 0.9f, EyeSize = 0.021f, EyesForward = 0.4f,
            EarLength = 0.23f, EarWidth = 0.10f, EarSplay = 48, EarTilt = -25, EarRoundness = 0.2f,
            TailLength = 0.42f, TailThickness = 0.020f, TailAngle = 10, TailCurl = 560,
            SpineFlex = 0.25f, StrideLength = 0.85f, StepHeight = 0.85f,
            FurShare = 0,
            CoatColor = "#D9AC9C", BackColor = "#CB9B8B", BellyColor = "#E2BFB0", LegColor = "#CFA08F", MuzzleColor = "#D3A090", TailTipColor = "#D9AC9C",
            InnerEarColor = "#C97F70", NoseColor = "#C08074", EyeColor = "#20140F", FootColor = "#5B4038",
            BellyHeight = 0.2f, BackStripe = 0.2f, SockHeight = 0.2f, FaceMask = 0.3f, Bib = 0, Mottle = 0.2f,
        },
        new()
        {
            Name = "Donkey", Species = "Donkey", Size = 1.15f, TriangleBudget = 2000,
            BodyLength = 0.80f, ChestDepth = 0.45f, ChestWidth = 0.31f, WaistDepth = 0.45f, HipHeight = 1.01f, HipWidth = 0.33f, Arch = -0.01f,
            LegThickness = 0.042f, ThighSize = 0.155f, WristHeight = 0.28f, HockHeight = 0.35f, HockBack = 0.07f, HindSet = -0.06f, KneeBend = 0.30f, ElbowBend = 0.22f,
            Foot = FootKind.Hoof, FootSize = 0.046f,
            NeckLength = 0.50f, NeckAngle = 38, NeckThickness = 0.108f,
            HeadSize = 0.115f, HeadAngle = 46, MuzzleLength = 0.29f, MuzzleThickness = 0.082f, MuzzleTaper = 0.86f, Brow = 0, Cheeks = 0.8f, Nostrils = 1, EyeSize = 0.025f, EyesForward = 0.12f,
            EarLength = 0.36f, EarWidth = 0.055f, EarSplay = 24, EarTilt = 30, EarSet = 0.45f, EarRoundness = 0.35f,
            TailLength = 0.58f, TailThickness = 0.022f, TailAngle = 84,
            SpineFlex = 0.25f, StrideLength = 0.95f,
            FurShare = 0.12f, FurLength = 0.11f, FurLift = 0.75f, NeckCrest = 1, TailFur = 0.9f, TailFurStart = 0.6f, FurSway = 1,
            CoatColor = "#857A70", BackColor = "#33291F", BellyColor = "#DDD3C4", LegColor = "#A2978B", MuzzleColor = "#D2C8BA", TailTipColor = "#2B221C",
            InnerEarColor = "#CDBBAA", NoseColor = "#241C19", HairColor = "#2F261F", FootColor = "#2B2522",
            BellyHeight = 0.3f, BackStripe = 0, SockHeight = 0.3f, FaceMask = 0, MuzzleBand = 0.32f, EyeRing = 0.12f, Cross = 0.6f, Bib = 0.15f, TailTip = 0.4f, Mottle = 0.12f,
        },
        new()
        {
            Name = "Camel", Species = "Camel", Size = 1.85f, TriangleBudget = 2300,
            BodyLength = 0.74f, ChestDepth = 0.42f, ChestWidth = 0.28f, WaistDepth = 0.33f, HipHeight = 0.97f, HipWidth = 0.26f, CamelHump = 0.20f, Arch = 0.02f,
            LegThickness = 0.040f, ThighSize = 0.12f, WristHeight = 0.29f, HockHeight = 0.36f, HockBack = 0.05f, HindSet = -0.05f, KneeBend = 0.24f, ElbowBend = 0.2f,
            Foot = FootKind.Paw, FootSize = 0.062f, Toes = 2,
            NeckLength = 0.72f, NeckAngle = 40, NeckThickness = 0.076f, NeckDip = 0.15f,
            HeadSize = 0.082f, HeadAngle = 14, MuzzleLength = 0.165f, MuzzleThickness = 0.052f, MuzzleTaper = 0.95f, Brow = 0.3f, Cheeks = 0.4f, Nostrils = 1, EyeSize = 0.020f, EyesForward = 0.15f,
            EarLength = 0.07f, EarWidth = 0.026f, EarSplay = 40, EarTilt = 40, EarSet = 0.6f, EarRoundness = 0.8f,
            TailLength = 0.34f, TailThickness = 0.020f, TailAngle = 84,
            SpineFlex = 0.2f, StrideLength = 1.05f,
            FurShare = 0.14f, FurLength = 0.09f, FurLift = 0.25f, NeckFur = 0.6f, TailFur = 0.8f, TailFurStart = 0.55f, FurSway = 1,
            CoatColor = "#BC9060", BackColor = "#9C7044", BellyColor = "#D2B188", LegColor = "#C6A173", MuzzleColor = "#CFAE85", TailTipColor = "#6B4A2E",
            InnerEarColor = "#CBA583", NoseColor = "#4A3527", FootColor = "#8A6A48",
            BellyHeight = 0.2f, BackStripe = 0.4f, SockHeight = 0.3f, FaceMask = 0.3f, Bib = 0, TailTip = 0.4f, Mottle = 0.2f,
        },
        Llama("Llama", 1.10f, r => { }),
        Llama("Alpaca", 0.88f, r =>
        {
            (r.Wool, r.WoolLumps, r.WoolCap, r.NeckLength, r.NeckThickness) = (0.10f, 0.12f, 1, 0.62f, 0.085f);
            (r.MuzzleLength, r.EarLength, r.EarWidth, r.HeadSize) = (0.115f, 0.13f, 0.034f, 0.108f);
            (r.WoolColor, r.CoatColor, r.BackColor, r.LegColor, r.BellyColor, r.MuzzleColor) = ("#E9DDC8", "#E0D0B6", "#E0D0B6", "#D9C8AC", "#E0D0B6", "#D2BFA2");
        }),
        new()
        {
            Name = "Dog", Species = "Dog", Variety = Varieties.BySeed, Size = 0.55f, TriangleBudget = 1500,
            BodyLength = 0.88f, ChestDepth = 0.45f, ChestWidth = 0.29f, WaistDepth = 0.33f, HipHeight = 0.98f, HipWidth = 0.26f,
            LegThickness = 0.050f, ThighSize = 0.14f, WristHeight = 0.23f, HockHeight = 0.29f, HockBack = 0.08f, HindSet = -0.09f, KneeBend = 0.40f, ElbowBend = 0.26f,
            Foot = FootKind.Paw, FootSize = 0.064f, Claws = 0.02f,
            NeckLength = 0.40f, NeckAngle = 50, NeckThickness = 0.115f,
            HeadSize = 0.145f, HeadAngle = 18, MuzzleLength = 0.18f, MuzzleThickness = 0.078f, MuzzleTaper = 0.82f, Brow = 0.7f, Cheeks = 0.45f, EyeSize = 0.027f, EyesForward = 0.85f,
            EarLength = 0.21f, EarWidth = 0.085f, EarSplay = 138, EarTilt = 12, EarRoundness = 0.5f,
            TailLength = 0.62f, TailThickness = 0.055f, TailAngle = 0, TailCurl = 150, TailBrush = 0.6f,
            SpineFlex = 0.8f,
            FurShare = 0.12f, FurLength = 0.08f, FurLift = 0.3f, NeckFur = 0.6f, FurSway = 1,
            CoatColor = "#B9824A", BackColor = "#8E5C32", BellyColor = "#EFE4D2", LegColor = "#EDE1CD", MuzzleColor = "#EFE4D2", TailTipColor = "#F2E9DB",
            InnerEarColor = "#C99C82", EyeColor = "#3A2010", FootColor = "#E4D6C0", BlazeColor = "#F2E9DB",
            BellyHeight = 0.25f, BackStripe = 0.4f, SockHeight = 0.22f, FaceMask = 0, MuzzleBand = 0.75f, Blaze = 0.5f, Bib = 0.55f, TailTip = 0.25f, Mottle = 0.15f,
        },
        new()
        {
            Name = "Cat", Species = "Cat", Variety = Varieties.BySeed, Size = 0.26f, TriangleBudget = 1400,
            BodyLength = 0.98f, ChestDepth = 0.42f, ChestWidth = 0.28f, WaistDepth = 0.40f, HipHeight = 1.02f, HipWidth = 0.28f, Arch = 0.01f,
            LegThickness = 0.054f, ThighSize = 0.15f, WristHeight = 0.19f, HockHeight = 0.24f, HockBack = 0.10f, HindSet = -0.06f, KneeBend = 0.46f, ElbowBend = 0.30f,
            Foot = FootKind.Paw, FootSize = 0.066f,
            NeckLength = 0.32f, NeckAngle = 40, NeckThickness = 0.115f,
            CatFace = 1, HeadSize = 0.175f, HeadAngle = 16, MuzzleLength = 0.050f, MuzzleThickness = 0.082f, MuzzleTaper = 0.76f, Brow = 0.35f, Cheeks = 0.8f, EyeSize = 0.036f, Pupil = 0.8f, EyesForward = 1,
            EarLength = 0.155f, EarWidth = 0.085f, EarSplay = 24, EarTilt = 4, EarRoundness = 0.05f,
            TailLength = 1.0f, TailThickness = 0.042f, TailAngle = 28, TailCurl = 95, TailBrush = 0.35f,
            SpineFlex = 1.1f, StepHeight = 0.9f,
            FurShare = 0.08f, FurLength = 0.07f, FurLift = 0.25f, NeckFur = 0.6f, FurSway = 1,
            CoatColor = "#B8763E", BackColor = "#965A2A", BellyColor = "#F4EADB", LegColor = "#F1E6D5", MuzzleColor = "#F4EADB", TailTipColor = "#F4EADB",
            InnerEarColor = "#E3AE9C", NoseColor = "#C9786C", EyeColor = "#7E9A2E", FootColor = "#F1E6D5",
            BellyHeight = 0.25f, BackStripe = 0.5f, SockHeight = 0.2f, FaceMask = 0, Bib = 0.7f, TailTip = 0.15f, Mottle = 0.3f,
        },
        Fowl("Chicken", 0.30f, r => r.Variety = Varieties.BySeed),
        Fowl("Rooster", 0.36f, r =>
        {
            r.Variety = Varieties.BySeed;
            r.TriangleBudget = 1200;
            (r.Posture, r.NeckLength, r.NeckAngle, r.NeckThickness, r.HockHeight, r.ChestDepth) = (24, 0.42f, 74, 0.090f, 0.31f, 0.50f);
            (r.Comb, r.Wattles, r.BareFace, r.TailFan, r.TailLength, r.TailAngle, r.Sickles) = (1.1f, 1.1f, 0.5f, 60, 0.40f, -48, 0.95f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor) = ("#23201F", "#A03A14", "#1D1B1C", "#D9792A", "#D98A2E");
            (r.BreastColor, r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor) = ("#1D1B1C", "#8E3214", "#1F4A45", "#C98A4A", "#123B36");
            (r.Hackle, r.BreastPatch, r.WingBar, r.BackStripe) = (0.75f, 0.5f, 0.7f, 1);
        }),
        Fowl("Duck", 0.24f, r =>
        {
            r.Variety = Varieties.BySeed;
            r.TriangleBudget = 1000;
            Waterfowl(r);
            (r.HeadColor, r.NeckColor, r.BreastColor, r.CoatColor, r.BackColor, r.BellyColor) = ("#0F5A36", "#5A3524", "#5A3524", "#B4AFA6", "#8A8078", "#D2CEC6");
            (r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor) = ("#8D8177", "#2B4FA8", "#5E534B", "#E6E2DA", "#D8B52F", "#E07B22");
            (r.HeadCap, r.NeckRing, r.Hackle, r.BreastPatch, r.WingBar, r.WingTip) = (0.52f, 0.16f, 0.50f, 0.62f, 0.6f, 0.5f);
            r.DownColor = "#E8C64A";
        }),
        Fowl("Goose", 0.46f, r =>
        {
            r.Variety = Varieties.BySeed;
            r.TriangleBudget = 900;
            Waterfowl(r);
            (r.NeckLength, r.NeckThickness, r.NeckAngle, r.HeadSize, r.HockHeight, r.Posture) = (0.66f, 0.072f, 76, 0.088f, 0.18f, 10);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Bill, r.NeckDip) = (0.105f, 0.052f, 0.80f, 0.35f, 0.05f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.WingColor, r.WingTipColor, r.TailColor) = ("#ECE9E2", "#E2DED5", "#F2F0EB", "#F0EEE8", "#E4E0D8", "#D3CEC4", "#EDEAE4");
            (r.BeakColor, r.LegColor, r.EyeColor, r.WingTip, r.HeadBob, r.StrideLength) = ("#E58A2B", "#E58A2B", "#2A4A6B", 0.4f, 0.25f, 0.95f);
        }),
        Fowl("Turkey", 0.62f, r =>
        {
            r.Variety = Varieties.BySeed;
            r.TriangleBudget = 1400;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness) = (0.62f, 0.60f, 0.66f, 26, 0.26f, 0.13f, 0.042f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.NeckDip, r.HeadSize) = (0.50f, 66, 0.072f, 0.07f, 0.068f);
            (r.Comb, r.Wattles, r.Snood, r.BareFace, r.MuzzleLength, r.MuzzleThickness) = (0, 1.3f, 0.7f, 1, 0.09f, 0.034f);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle, r.TailTip) = (195, 0, 0.62f, -72, 0.16f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#3A2A22", "#4A3022", "#2C211C", "#6F93A8", "#3A2A22", "#4B2E20");
            (r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.TailTipColor, r.MuzzleColor) = ("#4A3226", "#D8C9AE", "#6B5444", "#4A2C1C", "#E6D6B8", "#7FA0B5");
            (r.WingBar, r.WingTip, r.LegColor, r.StrideLength, r.HeadBob, r.DownColor) = (0.35f, 0.5f, "#A5786A", 0.95f, 0.8f, "#D9B56A");
        }),
        Fowl("Pigeon", 0.20f, r =>
        {
            r.Variety = Varieties.BySeed;
            r.TriangleBudget = 900;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness) = (0.66f, 0.56f, 0.78f, 22, 0.17f, 0.09f, 0.042f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.EyeSize, r.HindSet) = (0.34f, 66, 0.115f, 0.112f, 0.027f, 0.05f);
            (r.MuzzleLength, r.MuzzleThickness, r.Comb, r.Wattles, r.BareFace) = (0.110f, 0.034f, 0, 0, 0);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle, r.TailTip) = (22, 0, 0.52f, 14, 0.22f);
            (r.WingLength, r.WingDepth, r.WingBar, r.WingTip) = (1.02f, 0.36f, 0.5f, 0.45f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#8E99A6", "#9AA5B1", "#98A2AE", "#4E5B6B", "#3F6B5E", "#7A6A80");
            (r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.TailTipColor, r.BeakColor, r.LegColor) = ("#A3ADB8", "#2B3038", "#5E6874", "#8791A0", "#2B3038", "#3A3A3E", "#C24A44");
            (r.HeadCap, r.Hackle, r.BreastPatch, r.EyeColor, r.DownColor) = (0.35f, 0.55f, 0.45f, "#C8501E", "#C9B25A");
            r.WingReach = 0.25f;
        }),
        Fowl("Eagle", 0.62f, r =>
        {
            r.Variety = "Bald"; // other kinds are other species, so the seed does not choose
            r.TriangleBudget = 1400;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness, r.HindSet) = (0.56f, 0.50f, 0.80f, 38, 0.17f, 0.135f, 0.060f, 0.06f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.NeckDip, r.HeadSize, r.EyeSize, r.EyesForward) = (0.32f, 66, 0.125f, 0.02f, 0.118f, 0.024f, 0.35f);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Hook, r.Talons, r.Frown, r.FootSize) = (0.125f, 0.066f, 0.70f, 1, 1, 1, 0.13f);
            (r.Comb, r.Wattles, r.BareFace) = (0, 0, 0);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle) = (30, 0, 0.52f, 50);
            (r.WingLength, r.WingDepth, r.WingReach, r.WingTip) = (1.02f, 0.42f, 0.95f, 0.5f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#3E2A1E", "#33221A", "#35241B", "#F1EEE6", "#3E2A1E", "#452F21");
            (r.WingColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.HornColor, r.EyeColor) = ("#4A3325", "#231A16", "#EFECE4", "#EBB02D", "#E5AC30", "#1B1816", "#E9C64A");
            (r.HeadCap, r.Hackle, r.BreastPatch, r.BackStripe, r.DownColor) = (0.80f, 0, 0, 0.6f, "#9A9187");
            (r.HeadBob, r.Waddle, r.StrideLength) = (0.1f, 0.8f, 0.9f);
        }),
        Fowl("Owl", 0.44f, r =>
        {
            r.Variety = "Eagle owl"; // other kinds are other species, so the seed does not choose
            r.TriangleBudget = 1400;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness, r.HindSet) = (0.66f, 0.56f, 0.86f, 50, 0.11f, 0.105f, 0.062f, 0.06f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.NeckDip, r.HeadSize, r.EyeSize, r.EyesForward, r.HeadAngle) = (0.24f, 72, 0.20f, 0, 0.205f, 0.052f, 1, 2);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Hook, r.Talons, r.FootSize) = (0.115f, 0.060f, 0.65f, 1, 0.8f, 0.12f);
            (r.FaceDisc, r.EarTufts, r.Comb, r.Wattles, r.BareFace) = (1, 1, 0, 0, 0);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle, r.TailTip) = (30, 0, 0.34f, 52, 0);
            (r.WingLength, r.WingDepth, r.WingReach, r.WingTip, r.WingBar) = (0.94f, 0.42f, 0.55f, 0.35f, 0);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#9A6B3C", "#6E4A2B", "#C69A63", "#8A5F38", "#9A6B3C", "#B98A54");
            (r.WingColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.HornColor, r.EyeColor) = ("#7A5331", "#4B3422", "#6B4A2E", "#3A332E", "#C9A271", "#1E1A18", "#F08A1C");
            (r.MuzzleColor, r.StripeColor, r.Speckles) = ("#D3AC78", "#33231A", 0.8f);
            (r.HeadCap, r.Hackle, r.BreastPatch, r.BackStripe, r.BellyHeight, r.DownColor) = (0.30f, 0, 0.45f, 1, 0.3f, "#CFC6B8");
            (r.HeadBob, r.Waddle, r.StrideLength) = (0.1f, 0.8f, 0.85f);
        }),
        Fowl("Crow", 0.30f, r =>
        {
            r.Variety = "Black"; // other kinds are other species, so the seed does not choose
            r.TriangleBudget = 900;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness) = (0.56f, 0.46f, 0.76f, 26, 0.24f, 0.115f, 0.046f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.EyeSize, r.HindSet) = (0.32f, 62, 0.120f, 0.118f, 0.025f, 0.05f);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Hook, r.Comb, r.Wattles, r.BareFace) = (0.185f, 0.058f, 0.62f, 0.30f, 0, 0, 0);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle) = (26, 0, 0.52f, 27);
            (r.WingLength, r.WingDepth, r.WingReach, r.WingTip) = (0.94f, 0.36f, 0.62f, 0.45f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#23252C", "#1D2028", "#1F2025", "#1E2027", "#262A35", "#25272E");
            (r.WingColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.EyeColor, r.DownColor) = ("#232838", "#171920", "#1C1F29", "#1E1E21", "#202023", "#2A1B12", "#4A4745");
            (r.Hackle, r.BreastPatch, r.HeadBob, r.Waddle) = (0.4f, 0, 0.5f, 0.7f);
        }),
        Fowl("Seagull", 0.30f, r =>
        {
            r.Variety = "Herring"; // other kinds are other species, so the seed does not choose
            r.TriangleBudget = 1200;
            (r.ChestDepth, r.ChestWidth, r.BodyLength, r.Posture, r.HockHeight, r.ThighSize, r.LegThickness, r.HindSet) = (0.58f, 0.48f, 0.84f, 13, 0.24f, 0.090f, 0.042f, 0.04f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.EyeSize, r.FootSize, r.Webbed) = (0.34f, 64, 0.115f, 0.118f, 0.023f, 0.12f, 1);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Hook, r.Comb, r.Wattles, r.BareFace) = (0.175f, 0.046f, 0.65f, 0.45f, 0, 0, 0);
            (r.TailFan, r.TailTent, r.TailLength, r.TailAngle) = (30, 0, 0.44f, 16);
            (r.WingLength, r.WingDepth, r.WingReach, r.WingTip) = (1.10f, 0.32f, 0.95f, 0.4f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.HeadColor, r.NeckColor, r.BreastColor) = ("#F1F1EE", "#AEB6BE", "#F6F6F3", "#F6F6F3", "#F4F4F1", "#F6F6F3");
            (r.WingColor, r.WingTipColor, r.TailColor, r.BeakColor, r.BeakTipColor, r.LegColor, r.EyeColor, r.DownColor) = ("#A3ADB7", "#1F2125", "#F4F4F1", "#EDB52E", "#C5402A", "#E3A08E", "#D9C35A", "#A79C8B");
            (r.BeakTip, r.HeadCap, r.Hackle, r.BreastPatch, r.BackStripe, r.Mottle) = (1, 0.3f, 0.45f, 0.35f, 1, 0.1f);
            (r.HeadBob, r.Waddle) = (0.2f, 0.7f);
        }),
        Trunked("Elephant", 3.1f, _ => { }),
        Trunked("Asian elephant", 2.6f, r =>
        {
            (r.EarFlap, r.EarRoundness, r.HeadDome, r.Arch, r.HipHeight, r.Hump) = (0.36f, 0, 0.55f, 0.05f, 0.93f, 0);
            (r.TuskLength, r.TuskSpread, r.TrunkThickness, r.HeadSize) = (0.34f, 10, 0.098f, 0.190f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.InnerEarColor) = ("#6F6A67", "#625D5B", "#77706C", "#66615E", "#8A7770", "#B08C80");
        }),
        Trunked("Mammoth", 3.0f, r =>
        {
            (r.TriangleBudget, r.HipHeight, r.Hump, r.HeadDome, r.HeadSize, r.NeckLength, r.NeckAngle, r.Arch) = (3200, 0.86f, 0.08f, 0.95f, 0.195f, 0.24f, 18, 0.02f);
            (r.EarFlap, r.EarRoundness, r.TailLength) = (0.17f, 0.4f, 0.26f);
            (r.TuskLength, r.TuskCurl, r.TuskSpread) = (1.15f, 165, 38);
            (r.FurShare, r.FurLength, r.FurLift, r.FurHang, r.BodyFur, r.NeckFur, r.BellyFur, r.LegFur, r.TailFur, r.FurSway) = (0.52f, 0.24f, 0.18f, 0.9f, 1, 1, 1, 0.5f, 0.9f, 0.8f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor, r.InnerEarColor) = ("#6B432A", "#7F5434", "#4B2E1E", "#4F3324", "#5E4030", "#2F1E15", "#7A5A48");
            (r.BackStripe, r.BellyHeight, r.Mottle, r.SockHeight) = (0.6f, 0.3f, 0.4f, 0.35f);
        }),
        Cervid("Roe deer", 0.72f, r =>
        {
            (r.HipHeight, r.Arch, r.NeckLength, r.NeckThickness, r.Ruff, r.NeckFur) = (1.05f, 0.02f, 0.52f, 0.080f, 0.1f, 0.3f);
            (r.HeadSize, r.MuzzleLength, r.EyeSize, r.EarLength, r.EarWidth, r.EarSplay) = (0.105f, 0.165f, 0.030f, 0.25f, 0.080f, 52);
            (r.AntlerSize, r.AntlerPoints, r.TailLength, r.TailFur, r.RumpPatch) = (0.34f, 3, 0.05f, 0, 0.5f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.HornColor) = ("#AC6636", "#8E4F28", "#E4CDA8", "#A56A3E", "#D8C6AC", "#7A6248");
        }),
        Cervid("Fallow deer", 0.92f, r =>
        {
            (r.AntlerSize, r.AntlerPoints, r.AntlerPalm, r.AntlerUpright, r.TailLength, r.TailFur) = (0.72f, 7, 0.75f, 1, 0.22f, 0.8f);
            (r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor) = (0.48f, 0.092f, 1, "#F0E3CC");
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor, r.TailTip) = ("#B4703A", "#6E4024", "#EAD9BC", "#B98A5C", "#C9A27A", "#2A1D16", 0.5f);
            (r.TriangleBudget, r.BellyHeight, r.BackStripe) = (2300, 0.28f, 0.45f);
        }),
        Cervid("White-tailed deer", 1.0f, r =>
        {
            (r.AntlerSize, r.AntlerPoints, r.AntlerForward, r.NeckLength, r.NeckFur) = (0.52f, 5, 1, 0.52f, 0.35f);
            (r.EarLength, r.EarWidth, r.EarSplay, r.TailLength, r.TailThickness, r.TailFur) = (0.23f, 0.078f, 60, 0.28f, 0.040f, 1);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#A0744C", "#7C5636", "#F2EADB", "#9C7450", "#D9CBB6", "#F5EFE4");
            (r.EyeRing, r.Bib, r.RumpPatch, r.TailTip) = (0.35f, 0.45f, 0.35f, 0.25f);
        }),
        Cervid("Elk", 1.5f, r =>
        {
            (r.AntlerSize, r.AntlerPoints, r.NeckLength, r.NeckThickness, r.Ruff, r.NeckFur, r.FurLength) = (0.92f, 6, 0.48f, 0.105f, 0.5f, 1, 0.14f);
            (r.TriangleBudget, r.FurShare, r.Collar, r.HairColor, r.RumpPatch, r.TailLength) = (2100, 0.24f, 0.95f, "#4A2E1F", 0.75f, 0.12f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#B08C62", "#9A7750", "#E2CFA9", "#5A3D2B", "#5E4030", "#E2CFA9");
            (r.BellyHeight, r.Bib, r.SockHeight, r.FaceMask) = (0.05f, 0, 0.45f, 0.4f);
        }),
        Cervid("Sika deer", 0.90f, r =>
        {
            (r.AntlerSize, r.AntlerPoints, r.EarLength, r.EarWidth) = (0.56f, 4, 0.17f, 0.066f);
            (r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor) = (0.44f, 0.105f, 1, "#E8D6B8");
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor) = ("#8A4F2E", "#4F2E1E", "#D3BC99", "#80543A", "#A5815F");
            (r.TriangleBudget, r.RumpPatch, r.TailLength) = (2200, 0.65f, 0.16f);
        }),
        Cervid("Axis deer", 0.90f, r =>
        {
            (r.AntlerSize, r.AntlerPoints, r.NeckFur, r.TailLength, r.Ruff) = (0.86f, 3, 0.2f, 0.26f, 0.1f);
            (r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor) = (0.52f, 0.086f, 1, "#F8F0E0");
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = ("#C07A40", "#8A4E28", "#F6EEDF", "#CFA070", "#8A6040", "#F6EEDF");
            (r.TriangleBudget, r.Bib, r.RumpPatch) = (2300, 0.6f, 0);
        }),
        Cervid("Muntjac", 0.48f, r =>
        {
            (r.HipHeight, r.Arch, r.ChestDepth, r.NeckLength, r.NeckAngle, r.NeckThickness, r.Ruff) = (1.08f, 0.04f, 0.46f, 0.42f, 42, 0.095f, 0.1f);
            (r.HeadSize, r.MuzzleLength, r.EyeSize, r.EarLength, r.EarWidth, r.EarSplay) = (0.125f, 0.20f, 0.034f, 0.20f, 0.075f, 50);
            (r.AntlerSize, r.AntlerPoints, r.Fangs, r.TailLength, r.NeckFur, r.TailFur) = (0.24f, 1, 0.055f, 0.26f, 0, 0.8f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.HornColor) = ("#94603A", "#784A2B", "#E0CFB6", "#553A2A", "#A9754C", "#A08A6C");
            r.TriangleBudget = 1700;
        }),
        Cervid("Musk deer", 0.55f, r =>
        {
            (r.HipHeight, r.Arch, r.ThighSize, r.NeckLength, r.NeckAngle, r.Ruff, r.NeckFur) = (1.08f, 0.05f, 0.17f, 0.40f, 50, 0.15f, 0.2f);
            (r.HeadSize, r.MuzzleLength, r.EyeSize, r.EarLength, r.EarWidth, r.EarSplay, r.EarRoundness) = (0.120f, 0.155f, 0.032f, 0.25f, 0.085f, 30, 0.6f);
            (r.AntlerSize, r.Fangs, r.TailLength, r.TailFur, r.RumpPatch, r.BackFur) = (0, 0.15f, 0.05f, 0, 0, 0.4f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.HornColor) = ("#5E4836", "#47352A", "#8E7762", "#4C3A2D", "#7E6955", "#F0E8D6");
            (r.TriangleBudget, r.Mottle, r.FurShare, r.StrideLength) = (1700, 0.5f, 0.12f, 0.92f);
        }),
        .. ReptileSpecies.All,
        .. SnakeSpecies.All,
        .. FrogSpecies.All,
        .. BatSpecies.All,
        .. SpiderSpecies.All,
        .. FishSpecies.All,
        .. TurtleSpecies.All,
        .. SeaReptileSpecies.All,
        .. SealSpecies.All,
        .. DinoSpecies.All,
    ];

    /// <summary>An African elephant; the others start from it.</summary>
    private static AnimalRecipe Trunked(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 2600,
            BodyLength = 0.74f, ChestDepth = 0.52f, ChestWidth = 0.44f, WaistDepth = 0.52f, HipHeight = 0.96f, HipWidth = 0.43f, Hump = 0.01f, Arch = -0.03f,
            LegThickness = 0.082f, ThighSize = 0.175f, WristHeight = 0.25f, HockHeight = 0.25f, HockBack = 0.02f, HindSet = -0.02f, KneeBend = 0.14f, ElbowBend = 0.14f,
            Foot = FootKind.Pad, FootSize = 0.080f, Gait = GaitKind.Amble,
            NeckLength = 0.25f, NeckAngle = 24, NeckThickness = 0.19f,
            HeadSize = 0.190f, HeadAngle = 58, HeadDome = 0.25f, MuzzleLength = 0.09f, MuzzleThickness = 0.10f, MuzzleTaper = 0.9f, Brow = 0.1f, Cheeks = 0.3f, EyeSize = 0.016f, EyesForward = 0.1f,
            TrunkLength = 0.95f, TrunkThickness = 0.106f, TuskLength = 0.52f, TuskCurl = 62, TuskSpread = 16,
            EarFlap = 0.60f, EarRoundness = 1,
            TailLength = 0.42f, TailThickness = 0.020f, TailAngle = 84, TailFur = 0.9f, TailFurStart = 0.8f, TailTip = 0.2f,
            SpineFlex = 0.1f, StepHeight = 0.7f,
            FurShare = 0.04f, FurLength = 0.09f, FurSway = 0.6f,
            CoatColor = "#857C74", BackColor = "#786F68", BellyColor = "#8E837A", LegColor = "#7B726B", MuzzleColor = "#7E756E", TailTipColor = "#24201E",
            InnerEarColor = "#96857B", NoseColor = "#4A3C37", EyeColor = "#24160E", HornColor = "#EDE3CC", FootColor = "#B9AC9C", HairColor = "#24201E",
            BellyHeight = 0.15f, BackStripe = 0.3f, SockHeight = 0.2f, FaceMask = 0, Bib = 0, Mottle = 0.45f,
        };
        change(r);
        return r;
    }

    /// <summary>A small slender deer to start from.</summary>
    private static AnimalRecipe Cervid(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 1900,
            BodyLength = 0.76f, ChestDepth = 0.43f, ChestWidth = 0.27f, WaistDepth = 0.35f, HipHeight = 1.01f, HipWidth = 0.26f,
            LegThickness = 0.040f, ThighSize = 0.14f, WristHeight = 0.32f, HockHeight = 0.39f, HockBack = 0.05f, HindSet = -0.06f, KneeBend = 0.34f, ElbowBend = 0.24f,
            Foot = FootKind.Hoof, FootSize = 0.038f,
            NeckLength = 0.50f, NeckAngle = 54, NeckThickness = 0.088f, Ruff = 0.2f,
            HeadSize = 0.095f, HeadAngle = 32, MuzzleLength = 0.18f, MuzzleThickness = 0.056f, MuzzleTaper = 0.72f, Brow = 0.25f, Cheeks = 0.25f, EyeSize = 0.026f, EyesForward = 0.1f,
            EarLength = 0.19f, EarWidth = 0.066f, EarSplay = 64, EarTilt = 22, EarRoundness = 0.4f,
            TailLength = 0.18f, TailThickness = 0.034f, TailAngle = 70, AntlerSize = 0.5f, AntlerPoints = 4,
            SpineFlex = 0.5f,
            FurShare = 0.16f, FurLength = 0.10f, FurLift = 0.3f, NeckFur = 0.6f, TailFur = 0.6f, FurSway = 1,
            CoatColor = "#9A6238", BackColor = "#74452A", BellyColor = "#E4D3B6", LegColor = "#8A5F3E", MuzzleColor = "#C7A987", TailTipColor = "#EDE2CE",
            InnerEarColor = "#D8BDA2", HornColor = "#A88C68", FootColor = "#2B2420",
            BellyHeight = 0.24f, BackStripe = 0.35f, SockHeight = 0.30f, FaceMask = 0.25f, Bib = 0.3f, RumpPatch = 0.5f, TailTip = 0.4f,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe BigCat(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 1700,
            BodyLength = 1.02f, ChestDepth = 0.47f, ChestWidth = 0.32f, WaistDepth = 0.40f, HipHeight = 0.98f, HipWidth = 0.29f, Arch = -0.01f,
            LegThickness = 0.064f, ThighSize = 0.165f, WristHeight = 0.18f, HockHeight = 0.24f, HockBack = 0.10f, HindSet = -0.06f, KneeBend = 0.42f, ElbowBend = 0.28f,
            Foot = FootKind.Paw, FootSize = 0.080f, Claws = 0.02f,
            NeckLength = 0.33f, NeckAngle = 26, NeckThickness = 0.145f,
            CatFace = 1, HeadSize = 0.168f, HeadAngle = 22, MuzzleLength = 0.125f, MuzzleThickness = 0.092f, MuzzleTaper = 0.90f, Brow = 0.3f, Cheeks = 0.75f, EyeSize = 0.028f, EyesForward = 1,
            EarLength = 0.095f, EarWidth = 0.062f, EarSplay = 34, EarTilt = 6, EarRoundness = 1,
            TailLength = 0.92f, TailThickness = 0.036f, TailAngle = 62, TailCurl = 50, TailBrush = 0,
            SpineFlex = 1.0f, StepHeight = 0.9f,
            FurShare = 0.08f, FurLength = 0.09f, FurLift = 0.25f, NeckFur = 0.4f, FurSway = 1,
            CoatColor = "#BE935A", BackColor = "#A67B45", BellyColor = "#E9DCC2", LegColor = "#C79F69", MuzzleColor = "#EADFCB", TailTipColor = "#3A2517",
            InnerEarColor = "#D9BFA2", NoseColor = "#4E3029", EyeColor = "#B8862B", FootColor = "#D2B07E", HornColor = "#3A3028",
            BellyHeight = 0.24f, BackStripe = 0.3f, SockHeight = 0.15f, FaceMask = 0, Bib = 0.35f, TailTip = 0.1f, Mottle = 0.25f,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Cattle(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 2200,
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
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Llama(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 2000,
            BodyLength = 0.78f, ChestDepth = 0.40f, ChestWidth = 0.27f, WaistDepth = 0.36f, HipHeight = 1.0f, HipWidth = 0.27f,
            LegThickness = 0.040f, ThighSize = 0.13f, WristHeight = 0.27f, HockHeight = 0.34f, HockBack = 0.06f, HindSet = -0.05f, KneeBend = 0.28f, ElbowBend = 0.2f,
            Foot = FootKind.Hoof, FootSize = 0.040f,
            NeckLength = 0.72f, NeckAngle = 68, NeckThickness = 0.080f, NeckDip = 0.03f,
            HeadSize = 0.098f, HeadAngle = 14, MuzzleLength = 0.145f, MuzzleThickness = 0.055f, MuzzleTaper = 0.82f, Brow = 0.4f, Cheeks = 0.3f, Nostrils = 1, EyeSize = 0.024f, EyesForward = 0.2f,
            EarLength = 0.19f, EarWidth = 0.036f, EarSplay = 14, EarTilt = 15, EarSet = 0.3f, EarRoundness = 0.2f,
            TailLength = 0.32f, TailThickness = 0.055f, TailAngle = 42, TailBrush = 0.5f,
            SpineFlex = 0.4f,
            FurShare = 0, Wool = 0.065f, WoolLumps = 0.16f, WoolCap = 0.3f, WoolColor = "#A8794E",
            CoatColor = "#D9C3A2", BackColor = "#CDB38E", BellyColor = "#D9C3A2", LegColor = "#D9C3A2", MuzzleColor = "#8A654A",
            InnerEarColor = "#C7A48C", NoseColor = "#241A16", FootColor = "#3A2E27",
            BellyHeight = 0, BackStripe = 0, SockHeight = 0, FaceMask = 0, MuzzleBand = 0.3f, Bib = 0, Mottle = 0.12f,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Sheep(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Size = size, TriangleBudget = 2000, Attack = AttackKind.Butt,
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

    /// <summary>A brown hen; every other bird starts from it.</summary>
    private static AnimalRecipe Fowl(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Bird, Size = size, TriangleBudget = 1000,
            BodyLength = 0.64f, ChestDepth = 0.58f, ChestWidth = 0.48f, Posture = 14,
            LegThickness = 0.046f, ThighSize = 0.125f, HockHeight = 0.27f, HockBack = 0.10f, HindSet = 0.05f, KneeBend = 0.5f,
            Foot = FootKind.Paw, FootSize = 0.13f,
            NeckLength = 0.36f, NeckAngle = 68, NeckThickness = 0.095f, NeckDip = 0.03f,
            HeadSize = 0.090f, HeadAngle = 6, MuzzleLength = 0.105f, MuzzleThickness = 0.040f, MuzzleTaper = 0.85f, EyeSize = 0.026f, EyesForward = 0,
            Comb = 0.55f, Wattles = 0.55f, BareFace = 0.35f,
            WingLength = 0.74f, WingDepth = 0.36f, WingTip = 0.35f,
            TailLength = 0.46f, TailAngle = -40, TailFan = 74, TailTent = 0.8f, TailTip = 0,
            FurShare = 0, FurSway = 0.4f,
            CoatColor = "#A5602E", BackColor = "#8A4A22", BellyColor = "#C08A55", HeadColor = "#A85F2C", NeckColor = "#B8742F", BreastColor = "#B06A35",
            WingColor = "#8F5026", WingTipColor = "#5A3420", TailColor = "#6A3A1E", TailTipColor = "#4A2C1E", MuzzleColor = "#C2392B", CombColor = "#C4261D",
            BeakColor = "#D9B067", LegColor = "#D9A93F", EyeColor = "#D07A1E", HornColor = "#6B5A44", BlazeColor = "#F1EEE6",
            BellyHeight = 0.28f, BackStripe = 0.7f, Hackle = 0.55f, BreastPatch = 0.3f, SockHeight = 0, FaceMask = 0, Bib = 0, Mottle = 0.3f,
        };
        change(r);
        return r;
    }

    /// <summary>Low, level and broad, with a flat bill and webbed feet.</summary>
    private static void Waterfowl(AnimalRecipe r)
    {
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.Posture) = (0.88f, 0.76f, 0.66f, 9);
        (r.LegThickness, r.ThighSize, r.HockHeight, r.HockBack, r.HindSet, r.FootSize, r.Webbed) = (0.056f, 0.095f, 0.15f, 0.07f, 0.03f, 0.15f, 1);
        (r.NeckLength, r.NeckAngle, r.NeckThickness, r.NeckDip, r.HeadSize, r.EyeSize) = (0.42f, 70, 0.090f, 0.04f, 0.115f, 0.026f);
        (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Bill, r.HeadAngle) = (0.185f, 0.060f, 0.78f, 1, 4);
        (r.Comb, r.Wattles, r.BareFace) = (0, 0, 0);
        (r.TailLength, r.TailAngle, r.TailFan, r.TailTent) = (0.44f, -16, 62, 0.35f);
        (r.WingLength, r.WingDepth, r.WingReach, r.Hackle, r.BreastPatch) = (1.00f, 0.42f, 0.25f, 0, 0);
        (r.HeadBob, r.Waddle, r.StrideLength, r.EyeColor) = (0.35f, 1, 1, "#1A120D");
    }

    public static AnimalRecipe Get(string name) =>
        All.FirstOrDefault(s => s.Species.Equals(name, StringComparison.OrdinalIgnoreCase))?.Clone()
        ?? throw new ArgumentException($"Unknown species '{name}'. Known: {string.Join(", ", All.Select(s => s.Species))}");
}
