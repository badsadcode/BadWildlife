using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Fur colour at any point of the resting animal. Colours end up in the vertices, so there is no texture.</summary>
public sealed class Coat
{
    private readonly Anatomy _a;
    private readonly AnimalRecipe _r;
    private readonly Vector3 _coat, _back, _belly, _leg, _muzzle, _tailTip;
    private readonly Vector3 _throat, _flank;
    private readonly float _tint;

    public Vector3 InnerEar { get; }
    public Vector3 Nose { get; }
    public Vector3 Eye { get; }
    public Vector3 Horn { get; }
    public Vector3 Spike { get; }
    public Vector3 Wings { get; }
    public Vector3 WingsTip { get; }
    public Vector3 Foot { get; }
    public Vector3 Speckle => _stripe;
    public Vector3 Beak { get; }
    public Vector3 Comb { get; }
    /// <summary>The beak towards its tip: 0 at the root, 1 at the point.</summary>
    public Vector3 BeakTip(float t) => Vector3.Lerp(Beak, _r.BeakTip > 0.01f ? Geo.Color(_r.BeakTipColor) : Beak * 0.8f, t);
    public Vector3 Head => _headColor * _tint;
    public Vector3 Face => _muzzle * _tint;
    public Vector3 Leg => _leg;
    public Vector3 Sole => _leg * _tint;
    public Vector3 Wing { get; }
    public Vector3 WingTip { get; }
    public Vector3 WingBar { get; }
    public Vector3 TailFeather { get; }
    public Vector3 TailTip => _tailTip * _tint;
    public Vector3 Hair { get; }
    private readonly Vector3 _mane, _maneMiddle;
    /// <summary>A lion's mane: gold around the face, then reddish, and dark below the jaw, on the breast and at its far edge.</summary>
    public Vector3 Mane(Vector3 p)
    {
        var q = (p - _a.Skull) / _r.HeadSize;
        float below = MathF.Max(0, -Vector3.Dot(q, _a.HeadUp) - 0.5f), far = (q - _a.HeadForward * 0.3f).Length();
        float t = (far - 0.95f) / 2.6f + below * 0.16f + (_r.ManeDark - 0.5f) * 0.8f + Noise(p * 9) * 0.22f * _r.ManeWild;
        return Vector3.Lerp(Vector3.Lerp(_mane, _maneMiddle, Smooth(0, 0.5f, t)), Hair, Smooth(0.45f, 1, t)) * _tint;
    }
    private readonly Vector3 _blaze, _patch, _wool, _stripe, _edge;
    private readonly Vector3 _headColor, _neckColor, _breast;
    private readonly float _spread;
    private readonly float _neckLength;

    /// <param name="spread">Stretches stripes and nets, for levels of detail too coarse to show the real ones.</param>
    public Coat(Anatomy anatomy, float spread = 1)
    {
        _spread = spread;
        (_a, _r) = (anatomy, anatomy.Recipe);
        (_coat, _back, _belly) = (Geo.Color(_r.CoatColor), Geo.Color(_r.BackColor), Geo.Color(_r.BellyColor));
        (_leg, _muzzle, _tailTip) = (Geo.Color(_r.LegColor), Geo.Color(_r.MuzzleColor), Geo.Color(_r.TailTipColor));
        (InnerEar, Nose, Eye, Horn, Foot) = (Geo.Color(_r.InnerEarColor), Geo.Color(_r.NoseColor), Geo.Color(_r.EyeColor), Geo.Color(_r.HornColor), Geo.Color(_r.FootColor));
        (Hair, _blaze, _patch, _wool) = (Geo.Color(_r.HairColor), Geo.Color(_r.BlazeColor), Geo.Color(_r.PatchColor), Geo.Color(_r.WoolColor));
        (_stripe, _edge, _flank) = (Geo.Color(_r.StripeColor), Geo.Color(_r.EdgeColor), Geo.Color(_r.FlankColor));
        (Spike, Wings, WingsTip) = (Geo.Color(_r.SpikeColor), Geo.Color(_r.WingsColor), Geo.Color(_r.WingsTipColor));
        (_mane, _maneMiddle) = (Geo.Color(_r.ManeColor), Geo.Color(_r.ManeMiddleColor));
        _neckLength = Vector3.Distance(_a[_a["Head"]], _a[_a["Neck"]]);
        var along = _a.Spider || _a.Swimmer ? Vector3.UnitZ : Vector3.Normalize(_a[_a["Head"]] - _a[_a["Neck"]]);
        _throat = new Vector3(0, -along.Z, along.Y);
        (Beak, Comb, _headColor, _neckColor, _breast) = (Geo.Color(_r.BeakColor), Geo.Color(_r.CombColor), Geo.Color(_r.HeadColor), Geo.Color(_r.NeckColor), Geo.Color(_r.BreastColor));
        _tint = 1 + new Rng(Rng.Key(_r.Seed, 77)).Signed() * 0.22f * _r.Individuality;
        (Wing, WingTip, WingBar, TailFeather) = (Geo.Color(_r.WingColor) * _tint, Geo.Color(_r.WingTipColor) * _tint, Geo.Color(_r.WingBarColor), Geo.Color(_r.TailColor) * _tint);
    }

