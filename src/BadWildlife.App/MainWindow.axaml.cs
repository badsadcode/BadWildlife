using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using BadWildlife.Core;
using BadWildlife.Rendering;
using AvaloniaImage = Avalonia.Controls.Image;

namespace BadWildlife.App;

public sealed partial class MainWindow : Window
{
    private static readonly FilePickerFileType RecipeType = new("BadWildlife recipe") { Patterns = ["*.wildlife.json"] };
    /// <summary>The buttons are the list of clips, so that a button cannot play another one's.</summary>
    private readonly string[] _clipNames;
    private static readonly float[] Speeds = [0, 0.25f, 1];

    private readonly EditorSession _session = new();
    private readonly List<(Button Button, AvaloniaImage Picture, AnimalRecipe Recipe)> _species = [];
    /// <summary>Pictures made so far. Each group is only drawn when it is opened for the first time in a style.</summary>
    private readonly Dictionary<(string Species, AnimalStyle Style), WriteableBitmap> _pictures = [];
    private readonly List<(Button Button, AvaloniaImage Picture)> _variations = [];
    private readonly AnimalRecipe?[] _variationRecipes = new AnimalRecipe?[6];
    private int _speciesRun, _variationRun;
    private bool _updating;
    private string? _framedSpecies, _shownSpecies;

    public MainWindow()
    {
        InitializeComponent();
        _clipNames = [.. ClipList.Items.OfType<ListBoxItem>().Select(i => (string)(i.Tag ?? i.Content!))];
        BuildTiles();
        BudgetBox.Minimum = AnimalParameters.MinimumBudget;
        BudgetBox.Maximum = AnimalParameters.MaximumBudget;
        Parameters.Bind(_session);
        _session.RecipeChanged += ShowRecipe;
        _session.AnimalChanged += ShowAnimal;
        _session.Failed += e => Status($"Could not generate the animal: {e.Message}");
        Viewport.Failed += message => Status($"The 3D view stopped: {message}");
        Viewport.FrameRendered += gpu => { if (gpu is { } ms) FrameText.Text = $"GPU {ms:0.00} ms per frame  ·  Drag to orbit, right-drag to pan, scroll to zoom, double-click to frame"; };

        StyleList.ItemsSource = Enum.GetValues<AnimalStyle>().Select(s => s == AnimalStyle.LowPoly ? "Low-poly" : s.ToString()).ToList();
        StyleList.SelectionChanged += (_, _) =>
        {
            if (_updating || StyleList.SelectedIndex < 0) return;
            _session.Edit("style", r => r.Style = (AnimalStyle)StyleList.SelectedIndex);
            RefreshSpecies();
            Shuffle();
        };
        GroupList.ItemsSource = SpeciesGroups.All.Select(g => g.Name).ToList();
        GroupList.SelectionChanged += (_, _) => { if (GroupList.SelectedIndex >= 0) OpenGroup(SpeciesGroups.All[GroupList.SelectedIndex].Presets); };
        ClipList.SelectionChanged += (_, _) => { Viewport.Playing = _clipNames[Math.Max(ClipList.SelectedIndex, 0)]; ShowStats(); };
        ClipList.SelectedIndex = 2;
        SpeedList.SelectionChanged += (_, _) => Viewport.Speed = Speeds[Math.Max(SpeedList.SelectedIndex, 0)];
        SpeedList.SelectedIndex = 2;
        ModeList.SelectionChanged += (_, _) => Viewport.Mode = (ViewMode)Math.Max(ModeList.SelectedIndex, 0);
        ModeList.SelectedIndex = 0;
        LodList.SelectionChanged += (_, _) => { Viewport.Lod = LodList.SelectedIndex == 3 ? -1 : Math.Max(LodList.SelectedIndex, 0); ShowStats(); };
        LodList.SelectedIndex = 0;
        BudgetSlider.ValueChanged += (_, e) =>
        {
            if (!_updating) SetBudget((int)Math.Round(AnimalParameters.MinimumBudget * Math.Pow(AnimalParameters.MaximumBudget / (double)AnimalParameters.MinimumBudget, e.NewValue)));
        };
        BudgetBox.ValueChanged += (_, e) => { if (!_updating && e.NewValue is { } v) SetBudget((int)v); };
        NameBox.TextChanged += (_, _) => { if (!_updating) _session.Edit("name", r => r.Name = NameBox.Text ?? ""); };
        UndoButton.Click += (_, _) => _session.Undo();
        RedoButton.Click += (_, _) => _session.Redo();
        ShuffleButton.Click += (_, _) => Shuffle();
        OpenButton.Click += async (_, _) => await Guard(Open);
        SaveButton.Click += async (_, _) => await Guard(Save);
        ExportButton.Click += async (_, _) => await Guard(Export);

        _session.Start();
        Shuffle();
    }

    private void SetBudget(int budget) => _session.Edit("budget", r => r.TriangleBudget = budget);

