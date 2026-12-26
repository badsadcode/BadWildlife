using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using BadWildlife.Core;

namespace BadWildlife.App;

/// <summary>Builds a row per entry in <see cref="AnimalParameters"/>, so new parameters show up without touching the UI.</summary>
public sealed class ParameterPanel : StackPanel
{
    private const string LockIcon = "M4 6V4a4 4 0 0 1 8 0v2h1v9H3V6h1zm2 0h4V4a2 2 0 0 0-4 0v2z";
    private static readonly string[] OpenGroups = ["Animal", "Body", "Bird", "Reptile", "Snake", "Frog", "Spider", "Fish", "Fins", "Sea reptile", "Shell", "Seal", "Dinosaur", "Head", "Colours"];

    private readonly List<Action<AnimalRecipe>> _refresh = [];
    private bool _updating;

    public void Bind(EditorSession session)
    {
        foreach (var group in AnimalParameters.All.GroupBy(p => p.Group).OrderBy(g => g.Key switch { "Animal" => 0, "Body" => 1, "Reptile" or "Snake" or "Frog" or "Spider" or "Fish" or "Fins" or "Sea reptile" or "Shell" or "Seal" or "Dinosaur" => 2, _ => 3 }))
        {
            var rows = new StackPanel();
            if (group.Key == "Animal") { rows.Children.Add(SeedRow(session)); rows.Children.Add(AttackRow(session)); }
            foreach (var p in group) rows.Children.Add(Row(session, p));
            var section = Section(group.Key, rows);
            var sliders = group.ToList();
            _refresh.Add(r => section.IsVisible = sliders.Any(p => p.Fits(r))); // no udders for pigeons
            if (group.Key == "Reptile") _refresh.Add(r => section.Header = r.Body switch { BodyKind.Bat => "Small legs", BodyKind.Frog => "Low body", BodyKind.Spider => "Legs", BodyKind.Fish => "Head shape", BodyKind.Seal => "Teeth", BodyKind.Dinosaur => "Jaws, scales, armour", _ => "Reptile" }); // they share a few of its sliders
            if (group.Key == "Fins") _refresh.Add(r => section.Header = r.Body == BodyKind.Seal ? "Flippers" : "Fins");
        }
        var colors = new StackPanel();
        colors.Children.Add(VarietyRow(session));
        foreach (var row in ColorRows(session)) colors.Children.Add(row);
        Section("Colours", colors);
        session.RecipeChanged += () =>
        {
            _updating = true;
            var shown = Varieties.Settle(session.Recipe); // sliders and colours show what you see
            foreach (var refresh in _refresh) refresh(shown);
            _updating = false;
        };
    }