    /// <summary>Patches are the only marking that differs between left and right.</summary>
    public bool Lopsided => _r.Patches > 0.01f && !Striped && !Netted && !Spotted && !Scaled || _a.Snake && _r.Zigzag > 0.01f;
    /// <summary>Whether the marking is too fine for the farthest level of detail.</summary>
    public bool Fine => Lined || Striped || Netted || Spotted || Scaled;
    /// <summary>A few big spots look like dirt, so the farthest level has none.</summary>
    private bool Spotted => _spread == 1 && _r.Spots > 0.01f && !Striped && !Netted;
    private bool Striped => _r.Stripes > 0.01f;
    private bool Scaled => _a.Snake && (_r.Diamonds > 0.01f || _r.Zigzag > 0.01f || _r.Lines > 0.01f || _r.HoodMark > 0.01f && _r.Hood > 0.02f);
    /// <summary>Whether markings have a border in a third colour, see <see cref="Edge"/>.</summary>
    public bool Edged => _a.Snake && _r.MarkEdge > 0.01f && _r.Zigzag <= 0.01f && (_r.Diamonds > 0.01f || _r.Lines > 0.01f || Striped) || _a.Fish && _r.MarkEdge > 0.01f && Striped && _r.BellySharp <= 0.01f;
    /// <summary>A turtle's lines along head and neck.</summary>
    private bool Lined => _a.Turtle && _r.Lines > 0.01f;
    private bool Netted => _r.Net > 0.01f;
    private bool Finned => _a.Swimmer && (_r.Lines > 0.01f || _r.EyePatch > 0.01f || _r.BellySharp > 0.01f);
    private bool Barred => _a.Frog && (_r.LegBars > 0.01f || _r.EyeMask > 0.01f);
    private bool Blotched => _a.Spider && (_r.Leaf > 0.01f || _r.BackLine > 0.01f || _r.Hourglass > 0.01f);
    /// <summary>Whether the coat has a marking with a sharp outline, see <see cref="Mark"/>.</summary>
    public bool Marked => Lined || Scaled || Striped || Netted || Spotted || Barred || Blotched || Finned || _r.Patches > 0.01f || _r.Belt > 0.01f;

    /// <summary>Above 0 inside a stripe, patch or line of the net, below 0 outside, and 0 on its outline.</summary>
    public float Mark(Vector3 p, ReadOnlySpan<float> parts, bool right = false)
    {
        float head = parts[(int)Part.Head] + parts[(int)Part.Muzzle];
        if (_a.Swimmer) return SwimMark(p, parts, right).Mark;
        if (Lined) return LineMark(p, parts, head);
        if (!Barred && !Blotched) return Common(p, parts, head, right);
        float own = Blotched ? SpiderMark(p) - 2 * (1 - parts[(int)Part.Torso]) : FrogMark(p, parts, head);
        return Striped || Netted || Spotted || _r.Patches > 0.01f ? MathF.Max(own, Common(p, parts, head, right)) : own;
    }

    private float LineMark(Vector3 p, ReadOnlySpan<float> parts, float head)
    {
        float neck = parts[(int)Part.Neck], along = Math.Clamp((p.Z - _a[_a["Neck"]].Z) / MathF.Max(0.01f, _a[_a["Head"]].Z - _a[_a["Neck"]].Z), 0, 1);
        var q = Vector3.Lerp(p - _a.NeckAt(along), p - _a.Skull, Smooth(0.35f, 0.65f, head / MathF.Max(0.01f, head + neck)));
        var up = Vector3.Normalize(Vector3.Lerp(-_throat, _a.HeadUp, head));
        float around = MathF.Atan2(p.X, Vector3.Dot(q, up)) / MathF.PI; // 0 on top, 1 below
        return MathF.Cos(MathF.Tau * (around * (_spread > 1 ? 2 : 3.5f) + 0.10f * Noise(p * 5))) - 1.25f + 1.6f * _r.Lines - 3 * Smooth(0.6f, 0.2f, head + neck);
    }

    /// <summary>Bars that line up across thigh and shin when the leg is folded, and a wedge behind the eye.</summary>
    private float FrogMark(Vector3 p, ReadOnlySpan<float> parts, float head)
    {
        float mark = -1;
        if (_r.LegBars > 0.01f)
        {
            var knee = _a[_a["HindLowerL"]];
            float run = Vector3.Distance(p, knee) / 0.27f, legs = parts[(int)Part.Leg] + 0.6f * parts[(int)Part.Foot];
            mark = p.Z > _a.ShoulderZ - 0.15f ? -1 : MathF.Sin(MathF.Tau * (run + 0.15f * Noise(p * 4))) - 1.1f + 1.5f * _r.LegBars - 2.5f * (1 - legs);
        }
        if (_r.EyeMask > 0.01f)
        {
            float hs = _r.HeadSize, ahead = Vector3.Dot(p - _a.Skull, _a.HeadForward) / hs, up = Vector3.Dot(p - _a.Skull, _a.HeadUp) / hs, x = p.X / (hs * _r.HeadFlat);
            // From the nostril through the eye, widening down to the shoulder.
            float middle = 0.12f + 0.30f * ahead, half = ahead > 0.5f ? 0.07f : 0.10f + 0.30f * MathF.Min(1, 0.5f - ahead) * _r.EyeMask;
            float wedge = MathF.Min(half - MathF.Abs(up - middle), MathF.Min(ahead + 1.35f, 0.8f + _r.MuzzleLength / hs * 0.7f - ahead));
            mark = MathF.Max(mark, MathF.Min(wedge, x - 0.35f));
        }
        return mark;
    }

