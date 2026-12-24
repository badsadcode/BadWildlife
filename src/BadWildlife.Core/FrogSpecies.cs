namespace BadWildlife.Core;

/// <summary>Frogs and toads. Size is the length of the trunk from hips to shoulders; a whole sitting frog is about twice that.</summary>
internal static class FrogSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Frog("Frog", 0.045f, _ => { }),
        Frog("Bullfrog", 0.090f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.SitUp, r.Arms) = (0.60f, 1.02f, 0.50f, 0.80f, 21, 0.70f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth, r.EyeSize) = (0.345f, 1.42f, 0.24f, 0.21f, 1.75f, 0.088f);
            (r.LegLength, r.ThighSize, r.LegThickness, r.FootSize, r.VocalSac) = (1.42f, 0.195f, 0.100f, 0.150f, 0.9f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.FootColor, r.StripeColor) = ("#6C7A34", "#55602C", "#E3DDA8", "#66702F", "#7F9A3A", "#66702F", "#3A3F1E");
            (r.EyeColor, r.Patches, r.PatchSize, r.LegBars, r.EyeMask, r.TriangleBudget) = ("#B98A2E", 0.32f, 0.17f, 0.4f, 0, 1800);
        }),
        Frog("Toad", 0.060f, r =>
        {
            (r.Gait, r.SitUp, r.BellyClear) = (GaitKind.Stride, 27, 0.05f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arms) = (0.60f, 1.02f, 0.50f, 0.78f, 0.80f);
            (r.LegLength, r.ThighSize, r.LegThickness, r.ToeLength, r.Webbed) = (1.12f, 0.165f, 0.086f, 0.75f, 0);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth, r.EyeSize) = (0.305f, 1.34f, 0.17f, 0.20f, 1.55f, 0.092f);
            (r.Warts, r.VocalSac, r.Mottle, r.Swims) = (0.9f, 0.6f, 0.9f, true);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.FootColor, r.SpikeColor, r.StripeColor) = ("#8A6F4C", "#735A3E", "#D9CBA6", "#836A49", "#8F7552", "#8F7552", "#6A4F36", "#4A3726");
            (r.EyeColor, r.Patches, r.PatchSize, r.LegBars, r.EyeMask) = ("#C77A2A", 0.22f, 0.15f, 0.35f, 0);
        }),
        Frog("Tree frog", 0.030f, r =>
        {
            // Slim, all legs and eyes.
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.SitUp, r.BellyClear) = (0.48f, 0.74f, 0.37f, 0.50f, 25, 0.10f);
            (r.LegLength, r.ThighSize, r.LegThickness, r.Arms, r.FootSize) = (1.55f, 0.110f, 0.055f, 0.82f, 0.120f);
            (r.ToeLength, r.ToePads, r.Webbed) = (1.10f, 1, 0.4f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth) = (0.300f, 1.28f, 0.20f, 0.17f, 1.45f);
            (r.EyeSize, r.EyesHigh, r.EyeBulge, r.Pupil, r.EyeColor) = (0.135f, 0.80f, 0.35f, 0.9f, "#D0201A");
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.FootColor) = ("#4FB531", "#3FA32A", "#EFEBD2", "#4DB033", "#58BC3A", "#E9772A");
            (r.Flank, r.FlankColor, r.Patches, r.LegBars, r.EyeMask, r.Mottle, r.BellyHeight, r.VocalSac) = (1, "#2F4FA8", 0, 0, 0, 0.1f, 0.18f, 0.5f);
        }),
        Frog("Poison dart frog", 0.022f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.SitUp, r.BellyClear, r.Arch) = (0.50f, 0.70f, 0.42f, 0.50f, 32, 0.12f, 0.05f);
            (r.LegLength, r.ThighSize, r.LegThickness, r.Arms, r.FootSize, r.ToeLength, r.ToePads, r.Webbed) = (1.22f, 0.115f, 0.062f, 0.90f, 0.100f, 1.0f, 0.6f, 0);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth, r.EyeSize, r.EyesHigh) = (0.275f, 1.16f, 0.17f, 0.17f, 1.30f, 0.092f, 0.60f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.FootColor, r.StripeColor) = ("#2E7BD6", "#2A78DC", "#1E4FB0", "#1A3F9A", "#3A8AE0", "#1A3F9A", "#0B1020");
            (r.EyeColor, r.Spots, r.SpotSize, r.Patches, r.LegBars, r.EyeMask, r.Mottle, r.BellyHeight, r.VocalSac) = ("#0B0A0C", 0.72f, 0.20f, 0, 0, 0, 0.05f, 0.15f, 0.35f);
        }),
        Frog("Horned frog", 0.075f, r =>
        {
            // Half of it is mouth.
            (r.Attack, r.SitUp, r.BellyClear) = (AttackKind.Bite, 14, 0.03f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arms) = (0.74f, 1.30f, 0.62f, 1.05f, 0.62f);
            (r.LegLength, r.ThighSize, r.LegThickness, r.FootSize, r.ToeLength, r.Webbed) = (0.98f, 0.175f, 0.092f, 0.150f, 0.70f, 0);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.430f, 1.50f, 0.15f, 0.29f, 0.85f, 1.70f, 0.9f);
            (r.EyeSize, r.EyesHigh, r.Teeth, r.TongueLength) = (0.080f, 0.95f, 0.030f, 0.3f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornSet) = (0.20f, 0.075f, 24, 0, -0.5f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.FootColor, r.StripeColor, r.HornColor) = ("#5FA03A", "#4F9032", "#E9E2C0", "#6E9A3E", "#76AE48", "#A88E50", "#5E2F20", "#6FA844");
            (r.Patches, r.PatchSize, r.LegBars, r.EyeMask, r.VocalSac, r.TriangleBudget) = (0.40f, 0.26f, 0.45f, 0, 0.8f, 1800);
        }),
    ];

    /// <summary>A common frog; the others start from it.</summary>
    private static AnimalRecipe Frog(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Frog, Size = size, TriangleBudget = 1600, Gait = GaitKind.Hop, Attack = AttackKind.Tongue, Swims = true,
            BodyLength = 1, SitUp = 27, BellyClear = 0.06f, ChestDepth = 0.58f, ChestWidth = 0.90f, WaistDepth = 0.48f, HipWidth = 0.66f, Arch = 0.02f,
            LegLength = 1.45f, ThighSize = 0.185f, LegThickness = 0.080f, Arms = 0.76f, Foot = FootKind.Paw, FootSize = 0.130f, Toes = 5, ToeLength = 1.15f, Webbed = 1, Claws = 0,
            HeadSize = 0.300f, HeadFlat = 1.26f, HeadAngle = 4, MuzzleLength = 0.27f, MuzzleThickness = 0.18f, MuzzleTaper = 0.72f, SnoutWidth = 1.40f, Brow = 0.2f, Cheeks = 0.5f, Nostrils = 0,
            EyeSize = 0.098f, EyesForward = 0.35f, EyesHigh = 1, EyeBulge = 0.2f, Pupil = -0.7f, TongueLength = 1.0f, VocalSac = 0.55f,
            TailLength = 0.20f, TailThickness = 0.15f,
            FurShare = 0, FurSway = 0,
            CoatColor = "#8C7A3C", BackColor = "#7C6A33", BellyColor = "#EDE4C0", LegColor = "#8A7639", MuzzleColor = "#93813F", FootColor = "#8A7639", StripeColor = "#3E2A18", SpikeColor = "#6E5A33", EyeColor = "#C49A32", HornColor = "#5A4A2E", MouthColor = "#E3A8A0", TongueColor = "#D9828A",
            BellyHeight = 0.28f, BackStripe = 0.5f, SockHeight = 1, FaceMask = 0, Mottle = 0.35f, Bib = 0,
            Patches = 0.26f, PatchSize = 0.16f, LegBars = 0.45f, EyeMask = 0.7f,
        };
        change(r);
        return r;
    }
}
