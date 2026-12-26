namespace BadWildlife.Core;

/// <summary>The reptiles that went back to the sea. None of the extinct ones was a dinosaur; nobody has dared to tell them. Built like fish, see FishSpecies.</summary>
internal static class SeaReptileSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Swimmer("Mosasaurus", 12, r =>
        {
            // A monitor lizard that ate everything else.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat, r.Wriggle) = (0.36f, 0.34f, 0.42f, 0.66f, 0.075f, 0.14f, 0.42f, 0.95f, 0.70f);
            (r.SeaNeck, r.SeaNeckThickness, r.SeaHeadHeight, r.NoseHeight, r.Rowing) = (0.26f, 0.112f, 0.25f, 0, 0);
            (r.MouthSize, r.MouthLow, r.Teeth, r.TeethOut, r.EyeSize, r.EyesHigh, r.EyeBack) = (0.36f, 0.42f, 0.034f, 0.5f, 0.014f, 0.45f, 0.62f);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.HindPlace, r.SideFinDroop, r.SideFinSweep) = (0.36f, 0.17f, 0.27f, 0.13f, 0.61f, 34, 42);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.TailLobe) = (0.52f, 0.36f, 0.62f, -0.30f);
            (r.Attack, r.Leaps) = (AttackKind.Snap, true);
            (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor) = ("#4E6470", "#2C3A44", "#DDDCCB", "#25313A", "#40535E", "#2A3740");
            (r.Stripes, r.StripeSize, r.StripeWild, r.TriangleBudget) = (0.28f, 0.15f, 0.8f, 2400);
        }),
        Swimmer("Liopleurodon", 6.5f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat) = (0.44f, 0.54f, 0.50f, 0.66f, 0.085f, 0.15f, 0.52f, 1.05f);
            (r.SeaNeck, r.SeaNeckThickness, r.SeaHeadHeight) = (0.34f, 0.120f, 0.27f);
            (r.MouthSize, r.MouthLow, r.Teeth, r.TeethOut, r.EyeSize, r.EyesHigh, r.EyeBack) = (0.42f, 0.42f, 0.046f, 0.8f, 0.016f, 0.55f, 0.62f);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.HindPlace, r.SideFinDroop, r.SideFinSweep) = (0.56f, 0.21f, 0.62f, 0.22f, 0.74f, 16, 26);
            (r.Rowing, r.Attack) = (0.9f, AttackKind.Bite);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#2E3338", "#1E2226", "#E6E2D4", "#2A2F34", "#1C2024");
            (r.BellySharp, r.BellyHeight) = (0.8f, 0.38f);
        }),
        Swimmer("Plesiosaurus", 3.5f, r => r.Spots = 0.35f),
        Swimmer("Elasmosaurus", 10, r =>
        {
            // Seventy-odd neck bones. Six will have to do.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.Stalk, r.RearFull, r.HeadSize) = (0.27f, 0.33f, 0.60f, 0.05f, 0.10f, 0.150f);
            (r.SeaNeck, r.SeaNeckThickness, r.SeaHeadHeight, r.NoseHeight, r.Arch) = (0.55f, 0.034f, 0.076f, 0.65f, 0);
            (r.MouthSize, r.Teeth, r.EyeSize) = (0.095f, 0.022f, 0.0085f);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.HindPlace) = (0.38f, 0.125f, 0.34f, 0.115f, 0.80f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#5C7484", "#3A4C5A", "#E4E2D2", "#4C6272", "#34444F");
        }),
        Swimmer("Ichthyosaurus", 2.2f, r =>
        {
            // Evolution's first draft of a dolphin, with the tail the wrong way up.
            (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat, r.Wriggle) = (0.50f, 0.40f, 0.38f, 0.42f, 0.095f, 0.22f, 0.42f, 0.90f, 0.30f);
            (r.SeaNeck, r.Rowing, r.NoseHeight) = (0, 0, 0);
            (r.MuzzleLength, r.MuzzleThickness, r.MouthSize, r.MouthLow, r.Teeth, r.TeethOut) = (0.34f, 0.036f, 0.19f, 0.36f, 0.018f, 0.5f);
            (r.EyeSize, r.EyesHigh, r.EyeBack, r.EyeColor) = (0.047f, 0.22f, 0.66f, "#C8A03C");
            (r.DorsalFin, r.DorsalBase, r.DorsalPlace, r.DorsalFringe) = (0.28f, 0.32f, 0.42f, 0);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.HindPlace, r.SideFinDroop, r.SideFinSweep) = (0.38f, 0.19f, 0.19f, 0.11f, 0.68f, 42, 44);
            (r.TailSpan, r.TailFinLength, r.TailFork, r.TailLobe) = (0.80f, 0.32f, 0.85f, -0.05f);
            (r.Attack, r.Leaps, r.TriangleBudget) = (AttackKind.Bite, true, 2000);
            (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = ("#5E5A66", "#38343E", "#E2D6C4", "#47434E", "#2E2B34");
        }),
        Turtle("Archelon", 4.2f, r =>
        {
            // As heavy as a hippo, and four metres from one flipper to the other.
            (r.ChestDepth, r.ChestWidth, r.HeadSize, r.SeaHeadHeight, r.SeaNeck, r.SeaNeckThickness, r.Deepest) = (0.46f, 1.02f, 0.44f, 0.27f, 0.27f, 0.125f, 0.52f);
            (r.SeaBeak, r.NosePoint, r.MouthSize, r.ShellPlates, r.Shell) = (1, 0.55f, 0.20f, 0, 1);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth) = (0.98f, 0.27f, 0.42f, 0.26f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.SpikeColor, r.HornColor, r.WingsColor, r.WingsTipColor) = ("#6E6A58", "#4C4A3E", "#D6CCAE", "#5C5140", "#8E8066", "#5E5B4C", "#403E34");
        }),
        Turtle("Sea turtle", 1.1f, _ => { }),
        Turtle("Pig-nosed turtle", 0.55f, r =>
        {
            // Lives in rivers, but was handed flippers all the same.
            (r.ChestDepth, r.ChestWidth, r.HeadSize, r.SeaHeadHeight, r.SeaNeck, r.SeaBeak, r.NosePoint, r.Snorkel) = (0.42f, 0.90f, 0.30f, 0.21f, 0.22f, 0, 0.60f, 0.055f);
            (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.SideFinSweep, r.ShellPlates, r.EyeSize, r.Attack) = (0.66f, 0.26f, 0.42f, 0.30f, 22, 0, 0.032f, AttackKind.Bite);
            Skin(r, "#7E8A84", "#5C6A66", "#EDE9DC", "#66746F", "#4E5B57");
            (r.SpikeColor, r.HornColor, r.StripeColor, r.MuzzleColor, r.NoseColor) = ("#5E6A62", "#8A958C", "#5C6A66", "#8E9A92", "#4A5450");
        }),
    ];

    public static readonly Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]> Varieties = new()
    {
        ["Mosasaurus"] =
        [
            ("Storm", _ => { }),
            ("Reef", r => { Skin(r, "#3E7A7C", "#1F4C54", "#E8E2C4", "#2F6266", "#1D444A"); r.StripeColor = "#173A42"; }),
            ("Rust", r => { Skin(r, "#8A5A3E", "#54342A", "#E2CFAE", "#70472F", "#4A2E22"); r.StripeColor = "#3E241C"; }),
            ("Tylosaurus", r =>
            {
                // Its longer cousin with the battering ram of a snout.
                Skin(r, "#33383E", "#1F2328", "#D4D2C6", "#2A2F34", "#1B1F23");
                (r.Size, r.HeadSize, r.MouthSize, r.MuzzleLength, r.MuzzleThickness, r.Attack, r.Stripes) = (13, 0.46f, 0.36f, 0.06f, 0.055f, AttackKind.Butt, 0);
            }),
        ],
        ["Liopleurodon"] =
        [
            ("Magpie", _ => { }),
            ("Slate", r => { Skin(r, "#56646E", "#36424C", "#DAD8CC", "#4A5862", "#323E46"); r.BellySharp = 0; }),
            ("Kronosaurus", r =>
            {
                Skin(r, "#6A6446", "#444028", "#DED4AE", "#5A5439", "#3C3825");
                (r.Size, r.BellySharp, r.SideFin, r.HindFin, r.Attack) = (10, 0, 0.48f, 0.54f, AttackKind.Snap);
            }),
        ],
        ["Plesiosaurus"] =
        [
            ("Olive", _ => { }),
            ("Blue", r => { Skin(r, "#48708A", "#2A485E", "#E2E4DA", "#3C6078", "#274254"); r.SpotSize = 0.08f; r.StripeColor = "#1F3A4C"; }),
            ("Nessie", r =>
            {
                // Only ever seen out of focus.
                Skin(r, "#4A5A44", "#323F30", "#7E8A68", "#3E4C3A", "#2C372A");
                (r.Size, r.Arch, r.Spots, r.NoseHeight, r.Mottle) = (7, 0.10f, 0, 0.8f, 0.9f);
            }),
        ],
        ["Elasmosaurus"] =
        [
            ("Blue-grey", _ => { }),
            ("Sand", r => Skin(r, "#A48E68", "#746246", "#EEE4CA", "#8C7856", "#665640")),
            ("Banded", r => { Skin(r, "#4E7A72", "#2E4E4A", "#E6E6D0", "#406660", "#2B4844"); (r.Stripes, r.StripeSize, r.StripeColor) = (0.32f, 0.12f, "#20403C"); }),
        ],
        ["Ichthyosaurus"] =
        [
            ("Dusk", _ => { }),
            ("Silver", r => Skin(r, "#8494A0", "#4A5C6A", "#ECEEEA", "#5C6E7C", "#3E4E5A")),
            ("Shonisaurus", r =>
            {
                // As long as a sperm whale and nearly toothless.
                Skin(r, "#5C6E78", "#3C4C56", "#C8CEC8", "#4C5E68", "#35444D");
                (r.Size, r.DorsalFin, r.Teeth, r.EyeSize, r.ChestDepth, r.ChestWidth, r.Leaps, r.HindFin, r.SideFin, r.Attack) = (15, 0, 0, 0.034f, 0.46f, 0.40f, false, 0.34f, 0.44f, AttackKind.Butt);
            }),
        ],
        ["Archelon"] =
        [
            ("Mud", _ => { }),
            ("Slate", r => { Skin(r, "#5A666C", "#3C464C", "#C8CCC0", "#4C585E", "#333C42"); r.SpikeColor = "#454E52"; }),
            ("Plated", r => { Skin(r, "#77704C", "#524C34", "#DED2A6", "#645E40", "#46422E"); (r.SpikeColor, r.ShellPlates) = ("#70542E", 1); }),
        ],
        ["Pig-nosed turtle"] =
        [
            ("River", _ => { }),
            ("Olive", r => { Skin(r, "#7A7A58", "#58583E", "#EAE4C8", "#66664A", "#4A4A34"); (r.SpikeColor, r.HornColor, r.MuzzleColor) = ("#5C5C40", "#8A8A64", "#8C8C68"); }),
        ],
        ["Sea turtle"] =
        [
            ("Green", _ => { }),
            ("Loggerhead", r => { Skin(r, "#B07E4C", "#8A5C36", "#EEDDB0", "#A06E40", "#74492C"); (r.SpikeColor, r.HornColor, r.StripeColor, r.HeadSize, r.SeaHeadHeight) = ("#8A4A26", "#A67C4C", "#6E4426", 0.36f, 0.27f); }),
            ("Hawksbill", r => { Skin(r, "#A88E54", "#6E5630", "#F0E4B4", "#4E3A24", "#2E2216"); (r.SpikeColor, r.HornColor, r.StripeColor, r.SeaBeak, r.NosePoint, r.Size) = ("#8E5A24", "#B8924E", "#3A2818", 0.9f, 0.6f, 0.9f); }),
            ("Leatherback", r => { Skin(r, "#2A3036", "#1C2126", "#8E949A", "#24292F", "#171B1F"); (r.SpikeColor, r.HornColor, r.StripeColor, r.ShellPlates, r.SideFin, r.Size, r.ChestDepth, r.Attack) = ("#23292F", "#5E6870", "#C8CED2", 0, 1.10f, 2.0f, 0.50f, AttackKind.Swipe); }),
            ("Olive ridley", r => { Skin(r, "#8A9070", "#646C4E", "#EAE6C4", "#6E7656", "#50583C"); (r.SpikeColor, r.HornColor, r.StripeColor, r.ChestWidth, r.Size) = ("#5E6644", "#8C9268", "#565E42", 1.06f, 0.7f); }),
            ("Kemp's ridley", r => { Skin(r, "#9AA09A", "#6E7672", "#F2F0DE", "#7A837E", "#5A625E"); (r.SpikeColor, r.HornColor, r.StripeColor, r.ChestWidth, r.Size) = ("#66706A", "#949C92", "#5E6662", 1.10f, 0.65f); }),
            ("Flatback", r => { Skin(r, "#A0A48A", "#80866C", "#F4EFD4", "#8A9074", "#6A7058"); (r.SpikeColor, r.HornColor, r.StripeColor, r.ChestDepth, r.Size) = ("#7E8264", "#A8AC8A", "#6E745A", 0.38f, 0.95f); }),
        ],
    };

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string fins, string tips) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.WingsColor, r.WingsTipColor) = (coat, back, belly, fins, tips);

    /// <summary>A plesiosaur: a barrel with four wings and a snake put through it. The others start from it.</summary>
    private static AnimalRecipe Swimmer(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Fish, Size = size, TriangleBudget = 2200, FurShare = 0, Attack = AttackKind.Strike, Leaps = false, Flops = false,
            ChestDepth = 0.36f, ChestWidth = 0.44f, Deepest = 0.60f, NosePoint = 0.45f, NoseHeight = 0.35f, Stalk = 0.055f, RearFull = 0.12f, HeadSize = 0.21f, HeadFlat = 1.05f, Wriggle = 0.3f,
            SeaNeck = 0.40f, SeaNeckThickness = 0.052f, SeaHeadHeight = 0.115f,
            MuzzleLength = 0, MouthSize = 0.14f, MouthLow = 0.40f, Teeth = 0.026f, TeethOut = 0.8f, EyeSize = 0.0125f, EyesHigh = 0.5f, EyeBack = 0.58f, Gills = 0,
            DorsalFin = 0, AnalFin = 0, BellyFins = 0, SideFin = 0.50f, SideFinWidth = 0.165f, SideFinDroop = 14, SideFinSweep = 24, HindFin = 0.46f, HindFinWidth = 0.155f, HindPlace = 0.75f,
            Rowing = 1, TailSpan = 0.09f, TailFinLength = 0.20f, TailFork = 0,
            CoatColor = "#6E7450", BackColor = "#484E36", BellyColor = "#E2DAB6", StripeColor = "#353A28", WingsColor = "#5C6244", WingsTipColor = "#40452F", EyeColor = "#D8A23A", MouthColor = "#B06A64", HornColor = "#C8BE9E",
            BackStripe = 0.45f, BellyHeight = 0.34f, FaceMask = 0, SockHeight = 0, Bib = 0, Mottle = 0.5f, Gloss = 0.5f, SpotSize = 0.10f, SpotsHigh = 0.8f,
        };
        change(r);
        return r;
    }

    private static AnimalRecipe Turtle(string name, float size, Action<AnimalRecipe> change) => Swimmer(name, size, r =>
    {
        (r.ChestDepth, r.ChestWidth, r.Deepest, r.NosePoint, r.NoseHeight, r.Stalk, r.RearFull, r.HeadSize, r.HeadFlat) = (0.46f, 0.98f, 0.50f, 0.32f, 0.20f, 0.06f, 0.05f, 0.33f, 0.92f);
        (r.SeaNeck, r.SeaNeckThickness, r.SeaHeadHeight) = (0.23f, 0.105f, 0.24f);
        (r.MouthSize, r.MouthLow, r.Teeth, r.TeethOut, r.EyeSize, r.EyesHigh, r.EyeBack, r.SeaBeak) = (0.15f, 0.45f, 0, 0, 0.024f, 0.40f, 0.50f, 0.45f);
        (r.SideFin, r.SideFinWidth, r.HindFin, r.HindFinWidth, r.HindPlace, r.SideFinDroop, r.SideFinSweep) = (0.92f, 0.27f, 0.36f, 0.24f, 0.84f, 12, 34);
        (r.TailSpan, r.TailFinLength, r.Shell, r.ShellPlates, r.Attack, r.TriangleBudget, r.Spots) = (0.02f, 0.03f, 1, 1, AttackKind.Swipe, 2000, 0);
        r.Gloss = 0.25f;
        (r.CoatColor, r.BackColor, r.BellyColor, r.StripeColor, r.WingsColor, r.WingsTipColor, r.SpikeColor, r.HornColor, r.EyeColor) = ("#7E8A5C", "#5E6A42", "#EEE4B8", "#3E4A30", "#66724A", "#48532F", "#5A5A2C", "#8E8C5E", "#14100C");
        change(r);
    });
}