    /// <summary>Bars, a band along the side, a sharp edge of the belly and an orca's eye patch; spots, nets and patches as others have them.</summary>
    private (float Mark, bool Pale) SwimMark(Vector3 p, ReadOnlySpan<float> parts, bool right)
    {
        float u = Anatomy.SwimU(p.Z), radius = _a.SwimRadius(u), height = (p.Y - _a.SwimPoint(u).Y) / radius, mark = -1, pale = -1;
        if (Striped) mark = MathF.Cos(MathF.Tau * (2 * (u - _a.HeadU * 0.92f) / (_r.StripeSize * _spread) + 0.45f * _r.StripeWild * Noise(p * 4))) - 1 + 2 * _r.Stripes + Noise(p * new Vector3(5, 5, 11)) * 1.2f * _r.StripeWild - 3 * Smooth(1, 1.04f, u) - 3 * Smooth(_a.HeadU * 0.62f, _a.HeadU * 0.42f, u);
        if (Striped && _r.HindFin > 0.02f) mark -= 3 * Smooth(0.05f, -0.55f, height); // a sea reptile's end on its flanks
        else if (!Striped && (Netted || Spotted || _r.Patches > 0.01f))
        {
            mark = Common(p, parts, 0, right);
            if (Spotted) mark -= 1.5f * _r.SpotsHigh * Smooth(0.1f, -0.35f, height);
        }
        if (_r.Lines > 0.01f) mark = MathF.Max(mark, MathF.Min(0.05f + 0.30f * _r.Lines - MathF.Abs(height - 0.02f), 4 * (u - 0.02f)));
        // The line runs unevenly, and climbs a little behind the middle.
        if (_r.BellySharp > 0.01f) pale = 2 * _r.BellyHeight - 1 - height + 0.16f * Noise(p * 6 + new Vector3(0, 0, 2.5f)) + 0.30f * _r.EyePatch * MathF.Exp(-60 * (u - 0.66f) * (u - 0.66f)) - 0.35f * _r.EyePatch * Smooth(0.25f, 0.45f, u) * Smooth(0.60f, 0.45f, u);
        // Up to the lips, and down to that line behind the corner of the mouth.
        if (_r.BellySharp > 0.01f && _a.Jawed) pale = MathF.Max(pale, (_a.Gape.Lip + 0.012f - p.Y) / radius - 3.5f * MathF.Max(0, u - Anatomy.SwimU(_a.Gape.Hinge) - 0.02f));
        if (_r.EyePatch > 0.01f)
        {
            var eye = _a.SwimEye.From;
            var q = new Vector2((p.Z - eye.Z + 0.13f) * 0.50f, p.Y - eye.Y - 0.075f - (p.Z - eye.Z) * -0.12f);
            pale = MathF.Max(pale, MathF.Min(0.055f * _r.EyePatch + 0.012f - q.Length(), p.X - 0.03f) * 8);
        }
        return (MathF.Max(mark, pale), pale > mark);
    }

    private Vector3 SwimSkin(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool? inside, bool border, bool right)
    {
        float u = Anatomy.SwimU(p.Z), radius = _a.SwimRadius(u), height = (p.Y - _a.SwimPoint(u).Y) / radius;
        if (_r.HindFin > 0.02f && p.Z > 0.97f) height = (p.Y - _a.Gape.Lip) / MathF.Max(0.01f, _r.MuzzleThickness); // the beak
        float up = _a.Ray ? n.Y : (height * 0.6f + n.Y * 0.4f);
        var c = Vector3.Lerp(_coat, _back, Smooth(1.0f - 1.5f * _r.BackStripe, 1.35f - 1.5f * _r.BackStripe, up));
        if (_r.FaceMask > 0) c = Vector3.Lerp(c, _muzzle, Smooth(_r.FaceMask * 1.25f * _a.HeadU + 0.02f, _r.FaceMask * 1.25f * _a.HeadU - 0.02f, u));
        if (_r.SeaBeak > 0.01f) c = Vector3.Lerp(c, Horn, Smooth(0.44f, 0.36f, u / _a.HeadU + 0.22f * MathF.Max(0, height + 0.1f)) * MathF.Min(1, _r.SeaBeak * 2));
        if (_r.Saddle > 0.01f)
        {
            float behind = _r.DorsalPlace + _r.DorsalBase / 2;
            c = Vector3.Lerp(c, _blaze, _r.Saddle * Smooth(0.09f, 0.04f, MathF.Abs(u - behind - 0.02f)) * Smooth(0.15f, 0.40f, height) * Smooth(1.05f, 0.9f, height));
        }
        float line = 2 * _r.BellyHeight - 1;
        if (_r.BellyHeight > 0 && _r.BellySharp <= 0.01f) c = Vector3.Lerp(c, _belly, Smooth(line + 0.30f, line - 0.25f, up));
        if (_r.TailTip > 0) c = Vector3.Lerp(c, _tailTip, Smooth(1.06f - _r.TailTip * 0.4f, 1.12f - _r.TailTip * 0.4f, u));
        if (Marked)
        {
            var (mark, pale) = SwimMark(p, parts, right);
            if (inside ?? mark > 0) c = pale ? _belly : _r.Patches > 0.01f && !Striped && !Spotted && !Netted ? _patch : _stripe;
            else if (border) c = _edge;
        }
        return c * _tint;
    }

    /// <summary>A leaf with a jagged edge, a line along the back, and an hourglass on the belly.</summary>
    private float SpiderMark(Vector3 p)
    {
        var q = p - _a.AbdomenRoot;
        float t = Vector3.Dot(q, _a.AbdomenAxis) / _r.AbdomenLength, up = Vector3.Dot(q, _a.AbdomenUp) / (_r.AbdomenHeight * 0.5f), out_ = p.X / (_r.AbdomenWidth * 0.5f), mark = -1;
        if (_r.Hourglass > 0.01f && up < 0)
        {
            float along = MathF.Abs(t - 0.52f) / (0.24f * _r.Hourglass);
            mark = MathF.Max(mark, MathF.Min(0.07f + 0.36f * _r.Hourglass * MathF.Min(along, 1) - out_, (1 - along) * 0.5f));
        }
        if (up > 0 && _r.BackLine > 0.01f) mark = MathF.Max(mark, MathF.Min(0.06f + 0.24f * _r.BackLine * (0.7f + 0.3f * MathF.Sin(t * 21)) - out_, MathF.Min(t - 0.12f, 1.02f - t)));
        if (up > -0.2f && _r.Leaf > 0.01f)
        {
            float teeth = MathF.Abs(t * 5 - MathF.Floor(t * 5) - 0.5f) * 2;
            mark = MathF.Max(mark, MathF.Min(_r.Leaf * (0.95f - 0.62f * t - 0.24f * teeth) * Smooth(0.02f, 0.22f, t) - out_, 0.97f - t));
        }
        return mark;
    }

