namespace BadWildlife.Core;

/// <summary>Nobody knows what colour most dinosaurs were, so these are guesses; some varieties are close relatives with other proportions.</summary>
internal static class DinoVarieties
{
    public static readonly Dictionary<string, (string Name, Action<AnimalRecipe> Change)[]> All = new()
    {
        ["T. rex"] =
        [
            ("Brown", _ => { }),
            ("Forest", r => { Skin(r, "#55643E", "#36442A", "#C6C298", "#4E5C3A", "#5E6C46"); r.StripeColor = "#26301C"; }),
            ("Ash", r => { Skin(r, "#5A5856", "#383736", "#B8B2A6", "#52504E", "#646260"); (r.StripeColor, r.EyeColor) = ("#222120", "#C8401E"); }),
            ("Albino", r => { Skin(r, "#E6DDD0", "#DACFC0", "#F2ECE2", "#E2D8CA", "#EAD8CE"); (r.StripeColor, r.EyeColor, r.HornColor) = ("#CDBEAC", "#C84A4A", "#A89A88"); }),
            ("Fluffy", r =>
            {
                // Its cousin Yutyrannus wore feathers. This one borrowed them.
                Skin(r, "#7A6248", "#4E3C2C", "#D8C8A8", "#8A7458", "#8A7056");
                (r.Shaggy, r.Stripes) = (0.85f, 0);
            }),
        ],
        ["Allosaurus"] =
        [
            ("Tiger", _ => { }),
            ("Slate", r => { Skin(r, "#5E6A72", "#3E484F", "#C4C4B4", "#566168", "#68747C"); r.StripeColor = "#272E33"; }),
            ("Giganotosaurus", r =>
            {
                Skin(r, "#7D7460", "#544D40", "#CFC3A2", "#736A58", "#867C68");
                (r.Size, r.HornLength, r.HeadSize, r.MuzzleLength, r.ArmLength, r.StripeColor, r.Gait) = (3.6f, 0, 0.104f, 0.245f, 0.30f, "#37322A", GaitKind.Amble);
            }),
        ],
        ["Carnotaurus"] =
        [
            ("Red", _ => { }),
            ("Sand", r => { Skin(r, "#A88A5E", "#765E3E", "#E0CFA6", "#9A7E56", "#B09468"); r.StripeColor = "#54402A"; }),
            ("Night", r => { Skin(r, "#3E3C44", "#26252B", "#96908A", "#38363E", "#48464E"); (r.StripeColor, r.EyeColor) = ("#17161A", "#D85A2A"); }),
        ],
        ["Spinosaurus"] =
        [
            ("River", _ => { }),
            ("Swamp", r => { Skin(r, "#4E5A3C", "#343E28", "#BDB88C", "#485338", "#58643F"); (r.SpikeColor, r.StripeColor) = ("#7A6A34", "#232A1A"); }),
            ("Baryonyx", r =>
            {
                // No sail, but the same taste for fish.
                Skin(r, "#80705A", "#574B3C", "#D4C6A4", "#766752", "#8A7A62");
                (r.Sail, r.Size, r.HandClaws, r.HockHeight, r.StripeColor) = (0, 2.3f, 0.150f, 0.31f, "#3A3026");
            }),
        ],
        ["Dilophosaurus"] =
        [
            ("Green", _ => { }),
            ("Blue crest", r => { Skin(r, "#8A7A5C", "#5E5240", "#DCCFA8", "#7E6F54", "#948466"); (r.FrillColor, r.StripeColor) = ("#3E78A8", "#40372A"); }),
            ("Spitter", r =>
            {
                // The frill and the spitting come from a certain film, not from any fossil.
                Skin(r, "#5F7A44", "#43582F", "#D8D2A0", "#5A7240", "#6C8650");
                (r.Frill, r.FrillColor, r.Attack, r.Size) = (0.20f, "#D84A24", AttackKind.Threat, 0.75f);
            }),
        ],
        ["Velociraptor"] =
        [
            ("Tawny", _ => { }),
            ("Snowy", r => { Skin(r, "#DAD6CC", "#C4BEB2", "#F1EEE6", "#A89C88", "#CFC8BA"); (r.WingsColor, r.WingsTipColor, r.StripeColor) = ("#CFCABE", "#3A3630", "#8E877A"); }),
            ("Raven", r => { Skin(r, "#2C2E38", "#1C1D25", "#4A4A52", "#3A3A40", "#34363F"); (r.WingsColor, r.WingsTipColor, r.StripeColor) = ("#23253A", "#3E4A78", "#15161C"); }),
            ("Deinonychus", r => { Skin(r, "#6E6A4A", "#48462F", "#D2C89E", "#7E7450", "#7A7452"); (r.Size, r.HeadSize, r.WingsColor, r.WingsTipColor, r.StripeColor) = (0.95f, 0.097f, "#54502F", "#B8472A", "#34321F"); }),
            ("Scaly", r => { Skin(r, "#8A6B48", "#5E4730", "#D8C59C", "#7E6142", "#947452"); (r.FurShare, r.Plumes, r.StripeColor) = (0, 0, "#3A2A1C"); }), // as the films would have it
        ],
        ["Utahraptor"] =
        [
            ("Slate", _ => { }),
            ("Rust", r => { Skin(r, "#8C4E30", "#5C321F", "#DCC09A", "#8A6A4A", "#9C5E3E"); (r.WingsColor, r.WingsTipColor, r.StripeColor) = ("#66381F", "#E0C79A", "#3A2014"); }),
            ("Snowy", r => { Skin(r, "#D6D2C8", "#BEB8AC", "#EFEBE2", "#A0968A", "#CAC4B8"); (r.WingsColor, r.WingsTipColor, r.StripeColor) = ("#C6C0B4", "#35322E", "#8A8378"); }),
        ],
        ["Compsognathus"] =
        [
            ("Green", _ => { }),
            ("Sand", r => { Skin(r, "#B09664", "#7E6942", "#EADDB6", "#A48B5C", "#BBA272"); r.StripeColor = "#5C4A2C"; }),
            ("Ginger", r => { Skin(r, "#A8643A", "#74422A", "#EAD9BE", "#9A5C36", "#B27048"); (r.StripeColor, r.Shaggy) = ("#EADCC4", 0.7f); }),
        ],
        ["Gallimimus"] =
        [
            ("Tan", _ => { }),
            ("Grey", r => { Skin(r, "#7E7C78", "#545250", "#D8D4CC", "#A09A90", "#8E8A84"); (r.WingsColor, r.WingsTipColor) = ("#4A4846", "#D8D4CC"); }),
            ("Pink neck", r => { Skin(r, "#4E4640", "#352F2B", "#C9BBA8", "#C49A8A", "#C89080"); (r.WingsColor, r.WingsTipColor) = ("#38322E", "#EFE8DC"); }),
        ],
        ["Oviraptor"] =
        [
            ("Teal", _ => { }),
            ("Cassowary", r => { Skin(r, "#2A2826", "#1C1B1A", "#3A3836", "#8A8270", "#3A6EA0"); (r.WingsColor, r.WingsTipColor, r.HornColor) = ("#201F1E", "#4A4642", "#B8A070"); }),
            ("Rose", r => { Skin(r, "#B87A6A", "#8A5448", "#EBD9C6", "#A88C78", "#C88E70"); (r.WingsColor, r.WingsTipColor) = ("#93594C", "#F0E4D2"); }),
        ],
        ["Therizinosaurus"] =
        [
            ("Brown", _ => { }),
            ("Panda", r => { Skin(r, "#E4DED0", "#2C2A28", "#EFEADF", "#2C2A28", "#EAE4D6"); (r.WingsColor, r.WingsTipColor) = ("#2C2A28", "#4A4642"); }),
            ("Moss", r => { Skin(r, "#5E6A42", "#3E482C", "#C8C294", "#6A6E4A", "#768054"); (r.WingsColor, r.WingsTipColor) = ("#46522F", "#C8B25A"); }),
        ],
        ["Pachycephalosaurus"] =
        [
            ("Orange dome", _ => { }),
            ("Blue dome", r => { Skin(r, "#7A7264", "#544E44", "#D6CDB8", "#70685C", "#857C6E"); (r.FrillColor, r.StripeColor) = ("#3E74A0", "#3A362F"); }),
            ("Green", r => { Skin(r, "#6A7A4A", "#4A5634", "#D6D0A2", "#627044", "#768656"); (r.FrillColor, r.StripeColor) = ("#C8B050", "#333C22"); }),
        ],
        ["Triceratops"] =
        [
            ("Grey-brown", _ => { }),
            ("Green", r => { Skin(r, "#66704A", "#485034", "#CFC79C", "#5C6644", "#727C54"); r.FrillColor = "#C4562E"; }),
            ("Slate", r => { Skin(r, "#5E6468", "#42474B", "#BDB9AC", "#565C60", "#6A7074"); (r.FrillColor, r.HornColor) = ("#8A5A6A", "#CFC4A8"); }),
            ("Torosaurus", r => { Skin(r, "#8A6A4C", "#604932", "#D8C39C", "#7E6146", "#967658"); (r.Shield, r.ShieldWidth, r.FrillColor) = (0.52f, 1.0f, "#B8452C"); }),
        ],
        ["Styracosaurus"] =
        [
            ("Red-brown", _ => { }),
            ("Sand", r => { Skin(r, "#B09468", "#7E6846", "#E4D6B0", "#A48960", "#BC9F74"); (r.FrillColor, r.StripeColor, r.HornColor) = ("#4E7A8A", "#5E4C32", "#5A4C3C"); }),
            ("Pachyrhinosaurus", r =>
            {
                // A knob where the others keep their horn.
                Skin(r, "#5E5A54", "#403D39", "#BDB4A2", "#56524C", "#6C6760");
                (r.NoseHorn, r.ShieldSpikes, r.Stripes, r.FrillColor) = (0.050f, 0.16f, 0, "#A84A34");
            }),
        ],
        ["Protoceratops"] = [("Sand", _ => { }), ("Red desert", r => { Skin(r, "#A8603E", "#74402A", "#E2C49C", "#9A5838", "#B46C48"); (r.FrillColor, r.StripeColor) = ("#D8A24A", "#4E2A1A"); }), ("Grey", r => { Skin(r, "#8A847A", "#605B54", "#DAD3C4", "#7E786E", "#968F84"); (r.FrillColor, r.StripeColor) = ("#8A5A7A", "#443F3A"); })],
        ["Stegosaurus"] =
        [
            ("Green", _ => { }),
            ("Rust", r => { Skin(r, "#8C6242", "#5E402C", "#DCC79E", "#80583C", "#9A6E4C"); r.SpikeColor = "#D0A040"; }),
            ("Slate", r => { Skin(r, "#5A666E", "#3C464C", "#C6C4B4", "#525E66", "#68747C"); r.SpikeColor = "#A84E5A"; }),
        ],
        ["Kentrosaurus"] = [("Brown", _ => { }), ("Olive", r => { Skin(r, "#6A6E42", "#484B2C", "#D2CB9A", "#60643C", "#767A4C"); (r.SpikeColor, r.StripeColor) = ("#C87A3A", "#2E301C"); }), ("Black tips", r => { Skin(r, "#A08A6A", "#6E5E48", "#E2D6B8", "#94805F", "#AC9676"); (r.SpikeColor, r.StripeColor) = ("#2E2822", "#54452F"); })],
        ["Ankylosaurus"] =
        [
            ("Brown", _ => { }),
            ("Red", r => { Skin(r, "#8A4E38", "#5E3426", "#D6B894", "#7E4632", "#96593F"); (r.SpikeColor, r.HornColor) = ("#C9B08A", "#C9B08A"); }),
            ("Stone", r => { Skin(r, "#6A6E70", "#4A4E50", "#C2C0B6", "#606466", "#777B7D"); (r.SpikeColor, r.HornColor) = ("#3E4042", "#4A4C4E"); }),
        ],
        ["Parasaurolophus"] =
        [
            ("Green", _ => { }),
            ("Sunset", r => { Skin(r, "#B0683A", "#7A4426", "#EAD4A8", "#A25F34", "#BE7646"); (r.FrillColor, r.StripeColor) = ("#3E6E9A", "#5A301A"); }),
            ("Blue-grey", r => { Skin(r, "#66788A", "#46545F", "#D2D2C2", "#5E6F80", "#74879A"); (r.FrillColor, r.StripeColor) = ("#D8A03A", "#303B46"); }),
        ],
        ["Corythosaurus"] = [("Ochre", _ => { }), ("Green", r => { Skin(r, "#5E7A50", "#405638", "#DAD4A6", "#567048", "#6E8A5E"); r.StripeColor = "#2C3C26"; }), ("Edmontosaurus", r => { Skin(r, "#7A6E5E", "#544B40", "#CFC4AC", "#70655A", "#867A6A"); (r.Casque, r.MuzzleLength, r.StripeColor) = (0, 0.200f, "#3A342C"); })],
        ["Iguanodon"] = [("Olive", _ => { }), ("Brown", r => { Skin(r, "#84664A", "#5A4432", "#DAC6A0", "#785D44", "#927256"); r.StripeColor = "#3C2C20"; }), ("Grey", r => { Skin(r, "#74787A", "#505456", "#CCC9BE", "#6A6E70", "#828688"); r.StripeColor = "#383B3D"; })],
        ["Brachiosaurus"] =
        [
            ("Grey-green", _ => { }),
            ("Brown", r => Skin(r, "#8A7258", "#604E3C", "#D8C8A6", "#7E6850", "#987E62")),
            ("Giraffe", r => { Skin(r, "#C49A5C", "#A87E48", "#EADCB8", "#B89058", "#CDA468"); (r.Net, r.StripeColor) = (0.55f, "#6E4526"); }), // the job is the same, after all
        ],
        ["Diplodocus"] = [("Striped", _ => { }), ("Green", r => { Skin(r, "#66744E", "#465236", "#D0CA9E", "#5E6B48", "#74825A"); r.StripeColor = "#323C26"; }), ("Grey", r => { Skin(r, "#74787C", "#50545A", "#C8C6BC", "#6A6E72", "#82868A"); (r.StripeColor, r.Stripes) = ("#3E4246", 0.15f); })],
        ["Apatosaurus"] =
        [
            ("Grey", _ => { }),
            ("Brown", r => Skin(r, "#7E664C", "#574534", "#CFBE9C", "#745D45", "#8C7256")),
            ("Argentinosaurus", r =>
            {
                // Thirty-odd metres. Please measure the terrain first.
                Skin(r, "#8E8470", "#645C4E", "#D2C8AE", "#847A67", "#9A907B");
                (r.Size, r.NeckLength, r.NeckAngle, r.TailLength, r.Posture) = (5.6f, 1.90f, 36, 2.10f, 6);
            }),
        ],
    };

    private static void Skin(AnimalRecipe r, string coat, string back, string belly, string legs, string face) =>
        (r.CoatColor, r.BackColor, r.BellyColor, r.LegColor, r.MuzzleColor) = (coat, back, belly, legs, face);
}