    // ---------------------------------------------------------------- tiles

    private void BuildTiles()
    {
        for (int i = 0; i < _variationRecipes.Length; i++)
        {
            int index = i;
            var (button, picture) = Tile($"Variation {i + 1}", false);
            button.Click += (_, _) =>
            {
                if (_variationRecipes[index] is not { } recipe) return;
                _session.Replace(recipe);
                Shuffle();
            };
            VariationGrid.Children.Add(button);
            _variations.Add((button, picture));
        }
    }

    private void OpenGroup(IReadOnlyList<AnimalRecipe> presets)
    {
        SpeciesGrid.Children.Clear();
        _species.Clear();
        foreach (var recipe in presets)
        {
            var (button, picture) = Tile(recipe.Species, true);
            button.Classes.Set("selected", recipe.Species == _session.Recipe.Species);
            button.Click += (_, _) =>
            {
                var next = recipe.Clone();
                next.Style = _session.Recipe.Style;
                _session.Replace(next);
                Shuffle();
            };
            SpeciesGrid.Children.Add(button);
            _species.Add((button, picture, recipe));
        }
        RefreshSpecies();
    }

    private static (Button, AvaloniaImage) Tile(string name, bool caption)
    {
        var picture = new AvaloniaImage { Height = caption ? 44 : 84 };
        var content = new StackPanel { Children = { picture } };
        // Long names shrink to the width of the tile.
        if (caption) content.Children.Add(new Viewbox { Height = 15, StretchDirection = Avalonia.Media.StretchDirection.DownOnly, Margin = new Thickness(-5, 0, -5, 2), Child = new TextBlock { Text = name, FontSize = 10.5 } });
        var button = new Button { Classes = { "tile" }, Content = content, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center };
        AutomationProperties.SetName(button, name);
        return (button, picture);
    }

    private async void RefreshSpecies()
    {
        int run = ++_speciesRun;
        var style = _session.Recipe.Style;
        var tiles = _species.ToList(); // another group may be opened meanwhile
        foreach (var (_, picture, preset) in tiles) picture.Source = _pictures.GetValueOrDefault((preset.Species, style));
        foreach (var (_, picture, preset) in tiles.Where(t => t.Picture.Source is null))
        {
            var recipe = preset.Clone();
            recipe.Style = style;
            var image = await Task.Run(() => Thumbnail(recipe));
            picture.Source = _pictures[(preset.Species, style)] = ToBitmap(image);
            if (run != _speciesRun) return;
        }
    }

    private async void Shuffle()
    {
        int run = ++_variationRun;
        var source = _session.Recipe;
        float wildness = (float)WildnessSlider.Value;
        for (int i = 0; i < _variations.Count; i++)
        {
            var recipe = AnimalParameters.Mutate(source, wildness, (ulong)Random.Shared.NextInt64(), _session.Locked);
            Core.Image image;
            try { image = await Task.Run(() => Thumbnail(recipe)); }
            catch (FormatException) { return; } // the session reports what is wrong with the recipe
            if (run != _variationRun) return;
            _variationRecipes[i] = recipe;
            _variations[i].Picture.Source = ToBitmap(image);
        }
    }

    private static Core.Image Thumbnail(AnimalRecipe recipe) => Rasterizer.Draw(Animal.Preview(recipe).Portrait, 128);

    private static WriteableBitmap ToBitmap(Core.Image image)
    {
        var bitmap = new WriteableBitmap(new PixelSize(image.Width, image.Height), new Vector(96, 96), PixelFormat.Rgba8888, AlphaFormat.Unpremul);
        using var target = bitmap.Lock();
        for (int y = 0; y < image.Height; y++)
            Marshal.Copy(image.Pixels, y * image.Width * 4, target.Address + y * target.RowBytes, image.Width * 4);
        return bitmap;
    }

    // ---------------------------------------------------------------- display

    private void ShowRecipe()
    {
        var r = _session.Recipe;
        _updating = true;
        if (NameBox.Text != r.Name) NameBox.Text = r.Name;
        StyleList.SelectedIndex = (int)r.Style;
        int budget = Math.Clamp(r.TriangleBudget, AnimalParameters.MinimumBudget, AnimalParameters.MaximumBudget);
        BudgetSlider.Value = Math.Log(budget / (double)AnimalParameters.MinimumBudget) / Math.Log(AnimalParameters.MaximumBudget / (double)AnimalParameters.MinimumBudget);
        BudgetBox.Value = budget;
        UndoButton.IsEnabled = _session.CanUndo;
        RedoButton.IsEnabled = _session.CanRedo;
        if (_shownSpecies != r.Species)
        {
            // An opened recipe or an undo may bring an animal from another group; browsing the groups does not change the animal.
            _shownSpecies = r.Species;
            GroupList.SelectedItem = SpeciesGroups.Of(r);
            Shuffle();
        }
        foreach (var (button, _, preset) in _species) button.Classes.Set("selected", preset.Species == r.Species);
        _updating = false;
    }

