namespace BadWildlife.Core;

/// <summary>Spiders. Size is the leg span in metres; nothing stops you from adding a zero or two.</summary>
internal static class SpiderSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Spider("Tarantula", 0.16f, r =>
        {
            // Everything about it is thick and hairy.
            (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.FirstLegs, r.LastLegs) = (2.35f, 0.118f, 0.62f, 0.66f, 1.0f, 1.08f);
            (r.CarapaceWidth, r.CarapaceHeight, r.HeadHigh, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight) = (0.90f, 0.40f, 0.25f, 1.30f, 0.98f, 0.86f);
            (r.Jaws, r.SpiderFangs, r.Feelers, r.EyeSize, r.Spinnerets) = (1.35f, 1.1f, 1.15f, 0.026f, 0.9f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.FootColor, r.HornColor) = ("#5A4636", "#3A2A22", "#33261F", "#43332A", "#B07A4A", "#3A2C24");
            (r.FurShare, r.FurLength, r.FurLift, r.BodyFur, r.LegFur) = (0.36f, 0.20f, 0.45f, 0.75f, 0.55f);
            (r.TriangleBudget, r.Mottle, r.Leaf, r.Dangles) = (2600, 0.4f, 0, false);
        }),
        Spider("Wolf spider", 0.055f, r =>
        {
            // Runs its prey down: long strong legs, and two big eyes above four small ones.
            (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.LastLegs) = (2.55f, 0.078f, 0.56f, 0.68f, 1.18f);
            (r.CarapaceWidth, r.CarapaceHeight, r.HeadHigh, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight) = (0.74f, 0.42f, 0.55f, 1.12f, 0.74f, 0.64f);
            (r.BigEyes, r.EyeSize, r.Jaws) = (-0.9f, 0.036f, 1.05f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.StripeColor, r.BlazeColor) = ("#5B4632", "#8A7050", "#A08A6A", "#7A6044", "#3A2A1E", "#B89C74");
            (r.ShellBand, r.Leaf, r.LegRings, r.Mottle) = (0.6f, 0.62f, 0.6f, 0.4f);
            (r.FurShare, r.FurLength, r.BodyFur, r.LegFur, r.Dangles) = (0.20f, 0.11f, 0.5f, 0.35f, false);
        }),
        Spider("Jumping spider", 0.022f, r =>
        {
            // A little box with headlights.
            (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.FirstLegs, r.LastLegs) = (1.70f, 0.095f, 0.44f, 0.60f, 1.08f, 1.10f);
            (r.CarapaceWidth, r.CarapaceHeight, r.HeadHigh, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight, r.AbdomenPoint) = (0.80f, 0.60f, 1, 1.10f, 0.74f, 0.66f, 0.55f);
            (r.BigEyes, r.EyeSize, r.Jaws, r.Feelers, r.Attack) = (1, 0.055f, 0.95f, 0.70f, AttackKind.Pounce);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.StripeColor, r.BlazeColor, r.HornColor, r.EyeColor) = ("#3A3634", "#2C2928", "#4A4442", "#4A4340", "#F0EAE0", "#E6DFD2", "#2F8F74", "#1A1410");
            (r.LegRings, r.BackLine, r.Mottle, r.Leaf) = (0.65f, 0.35f, 0.3f, 0);
            (r.FurShare, r.FurLength, r.FurLift, r.BodyFur, r.LegFur, r.Dangles) = (0.17f, 0.13f, 0.5f, 0.6f, 0.4f, true);
        }),
        Spider("Black widow", 0.040f, r =>
        {
            // Polished black, thin legs and a ball with the warning underneath.
            (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.FirstLegs, r.LastLegs) = (3.30f, 0.052f, 0.78f, 0.60f, 1.22f, 1.10f);
            (r.CarapaceWidth, r.CarapaceHeight, r.HeadHigh, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight, r.AbdomenPoint, r.AbdomenTilt) = (0.74f, 0.36f, 0.15f, 1.55f, 1.42f, 1.40f, 0.22f, 14);
            (r.Jaws, r.SpiderFangs, r.Feelers, r.EyeSize) = (0.60f, 0.45f, 0.70f, 0.028f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.StripeColor, r.HornColor) = ("#15110F", "#0E0C0C", "#0E0C0C", "#171210", "#D3201A", "#1C1513");
            (r.Hourglass, r.Mottle, r.Leaf, r.Gloss, r.FurShare, r.Dangles) = (1, 0, 0, 1, 0, true);
        }),
        Spider("Garden spider", 0.045f, r =>
        {
            // The one in the middle of the round web, with a cross on its back.
            (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.FirstLegs, r.LastLegs) = (2.65f, 0.068f, 0.70f, 0.62f, 1.14f, 1.0f);
            (r.CarapaceWidth, r.CarapaceHeight, r.HeadHigh, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight, r.AbdomenPoint, r.AbdomenTilt) = (0.76f, 0.38f, 0.2f, 1.60f, 1.45f, 1.22f, 0.45f, 16);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.StripeColor, r.BlazeColor, r.HornColor) = ("#A07040", "#C07A38", "#6A4A30", "#C89A60", "#6A3A1C", "#F4ECD8", "#7A5030");
            (r.Leaf, r.PaleCross, r.LegRings, r.Mottle, r.Dangles) = (0.85f, 0.8f, 0.9f, 0.3f, true);
            (r.FurShare, r.FurLength, r.BodyFur, r.LegFur) = (0.10f, 0.08f, 0.2f, 0.5f);
        }),
        Spider("House spider", 0.075f, _ => { }),
    ];

    /// <summary>The house spider, mostly legs, that waits in the bath; the others start from it.</summary>
    private static AnimalRecipe Spider(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Spider, Size = size, TriangleBudget = 2000, Attack = AttackKind.Bite,
            LegLength = 4.10f, LegThickness = 0.052f, Stance = 0.70f, LegSpread = 0.66f, KneeArch = 1, FirstLegs = 1.12f, LastLegs = 1.06f,
            CarapaceWidth = 0.76f, CarapaceHeight = 0.36f, HeadHigh = 0.40f, AbdomenLength = 1.35f, AbdomenWidth = 0.86f, AbdomenHeight = 0.76f, AbdomenPoint = 0.40f, AbdomenTilt = 6, Spinnerets = 0.6f,
            Jaws = 0.95f, SpiderFangs = 0.7f, Feelers = 0.95f, EyeSize = 0.032f, BigEyes = 0,
            CoatColor = "#8A6C48", BackColor = "#6E573C", BellyColor = "#A89070", LegColor = "#8F7048", FootColor = "#5E4630", HornColor = "#5A3A26", StripeColor = "#D0B488", BlazeColor = "#C4A880", EyeColor = "#0C0806",
            BellyHeight = 0.30f, Leaf = 0.42f, Mottle = 0.35f, Dangles = true,
            FurShare = 0.12f, FurLength = 0.09f, FurLift = 0.4f, FurHang = 0, FurSway = 0, BodyFur = 0.35f, LegFur = 0.35f, NeckFur = 0, BellyFur = 0, BackFur = 0,
        };
        change(r);
        return r;
    }
}
