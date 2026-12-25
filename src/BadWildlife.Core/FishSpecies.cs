namespace BadWildlife.Core;

/// <summary>Fish, sharks, rays and whales. Size is the length in metres; all other lengths are halves of the body, see Anatomy.</summary>
internal static class FishSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        // ---------------- small ones
        Fish("Clownfish", 0.11f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize) = (0.86f, 0.38f, 0.40f, 0.18f, 0.34f, 0.45f, 0.58f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.24f, 1.10f, 0.32f, 1, 0.24f, 0.34f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.44f, 0.38f, 20, 45);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize, r.MouthSize) = (0.62f, 0.44f, 0, 0.066f, 0.15f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.EdgeColor) = ("#F0701A", "#E55F12", "#F78A2C", "#F6F1E8", "#1A1412");
            (r.WingsColor, r.WingsTipColor, r.FinTips, r.EyeColor) = ("#F0701A", "#1A1412", 0.22f, "#1A1210");
            (r.Stripes, r.StripeSize, r.StripeWild, r.MarkEdge, r.BellyHeight, r.Mottle) = (0.25f, 0.62f, 0.12f, 0.22f, 0.15f, 0.05f);
        }),
        Fish("Goldfish", 0.16f, r =>
        {
            // Round as a coin purse, with a veil for a tail.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.Arch, r.HeadSize) = (0.98f, 0.66f, 0.42f, 0.24f, 0.24f, 0.06f, 0.54f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.42f, 0.70f, 0.36f, 0.85f, 0.34f, 0.40f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.40f, 0.28f, 40, 45);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize, r.MouthSize) = (1.25f, 1.05f, 0.62f, 0.064f, 0.12f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#F28A1C", "#E8650F", "#FBC04A", "#F79A34", "#FFD79A");
            (r.FinTips, r.EyeColor, r.BellyHeight, r.Gloss, r.PatchColor) = (0.45f, "#1C130C", 0.35f, 0.75f, "#F7EFE2");
        }),
        Fish("Angelfish", 0.15f, r =>
        {
            // A slice of a fish: all height, no width.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.HeadFlat) = (1.28f, 0.22f, 0.50f, 0.95f, 0.24f, 0.52f, 0.40f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.92f, 0.70f, 0.42f, 0.25f, 0.92f, 0.85f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.40f, 0.20f, 15, 55);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize, r.MouthSize) = (0.80f, 0.52f, 0.35f, 0.060f, 0.10f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#D9D6C6", "#B7AE8C", "#F0EEE4", "#1E1C1C", "#A9A596", "#6E6A60");
            (r.Stripes, r.StripeSize, r.StripeWild, r.FinTips, r.EyeColor, r.BackStripe) = (0.22f, 0.52f, 0.10f, 0.4f, "#C23A1E", 0.35f);
        }),
        Fish("Pufferfish", 0.30f, r =>
        {
            // A worried box that turns into a ball.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.HeadFlat, r.RearFull) = (0.68f, 0.68f, 0.36f, 0.10f, 0.18f, 0.60f, 1.15f, 0.15f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin) = (0.28f, 0.20f, 0.74f, 0.55f, 0.24f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.32f, 0.36f, 0, 45);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize, r.EyesHigh, r.EyeBack, r.MouthSize) = (0.42f, 0.36f, 0, 0.092f, 0.55f, 0.55f, 0.10f);
            (r.Puff, r.Thorns, r.Attack, r.Wriggle) = (0.75f, 0.085f, AttackKind.Threat, 0.15f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#C2A25A", "#8A6E36", "#F4F0E2", "#3A2C1A", "#CDB46E", "#E0CE96");
            (r.Spots, r.SpotSize, r.SpotsHigh, r.BellyHeight, r.SpikeColor, r.EyeColor) = (0.55f, 0.15f, 1, 0.42f, "#F0E8D0", "#4FA08A");
        }),
        Fish("Piranha", 0.28f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.HeadSize) = (0.98f, 0.30f, 0.42f, 0.10f, -0.10f, 0.20f, 0.56f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins, r.SecondDorsal) = (0.36f, 0.42f, 0.44f, 0.45f, 0.22f, 0.20f, 0.08f);
            (r.SideFin, r.SideFinWidth, r.TailSpan, r.TailFinLength, r.TailFork) = (0.30f, 0.18f, 0.80f, 0.36f, 0.55f);
            (r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyeBack) = (0.26f, 0.34f, 0.075f, 0.070f, 0.42f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#7E8890", "#3E4A54", "#D6421E", "#4A4F55", "#2A2D31");
            (r.BellyHeight, r.Spots, r.SpotSize, r.StripeColor, r.EyeColor, r.BackStripe) = (0.40f, 0.20f, 0.07f, "#B8C4CC", "#D8341A", 0.45f);
        }),
        // ---------------- the ones on hooks
        Fish("Salmon", 0.85f, r =>
        {
            (r.MouthSize, r.MouthLow, r.Teeth, r.SecondDorsal, r.Leaps) = (0.26f, 0.25f, 0.018f, 0.07f, true);
            (r.StripeColor, r.Spots, r.SpotSize, r.SpotsHigh) = ("#2E3438", 0.26f, 0.09f, 1);
        }),
        Fish("Pike", 1.0f, r =>
        {
            // A long ambush with a duck's bill.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat) = (0.34f, 0.23f, 0.48f, 0.62f, 0.14f, 0.55f, 0.56f, 1.15f);
            (r.MuzzleLength, r.MuzzleThickness, r.MouthSize, r.MouthLow, r.Teeth, r.EyesHigh, r.EyeBack) = (0.10f, 0.058f, 0.30f, 0.12f, 0.035f, 0.5f, 0.72f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.21f, 0.26f, 0.76f, 0.55f, 0.18f, 0.15f);
            (r.SideFin, r.SideFinWidth, r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize) = (0.20f, 0.14f, 0.44f, 0.28f, 0.55f, 0.032f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.EyeColor) = ("#6E7B3A", "#3E4A24", "#E6E0B8", "#A8813C", "#6A4A24", "#D8A82C");
            (r.Spots, r.SpotSize, r.StripeColor, r.BellyHeight) = (0.55f, 0.09f, "#C6CB86", 0.25f);
        }),
        Fish("Catfish", 1.3f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat) = (0.40f, 0.44f, 0.26f, 0.05f, -0.15f, 0.16f, 0.35f, 0.44f, 1.70f);
            (r.MouthSize, r.MouthLow, r.Barbels, r.EyeSize, r.EyesHigh, r.EyeBack, r.Wriggle) = (0.13f, 0.30f, 0.50f, 0.022f, 0.45f, 0.42f, 0.55f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.24f, 0.16f, 0.32f, 0.25f, 0.15f, 0.14f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.TailSpan, r.TailFinLength, r.TailFork) = (0.30f, 0.16f, 12, 0.44f, 0.28f, 0.15f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.EyeColor) = ("#5A5648", "#36352E", "#D8D0B8", "#4A463A", "#2F2D27", "#B8A45A");
            (r.BellyHeight, r.Gloss, r.Mottle, r.Leaps, r.PatchColor) = (0.32f, 0.85f, 0.7f, false, "#33322B");
        }),
        Fish("Koi", 0.70f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.Arch, r.HeadSize, r.HeadFlat) = (0.60f, 0.42f, 0.38f, 0.38f, 0.20f, 0.04f, 0.46f, 0.85f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.23f, 0.78f, 0.36f, 0.9f, 0.20f, 0.24f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.TailSpan, r.TailFinLength, r.TailFork) = (0.32f, 0.22f, 20, 0.72f, 0.44f, 0.60f);
            (r.Barbels, r.MouthSize, r.EyeSize) = (0.10f, 0.10f, 0.036f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.PatchColor) = ("#F3EEE4", "#EFE8DA", "#FBF8F2", "#F2ECE0", "#FFFFFF", "#D9421A");
            (r.Patches, r.PatchSize, r.BackStripe, r.Mottle, r.Gloss) = (0.46f, 0.36f, 0.1f, 0.05f, 0.75f);
        }),
        Fish("Tuna", 2.4f, r =>
        {
            // A torpedo that keeps its fins folded away.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.Wriggle) = (0.56f, 0.44f, 0.40f, 0.62f, 0.07f, 0.54f, 0.05f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.SecondDorsal, r.AnalFin, r.Finlets, r.BellyFins) = (0.22f, 0.44f, 0.31f, 0.55f, 0.24f, 0.26f, 1, 0.13f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.36f, 0.12f, 20, 58);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.EyeSize, r.MouthSize, r.MouthLow) = (0.86f, 0.34f, 1, 0.036f, 0.22f, 0.25f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#8C9AA6", "#16243C", "#E4E8EA", "#2A3448", "#E2B52C");
            (r.BackStripe, r.BellyHeight, r.Gloss, r.FinTips, r.Leaps) = (0.55f, 0.40f, 0.85f, 0.25f, true);
        }),
        Fish("Swordfish", 3.0f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.Wriggle) = (0.44f, 0.31f, 0.28f, 0.72f, 0.08f, 0.44f, 0.08f);
            (r.Sword, r.MouthSize, r.MouthLow, r.EyeSize, r.EyeBack) = (0.80f, 0.20f, 0.35f, 0.050f, 0.62f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.SecondDorsal, r.AnalFin) = (0.42f, 0.24f, 0.22f, 0.10f, 0.06f, 0.18f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.42f, 0.14f, 58, 45);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.Attack, r.Leaps) = (0.98f, 0.40f, 1, AttackKind.Slash, true);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.HornColor) = ("#6E6A6E", "#2E2C36", "#D8D2CC", "#34323C", "#24222A", "#3A3842");
            (r.BackStripe, r.BellyHeight, r.EyeColor) = (0.55f, 0.36f, "#1A2A4A");
        }),
        Fish("Sailfish", 2.8f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.Wriggle) = (0.36f, 0.22f, 0.28f, 0.66f, 0.08f, 0.44f, 0.12f);
            (r.Sword, r.MouthSize, r.MouthLow, r.EyeSize, r.EyeBack) = (0.42f, 0.22f, 0.35f, 0.034f, 0.62f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.SecondDorsal, r.AnalFin, r.BellyFins) = (0.56f, 1.15f, 0.20f, 0.80f, 0.06f, 0.10f, 0.46f);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.34f, 0.10f, 40, 58);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.Attack, r.Leaps) = (0.90f, 0.38f, 1, AttackKind.Slash, true);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor, r.HornColor) = ("#7E96A8", "#1C2F5C", "#E6EAEA", "#A8C0D0", "#24408A", "#1A2C60", "#2A3040");
            (r.BackStripe, r.BellyHeight, r.Stripes, r.StripeSize, r.StripeWild) = (0.55f, 0.38f, 0.16f, 0.16f, 0.25f);
        }),
        // ---------------- things under rocks and in the dark
        Fish("Moray eel", 1.5f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat, r.Wriggle) = (0.20f, 0.135f, 0.16f, 0.30f, 0.05f, 0.75f, 0.26f, 0.85f, 1);
            (r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack) = (0.155f, 0.42f, 0.022f, 0.016f, 0.45f, 0.30f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin) = (0.055f, 1.70f, 0.13f, 1, 0.045f);
            (r.SideFin, r.BellyFins, r.TailSpan, r.TailFinLength, r.TailFork, r.Gills, r.Leaps) = (0, 0, 0.09f, 0.10f, 0, 0, false);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#7E8A2E", "#5E6A22", "#A8AC50", "#3E4418", "#76822C", "#A8B04A");
            (r.Net, r.PatchSize, r.BellyHeight, r.EyeColor, r.Mottle, r.TriangleBudget) = (0, 0.12f, 0.3f, "#D8D29A", 0.7f, 1500);
        }),
        Fish("Anglerfish", 0.60f, r =>
        {
            // A mouth with a lamp.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.HeadSize, r.HeadFlat, r.RearFull) = (1.16f, 0.92f, 0.36f, 0, -0.05f, 0.24f, 0.82f, 0.95f, 0.1f);
            (r.MouthSize, r.MouthLow, r.Teeth, r.Lamp, r.EyeSize, r.EyesHigh, r.EyeBack) = (0.46f, 0.36f, 0.155f, 0.62f, 0.042f, 0.62f, 0.42f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.24f, 0.26f, 0.74f, 0.75f, 0.22f, 0);
            (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.TailSpan, r.TailFinLength, r.TailFork, r.Gills, r.Leaps) = (0.28f, 0.28f, 10, 0.62f, 0.52f, 0, 0, false);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.HornColor) = ("#3E302C", "#241C1C", "#54423A", "#4A3A36", "#6E5850", "#9CF2E0");
            (r.EyeColor, r.MouthColor, r.Gloss, r.Mottle, r.Wriggle) = ("#B8D8CC", "#6E2E34", 0.4f, 0.9f, 0.2f);
        }),
        // ---------------- sharks
        Shark("Great white shark", 5.0f, _ => { }),
        Shark("Hammerhead", 4.0f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.HeadFlat, r.HeadSize, r.NosePoint, r.NoseHeight) = (0.42f, 0.33f, 0.36f, 1.35f, 0.34f, 0.45f, 0.1f);
            (r.Hammer, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize) = (0.40f, 0.20f, 0.85f, 0.026f, 0.020f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SecondDorsal, r.TailLobe, r.TailSpan) = (0.44f, 0.27f, 0.34f, 0.10f, 0.36f, 0.72f);
            (r.CoatColor, r.BackColor, r.WingsColor, r.WingsTipColor, r.BellySharp, r.BellyHeight, r.Wriggle) = ("#8A8878", "#6A685A", "#75735F", "#5A5848", 0, 0.42f, 0.45f);
            r.Attack = AttackKind.Butt;
        }),
        Shark("Tiger shark", 4.2f, r =>
        {
            (r.NosePoint, r.HeadFlat, r.HeadSize, r.ChestDepth, r.Deepest, r.RearFull) = (0.12f, 1.25f, 0.46f, 0.46f, 0.32f, 0.10f);
            (r.CoatColor, r.BackColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#7E8C8C", "#54605F", "#323C3E", "#5F6C6C", "#475252");
            (r.Stripes, r.StripeSize, r.StripeWild, r.BellySharp, r.BellyHeight, r.TailLobe, r.Wriggle) = (0.30f, 0.17f, 0.45f, 0, 0.40f, 0.34f, 0.45f);
        }),
        Shark("Whale shark", 10, r =>
        {
            // The biggest fish there is, and it eats soup.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.HeadFlat, r.HeadSize, r.NosePoint, r.RearFull) = (0.42f, 0.44f, 0.30f, 1.70f, 0.42f, 0, 0.08f);
            (r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyeBack, r.EyesHigh) = (0.11f, 0.25f, 0, 0.014f, 0.40f, 0);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SecondDorsal, r.SideFin, r.SideFinWidth, r.TailSpan, r.TailLobe) = (0.22f, 0.24f, 0.48f, 0.09f, 0.42f, 0.19f, 0.80f, 0.28f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#4E6072", "#3A4A5C", "#E4E6E0", "#D8E0E2", "#40505F", "#36444F");
            (r.Spots, r.SpotSize, r.SpotsHigh, r.BellySharp, r.BellyHeight, r.Attack, r.Leaps, r.Wriggle, r.TriangleBudget) = (0.50f, 0.105f, 1, 0, 0.34f, AttackKind.Butt, false, 0.4f, 3000);
        }),
        // ---------------- rays
        Ray("Manta ray", 2.6f, r =>
        {
            (r.Disc, r.DiscPoint, r.DiscSharp, r.HeadFins, r.MouthSize, r.MouthLow, r.EyeSize, r.EyesHigh) = (1.42f, 0.52f, 1, 0.24f, 0.10f, 0.45f, 0.024f, 0.10f);
            (r.ChestDepth, r.ChestWidth, r.HeadFlat, r.NosePoint, r.TailFrom, r.Stalk, r.HeadSize) = (0.26f, 0.56f, 2.9f, 0, 0.62f, 0.030f, 0.30f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#262A33", "#1C2028", "#EDEEEC", "#262A33", "#14171D");
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.Leaps, r.Attack, r.PatchColor) = (0.07f, 0.09f, 0.565f, true, AttackKind.Butt, "#C8CCD0");
        }),
        Ray("Stingray", 1.6f, _ => { }),
        // ---------------- whales
        Whale("Dolphin", 2.5f, _ => { }),
        Whale("Orca", 7, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.Melon) = (0.56f, 0.52f, 0.36f, 0.20f, 0.13f, 0.44f, 0.12f);
            (r.MuzzleLength, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack) = (0, 0.24f, 0.42f, 0.034f, 0.014f, -0.12f, 0.52f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SideFin, r.SideFinWidth, r.SideFinSweep, r.SideFinDroop) = (0.58f, 0.30f, 0.40f, 0.42f, 0.27f, 35, 48);
            (r.CoatColor, r.BackColor, r.BellyColor, r.BlazeColor, r.WingsColor, r.WingsTipColor) = ("#15171B", "#101216", "#F4F5F4", "#8A9098", "#15171B", "#101216");
            (r.BellySharp, r.BellyHeight, r.EyePatch, r.Saddle, r.TailSpan) = (1, 0.24f, 1, 0.8f, 0.72f);
        }),
        Whale("Beluga", 4.2f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Melon, r.HeadSize, r.Stalk) = (0.50f, 0.48f, 0.42f, 0.45f, 0.65f, 0.36f, 0.12f);
            (r.MuzzleLength, r.MuzzleThickness, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize) = (0.03f, 0.075f, 0.14f, 0.35f, 0.012f, 0.013f);
            (r.DorsalFin, r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep, r.TailSpan) = (0, 0.26f, 0.20f, 35, 35, 0.56f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.BellySharp) = ("#EEF0EE", "#E2E6E6", "#F8F8F6", "#E6E9E8", "#C2C8CA", 0);
        }),
        Whale("Narwhal", 4.5f, r =>
        {
            // A unicorn, after an unfortunate incident with the sea.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Melon, r.HeadSize, r.Stalk) = (0.48f, 0.46f, 0.40f, 0.12f, 0.45f, 0.32f, 0.12f);
            (r.MuzzleLength, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.Tusk, r.Attack) = (0, 0.10f, 0.45f, 0, 0.012f, 1.15f, AttackKind.Slash);
            (r.DorsalFin, r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep, r.TailSpan) = (0, 0.22f, 0.16f, 35, 35, 0.54f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#A8AEB0", "#5E6568", "#ECEDE8", "#4A5054", "#6A7174", "#4A5054");
            (r.Spots, r.SpotSize, r.SpotsHigh, r.BellySharp, r.BellyHeight, r.BackStripe) = (0.55f, 0.12f, 0.9f, 0, 0.32f, 0.5f);
        }),
        Whale("Humpback whale", 14, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.HeadFlat, r.Melon) = (0.52f, 0.50f, 0.34f, 0.35f, 0.11f, 0.56f, 1.05f, 0);
            (r.MuzzleLength, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack, r.Grooves) = (0, 0.46f, 0.06f, 0, 0.011f, 0, 0.86f, 1);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SideFin, r.SideFinWidth, r.SideFinSweep, r.SideFinDroop) = (0.09f, 0.22f, 0.63f, 0.68f, 0.22f, 35, 30);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.Attack) = (0.86f, 0.30f, 0.8f, AttackKind.Lash);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.MouthColor) = ("#30363E", "#22272E", "#E0E2DE", "#30363E", "#22272E", "#B88A86");
            (r.BellySharp, r.BellyHeight) = (0.6f, 0.26f);
        }),
        Whale("Blue whale", 25, r =>
        {
            // The largest animal that has ever lived. The slider goes further.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.HeadSize, r.HeadFlat, r.Melon) = (0.36f, 0.36f, 0.32f, 0.30f, 0.09f, 0.50f, 1.35f, 0);
            (r.MuzzleLength, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack, r.Grooves) = (0, 0.40f, 0.04f, 0, 0.008f, 0, 0.84f, 1);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SideFin, r.SideFinWidth, r.SideFinSweep) = (0.045f, 0.11f, 0.74f, 0.30f, 0.10f, 45);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.Attack, r.Leaps) = (0.56f, 0.22f, 0.5f, AttackKind.Lash, false);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.PatchColor) = ("#6A8296", "#567082", "#A8B4B4", "#5E788C", "#4A6274", "#8CA2B0");
            (r.BellySharp, r.BellyHeight, r.Mottle, r.Patches, r.PatchSize) = (0, 0.25f, 0.9f, 0.18f, 0.12f);
        }),
        Whale("Sperm whale", 15, r =>
        {
            // One third of it is nose.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.HeadSize, r.HeadFlat, r.Melon) = (0.50f, 0.40f, 0.24f, 0, 0.06f, 0.13f, 0.66f, 0.72f, 0);
            (r.MuzzleLength, r.MouthSize, r.MouthLow, r.JawNarrow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack) = (0, 0.48f, 0.80f, 0.60f, 0.030f, 0.010f, -0.35f, 0.88f);
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.SideFin, r.SideFinWidth, r.SideFinDroop) = (0.07f, 0.30f, 0.62f, 0.24f, 0.18f, 40);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.Attack) = (0.74f, 0.30f, 0.45f, AttackKind.Butt);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.MouthColor) = ("#5A5654", "#4A4645", "#7E7A76", "#54504E", "#454140", "#E2D2CC");
            (r.BellySharp, r.BellyHeight, r.Mottle) = (0, 0.18f, 0.8f);
        }),
    ];

    /// <summary>A trout-shaped fish; the others start from it.</summary>
    private static AnimalRecipe Fish(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Fish, Size = size, TriangleBudget = 1400, FurShare = 0, Attack = AttackKind.Bite, Flops = true, Leaps = false,
            ChestDepth = 0.50f, ChestWidth = 0.28f, Deepest = 0.40f, NosePoint = 0.55f, Stalk = 0.17f, RearFull = 0.2f, HeadSize = 0.44f, HeadFlat = 0.60f, Wriggle = 0.35f,
            MuzzleLength = 0, MouthSize = 0.16f, MouthLow = 0.2f, EyeSize = 0.036f, EyesHigh = 0.30f, EyeBack = 0.45f, Gills = 1,
            DorsalFin = 0.21f, DorsalBase = 0.30f, DorsalPlace = 0.44f, DorsalFringe = 0.55f, AnalFin = 0.16f, BellyFins = 0.17f,
            SideFin = 0.26f, SideFinWidth = 0.15f, SideFinDroop = 30, SideFinSweep = 50, TailSpan = 0.62f, TailFinLength = 0.32f, TailFork = 0.45f,
            CoatColor = "#A9B2B8", BackColor = "#4A5A62", BellyColor = "#EEF0EE", WingsColor = "#7A858C", WingsTipColor = "#5C666C", EyeColor = "#C8B45A", MouthColor = "#C98A84", HornColor = "#4A4A50",
            BackStripe = 0.42f, BellyHeight = 0.38f, FaceMask = 0, SockHeight = 0, Bib = 0, Mottle = 0.25f, Gloss = 0.7f,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Shark(string name, float size, Action<AnimalRecipe> change) => Fish(name, size, r =>
    {
        (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat, r.Wriggle) = (0.52f, 0.44f, 0.38f, 0.85f, 0.05f, 0.11f, 0.15f, 0.48f, 0.92f, 0.25f);
        (r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack, r.Gills) = (0.34f, 0.62f, 0.042f, 0.022f, 0.20f, 0.42f, 5);
        (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.SecondDorsal, r.AnalFin, r.BellyFins) = (0.36f, 0.34f, 0.38f, 0, 0.055f, 0.06f, 0.13f);
        (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.52f, 0.24f, 28, 38);
        (r.TailSpan, r.TailFinLength, r.TailFork, r.TailLobe) = (0.80f, 0.34f, 0.85f, 0.12f);
        (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.EyeColor) = ("#76808A", "#5E6872", "#F0F1EE", "#69737D", "#4E5760", "#0C0C0E");
        (r.BellySharp, r.BellyHeight, r.Gloss, r.Mottle, r.TriangleBudget, r.Leaps, r.Flops) = (1, 0.40f, 0.35f, 0.25f, 2000, true, false);
        change(r);
    });

    private static AnimalRecipe Ray(string name, float size, Action<AnimalRecipe> change) => Fish(name, size, r =>
    {
        (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.HeadFlat, r.HeadSize, r.RearFull, r.Stalk, r.TailFrom, r.Wriggle) = (0.23f, 0.40f, 0.22f, 0.25f, 1.9f, 0.34f, 0.2f, 0.045f, 0.50f, 0.2f);
        (r.Disc, r.DiscFrom, r.DiscPoint, r.DiscSharp) = (0.62f, 0.03f, 0.48f, 0.18f);
        (r.EyeSize, r.EyesHigh, r.EyeBack, r.MouthSize, r.Gills) = (0.026f, 0.95f, 0.45f, 0, 5);
        (r.DorsalFin, r.AnalFin, r.BellyFins, r.SideFin, r.TailSpan, r.TailFinLength, r.TailFork) = (0, 0, 0, 0, 0.02f, 0.03f, 0);
        (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor, r.EyeColor) = ("#9A8458", "#8A7448", "#F2EEE4", "#3E78B8", "#9A8458", "#6E5C38", "#D8B45A");
        (r.BellySharp, r.BellyHeight, r.FinTips, r.Attack, r.Leaps, r.Flops, r.Gloss, r.TriangleBudget) = (0, 0.22f, 0.16f, AttackKind.Lash, false, false, 0.5f, 1600);
        change(r);
    });

    private static AnimalRecipe Whale(string name, float size, Action<AnimalRecipe> change) => Fish(name, size, r =>
    {
        (r.Flukes, r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat, r.Melon, r.Wriggle) = (true, 0.46f, 0.42f, 0.38f, 0.42f, 0.11f, 0.2f, 0.36f, 0.95f, 0.55f, 0.3f);
        (r.MuzzleLength, r.MuzzleThickness, r.MouthSize, r.MouthLow, r.Teeth, r.EyeSize, r.EyesHigh, r.EyeBack, r.Gills) = (0.14f, 0.050f, 0.16f, 0.40f, 0.016f, 0.017f, 0, 0.72f, 0);
        (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe, r.AnalFin, r.BellyFins) = (0.26f, 0.32f, 0.45f, 0, 0, 0);
        (r.SideFin, r.SideFinWidth, r.SideFinDroop, r.SideFinSweep) = (0.32f, 0.16f, 45, 48);
        (r.TailSpan, r.TailFinLength, r.TailFork) = (0.58f, 0.24f, 0.70f);
        (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor, r.EyeColor) = ("#7C8A96", "#4C5863", "#DDE2E4", "#4C5863", "#3E4852", "#0E0C0C");
        (r.BellyHeight, r.Gloss, r.Mottle, r.TriangleBudget, r.Leaps, r.Flops) = (0.34f, 0.6f, 0.15f, 1800, true, false);
        change(r);
    });
}
