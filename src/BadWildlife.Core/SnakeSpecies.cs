namespace BadWildlife.Core;

/// <summary>Snakes: venomous shoelaces and their harmless relatives. Size is the whole length in metres; everything else is in fifths of that.</summary>
internal static class SnakeSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Snake("Cobra", 1.6f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness) = (0.170f, 0.180f, 0.068f, 0.045f);
            (r.Coil, r.RearUp, r.Hood, r.HoodMark, r.Fangs) = (0.75f, 0.85f, 0.23f, 1, 0.045f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth, r.Cheeks, r.Pupil) = (0.084f, 1.15f, 0.080f, 0.056f, 1.15f, 0.35f, 0);
            Skin(r, "#8A6A42", "#6E5232", "#E3CFA0", "#93734A", "#E9D9AE");
        }),
        Viper("Rattlesnake", 1.4f, r =>
        {
            (r.Rattle, r.Coil, r.RearUp) = (1, 1, 0.42f);
            (r.Diamonds, r.StripeSize, r.MarkEdge) = (0.85f, 0.30f, 0.45f);
            Skin(r, "#A38B67", "#96805E", "#E6D8B6", "#A8916E", "#4B3A2A");
            (r.EdgeColor, r.HornColor) = ("#E9DDBC", "#B79C6A");
        }),
        Viper("Viper", 0.65f, r =>
        {
            (r.Zigzag, r.StripeSize, r.Coil, r.RearUp) = (0.7f, 0.24f, 0.7f, 0.25f);
            Skin(r, "#7F7D72", "#A3A399", "#5E5E58", "#A0A096", "#1D1C1B");
            r.EyeColor = "#C2401E";
        }),
        Viper("Gaboon viper", 1.5f, r =>
        {
            // As thick as an arm, with a head like a dead leaf.
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness) = (0.270f, 0.380f, 0.075f, 0.050f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks, r.BrowRidge) = (0.125f, 1.55f, 0.105f, 0.070f, 0.80f, 1.25f, 1, 0.5f);
            (r.Fangs, r.HornLength, r.Waviness, r.Waves, r.Coil, r.RearUp, r.TriangleBudget) = (0.115f, 0, 0.45f, 1.5f, 0, 0.12f, 1700);
            (r.Diamonds, r.StripeSize, r.MarkEdge) = (0.95f, 0.42f, 0.55f);
            Skin(r, "#A88560", "#B99A74", "#D9C39C", "#C9AC84", "#4A3040");
            (r.EdgeColor, r.EyeColor, r.EyeSize) = ("#E6CFA0", "#C9B99A", 0.022f);
        }),
        Viper("Horned viper", 0.6f, r =>
        {
            (r.Gait, r.Swims, r.Coil, r.RearUp, r.Waviness, r.Waves) = (GaitKind.Sidewind, false, 0.8f, 0.2f, 0.95f, 1.8f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl, r.HornSet) = (0.085f, 0.017f, 12, 12, 0, -0.55f);
            (r.Spots, r.SpotSize) = (0.75f, 0.17f);
            Skin(r, "#D9B47C", "#CFA76E", "#F2E4C4", "#DDBB88", "#9C6E3E");
            r.EyeColor = "#C98A2E";
        }),
        Viper("Bush viper", 0.6f, r =>
        {
            // Every scale ends in a point: a small, bad-tempered dragon.
            (r.ChestDepth, r.ChestWidth, r.Coil, r.RearUp, r.Thorns) = (0.180f, 0.175f, 0.9f, 0.35f, 0.050f);
            (r.EyeSize, r.HeadSize, r.TriangleBudget) = (0.036f, 0.118f, 1800);
            Skin(r, "#5FA03A", "#4C8A34", "#B9D27C", "#6CAE42", "#2F5F2A");
            (r.SpikeColor, r.EyeColor) = ("#8CC451", "#D8C04A");
        }),
        Viper("Pit viper", 0.8f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.Coil, r.RearUp) = (0.140f, 0.140f, 0.044f, 0.85f, 0.35f);
            (r.HeadSize, r.TailTip, r.TailTipColor) = (0.108f, 0.14f, "#9C4A32");
            Skin(r, "#3F9E8E", "#2F8FA0", "#CFE8C8", "#3FA89A", "#256A7A");
            r.EyeColor = "#D9A62E";
        }),
        Snake("Coral snake", 0.8f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.Coil, r.RearUp) = (0.120f, 0.122f, 0.052f, 0, 0.10f);
            (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.EyeSize, r.Fangs) = (0.068f, 0.056f, 0.050f, 0.80f, 0.012f, 0.020f);
            (r.Stripes, r.StripeSize, r.StripeWild, r.MarkEdge, r.BellyHeight, r.BackStripe) = (0.30f, 0.36f, 0, 0.60f, 0, 0);
            Skin(r, "#C6281E", "#C6281E", "#C6281E", "#16110F", "#16110F");
            (r.EdgeColor, r.FaceMask, r.Mottle, r.EyeColor) = ("#F0D24A", 0.55f, 0.1f, "#0E0B0A");
        }),
        Snake("Mamba", 2.4f, r =>
        {
            // The fastest shoelace there is.
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness, r.Coil, r.RearUp, r.Waves) = (0.095f, 0.095f, 0.036f, 0.028f, 0, 0.60f, 2.6f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.EyeSize, r.Fangs) = (0.060f, 1.0f, 0.072f, 0.038f, 0.60f, 0.015f, 0.024f);
            Skin(r, "#6E6A5E", "#5C584E", "#CFCBB9", "#726E62", "#3E3B34");
            (r.MouthColor, r.EyeColor, r.TriangleBudget) = ("#17151A", "#1B1712", 1300);
        }),
        Snake("Grass snake", 0.9f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Coil, r.RearUp, r.Fangs, r.Swims) = (0.125f, 0.128f, 0, 0.18f, 0, true);
            (r.Spots, r.SpotSize, r.NeckRing, r.BlazeColor) = (0.45f, 0.13f, 0.25f, "#EBC63C");
            Skin(r, "#6E7A52", "#5F6B47", "#DDE0C2", "#75815A", "#262A1C");
            r.EyeColor = "#C98F2E";
        }),
        Snake("Python", 3.5f, r =>
        {
            Constrictor(r);
            (r.Diamonds, r.StripeSize, r.StripeWild, r.MarkEdge) = (0.9f, 0.40f, 0.8f, 0.35f);
            Skin(r, "#B08B52", "#A98349", "#EADDB8", "#B99663", "#4A2F1C");
            r.EdgeColor = "#E8D9A6";
        }),
        Snake("Boa", 2.5f, r =>
        {
            Constrictor(r);
            (r.ChestDepth, r.ChestWidth, r.Diamonds, r.StripeSize, r.StripeWild, r.MarkEdge) = (0.190f, 0.195f, 0.55f, 0.32f, 0.3f, 0.25f);
            (r.TailTip, r.TailTipColor) = (0.20f, "#8E2F1E");
            Skin(r, "#B49A7C", "#A88D70", "#E5D8C0", "#BCA285", "#4E2C20");
            r.EdgeColor = "#E3D2B2";
        }),
        Snake("Anaconda", 6, r =>
        {
            Constrictor(r);
            (r.ChestDepth, r.ChestWidth, r.Swims, r.EyesHigh, r.TriangleBudget) = (0.250f, 0.280f, true, 0.6f, 1700);
            (r.Spots, r.SpotSize) = (0.70f, 0.24f);
            Skin(r, "#66683A", "#565A32", "#D3C37A", "#6E7040", "#1E1F14");
        }),
        Snake("Sea snake", 1.3f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness, r.Paddle, r.Swims) = (0.150f, 0.135f, 0.052f, 0.055f, 0.8f, true);
            (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize, r.Fangs, r.Coil, r.RearUp) = (0.066f, 0.056f, 0.046f, 0.013f, 0.018f, 0, 0.10f);
            (r.Stripes, r.StripeSize, r.StripeWild, r.BellyHeight, r.BackStripe) = (0.50f, 0.30f, 0.05f, 0, 0.6f);
            Skin(r, "#A9C6D9", "#8FB2CB", "#EAF1EE", "#E6E2B8", "#1A2029");
            (r.EyeColor, r.FaceMask, r.Mottle) = ("#15110E", 0.4f, 0.1f);
        }),
    ];

    private static AnimalRecipe Snake(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Snake, Size = size, TriangleBudget = 1500, Attack = AttackKind.Strike,
            ChestDepth = 0.15f, ChestWidth = 0.155f, NeckThickness = 0.058f, TailThickness = 0.042f, BodyLength = 2.2f, NeckLength = 0.5f, TailLength = 2.1f,
            Coil = 0.6f, RearUp = 0.25f, Waviness = 0.85f, Waves = 2,
            HeadSize = 0.080f, HeadFlat = 1.15f, MuzzleLength = 0.078f, MuzzleThickness = 0.052f, MuzzleTaper = 0.70f, SnoutWidth = 1.15f, Brow = 0.2f, Cheeks = 0.3f,
            EyeSize = 0.017f, EyesForward = 0.3f, EyesHigh = 0.25f, Pupil = 0, Fangs = 0.03f, TongueForked = true, TongueLength = 0.16f, TongueColor = "#1C1416",
            FurShare = 0, FurSway = 0, HornColor = "#C9B58E", EyeColor = "#8A5A1E", MouthColor = "#E3A8A2",
            BellyHeight = 0.30f, BackStripe = 0.5f, FaceMask = 0.25f, Mottle = 0.3f, Bib = 0,
        };
        change(r);
        return r;
    }

    /// <summary>Stout, with a head like an arrow, eyes like a cat's under a frown, and fangs that fold away.</summary>
    private static AnimalRecipe Viper(string name, float size, Action<AnimalRecipe> change) => Snake(name, size, r =>
    {
        (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness) = (0.200f, 0.215f, 0.062f, 0.044f);
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.105f, 1.35f, 0.088f, 0.062f, 0.74f, 1.20f, 0.9f);
        (r.EyeSize, r.Pupil, r.BrowRidge, r.Fangs, r.Waviness, r.Waves) = (0.024f, 0.95f, 0.9f, 0.080f, 0.75f, 1.8f);
        change(r);
    });

    /// <summary>Thick and strong: no poison, but a hug.</summary>
    private static void Constrictor(AnimalRecipe r)
    {
        (r.Attack, r.Fangs, r.Coil, r.RearUp, r.Waviness, r.Waves) = (AttackKind.Constrict, 0, 0.9f, 0.12f, 0.70f, 1.7f);
        (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailThickness) = (0.215f, 0.225f, 0.070f, 0.050f);
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.092f, 1.20f, 0.112f, 0.062f, 0.72f, 1.25f, 0.6f);
        (r.EyeSize, r.Pupil, r.EyeColor) = (0.018f, 0.9f, "#B98A3A");
    }

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string face, string marks) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor, r.StripeColor) = (coat, back, belly, face, marks);
}
