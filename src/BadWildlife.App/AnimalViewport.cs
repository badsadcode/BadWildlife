using System.Diagnostics;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Rendering;
using Avalonia.Threading;
using BadWildlife.Core;
using BadWildlife.Rendering;

namespace BadWildlife.App;

/// <summary>Camera, input and playback. The actual GL calls live in <see cref="AnimalRenderer"/>.</summary>
public sealed class AnimalViewport : OpenGlControlBase, ICustomHitTest
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly Queue<double> _gpuTimes = new();
    private AnimalRenderer? _renderer;
    private Animal? _animal;
    private bool _upload;
    private float _yaw = 0.95f, _pitch = 0.18f, _distance = 5;
    private Vector3 _target = new(0, 0.6f, 0);
    private Point _lastPointer;
    private ViewMode _mode;
    private int _lod;
    /// <summary>Seconds before a clip that plays once starts over.</summary>
    private const double Encore = 2;
    private string _clip = "Walk";
    private float _speed = 1;
    private double _time, _travel;
    private float _raised;
    private TimeSpan _lastFrame, _lastReport;

    public ViewMode Mode { get => _mode; set { _mode = value; RequestNextFrameRendering(); } }
    /// <summary>-1 shows every level side by side.</summary>
    public int Lod { get => _lod; set { bool reframe = (_lod < 0) != (value < 0); _lod = value; if (reframe) Frame(); RequestNextFrameRendering(); } }
    /// <summary>Name of the clip to play; anything unknown shows the rest pose.</summary>
    public string Playing
    {
        get => _clip;
        set
        {
            (_clip, _time) = (value, 0);
            if (_animal is not null && Folds(_animal)) Frame(); // coiled or folded up it is a third as big as on its way
            RequestNextFrameRendering();
        }
    }
    /// <summary>Playback speed; 0 freezes the current frame.</summary>
    public float Speed { get => _speed; set { _speed = value; RequestNextFrameRendering(); } }

    /// <summary>Median GPU time of recent frames in milliseconds, if this GPU can measure it.</summary>
    public event Action<double?>? FrameRendered;
    public event Action<string>? Failed;

    public AnimalViewport() => Focusable = true;

    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);

    public void Show(Animal animal)
    {
        bool first = _animal is null;
        _animal = animal;
        _upload = true;
        if (first || (_raised != 0) != (_clip == "Roost" && animal.Anatomy.Bat || _clip == "Dangle" && animal.Individual.Dangles && animal.Anatomy.Spider || Afloat(animal, _clip))) Frame();
        RequestNextFrameRendering();
    }

    private static bool Folds(Animal animal) => animal.Anatomy.Snake || animal.Anatomy.Bat || animal.Anatomy.Spider || animal.Anatomy.Swimmer;

    /// <summary>The origin of a fish is in its middle, except when it lies on the ground.</summary>
    private static bool Afloat(Animal animal, string? clip) => animal.Anatomy.Fish && !(clip is "Flop" or "Crawl" && animal.Clips.Any(c => c.Name == clip));

    public void Frame()
    {
        if (_animal is null) return;
        var clip = Folds(_animal) ? _animal.Clips.FirstOrDefault(c => c.Name == _clip) : null;
        var (min, max) = (clip is null ? _animal.Lods[0] : _animal.Lods[0].Skinned(Motion.Palette(_animal, clip, 0))).Bounds();
        // A roosting bat or a spider on its thread hangs below its origin; here it needs room above the floor.
        // So does a fish, and a leaping one starts below the surface, far below the middle of its clip.
        if (clip?.Name == "Leap") foreach (int part in new[] { 1, 2, 3 })
        {
            var (low, high) = _animal.Lods[0].Skinned(Motion.Palette(_animal, clip, clip.Duration * part / 4)).Bounds();
            (min, max) = (Vector3.Min(min, low), Vector3.Max(max, high));
        }
        _raised = clip?.Name is "Roost" or "Dangle" || Afloat(_animal, clip?.Name) ? (max.Y - min.Y) * 0.25f - min.Y : 0;
        (min.Y, max.Y) = (min.Y + _raised, max.Y + _raised);
        float size = Vector3.Distance(min, max) + (_lod < 0 ? AnimalRenderer.Spacing(_animal) * (_animal.Lods.Count - 1) : 0);
        _target = new Vector3(0, (min.Y + max.Y) * 0.48f, (min.Z + max.Z) / 2);
        _distance = size * 1.75f;
        (_yaw, _pitch) = (_lod < 0 ? 0.5f : 0.95f, _animal.Anatomy.Snake || _animal.Anatomy.Spider && clip?.Name != "Dangle" ? 0.45f : 0.18f);
        RequestNextFrameRendering();
    }

    protected override void OnOpenGlInit(GlInterface gl)
    {
        try { _renderer = new AnimalRenderer(gl.GetProcAddress, GlVersion.Type == GlProfileType.OpenGLES); }
        catch (Exception e) { Report(e); }
        _upload = _animal is not null;
    }

    protected override void OnOpenGlDeinit(GlInterface gl)
    {
        _renderer?.Dispose();
        _renderer = null;
    }

    protected override void OnOpenGlRender(GlInterface gl, int framebuffer)
    {
        if (_renderer is null || _animal is null) return;
        double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        int width = Math.Max(1, (int)(Bounds.Width * scaling)), height = Math.Max(1, (int)(Bounds.Height * scaling));
        var clip = _animal.Clips.FirstOrDefault(c => c.Name == _clip);
        var now = _clock.Elapsed;
        double step = Math.Min((now - _lastFrame).TotalSeconds, 0.1) * _speed;
        _lastFrame = now;
        if (clip is not null) { _time += step; _travel += step * clip.Speed; }
        if (clip is { Loops: false } && _time > clip.Duration + Encore) _time = 0;
        try
        {
            if (_upload) { _renderer.Upload(_animal); _upload = false; }
            var back = new Vector3(MathF.Sin(_yaw) * MathF.Cos(_pitch), MathF.Sin(_pitch), MathF.Cos(_yaw) * MathF.Cos(_pitch));
            var eye = _target + back * _distance;
            eye.Y = MathF.Max(eye.Y, _distance * 0.01f);
            _renderer.Render(new Scene(framebuffer, width, height, eye, _target, _distance, _mode, _lod, (float)(_travel % 1000)), Raised(Motion.Palette(_animal, clip, _time)));
            while (_renderer.Timer.Take() is { } ms) _gpuTimes.Enqueue(ms);
            while (_gpuTimes.Count > 60) _gpuTimes.Dequeue();
            if (now - _lastReport > TimeSpan.FromMilliseconds(250))
            {
                _lastReport = now;
                double? gpu = _gpuTimes.Count == 0 ? null : _gpuTimes.Order().ElementAt(_gpuTimes.Count / 2);
                Dispatcher.UIThread.Post(() => FrameRendered?.Invoke(gpu));
            }
        }
        catch (Exception e) { Report(e); _renderer = null; return; }
        if (clip is not null && _speed > 0) RequestNextFrameRendering();
    }

    private System.Numerics.Matrix4x4[] Raised(System.Numerics.Matrix4x4[] palette)
    {
        if (_raised == 0) return palette;
        var up = System.Numerics.Matrix4x4.CreateTranslation(0, _raised, 0);
        return [.. palette.Select(m => m * up)];
    }

    private void Report(Exception e) => Dispatcher.UIThread.Post(() => Failed?.Invoke(e.Message));

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        Focus();
        _lastPointer = e.GetPosition(this);
        e.Pointer.Capture(this);
        if (e.ClickCount == 2) Frame();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var p = e.GetCurrentPoint(this);
        var delta = p.Position - _lastPointer;
        _lastPointer = p.Position;
        if (p.Properties.IsLeftButtonPressed)
        {
            _yaw -= (float)delta.X * 0.008f;
            _pitch = Math.Clamp(_pitch + (float)delta.Y * 0.008f, -0.2f, 1.5f);
        }
        else if (p.Properties.IsRightButtonPressed || p.Properties.IsMiddleButtonPressed)
        {
            float scale = _distance * 0.62f / MathF.Max((float)Bounds.Height, 1);
            var right = new Vector3(MathF.Cos(_yaw), 0, -MathF.Sin(_yaw));
            _target += right * (float)-delta.X * scale + Vector3.UnitY * (float)delta.Y * scale;
        }
        else return;
        RequestNextFrameRendering();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) => e.Pointer.Capture(null);

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        _distance = Math.Clamp(_distance * MathF.Pow(0.88f, (float)e.Delta.Y), 0.05f, 200);
        e.Handled = true;
        RequestNextFrameRendering();
    }
}
