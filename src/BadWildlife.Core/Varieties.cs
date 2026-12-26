namespace BadWildlife.Core;

/// <summary>Colour varieties and breeds of one species. The seed picks one, so that a flock is mixed, or the recipe names it.</summary>
public static class Varieties
{
    /// <summary>Value of <see cref="AnimalRecipe.Variety"/> that leaves the choice to the seed. Empty means the recipe's own colours.</summary>
    public const string BySeed = "Seed";

    /// <summary>To add one: a name and what it changes. The first is the preset's own look.</summary>
    private static readonly Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]> All = new Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["Crocodile"] =
        [
            ("Nile", _ => { }),
            ("Saltwater", r =>
            {
                (r.Size, r.ChestWidth, r.HipWidth, r.MuzzleThickness, r.Teeth, r.Scutes) = (1.7f, 0.62f, 0.52f, 0.090f, 0.038f, 0.8f);
                Skin(r, "#6A6652", "#4A483E", "#CFC7A8", "#605D4B", "#6C6855", "#3B3A32");
                (r.Stripes, r.Spots, r.SpotSize) = (0, 0.55f, 0.13f);
            }),
            ("Dwarf", r =>
            {
                (r.Size, r.MuzzleLength, r.MuzzleTaper, r.TailLength, r.EyeSize, r.Scutes) = (0.48f, 0.27f, 0.78f, 1.45f, 0.038f, 1.25f);
                Skin(r, "#46402F", "#302C24", "#8D8057", "#3F3A2C", "#4A4433", "#272420");
                r.Stripes = 0.15f;
            }),
        ],
        ["Alligator"] =
        [
            ("American", _ => { }),
            ("Banded", r => (r.Stripes, r.StripeSize, r.StripeColor) = (0.20f, 0.30f, "#7E7444")),
            ("White", r =>
            {
                Skin(r, "#E9E1D2", "#E2D8C6", "#F3EDE2", "#E6DDCD", "#EBE3D5", "#D9CDB8");
                (r.EyeColor, r.HornColor, r.Mottle) = ("#5E86A8", "#CDBFA8", 0.15f);
            }),
        ],
        ["Iguana"] =
        [
            ("Green", _ => { }),
            ("Red", r =>
            {
                Skin(r, "#A8502C", "#8E4024", "#D9A07A", "#9C4828", "#C07850", "#E0A878");
                r.StripeColor = "#5A2A1A";
            }),
            ("Blue rock", r =>
            {
                Skin(r, "#5F8FA8", "#4E7C96", "#B4CBCB", "#587F92", "#7FA3AE", "#C2D6D2");
                (r.StripeColor, r.Stripes, r.EyeColor, r.Dewlap) = ("#38586B", 0.22f, "#B03A24", 0.16f);
            }),
            ("Marine", r =>
            {
                Skin(r, "#3A3634", "#2C2A2B", "#6E5A4E", "#332F2E", "#57504A", "#8C7A66");
                (r.StripeColor, r.Stripes, r.Dewlap, r.MuzzleLength, r.TailLength, r.TailFlat, r.SpikeSize) = ("#7C3B2C", 0.18f, 0.05f, 0.060f, 1.9f, 0.5f, 0.10f);
            }),
        ],
        ["Lizard"] =
        [
            ("Green", _ => { }),
            ("Wall", r =>
            {
                (r.Size, r.HeadFlat) = (0.065f, 1.15f);
                Skin(r, "#8A7350", "#75603F", "#DCCBA2", "#7F6A4A", "#94805C", "#6B5A3E");
                (r.Spots, r.SpotSize, r.StripeColor) = (0.65f, 0.10f, "#3E3222");
            }),
            ("Sand", r =>
            {
                (r.Size, r.TailLength) = (0.08f, 1.5f);
                Skin(r, "#6FA03C", "#8A6A42", "#CFD79A", "#7C6A42", "#7E9A4C", "#8A6A42");
                (r.BackStripe, r.Spots, r.SpotSize, r.StripeColor) = (1, 0.5f, 0.13f, "#3A2C1C");
            }),
            ("Blue-tailed", r =>
            {
                Skin(r, "#2E2A28", "#26221F", "#C9BE9C", "#332D2A", "#4A3C30", "#26221F");
                (r.TailTip, r.TailTipColor, r.Mottle) = (0.75f, "#2F7FD0", 0.1f);
            }),
        ],
        ["Gecko"] =
        [
            ("Tokay", _ => { }),
            ("Leopard", r =>
            {
                (r.ToePads, r.Claws, r.TailFat, r.TailThickness, r.TailLength, r.EyeSize, r.LegLength) = (0, 0.012f, 0.85f, 0.120f, 0.95f, 0.050f, 0.48f);
                Skin(r, "#E3BE5A", "#D9AE48", "#F2EBDD", "#E8D3A0", "#E9CE84", "#D9AE48");
                (r.StripeColor, r.SpotSize, r.Spots, r.EyeColor) = ("#3B2B22", 0.10f, 0.66f, "#A8874A");
            }),
            ("Day", r =>
            {
                (r.Size, r.EyeSize, r.HeadFlat, r.TailFat) = (0.06f, 0.036f, 1.05f, 0.1f);
                Skin(r, "#3FC048", "#35B040", "#E0E8B8", "#3FB848", "#48C850", "#35B040");
                (r.StripeColor, r.SpotSize, r.Spots, r.EyeColor, r.Pupil) = ("#D03A22", 0.17f, 0.42f, "#1C1612", 0);
            }),
        ],
        ["Chameleon"] =
        [
            ("Panther", _ => { }),
            ("Veiled", r =>
            {
                (r.Casque, r.SpikeSize) = (1.7f, 0.045f);
                Skin(r, "#6FA83C", "#5E9A3C", "#BFD08A", "#6FA83C", "#7FB04A", "#D9D28A");
                (r.StripeColor, r.Stripes, r.StripeSize) = ("#D9A83A", 0.36f, 0.26f);
            }),
            ("Jackson's", r =>
            {
                (r.Casque, r.NoseHorn, r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornSet, r.SpikeSize) = (0.55f, 0.24f, 0.26f, 0.026f, 14, -72, 0, 0.05f);
                Skin(r, "#5E9048", "#4E7E42", "#A9BC80", "#5A8A46", "#6E9C54", "#8AA868");
                (r.StripeColor, r.Stripes, r.HornColor) = ("#3E6338", 0.28f, "#8A7448");
            }),
        ],
        ["Cobra"] =
        [
            ("Indian", _ => { }),
            ("King", r =>
            {
                // The longest venomous snake there is, with a narrow hood and no spectacles.
                (r.Size, r.HoodMark, r.Hood, r.ChestDepth, r.ChestWidth, r.HeadSize) = (3.8f, 0, 0.16f, 0.140f, 0.145f, 0.076f);
                Scales(r, "#6B6A42", "#5A5937", "#DCCB8E", "#857E4E", "#C9BE86");
                (r.Stripes, r.StripeSize, r.StripeWild) = (0.14f, 0.30f, 0.15f);
            }),
            ("Black", r => { Scales(r, "#24211F", "#1A1817", "#5A5148", "#2A2624", "#1A1817"); (r.HoodMark, r.EyeColor) = (0, "#6E3A1C"); }),
            ("Red", r => { Scales(r, "#B4532E", "#9E4426", "#E7B48A", "#BE6238", "#5A2414"); (r.HoodMark, r.Size) = (0, 1.1f); }),
            ("Albino", r =>
            {
                Scales(r, "#F0DDA8", "#EBCF86", "#FBF3E0", "#F3E2B8", "#FFFFFF");
                (r.EyeColor, r.Mottle) = ("#C2404A", 0.1f);
            }),
        ],
        ["Rattlesnake"] =
        [
            ("Diamondback", _ => { }),
            ("Timber", r =>
            {
                Scales(r, "#B79A5A", "#A98B4C", "#DCCB96", "#A9925C", "#231C16");
                (r.Diamonds, r.Stripes, r.StripeSize, r.StripeWild, r.MarkEdge) = (0, 0.36f, 0.26f, 0.35f, 0);
            }),
            ("Mojave", r => { Scales(r, "#8E9468", "#7F865C", "#DDD9B4", "#959B70", "#4E5236"); (r.EdgeColor, r.Size) = ("#D8D8AE", 1.0f); }),
        ],
        ["Viper"] =
        [
            ("Adder", _ => { }),
            ("Red", r => { Scales(r, "#A9643C", "#B06C42", "#6E4A34", "#A9643C", "#4A2012"); r.EyeColor = "#D8702E"; }),
            ("Black", r => { Scales(r, "#1C1B1E", "#161518", "#28262A", "#1C1B1E", "#0C0B0D"); r.EyeColor = "#C4391C"; }),
        ],
        ["Bush viper"] =
        [
            ("Green", _ => { }),
            ("Blue", r => { Scales(r, "#2F6FB8", "#255C9E", "#9FC4DC", "#3A7CC2", "#1B3E70"); r.SpikeColor = "#6FB0E0"; }),
            ("Yellow", r => { Scales(r, "#E0B52C", "#D09F22", "#F1E0A0", "#E6C04A", "#8A5A18"); r.SpikeColor = "#F4DC78"; }),
            ("Red", r => { Scales(r, "#B8371F", "#9C2C1A", "#E0A070", "#C24A2C", "#5A160E"); r.SpikeColor = "#E8763C"; }),
        ],
        ["Pit viper"] =
        [
            ("Blue", _ => { }),
            ("Green", r => { Scales(r, "#4FA02E", "#3F8A28", "#D9E29A", "#5BAE36", "#2A5E1C"); r.EyeColor = "#C9502A"; }),
            ("Eyelash", r =>
            {
                // Golden, with a row of scales like lashes over its eyes.
                Scales(r, "#EBB92A", "#E0A61E", "#F6E7AC", "#F0C64A", "#A8541E");
                (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl, r.HornSet, r.Size, r.TailTip) = (0.040f, 0.012f, 40, 5, 0, -0.45f, 0.6f, 0);
            }),
        ],
        ["Coral snake"] =
        [
            ("Coral", _ => { }),
            ("Milk snake", r =>
            {
                // Harmless, but dressed to frighten.
                Scales(r, "#B8321E", "#B8321E", "#B8321E", "#1C1412", "#1C1412");
                (r.EdgeColor, r.Stripes, r.StripeSize, r.MarkEdge, r.Fangs) = ("#EFE6D2", 0.22f, 0.44f, 0.42f, 0);
            }),
            ("Blue", r =>
            {
                Scales(r, "#1E2A6B", "#1E2A6B", "#C2402A", "#D8432A", "#8FC0E8");
                (r.Stripes, r.MarkEdge, r.Lines, r.BellyHeight, r.FaceMask, r.TailTip, r.TailTipColor) = (0, 0, 0.12f, 0.25f, 1, 0.14f, "#D8432A");
            }),
        ],
        ["Mamba"] =
        [
            ("Black", _ => { }),
            ("Green", r => { Scales(r, "#58B032", "#46A02A", "#C7DE86", "#62B83C", "#2C6A1C"); (r.MouthColor, r.Size) = ("#D8A6A0", 1.9f); }),
        ],
        ["Grass snake"] =
        [
            ("Grass", _ => { }),
            ("Garter", r =>
            {
                Scales(r, "#2E3228", "#24271F", "#B9C08A", "#4A4E38", "#D8C65A");
                (r.Spots, r.NeckRing, r.Lines, r.Size) = (0, 0, 0.30f, 0.75f);
            }),
            ("Corn", r =>
            {
                Scales(r, "#D98A4A", "#D07E40", "#F0E2C8", "#D88C50", "#A8321C");
                (r.Spots, r.NeckRing, r.Diamonds, r.StripeSize, r.MarkEdge, r.EdgeColor, r.Swims, r.Size) = (0, 0, 0.62f, 0.26f, 0.30f, "#2A1812", false, 1.2f);
            }),
        ],
        ["Frog"] =
        [
            ("Grass", _ => { }),
            ("Leopard", r =>
            {
                Skin(r, "#7FA23C", "#6E9432", "#F1EDD6", "#8AA548", "#86A843", "#6E9432");
                (r.FootColor, r.StripeColor, r.EyeMask, r.Patches, r.Spots, r.SpotSize, r.LegBars, r.Mottle) = ("#8AA548", "#2F3A1C", 0, 0, 0.62f, 0.25f, 0.5f, 0.15f);
            }),
            ("Pool", r =>
            {
                Skin(r, "#5F8A2E", "#4E7A28", "#E6E4C4", "#64883A", "#6C9636", "#4E7A28");
                (r.FootColor, r.StripeColor, r.EyeMask, r.Patches) = ("#64883A", "#2C3A18", 0.15f, 0.20f);
            }),
            ("Moor", r =>
            {
                // For a few days in spring the males turn blue.
                Skin(r, "#7FA6D8", "#6E96CE", "#DCE6F2", "#7FA2CE", "#8FB2DE", "#6E96CE");
                (r.FootColor, r.StripeColor, r.Patches, r.LegBars, r.EyeColor) = ("#7FA2CE", "#4C5E86", 0, 0.2f, "#B99A3A");
            }),
        ],
        ["Bullfrog"] =
        [
            ("Green", _ => { }),
            ("Brown", r =>
            {
                Skin(r, "#7A6236", "#64502C", "#E4D8B0", "#745C34", "#7E7A3A", "#64502C");
                (r.FootColor, r.StripeColor) = ("#745C34", "#3A2C1A");
            }),
            ("Albino", r =>
            {
                Skin(r, "#F2DC9A", "#EFD288", "#FBF3DC", "#F2DCA2", "#F4E2A8", "#EFD288");
                (r.FootColor, r.StripeColor, r.EyeColor, r.Patches, r.LegBars, r.Mottle) = ("#F4E0B4", "#E2B95E", "#D0505A", 0.18f, 0.2f, 0.1f);
            }),
        ],
        ["Toad"] =
        [
            ("Common", _ => { }),
            ("Cane", r =>
            {
                Skin(r, "#8F7A48", "#7A673C", "#E0D2A4", "#8A7546", "#96824E", "#6A5832");
                (r.Size, r.FootColor, r.StripeColor, r.Warts, r.Patches, r.TriangleBudget) = (0.105f, "#8A7546", "#4E3E24", 1, 0.12f, 1800);
            }),
            ("Green", r =>
            {
                Skin(r, "#D9CFB2", "#D3C8A8", "#EEE8D4", "#D2C7A8", "#D9CFB2", "#C0693E");
                (r.FootColor, r.StripeColor, r.Patches, r.PatchSize, r.LegBars, r.Warts) = ("#D2C7A8", "#3F7A3C", 0.46f, 0.17f, 0.55f, 0.6f);
            }),
            ("Fire-bellied", r =>
            {
                Skin(r, "#5BB04A", "#4CA23E", "#E8541E", "#58A848", "#62B650", "#2E6E2A");
                (r.Size, r.FootColor, r.StripeColor, r.BellyHeight, r.Patches, r.PatchSize, r.LegBars, r.Warts, r.Webbed) = (0.035f, "#E8541E", "#14180F", 0.42f, 0.40f, 0.15f, 0.55f, 0.45f, 0.8f);
            }),
        ],
        ["Tree frog"] =
        [
            ("Red-eyed", _ => { }),
            ("European", r =>
            {
                Skin(r, "#6CBF2E", "#5FB028", "#F2EFE0", "#6CBB34", "#74C436", "#5FB028");
                (r.FootColor, r.EyeColor, r.Pupil, r.Flank, r.EyeMask, r.StripeColor, r.EyeSize, r.HipWidth, r.VocalSac) = ("#8CC25A", "#C9A23A", -0.7f, 0, 0.35f, "#3E2E1C", 0.105f, 0.54f, 1);
            }),
            ("White's", r =>
            {
                // Famous for being fat and pleased with itself.
                Skin(r, "#5FB79A", "#4FA98C", "#EDF1E4", "#5FB498", "#68BEA2", "#4FA98C");
                (r.Size, r.FootColor, r.EyeColor, r.Pupil, r.Flank, r.EyeSize, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0.055f, "#8CC8B2", "#D8C060", -0.8f, 0, 0.100f, 0.62f, 0.94f, 0.52f, 0.74f);
                (r.ThighSize, r.LegThickness, r.HeadSize, r.HeadFlat, r.EyesHigh, r.Cheeks) = (0.155f, 0.080f, 0.330f, 1.36f, 0.6f, 0.9f);
            }),
            ("Glass", r =>
            {
                Skin(r, "#B9DE8E", "#A9D67C", "#EAF3DC", "#BFE098", "#BDE094", "#A9D67C");
                (r.Size, r.FootColor, r.EyeColor, r.Pupil, r.Flank, r.Spots, r.SpotSize, r.StripeColor) = (0.022f, "#D6EAB8", "#E0B43A", -0.6f, 0, 0.32f, 0.22f, "#E9E56A");
            }),
        ],
        ["Poison dart frog"] =
        [
            ("Blue", _ => { }),
            ("Strawberry", r =>
            {
                Skin(r, "#D8281C", "#DC2E1E", "#C4301E", "#2A3FA0", "#DE3422", "#DC2E1E");
                (r.FootColor, r.StripeColor, r.Spots, r.SpotSize) = ("#24368E", "#1A0E12", 0.30f, 0.24f);
            }),
            ("Golden", r =>
            {
                Skin(r, "#F2B81C", "#F5BE22", "#EBAF1C", "#F0B41C", "#F5C02A", "#F5BE22");
                (r.FootColor, r.Spots) = ("#E8A818", 0);
            }),
            ("Green-and-black", r =>
            {
                Skin(r, "#4FC79A", "#54CFA0", "#3EB088", "#4FC79A", "#54CFA0", "#54CFA0");
                (r.FootColor, r.Spots, r.Patches, r.PatchSize) = ("#3EB088", 0, 0.62f, 0.24f);
            }),
            ("Bumblebee", r =>
            {
                Skin(r, "#F2C61E", "#F4CA22", "#1A1610", "#F0C01C", "#F4CC2A", "#F4CA22");
                (r.FootColor, r.Spots, r.Stripes, r.StripeSize, r.StripeWild) = ("#E8B61C", 0, 0.52f, 0.52f, 0.5f);
            }),
        ],
        ["Horned frog"] =
        [
            ("Green", _ => { }),
            ("Brown", r =>
            {
                Skin(r, "#A5794A", "#8E653C", "#EADDBE", "#A07548", "#AE8252", "#8E653C");
                (r.FootColor, r.StripeColor, r.HornColor) = ("#B08E5C", "#4A2A1C", "#B0885A");
            }),
            ("Albino", r =>
            {
                Skin(r, "#F5D45E", "#F2CB4E", "#FBF0CE", "#F3D570", "#F6DA6E", "#F2CB4E");
                (r.FootColor, r.StripeColor, r.EyeColor, r.HornColor) = ("#F3DDA0", "#EE9A3E", "#D65A5E", "#F6DE84");
            }),
        ],
        ["Fruit bat"] =
        [
            ("Indian", _ => { }),
            ("Grey-headed", r =>
            {
                Fur(r, "#5E554E", "#4A423D", "#7A7068", "#8E8880");
                (r.HairColor, r.FaceMask, r.Collar) = ("#B8602A", 0.25f, 1);
            }),
            ("Black", r =>
            {
                Fur(r, "#231E1C", "#1B1716", "#2E2826", "#1E1A19");
                (r.HairColor, r.EyeColor, r.WingsColor, r.WingsTipColor) = ("#2E2623", "#7A3A1E", "#1F1A19", "#171312");
            }),
            ("Golden-crowned", r =>
            {
                Fur(r, "#3A2C26", "#2C211D", "#4E3A30", "#2A201C");
                (r.Size, r.HairColor, r.FaceMask) = (1.65f, "#E2B255", 0.35f);
            }),
            ("Egyptian", r =>
            {
                Fur(r, "#8A7258", "#74604A", "#B09A7E", "#7E6A54");
                (r.Size, r.Collar, r.EyeColor, r.WingsColor, r.WingsTipColor, r.MuzzleLength, r.Ruff) = (0.60f, 0, "#4A2A18", "#4A3B34", "#3C302B", 0.31f, 0.3f);
            }),
        ],
        ["Vampire bat"] =
        [
            ("Common", _ => { }),
            ("White-winged", r =>
            {
                Fur(r, "#7A5A44", "#664A38", "#B8A48E", "#9A7262");
                (r.WingsColor, r.WingsTipColor) = ("#B9AEA4", "#6B564C");
            }),
            ("Black", r =>
            {
                Fur(r, "#2A2322", "#201A1A", "#4A3E3A", "#5A3E3A");
                (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor, r.EyeColor) = ("#241C1C", "#2E2222", "#6A4642", "#7E4C48", "#B02A1E");
            }),
        ],
        ["Pipistrelle"] =
        [
            ("Common", _ => { }),
            ("Noctule", r =>
            {
                Fur(r, "#A5652E", "#985A28", "#B87C42", "#4A3024");
                (r.Size, r.EarLength, r.EarRoundness, r.WingsWidth, r.MuzzleThickness) = (0.36f, 0.30f, 0.9f, 0.88f, 0.140f);
            }),
            ("Red", r =>
            {
                Fur(r, "#C4622A", "#B85826", "#D69A62", "#D08A58");
                (r.Size, r.FaceMask, r.InnerEarColor, r.EarLength, r.EarRoundness, r.WingsTipColor, r.NoseColor, r.Bib) = (0.30f, 0.4f, "#B5744E", 0.28f, 0.9f, "#A85E3A", "#5A3426", 0.25f);
            }),
            ("Hoary", r =>
            {
                Fur(r, "#8C8078", "#A39A92", "#C2B6A6", "#C9A46A");
                (r.Size, r.HairColor, r.Collar, r.FaceMask, r.EarLength, r.EarRoundness, r.InnerEarColor, r.Mottle, r.FurLength) = (0.40f, "#C8A468", 0.7f, 0.4f, 0.29f, 0.9f, "#A8865A", 0.9f, 0.13f);
            }),
            ("Barbastelle", r =>
            {
                Fur(r, "#2C2624", "#241F1E", "#4A403C", "#1C1716");
                (r.Size, r.EarLength, r.EarWidth, r.EarSplay, r.MuzzleLength, r.InnerEarColor) = (0.27f, 0.40f, 0.200f, 22, 0.12f, "#332A28");
            }),
        ],
        ["Long-eared bat"] =
        [
            ("Brown", _ => { }),
            ("Grey", r =>
            {
                Fur(r, "#77716B", "#635D58", "#CFCBC4", "#4C4541");
                (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor) = ("#443D3A", "#4E4643", "#7E716A", "#2E2826");
            }),
            ("Spotted", r =>
            {
                // Black with three white spots, and pink ears.
                Fur(r, "#1E1A1A", "#1A1616", "#EFEBE4", "#2A2422");
                (r.Size, r.Patches, r.PatchSize, r.PatchColor, r.InnerEarColor, r.WingsColor, r.WingsTipColor) = (0.35f, 0.30f, 0.42f, "#F2EFE8", "#D99A8E", "#8A6A60", "#A07C70");
            }),
        ],
        ["Horseshoe bat"] =
        [
            ("Greater", _ => { }),
            ("Lesser", r =>
            {
                Fur(r, "#85786C", "#6F6359", "#D2CABE", "#8E7E72");
                (r.Size, r.HeadSize, r.WingsColor, r.WingsTipColor) = (0.23f, 0.290f, "#4A403C", "#5C4F4A");
            }),
            ("Golden", r =>
            {
                Fur(r, "#E8932E", "#E08824", "#F2B45A", "#DE8E3C");
                (r.Size, r.InnerEarColor, r.NoseColor, r.WingsColor, r.WingsTipColor) = (0.30f, "#C4743A", "#B8683A", "#4A3630", "#7A4A34");
            }),
        ],
        ["White bat"] =
        [
            ("Honduran", _ => { }),
            ("Ghost", r =>
            {
                // Australia's big pale hunter.
                Fur(r, "#C2BDB8", "#AEA8A3", "#EDEAE6", "#D8BFB2");
                (r.Size, r.EarLength, r.EarWidth, r.EarSplay, r.EyeSize, r.Fangs, r.NoseLeaf, r.MuzzleLength) = (0.60f, 0.72f, 0.240f, 26, 0.060f, 0.08f, 0.8f, 0.16f);
                (r.WingsColor, r.WingsTipColor, r.InnerEarColor, r.NoseColor, r.FootColor) = ("#A8968C", "#B59E92", "#D9B0A2", "#D29C8E", "#8A766C");
            }),
        ],
        ["Clownfish"] =
        [
            ("Orange", _ => { }),
            ("Black", r => { Finned(r, "#1E1A1A", "#141212", "#2A2422", "#1E1A1A", "#0E0C0C"); r.EdgeColor = "#8A8378"; }),
            ("Maroon", r => { Finned(r, "#8E1E1C", "#6E1414", "#A62E22", "#8E1E1C", "#4A0E0E"); (r.StripeColor, r.Size) = ("#F2D9A0", 0.15f); }),
            ("Blue tang", r => { Finned(r, "#2350D0", "#1838A0", "#3A6CE0", "#F2C81E", "#1A2A60"); (r.Stripes, r.StripeColor, r.ChestDepth, r.Size) = (0, "#12162A", 1.02f, 0.25f); }),
        ],
        ["Goldfish"] =
        [
            ("Gold", _ => { }),
            ("Comet", r => { (r.ChestDepth, r.ChestWidth, r.Stalk) = (0.66f, 0.42f, 0.17f); (r.TailFinLength, r.TailSpan, r.Size) = (1.25f, 1.05f, 0.20f); }),
            ("Calico", r => { Finned(r, "#E9E3D6", "#8C98A8", "#F6F2EA", "#EDE6DA", "#FFFFFF"); (r.PatchColor, r.Patches, r.PatchSize) = ("#E0661C", 0.50f, 0.20f); }),
            ("Black moor", r => { Finned(r, "#2C2A2C", "#1C1A1C", "#4A4440", "#2A282A", "#3E3A3A"); (r.EyeSize, r.EyesHigh) = (0.13f, 0.45f); }),
            ("Red cap", r => { Finned(r, "#F6F2EC", "#EFEAE2", "#FFFFFF", "#F6F2EC", "#FFFFFF"); (r.FaceMask, r.MuzzleColor) = (0.55f, "#D8321C"); }),
        ],
        ["Angelfish"] =
        [
            ("Silver", _ => { }),
            ("Black", r => { Finned(r, "#242326", "#161518", "#343236", "#1E1D20", "#121114"); r.Stripes = 0; }),
            ("Gold", r => { Finned(r, "#EFD79A", "#E0A93E", "#FBF3DC", "#F0DDB0", "#FFF6E0"); r.Stripes = 0; }),
            ("Emperor", r => { Finned(r, "#2A4A9A", "#1E3676", "#3E62B4", "#E8B42A", "#F2D060"); (r.StripeColor, r.StripeSize, r.Stripes, r.DorsalFin, r.AnalFin, r.BellyFins, r.Size) = ("#F0D24A", 0.17f, 0.20f, 0.36f, 0.34f, 0.24f, 0.35f); }),
        ],
        ["Pufferfish"] =
        [
            ("Spotted", _ => { }),
            ("Porcupine", r => { Finned(r, "#B89A6C", "#7E6440", "#F2EBDC", "#C8AE80", "#DCC89E"); (r.Thorns, r.SpotSize, r.Size) = (0.16f, 0.07f, 0.45f); }),
            ("Green", r => { Finned(r, "#9FBE3A", "#7A9A24", "#F4F4E6", "#B4C85C", "#D2DE96"); (r.StripeColor, r.SpotSize, r.Thorns, r.Size) = ("#1C2414", 0.11f, 0.05f, 0.15f); }),
            ("Smooth", r => (r.Thorns, r.Spots) = (0, 0.35f)),
        ],
        ["Piranha"] =
        [
            ("Red-bellied", _ => { }),
            ("Black", r => { Finned(r, "#4A4E54", "#2C2E32", "#6A6C70", "#34363A", "#1C1D20"); (r.EyeColor, r.Size) = ("#E0281A", 0.38f); }),
            ("Silver", r => { Finned(r, "#A4AEB4", "#5E6A70", "#E4E6E2", "#8A9296", "#5A6064"); r.EyeColor = "#D8B43A"; }),
        ],
        ["Salmon"] =
        [
            ("Silver", _ => { }),
            ("Spawning", r => { Finned(r, "#C22E22", "#A02018", "#D65A44", "#5E6A3A", "#3E4828"); (r.FaceMask, r.MuzzleColor, r.MouthSize, r.Arch, r.Teeth) = (0.85f, "#5A6B38", 0.32f, 0.12f, 0.035f); }),
            ("Rainbow trout", r => { Finned(r, "#A6AE9A", "#5C6A44", "#F0EEE4", "#9A8E6A", "#6E6A4A"); (r.PatchColor, r.StripeColor, r.Spots, r.SpotSize, r.Size) = ("#D07A80", "#2A2C24", 0.42f, 0.065f, 0.50f); }),
            ("Brown trout", r => { Finned(r, "#A8803E", "#6A4E26", "#EAD8A4", "#A07A3E", "#6E5228"); (r.StripeColor, r.Spots, r.Size) = ("#4A2418", 0.34f, 0.55f); }),
        ],
        ["Pike"] =
        [
            ("Northern", _ => { }),
            ("Muskellunge", r => { Finned(r, "#9AA07A", "#5E6848", "#EDEAD6", "#9A6A48", "#6A3E2C"); (r.Spots, r.Stripes, r.StripeSize, r.StripeWild, r.StripeColor, r.Size) = (0, 0.24f, 0.13f, 0.6f, "#4A5038", 1.3f); }),
            ("Barracuda", r => { Finned(r, "#A8B2B8", "#4E5C66", "#F0F2F0", "#6A747C", "#3A4248"); (r.Spots, r.MuzzleLength, r.Teeth, r.TailSpan, r.TailFork, r.Size, r.StripeColor) = (0.12f, 0.06f, 0.055f, 0.56f, 0.8f, 1.4f, "#2E363C"); }),
        ],
        ["Catfish"] =
        [
            ("Wels", _ => { }),
            ("Channel", r => { Finned(r, "#8C9094", "#5E6468", "#ECEAE2", "#7A7E80", "#54585A"); (r.TailFork, r.TailSpan, r.StripeColor, r.Spots, r.SpotSize, r.Size) = (0.7f, 0.58f, "#34383A", 0.18f, 0.06f, 0.8f); }),
            ("Albino", r => { Finned(r, "#F0CDBC", "#EABFAE", "#FBE8DE", "#F2C8B8", "#F6D8CC"); (r.EyeColor, r.Mottle) = ("#D23A3A", 0.15f); }),
            ("Red-tailed", r => { Finned(r, "#3E3C3A", "#2A2928", "#F2ECDC", "#4A4644", "#D8441E"); (r.BellyHeight, r.FinTips, r.TailTip, r.TailTipColor) = (0.48f, 0.35f, 0.3f, "#D8441E"); }),
        ],
        ["Koi"] =
        [
            ("Kohaku", _ => { }),
            ("Sanke", r => (r.StripeColor, r.Spots, r.SpotSize, r.SpotsHigh) = ("#1C1A1C", 0.34f, 0.20f, 1)),
            ("Showa", r => { Finned(r, "#1E1C1E", "#161416", "#2A2628", "#E8E2D8", "#1E1C1E"); (r.PatchColor, r.Patches, r.PatchSize) = ("#CE3A18", 0.42f, 0.30f); }),
            ("Ogon", r => { Finned(r, "#D9A83A", "#C08E24", "#F0D080", "#E0B450", "#F2D894"); r.Patches = 0; }),
            ("Tancho", r => (r.Patches, r.FaceMask, r.MuzzleColor) = (0, 0.55f, "#D9341A")),
            ("Asagi", r => { Finned(r, "#7E9AB4", "#4A6686", "#D8703E", "#C87848", "#E8DCCC"); (r.Patches, r.BellyHeight, r.Net, r.StripeColor, r.PatchSize) = (0, 0.34f, 0, "#3A5270", 0.12f); }),
        ],
        ["Tuna"] =
        [
            ("Bluefin", _ => { }),
            ("Yellowfin", r => { (r.WingsColor, r.WingsTipColor, r.FinTips) = ("#E2B52C", "#F0CE50", 0.5f); (r.SecondDorsal, r.AnalFin, r.Size) = (0.46f, 0.46f, 1.8f); }),
            ("Mackerel", r => { Finned(r, "#8AA0A4", "#1E5A5E", "#EEF0EA", "#4A6468", "#34484C"); (r.Stripes, r.StripeSize, r.StripeWild, r.StripeColor, r.ChestDepth, r.ChestWidth, r.Size) = (0.24f, 0.10f, 0.6f, "#123A40", 0.40f, 0.31f, 0.40f); }),
        ],
        ["Swordfish"] =
        [
            ("Bronze", _ => { }),
            ("Blue", r => Finned(r, "#5A6E88", "#22304C", "#DADEE0", "#2C3A56", "#1C2438")),
            ("Violet", r => Finned(r, "#6C5C78", "#352842", "#DCD2DC", "#3E3050", "#281E36")),
        ],
        ["Sailfish"] =
        [
            ("Blue", _ => { }),
            ("Bronze", r => { Finned(r, "#A08A62", "#4A3A22", "#EDE6D2", "#3A4668", "#22283E"); r.StripeColor = "#D2C098"; }),
            ("Marlin", r => { (r.DorsalFin, r.DorsalBase, r.DorsalFringe, r.BellyFins) = (0.36f, 0.70f, 0.20f, 0.20f); (r.ChestDepth, r.ChestWidth, r.Size) = (0.46f, 0.30f, 3.6f); }),
        ],
        ["Moray eel"] =
        [
            ("Green", _ => { }),
            ("Spotted", r => { Finned(r, "#E6DCC2", "#D2C4A0", "#F2ECDC", "#D8CCAC", "#8A7A58"); (r.StripeColor, r.Spots, r.SpotSize, r.SpotsHigh) = ("#4A3826", 0.60f, 0.09f, 0); }),
            ("Zebra", r => { Finned(r, "#3A2420", "#2E1C1A", "#4A302A", "#3A2420", "#2E1C1A"); (r.StripeColor, r.Stripes, r.StripeSize, r.StripeWild) = ("#EFE6D6", 0.20f, 0.13f, 0.35f); }),
            ("Ribbon", r => { Finned(r, "#1E54C8", "#1844A8", "#2E66D8", "#F0C81E", "#F6DC5A"); (r.ChestDepth, r.ChestWidth, r.DorsalFin, r.Size) = (0.13f, 0.085f, 0.075f, 1.0f); }),
            ("River eel", r => { Finned(r, "#5A5A3E", "#34362A", "#D6CCA0", "#4E4E38", "#3A3A2C"); (r.Teeth, r.BellyHeight, r.Size) = (0.008f, 0.42f, 0.8f); }),
        ],
        ["Anglerfish"] =
        [
            ("Brown", _ => { }),
            ("Black", r => { Finned(r, "#1E1C20", "#121114", "#2C282C", "#242226", "#38343A"); r.HornColor = "#7ACBFF"; }),
            ("Red", r => { Finned(r, "#7E2A1E", "#5A1C14", "#9A4230", "#8A3626", "#B05A42"); r.HornColor = "#FFE08A"; }),
        ],
        ["Great white shark"] =
        [
            ("Great white", _ => { }),
            ("Blue shark", r => { Finned(r, "#3C62A0", "#284A84", "#F0F2F2", "#3A5C94", "#2A4470"); (r.ChestDepth, r.ChestWidth, r.SideFin, r.TailLobe, r.Wriggle, r.Size) = (0.38f, 0.32f, 0.66f, 0.26f, 0.4f, 3.0f); }),
            ("Mako", r => { Finned(r, "#40587C", "#2A3E5E", "#F2F4F2", "#3C5272", "#2C3C54"); (r.ChestDepth, r.ChestWidth, r.NosePoint, r.SideFin, r.Size) = (0.44f, 0.37f, 1, 0.42f, 3.2f); }),
            ("Blacktip reef", r => { Finned(r, "#A89A80", "#8E8068", "#F4F0E6", "#A2947A", "#1C1A18"); (r.FinTips, r.Size, r.ChestDepth, r.ChestWidth) = (0.35f, 1.6f, 0.44f, 0.36f); }),
        ],
        ["Hammerhead"] =
        [
            ("Great", _ => { }),
            ("Scalloped", r => { Finned(r, "#8E9092", "#6C6E72", "#F0F0EC", "#7E8084", "#4A4C50"); (r.Hammer, r.DorsalFin, r.Size) = (0.34f, 0.34f, 3.0f); }),
            ("Bonnethead", r => { Finned(r, "#A09C86", "#7E7A66", "#F2F0E6", "#94907A", "#6C6856"); (r.Hammer, r.DorsalFin, r.Size) = (0.22f, 0.30f, 1.1f); }),
        ],
        ["Tiger shark"] =
        [
            ("Tiger", _ => { }),
            ("Leopard", r => { Finned(r, "#A8A08C", "#8C846E", "#F0EEE4", "#A09882", "#6E6856"); (r.Stripes, r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor, r.Size) = (0, 0.46f, 0.20f, 0.8f, "#463E32", 1.5f); }),
            ("Bull", r => { Finned(r, "#8A8C8A", "#6E706E", "#EEEEEA", "#7E807E", "#565856"); (r.Stripes, r.ChestDepth, r.ChestWidth, r.Size) = (0, 0.56f, 0.50f, 2.8f); }),
        ],
        ["Whale shark"] =
        [
            ("Blue-grey", _ => { }),
            ("Brown", r => Finned(r, "#6E6250", "#544A3C", "#EAE4D6", "#62584A", "#4E463A")),
            ("Basking shark", r => { Finned(r, "#6C6A66", "#54524E", "#C8C4BA", "#605E5A", "#4A4846"); (r.Spots, r.NosePoint, r.HeadFlat, r.MouthLow, r.MouthSize, r.DorsalFin, r.Size) = (0, 0.75f, 1.0f, 0.65f, 0.24f, 0.30f, 8); }),
        ],
        ["Manta ray"] =
        [
            ("Black", _ => { }),
            ("Reef", r => { Finned(r, "#4E5A68", "#38424E", "#F0F0EC", "#566272", "#B8C0C4"); (r.FinTips, r.Size) = (0.22f, 2.0f); }),
            ("Night", r => { Finned(r, "#141418", "#0E0E12", "#202026", "#141418", "#0A0A0C"); r.EyeColor = "#8AA0C8"; }),
        ],
        ["Stingray"] =
        [
            ("Sand", _ => { }),
            ("Blue-spotted", r => (r.Spots, r.SpotSize, r.SpotsHigh, r.Size) = (0.48f, 0.13f, 0, 0.8f)),
            ("Black, white dots", r => { Finned(r, "#1E1C1E", "#161416", "#3A3638", "#1E1C1E", "#141214"); (r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor, r.Size) = (0.50f, 0.15f, 0, "#F0ECE0", 0.9f); }),
            ("Eagle ray", r => { Finned(r, "#3A4452", "#2A323E", "#F2F2EE", "#3A4452", "#252C36"); (r.Spots, r.SpotSize, r.SpotsHigh, r.StripeColor, r.DiscSharp, r.Disc, r.Leaps, r.Size) = (0.48f, 0.13f, 0, "#E8ECEA", 0.9f, 0.95f, true, 2.6f); }),
        ],
        ["Dolphin"] =
        [
            ("Bottlenose", _ => { }),
            ("Common", r => { Finned(r, "#3A424C", "#262C34", "#F0EEE6", "#2E353E", "#20262C"); (r.BellySharp, r.BellyHeight, r.MuzzleLength, r.Size) = (0.8f, 0.42f, 0.17f, 2.1f); }),
            ("Pink river", r => { Finned(r, "#E2A6A4", "#C08C90", "#F2CCC6", "#D89A9A", "#C48688"); (r.MuzzleLength, r.DorsalFin, r.DorsalBase, r.Melon, r.SideFin, r.SideFinWidth, r.Leaps, r.Size) = (0.26f, 0.08f, 0.44f, 0.85f, 0.36f, 0.22f, false, 2.3f); }),
            ("Porpoise", r => { Finned(r, "#5A5E64", "#3C4046", "#E2E2DE", "#4A4E54", "#34383E"); (r.MuzzleLength, r.ChestDepth, r.ChestWidth, r.DorsalFin, r.Size) = (0.02f, 0.52f, 0.46f, 0.17f, 1.7f); }),
        ],
        ["Orca"] =
        [
            ("Bull", _ => { }),
            ("Cow", r => (r.DorsalFin, r.SideFin, r.Size) = (0.30f, 0.34f, 5.8f)),
            ("Icy", r => (r.CoatColor, r.BackColor, r.WingsColor, r.WingsTipColor, r.BellyColor, r.BlazeColor) = ("#4E565E", "#30363E", "#4A525A", "#363C44", "#EADFC0", "#A8AEB2")),
        ],
        ["Beluga"] = [("White", _ => { }), ("Young grey", r => Finned(r, "#9AA4AC", "#808C96", "#B8C0C4", "#909AA2", "#727E88"))],
        ["Narwhal"] =
        [
            ("Spotted", _ => { }),
            ("Old white", r => { Finned(r, "#E0E0DA", "#B8BAB6", "#F4F4F0", "#A8AAA6", "#7C8080"); (r.Spots, r.BackStripe) = (0.28f, 0.3f); }),
            ("Cow", r => (r.Tusk, r.Attack, r.Size) = (0, AttackKind.Butt, 3.8f)),
        ],
        ["Humpback whale"] =
        [
            ("Black", _ => { }),
            ("White-finned", r => (r.WingsColor, r.WingsTipColor) = ("#D8DAD6", "#30363E")),
            ("Grey whale", r => { Finned(r, "#7E8486", "#5E6466", "#9EA2A0", "#6E7476", "#54595B"); (r.SideFin, r.Grooves, r.Patches, r.PatchSize, r.PatchColor, r.BellySharp, r.Mottle, r.Size) = (0.36f, 0.3f, 0.26f, 0.09f, "#C8C4B4", 0, 1, 13); }),
        ],
        ["Blue whale"] =
        [
            ("Blue", _ => { }),
            ("Fin whale", r => { Finned(r, "#4A5158", "#363C42", "#EDEEEA", "#424950", "#32383E"); (r.BellySharp, r.BellyHeight, r.Patches, r.DorsalFin, r.Size) = (0.7f, 0.30f, 0, 0.09f, 20); }),
        ],
        ["Sperm whale"] = [("Grey", _ => { }), ("White", r => Finned(r, "#DCDAD4", "#CFCCC4", "#ECEAE4", "#D2CFC8", "#BAB6AE"))],
        ["Seal"] =
        [
            ("Harbour", _ => { }),
            ("Grey", r => { Finned(r, "#6E7072", "#4C4E50", "#A8A8A2", "#5E6062", "#48494B"); (r.Spots, r.SpotSize, r.MuzzleLength, r.StripeColor, r.Size) = (0.32f, 0.18f, 0.095f, "#2E3032", 2.2f); }),
            ("Harp", r => { Finned(r, "#DCDCD4", "#C8C8C0", "#EEEEE8", "#B4B4AE", "#8A8A86"); (r.Spots, r.PatchColor, r.Patches, r.PatchSize, r.FaceMask, r.MuzzleColor) = (0, "#2A2624", 0.34f, 0.44f, 0.5f, "#2A2624"); }),
            ("Snow white pup", r => { Finned(r, "#F4F1E8", "#ECE8DC", "#FBFAF5", "#DAD6CA", "#B4B0A6"); (r.Spots, r.HeadSize, r.MuzzleLength, r.EyeSize, r.Size) = (0, 0.180f, 0.060f, 0.042f, 0.9f); }),
            ("Leopard", r => { Finned(r, "#7A828A", "#4E565E", "#D8DADA", "#626A72", "#4A5058"); (r.MuzzleLength, r.HeadSize, r.HeadHeight, r.ChestDepth, r.ChestWidth, r.Teeth, r.EyeSize, r.SideFin, r.Size) = (0.125f, 0.165f, 0.05f, 0.44f, 0.46f, 0.036f, 0.018f, 0.40f, 3.0f); }),
        ],
        ["Sea lion"] =
        [
            ("Brown", _ => { }),
            ("Golden", r => Finned(r, "#A8824E", "#8A683C", "#C49E68", "#54402E", "#3E2F24")),
            ("Black", r => Finned(r, "#2E2826", "#201C1B", "#3E3532", "#1E1A19", "#141211")),
            ("Fur seal", r => { Finned(r, "#5E5248", "#443A33", "#8C7A66", "#3A322D", "#2A2522"); (r.BodyFur, r.EarLength, r.MuzzleLength, r.Size) = (0.45f, 0.055f, 0.095f, 1.6f); }),
            ("Bull with a mane", r => { Finned(r, "#6E5238", "#523A28", "#7E6242", "#30261F", "#241D19"); (r.NeckThickness, r.ChestDepth, r.ChestWidth, r.HeadSize, r.Size) = (0.250f, 0.60f, 0.58f, 0.150f, 3.0f); }),
        ],
        ["Walrus"] =
        [
            ("Cinnamon", _ => { }),
            ("Pink", r => { Finned(r, "#C88E7C", "#B47A68", "#DCA896", "#A06A5A", "#80544A"); }),
            ("Grey-brown", r => Finned(r, "#7E6A5C", "#665448", "#9A8474", "#5E4C42", "#483A34")),
            ("Cow", r => (r.TuskLength, r.Size, r.NeckThickness) = (0.22f, 2.6f, 0.235f)),
        ],
        ["Elephant seal"] =
        [
            ("Bull", _ => { }),
            ("Cow", r => { (r.NoseBag, r.Size) = (0, 2.8f); (r.ChestDepth, r.ChestWidth, r.NeckThickness, r.EyeSize) = (0.54f, 0.56f, 0.215f, 0.026f); }),
            ("Grey bull", r => Finned(r, "#6E7070", "#55585A", "#949490", "#4E5052", "#3C3E40")),
        ],
        ["Tarantula"] =
        [
            ("Brown", _ => { }),
            ("Mexican red-knee", r => { Chitin(r, "#8A5A34", "#1E1815", "#1C1613", "#211A17"); (r.FootColor, r.Knees, r.HornColor) = ("#D9601E", 1, "#2A201B"); }),
            ("Goliath", r => { Chitin(r, "#4A3020", "#5E3A24", "#4A2E1E", "#4E3222"); (r.Size, r.LegThickness, r.AbdomenLength, r.FurLength, r.LegFur) = (0.28f, 0.130f, 1.42f, 0.17f, 0.7f); }),
            ("Cobalt blue", r => { Chitin(r, "#4E5560", "#2E3238", "#2A2C31", "#2450B8"); (r.LegLength, r.BodyFur, r.LegFur, r.FurLength) = (2.55f, 0.55f, 0.35f, 0.14f); }),
            ("Chilean rose", r => { Chitin(r, "#C08872", "#6A5048", "#5A443E", "#8A6A5E"); (r.HornColor, r.FurLift) = ("#7A5A4E", 0.55f); }),
            ("Zebra", r => { Chitin(r, "#2A2320", "#211B19", "#1E1816", "#241D1A"); (r.StripeColor, r.LegRings) = ("#EADFC8", 1); }),
        ],
        ["Wolf spider"] =
        [
            ("Common", _ => { }),
            ("Sand", r => { Chitin(r, "#C2A878", "#D2BC90", "#E2D2B0", "#CDB485"); (r.StripeColor, r.BlazeColor, r.LegRings) = ("#94784E", "#E4D4AE", 0.4f); }),
            ("Black", r => { Chitin(r, "#2E2824", "#3A322C", "#26201D", "#2C2622"); (r.StripeColor, r.BlazeColor, r.LegRings) = ("#181412", "#8E8070", 0); }),
        ],
        ["Jumping spider"] =
        [
            ("Bold", _ => { }),
            ("Zebra", r => { Chitin(r, "#2A2725", "#24211F", "#8A8278", "#5A524A"); (r.HornColor, r.BlazeColor, r.BackLine, r.Stripes, r.StripeSize, r.StripeWild) = ("#4A3C30", "#F2EEE6", 0, 0.42f, 0.40f, 0); }),
            ("Red", r => { Chitin(r, "#B8331E", "#C23A1E", "#3A2A24", "#2E2622"); (r.HornColor, r.StripeColor) = ("#3FA088", "#1E1614"); }),
            ("Peacock", r =>
            {
                Chitin(r, "#2C4E8C", "#1E7FC4", "#D8C8A0", "#6A5A48");
                (r.StripeColor, r.BlazeColor, r.HornColor, r.EyeColor) = ("#E8501E", "#F0B030", "#D8C8A8", "#10181C");
                (r.Size, r.BackLine, r.Leaf, r.ShellBand, r.LegRings, r.BodyFur) = (0.014f, 0, 0.62f, 0.6f, 0.3f, 0.35f);
            }),
        ],
        ["Black widow"] =
        [
            ("Black", _ => { }),
            ("Redback", r => (r.BackLine, r.Hourglass) = (0.75f, 0.8f)),
            ("Brown", r => { Chitin(r, "#8A6A48", "#7E5E40", "#8A6C4C", "#A07E58"); (r.StripeColor, r.LegRings, r.HornColor) = ("#E07A24", 0.5f, "#5A4230"); }),
            ("Thirteen-spot", r => (r.Spots, r.SpotSize, r.Hourglass) = (0.55f, 0.62f, 0)),
        ],
        ["Garden spider"] =
        [
            ("Cross", _ => { }),
            ("Wasp", r =>
            {
                Chitin(r, "#C8C0B0", "#F0C81E", "#4A3A20", "#D8B870");
                (r.StripeColor, r.Leaf, r.PaleCross, r.Stripes, r.StripeSize, r.StripeWild) = ("#161210", 0, 0, 0.40f, 0.32f, 0.15f);
                (r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight, r.AbdomenPoint, r.AbdomenTilt) = (1.85f, 1.10f, 0.95f, 0.6f, 8);
            }),
            ("Green", r => { Chitin(r, "#8A9A4A", "#A8C83A", "#7A9030", "#A8A860"); (r.StripeColor, r.Leaf, r.PaleCross, r.LegRings) = ("#E8E070", 0.3f, 0, 0); }),
            ("Marbled", r => { Chitin(r, "#C88838", "#F0A020", "#5A3A20", "#D87828"); (r.StripeColor, r.BlazeColor, r.PaleCross, r.AbdomenWidth) = ("#5A2E48", "#FFF0C0", 0.5f, 1.55f); }),
        ],
        ["House spider"] =
        [
            ("House", _ => { }),
            ("Giant", r => { Chitin(r, "#6E5236", "#54412E", "#8A7252", "#75593A"); (r.Size, r.LegLength, r.StripeColor) = (0.12f, 4.5f, "#B09468"); }),
            ("Cellar", r =>
            {
                // Daddy long-legs: a grain of rice on eight threads.
                Chitin(r, "#C8B898", "#B8A888", "#C4B698", "#B8A27C");
                (r.LegLength, r.LegThickness, r.Stance, r.LegSpread, r.AbdomenLength, r.AbdomenWidth, r.AbdomenHeight, r.AbdomenPoint) = (6.6f, 0.026f, 1.55f, 0.62f, 1.75f, 0.72f, 0.70f, 0.1f);
                (r.CarapaceWidth, r.Jaws, r.Feelers, r.FurShare, r.StripeColor, r.Leaf, r.Knees, r.FootColor) = (0.86f, 0.5f, 0.6f, 0, "#8A7A60", 0.25f, 0.8f, "#5A4A36");
            }),
        ],
        ["Python"] =
        [
            ("Burmese", _ => { }),
            ("Ball", r =>
            {
                (r.Size, r.ChestDepth, r.ChestWidth, r.Coil, r.HeadSize) = (1.3f, 0.260f, 0.265f, 1, 0.090f);
                Scales(r, "#C0935A", "#A8804A", "#EFE4CC", "#5A3F28", "#2C1E16");
                (r.Diamonds, r.StripeSize, r.StripeWild, r.MarkEdge, r.EdgeColor) = (1, 0.36f, 1, 0.20f, "#E2BE80");
            }),
            ("Albino", r =>
            {
                Scales(r, "#F6EBCB", "#F6EBCB", "#FFFBF0", "#F7E6B8", "#F0B82E");
                (r.EdgeColor, r.EyeColor, r.Mottle) = ("#FFF8E4", "#C8505A", 0.1f);
            }),
            ("Green tree", r =>
            {
                (r.Size, r.ChestDepth, r.ChestWidth, r.Coil) = (1.6f, 0.190f, 0.180f, 1);
                Scales(r, "#4DB02E", "#3E9C28", "#E2E07A", "#56B836", "#F2F0DC");
                (r.Diamonds, r.MarkEdge, r.Spots, r.SpotSize) = (0, 0, 0.42f, 0.13f);
            }),
        ],
        ["Boa"] =
        [
            ("Red-tailed", _ => { }),
            ("Rainbow", r =>
            {
                Scales(r, "#B4511E", "#A6461A", "#E4C49A", "#B85A26", "#1E1210");
                (r.Diamonds, r.MarkEdge, r.Spots, r.SpotSize, r.TailTip, r.Size) = (0, 0, 0.50f, 0.19f, 0, 1.7f);
            }),
            ("Emerald", r =>
            {
                Scales(r, "#2E9A4A", "#26883E", "#E8E58C", "#36A452", "#EAF2E0");
                (r.Diamonds, r.MarkEdge, r.StripeSize, r.TailTip, r.Coil, r.Size) = (0.22f, 0, 0.30f, 0, 1, 1.8f);
            }),
        ],
        ["Sea snake"] =
        [
            ("Banded", _ => { }),
            ("Yellow-bellied", r =>
            {
                Scales(r, "#1C1B1C", "#141314", "#EFC52E", "#1C1B1C", "#141314");
                (r.Stripes, r.BellyHeight, r.FaceMask) = (0, 0.80f, 0);
            }),
        ],
        ["Chicken"] =
        [
            ("Brown", _ => { }),
            ("White", r =>
            {
                Body(r, "#F0ECE2", "#E9E3D6", "#F5F2EA");
                (r.WingTipColor, r.TailColor, r.DownColor) = ("#E3DCCB", "#EDE8DC", "#F4D964");
                r.Comb *= 1.35f;
            }),
            ("Black", r =>
            {
                Body(r, "#2A2829", "#1F2A2A", "#2E2B2B");
                (r.WingColor, r.WingTipColor, r.TailColor) = ("#232E2D", "#1B1A1C", "#1C2B29");
                (r.LegColor, r.BeakColor, r.DownColor) = ("#5C5A57", "#6A6258", "#3A3431");
            }),
            ("Speckled", r =>
            {
                Body(r, "#6E3320", "#5E2A1B", "#7A3C26");
                (r.WingColor, r.WingTipColor, r.TailColor, r.StripeColor) = ("#642D1C", "#2C1F1B", "#33211B", "#F3EDE0");
                (r.Speckles, r.LegColor, r.BeakColor, r.DownColor) = (1, "#E3C3AE", "#D8B79A", "#9A6238");
            }),
            ("Light Sussex", r =>
            {
                Body(r, "#F1EDE3", "#EAE5D9", "#F6F3EC");
                (r.NeckColor, r.Hackle, r.WingTipColor, r.TailColor) = ("#2B2929", 0.42f, "#33302F", "#242324");
                (r.HeadColor, r.LegColor, r.BeakColor, r.DownColor) = ("#EFEAE0", "#E8CDBB", "#DCC3AD", "#F3DD8A");
            }),
            ("Buff", r =>
            {
                Body(r, "#D9A050", "#CF9342", "#E6BC7C");
                (r.WingColor, r.WingTipColor, r.TailColor, r.DownColor) = ("#CC8F3F", "#B27A34", "#B97F36", "#F0CE74");
            }),
            ("Blue", r =>
            {
                Body(r, "#7E8790", "#5F6871", "#99A1A8");
                (r.HeadColor, r.NeckColor, r.WingColor, r.WingTipColor, r.TailColor) = ("#4B535C", "#4F5862", "#717A84", "#525B65", "#58616B");
                (r.LegColor, r.BeakColor, r.DownColor) = ("#6B6C70", "#7A746C", "#A9A79F");
            }),
        ],
        // The same breeds as the hens, in the same order, so that one seed gives a matching pair.
        ["Rooster"] =
        [
            ("Brown", _ => { }),
            ("White", r =>
            {
                Body(r, "#F0ECE2", "#E9E3D6", "#F5F2EA");
                (r.WingBarColor, r.WingTipColor, r.TailColor, r.DownColor) = ("#E9E3D6", "#E3DCCB", "#EDE8DC", "#F4D964");
            }),
            ("Black", r =>
            {
                Body(r, "#262526", "#1C2B2A", "#2A2829");
                (r.NeckColor, r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor) = ("#1F302E", "#213331", "#1D3F3A", "#1B1A1C", "#17332F");
                (r.LegColor, r.BeakColor, r.DownColor) = ("#5C5A57", "#6A6258", "#3A3431");
            }),
            ("Speckled", r =>
            {
                Body(r, "#6E3320", "#5E2A1B", "#5A2919");
                (r.HeadColor, r.NeckColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.StripeColor) = ("#8A4524", "#8A4524", "#1F3B36", "#2C1F1B", "#1B322E", "#F3EDE0");
                (r.Speckles, r.LegColor, r.BeakColor, r.DownColor) = (1, "#E3C3AE", "#D8B79A", "#9A6238");
            }),
            ("Light Sussex", r =>
            {
                Body(r, "#F1EDE3", "#EAE5D9", "#F6F3EC");
                (r.NeckColor, r.Hackle, r.WingBarColor, r.WingTipColor, r.TailColor) = ("#2B2929", 0.42f, "#EAE5D9", "#33302F", "#1E2625");
                (r.HeadColor, r.LegColor, r.BeakColor, r.DownColor) = ("#EFEAE0", "#E8CDBB", "#DCC3AD", "#F3DD8A");
            }),
            ("Buff", r =>
            {
                Body(r, "#D9A050", "#C98436", "#E0B06A");
                (r.NeckColor, r.HeadColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.DownColor) = ("#DB9A40", "#DB9A40", "#B9752C", "#A9702E", "#8E5A2A", "#F0CE74");
            }),
            ("Blue", r =>
            {
                Body(r, "#7E8790", "#4F5964", "#8D969E");
                (r.HeadColor, r.NeckColor, r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor) = ("#424B55", "#465059", "#59636E", "#465059", "#525B65", "#434D58");
                (r.LegColor, r.BeakColor, r.DownColor) = ("#6B6C70", "#7A746C", "#A9A79F");
            }),
        ],
        ["Duck"] =
        [
            ("Mallard", _ => { }),
            ("Brown", r =>
            {
                Body(r, "#97744F", "#6E5236", "#B8976E");
                (r.HeadColor, r.NeckColor, r.HeadCap, r.NeckRing) = ("#8A6B4A", "#9C7A55", 0.3f, 0);
                (r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor) = ("#4E3C2A", "#A58865", "#C27A35", "#DB7A2A");
                (r.StripeColor, r.Speckles, r.BackStripe) = ("#4A3421", 0.8f, 1);
            }),
            ("White", r =>
            {
                Body(r, "#F1EEE5", "#EAE6DB", "#F5F3EC");
                (r.NeckRing, r.WingBar, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.DownColor) = (0, 0, "#E2DDD0", "#F1EEE5", "#EE9A2E", "#EE8A26", "#F6DC5E");
            }),
            ("Black", r =>
            {
                Body(r, "#22262A", "#1C2B2A", "#26282A");
                (r.HeadColor, r.NeckColor, r.WingColor, r.WingBarColor, r.WingTipColor, r.TailColor) = ("#16392F", "#1B342E", "#1E3330", "#1F5A4B", "#1A1C1F", "#1C2B2A");
                (r.NeckRing, r.BeakColor, r.LegColor, r.DownColor) = (0, "#33363A", "#4A4038", "#3B3833");
            }),
            ("Blue", r =>
            {
                Body(r, "#7F8993", "#68727D", "#929BA3");
                (r.HeadColor, r.HeadCap, r.NeckColor, r.BreastColor, r.BreastPatch, r.Hackle) = ("#4A545F", 0.45f, "#EEEBE3", "#EEEBE3", 0.45f, 0.45f);
                (r.NeckRing, r.WingBarColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.DownColor) = (0, "#55606C", "#EDEAE2", "#747E88", "#6E7C6A", "#C9803C", "#9A9B95");
            }),
        ],
        ["Goose"] =
        [
            ("White", _ => { }),
            ("Grey", r =>
            {
                Body(r, "#9A9087", "#7D736B", "#C4BDB3");
                (r.HeadColor, r.NeckColor, r.HeadCap, r.Hackle, r.BreastColor, r.BreastPatch, r.BackStripe) = ("#857A71", "#8F857B", 0.2f, 0.5f, "#A79D93", 0.4f, 1);
                (r.WingColor, r.WingTipColor, r.TailColor, r.EyeColor, r.DownColor) = ("#80766D", "#4D4640", "#E4E0D8", "#2A1C14", "#B5A766");
            }),
            ("Saddleback", r =>
            {
                (r.HeadColor, r.NeckColor, r.HeadCap, r.Hackle) = ("#6F665E", "#6F665E", 0.3f, 0.35f);
                (r.BackColor, r.BackStripe, r.WingColor, r.WingTipColor) = ("#7A7067", 1, "#7D736B", "#E8E4DB");
            }),
        ],
        ["Turkey"] =
        [
            ("Bronze", _ => { }),
            ("White", r =>
            {
                Body(r, "#EFEBE1", "#E8E2D5", "#F4F1E9");
                (r.HeadColor, r.MuzzleColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.TailTipColor, r.LegColor) = ("#A9BCC6", "#B4C6CF", "#E8E2D5", "#DCD5C6", "#EAE5D9", "#F6F4EE", "#D9A99A");
                r.DownColor = "#F0DB84";
            }),
            ("Red", r =>
            {
                Body(r, "#7A3420", "#6A2B1A", "#8A4028");
                (r.HeadColor, r.WingBarColor, r.WingTipColor, r.TailColor, r.TailTipColor, r.LegColor) = ("#6F93A8", "#EFE7D8", "#E3D7C2", "#EDE5D6", "#A5532F", "#C08A78");
                r.DownColor = "#C98A4E";
            }),
        ],
        ["Pigeon"] =
        [
            ("Blue bar", _ => { }),
            ("Chequered", r =>
            {
                Body(r, "#6E7986", "#66717E", "#7C8794");
                (r.HeadColor, r.NeckColor, r.BreastColor, r.WingColor, r.StripeColor, r.Speckles) = ("#414C5A", "#35604F", "#66586E", "#808B98", "#2C323B", 0.9f);
            }),
            ("Red", r =>
            {
                Body(r, "#C9B5AB", "#BCA398", "#D4C4BB");
                (r.HeadColor, r.NeckColor, r.BreastColor, r.WingColor, r.WingBarColor) = ("#9C6450", "#8E4A3C", "#A8705E", "#CDBAB0", "#8A4030");
                (r.WingTipColor, r.TailColor, r.TailTipColor, r.BeakColor) = ("#B9A79E", "#C7B6AD", "#C7B6AD", "#B79A8C");
            }),
            ("White", r =>
            {
                Body(r, "#F2F0EA", "#ECE9E1", "#F6F4EF");
                (r.WingBar, r.WingTipColor, r.TailColor, r.TailTipColor, r.BeakColor, r.EyeColor) = (0, "#E4E0D6", "#F0EDE6", "#F0EDE6", "#D8B8A8", "#3A1E14");
            }),
            ("Black", r =>
            {
                Body(r, "#33363D", "#2C2F36", "#383B42");
                (r.HeadColor, r.NeckColor, r.BreastColor) = ("#2A2E36", "#2B5145", "#4A3C52");
                (r.WingBar, r.WingTipColor, r.TailColor, r.TailTipColor) = (0, "#212328", "#2B2E35", "#1F2126");
            }),
            ("Pied", r =>
            {
                Body(r, "#5E6874", "#56606C", "#EFECE5");
                (r.HeadColor, r.NeckColor, r.BreastColor, r.WingColor) = ("#F0EEE8", "#46685F", "#F0EEE8", "#737E8B");
                (r.BreastPatch, r.WingBarColor, r.WingTipColor, r.TailColor, r.TailTipColor) = (0.4f, "#F0EEE8", "#EDEAE3", "#EDEAE3", "#EDEAE3");
            }),
        ],
        ["Eagle"] =
        [
            ("Bald", _ => { }),
            ("Golden", r =>
            {
                Body(r, "#53361F", "#432A19", "#4A2F1C");
                (r.HeadColor, r.NeckColor, r.HeadCap, r.Hackle) = ("#A8713A", "#8A5A2E", 0.55f, 0.35f);
                (r.WingColor, r.WingTipColor, r.TailColor, r.TailTipColor, r.TailTip) = ("#5E3F26", "#2B1D15", "#6B5340", "#2B1D15", 0.35f);
                (r.BeakColor, r.BeakTipColor, r.BeakTip, r.EyeColor) = ("#D9AE45", "#2A2826", 1, "#C98A35");
            }),
            ("White-tailed", r =>
            {
                Body(r, "#75593F", "#5F4731", "#614935");
                (r.HeadColor, r.NeckColor, r.HeadCap, r.Hackle) = ("#C2A783", "#A18461", 0.5f, 0.45f);
                (r.WingColor, r.WingTipColor, r.EyeColor) = ("#6C523A", "#33261D", "#E3CB72");
            }),
        ],
        ["Owl"] =
        [
            ("Eagle owl", _ => { }),
            ("Snowy", r =>
            {
                Body(r, "#F0EEE8", "#E9E6DE", "#F6F5F1");
                (r.EarTufts, r.MuzzleColor, r.StripeColor, r.Speckles) = (0, "#F8F7F3", "#4B4640", 0.7f);
                (r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.EyeColor, r.DownColor) = ("#DDD9CF", "#EFECE5", "#2B2A2B", "#F0EDE5", "#F2C21E", "#B9B5AE");
            }),
            ("Barn", r =>
            {
                Body(r, "#F5F0E4", "#C08E4A", "#F7F3EA");
                (r.EarTufts, r.HeadColor, r.MuzzleColor, r.BareFace, r.StripeColor, r.Speckles) = (0, "#D6A055", "#F7F3EA", 0.12f, "#6B5236", 0.35f);
                (r.WingColor, r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.EyeColor) = ("#CB994F", "#A58A66", "#D9B273", "#D9C3A9", "#E9D9C0", "#1D1512");
                (r.EyeSize, r.DownColor) = (r.EyeSize * 0.85f, "#F1EDE4");
            }),
            ("Tawny", r =>
            {
                Body(r, "#7E5638", "#5E3F2A", "#B99A78");
                (r.EarTufts, r.MuzzleColor, r.BreastColor, r.StripeColor, r.Speckles) = (0, "#B08C69", "#A07C5A", "#3A271B", 1);
                (r.WingTipColor, r.TailColor, r.BeakColor, r.LegColor, r.EyeColor) = ("#4A3424", "#6B4A32", "#C9B383", "#C2A98B", "#1A1110");
            }),
        ],
        ["Crow"] =
        [
            ("Black", _ => { }),
            ("Hooded", r =>
            {
                Body(r, "#A3A19D", "#9A9894", "#A9A7A3");
                (r.HeadColor, r.NeckColor, r.HeadCap, r.Hackle, r.BreastColor, r.BreastPatch) = ("#1F2126", "#1F2126", 0.7f, 0.2f, "#1F2126", 0.28f);
                r.WingColor = "#22252D";
            }),
            ("Rook", r =>
            {
                (r.BeakColor, r.MuzzleColor, r.BareFace) = ("#A7A098", "#B9B2A9", 0.3f);
                (r.CoatColor, r.NeckColor, r.WingColor) = ("#25232E", "#2C2740", "#28263C");
            }),
        ],
        ["Seagull"] =
        [
            ("Herring", _ => { }),
            ("Black-headed", r =>
            {
                (r.HeadColor, r.HeadCap, r.WingColor, r.BackColor) = ("#4A2F25", 0.45f, "#B4BDC6", "#BCC4CB");
                (r.BeakColor, r.BeakTip, r.LegColor, r.EyeColor) = ("#A8322A", 0, "#B23A30", "#1D1310");
            }),
            ("Black-backed", r =>
            {
                (r.BackColor, r.WingColor, r.WingTipColor, r.LegColor) = ("#3A3E45", "#33373E", "#1A1B1E", "#E5B93C");
            }),
        ],
        // Coats first, then breeds with a build of their own.
        ["Horse"] =
        [
            ("Bay", _ => { }),
            ("Chestnut", r =>
            {
                Coat(r, "#8E4A25", "#7A3C1C", "#A0623A", "#8A4824", "#7A4226", "#8E4A25");
                (r.HairColor, r.SockHeight, r.Blaze) = ("#9A5A30", 0.15f, 0.7f);
            }),
            ("Black", r =>
            {
                Coat(r, "#25211F", "#1C1918", "#2C2725", "#1A1716", "#1E1A19", "#161312");
                (r.HairColor, r.Blaze) = ("#151211", 0.3f);
            }),
            ("Grey", r =>
            {
                Coat(r, "#C9C8C4", "#B4B3B0", "#DAD9D5", "#7C7A78", "#6E6967", "#DEDCD6");
                (r.HairColor, r.Blaze, r.Mottle, r.FaceMask) = ("#D8D6D0", 0, 0.45f, 0.35f);
            }),
            ("Palomino", r =>
            {
                Coat(r, "#D3A052", "#C48F43", "#E2BC7E", "#D8AB65", "#B88A5A", "#F1E6CC");
                (r.HairColor, r.Blaze) = ("#F1E6CC", 0.6f);
            }),
            ("Pinto", r =>
            {
                Coat(r, "#6E3D22", "#5E301A", "#7A4A2C", "#EFE9DD", "#4A2D20", "#EFE9DD");
                (r.HairColor, r.Patches, r.PatchSize, r.SockHeight, r.Blaze) = ("#2A1C16", 0.48f, 0.42f, 0.55f, 0.7f);
            }),
            ("Appaloosa", r =>
            {
                Coat(r, "#E6E0D4", "#D8D0C2", "#EAE5DB", "#8A6C56", "#8C6E5C", "#8A6248");
                (r.HairColor, r.StripeColor, r.Spots, r.SpotSize) = ("#7A5640", "#5E3A26", 0.42f, 0.13f);
                (r.Blaze, r.SockHeight, r.BackStripe) = (0, 0.3f, 0);
            }),
            ("Arabian", r =>
            {
                Coat(r, "#E4E1DA", "#D6D2CA", "#ECEAE4", "#A9A49D", "#5C5552", "#EFEDE7");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (1.48f, 0.76f, 0.41f, 0.27f, 0.36f, 0.30f);
                (r.LegThickness, r.FootSize, r.NeckLength, r.NeckAngle, r.NeckThickness) = (0.038f, 0.046f, 0.60f, 54, 0.100f);
                (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.Brow, r.EyeSize, r.TailAngle) = (0.093f, 0.255f, 0.058f, 0.45f, 0.024f, 45);
                (r.HairColor, r.Blaze, r.FaceMask) = ("#F0EEE8", 0, 0.45f);
            }),
            ("Akhal-Teke", r =>
            {
                Coat(r, "#C99A56", "#B88543", "#DCB87E", "#B98A4C", "#8C6238", "#3A2A1E");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (1.58f, 0.82f, 0.39f, 0.25f, 0.33f, 0.28f);
                (r.LegThickness, r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.MuzzleLength) = (0.037f, 0.66f, 58, 0.092f, 0.086f, 0.30f);
                (r.ManeLength, r.TailHair, r.HairColor, r.Blaze, r.SockHeight) = (0.22f, 0.5f, "#4A3524", 0.3f, 0.2f);
            }),
            ("Friesian", r =>
            {
                Coat(r, "#1C1A1B", "#141213", "#211F20", "#121011", "#171516", "#0E0D0D");
                (r.Size, r.ChestDepth, r.ChestWidth, r.HipWidth, r.LegThickness, r.FootSize) = (1.62f, 0.48f, 0.35f, 0.38f, 0.050f, 0.060f);
                (r.NeckAngle, r.NeckThickness, r.ManeLength, r.TailHair, r.HairColor, r.Blaze) = (56, 0.128f, 0.60f, 1, "#100E0F", 0);
                (r.LegFur, r.FurLength, r.FurLift, r.FurShare) = (0.8f, 0.11f, 0.2f, 0.34f);
            }),
            ("Shire", r =>
            {
                Coat(r, "#4A2C1E", "#3A2117", "#5A382A", "#EFEAE0", "#3A241B", "#1A1413");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (1.80f, 0.82f, 0.52f, 0.42f, 0.48f, 0.46f);
                (r.LegThickness, r.ThighSize, r.FootSize, r.NeckThickness, r.NeckAngle, r.StrideLength) = (0.064f, 0.21f, 0.078f, 0.145f, 50, 1.0f);
                (r.HeadSize, r.MuzzleThickness, r.MuzzleTaper, r.SockHeight, r.Blaze, r.HairColor) = (0.098f, 0.082f, 0.92f, 0.42f, 0.95f, "#1A1413");
                (r.LegFur, r.FurLength, r.FurLift, r.FurShare) = (1, 0.13f, 0.25f, 0.36f);
            }),
            ("Haflinger", r =>
            {
                Coat(r, "#B06A34", "#9E5C2B", "#C98C56", "#C08450", "#9C6A48", "#F2E8D2");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.LegThickness) = (1.42f, 0.50f, 0.37f, 0.46f, 0.41f, 0.050f);
                (r.NeckLength, r.NeckThickness, r.MuzzleLength, r.ManeLength, r.HairColor, r.Blaze) = (0.52f, 0.130f, 0.265f, 0.46f, "#F2E8D2", 0.8f);
            }),
            ("Fjord", r =>
            {
                Coat(r, "#C9A878", "#B7935F", "#DCC49E", "#5A4838", "#E0CDAE", "#4A3A2E");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.LegThickness) = (1.40f, 0.51f, 0.38f, 0.47f, 0.42f, 0.052f);
                (r.NeckLength, r.NeckAngle, r.NeckThickness, r.MuzzleLength) = (0.50f, 50, 0.138f, 0.255f);
                // The mane is cut short and stands up.
                (r.ManeLength, r.NeckCrest, r.FurLength, r.FurLift, r.HairColor) = (0, 1, 0.13f, 0.9f, "#4A382A");
                (r.BackStripe, r.Blaze, r.SockHeight) = (0.2f, 0, 0.36f);
            }),
            ("Shetland pony", r =>
            {
                Coat(r, "#4E3022", "#3E251A", "#5E3D2C", "#33221A", "#3E281E", "#D8C29A");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0.98f, 0.92f, 0.57f, 0.42f, 0.54f, 0.46f);
                (r.LegThickness, r.FootSize, r.WristHeight, r.HockHeight, r.NeckLength, r.NeckThickness) = (0.060f, 0.064f, 0.24f, 0.30f, 0.48f, 0.155f);
                (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EarLength, r.EyeSize, r.ManeLength) = (0.120f, 0.285f, 0.084f, 0.12f, 0.028f, 0.56f);
                (r.HairColor, r.Blaze, r.TailHair) = ("#D8C29A", 0, 1);
            }),
        ],
        // Everything is measured in shoulder heights, so short legs mean large numbers.
        ["Dog"] =
        [
            ("Farm dog", _ => { }),
            ("Labrador", r =>
            {
                Coat(r, "#D9B87C", "#C9A366", "#EAD6AE", "#DDBF88", "#D2B07A", "#D9B87C");
                (r.Size, r.ChestDepth, r.ChestWidth, r.NeckThickness, r.LegThickness, r.MuzzleThickness) = (0.58f, 0.49f, 0.33f, 0.130f, 0.058f, 0.088f);
                (r.EarLength, r.TailCurl, r.TailAngle, r.TailThickness, r.FurShare) = (0.17f, 20, 40, 0.060f, 0.06f);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0, 0.2f, 0, 0);
            }),
            ("Golden retriever", r =>
            {
                Coat(r, "#C98B45", "#B87936", "#E3BC84", "#D09A58", "#C48848", "#E0B679");
                (r.Size, r.ChestDepth, r.ChestWidth, r.NeckThickness, r.TailCurl, r.TailAngle) = (0.58f, 0.49f, 0.33f, 0.125f, 40, 35);
                (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur, r.TailFur, r.TailBrush) = (0.30f, 0.13f, 0.9f, 0.9f, 1, 0.5f);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0, 0.5f, 0, 0.3f);
            }),
            ("German shepherd", r =>
            {
                Coat(r, "#A8743E", "#2A211C", "#B98A56", "#B07E48", "#231B17", "#1E1815");
                (r.Size, r.BodyLength, r.HipHeight, r.ChestDepth, r.HeadAngle, r.MuzzleLength) = (0.63f, 0.98f, 0.93f, 0.46f, 24, 0.20f);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.19f, 0.085f, 16, 6, 0.1f);
                (r.TailAngle, r.TailCurl, r.TailThickness, r.TailFur, r.FurShare, r.FurLength) = (72, 25, 0.062f, 0.7f, 0.20f, 0.10f);
                (r.BackStripe, r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.BellyHeight) = (0.3f, 0, 0.62f, 0, 0.3f, 0.42f);
                (r.Belt, r.PatchColor) = (0.86f, "#2A211C"); // the saddle
            }),
            ("Husky", r =>
            {
                Coat(r, "#6F757B", "#3F444A", "#F1EFEA", "#F1EFEA", "#F1EFEA", "#D8D8D5");
                (r.Size, r.ChestDepth, r.NeckThickness, r.Ruff, r.MuzzleLength) = (0.58f, 0.46f, 0.125f, 0.4f, 0.165f);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.15f, 0.080f, 14, 2, 0.1f);
                (r.TailAngle, r.TailCurl, r.TailThickness, r.TailFur, r.FurShare, r.FurLength) = (-30, 170, 0.075f, 1, 0.28f, 0.11f);
                (r.BackStripe, r.FaceMask, r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.BellyHeight) = (0.7f, 0.42f, 0.35f, 0.4f, 0.8f, 0.5f, 0.38f);
                (r.EyeColor, r.InnerEarColor) = ("#6FA8D0", "#D9BFB2");
            }),
            ("Border collie", r =>
            {
                Coat(r, "#232021", "#1A1819", "#F2EEE6", "#F2EEE6", "#F2EEE6", "#F4F0E8");
                (r.Size, r.ChestDepth, r.MuzzleLength, r.TailAngle, r.TailCurl) = (0.52f, 0.44f, 0.185f, 62, 40);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.15f, 0.080f, 52, 25, 0.3f);
                (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur, r.TailFur) = (0.32f, 0.14f, 1, 0.6f, 1);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0.6f, 0.5f, 1, 0.42f, 0.3f);
            }),
            ("Bernese", r =>
            {
                Coat(r, "#262122", "#1D191A", "#F0EAE0", "#A0582C", "#F0EAE0", "#F2ECE2");
                (r.Size, r.ChestDepth, r.ChestWidth, r.HipWidth, r.NeckThickness, r.LegThickness) = (0.67f, 0.51f, 0.36f, 0.33f, 0.140f, 0.064f);
                (r.HeadSize, r.MuzzleThickness, r.TailAngle, r.TailCurl) = (0.155f, 0.092f, 65, 30);
                (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur, r.TailFur) = (0.30f, 0.14f, 1, 0.7f, 1);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0.55f, 0.5f, 0.7f, 0.42f, 0.15f);
            }),
            ("Dalmatian", r =>
            {
                Coat(r, "#F3F0EA", "#EFECE5", "#F6F4EF", "#F3F0EA", "#F3F0EA", "#F3F0EA");
                (r.Size, r.HeadSize, r.TailCurl, r.TailAngle, r.TailThickness, r.FurShare) = (0.60f, 0.135f, 50, 40, 0.036f, 0);
                (r.StripeColor, r.Spots, r.SpotSize, r.BackStripe, r.Mottle) = ("#231F1F", 0.44f, 0.125f, 0, 0);
                (r.Blaze, r.MuzzleBand, r.Bib, r.TailTip) = (0, 0, 0, 0);
            }),
            ("Rottweiler", r =>
            {
                Coat(r, "#231E1E", "#1A1616", "#2A2323", "#9A5328", "#94502A", "#1A1616");
                (r.Size, r.ChestDepth, r.ChestWidth, r.HipWidth, r.NeckThickness, r.LegThickness) = (0.65f, 0.52f, 0.39f, 0.34f, 0.155f, 0.068f);
                (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.Cheeks, r.EarLength, r.FurShare) = (0.165f, 0.155f, 0.098f, 0.8f, 0.15f, 0);
                (r.TailCurl, r.TailAngle, r.TailThickness) = (30, 45, 0.045f);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0.5f, 0, 0.32f, 0);
            }),
            ("Greyhound", r =>
            {
                Coat(r, "#8B8D92", "#76787E", "#C9C9C8", "#9A9B9E", "#A9A9AA", "#8B8D92");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Arch) = (0.72f, 0.90f, 0.45f, 0.22f, 0.25f, 0.21f, 0.03f);
                (r.LegThickness, r.FootSize, r.NeckLength, r.NeckThickness, r.HeadSize) = (0.036f, 0.050f, 0.47f, 0.080f, 0.098f);
                (r.MuzzleLength, r.MuzzleThickness, r.Brow, r.EarLength, r.EarTilt, r.EyeSize) = (0.20f, 0.052f, 0.3f, 0.10f, 60, 0.020f);
                (r.TailLength, r.TailThickness, r.TailAngle, r.TailCurl, r.FurShare, r.StrideLength) = (0.68f, 0.022f, 80, 60, 0, 1.15f);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0, 0.4f, 0, 0);
            }),
            ("Dachshund", r =>
            {
                Coat(r, "#7E4023", "#6A331B", "#94552F", "#84472A", "#7E4228", "#7E4023");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0.24f, 1.75f, 0.64f, 0.44f, 0.54f, 0.40f);
                (r.LegThickness, r.ThighSize, r.WristHeight, r.HockHeight, r.HockBack, r.FootSize) = (0.095f, 0.20f, 0.17f, 0.21f, 0.09f, 0.115f);
                (r.NeckLength, r.NeckThickness, r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize) = (0.62f, 0.20f, 0.235f, 0.36f, 0.115f, 0.042f);
                (r.Brow, r.EarLength, r.EarWidth, r.TailLength, r.TailThickness, r.TailCurl, r.TailAngle) = (0.3f, 0.38f, 0.17f, 0.95f, 0.060f, 45, 35);
                (r.FurShare, r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0, 0, 0, 0, 0);
            }),
            ("Corgi", r =>
            {
                Coat(r, "#C07A38", "#AE6A2C", "#F3ECE0", "#F3ECE0", "#F3ECE0", "#F3ECE0");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0.29f, 1.45f, 0.65f, 0.48f, 0.60f, 0.46f);
                (r.LegThickness, r.ThighSize, r.WristHeight, r.HockHeight, r.HockBack, r.FootSize) = (0.092f, 0.21f, 0.17f, 0.21f, 0.08f, 0.105f);
                (r.NeckLength, r.NeckThickness, r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize) = (0.50f, 0.21f, 0.235f, 0.25f, 0.115f, 0.042f);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.29f, 0.16f, 22, 0, 0.35f);
                (r.TailLength, r.TailCurl, r.TailAngle, r.TailThickness, r.FurLength, r.NeckFur) = (0.14f, 0, 20, 0.08f, 0.13f, 1);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.BellyHeight, r.TailTip) = (0.5f, 0.5f, 1, 0.24f, 0.3f, 0);
            }),
            ("Shiba", r =>
            {
                Coat(r, "#C67C3C", "#B56C2E", "#F4EBDC", "#F0E2CC", "#F4EBDC", "#F4EBDC");
                (r.Size, r.ChestDepth, r.NeckThickness, r.HeadSize, r.MuzzleLength, r.Cheeks) = (0.39f, 0.47f, 0.135f, 0.165f, 0.140f, 0.8f);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.135f, 0.085f, 22, -4, 0.1f);
                (r.TailLength, r.TailAngle, r.TailCurl, r.TailThickness, r.TailFur) = (0.58f, -50, 260, 0.075f, 0.6f);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0.6f, 0.9f, 0.18f, 0.2f);
            }),
            ("Poodle", r =>
            {
                Coat(r, "#E9E2D6", "#E3DBCD", "#EFE9DE", "#E6DED0", "#DDD2C2", "#EFE9DE");
                (r.Size, r.BodyLength, r.ChestDepth, r.LegThickness, r.NeckAngle, r.NeckLength) = (0.55f, 0.76f, 0.40f, 0.042f, 62, 0.42f);
                (r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.Brow, r.EarLength, r.EarWidth) = (0.115f, 0.20f, 0.054f, 0.4f, 0.24f, 0.11f);
                (r.Wool, r.WoolLumps, r.WoolCap, r.WoolColor, r.FurShare) = (0.050f, 0.075f, 1, "#EFE9DE", 0);
                (r.TailLength, r.TailCurl, r.TailAngle, r.TailThickness, r.TailBrush) = (0.38f, 20, -20, 0.075f, 1);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0, 0, 0, 0);
            }),
            ("Pug", r =>
            {
                Coat(r, "#D3B384", "#C2A070", "#DFC49A", "#D3B384", "#2A2220", "#C2A070");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth) = (0.28f, 1.02f, 0.64f, 0.52f, 0.56f, 0.46f);
                (r.LegThickness, r.NeckLength, r.NeckThickness, r.HeadSize, r.MuzzleLength, r.MuzzleThickness) = (0.070f, 0.34f, 0.190f, 0.235f, 0.055f, 0.130f);
                (r.MuzzleTaper, r.Cheeks, r.EyeSize, r.EarLength, r.EarWidth) = (0.9f, 0.9f, 0.052f, 0.15f, 0.10f);
                (r.TailLength, r.TailAngle, r.TailCurl, r.TailThickness, r.FurShare) = (0.42f, -40, 420, 0.060f, 0);
                (r.EyeRing, r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0.35f, 0, 0.95f, 0, 0, 0);
            }),
            ("Chihuahua", r =>
            {
                Coat(r, "#C99A66", "#B98852", "#EBDcC4", "#E2C9A4", "#E8D6BC", "#C99A66");
                (r.Size, r.BodyLength, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.LegThickness) = (0.20f, 0.90f, 0.45f, 0.32f, 0.36f, 0.046f);
                (r.NeckLength, r.NeckAngle, r.HeadSize, r.MuzzleLength, r.MuzzleThickness, r.EyeSize) = (0.38f, 58, 0.230f, 0.130f, 0.078f, 0.055f);
                (r.EarLength, r.EarWidth, r.EarSplay, r.EarTilt, r.EarRoundness) = (0.33f, 0.19f, 38, 0, 0.3f);
                (r.TailLength, r.TailCurl, r.TailAngle, r.TailThickness, r.FurShare) = (0.62f, 140, 5, 0.034f, 0);
                (r.Blaze, r.MuzzleBand, r.Bib, r.SockHeight, r.TailTip) = (0, 0.5f, 0.6f, 0, 0);
            }),
        ],
        // Coats, then breeds.
        ["Cat"] =
        [
            ("Ginger", _ => { }),
            ("Black", r =>
            {
                Coat(r, "#242122", "#1B191A", "#2C2829", "#201D1E", "#2A2627", "#1B191A");
                (r.Blaze, r.Bib, r.TailTip, r.BackStripe) = (0, 0, 0, 0.2f);
                (r.NoseColor, r.EyeColor, r.InnerEarColor) = ("#1E1A1A", "#C9A227", "#5E4A48");
            }),
            ("White", r =>
            {
                Coat(r, "#F1EEE8", "#EAE6DE", "#F6F4F0", "#F1EEE8", "#F6F4F0", "#F1EEE8");
                (r.Blaze, r.Bib, r.TailTip, r.BackStripe) = (0, 0, 0, 0.2f);
                (r.EyeColor, r.InnerEarColor, r.Mottle) = ("#6FA0C4", "#EFC4B8", 0.1f);
            }),
            ("Blue", r =>
            {
                Coat(r, "#717A84", "#626B75", "#828B94", "#6C757F", "#7E8790", "#626B75");
                (r.Blaze, r.Bib, r.TailTip, r.BackStripe) = (0, 0, 0, 0.2f);
                (r.NoseColor, r.EyeColor, r.InnerEarColor) = ("#4A4F57", "#8FAE3E", "#A08F90");
            }),
            ("Tuxedo", r =>
            {
                Coat(r, "#242122", "#1B191A", "#F4F1EA", "#F4F1EA", "#F4F1EA", "#1B191A");
                (r.Bib, r.SockHeight, r.BackStripe, r.EyeColor) = (0.95f, 0.26f, 0.2f, "#A3B23A");
            }),
            ("Tabby", r =>
            {
                Coat(r, "#9A8468", "#6E5B45", "#D8C9B0", "#B09A7C", "#E0D4C0", "#3A2E24");
                (r.StripeColor, r.Stripes, r.StripeSize, r.StripeWild) = ("#3E3126", 0.36f, 0.115f, 0.45f);
                (r.EyeColor, r.Bib, r.BackStripe) = ("#A7A23A", 0.3f, 0.6f);
            }),
            ("Calico", r =>
            {
                Coat(r, "#C47A38", "#B56C2E", "#F4F0E8", "#F4F0E8", "#F4F0E8", "#2A2422");
                (r.PatchColor, r.Patches, r.PatchSize) = ("#F4F0E8", 0.42f, 0.30f);
                (r.BackColor, r.BackStripe, r.EyeColor) = ("#2A2422", 0.8f, "#B9A03A");
            }),
            ("Siamese", r =>
            {
                Coat(r, "#E2D2B8", "#D2BE9E", "#EADFCB", "#3E2F28", "#3A2C27", "#33261F");
                (r.HeadSize, r.EarLength, r.EarWidth, r.NeckLength, r.LegThickness, r.ChestWidth) = (0.158f, 0.185f, 0.105f, 0.38f, 0.046f, 0.24f);
                (r.FaceMask, r.SockHeight, r.TailTip, r.Bib, r.MuzzleBand) = (0.62f, 0.36f, 0.75f, 0, 0.8f);
                (r.EyeColor, r.NoseColor, r.InnerEarColor, r.FootColor) = ("#4F8FD0", "#2A1F1B", "#6A5046", "#3E2F28");
            }),
            ("Maine Coon", r =>
            {
                Coat(r, "#7C6248", "#54412F", "#C9B596", "#A48C6C", "#DCCDB4", "#33281F");
                (r.Size, r.BodyLength, r.ChestWidth, r.NeckThickness, r.Ruff, r.LegThickness) = (0.36f, 1.08f, 0.32f, 0.135f, 0.5f, 0.060f);
                (r.MuzzleLength, r.EarLength, r.EarTuft, r.TailThickness, r.TailBrush, r.TailFur) = (0.066f, 0.175f, 0.8f, 0.062f, 0.5f, 1);
                (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur, r.Bib) = (0.34f, 0.17f, 1, 0.7f, 0.5f);
                (r.StripeColor, r.Stripes, r.StripeSize, r.StripeWild, r.TriangleBudget) = ("#3A2C20", 0.32f, 0.14f, 0.6f, 1700);
            }),
            ("Persian", r =>
            {
                Coat(r, "#EDE7DB", "#E2D9C8", "#F4F0E7", "#EDE7DB", "#F1ECE1", "#E2D9C8");
                (r.BodyLength, r.ChestDepth, r.ChestWidth, r.LegThickness, r.NeckLength, r.Ruff) = (0.92f, 0.52f, 0.38f, 0.068f, 0.26f, 0.6f);
                (r.HeadSize, r.MuzzleLength, r.Cheeks, r.EarLength, r.EyeSize, r.TailLength) = (0.195f, 0.032f, 1, 0.105f, 0.042f, 0.78f);
                (r.FurShare, r.FurLength, r.NeckFur, r.BellyFur, r.BodyFur, r.TailFur) = (0.40f, 0.15f, 1, 0.8f, 0.7f, 1);
                (r.TailThickness, r.TailBrush, r.EyeColor, r.Bib, r.TailTip) = (0.065f, 0.5f, "#C07A28", 0, 0);
                r.TriangleBudget = 1700;
            }),
        ],
        // Dairy, beef and hill cattle.
        ["Cow"] =
        [
            ("Holstein", _ => { }),
            ("Red Holstein", r =>
            {
                Coat(r, "#7E3C22", "#6E321B", "#EFE9DD", "#EAE3D6", "#C49A8C", "#EFE9DD");
            }),
            ("Jersey", r =>
            {
                Coat(r, "#B07C4C", "#96663A", "#D9B88E", "#8C6444", "#E9DCC6", "#3A2A20");
                (r.Size, r.ChestDepth, r.ChestWidth, r.HeadSize, r.EyeSize, r.LegThickness) = (1.22f, 0.53f, 0.37f, 0.112f, 0.027f, 0.043f);
                (r.Patches, r.Blaze, r.MuzzleBand, r.SockHeight, r.BackStripe, r.NoseColor) = (0, 0, 0.24f, 0.4f, 0.3f, "#231B18");
            }),
            ("Angus", r =>
            {
                Coat(r, "#231F1E", "#1B1817", "#2A2523", "#1E1A19", "#2E2726", "#1B1817");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.NeckThickness, r.HornLength) = (1.32f, 0.62f, 0.48f, 0.59f, 0.150f, 0);
                (r.Patches, r.Blaze, r.MuzzleBand, r.Udder, r.InnerEarColor, r.NoseColor) = (0, 0, 0, 0.35f, "#5E4A46", "#141110");
            }),
            ("Hereford", r =>
            {
                Coat(r, "#8A3F22", "#7A351B", "#F1EBE0", "#8A3F22", "#F1EBE0", "#F1EBE0");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.NeckThickness, r.Udder) = (1.36f, 0.61f, 0.48f, 0.58f, 0.150f, 0.4f);
                (r.Patches, r.MuzzleBand, r.Blaze, r.BlazeColor, r.Bib, r.SockHeight) = (0, 1, 1, "#F1EBE0", 0.75f, 0);
            }),
            ("Highland", r =>
            {
                Coat(r, "#A65F2C", "#8E4E22", "#B8743E", "#9A5627", "#B98464", "#8E4E22");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.Udder, r.Ruff) = (1.20f, 0.62f, 0.46f, 0.60f, 0, 0.6f);
                (r.HornLength, r.HornThickness, r.HornSplay, r.HornCurl, r.HornLift) = (0.62f, 0.034f, 82, -10, 60);
                (r.FurShare, r.FurLength, r.FurLift, r.NeckFur, r.BellyFur, r.BodyFur) = (0.48f, 0.23f, 0.15f, 1, 1, 0.9f);
                // The fringe over the eyes is a short mane.
                (r.ManeLength, r.HairColor, r.Patches, r.Blaze, r.TriangleBudget) = (0.24f, "#B46C36", 0, 0, 2600);
            }),
            ("Charolais", r =>
            {
                Coat(r, "#EFE6D6", "#E6DAC6", "#F4EEE2", "#EFE6D6", "#DDB8A8", "#EFE6D6");
                (r.Size, r.ChestDepth, r.ChestWidth, r.WaistDepth, r.HipWidth, r.Udder) = (1.45f, 0.60f, 0.48f, 0.57f, 0.50f, 0.5f);
                (r.Patches, r.Blaze, r.NoseColor, r.FootColor) = (0, 0, "#C48F80", "#A08C70");
            }),
            ("Belted Galloway", r =>
            {
                Coat(r, "#262120", "#1D1918", "#2C2624", "#221D1C", "#302826", "#1D1918");
                (r.Size, r.ChestDepth, r.WaistDepth, r.HornLength, r.Udder) = (1.24f, 0.60f, 0.58f, 0, 0.4f);
                (r.Patches, r.Blaze, r.MuzzleBand, r.Belt, r.NoseColor) = (0, 0, 0, 0.42f, "#141110");
            }),
        ],
    }.Concat(DinoVarieties.All).Concat(SeaReptileSpecies.Varieties).Concat(TurtleSpecies.Varieties).ToDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>Empty for a species that comes in one look.</summary>
    public static IReadOnlyList<string> Of(AnimalRecipe r) => All.TryGetValue(r.Species ?? "", out var list) ? [.. list.Select(v => v.Name)] : [];

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string legs, string face, string spikes) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor) = (coat, back, belly, legs, face, spikes);

    /// <summary>A bat's fur and face.</summary>
    private static void Fur(AnimalRecipe r, string coat, string back, string belly, string face) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor) = (coat, back, belly, face);

    /// <summary>A spider's front body, abdomen and legs.</summary>
    private static void Chitin(AnimalRecipe r, string shell, string abdomen, string belly, string legs) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor) = (shell, abdomen, belly, legs);

    private static void Scales(AnimalRecipe r, string coat, string back, string belly, string face, string marks) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.MuzzleColor, r.StripeColor) = (coat, back, belly, face, marks);

    /// <summary>A copy with its variety's colours written into it, and none left to choose.</summary>
    public static AnimalRecipe Settle(AnimalRecipe recipe)
    {
        var r = recipe.Clone();
        Write(r);
        return r;
    }

    /// <summary>Turns a variety into the recipe's own colours, so that they can be changed.</summary>
    public static void Write(AnimalRecipe r)
    {
        if (string.IsNullOrEmpty(r.Variety)) { r.Variety = ""; return; }
        var list = All.GetValueOrDefault(r.Species ?? "") ?? throw new FormatException($"'{r.Species}' has no colour varieties.");
        // Neighbouring seeds always differ, and seed 1 is the preset itself.
        int pick = r.Variety.Equals(BySeed, StringComparison.OrdinalIgnoreCase)
            ? (int)((r.Seed % (ulong)list.Length + (ulong)list.Length - 1) % (ulong)list.Length)
            : Array.FindIndex(list, v => v.Name.Equals(r.Variety, StringComparison.OrdinalIgnoreCase));
        if (pick < 0) throw new FormatException($"Unknown variety '{r.Variety}'. Known: {BySeed}, {string.Join(", ", list.Select(v => v.Name))}");
        list[pick].Change(r);
        r.Variety = "";
    }

    /// <summary>Switches to another variety. Whatever any variety of the species decides starts from the preset again, or parts of the last one would stay.</summary>
    public static void Choose(AnimalRecipe r, string variety)
    {
        if (string.IsNullOrEmpty(r.Variety) && All.TryGetValue(r.Species ?? "", out var list))
        {
            var preset = Species.Get(r.Species!);
            foreach (var (_, change) in list)
            {
                var changed = preset.Clone();
                change(changed);
                foreach (var p in typeof(AnimalRecipe).GetProperties().Where(p => p.CanWrite && p.Name != nameof(AnimalRecipe.Variety)))
                    if (!Equals(p.GetValue(changed), p.GetValue(preset))) p.SetValue(r, p.GetValue(preset));
            }
        }
        r.Variety = variety;
    }

    private static void Coat(AnimalRecipe r, string coat, string back, string belly, string leg, string muzzle, string tail) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.TailTipColor) = (coat, back, belly, leg, muzzle, tail);

    /// <summary>One colour for nearly everything; the varieties then change what differs.</summary>
    private static void Body(AnimalRecipe r, string coat, string back, string belly) =>
        (r.CoatColor, r.HeadColor, r.NeckColor, r.BreastColor, r.WingColor, r.BackColor, r.BellyColor) = (coat, coat, coat, coat, back, back, belly);

    /// <summary>What lives in water: body, back, belly, fins and the tips of the fins.</summary>
    private static void Finned(AnimalRecipe r, string coat, string back, string belly, string fins, string tips) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = (coat, back, belly, fins, tips);
}