    private Expander Section(string title, Control content)
    {
        var section = new Expander
        {
            Header = title, Content = content, IsExpanded = OpenGroups.Contains(title), HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 0, 0, 4), Padding = new Thickness(8, 6),
        };
        Children.Add(section);
        return section;
    }

    private Grid Row(EditorSession session, AnimalParameter p)
    {
        int decimals = p.Step >= 1 ? 0 : p.Step >= 0.01f ? 2 : 3;
        var (min, max) = (p.Min, p.Max);
        var slider = new Slider { Minimum = 0, Maximum = 1 };
        var box = Number((decimal)p.Min, (decimal)p.Max, (decimal)p.Step, "F" + decimals);
        bool curved = p.Key == "Size"; // from rabbit to moose: a squared slider gives small animals enough travel
        slider.ValueChanged += (_, e) =>
        {
            if (_updating) return;
            float t = (float)e.NewValue;
            session.Edit(p.Key, r => Change(r, min + (max - min) * (curved ? t * t : t)));
        };
        box.ValueChanged += (_, e) => { if (!_updating && e.NewValue is { } v) session.Edit(p.Key, r => Change(r, (float)v)); };
        var row = Layout(p.Label, slider, box, p.Jitter > 0 ? Lock(session, p.Key, p.Label) : null);
        var name = row.Children.OfType<TextBlock>().First();
        _refresh.Add(r =>
        {
            row.IsVisible = p.Fits(r);
            (min, max) = p.Range(r);
            (box.Minimum, box.Maximum) = ((decimal)min, (decimal)max);
            name.Text = p.LabelFor(r);
            float value = p.Get(r), t = Math.Clamp((value - min) / (max - min), 0, 1);
            slider.Value = curved ? MathF.Sqrt(t) : t;
            box.Value = Math.Clamp(Math.Round((decimal)value, decimals), (decimal)min, (decimal)max);
        });
        return row;

        // Changing something the variety decides makes the whole look the recipe's own.
        void Change(AnimalRecipe r, float value)
        {
            if (p.Get(Varieties.Settle(r)) != p.Get(r)) Varieties.Write(r);
            p.SetRounded(r, value);
        }
    }

    private Grid SeedRow(EditorSession session)
    {
        var box = Number(0, 999_999_999, 1, "0");
        box.ValueChanged += (_, e) => { if (!_updating && e.NewValue is { } v) session.Edit("Seed", r => r.Seed = (ulong)v); };
        var next = new Button { Content = "New seed", HorizontalAlignment = HorizontalAlignment.Left };
        ToolTip.SetTip(next, "Another animal of the same kind");
        next.Click += (_, _) =>
        {
            var recipe = session.Recipe.Clone();
            recipe.Seed = (ulong)Random.Shared.Next(1_000_000);
            session.Replace(recipe);
        };
        _refresh.Add(r => box.Value = r.Seed);
        return Layout("Seed", next, box, Lock(session, "Seed", "Seed"));
    }

    /// <summary>How the animal fights: its own way, or another that its body can do.</summary>
    private Grid AttackRow(EditorSession session)
    {
        const string own = "Its own way";
        var box = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch };
        Avalonia.Automation.AutomationProperties.SetName(box, "Attack");
        box.SelectionChanged += (_, _) =>
        {
            if (!_updating && box.SelectedItem is string pick) session.Edit("Attack", r => r.Attack = pick == own ? AttackKind.None : Enum.Parse<AttackKind>(pick));
        };
        _refresh.Add(r =>
        {
            string[] items = [own, .. Motion.Attacks(r).Select(k => k.ToString())];
            if (box.ItemsSource is not string[] old || !old.SequenceEqual(items)) box.ItemsSource = items;
            box.SelectedItem = items.Contains(r.Attack.ToString()) ? r.Attack.ToString() : own;
        });
        return Layout("Attack", box, null, null);
    }

    /// <summary>Which variety or breed a species with several comes in.</summary>
    private Grid VarietyRow(EditorSession session)
    {
        const string own = "Own look", seed = "Picked by the seed";
        var box = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch };
        Avalonia.Automation.AutomationProperties.SetName(box, "Variety");
        box.SelectionChanged += (_, _) =>
        {
            if (_updating || box.SelectedItem is not string pick) return;
            session.Edit("Variety", r => { if (pick == own) Varieties.Write(r); else Varieties.Choose(r, pick == seed ? Varieties.BySeed : pick); });
        };
        var row = Layout("Variety", box, null, null);
        _refresh.Add(_ =>
        {
            var recipe = session.Recipe;
            var names = Varieties.Of(recipe);
            row.IsVisible = names.Count > 0;
            string[] items = [seed, .. names, own];
            if (box.ItemsSource is not string[] old || !old.SequenceEqual(items)) box.ItemsSource = items;
            box.SelectedItem = string.IsNullOrEmpty(recipe.Variety) ? own : items.FirstOrDefault(i => i.Equals(recipe.Variety, StringComparison.OrdinalIgnoreCase)) ?? seed;
        });
        return row;
    }

    private IEnumerable<Control> ColorRows(EditorSession session)
    {
        const BodyKind beast = BodyKind.Beast, bird = BodyKind.Bird, reptile = BodyKind.Reptile, snake = BodyKind.Snake, frog = BodyKind.Frog, bat = BodyKind.Bat, spider = BodyKind.Spider, fish = BodyKind.Fish, seal = BodyKind.Seal, dino = BodyKind.Dinosaur;
        yield return Row("Coat", r => r.CoatColor, (r, c) => r.CoatColor = c, not: [spider]);
        yield return Row("Front body", r => r.CoatColor, (r, c) => r.CoatColor = c, [spider]);
        yield return Row("Back", r => r.BackColor, (r, c) => r.BackColor = c, not: [spider]);
        yield return Row("Abdomen", r => r.BackColor, (r, c) => r.BackColor = c, [spider]);
        yield return Row("Belly", r => r.BellyColor, (r, c) => r.BellyColor = c);
        yield return Row("Legs", r => r.LegColor, (r, c) => r.LegColor = c, not: [snake, fish, seal]);
        yield return Row("Muzzle, bare face", r => r.MuzzleColor, (r, c) => r.MuzzleColor = c, not: [spider]);
        yield return Row("Head", r => r.HeadColor, (r, c) => r.HeadColor = c, [bird]);
        yield return Row("Neck", r => r.NeckColor, (r, c) => r.NeckColor = c, [bird]);
        yield return Row("Breast", r => r.BreastColor, (r, c) => r.BreastColor = c, [bird]);
        yield return Row("Wings", r => r.WingColor, (r, c) => r.WingColor = c, [bird]);
        yield return Row("Wing bar", r => r.WingBarColor, (r, c) => r.WingBarColor = c, [bird]);
        yield return Row("Wing tips", r => r.WingTipColor, (r, c) => r.WingTipColor = c, [bird]);
        yield return Row("Tail", r => r.TailColor, (r, c) => r.TailColor = c, [bird]);
        yield return Row("Beak", r => r.BeakColor, (r, c) => r.BeakColor = c, [bird]);
        yield return Row("Comb, wattles", r => r.CombColor, (r, c) => r.CombColor = c, [bird]);
        yield return Row("Chick's down", r => r.DownColor, (r, c) => r.DownColor = c, [bird]);
        yield return Row("Tail tip", r => r.TailTipColor, (r, c) => r.TailTipColor = c, not: [frog, bat, spider, seal]);
        yield return Row("Inner ear, udder", r => r.InnerEarColor, (r, c) => r.InnerEarColor = c, [beast, bat]);
        yield return Row("Nose", r => r.NoseColor, (r, c) => r.NoseColor = c, [beast, bat, seal]);
        yield return Row("Eyes", r => r.EyeColor, (r, c) => r.EyeColor = c);
        yield return Row("Horn, claws", r => r.HornColor, (r, c) => r.HornColor = c, not: [spider, fish, seal]);
        yield return Row("Sword, tusk, lamp", r => r.HornColor, (r, c) => r.HornColor = c, [fish]);
        yield return Row("Whiskers, tusks", r => r.HornColor, (r, c) => r.HornColor = c, [seal]);
        yield return Row("Jaws", r => r.HornColor, (r, c) => r.HornColor = c, [spider]);
        yield return Row("Markings, leg rings", r => r.StripeColor, (r, c) => r.StripeColor = c, [spider]);
        yield return Row("Knees", r => r.FootColor, (r, c) => r.FootColor = c, [spider]);
        yield return Row("Long hair", r => r.HairColor, (r, c) => r.HairColor = c, [beast, bat]);
        yield return Row("Lion's mane, face", r => r.ManeColor, (r, c) => r.ManeColor = c, [beast]);
        yield return Row("Lion's mane, middle", r => r.ManeMiddleColor, (r, c) => r.ManeMiddleColor = c, [beast]);
        yield return Row("Wool", r => r.WoolColor, (r, c) => r.WoolColor = c, [beast]);
        yield return Row("Stripes", r => r.StripeColor, (r, c) => r.StripeColor = c, [beast, bat]);
        yield return Row("Speckle, stripe", r => r.StripeColor, (r, c) => r.StripeColor = c, [bird]);
        yield return Row("Stripes, spots", r => r.StripeColor, (r, c) => r.StripeColor = c, [reptile, frog, fish, dino]);
        yield return Row("Spots", r => r.StripeColor, (r, c) => r.StripeColor = c, [seal]);
        yield return Row("Markings", r => r.StripeColor, (r, c) => r.StripeColor = c, [snake]);
        yield return Row("Marking's edge", r => r.EdgeColor, (r, c) => r.EdgeColor = c, [snake, fish]);
        yield return Row("Spikes, thorns, shell", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [reptile]);
        yield return Row("Spikes, thorns", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [frog]);
        yield return Row("Plates, sail, armour", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [dino]);
        yield return Row("Spikes, thorns", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [snake, fish]);
        yield return Row("Mouth", r => r.MouthColor, (r, c) => r.MouthColor = c, [reptile, frog, dino]);
        yield return Row("Mouth", r => r.MouthColor, (r, c) => r.MouthColor = c, [snake, fish, seal]);
        yield return Row("Tongue", r => r.TongueColor, (r, c) => r.TongueColor = c, [reptile, frog, dino]);
        yield return Row("Tongue", r => r.TongueColor, (r, c) => r.TongueColor = c, [snake]);
        yield return Row("Frill", r => r.FrillColor, (r, c) => r.FrillColor = c, [reptile]);
        yield return Row("Crest, shield, frill", r => r.FrillColor, (r, c) => r.FrillColor = c, [dino]);
        yield return Row("Feathers", r => r.WingsColor, (r, c) => r.WingsColor = c, [dino]);
        yield return Row("Feather tips", r => r.WingsTipColor, (r, c) => r.WingsTipColor = c, [dino]);
        yield return Row("Patches", r => r.PatchColor, (r, c) => r.PatchColor = c, not: [frog]);
        yield return Row("Blaze, neck ring", r => r.BlazeColor, (r, c) => r.BlazeColor = c, not: [frog, bat, spider, fish, seal, dino]);
        yield return Row("Saddle", r => r.BlazeColor, (r, c) => r.BlazeColor = c, [fish]);
        yield return Row("Pale band, cross", r => r.BlazeColor, (r, c) => r.BlazeColor = c, [spider]);
        yield return Row("Spikes, plates, sail", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [beast, bat]);
        yield return Row("Wings", r => r.WingsColor, (r, c) => r.WingsColor = c, [beast, bat]);
        yield return Row("Wing tips, fingers", r => r.WingsTipColor, (r, c) => r.WingsTipColor = c, [beast, bat]);
        yield return Row("Fins", r => r.WingsColor, (r, c) => r.WingsColor = c, [fish]);
        yield return Row("Fin tips", r => r.WingsTipColor, (r, c) => r.WingsTipColor = c, [fish]);
        yield return Row("Shell", r => r.SpikeColor, (r, c) => r.SpikeColor = c, [fish]);
        yield return Row("Shell's markings", r => r.ShellMarkColor, (r, c) => r.ShellMarkColor = c, [reptile]);
        yield return Row("Cheek patch", r => r.CheekColor, (r, c) => r.CheekColor = c, [reptile]);
        yield return Row("Flippers", r => r.WingsColor, (r, c) => r.WingsColor = c, [seal]);
        yield return Row("Flipper tips", r => r.WingsTipColor, (r, c) => r.WingsTipColor = c, [seal]);
        yield return Row("Hooves", r => r.FootColor, (r, c) => r.FootColor = c, [beast]);
        yield return Row("Hands, feet", r => r.FootColor, (r, c) => r.FootColor = c, [frog]);
        yield return Row("Flanks", r => r.FlankColor, (r, c) => r.FlankColor = c, [frog]);
        yield return Row("Claws", r => r.FootColor, (r, c) => r.FootColor = c, [bat]);

        Control Row(string label, Func<AnimalRecipe, string> get, Action<AnimalRecipe, string> set, BodyKind[]? only = null, BodyKind[]? not = null)
        {
            var picker = new ColorPicker { IsAlphaEnabled = false, HorizontalAlignment = HorizontalAlignment.Left };
            picker.ColorChanged += (_, e) =>
            {
                if (!_updating) session.Edit("color." + label, r => { Varieties.Write(r); set(r, $"#{e.NewColor.R:X2}{e.NewColor.G:X2}{e.NewColor.B:X2}"); });
            };
            var row = Layout(label, picker, null, null);
            _refresh.Add(r => { picker.Color = Color.Parse(get(r)); row.IsVisible = only?.Contains(r.Body) != false && not?.Contains(r.Body) != true; });
            return row;
        }
    }

    private static ToggleButton Lock(EditorSession session, string key, string label)
    {
        var button = new ToggleButton { Classes = { "lock" }, Content = new PathIcon { Data = Geometry.Parse(LockIcon) } };
        ToolTip.SetTip(button, $"Keep {label.ToLowerInvariant()} when making variations");
        Avalonia.Automation.AutomationProperties.SetName(button, "Lock " + label);
        button.IsCheckedChanged += (_, _) => { if (button.IsChecked == true) session.Locked.Add(key); else session.Locked.Remove(key); };
        return button;
    }

    private static NumericUpDown Number(decimal min, decimal max, decimal step, string format) => new()
    {
        Minimum = min, Maximum = max, Increment = step, FormatString = format, ShowButtonSpinner = false,
        NumberFormat = System.Globalization.NumberFormatInfo.InvariantInfo, MinWidth = 0, MinHeight = 24, Height = 24, VerticalContentAlignment = VerticalAlignment.Center, Padding = new Thickness(6, 2),
    };

    private static Grid Layout(string label, Control main, Control? value, Control? end)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("100,*,58,24"), Margin = new Thickness(0, 1) };
        Place(new TextBlock { Text = label, TextTrimming = TextTrimming.CharacterEllipsis }, 0);
        Place(main, 1);
        if (value is null) Grid.SetColumnSpan(main, 2);
        else { value.Margin = new Thickness(6, 0, 0, 0); Place(value, 2); }
        if (end is not null) { end.HorizontalAlignment = HorizontalAlignment.Right; Place(end, 3); }
        return grid;

        void Place(Control c, int column)
        {
            c.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(c, column);
            grid.Children.Add(c);
        }
    }
}
