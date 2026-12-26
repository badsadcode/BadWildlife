namespace BadWildlife.Core;

/// <summary>Turtles with feet. Size is the length of the trunk from hips to shoulders; the shell is about 1.4 times as long. Those with flippers are in SeaReptileSpecies.</summary>
internal static class TurtleSpecies
{
    public static readonly AnimalRecipe[] All =
    [
        Tortoise("Tortoise", 0.16f, _ => { }),
        Tortoise("Giant tortoise", 0.85f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKnobs, r.ShellBlotch, r.ShellPear) = (0.78f, 1.05f, 0.34f, 0.72f, 0.02f, 0, 0.12f);
            (r.LegLength, r.LegThickness, r.ThighSize, r.FootSize, r.BellyClear, r.Claws) = (0.58f, 0.098f, 0.115f, 0.120f, 0.24f, 0.030f);
            (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.EyeSize, r.HeadAngle) = (0.56f, 34, 0.078f, 0.092f, 0.017f, 12);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor) = ("#5E5A50", "#4C4942", "#7E776A", "#565248", "#6A655A", "#4E4A40", "#75705F");
            (r.Attack, r.TriangleBudget, r.StepHeight) = (AttackKind.Butt, 2000, 0.8f);
        }),
        Tortoise("Box turtle", 0.10f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKeel, r.ShellStar, r.ShellBlotch, r.ShellKnobs) = (0.66f, 1.00f, 0.32f, 0.78f, 0.15f, 0.80f, 0, 0);
            (r.LegLength, r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength, r.BellyClear, r.Claws) = (0.38f, 0.052f, 0.080f, 0.078f, 0.65f, 0.12f, 0.036f);
            (r.HeadSize, r.EyeSize, r.EyeColor, r.SeaBeak, r.Attack) = (0.128f, 0.030f, "#C23A20", 0.7f, AttackKind.Bite);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.ShellMarkColor, r.StripeColor) = ("#5E4A2E", "#463620", "#7A6238", "#6A5230", "#B8842E", "#3E2C1A", "#8A6A34", "#E0A03A", "#D8962E");
            (r.Speckles, r.FaceMask) = (0.8f, 0.45f);
        }),
        Pond("Pond turtle", 0.14f, _ => { }),
        Pond("Musk turtle", 0.08f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKeel, r.ShellEdge) = (0.56f, 0.88f, 0.32f, 0.72f, 0.45f, 0);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleTaper, r.EyeSize, r.NeckLength, r.CheekPatch) = (0.150f, 0.98f, 0.090f, 0.55f, 0.024f, 0.30f, 0);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.StripeColor, r.EyeColor) = ("#4A463C", "#36332C", "#B8A67A", "#3E3A32", "#5A5548", "#3C3426", "#5C503A", "#D6CB9A", "#8E8A5A");
            (r.Lines, r.ShellStar, r.Attack) = (0.18f, 0, AttackKind.Bite);
        }),
        Pond("Softshell turtle", 0.26f, r =>
        {
            // A pancake with a snorkel.
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellPlates, r.ShellKeel, r.ShellPear, r.Shell) = (0.28f, 1.16f, 0.46f, 0.35f, 0, 0.10f, 0.08f, 1.02f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.Snorkel, r.SeaBeak, r.EyesHigh, r.EyeSize) = (0.098f, 0.90f, 0.090f, 0.058f, 0.50f, 0.065f, 0, 0.6f, 0.022f);
            (r.NeckLength, r.NeckThickness, r.LegLength, r.LegThickness, r.FootSize, r.ToeLength, r.Webbed, r.BellyClear) = (0.62f, 0.066f, 0.52f, 0.052f, 0.092f, 1.35f, 1, 0.06f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.ShellMarkColor, r.StripeColor, r.EyeColor) = ("#8A8258", "#6E6844", "#E6DEC2", "#7E764E", "#988F66", "#7E7348", "#8E8354", "#3E3820", "#E0D49A", "#C8B04A");
            (r.Lines, r.CheekPatch, r.ShellBlotch, r.ShellEdge, r.Attack, r.Retract, r.TailLength) = (0, 0, 0.45f, 0, AttackKind.Strike, 0.8f, 0.25f);
        }),
        Pond("Snapping turtle", 0.30f, r =>
        {
            // Far too much animal for its shell.
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKnobs, r.ShellSaw, r.ShellPear, r.Shell) = (0.50f, 1.00f, 0.40f, 0.42f, 0.10f, 0.75f, 0.18f, 0.98f);
            (r.LegLength, r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength, r.Claws, r.Webbed, r.BellyClear) = (0.66f, 0.088f, 0.115f, 0.115f, 0.85f, 0.060f, 0.4f, 0.13f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.EyeSize, r.EyesHigh, r.SeaBeak) = (0.165f, 1.12f, 0.120f, 0.110f, 0.62f, 1.10f, 0.024f, 0.65f, 0.9f);
            (r.NeckLength, r.NeckThickness, r.NeckAngle) = (0.52f, 0.108f, 12);
            (r.TailLength, r.TailThickness, r.SpikeSize, r.SpikeCount, r.SpikeNeck, r.SpikeTail, r.SpikeLean, r.TailAngle) = (0.95f, 0.080f, 0, 10, 0, 1, 30, 22);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.EyeColor) = ("#5C5442", "#453F32", "#B0A27A", "#544C3C", "#6E6550", "#3E3A2C", "#6E654C", "#C8A848");
            (r.ShellStar, r.Lines, r.CheekPatch, r.ShellEdge, r.Mottle, r.Thorns, r.Attack, r.Retract, r.TriangleBudget) = (0, 0, 0, 0, 0.8f, 0, AttackKind.Strike, 0, 2200);
        }),
        Pond("Alligator snapper", 0.50f, r =>
        {
            // Lies in the mud with its mouth open and lets a pink worm on its tongue do the rest.
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKnobs, r.ShellSaw, r.ShellPear) = (0.50f, 1.04f, 0.42f, 0.35f, 0.62f, 1, 0.15f);
            (r.LegLength, r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength, r.Claws, r.Webbed, r.BellyClear) = (0.60f, 0.092f, 0.115f, 0.118f, 0.80f, 0.055f, 0.3f, 0.09f);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.EyeSize, r.EyesHigh, r.SeaBeak) = (0.225f, 1.10f, 0.160f, 0.140f, 0.50f, 1.00f, 0.020f, 0.35f, 1);
            (r.NeckLength, r.NeckThickness, r.NeckAngle, r.TailLength, r.TailThickness) = (0.30f, 0.110f, 6, 0.85f, 0.070f);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.EyeColor, r.MouthColor, r.TongueColor) = ("#5A4E3E", "#443A2F", "#A08C68", "#50463A", "#6C5E48", "#40362A", "#7C6C4E", "#B8923A", "#6E6252", "#E0787C");
            (r.TongueLength, r.ShellStar, r.Lines, r.CheekPatch, r.ShellEdge, r.Mottle, r.Attack, r.Retract, r.TriangleBudget) = (0.06f, 0, 0, 0, 0, 0.9f, AttackKind.Snap, 0, 2400);
        }),
        Pond("Snake-necked turtle", 0.16f, r =>
        {
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellPear) = (0.42f, 0.96f, 0.44f, 0.45f, 0.10f);
            (r.NeckLength, r.NeckThickness, r.NeckAngle, r.SideNeck) = (1.15f, 0.062f, 10, true);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.EyeSize, r.EyesHigh, r.SeaBeak) = (0.098f, 1.35f, 0.095f, 0.062f, 0.60f, 1.35f, 0.024f, 0.7f, 0);
            (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.EyeColor) = ("#66604E", "#4C483B", "#DCD0A6", "#5A5545", "#757060", "#4A3A26", "#6A5638", "#E0C860");
            (r.ShellStar, r.Lines, r.CheekPatch, r.ShellEdge, r.Attack, r.Retract, r.TailLength) = (0, 0, 0, 0, AttackKind.Strike, 1, 0.20f);
        }),
        Pond("Matamata", 0.30f, r =>
        {
            // Dead leaves with a mouth.
            (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellKnobs, r.ShellSaw, r.Shell) = (0.40f, 0.92f, 0.42f, 0.35f, 0.55f, 0.55f, 1);
            (r.NeckLength, r.NeckThickness, r.NeckAngle, r.SideNeck) = (0.74f, 0.092f, 4, true);
            (r.HeadSize, r.HeadFlat, r.MuzzleLength, r.MuzzleThickness, r.MuzzleTaper, r.SnoutWidth, r.Snorkel, r.EyeSize, r.EyesHigh, r.SeaBeak, r.Cheeks) = (0.128f, 1.80f, 0.120f, 0.062f, 0.62f, 1.90f, 0.085f, 0.013f, 0.5f, 0, 1);
            (r.Fringe, r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.EyeColor) = (0, "#8A6242", "#6E4C32", "#C49A72", "#7C583C", "#98704C", "#5E4028", "#8A6440", "#C8A060");
            (r.ShellStar, r.Lines, r.CheekPatch, r.ShellEdge, r.Mottle, r.Attack, r.Retract, r.TailLength) = (0, 0, 0, 0, 0.9f, AttackKind.Strike, 0.9f, 0.25f);
        }),
    ];

    public static readonly Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]> Varieties = new()
    {
        ["Tortoise"] =
        [
            ("Hermann", _ => { }),
            ("Greek", r => { Skin(r, "#8E8258", "#746A48", "#C8B070", "#A8924E", "#2A2418"); (r.ShellBlotch, r.ShellSteep) = (0.62f, 0.85f); }),
            ("Russian", r => { Skin(r, "#9A8A58", "#7E7048", "#A89458", "#A08C50", "#3A301E"); (r.ShellSteep, r.ChestDepth, r.ChestWidth, r.ShellBlotch, r.ShellPear) = (0.60f, 0.62f, 1.12f, 0.42f, 0); }),
            ("Leopard", r => { Skin(r, "#A89466", "#8A7850", "#D8C48A", "#D2B876", "#2E2214"); (r.Size, r.ChestDepth, r.ShellSteep, r.ShellBlotch, r.ShellKnobs, r.HornColor) = (0.32f, 0.86f, 0.90f, 0.50f, 0.10f, "#D8C080"); }),
            ("Star", r => { Skin(r, "#C0A05C", "#8A7040", "#D0B468", "#2A2016", "#E6C45E"); (r.ShellStar, r.ShellBlotch, r.ShellKnobs, r.ShellSteep, r.ShellEdge, r.ChestDepth) = (1, 0, 0.32f, 0.85f, 0.7f, 0.84f); }),
            ("Radiated", r => { Skin(r, "#C8B070", "#6A5C3C", "#D8C07A", "#1E1A16", "#E8D27A"); (r.Size, r.ShellStar, r.ShellBlotch, r.ShellKnobs, r.ShellSteep, r.ChestDepth, r.ShellEdge) = (0.27f, 0.85f, 0, 0.02f, 0.95f, 0.88f, 0.4f); }),
            ("Red-footed", r => { Skin(r, "#2E2824", "#221E1B", "#A88850", "#2A2420", "#C89040"); (r.Size, r.ShellBlotch, r.ShellStar, r.HornColor, r.BodyLength, r.ChestWidth) = (0.25f, 0, 0.12f, "#C89A48", 1.08f, 0.90f); (r.Speckles, r.StripeColor, r.MuzzleColor, r.FaceMask) = (1, "#D8401E", "#D8A03A", 0.40f); }),
        ],
        ["Giant tortoise"] =
        [
            ("Aldabra", _ => { }),
            ("Galápagos", r => { Skin(r, "#66604F", "#524D40", "#847B68", "#57503F", "#8A8060"); (r.ShellSaddle, r.NeckLength, r.NeckAngle, r.LegLength, r.BellyClear, r.ShellPear, r.Size) = (0.9f, 0.78f, 44, 0.70f, 0.30f, 0.30f, 0.95f); }),
            ("Sulcata", r => { Skin(r, "#B49A6A", "#96805A", "#D2BC88", "#A8844C", "#7A5C34"); (r.Size, r.ChestDepth, r.ShellSteep, r.ShellEdge, r.HornColor, r.NeckLength, r.NeckAngle) = (0.55f, 0.66f, 0.72f, 0.3f, "#C8A468", 0.42f, 18); (r.ShellMarkColor, r.ShellSaw, r.LegColor) = ("#8A6A3E", 0.35f, "#BCA374"); }),
            ("Meiolania", r =>
            {
                // Died out some three thousand years ago. Nobody has told the horns.
                Skin(r, "#6E6450", "#564E3E", "#9A8E70", "#4C4534", "#7C7050");
                (r.Size, r.ChestDepth, r.ShellSteep, r.HeadSize, r.HeadFlat, r.MuzzleLength, r.NeckLength, r.NeckAngle, r.NeckThickness, r.Retract) = (1.35f, 0.58f, 0.5f, 0.150f, 1.35f, 0.085f, 0.40f, 10, 0.110f, 0);
                (r.HornLength, r.HornThickness, r.HornSplay, r.HornTilt, r.HornCurl, r.HornColor) = (0.26f, 0.042f, 62, 40, 20, "#B8A880");
                (r.TailLength, r.TailThickness, r.Thorns, r.ShellSaw) = (1.05f, 0.080f, 0, 0.3f);
            }),
        ],
        ["Box turtle"] =
        [
            ("Eastern", _ => { }),
            ("Ornate", r => { Skin(r, "#4A4636", "#36332A", "#8C7A4C", "#2C2219", "#EAC052"); (r.ShellStar, r.ShellSteep, r.EyeColor, r.StripeColor, r.ShellKeel) = (1, 0.62f, "#B89A30", "#D8C060", 0); }),
            ("Three-toed", r => { Skin(r, "#6A5C3E", "#52472F", "#C0A868", "#6E5E34", "#8E7A42"); (r.ShellStar, r.Toes, r.StripeColor, r.EyeColor) = (0.25f, 4, "#D86A2A", "#8E3A20"); }),
        ],
        ["Pond turtle"] =
        [
            ("Red-eared slider", _ => { }),
            ("European", r => { Skin(r, "#2E2F28", "#22241E", "#D8C27A", "#262620", "#D8B84A"); (r.CheekPatch, r.Lines, r.Speckles, r.StripeColor, r.ShellStar, r.ShellEdge) = (0, 0, 1, "#E0C050", 0.30f, 0); }),
            ("Painted", r => { Skin(r, "#33382E", "#262B24", "#E8B84A", "#2C322C", "#C8341E"); (r.CheekPatch, r.CheekColor, r.StripeColor, r.ShellEdge, r.ShellStar, r.Lines, r.HornColor) = (0.45f, "#E8D048", "#E0C848", 1, 0, 0.32f, "#424A40"); }),
            ("Map", r => { Skin(r, "#4E5A3C", "#3C4730", "#E0D49A", "#5E6442", "#B8B060"); (r.CheekPatch, r.CheekColor, r.StripeColor, r.ShellKeel, r.ShellSaw, r.ShellStar, r.Lines) = (0.25f, "#D8CC60", "#C8C86A", 0.8f, 0.45f, 0.22f, 0.40f); }),
            ("Diamondback", r => { Skin(r, "#8E948E", "#7A807A", "#D8CCA0", "#5C5A46", "#2A2A24"); (r.CheekPatch, r.Lines, r.Speckles, r.StripeColor, r.ShellKnobs, r.ShellKeel, r.ShellStar, r.ShellEdge) = (0, 0, 1, "#2E3030", 0.12f, 0.45f, 0.35f, 0.4f); }),
        ],
        ["Musk turtle"] =
        [
            ("Stinkpot", _ => { }),
            ("Razorback", r => { Skin(r, "#8A8470", "#746E5C", "#D8CCA2", "#8A7448", "#5C4A2C"); (r.ShellSteep, r.ShellKeel, r.ChestDepth, r.Lines, r.Speckles, r.StripeColor) = (0.35f, 1, 0.66f, 0, 0.8f, "#3A3428"); }),
            ("Mud", r => { Skin(r, "#5A4E38", "#443A2A", "#C89A4A", "#5C4428", "#7A5C34"); (r.ShellKeel, r.Lines, r.ShellSteep, r.StripeColor) = (0, 0.25f, 0.6f, "#D8C074"); }),
        ],
        ["Softshell turtle"] =
        [
            ("Spiny", _ => { }),
            ("Chinese", r => { Skin(r, "#5E6444", "#4C5238", "#E8DCC0", "#5A5E3C", "#33361F"); (r.Size, r.ShellBlotch) = (0.18f, 0.20f); }),
            ("Giant", r => { Skin(r, "#5A5A48", "#47483A", "#D0C8AC", "#4C4C3A", "#6A6850"); (r.Size, r.HeadSize, r.HeadFlat, r.Snorkel, r.ShellBlotch, r.EyeSize) = (0.75f, 0.115f, 1.15f, 0.015f, 0.10f, 0.013f); }),
        ],
        ["Snapping turtle"] =
        [
            ("Mud", _ => { }),
            ("Black", r => Skin(r, "#34332E", "#272723", "#8A8264", "#24241F", "#4A483A")),
            ("Mossy", r => { Skin(r, "#5E5C40", "#4A4A32", "#B0A67C", "#4A5A2C", "#6E8038"); r.ShellBlotch = 0.55f; }),
        ],
        ["Alligator snapper"] =
        [
            ("Bark", _ => { }),
            ("Mossy", r => { Skin(r, "#57523A", "#434030", "#9A9068", "#3E4A28", "#647A34"); r.ShellBlotch = 0.45f; }),
        ],
        ["Snake-necked turtle"] =
        [
            ("Eastern", _ => { }),
            ("Red-bellied", r => { Skin(r, "#5C6066", "#484C52", "#D87A5A", "#3A342C", "#5C5446"); (r.NeckLength, r.HeadFlat) = (0.62f, 1.25f); }),
            ("Giant", r => { Skin(r, "#5A584C", "#45443A", "#D8CCA8", "#5E4A30", "#7A6240"); (r.Size, r.NeckLength, r.HeadSize, r.HeadFlat) = (0.32f, 1.35f, 0.112f, 1.55f); }),
        ],
        ["Matamata"] =
        [
            ("Leaf", _ => { }),
            ("Bark", r => Skin(r, "#5C4C3C", "#483B2F", "#A88E70", "#3A2E22", "#5E4C38")),
        ],
    };

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string shell, string marks) =>
        (r.CoatColor, r.BackColor, r.LegColor, r.MuzzleColor, r.BellyColor, r.SpikeColor, r.HornColor, r.ShellMarkColor) = (coat, back, coat, coat, belly, shell, shell, marks);

    /// <summary>High dome, legs like an elephant's, and a beak.</summary>
    private static AnimalRecipe Tortoise(string name, float size, Action<AnimalRecipe> change)
    {
        var r = new AnimalRecipe
        {
            Name = name, Species = name, Body = BodyKind.Reptile, Size = size, TriangleBudget = 1900, Attack = AttackKind.Butt,
            Shell = 1, ShellPlates = 1, ShellRim = 0.34f, ShellSteep = 0.80f, ShellPear = 0.10f, ShellBlotch = 0.55f, ShellKnobs = 0.04f, Retract = 1,
            BodyLength = 1, ChestDepth = 0.74f, ChestWidth = 1.02f, BellyClear = 0.16f,
            LegLength = 0.42f, Sprawl = 0.42f, LegThickness = 0.078f, ThighSize = 0.095f, Foot = FootKind.Paw, FootSize = 0.095f, Toes = 5, ToeLength = 0.42f, Claws = 0.032f,
            NeckLength = 0.36f, NeckAngle = 16, NeckThickness = 0.082f, HeadAngle = 6,
            HeadSize = 0.112f, HeadFlat = 0.98f, MuzzleLength = 0.060f, MuzzleThickness = 0.076f, MuzzleTaper = 0.70f, SnoutWidth = 0.95f, Brow = 0.25f, Cheeks = 0.6f, EyeSize = 0.024f, EyesForward = 0.2f, SeaBeak = 0.5f,
            TailLength = 0.22f, TailThickness = 0.050f, TailAngle = 40, TailCurl = 0, FurShare = 0, FurSway = 0, StrideLength = 0.9f, StepHeight = 0.75f,
            CoatColor = "#8A7C52", BackColor = "#6E6342", BellyColor = "#C8AE62", LegColor = "#8A7C52", MuzzleColor = "#6A5E3E", SpikeColor = "#B8953E", HornColor = "#C8A850", ShellMarkColor = "#241C12", StripeColor = "#3A301E", EyeColor = "#17120C",
            BellyHeight = 0.10f, BackStripe = 0.5f, SockHeight = 0.6f, FaceMask = 0.3f, Mottle = 0.6f, Bib = 0,
        };
        change(r);
        return r;
    }

    /// <summary>Flat, webbed, and gone with a splash as soon as you come near.</summary>
    private static AnimalRecipe Pond(string name, float size, Action<AnimalRecipe> change) => Tortoise(name, size, r =>
    {
        (r.Swims, r.TriangleBudget, r.Attack) = (true, 1900, AttackKind.Bite);
        (r.ChestDepth, r.ChestWidth, r.ShellRim, r.ShellSteep, r.ShellBlotch, r.ShellKnobs, r.ShellPear, r.ShellStar, r.ShellEdge) = (0.50f, 1.02f, 0.36f, 0.55f, 0, 0, 0.10f, 0.30f, 0.35f);
        (r.BellyClear, r.LegLength, r.Sprawl, r.LegThickness, r.ThighSize, r.FootSize, r.ToeLength, r.Claws, r.Webbed) = (0.08f, 0.50f, 0.52f, 0.050f, 0.080f, 0.078f, 1.15f, 0.045f, 1);
        (r.NeckLength, r.NeckAngle, r.NeckThickness, r.HeadSize, r.MuzzleLength, r.MuzzleTaper, r.EyeSize, r.SeaBeak) = (0.40f, 18, 0.074f, 0.108f, 0.075f, 0.62f, 0.024f, 0.2f);
        (r.TailLength, r.TailThickness, r.TailAngle) = (0.34f, 0.045f, 20);
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor, r.SpikeColor, r.HornColor, r.ShellMarkColor, r.StripeColor, r.EyeColor) = ("#3E5A32", "#304828", "#E0C860", "#3A5430", "#4A663A", "#3E4A2A", "#56622E", "#C8B84A", "#DCD25A", "#9AB04A");
        (r.Lines, r.CheekPatch, r.CheekColor, r.BellyHeight, r.Mottle) = (0.35f, 1, "#CC2E22", 0.16f, 0.3f);
        change(r);
    });
}