    /// <summary>Front body, abdomen, and whatever is drawn on them.</summary>
    private Vector3 Chitin(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool mark)
    {
        float abdomen = parts[(int)Part.Torso];
        var shell = Vector3.Lerp(_coat, _leg * 0.8f, Smooth(-0.2f, -0.6f, n.Y));
        if (_r.ShellBand > 0.01f) shell = Vector3.Lerp(shell, _blaze, Smooth(0.10f + 0.14f * _r.ShellBand, 0.04f + 0.12f * _r.ShellBand, p.X) * Smooth(0.2f, 0.5f, n.Y));
        float line = 0.04f + 0.75f * _r.BellyHeight, height = Vector3.Dot(n, _a.AbdomenUp) * 0.5f + 0.5f;
        var c = _r.BellyHeight > 0 ? Vector3.Lerp(_back, _belly, Smooth(line + 0.10f, line - 0.08f, height)) : _back;
        c = Vector3.Lerp(shell, c, abdomen);
        if (mark) c = _r.Patches > 0.01f && !Striped && !Spotted && !Blotched ? _patch : _stripe;
        return c * _tint;
    }

    /// <summary>A spider's leg: coloured knees, and rings at its joints.</summary>
    /// <param name="knee">On the short part just after the knee.</param>
    public Vector3 SpiderLeg(bool knee, bool ring, float along)
    {
        var c = Vector3.Lerp(_leg, _leg * 0.75f, along);
        if (ring) c = Vector3.Lerp(c, _stripe, _r.LegRings);
        if (knee) c = Vector3.Lerp(c, Foot, _r.Knees);
        return c * _tint;
    }

    public Vector3 Blaze => _blaze;

