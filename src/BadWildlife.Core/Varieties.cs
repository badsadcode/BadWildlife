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
