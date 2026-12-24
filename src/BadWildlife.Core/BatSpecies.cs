namespace BadWildlife.Core;

/// <summary>Bats. Size is the wingspan in metres.</summary>
internal static class BatSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Bat("Fruit bat", 1.30f, r =>
        {
            // A fox's face, big eyes, plain ears, and no tail at all.
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (1.36f, 0.72f, 0.74f, 0.58f, 0.50f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.Ruff, r.HeadSize, r.HeadAngle) = (0.40f, 16, 0.25f, 0.5f, 0.250f, 12);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Brow, r.EyeSize, r.EyesForward) = (0.37f, 0.130f, 0.66f, 0.45f, 0.072f, 0.55f);
            (r.EarLength, r.EarWidth, r.EarSplay, r.EarRoundness, r.Tragus) = (0.30f, 0.110f, 24, 0.45f, 0);
            (r.TailLength, r.TailSkin, r.Fingers, r.FootSize, r.LegLength) = (0.05f, 0, 2.55f, 0.125f, 1.10f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor, r.HairColor) = ("#4A3226", "#33241D", "#6B4A32", "#3A2A22", "#D08A3A");
            (r.EyeColor, r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor) = ("#B5651E", "#2C2320", "#231B18", "#4A3830", "#1C1614");
            (r.Collar, r.FurLength, r.NeckFur, r.FurShare, r.TriangleBudget) = (1, 0.13f, 0.8f, 0.16f, 2200);
        }),
        Bat("Vampire bat", 0.36f, r =>
        {
            // Long strong thumbs and legs, a flat nose, and the teeth.
            (r.BodyLength, r.LegLength, r.LegThickness, r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Snout) = (1.30f, 1.25f, 0.065f, 0.285f, 0.13f, 0.145f, 0.74f, 0.30f);
            (r.EarLength, r.EarWidth, r.EarSplay, r.EarRoundness, r.EyeSize) = (0.46f, 0.150f, 26, 0.10f, 0.052f);
            (r.TailLength, r.TailSkin, r.Fangs, r.Fingers) = (0.03f, 0.35f, 0.15f, 2.30f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor) = ("#5F4636", "#46342A", "#A38D78", "#8A6254");
            (r.EyeColor, r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor) = ("#1A0E0A", "#3B2D2A", "#4A3530", "#A07766", "#A86F62");
        }),
        Bat("Pipistrelle", 0.22f, _ => { }),
        Bat("Long-eared bat", 0.27f, r =>
        {
            // Ears nearly as long as the rest of it.
            (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness, r.Tragus) = (1.30f, 0.270f, 17, 4, 0.75f, 0.9f);
            (r.HeadSize, r.MuzzleLength, r.EyeSize, r.TailLength, r.WingsWidth) = (0.265f, 0.19f, 0.050f, 1.05f, 1.15f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor) = ("#93775A", "#7A6148", "#CDBDA4", "#8E6F5C");
            (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor) = ("#5C4A41", "#6E574A", "#B58F78", "#6A4A3E");
        }),
        Bat("Horseshoe bat", 0.36f, r =>
        {
            (r.NoseLeaf, r.EarLength, r.EarWidth, r.EarSplay, r.EarRoundness, r.Tragus) = (0.85f, 0.58f, 0.200f, 36, 0.05f, 0);
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.EyeSize, r.TailLength, r.WingsWidth) = (0.13f, 0.135f, 0.80f, 0.030f, 0.60f, 1.18f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor) = ("#9A7355", "#805C43", "#CBB296", "#A47E68");
            (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor) = ("#54423C", "#6B5349", "#A5806C", "#B98878");
        }),
        Bat("White bat", 0.20f, r =>
        {
            // A ball of cotton wool with a yellow face.
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (1.16f, 0.76f, 0.82f, 0.64f, 0.62f);
            (r.NoseLeaf, r.EarLength, r.EarWidth, r.EarSplay, r.EarRoundness, r.Tragus) = (0.95f, 0.42f, 0.190f, 40, 0.9f, 0.4f);
            (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize, r.TailLength, r.TailSkin) = (0.300f, 0.12f, 0.130f, 0.045f, 0.03f, 0.55f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor, r.FaceMask) = ("#EFEAE0", "#E4DDD0", "#F5F1EA", "#EAC25E", 0.35f);
            (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor, r.FootColor) = ("#3E3733", "#E3B24A", "#F0C24E", "#F0B83A", "#D9A83E");
            (r.BackStripe, r.FurLength, r.BodyFur, r.FurShare) = (0.2f, 0.12f, 0.6f, 0.18f);
        }),
    ];

    /// <summary>A pipistrelle, the bat of European attics; the others start from it.</summary>
    private static AnimalRecipe Bat(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Bat, Size = size, TriangleBudget = 1900, Attack = AttackKind.Bite,
            BodyLength = 1.22f, ChestDepth = 0.70f, ChestWidth = 0.72f, WaistDepth = 0.56f, HipHeight = 0.90f, HipWidth = 0.50f, Hump = 0, Arch = 0.03f,
            LegLength = 1.10f, LegThickness = 0.055f, ThighSize = 0.115f, Foot = FootKind.Paw, FootSize = 0.110f, Toes = 5,
            NeckLength = 0.26f, NeckAngle = 20, NeckThickness = 0.25f, NeckDip = 0, Ruff = 0.35f,
            HeadSize = 0.275f, HeadAngle = 14, MuzzleLength = 0.17f, MuzzleThickness = 0.125f, MuzzleTaper = 0.72f, Brow = 0.45f, Cheeks = 0.45f, Nostrils = 0, Snout = 0,
            EyeSize = 0.042f, EyesForward = 0.55f, EarLength = 0.36f, EarWidth = 0.150f, EarSplay = 32, EarTilt = 6, EarSet = 0.15f, EarRoundness = 0.45f, Tragus = 0.6f,
            TailLength = 0.85f, TailThickness = 0.035f, TailBrush = 0, TailSkin = 1, Wings = 1, WingsWidth = 1, Fingers = 2.45f, Fangs = 0.05f,
            FurShare = 0.14f, FurLength = 0.10f, FurLift = 0.25f, FurHang = 0.1f, FurSway = 0.4f, NeckFur = 0.6f, BackFur = 0, BellyFur = 0.3f, BodyFur = 0.35f,
            CoatColor = "#7A5236", BackColor = "#64422C", BellyColor = "#A07C5A", LegColor = "#3A2A24", MuzzleColor = "#2E2220", FootColor = "#2A2020", HornColor = "#3A3230",
            EyeColor = "#120C0A", NoseColor = "#1E1716", InnerEarColor = "#4A3732", WingsColor = "#352A27", WingsTipColor = "#2A201E",
            BellyHeight = 0.45f, BackStripe = 0.5f, SockHeight = 0, FaceMask = 0.6f, Mottle = 0.3f, Bib = 0,
        };
        change(r);
        return r;
    }
}