    private float Common(Vector3 p, ReadOnlySpan<float> parts, float head, bool right)
    {
        if (Scaled) return SnakeMark(p, right) - 2.5f * head;
        if (Striped)
        {
            // Stripes cross the direction this runs in: forwards over the body, on up the neck and face, and down the legs.
            float torso = parts[(int)Part.Torso] + parts[(int)Part.Udder] + parts[(int)Part.Wool], legs = parts[(int)Part.Leg] + parts[(int)Part.Foot];
            var neck = new Vector3(0, _throat.Z, -_throat.Y);
            float up = _a.ShoulderZ + Vector3.Dot(p - _a[_a["Neck"]], neck);
            float ahead = _a.ShoulderZ + _neckLength + Vector3.Dot(p - _a[_a["Head"]], _a.HeadForward) * 0.8f;
            bool front = p.Z > 0;
            float down = front ? _a.ShoulderZ + 0.55f - p.Y : _a.HipZ - 0.90f + p.Y;
            float run = p.Z * torso + up * parts[(int)Part.Neck] + ahead * head + down * legs;
            float wobble = Noise(p * 3.1f + new Vector3(0.7f, 0.2f, 0.4f)), breaks = Noise(p * new Vector3(6, 6, 9));
            return MathF.Sin(MathF.Tau * (run / (_r.StripeSize * _spread) + wobble * (0.25f + 0.35f * _r.StripeWild))) - 1 + 2 * _r.Stripes + breaks * 1.6f * _r.StripeWild - (_a.Reptile || _a.Spider ? 2.5f * head + 1.6f * legs : 0);
        }
        if (Netted)
        {
            // Lines run where two of the scattered points are equally near.
            var q = p / (_r.PatchSize * _spread) + new Vector3(0.37f, 0.21f, 0.11f);
            var cell = new Vector3(MathF.Floor(q.X), MathF.Floor(q.Y), MathF.Floor(q.Z));
            float first = 9, second = 9;
            Vector3 near = default, next = default;
            for (int i = 0; i < 27; i++)
            {
                var c = cell + new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1);
                var rng = new Rng(Rng.Key(Rng.Key(Rng.Key(_r.Seed, (int)c.X), (int)c.Y), (int)c.Z));
                var point = c + new Vector3(0.15f) + 0.7f * new Vector3(rng.Value(), rng.Value(), rng.Value());
                float d = Vector3.Distance(q, point);
                if (d < first) (first, second, near, next) = (d, first, point, near); else if (d < second) (second, next) = (d, point);
            }
            return _r.Net * 0.5f - (second * second - first * first) / Vector3.Distance(near, next) - head; // twice the distance to the middle
        }
        if (Spotted)
        {
            var q = p / (_r.SpotSize * _spread) + new Vector3(0.43f, 0.29f, 0.17f);
            var cell = new Vector3(MathF.Floor(q.X), MathF.Floor(q.Y), MathF.Floor(q.Z));
            float near = 9;
            for (int i = 0; i < 27; i++)
            {
                var c = cell + new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1);
                var rng = new Rng(Rng.Key(Rng.Key(Rng.Key(_r.Seed, (int)c.X), (int)c.Y), (int)c.Z));
                near = MathF.Min(near, Vector3.Distance(q, c + new Vector3(0.2f) + 0.6f * new Vector3(rng.Value(), rng.Value(), rng.Value())));
            }
            float only = 0;
            if (_r.SpotsHigh > 0.5f && !_a.Swimmer)
            {
                float along = Math.Clamp((p.Z - _a.HipZ) / _r.BodyLength, 0, 1), depth = Mix(_r.WaistDepth, _r.ChestDepth, along);
                float height = (p.Y - Mix(_r.HipHeight, 1, along) + depth) / depth;
                only = Smooth(0.95f, 0.6f, parts[(int)Part.Torso] + 0.6f * parts[(int)Part.Leg]) + Smooth(0.46f, 0.32f, height);
            }
            return _r.Spots * 0.7f - near - 2 * head - only;
        }
        float belt = -1;
        if (_r.Belt > 0.01f)
        {
            float torso = parts[(int)Part.Torso] + parts[(int)Part.Udder];
            belt = _r.Belt * 0.5f - MathF.Abs((p.Z - _a.HipZ) / _r.BodyLength - 0.5f) + 0.03f * Noise(p * 6) - 2 * (1 - torso);
            if (_r.Patches <= 0.01f) return belt;
        }
        var at = (right ? p with { X = -p.X } : p) / _r.PatchSize + new Vector3(3.7f, 1.3f, 0.6f); // not on the noise's own grid
        return MathF.Max(belt, Noise(at) + 0.30f * Noise(at * 2.3f) - 2 * head - 0.62f + 1.24f * _r.Patches); // never on the head, which has its own markings
    }

    /// <summary>How far outside a marking its border still reaches, in the units of <see cref="Mark"/>.</summary>
    public float Edge => _r.MarkEdge * (Scaled ? 0.16f : 1.1f);

    /// <summary>Diamonds, a zigzag or lines along the back, and the spectacles on a hood.</summary>
    private float SnakeMark(Vector3 p, bool right)
    {
        float along = _a.Along(p.Z), period = _r.StripeSize * _spread;
        var middle = _a.SnakePoint(along);
        // Around the body: 0 on the back, 1 on the belly.
        float around = MathF.Atan2(MathF.Abs(p.X) / _a.SnakeFlat(along), p.Y - middle.Y) / MathF.PI;
        float run = p.Z / period + 0.13f * Noise(p * 2.3f) * _r.StripeWild;
        float wave = 1 - 2 * MathF.Abs(run - MathF.Floor(run) - 0.5f) * 2, mark = -1; // -1 to 1, in straight lines
        if (_r.Diamonds > 0.01f) mark = MathF.Max(mark, _r.Diamonds * (0.29f + 0.29f * wave) - around + 0.02f);
        if (_r.Zigzag > 0.01f) mark = MathF.Max(mark, 0.05f + 0.10f * _r.Zigzag - MathF.Abs((right ? -around : around) - wave * 0.13f));
        if (_r.Lines > 0.01f) mark = MathF.Max(mark, 0.03f + 0.10f * _r.Lines - MathF.Min(around, MathF.Abs(around - 0.36f)));
        if (_a.HoodWidth(p.Z) > _r.NeckThickness * 1.2f) mark = MathF.Min(mark, -1); // plain, or the marks would be drawn wide
        if (_r.HoodMark > 0.01f && _r.Hood > 0.02f && p.Y > middle.Y)
        {
            // Two rings joined by a bow: the spectacles.
            float size = _r.Hood * 0.30f, z = _a.ShoulderZ + _r.NeckLength * 0.34f;
            var q = new Vector2(MathF.Abs(p.X) - _r.Hood * 0.44f, p.Z - z) / size;
            float ring = 0.26f * _r.HoodMark - MathF.Abs(q.Length() - 0.72f);
            var b = new Vector2(p.X, p.Z - z + size * 0.4f) / (_r.Hood * 0.44f);
            float bow = p.Z < z - size * 0.5f ? 0.15f * _r.HoodMark - MathF.Abs(b.Length() - 0.85f) : -1;
            mark = MathF.Max(mark, MathF.Max(ring, bow));
        }
        return mark;
    }

    /// <summary>Markings only: what the simplifier should preserve.</summary>
    /// <param name="p">A point on the left half.</param>
    /// <param name="right">Asks for the matching point on the right instead.</param>
    /// <param name="inside">Whether to colour it as inside a marking; if left out, the point itself decides.</param>
    public Vector3 Pattern(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool right = false, bool? inside = null, bool border = false)
    {
        if (_a.Swimmer) return SwimSkin(p, n, parts, inside, border, right);
        bool mark = Marked && (inside ?? Mark(p, parts, right) > 0);
        if (_a.Bird) return Plumage(p, n, parts, mark);
        if (_a.Spider) return Chitin(p, n, parts, mark);
        if (_a.Reptile) return Scales(p, n, parts, mark, border);
        float torso = parts[(int)Part.Torso], neck = parts[(int)Part.Neck], legs = parts[(int)Part.Leg] + parts[(int)Part.Foot];
        float head = parts[(int)Part.Head] + parts[(int)Part.Muzzle];
        float along = Math.Clamp((p.Z - _a.HipZ) / _r.BodyLength, 0, 1);
        float top = Mix(_r.HipHeight, 1, along), depth = Mix(_r.WaistDepth, _r.ChestDepth, along);
        float height = (p.Y - (top - depth)) / depth; // 0 at the belly, 1 at the back

        var c = _coat;
        if (_r.BackStripe > 0)
            c = Vector3.Lerp(c, _back, Smooth(1.05f - _r.BackStripe * 0.95f, 1.25f - _r.BackStripe * 0.6f, n.Y + 0.15f) * (torso + neck + head * 0.5f) * 0.9f);
        if (mark && !Striped && !Spotted) c = _patch;
        if (_r.Cross > 0.01f)
        {
            float half = 0.012f + 0.022f * _r.Cross, across = _a.ShoulderZ - 0.03f;
            float spine = Smooth(half * 1.5f, half * 0.7f, p.X) * Smooth(0.2f, 0.6f, n.Y) * (torso + neck);
            float shoulder = Smooth(half * 1.5f, half * 0.7f, MathF.Abs(p.Z - across)) * Smooth(0.35f, 0.5f, height) * (torso + neck);
            c = Vector3.Lerp(c, _back, MathF.Min(1, MathF.Max(spine, shoulder)));
        }
        // Belly, and the inside of the legs.
        float belly = _r.BellyHeight <= 0 ? 0 : 1 - Smooth(_r.BellyHeight - 0.12f, _r.BellyHeight + 0.10f, height);
        c = Vector3.Lerp(c, _belly, belly * Smooth(0.35f, -0.25f, n.Y) * torso);
        if (_r.BellyHeight > 0) c = Vector3.Lerp(c, _belly, Smooth(-0.2f, -0.8f, n.X) * legs * 0.6f);
        if (_r.Bib > 0)
        {
            float front = Vector3.Dot(n, _throat);
            float bib = Smooth(1 - _r.Bib * 1.05f, 1.25f - _r.Bib * 1.05f, front);
            c = Vector3.Lerp(c, _belly, bib * (neck + torso * Smooth(_a.ShoulderZ - 0.02f, _a.ShoulderZ + 0.08f, p.Z)));
        }
        if (_r.RumpPatch > 0)
        {
            float reach = _r.RumpPatch * 0.34f;
            float d = Vector3.Distance(p with { X = p.X * 1.3f }, _a.TailRoot - new Vector3(0, reach * 0.35f, 0));
            c = Vector3.Lerp(c, _belly, 1 - Smooth(reach * 0.75f, reach * 1.05f, d));
        }
        if (_r.Collar > 0.01f)
        {
            var q = (p - _a.Skull) / _r.HeadSize;
            float behind = head * Smooth(0.15f, -0.25f, Vector3.Dot(q, _a.HeadForward));
            float front = torso * Smooth(_a.ShoulderZ - 0.16f, _a.ShoulderZ + 0.02f, p.Z);
            c = Vector3.Lerp(c, Hair / _tint, _r.Collar * Smooth(0.25f, 0.6f, neck + front + behind));
        }
        if (mark && (Striped || Spotted)) c = _stripe;
        if (_r.SockHeight > 0) c = Vector3.Lerp(c, _leg, (1 - Smooth(_r.SockHeight * 0.75f, _r.SockHeight * 1.2f, p.Y)) * legs);
        // The hoof itself is a separate shape; this hides the foot inside it, and stands in for it on far levels.
        if (_r.Foot == FootKind.Hoof) c = Vector3.Lerp(c, Foot / _tint, Smooth(_r.FootSize * 1.25f, _r.FootSize * 0.95f, p.Y));
        if (_r.FaceMask > 0)
        {
            var q = p - _a.Skull;
            float ahead = Vector3.Dot(q, _a.HeadForward) / (_r.HeadSize + _r.MuzzleLength), up = Vector3.Dot(q, _a.HeadUp) / _r.HeadSize;
            float edge = 1.0f - _r.FaceMask * 1.15f;
            c = Vector3.Lerp(c, _muzzle, Smooth(edge - 0.1f, edge + 0.12f, ahead * 0.75f - up * 0.65f) * head);
        }
        if (_r.CatFace > 0.01f)
        {
            var (pad, size) = _a.WhiskerPad;
            float d = Vector3.Distance(p with { X = MathF.Abs(p.X) }, pad - _a.HeadUp * size * 0.35f);
            c = Vector3.Lerp(c, _muzzle, Smooth(size * 1.75f, size * 1.25f, d) * Smooth(0.75f, 0.45f, Vector3.Dot(n, _a.HeadUp)) * _r.CatFace);
        }
        c = Vector3.Lerp(c, _muzzle, parts[(int)Part.Trunk]);
        c = Vector3.Lerp(c, InnerEar, parts[(int)Part.Udder]);
        // The locks lie over it, so it is a little darker, like hair seen from the side of its roots.
        if (parts[(int)Part.Mane] > 0.01f) c = Vector3.Lerp(c, Mane(p) * 0.85f / _tint, Smooth(0.35f, 0.65f, parts[(int)Part.Mane]));
        c = Vector3.Lerp(c, _wool, Smooth(0.35f, 0.65f, parts[(int)Part.Wool]));
        if (_r.Blaze > 0)
        {
            var q = p - _a.Skull;
            float ahead = Vector3.Dot(q, _a.HeadForward) / (_r.HeadSize + _r.MuzzleLength);
            // Widest between the eyes, narrow on the bridge of the nose.
            float width = _r.HeadSize * _r.Blaze * (0.30f + 0.35f * Smooth(0.45f, 0.05f, ahead));
            float extent = Smooth(-0.12f, 0.0f, ahead) * Smooth(0.92f, 0.80f, ahead);
            c = Vector3.Lerp(c, _blaze, Smooth(width * 1.25f, width * 0.75f, MathF.Abs(p.X)) * Smooth(-0.1f, 0.15f, Vector3.Dot(n, _a.HeadUp)) * extent * head);
        }
        if (_r.ManeLength > 0.02f || _r.NeckCrest > 0.02f)
        {
            // Dark skin along the crest: hides gaps between locks, and stands in for the mane where a far level has none.
            float crest = Smooth(0.075f, 0.025f, MathF.Abs(p.X)) * Smooth(0.1f, -0.5f, Vector3.Dot(n, _throat));
            float length = Smooth(_a.ShoulderZ - 0.02f, _a.ShoulderZ + 0.06f, p.Z) * Smooth(_a.Skull.Z + 0.01f, _a.Skull.Z - 0.04f, p.Z);
            c = Vector3.Lerp(c, Hair / _tint, crest * length);
        }
        if (_r.MuzzleBand > 0)
        {
            float back = Vector3.Dot(_a.Nose - p, _a.HeadForward) / _r.MuzzleLength; // 0 at the nose
            c = Vector3.Lerp(c, _muzzle, Smooth(_r.MuzzleBand + 0.08f, _r.MuzzleBand - 0.08f, back) * head);
        }
        if (_r.EyeRing > 0.01f)
        {
            var q = p - _a.Skull - _a.HeadForward * _r.HeadSize * 0.45f - _a.HeadUp * _r.HeadSize * 0.25f;
            float reach = _r.HeadSize * (0.35f + 0.35f * _r.EyeRing);
            c = Vector3.Lerp(c, _muzzle, Smooth(reach * 1.2f, reach * 0.8f, (q with { X = 0 }).Length()) * Smooth(0.35f, 0.6f, n.X) * head);
        }
        return c * _tint;
    }

    public Vector3 Plain => _coat * _tint;
    /// <summary>Soft noise around 0.</summary>
    internal float Cloud(Vector3 p) => Noise(p);
    public Vector3 Belly => _belly * _tint;
    public Vector3 Mouth => Geo.Color(_r.MouthColor);
    public Vector3 Tongue => Geo.Color(_r.TongueColor);
    public Vector3 Frill => Geo.Color(_r.FrillColor);

    private Vector3 Scales(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool mark, bool edge)
    {
        float head = parts[(int)Part.Head] + parts[(int)Part.Muzzle], legs = parts[(int)Part.Leg] + parts[(int)Part.Foot];
        // The belly's colour reaches up the sides as far as asked for.
        float height = n.Y * 0.5f + 0.5f, line = 0.04f + 0.55f * _r.BellyHeight;
        var c = Vector3.Lerp(_coat, _back, Smooth(1.05f - _r.BackStripe * 0.6f, 1.15f - _r.BackStripe * 0.35f, height) * (1 - legs));
        c = Vector3.Lerp(c, _leg, _r.SockHeight * legs);
        if (_r.FaceMask > 0) c = Vector3.Lerp(c, _muzzle, head * Smooth(1.0f - 1.3f * _r.FaceMask, 1.35f - 1.3f * _r.FaceMask, Vector3.Dot(p - _a.Skull, _a.HeadForward) / (_r.HeadSize + _r.MuzzleLength)));
        if (_a.Frog)
        {
            // Bright sides, only seen when the legs move, and hands and feet in the colour of the hooves of others.
            if (_r.Flank > 0.01f) c = Vector3.Lerp(c, _flank, _r.Flank * Smooth(0.35f, 0.7f, n.X) * Smooth(0.75f, 0.55f, height) * (1 - head) * (1 - 0.6f * legs));
            c = Vector3.Lerp(c, Foot, Smooth(0.35f, 0.75f, parts[(int)Part.Foot]));
        }
        if (_a.Dino && _r.Biped && _r.HeadDome > 0.4f) c = Vector3.Lerp(c, Frill, 0.85f * head * Smooth(0.75f, 1.05f, Vector3.Dot(p - _a.Skull, _a.HeadUp) / _r.HeadSize));
        if (_a.Dino && _r.HornBeak > 0.05f)
        {
            float reach = _r.HeadSize * 0.7f + _r.MuzzleLength, from = reach - _r.MuzzleLength * (0.25f + 0.40f * _r.HornBeak);
            c = Vector3.Lerp(c, Horn, head * Smooth(from - 0.004f, from + 0.004f, Vector3.Dot(p - _a.Skull, _a.HeadForward)));
            if (Vector3.Dot(p - _a.Skull, _a.HeadForward) > from) mark = edge = false;
        }
        if (mark) c = Lined || Striped || Spotted || Netted || Scaled || _a.Frog ? _stripe : _patch;
        else if (edge) c = _edge;
        if (_r.BellyHeight > 0) c = Vector3.Lerp(c, _belly, Smooth(line + 0.12f, line - 0.08f, height));
        if (_r.TailTip > 0) c = Vector3.Lerp(c, _tailTip, Smooth(1 - _r.TailTip - 0.06f, 1 - _r.TailTip + 0.06f, (_a.TailRoot.Z - p.Z) / _r.TailLength) * parts[(int)Part.Torso]);
        if (_a.Snake && _r.NeckRing > 0.01f) c = Vector3.Lerp(c, _blaze, Smooth(0.013f + 0.03f * _r.NeckRing, 0.005f + 0.03f * _r.NeckRing, MathF.Abs(_a.Along(p.Z) - 0.022f)) * Smooth(0.1f, 0.3f, height));
        // The front of an open hood is pale.
        if (_a.Snake && _a.HoodWidth(p.Z) > _r.NeckThickness) c = Vector3.Lerp(c, _belly, Smooth(0.1f, -0.4f, n.Y));
        return c * _tint;
    }

    private Vector3 Plumage(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool mark)
    {
        float torso = parts[(int)Part.Torso], neck = parts[(int)Part.Neck], head = parts[(int)Part.Head];
        var (center, ahead, above) = _a.Trunk;
        var c = Vector3.Lerp(_coat, _back, Smooth(0.15f, 0.75f, Vector3.Dot(n, above)) * _r.BackStripe * (torso + neck));
        float height = Vector3.Dot(p - center, above) / _r.ChestDepth + 0.5f, forwards = Vector3.Dot(p - center, ahead) / _r.BodyLength;
        if (_r.BellyHeight > 0) c = Vector3.Lerp(c, _belly, Smooth(_r.BellyHeight + 0.12f, _r.BellyHeight - 0.12f, height) * (1 - neck - head));
        if (_r.BreastPatch > 0) c = Vector3.Lerp(c, _breast, Smooth(0.62f - 0.6f * _r.BreastPatch, 0.74f - 0.6f * _r.BreastPatch, forwards - height * 0.18f));
        if (mark) c = Striped || Spotted ? _stripe : _patch;
        // Along the neck: 0 where it leaves the body, 1 at the head.
        var way = _a[_a["Head"]] - _a[_a["Neck"]];
        float up = Vector3.Dot(p - _a[_a["Neck"]], way) / way.LengthSquared(), upper = MathF.Max(head, MathF.Min(1, neck + torso));
        if (_r.Hackle > 0) c = Vector3.Lerp(c, _neckColor, Smooth(0.50f - 0.85f * _r.Hackle, 0.66f - 0.85f * _r.Hackle, up) * upper);
        float cap = 1 - _r.HeadCap;
        c = Vector3.Lerp(c, _headColor, MathF.Max(Smooth(0.45f, 0.75f, head), _r.HeadCap > 0 ? Smooth(cap - 0.05f, cap + 0.05f, up) : 0));
        if (_r.NeckRing > 0.01f) c = Vector3.Lerp(c, _blaze, Smooth(_r.NeckRing * 0.5f + 0.06f, _r.NeckRing * 0.5f - 0.03f, MathF.Abs(up - cap)) * Smooth(0.35f, 0.65f, neck + head));
        if (_r.BareFace > 0.01f)
        {
            var q = p - _a.Skull - _a.HeadForward * _r.HeadSize * 0.45f + _a.HeadUp * _r.HeadSize * 0.10f;
            q.X *= 0.3f;
            float reach = _r.HeadSize * (0.45f + 0.5f * _r.BareFace);
            float patch = Smooth(reach * 1.25f, reach * 0.8f, q.Length()) * head;
            float all = Smooth(1.55f - _r.BareFace, 1.75f - _r.BareFace, up + 0.4f * head) * Smooth(0.5f, 0.7f, _r.BareFace);
            c = Vector3.Lerp(c, _muzzle / _tint, MathF.Max(patch, all));
        }
        return c * _tint;
    }

    /// <summary>The tail is its own tube; t runs from root to tip.</summary>
    /// <summary>Rings on the tail of a striped animal, plain and dark in turn. A tail with a tuft has none.</summary>
    public int TailBands => Striped && _r.TailFur < 0.02f && _r.TailHair < 0.02f && _r.TailLength > 0.3f ? 11 : 0;

    /// <param name="band">Which ring the point belongs to; if left out, its place decides.</param>
    public Vector3 Tail(float t, float upwards, int band = -1)
    {
        if (_r.TailHair > 0.02f) return Vector3.Lerp(_coat * _tint, Hair * 0.8f, Smooth(-0.02f, 0.08f, t));
        if (_r.Wool > 0.004f) return _wool * _tint;
        var c = Vector3.Lerp(_coat, _back, Math.Clamp(upwards, 0, 1) * MathF.Min(1, _r.BackStripe * 1.3f));
        c = Vector3.Lerp(c, _belly, Math.Clamp(-upwards, 0, 1) * (_r.RumpPatch > 0 ? 0.9f : 0.25f));
        if (Striped && (band >= 0 ? band : (int)(t * 6.6f + 0.5f)) % 2 == 1) c = _stripe;
        if (_r.TailTip > 0 && band < 0) c = Vector3.Lerp(c, _tailTip, Smooth(1 - _r.TailTip - 0.06f, 1 - _r.TailTip + 0.06f, t));
        return c * _tint;
    }

    public Vector3 EarBack(float t) => Vector3.Lerp(_coat, _back, 0.4f + 0.6f * t) * _tint;

    /// <summary>Uneven brightness, so big plain areas do not look like plastic.</summary>
    public float Mottle(Vector3 p) => 1 + _r.Mottle * 0.45f * (Noise(p * 7) + 0.5f * Noise(p * 17));

    private float Noise(Vector3 p)
    {
        var cell = new Vector3(MathF.Floor(p.X), MathF.Floor(p.Y), MathF.Floor(p.Z));
        var f = p - cell;
        f = f * f * (new Vector3(3) - 2 * f);
        float sum = 0;
        for (int i = 0; i < 8; i++)
        {
            int x = i & 1, y = i >> 1 & 1, z = i >> 2;
            ulong key = Rng.Key(Rng.Key(Rng.Key(_r.Seed, (int)cell.X + x), (int)cell.Y + y), (int)cell.Z + z);
            float w = (x == 1 ? f.X : 1 - f.X) * (y == 1 ? f.Y : 1 - f.Y) * (z == 1 ? f.Z : 1 - f.Z);
            sum += w * ((key >> 40) / (float)(1 << 23) - 1);
        }
        return sum;
    }

    private static float Mix(float a, float b, float t) => a + (b - a) * t;

    /// <summary>0 at <paramref name="from"/>, 1 at <paramref name="to"/>; from may be the larger one.</summary>
    internal static float Smooth(float from, float to, float x)
    {
        float t = Math.Clamp((x - from) / (to - from), 0, 1);
        return t * t * (3 - 2 * t);
    }
}
