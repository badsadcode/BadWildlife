namespace BadWildlife.Core;

/// <summary>Seals. Size is the length in metres, from the nose to the end of the hind flippers.</summary>
internal static class SealSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Seal("Seal", 1.7f, _ => { }),
        Seal("Sea lion", 2.3f, r =>
        {
            // Has ears, stands on its hands, and knows it is being watched.
            (r.SealUpright, r.ChestDepth, r.ChestWidth, r.NeckThickness, r.HeadSize, r.HeadHeight) = (1, 0.46f, 0.44f, 0.185f, 0.132f, 0.10f);
            (r.MuzzleLength, r.MuzzleThickness, r.EarLength, r.EyeSize, r.Whiskers) = (0.115f, 0.072f, 0.042f, 0.021f, 0.55f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep, r.TailFinLength, r.TailSpan) = (0.58f, 0.25f, 22, 32, 0.36f, 0.24f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#6A4A32", "#4E3626", "#80603F", "#2E2420", "#231C19");
            (r.Spots, r.BellyHeight, r.FinTips, r.Gloss) = (0, 0.30f, 0, 0.5f);
        }),
        Seal("Walrus", 3.2f, r =>
        {
            (r.SealUpright, r.ChestDepth, r.ChestWidth, r.NeckThickness, r.HeadSize, r.HeadHeight) = (0.55f, 0.66f, 0.70f, 0.265f, 0.150f, 0.08f);
            (r.MuzzleLength, r.MuzzleThickness, r.EyeSize, r.Whiskers, r.TuskLength, r.Attack) = (0.085f, 0.118f, 0.014f, 1, 0.34f, AttackKind.Tusks);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep, r.TailFinLength, r.TailSpan) = (0.48f, 0.28f, 30, 28, 0.30f, 0.30f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.HornColor) = ("#A5745A", "#8E6048", "#B98A70", "#7A5242", "#5E4034", "#D8CDB4");
            (r.Spots, r.BellyHeight, r.Mottle, r.Gloss, r.TriangleBudget) = (0, 0.3f, 0.8f, 0.3f, 2000);
        }),
        Seal("Elephant seal", 4.5f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.HeadSize, r.HeadHeight, r.SealUpright) = (0.62f, 0.66f, 0.255f, 0.155f, 0.10f, 0.12f);
            (r.MuzzleLength, r.MuzzleThickness, r.EyeSize, r.NoseBag, r.Whiskers) = (0.10f, 0.098f, 0.018f, 0.85f, 0.4f);
            (r.SideFin, r.SideFinWidth, r.TailFinLength, r.TailSpan) = (0.30f, 0.17f, 0.32f, 0.32f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#7E6A58", "#665546", "#9A8570", "#5A4A3E", "#463A32");
            (r.Spots, r.Mottle, r.Gloss, r.TriangleBudget) = (0, 0.7f, 0.35f, 2000);
        }),
    ];

    /// <summary>A harbour seal: a sausage with a dog's face. The others start from it.</summary>
    private static AnimalRecipe Seal(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Seal, Size = size, TriangleBudget = 1600, FurShare = 0, Attack = AttackKind.Bite, Swims = true,
            ChestDepth = 0.52f, ChestWidth = 0.56f, NeckThickness = 0.195f, HeadSize = 0.150f, HeadHeight = 0.07f, MuzzleLength = 0.075f, MuzzleThickness = 0.080f, EyeSize = 0.030f, Teeth = 0.018f, EarLength = 0, Whiskers = 0.6f, Stalk = 0.17f, RearFull = 0.1f,
            SideFin = 0.28f, SideFinWidth = 0.17f, SideFinDroop = 48, SideFinSweep = 48, TailFinLength = 0.34f, TailSpan = 0.30f,
            CoatColor = "#9AA0A2", BackColor = "#6C7376", BellyColor = "#D6D6CE", StripeColor = "#4C5356", WingsColor = "#7A8184", WingsTipColor = "#5E6568", NoseColor = "#1A1817", EyeColor = "#0E0B0A", HornColor = "#E8E4DA", MouthColor = "#B0746E",
            Spots = 0.42f, SpotSize = 0.11f, SpotsHigh = 0.7f, BackStripe = 0.4f, BellyHeight = 0.35f, FaceMask = 0, SockHeight = 0, Bib = 0, Mottle = 0.3f, Gloss = 0.55f,
        };
        change(r);
        return r;
    }
}
