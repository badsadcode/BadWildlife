namespace BadWildlife.Core;

/// <summary>Colour varieties of one species. The seed picks one, so that a flock is mixed, or the recipe names it.</summary>
public static class Varieties
{
    /// <summary>Value of <see cref="AnimalRecipe.Variety"/> that leaves the choice to the seed. Empty means the recipe's own colours.</summary>
    public const string BySeed = "Seed";

    /// <summary>To add one: a name and what it changes. The first is the preset's own look.</summary>
    private static readonly Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]> All = new(StringComparer.OrdinalIgnoreCase)
    {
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
    };

    /// <summary>Empty for a species that comes in one look.</summary>
    public static IReadOnlyList<string> Of(AnimalRecipe r) => All.TryGetValue(r.Species ?? "", out var list) ? [.. list.Select(v => v.Name)] : [];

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

    /// <summary>One colour for nearly everything; the varieties then change what differs.</summary>
    private static void Body(AnimalRecipe r, string coat, string back, string belly) =>
        (r.CoatColor, r.HeadColor, r.NeckColor, r.BreastColor, r.WingColor, r.BackColor, r.BellyColor) = (coat, coat, coat, coat, back, back, belly);
}
