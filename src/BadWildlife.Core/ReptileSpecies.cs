namespace BadWildlife.Core;

/// <summary>Crocodiles and lizards. Size is the length of the trunk from hips to shoulders; a whole crocodile is three to four times that.</summary>
internal static class ReptileSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Crocodilian("Crocodile", 1.25f, _ => { }),
        Crocodilian("Alligator", 1.05f, r =>
        {
            // Broad and round where the crocodile is pointed, and its lower teeth disappear when the mouth shuts.
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.HeadFlat, r.Teeth) = (0.34f, 0.080f, 0.86f, 1.70f, 1.62f, 0.024f);
            (r.ChestWidth, r.HipWidth, r.TailLength) = (0.64f, 0.54f, 1.50f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor) = ("#3B3D36", "#26282A", "#B9AF90", "#34362F", "#33352F", "#1F2123");
            (r.EyeColor, r.Stripes, r.Mottle) = ("#A99A45", 0, 0.35f);
        }),
        Crocodilian("Gharial", 1.2f, r =>
        {
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Brow, r.Nostrils, r.Teeth) = (0.66f, 0.040f, 0.80f, 1.10f, 0.9f, 1.3f, 0.030f);
            (r.HeadSize, r.HeadFlat, r.ChestWidth, r.HipWidth, r.Scutes, r.TailLength) = (0.105f, 1.45f, 0.48f, 0.42f, 0.75f, 1.75f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor) = ("#7D7A58", "#5B5A45", "#D8CDA6", "#77734F", "#8A8560", "#4E4D3C");
        }),
        Crocodilian("Caiman", 0.45f, r =>
        {
            (r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.HeadSize, r.EyeSize) = (0.30f, 0.080f, 0.72f, 1.50f, 0.135f, 0.040f);
            (r.TailLength, r.Scutes, r.Teeth, r.TriangleBudget) = (1.45f, 1.2f, 0.022f, 2000);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.StripeColor) = ("#6F6A45", "#4A4934", "#D3C795", "#676241", "#77714B", "#3D3C2C", "#35331F");
            r.Stripes = 0.34f;
        }),
        Lizard("Lizard", 0.09f, _ => { }),
        Lizard("Iguana", 0.24f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength) = (0.42f, 0.38f, 0.40f, 0.34f, 0.17f, 0.56f);
            (r.TailLength, r.TailThickness, r.TailFlat, r.ThighSize, r.LegThickness, r.FootSize) = (2.55f, 0.135f, 0.75f, 0.100f, 0.040f, 0.072f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.150f, 0.80f, 0.105f, 0.098f, 0.66f, 0.85f, 0.75f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadAngle, r.EyeSize) = (0.24f, 28, 0.135f, 8, 0.027f);
            (r.Dewlap, r.SpikeSize, r.SpikeCount, r.SpikeNeck, r.SpikeTail, r.SpikeLean, r.SpikePlate) = (0.22f, 0.125f, 22, 0.8f, 0.55f, 34, 0.0f);
            (r.Claws, r.ToeLength, r.Attack, r.Swims, r.TongueForked, r.TriangleBudget) = (0.030f, 1.35f, AttackKind.Lash, true, false, 2200);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.StripeColor) = ("#6E9440", "#5B8038", "#A9B878", "#648A3B", "#8FAA62", "#B9C48A", "#3E4A2A");
            (r.EyeColor, r.Stripes, r.StripeSize, r.StripeWild) = ("#B8862E", 0.30f, 0.34f, 0.35f);
        }),
        Lizard("Komodo dragon", 0.80f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength) = (0.38f, 0.42f, 0.36f, 0.36f, 0.17f, 0.52f);
            (r.TailLength, r.TailThickness, r.TailFlat, r.ThighSize, r.LegThickness, r.FootSize) = (1.70f, 0.145f, 0.75f, 0.115f, 0.060f, 0.085f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.120f, 1.05f, 0.190f, 0.080f, 0.78f, 1.15f, 0.45f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadAngle, r.EyeSize) = (0.42f, 20, 0.128f, 8, 0.018f);
            (r.Claws, r.ToeLength, r.Swims, r.TongueForked, r.TongueLength, r.TongueColor) = (0.055f, 0.95f, true, true, 0.26f, "#D9A98A");
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor) = ("#6B6257", "#57504A", "#8F8471", "#625A50", "#7D7362");
            (r.EyeColor, r.Stripes, r.Mottle, r.TriangleBudget) = ("#2A1C10", 0, 0.45f, 2000);
        }),
        Lizard("Gecko", 0.055f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength, r.Sprawl) = (0.25f, 0.42f, 0.24f, 0.34f, 0.08f, 0.44f, 0.70f);
            (r.TailLength, r.TailThickness, r.TailFat, r.FootSize, r.ToeLength, r.ToePads) = (1.15f, 0.095f, 0.25f, 0.066f, 0.95f, 1);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.140f, 1.30f, 0.120f, 0.092f, 0.62f, 1.35f, 0.6f);
            (r.NeckLength, r.NeckThickness, r.EyeSize, r.EyesHigh, r.Pupil, r.Claws) = (0.17f, 0.105f, 0.056f, 0.25f, 0.95f, 0);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.StripeColor, r.EyeColor) = ("#7F93A3", "#6E8494", "#D5D8D2", "#7F93A3", "#8C9DAA", "#C25A2E", "#C9A24A");
            (r.Spots, r.SpotSize, r.Stripes) = (0.62f, 0.125f, 0);
        }),
        Lizard("Chameleon", 0.11f, r =>
        {
            (r.Gait, r.Attack, r.TongueLength, r.TongueColor) = (GaitKind.Creep, AttackKind.Tongue, 1.7f, "#C98A84");
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arch, r.BellyClear, r.LegLength, r.Sprawl) = (0.50f, 0.25f, 0.42f, 0.20f, 0.07f, 0.28f, 0.60f, 0.30f);
            (r.LegThickness, r.ThighSize, r.FootSize, r.Toes, r.ToeLength, r.Claws) = (0.030f, 0.050f, 0.050f, 2, 1.1f, 0);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailCurl) = (1.75f, 0.075f, 10, -860);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks, r.Casque) = (0.155f, 0.80f, 0.125f, 0.105f, 0.62f, 0.90f, 0.4f, 0.75f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadAngle, r.EyeSize, r.EyeBulge, r.Pupil) = (0.14f, 12, 0.140f, 2, 0.026f, 1, 0);
            (r.SpikeSize, r.SpikeCount, r.SpikeNeck, r.SpikeTail, r.SpikeLean) = (0.035f, 20, 0.1f, 0.25f, 15);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.StripeColor) = ("#2F9A6A", "#2A8C78", "#8FC79A", "#2F9A6A", "#3FA873", "#B8E0B0", "#B63A2C");
            (r.EyeColor, r.Stripes, r.StripeSize, r.StripeWild) = ("#17100A", 0.42f, 0.30f, 0.45f);
        }),
        Lizard("Bearded dragon", 0.17f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear) = (0.27f, 0.56f, 0.25f, 0.42f, 0.09f);
            (r.TailLength, r.TailThickness, r.ThighSize, r.LegThickness, r.FootSize) = (1.35f, 0.095f, 0.080f, 0.042f, 0.066f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks) = (0.150f, 1.30f, 0.095f, 0.100f, 0.62f, 1.30f, 1);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.EyeSize, r.Dewlap) = (0.16f, 26, 0.120f, 0.030f, 0.06f);
            (r.Thorns, r.Fringe, r.TriangleBudget) = (0.050f, 0.075f, 2000);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.StripeColor) = ("#C49A5E", "#A87C46", "#E9D9B4", "#BE9558", "#D3AE72", "#E3C48C", "#7E5730");
            (r.EyeColor, r.Stripes, r.StripeSize, r.StripeWild) = ("#B8762A", 0.30f, 0.30f, 0.5f);
        }),
        Lizard("Frilled lizard", 0.20f, r =>
        {
            (r.Attack, r.Frill, r.FrillColor, r.MouthColor) = (AttackKind.Threat, 0.50f, "#D8692C", "#E9B04A");
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength) = (0.30f, 0.32f, 0.27f, 0.27f, 0.17f, 0.58f);
            (r.TailLength, r.TailThickness, r.NeckLength, r.NeckAngle, r.NeckThickness) = (1.95f, 0.085f, 0.24f, 30, 0.100f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.EyeSize) = (0.132f, 0.98f, 0.135f, 0.088f, 0.58f, 0.026f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.StripeColor) = ("#96795A", "#7C6248", "#CDB994", "#8C7053", "#A98C68", "#584433");
            (r.Stripes, r.StripeSize, r.StripeWild) = (0.30f, 0.30f, 0.5f);
        }),
        Lizard("Skink", 0.24f, r =>
        {
            // A sausage on four short legs, with a tongue as blue as ink.
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength, r.Sprawl) = (0.27f, 0.34f, 0.27f, 0.30f, 0.035f, 0.24f, 0.70f);
            (r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength) = (0.032f, 0.048f, 0.042f, 0.75f);
            (r.TailLength, r.TailThickness, r.TailFat, r.NeckLength, r.NeckThickness, r.NeckAngle) = (0.80f, 0.115f, 0.15f, 0.13f, 0.120f, 8);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.SnoutWidth, r.Cheeks, r.EyeSize) = (0.128f, 1.20f, 0.105f, 0.092f, 1.20f, 0.6f, 0.019f);
            (r.TongueColor, r.TongueLength) = ("#2A4FB8", 0.18f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.StripeColor) = ("#B08A5C", "#9A764C", "#E0C9A0", "#4A382A", "#C2A070", "#4E3724");
            (r.Stripes, r.StripeSize, r.StripeWild) = (0.45f, 0.24f, 0.3f);
        }),
        Lizard("Thorny devil", 0.075f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.BellyClear, r.LegLength) = (0.36f, 0.62f, 0.30f, 0.44f, 0.12f, 0.42f);
            (r.TailLength, r.TailThickness, r.TailAngle, r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength) = (0.90f, 0.095f, -14, 0.046f, 0.070f, 0.055f, 0.6f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.EyeSize) = (0.115f, 1.05f, 0.055f, 0.075f, 0.65f, 0.024f);
            (r.Thorns, r.Fringe, r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl) = (0.150f, 0.110f, 0.16f, 0.040f, 38, 10, 20);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.StripeColor) = ("#D9A441", "#CF9436", "#E8D4A0", "#D09A3C", "#DDB058", "#EBCB82", "#E3BC6A", "#8A3F1E");
            (r.Net, r.PatchSize, r.Stripes, r.TriangleBudget, r.StrideLength) = (0, 0.3f, 0.42f, 2000, 0.8f);
            (r.StripeSize, r.StripeWild) = (0.34f, 0.7f);
        }),
    ];

    private static AnimalRecipe Lizard(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Reptile, Size = size, TriangleBudget = 1700, Attack = AttackKind.Bite,
            BodyLength = 1, ChestDepth = 0.27f, ChestWidth = 0.32f, WaistDepth = 0.26f, HipWidth = 0.28f, BellyClear = 0.09f,
            LegLength = 0.44f, Sprawl = 0.58f, LegThickness = 0.032f, ThighSize = 0.066f, Foot = FootKind.Paw, FootSize = 0.058f, Toes = 5, ToeLength = 1.35f, Claws = 0,
            NeckLength = 0.20f, NeckAngle = 20, NeckThickness = 0.108f, HeadAngle = 6,
            HeadSize = 0.122f, HeadFlat = 1.02f, MuzzleLength = 0.130f, MuzzleThickness = 0.082f, MuzzleTaper = 0.55f, SnoutWidth = 1.05f, Brow = 0.2f, Cheeks = 0.4f, EyeSize = 0.027f, EyesForward = 0.2f,
            TailLength = 2.0f, TailThickness = 0.092f, TailAngle = 14, TailCurl = 0,
            FurShare = 0, FurSway = 0,
            CoatColor = "#5E9B3A", BackColor = "#4B8231", BellyColor = "#DDD98F", LegColor = "#5F8F3C", MuzzleColor = "#5C93A8", SpikeColor = "#8FAE62", StripeColor = "#2C3A1E", EyeColor = "#8A5A1E", HornColor = "#3A3128",
            BellyHeight = 0.35f, BackStripe = 0.6f, SockHeight = 0.6f, FaceMask = 0.25f, Mottle = 0.4f, Bib = 0,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Crocodilian(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Reptile, Size = size, TriangleBudget = 2400, Attack = AttackKind.Snap, Swims = true,
            BodyLength = 1, ChestDepth = 0.36f, ChestWidth = 0.56f, WaistDepth = 0.34f, HipWidth = 0.48f, BellyClear = 0.13f,
            LegLength = 0.42f, Sprawl = 0.56f, LegThickness = 0.056f, ThighSize = 0.105f, Foot = FootKind.Paw, FootSize = 0.082f, Toes = 5, ToeLength = 0.80f, Claws = 0.035f,
            NeckLength = 0.24f, NeckAngle = 2, NeckThickness = 0.145f, HeadAngle = 0,
            HeadSize = 0.128f, HeadFlat = 1.55f, MuzzleLength = 0.42f, MuzzleThickness = 0.082f, MuzzleTaper = 0.55f, SnoutWidth = 1.45f, Brow = 0.45f, Cheeks = 0.55f, Nostrils = 0.8f, EyeSize = 0.027f, EyesHigh = 1, EyesForward = 0.3f, Pupil = 0.9f, Teeth = 0.034f, TongueLength = 0.04f,
            TailLength = 1.70f, TailThickness = 0.165f, TailFlat = 0.62f, TailAngle = 14, TailCurl = 0, Scutes = 1, ScuteRows = 4,
            FurShare = 0, FurSway = 0,
            CoatColor = "#6E6A48", BackColor = "#4C4A37", BellyColor = "#D2C69C", LegColor = "#666243", MuzzleColor = "#736E4C", SpikeColor = "#3E3C2D", StripeColor = "#3A3826", EyeColor = "#B79A3A", HornColor = "#2B2620", MouthColor = "#E0B79A", TongueColor = "#D9A08A",
            BellyHeight = 0.42f, BackStripe = 0.7f, SockHeight = 0.6f, FaceMask = 0.2f, Mottle = 0.5f, Bib = 0,
            Stripes = 0.24f, StripeSize = 0.36f, StripeWild = 0.5f,
        };
        change(r);
        return r;
    }
}