    private void ShowAnimal()
    {
        if (_session.Animal is not { } animal) return;
        Viewport.Show(animal);
        // Keyed on the animal that arrived, not on the click: an older one may still be in flight, and undo switches species too.
        if (animal.Recipe.Species != _framedSpecies) { _framedSpecies = animal.Recipe.Species; Viewport.Frame(); }
        ShowStats();
    }

    private void ShowStats()
    {
        if (_session.Animal is not { } animal) return;
        // Not every animal has every clip: rabbits hop and never trot, only roosters crow.
        for (int i = 1; i < _clipNames.Length; i++)
            if (ClipList.ContainerFromIndex(i) is { } item) item.IsVisible = animal.Clips.Any(c => c.Name == _clipNames[i]);
        if (Viewport.Playing != "Rest" && animal.Clips.All(c => c.Name != Viewport.Playing)) { ClipList.SelectedIndex = Array.IndexOf(_clipNames, "Walk"); return; }
        var parts = new List<string>();
        if (LodList.SelectedIndex == 3) parts.AddRange(animal.Lods.Select(l => $"{l.Label}: {l.TriangleCount:N0} triangles, {Range(l)}"));
        else
        {
            var lod = animal.Lods[Math.Clamp(LodList.SelectedIndex, 0, animal.Lods.Count - 1)];
            parts.AddRange([$"{lod.Label}: {lod.TriangleCount:N0} triangles", $"{lod.VertexCount:N0} vertices", Range(lod), $"{animal.Anatomy.Bones.Count} bones", lod.Fur is null ? "1 draw call" : "2 draw calls", lod.FurTexture is { } t ? $"{t.Width}² fur texture" : "no texture"]);
        }
        if (animal.Clips.FirstOrDefault(c => c.Name == Viewport.Playing) is { } clip)
            parts.Add($"{clip.Name}: {clip.Duration:0.00} s" + (clip.Speed > 0 ? $" at {clip.Speed.ToString(clip.Speed < 1 ? "0.00" : "0.0")} m/s" : clip.Loops ? "" : ", plays once"));
        AnimalStats.Text = string.Join("  ·  ", parts);

        static string Range(AnimalLod l) => float.IsPositiveInfinity(l.MaxDistance) ? "used beyond that" : $"used up to {l.MaxDistance.ToString(l.MaxDistance < 10 ? "0.0" : "0")} m";
    }

    private void Status(string text)
    {
        StatusText.Text = text;
        StatusText.IsVisible = true;
        DispatcherTimer.RunOnce(() => { if (StatusText.Text == text) StatusText.IsVisible = false; }, TimeSpan.FromSeconds(10));
    }

    // ---------------------------------------------------------------- files

    private async Task Guard(Func<Task> action)
    {
        try { await action(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or FormatException or InvalidDataException or System.Text.Json.JsonException)
        {
            Status(e.Message);
        }
    }

    private async Task Open()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Open recipe", FileTypeFilter = [RecipeType] });
        if (files.Count == 0) return;
        await using var stream = await files[0].OpenReadAsync();
        using var reader = new StreamReader(stream);
        var recipe = AnimalRecipe.FromJson(await reader.ReadToEndAsync());
        _ = new Coat(new Anatomy(AnimalParameters.Sanitize(recipe))); // refuses broken colours and numbers before they replace anything
        _framedSpecies = null;
        _session.Replace(recipe);
        RefreshSpecies();
        Shuffle();
    }

    private async Task Save()
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save recipe", SuggestedFileName = _session.Recipe.Name + ".wildlife.json", FileTypeChoices = [RecipeType],
        });
        if (file is null) return;
        await using var stream = await file.OpenWriteAsync();
        stream.SetLength(0);
        await using var writer = new StreamWriter(stream);
        await writer.WriteAsync(_session.Recipe.ToJson());
        Status($"Saved {file.Name}");
    }

    private async Task Export()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose a folder for the GLB files" });
        if (folders.Count == 0 || folders[0].TryGetLocalPath() is not { } folder) return;
        var recipe = _session.Recipe;
        bool together = TogetherBox.IsChecked == true;
        // Regenerated on purpose: the preview may still be catching up with the last edit.
        var written = await Task.Run(() => AnimalExporter.Export(Animal.Generate(recipe), folder, recipe.Name, together));
        Status($"Exported {written.Count} files to {folder}");
    }

    protected override async void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || e.KeyModifiers != KeyModifiers.Control) return;
        e.Handled = true;
        switch (e.Key)
        {
            case Key.Z: _session.Undo(); break;
            case Key.Y: _session.Redo(); break;
            case Key.R: Shuffle(); break;
            case Key.O: await Guard(Open); break;
            case Key.S: await Guard(Save); break;
            case Key.E: await Guard(Export); break;
            default: e.Handled = false; break;
        }
    }
}
