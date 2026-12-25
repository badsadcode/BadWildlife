namespace BadWildlife.Core;

/// <summary>Dinosaurs. Size is the height of the hips; a whole tyrannosaur is three and a half times as long as that, a diplodocus six times.</summary>
internal static class DinoSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Hunter("T. rex", 3.4f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks, r.Brow) = (0.118f, 0.98f, 0.215f, 0.094f, 0.78f, 0.88f, 0.75f, 0.10f);
            (r.Teeth, r.EyeSize, r.EyesForward) = (0.046f, 0.015f, 0.6f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.42f, 34, 34, 0.125f);
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Barrel) = (0.70f, 0.46f, 0.38f, 0.40f, 0.30f, 0.35f);
            (r.TailLength, r.TailThickness, r.ThighSize, r.LegThickness, r.FootSize) = (1.75f, 0.180f, 0.205f, 0.066f, 0.115f);
            (r.ArmLength, r.ArmThickness, r.HandFingers, r.HandClaws) = (0.24f, 0.026f, 2, 0.028f);
            (r.Gait, r.TriangleBudget, r.Stripes, r.StripeSize, r.StripeWild) = (GaitKind.Amble, 2400, 0.22f, 0.24f, 0.6f);
            Skin(r, "#6E5D42", "#443828", "#CDBB90", "#65563E", "#766549");
        }),
        Hunter("Allosaurus", 2.2f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth) = (0.098f, 0.80f, 0.215f, 0.078f, 0.72f, 0.78f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornSet) = (0.105f, 0.032f, 12, -10, -0.7f);
            (r.ArmLength, r.ArmThickness, r.HandClaws) = (0.42f, 0.034f, 0.070f);
            Skin(r, "#8C6A45", "#5C4330", "#D9C49A", "#7E6040", "#96734C");
            (r.Stripes, r.StripeSize, r.StripeColor, r.HornColor) = (0.36f, 0.26f, "#3A2A20", "#4A3024");
        }),
        Hunter("Carnotaurus", 2.3f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Brow) = (0.108f, 0.85f, 0.130f, 0.096f, 0.86f, 0.80f, 0.2f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornSet) = (0.200f, 0.040f, 46, -12, -0.35f);
            (r.ArmLength, r.ArmThickness, r.HandFingers, r.HandClaws, r.Teeth) = (0.15f, 0.022f, 3, 0.012f, 0.030f);
            (r.NeckLength, r.NeckAngle, r.TailLength, r.Thorns, r.StrideLength) = (0.48f, 36, 1.95f, 0.018f, 1.1f);
            Skin(r, "#8E4636", "#5A2C26", "#D6B090", "#78392C", "#9A5644");
            (r.SpikeColor, r.HornColor, r.StripeColor, r.Spots, r.SpotSize) = ("#4A221C", "#6A5A4A", "#4A221C", 0.42f, 0.14f);
        }),
        Hunter("Spinosaurus", 2.7f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Brow, r.Nostrils) = (0.085f, 0.80f, 0.330f, 0.054f, 0.86f, 0.85f, 0.8f, 0.8f);
            (r.Teeth, r.EyesHigh, r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.034f, 0.5f, 0.62f, 28, 45, 0.092f);
            (r.BodyLength, r.ChestDepth, r.Barrel, r.TailLength, r.TailFlat, r.TailThickness) = (0.92f, 0.48f, 0.5f, 2.15f, 0.60f, 0.190f);
            (r.HockHeight, r.ArmLength, r.ArmThickness, r.HandClaws) = (0.27f, 0.50f, 0.042f, 0.110f);
            (r.Sail, r.SpikeNeck, r.SpikeTail, r.SpikeLean, r.TriangleBudget, r.Gait) = (0.66f, 0.12f, 0.30f, 4, 2400, GaitKind.Amble);
            Skin(r, "#6C7462", "#4B5348", "#CFC6A2", "#626A58", "#79806B");
            (r.SpikeColor, r.Stripes, r.StripeSize, r.StripeColor) = ("#94503A", 0.32f, 0.22f, "#33392F");
        }),
        Hunter("Dilophosaurus", 1.35f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Teeth, r.EyeSize) = (0.090f, 0.76f, 0.190f, 0.062f, 0.70f, 0.75f, 0.026f, 0.019f);
            (r.CrestPair, r.FrillColor) = (0.150f, "#D8552C");
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.62f, 40, 44, 0.070f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.TailLength, r.TailThickness) = (0.36f, 0.26f, 0.31f, 0.23f, 2.05f, 0.130f);
            (r.ThighSize, r.LegThickness, r.ArmLength, r.ArmThickness, r.HandClaws) = (0.165f, 0.047f, 0.42f, 0.028f, 0.048f);
            Skin(r, "#6F7F4A", "#4A5A34", "#DDD3A4", "#657444", "#7F8F58");
            (r.Stripes, r.StripeSize, r.StripeColor) = (0.40f, 0.20f, "#2F3A22");
        }),
        Raptor("Velociraptor", 0.55f, _ => { }),
        Raptor("Utahraptor", 1.5f, r =>
        {
            (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.Teeth, r.EyeSize) = (0.092f, 0.180f, 0.062f, 0.026f, 0.017f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.ThighSize, r.LegThickness, r.NeckThickness) = (0.42f, 0.32f, 0.36f, 0.27f, 0.185f, 0.056f, 0.090f);
            (r.Sickle, r.Plumes, r.ArmThickness) = (0.120f, 0.60f, 0.036f);
            Skin(r, "#3E4248", "#24272C", "#A8A296", "#5B5650", "#50545A");
            (r.WingsColor, r.WingsTipColor, r.StripeColor, r.EyeColor) = ("#2B2E33", "#C9C2B0", "#17191C", "#D9A02E");
        }),
        Raptor("Compsognathus", 0.24f, r =>
        {
            (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize, r.Teeth) = (0.098f, 0.130f, 0.050f, 0.026f, 0.020f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.TailLength, r.TailThickness) = (0.66f, 48, 52, 0.052f, 2.20f, 0.095f);
            (r.Sickle, r.Plumes, r.FurShare, r.ArmLength, r.HandFingers, r.HandClaws) = (0, 0, 0, 0.36f, 3, 0.03f);
            (r.HockHeight, r.Attack, r.TriangleBudget) = (0.40f, AttackKind.Bite, 1500);
            Skin(r, "#7A8050", "#535838", "#DED8B0", "#70764A", "#888E5C");
            (r.Stripes, r.StripeSize, r.StripeColor) = (0.38f, 0.17f, "#33401C");
        }),
        Raptor("Gallimimus", 1.9f, r =>
        {
            // An ostrich that has not heard about wings yet.
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.EyeSize, r.Teeth, r.HornBeak) = (0.062f, 0.80f, 0.120f, 0.034f, 0.72f, 0.95f, 0.018f, 0, 0.55f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.80f, 54, 40, 0.046f);
            (r.HockHeight, r.HockBack, r.LegThickness, r.ThighSize, r.StrideLength) = (0.42f, 0.13f, 0.044f, 0.165f, 1.15f);
            (r.ArmLength, r.ArmThickness, r.HandClaws, r.Sickle, r.Plumes, r.Attack) = (0.52f, 0.026f, 0.060f, 0, 0.55f, AttackKind.Kick);
            (r.TailLength, r.FurShare, r.FurLength) = (1.45f, 0.20f, 0.07f);
            Skin(r, "#B08B5C", "#7E5E3E", "#E6D7B6", "#C2A67C", "#C49A72");
            (r.WingsColor, r.WingsTipColor, r.HornColor, r.Stripes) = ("#8A6844", "#3C2C20", "#4A4038", 0);
        }),
        Raptor("Oviraptor", 0.85f, r =>
        {
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Teeth, r.HornBeak, r.Casque, r.EyeSize) = (0.082f, 0.80f, 0.050f, 0.062f, 0.72f, 0.80f, 0, 1, 0.75f, 0.022f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.62f, 50, 48, 0.055f);
            (r.TailLength, r.Sickle, r.Plumes, r.HandClaws, r.Attack) = (1.05f, 0, 1.0f, 0.060f, AttackKind.Kick);
            Skin(r, "#3F7C86", "#2B5560", "#D9D2B0", "#9A8A5C", "#C9803A");
            (r.WingsColor, r.WingsTipColor, r.HornColor, r.Stripes, r.EyeColor) = ("#2F6470", "#D9793A", "#D9B45A", 0, "#C9431E");
        }),
        Raptor("Therizinosaurus", 3.0f, r =>
        {
            // Scythes as long as an arm, a pot belly, and all of it for eating leaves.
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Teeth, r.HornBeak, r.EyeSize) = (0.056f, 0.85f, 0.085f, 0.036f, 0.75f, 0, 0.6f, 0.011f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.Posture) = (0.95f, 58, 30, 0.050f, 34);
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Barrel) = (0.68f, 0.44f, 0.42f, 0.48f, 0.46f, 0.75f);
            (r.TailLength, r.TailThickness, r.LegThickness, r.ThighSize, r.HockHeight, r.FootSize) = (0.95f, 0.150f, 0.070f, 0.200f, 0.20f, 0.110f);
            (r.ArmLength, r.ArmThickness, r.HandClaws, r.Sickle, r.Plumes) = (0.80f, 0.045f, 0.300f, 0, 0.55f);
            (r.Attack, r.Gait, r.FurShare, r.FurLength, r.TriangleBudget) = (AttackKind.Swipe, GaitKind.Amble, 0.20f, 0.09f, 2600);
            Skin(r, "#6E5A44", "#4A3A2C", "#C7B08A", "#7E6A52", "#8C745A");
            (r.WingsColor, r.WingsTipColor, r.HornColor, r.Stripes) = ("#54422F", "#C29A5A", "#C8BC9E", 0);
        }),
        Hunter("Pachycephalosaurus", 1.3f, r =>
        {
            // A crash helmet with a dinosaur under it.
            (r.HeadSize, r.HeadFlat, r.HeadDome, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Teeth, r.HornBeak, r.EyeSize) = (0.098f, 0.95f, 1, 0.090f, 0.060f, 0.66f, 0.85f, 0, 0.35f, 0.020f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.42f, 44, 30, 0.080f);
            (r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Barrel, r.Posture) = (0.36f, 0.32f, 0.40f, 0.34f, 0.55f, 12);
            (r.ArmLength, r.ArmThickness, r.HandClaws, r.HandFingers, r.Claws, r.TailLength, r.Attack) = (0.32f, 0.026f, 0.020f, 4, 0.03f, 1.55f, AttackKind.Butt);
            Skin(r, "#8A7A50", "#5F5338", "#E0D4AC", "#7E6F48", "#94845A");
            (r.FaceMask, r.HornColor, r.Spots, r.SpotSize, r.StripeColor) = (0.10f, "#C9B384", 0.42f, 0.13f, "#4A3F28");
            r.FrillColor = "#A85A3A";
        }),
        Titan("Triceratops", 2.3f, r =>
        {
            Horned(r);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl, r.HornSet) = (0.42f, 0.044f, 20, -48, -14, -0.55f);
            (r.NoseHorn, r.Shield, r.ShieldWidth) = (0.085f, 0.34f, 1.10f);
            Skin(r, "#7C6E58", "#5A4E40", "#CDBE9A", "#6F624F", "#8A7A62");
            r.FrillColor = "#A8683E";
        }),
        Titan("Styracosaurus", 1.8f, r =>
        {
            Horned(r);
            (r.HornLength, r.NoseHorn, r.Shield, r.ShieldSpikes, r.ShieldWidth) = (0, 0.30f, 0.26f, 0.34f, 0.92f);
            Skin(r, "#8E5F3E", "#5E3E2C", "#DCC29A", "#7E5438", "#9C6C48");
            (r.FrillColor, r.Stripes, r.StripeSize, r.StripeColor) = ("#C24A2C", 0.28f, 0.26f, "#3E281C");
        }),
        Titan("Protoceratops", 0.65f, r =>
        {
            Horned(r);
            (r.HornLength, r.NoseHorn, r.Shield, r.ShieldWidth, r.HeadSize, r.EyeSize) = (0, 0, 0.30f, 0.95f, 0.130f, 0.027f);
            (r.LegThickness, r.ThighSize, r.TailLength, r.TriangleBudget, r.Gait) = (0.062f, 0.165f, 1.15f, 1700, GaitKind.Stride);
            Skin(r, "#B8925E", "#8A6A42", "#EADBB4", "#AA8656", "#C6A06C");
            (r.FrillColor, r.Spots, r.SpotSize, r.StripeColor) = ("#C9723E", 0.45f, 0.12f, "#6E5030");
        }),
        Titan("Stegosaurus", 2.5f, r =>
        {
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arch, r.Posture, r.Barrel) = (0.92f, 0.44f, 0.34f, 0.52f, 0.40f, 0.10f, -17, 0.40f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.HornBeak, r.EyeSize) = (0.052f, 0.85f, 0.110f, 0.034f, 0.72f, 0.90f, 0.35f, 0.011f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.50f, -4, 30, 0.062f, 18);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailCurl) = (1.45f, 0.170f, 6, 26);
            (r.SpikeSize, r.SpikeCount, r.SpikeRows, r.SpikePlate, r.SpikeNeck, r.SpikeTail, r.SpikeLean, r.TailSpikes) = (0.36f, 9, 2, 1, 0.75f, 0.75f, 6, 0.26f);
            (r.HockHeight, r.KneeBend, r.Attack) = (0.17f, 0.14f, AttackKind.Lash);
            Skin(r, "#6E7A48", "#4C5634", "#D6CC9C", "#646F42", "#7E8A56");
            (r.SpikeColor, r.HornColor, r.Mottle) = ("#9C5638", "#C9BC98", 0.5f);
        }),
        Titan("Kentrosaurus", 1.4f, r =>
        {
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arch, r.Posture, r.Barrel) = (0.90f, 0.42f, 0.34f, 0.48f, 0.38f, 0.06f, -18, 0.40f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.HornBeak, r.EyeSize) = (0.058f, 0.85f, 0.115f, 0.036f, 0.72f, 0.35f, 0.013f);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.52f, 2, 30, 0.064f, 16);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailCurl) = (1.60f, 0.160f, 6, 24);
            (r.SpikeSize, r.SpikeCount, r.SpikeRows, r.SpikePlate, r.SpikeNeck, r.SpikeTail, r.SpikeLean, r.TailSpikes) = (0.34f, 10, 2, 0.12f, 0.7f, 0.9f, 26, 0.32f);
            (r.HockHeight, r.KneeBend, r.Attack, r.Fringe) = (0.17f, 0.14f, AttackKind.Lash, 0);
            Skin(r, "#8A6A44", "#5F4830", "#DCC79C", "#7E6040", "#96764E");
            (r.SpikeColor, r.HornColor, r.Stripes, r.StripeColor) = ("#D9C08C", "#C9BC98", 0.26f, "#3E2E1E");
        }),
        Titan("Ankylosaurus", 1.6f, r =>
        {
            // A coffee table that hits back.
            (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Posture, r.Barrel) = (1.25f, 0.52f, 0.80f, 0.56f, 0.86f, -4, 0.35f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.HornBeak, r.EyeSize) = (0.112f, 1.30f, 0.100f, 0.074f, 0.80f, 1.20f, 0.30f, 0.016f);
            (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornSet, r.HornPairs) = (0.130f, 0.048f, 72, 45, 0.1f, 2);
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.30f, 0, 10, 0.130f, 12);
            (r.TailLength, r.TailThickness, r.TailAngle, r.TailClub, r.HockHeight, r.LegThickness) = (1.50f, 0.170f, 12, 0.150f, 0.18f, 0.090f);
            (r.Scutes, r.ScuteRows, r.Fringe, r.Attack, r.FrontSplay, r.TriangleBudget) = (1.5f, 6, 0.150f, AttackKind.Lash, 0.5f, 2600);
            Skin(r, "#7A6A50", "#5A4C3A", "#C9B78E", "#6C5E48", "#86765A");
            (r.SpikeColor, r.HornColor) = ("#A8977A", "#BBAA88");
        }),
        Titan("Parasaurolophus", 2.6f, r =>
        {
            Duckbill(r);
            r.CrestTube = 0.46f;
            Skin(r, "#6A8258", "#47593C", "#DDD2A6", "#60774F", "#7A9268");
            (r.FrillColor, r.Stripes, r.StripeSize, r.StripeColor) = ("#C4512E", 0.32f, 0.22f, "#33422A");
        }),
        Titan("Corythosaurus", 2.5f, r =>
        {
            Duckbill(r);
            (r.Casque, r.MuzzleLength) = (1.15f, 0.150f);
            Skin(r, "#A87A4A", "#74522F", "#E6D3A6", "#9A6E42", "#B88A58");
            (r.Stripes, r.StripeSize, r.StripeColor) = (0.34f, 0.24f, "#4E341E");
        }),
        Titan("Iguanodon", 2.6f, r =>
        {
            Duckbill(r);
            (r.ThumbSpike, r.FrontStrength, r.MuzzleLength, r.SnoutWidth, r.MuzzleThickness, r.Attack) = (0.110f, 0.85f, 0.170f, 0.85f, 0.056f, AttackKind.Stomp);
            Skin(r, "#77784C", "#525334", "#D9CFA2", "#6C6D45", "#868758");
            (r.Spots, r.SpotSize, r.StripeColor) = (0.35f, 0.16f, "#3E3F26");
        }),
        LongNeck("Brachiosaurus", 4.3f, r =>
        {
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.Posture, r.TailLength, r.TailAngle) = (2.15f, 56, 26, 20, 1.55f, 22);
            (r.HeadSize, r.HeadDome, r.MuzzleLength, r.HeadAngle, r.WristHeight) = (0.052f, 0.7f, 0.085f, 14, 0.26f);
            Skin(r, "#7E8A84", "#5C6864", "#CFCBB4", "#74807A", "#8C9890");
        }),
        LongNeck("Diplodocus", 3.6f, r =>
        {
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.Posture) = (1.95f, 20, 18, 0.052f, -5);
            (r.TailLength, r.TailThickness, r.TailAngle, r.Attack, r.HeadSize) = (3.60f, 0.190f, 8, AttackKind.Lash, 0.042f);
            (r.SpikeSize, r.SpikeCount, r.SpikeNeck, r.SpikeTail, r.SpikePlate) = (0.055f, 30, 0.9f, 0.55f, 0.25f);
            Skin(r, "#8E7C5E", "#655740", "#DACBA2", "#84735A", "#9C8A6C");
            (r.SpikeColor, r.Stripes, r.StripeSize, r.StripeColor) = ("#4E4232", 0.26f, 0.34f, "#4A3E2E");
        }),
        LongNeck("Apatosaurus", 3.9f, r =>
        {
            (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.TailLength) = (1.65f, 30, 24, 0.080f, 2.70f);
            (r.LegThickness, r.ChestDepth, r.WaistDepth, r.ChestWidth, r.HipWidth, r.Barrel) = (0.120f, 0.52f, 0.52f, 0.48f, 0.46f, 0.60f);
        }),
    ];

    /// <summary>Beak, big head held low, column legs and a short tail.</summary>
    private static void Horned(AnimalRecipe r)
    {
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Posture, r.Barrel, r.Arch) = (0.96f, 0.56f, 0.52f, 0.52f, 0.48f, -6, 0.45f, 0.05f);
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Cheeks, r.Brow, r.HornBeak, r.EyeSize) = (0.135f, 0.98f, 0.180f, 0.098f, 0.56f, 0.66f, 0.7f, 0.3f, 0.9f, 0.018f);
        (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.30f, 6, 10, 0.150f, 20);
        (r.TailLength, r.TailThickness, r.TailAngle, r.FrontSplay, r.Attack, r.Gait, r.TriangleBudget) = (0.95f, 0.150f, 22, 0.45f, AttackKind.Butt, GaitKind.Stride, 2400);
    }

    /// <summary>A broad flat bill, a deep stiff tail and forelegs like walking sticks.</summary>
    private static void Duckbill(AnimalRecipe r)
    {
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Posture, r.Barrel, r.Arch) = (0.84f, 0.42f, 0.36f, 0.48f, 0.38f, -12, 0.45f, 0.03f);
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Brow, r.HornBeak, r.EyeSize, r.Cheeks) = (0.082f, 0.82f, 0.175f, 0.048f, 0.95f, 1.15f, 0.7f, 0.25f, 0.017f, 0.5f);
        (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.66f, 28, 50, 0.075f, 22);
        (r.TailLength, r.TailThickness, r.TailFlat, r.TailAngle) = (1.60f, 0.200f, 0.62f, 4);
        (r.Foot, r.FootSize, r.Claws, r.ToeLength, r.HockHeight, r.HockBack, r.KneeBend, r.ThighSize, r.LegThickness, r.FrontStrength) = (FootKind.Paw, 0.092f, 0.020f, 0.75f, 0.25f, 0.10f, 0.28f, 0.215f, 0.068f, 0.62f);
        (r.Attack, r.Gait, r.WristHeight) = (AttackKind.Stomp, GaitKind.Stride, 0.24f);
    }

    /// <summary>On two legs, with teeth.</summary>
    private static AnimalRecipe Hunter(string name, float size, Action<AnimalRecipe> change)
    {
        var r = Plain(name, size);
        (r.Biped, r.TriangleBudget, r.Attack, r.Foot) = (true, 2000, AttackKind.Bite, FootKind.Paw);
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Posture, r.Barrel) = (0.72f, 0.42f, 0.32f, 0.36f, 0.27f, 5, 0.25f);
        (r.LegThickness, r.ThighSize, r.HockHeight, r.HockBack, r.HindSet, r.KneeBend, r.FootSize, r.ToeLength, r.Claws) = (0.056f, 0.190f, 0.31f, 0.13f, 0.02f, 0.44f, 0.100f, 1, 0.045f);
        (r.Teeth, r.EyeSize) = (0.034f, 0.016f);
        (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness, r.HeadAngle) = (0.48f, 38, 38, 0.092f, 6);
        (r.TailLength, r.TailThickness, r.TailAngle) = (1.85f, 0.155f, 2);
        change(r);
        return r;
    }

    /// <summary>Small, quick, and dressed for it.</summary>
    private static AnimalRecipe Raptor(string name, float size, Action<AnimalRecipe> change) => Hunter(name, size, r =>
    {
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Teeth, r.EyeSize, r.Cheeks) = (0.094f, 0.80f, 0.185f, 0.054f, 0.66f, 0.80f, 0.022f, 0.021f, 0.35f);
        (r.NeckLength, r.NeckAngle, r.NeckBow, r.NeckThickness) = (0.58f, 48, 50, 0.066f);
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Posture, r.Barrel) = (0.62f, 0.36f, 0.26f, 0.31f, 0.22f, 12, 0.2f);
        (r.LegThickness, r.ThighSize, r.HockHeight, r.HockBack, r.KneeBend, r.FootSize) = (0.042f, 0.160f, 0.34f, 0.14f, 0.46f, 0.085f);
        (r.TailLength, r.TailThickness, r.TailAngle) = (1.70f, 0.105f, -3);
        (r.ArmLength, r.ArmThickness, r.HandClaws, r.Sickle, r.Plumes, r.Attack) = (0.54f, 0.028f, 0.055f, 0.105f, 0.85f, AttackKind.Pounce);
        (r.FurShare, r.FurLength, r.FurLift, r.BodyFur, r.NeckFur, r.BellyFur, r.TriangleBudget) = (0.26f, 0.075f, 0.03f, 0.9f, 0.9f, 0.6f, 2400);
        Skin(r, "#A86F3C", "#6B4426", "#E8D8B8", "#B08A56", "#B98350");
        (r.WingsColor, r.WingsTipColor, r.StripeColor, r.EyeColor, r.HornColor) = ("#7C4E2A", "#2A1D16", "#4A2E1A", "#D9A12E", "#2A2320");
        (r.Stripes, r.StripeSize, r.EyesForward) = (0.30f, 0.16f, 0.5f);
        change(r);
    });

    /// <summary>On four, and in no hurry.</summary>
    private static AnimalRecipe Titan(string name, float size, Action<AnimalRecipe> change)
    {
        var r = Plain(name, size);
        (r.Biped, r.TriangleBudget, r.Attack, r.Foot, r.Gait) = (false, 2200, AttackKind.Butt, FootKind.Pad, GaitKind.Amble);
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Barrel) = (0.95f, 0.48f, 0.40f, 0.48f, 0.40f, 0.45f);
        (r.LegThickness, r.ThighSize, r.HockHeight, r.HockBack, r.HindSet, r.KneeBend, r.ElbowBend, r.WristHeight, r.FootSize) = (0.076f, 0.200f, 0.18f, 0.045f, 0.02f, 0.20f, 0.18f, 0.24f, 0.092f);
        change(r);
        return r;
    }

    private static AnimalRecipe LongNeck(string name, float size, Action<AnimalRecipe> change) => Titan(name, size, r =>
    {
        (r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Barrel, r.Posture) = (0.92f, 0.48f, 0.42f, 0.46f, 0.42f, 0.50f, 2);
        (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.EyeSize, r.Brow, r.HeadAngle) = (0.048f, 0.90f, 0.080f, 0.032f, 0.82f, 1.10f, 0.010f, 0.6f, 12);
        (r.NeckThickness, r.TailLength, r.TailThickness, r.TailAngle) = (0.060f, 2.4f, 0.185f, 16);
        (r.LegThickness, r.ThighSize, r.HockHeight, r.HockBack, r.KneeBend, r.ElbowBend, r.WristHeight, r.FootSize) = (0.098f, 0.205f, 0.14f, 0.030f, 0.12f, 0.12f, 0.22f, 0.108f);
        (r.Attack, r.TriangleBudget) = (AttackKind.Stomp, 2600);
        Skin(r, "#6E7470", "#50565A", "#C2BDAA", "#666C68", "#7C827E");
        change(r);
    });

    private static AnimalRecipe Plain(string name, float size)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Dinosaur, Size = size, FurShare = 0, FurSway = 0, TongueLength = 0.10f,
            BellyHeight = 0.32f, BackStripe = 0.6f, SockHeight = 0.6f, FaceMask = 0.25f, Mottle = 0.4f, Bib = 0, TailCurl = 0, EyesForward = 0.3f, Nostrils = 0.3f,
            EyeColor = "#C98A2A", Pupil = 0.8f, HornColor = "#2E2822", MouthColor = "#C98A80", TongueColor = "#B8606A", StripeColor = "#33291F", SpikeColor = "#4A3E30", TailTipColor = "#4A3E30",
        };
        Skin(r, "#75674A", "#4E4432", "#CFBF94", "#6A5D44", "#7E7052");
        return r;
    }

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string legs, string face) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor) = (coat, back, belly, legs, face);
}
