using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Fur colour at any point of the resting animal. Colours end up in the vertices, so there is no texture.</summary>
public sealed class Coat
{
    private readonly Anatomy _a;
    private readonly AnimalRecipe _r;
    private readonly Vector3 _coat, _back, _belly, _leg, _muzzle, _tailTip;
    private readonly Vector3 _throat;
    private readonly float _tint;

    public Vector3 InnerEar { get; }
    public Vector3 Nose { get; }
    public Vector3 Eye { get; }
    public Vector3 Horn { get; }
    public Vector3 Foot { get; }
    public Vector3 Hair { get; }
    private readonly Vector3 _blaze, _patch, _wool;

    public Coat(Anatomy anatomy)
    {
        (_a, _r) = (anatomy, anatomy.Recipe);
        (_coat, _back, _belly) = (Geo.Color(_r.CoatColor), Geo.Color(_r.BackColor), Geo.Color(_r.BellyColor));
        (_leg, _muzzle, _tailTip) = (Geo.Color(_r.LegColor), Geo.Color(_r.MuzzleColor), Geo.Color(_r.TailTipColor));
        (InnerEar, Nose, Eye, Horn, Foot) = (Geo.Color(_r.InnerEarColor), Geo.Color(_r.NoseColor), Geo.Color(_r.EyeColor), Geo.Color(_r.HornColor), Geo.Color(_r.FootColor));
        (Hair, _blaze, _patch, _wool) = (Geo.Color(_r.HairColor), Geo.Color(_r.BlazeColor), Geo.Color(_r.PatchColor), Geo.Color(_r.WoolColor));
        var along = Vector3.Normalize(_a[_a["Head"]] - _a[_a["Neck"]]);
        _throat = new Vector3(0, -along.Z, along.Y);
        _tint = 1 + new Rng(Rng.Key(_r.Seed, 77)).Signed() * 0.22f * _r.Individuality;
    }

    /// <summary>Patches are the only marking that differs between left and right.</summary>
    public bool Lopsided => _r.Patches > 0.01f;

    /// <summary>Markings only: what the simplifier should preserve.</summary>
    /// <param name="p">A point on the left half.</param>
    /// <param name="right">Asks for the matching point on the right instead.</param>
    public Vector3 Pattern(Vector3 p, Vector3 n, ReadOnlySpan<float> parts, bool right = false)
    {
        float torso = parts[(int)Part.Torso], neck = parts[(int)Part.Neck], legs = parts[(int)Part.Leg] + parts[(int)Part.Foot];
        float head = parts[(int)Part.Head] + parts[(int)Part.Muzzle];
        float along = Math.Clamp((p.Z - _a.HipZ) / _r.BodyLength, 0, 1);
        float top = Mix(_r.HipHeight, 1, along), depth = Mix(_r.WaistDepth, _r.ChestDepth, along);
        float height = (p.Y - (top - depth)) / depth; // 0 at the belly, 1 at the back

        var c = _coat;
        if (_r.BackStripe > 0)
            c = Vector3.Lerp(c, _back, Smooth(1.05f - _r.BackStripe * 0.95f, 1.25f - _r.BackStripe * 0.6f, n.Y + 0.15f) * (torso + neck + head * 0.5f) * 0.9f);
        if (Lopsided)
        {
            var q = (right ? p with { X = -p.X } : p) / _r.PatchSize + new Vector3(3.7f, 1.3f, 0.6f); // not on the noise's own grid
            float noise = Noise(q) + 0.30f * Noise(q * 2.3f);
            float edge = 0.62f - 1.24f * _r.Patches;
            c = Vector3.Lerp(c, _patch, Smooth(edge - 0.02f, edge + 0.02f, noise - 2 * head)); // never on the head, which has its own markings
        }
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
        c = Vector3.Lerp(c, InnerEar, parts[(int)Part.Udder]);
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

    /// <summary>The tail is its own tube; t runs from root to tip.</summary>
    public Vector3 Tail(float t, float upwards)
    {
        if (_r.TailHair > 0.02f) return Vector3.Lerp(_coat * _tint, Hair * 0.8f, Smooth(-0.02f, 0.08f, t));
        if (_r.Wool > 0.004f) return _wool * _tint;
        var c = Vector3.Lerp(_coat, _back, Math.Clamp(upwards, 0, 1) * MathF.Min(1, _r.BackStripe * 1.3f));
        c = Vector3.Lerp(c, _belly, Math.Clamp(-upwards, 0, 1) * (_r.RumpPatch > 0 ? 0.9f : 0.25f));
        if (_r.TailTip > 0) c = Vector3.Lerp(c, _tailTip, Smooth(1 - _r.TailTip - 0.06f, 1 - _r.TailTip + 0.06f, t));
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
