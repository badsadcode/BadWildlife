using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Thin or sharp parts that melting shapes together cannot make: ears, eyes, nose, hooves, tail, antlers, tusks and claws.
/// Each is a small closed shape stuck into the body.
/// </summary>
/// <param name="scant">So few triangles that a bird keeps only what its outline needs.</param>
internal sealed partial class Features(Anatomy a, Field field, Coat coat, MeshBuilder mesh, int detail, bool scant = false, int trim = 0)
{
    /// <param name="Right">Half-width axis; <paramref name="Up"/> is the half-height axis. Right × Up points along the tube.</param>
    private readonly record struct Ring(Vector3 Center, Vector3 Right, Vector3 Up, uint Joints, Vector4 Weights);

    public const int MaxDetail = 3;
    private readonly AnimalRecipe _r = a.Recipe;
    private readonly uint _head = (uint)a["Head"];
    private static readonly Vector4 Whole = new(1, 0, 0, 0);

    public void Build()
    {
        if (a.Bird) { BuildBird(); return; }
        if (a.Reptile) { BuildReptile(); return; }
        if (a.Bat) { BuildBat(); return; }
        if (a.Spider) { BuildSpider(); return; }
        if (a.Swimmer) { BuildSwimmer(); return; }
        if (a.Tails[0].Central) Tail(a.Tails[0]);
        if (_r.SpikeSize > 0.01f) Spikes();
        if (_r.Sail > 0.01f) Sail();
        if (_r.MiddleHorn > 0.02f) MiddleHorn();
        if (_r.Trunked) TrunkTip(); else Nose();
        if (_r.Beard > 0.01f && detail >= 1) Beard();
        if (_r.NoseHorn > 0.02f) NoseHorns();
        var left = mesh.Mark;
        foreach (var tail in a.Tails.Where(t => t.Mirrored)) Tail(tail);
        if (a.Wings is not null) Wings(a.Wings);
        if (_r.Fangs > 0.01f && detail >= 1) Fangs();
        if (_r.EarFlap > 0.05f) FlapEar(); else Ear();
        if (detail >= 1) Eye();
        if (_r.AntlerSize > 0.05f) Antler();
        if (_r.HornLength > 0.02f) Horn();
        if (_r.Udder > 0.2f && detail >= 3) Teats();
        if (_r.TuskSize > 0.02f && detail >= 1) Tusk();
        if (_r.TuskLength > 0.03f) LongTusk();
        foreach (var leg in a.Legs.Where(l => l.Left))
        {
            if (_r.Foot == FootKind.Hoof && detail >= 2) Hoof(leg);
            if (_r.Foot == FootKind.Pad && detail >= 2) Sole(leg);
            if (_r.Foot == FootKind.Paw && detail >= 1) Toes(leg);
        }
        mesh.Mirror(left, Opposite);
    }

    public int Opposite(int bone) => a.Opposite(bone);

    private void Tail(TailChain tail)
    {
        int detail = Math.Min(this.Detail, a.Tails.Count > 1 ? _ornament : MaxDetail);
        int sides = detail switch { 3 => 8, 2 => 6, 1 => 4, _ => 3 }, rings = detail switch { 3 => 6, 2 => 4, 1 => 2, _ => 1 };
        if (_r.TailLength < 0.2f) rings = Math.Max(1, rings - 2);
        if (_r.TailThickness < 0.025f) sides = Math.Max(3, sides - 3);
        rings += (int)(MathF.Abs(_r.TailCurl) / 90 * detail / 3);
        // A striped tail has two rings at every edge between bands, so that the colours do not blend.
        bool banded = coat.TailBands > 0 && detail >= 3;
        if (banded) (rings, sides) = (coat.TailBands * 2 - 1, Math.Min(sides, 6));
        var list = new List<Ring>();
        for (int i = 0; i <= rings; i++)
        {
            float t = i == 0 ? 0 : At(i);
            var center = i == 0 ? TailStart : a.TailPoint(t, tail);
            var axis = Vector3.Normalize(a.TailPoint(t + 0.05f, tail) - a.TailPoint(t - 0.05f, tail));
            var right = tail.Central ? Vector3.UnitX : Vector3.Transform(Vector3.UnitX, tail.Turn);
            float radius = a.TailRadius(t);
            var (joints, weights) = TailWeights(t, tail);
            list.Add(new Ring(center, right * radius, Vector3.Cross(axis, right) * radius, joints, weights));
        }
        var (tipJoints, tipWeights) = TailWeights(1, tail);
        Tube(list, sides, (s, k) => coat.Tail(At(s), -MathF.Sin(k * MathF.Tau / sides), banded ? s / 2 : -1), a.TailPoint(1, tail), coat.Tail(1, 0, banded ? coat.TailBands - 1 : -1), tipJoints, tipWeights);
        TailEnd(tail);

        float At(int ring) => banded ? ((ring + 1) / 2 + (ring % 2 == 0 ? 0.03f : -0.03f)) / coat.TailBands : ring / (rings + 0.6f);
    }

    /// <summary>The tail's first ring is sunk into the rump.</summary>
    private Vector3 TailStart => a.TailRoot + new Vector3(0, -_r.TailThickness * 0.4f, MathF.Min(0.12f, _r.TailThickness * 1.5f));

    private int Detail => detail;

    public (uint, Vector4) TailWeights(float t, TailChain tail)
    {
        float u = Math.Clamp(t * a.TailBones - 0.5f, -1, a.TailBones - 1);
        int low = (int)MathF.Floor(u);
        float share = u - low;
        uint first = low < 0 ? (uint)a["Hips"] : (uint)tail.Bones[low], second = (uint)tail.Bones[Math.Min(low + 1, a.TailBones - 1)];
        if (share > 0.99f) return (second, Whole);
        return share < 0.01f || first == second ? (first, Whole) : (first | second << 8, new Vector4(1 - share, share, 0, 0));
    }

    private void Ear()
    {
        var joint = a[a["EarL"]];
        float splay = _r.EarSplay * MathF.PI / 180, tilt = _r.EarTilt * MathF.PI / 180;
        var up = Vector3.Normalize(a.HeadUp * MathF.Cos(tilt) - a.HeadForward * MathF.Sin(tilt));
        var axis = Vector3.Normalize(up * MathF.Cos(splay) + Vector3.UnitX * MathF.Sin(splay));
        // The opening looks ahead and a little outwards.
        // A hanging ear turns its inside to the cheek.
        var ahead = Vector3.Lerp(a.HeadForward + Vector3.UnitX * 0.55f, a.HeadForward * 0.25f - Vector3.UnitX, Coat.Smooth(95, 125, _r.EarSplay));
        var open = Vector3.Normalize(ahead - axis * Vector3.Dot(ahead, axis));
        var right = Vector3.Cross(open, axis);
        int sides = detail switch { 3 => 6, 2 => 6, 1 => 4, _ => 3 }, rings = detail switch { 3 => _r.EarLength > 0.3f ? 5 : 4, 2 => 3, 1 => 2, _ => 1 };
        uint bone = (uint)a["EarL"];
        // A lion's mane hides the root of the ear.
        if (ManeShape.Wanted(_r)) joint = field.Surface(joint, axis) - axis * _r.EarLength * 0.08f;
        var list = new List<Ring>();
        for (int i = 0; i < rings; i++)
        {
            float t = i / (float)rings;
            float pointed = (0.72f + 0.28f * MathF.Sin(MathF.PI * MathF.Min(1, t * 1.7f))) * (1 - MathF.Pow(t, 2.0f) * 0.85f);
            float round = 0.8f + 0.2f * MathF.Sin(MathF.PI * t) - 0.35f * MathF.Pow(t, 5);
            float width = _r.EarWidth * (pointed + (round - pointed) * _r.EarRoundness);
            var center = joint + axis * (_r.EarLength * t - (i == 0 ? _r.HeadSize * 0.25f : 0)) - open * _r.EarLength * 0.07f * MathF.Sin(MathF.PI * t);
            list.Add(new Ring(center, right * width, open * width * 0.5f, bone, Whole));
        }
        var tip = joint + axis * _r.EarLength * (1 + 0.02f * _r.EarRoundness);
        // Front points are pushed back behind the rim, which makes the ear a cup.
        Tube(list, sides, (s, k) => Front(k) > 0.1f ? coat.InnerEar : coat.EarBack(s / (float)rings), tip, coat.EarBack(1), bone, Whole,
            front => detail >= 1 && front > 0.1f ? -0.55f : 1);
        if (_r.EarTuft > 0.05f && detail >= 2)
        {
            var on = Vector3.Normalize(tip - list[^1].Center);
            var side = Geo.Frame(on).N * _r.EarWidth * 0.16f;
            Tube([new(tip - on * _r.EarLength * 0.12f, side, Vector3.Cross(on, side), bone, Whole)], 3, (_, _) => new Vector3(0.012f), tip + on * _r.EarLength * 0.5f * _r.EarTuft, new Vector3(0.012f), bone, Whole);
        }
        float Front(int k) => MathF.Sin(k * MathF.Tau / sides);
    }

    private (Vector3 At, Vector3 Normal) EyePlace()
    {
        if (a.Reptile)
        {
            var (bump, _, look) = a.EyeSpot;
            var on = Surface(bump, look);
            return (on, Vector3.Normalize(field.Normal(on) * 0.4f + look));
        }
        if (a.Swimmer)
        {
            var (from, look) = a.SwimEye;
            var on = Surface(from, look);
            return (on, Vector3.Normalize(field.Normal(on) + look * 0.4f));
        }
        var direction = Vector3.Normalize(new Vector3(1.0f - 0.40f * _r.EyesForward, 0, 0) + a.HeadForward * (0.50f + 0.45f * _r.EyesForward) + a.HeadUp * 0.30f);
        var at = Surface(a.Skull + a.HeadForward * _r.HeadSize * 0.1f, direction);
        return (at, Vector3.Normalize(field.Normal(at) + direction * 0.3f));
    }

    private void Eye()
    {
        var (at, normal) = EyePlace();
        float size = _r.EyeSize;
        var (bone, share) = a.Swimmer && _r.Puff > 0.02f ? SkinShare(at, normal) : (_head, Whole);
        var right = Vector3.Normalize(Vector3.Cross(a.HeadUp, normal));
        var up = Vector3.Cross(normal, right);
        var rings = new List<Ring> { new(at - normal * size * 0.35f, right * size, up * size, bone, share) };
        if (detail >= 3) rings.Add(new(at + normal * size * 0.28f, right * size * 0.72f, up * size * 0.72f, bone, share));
        if (a.Bird && detail < 3) rings[0] = new(at + normal * size * 0.25f, right * size * 1.1f, up * size * 1.1f, bone, share); // clear of a head with few corners
        var rim = coat.Eye * 0.25f;
        if (_r.CatFace > 0.3f) // dark lids, drawn out to the nose and the temple
        {
            var slant = Vector3.Normalize(right + up * 0.30f);
            rings[0] = new(at + normal * size * (detail >= 3 ? -0.10f : 0.35f), slant * size * 1.45f, Vector3.Cross(normal, slant) * size * 1.02f, bone, share);
            rim = detail >= 3 ? new Vector3(0.012f) : coat.Eye;
        }
        Tube(rings, detail switch { 3 => 8, 2 => 5, _ => 3 }, (s, _) => s == 0 ? rim : coat.Eye, at + normal * size * ((_r.CatFace > 0.3f || a.Bird) && detail < 3 ? 0.75f : 0.55f), new Vector3(0.004f), bone, share);
        if (detail < 3) return;
        if (coat.Eye.X + coat.Eye.Y + coat.Eye.Z > 0.12f)
        {
            float wide = 0.42f * (1 - 0.6f * MathF.Max(0, _r.Pupil)), tall = 0.42f * (1 - 0.6f * MathF.Max(0, -_r.Pupil));
            Tube([new(at + normal * size * 0.43f, right * size * wide, up * size * tall, bone, share)], 6, (_, _) => new Vector3(0.004f), at + normal * size * 0.60f, new Vector3(0.004f), bone, share);
        }
        // A fixed glint: tiny, but it is what makes the animal look awake.
        var glint = at + normal * size * 0.60f + up * size * 0.36f + right * size * 0.2f;
        var shine = new List<Ring> { new(glint - normal * size * 0.25f, right * size * 0.24f, up * size * 0.24f, bone, share) };
        Tube(shine, 3, (_, _) => Vector3.One, glint, Vector3.One, bone, share);
    }

    private void Nose()
    {
        if (detail == 0) return;
        float tip = _r.MuzzleThickness * _r.MuzzleTaper;
        var forward = a.HeadForward;
        var up = a.HeadUp;
        if (_r.Snout > 0.05f)
        {
            float disc = tip * (0.85f + 0.35f * _r.Snout);
            var center = a.Nose + up * tip * 0.05f;
            var right = Vector3.UnitX * disc;
            var tall = Vector3.Cross(forward, Vector3.UnitX) * disc * 0.95f;
            Tube([new(center - forward * tip * 0.6f, right * 0.9f, tall * 0.9f, _head, Whole), new(center + forward * tip * 0.54f, right, tall, _head, Whole)],
                detail >= 2 ? 8 : 5, (_, _) => coat.Nose, center + forward * tip * 0.56f, coat.Nose, _head, Whole);
            if (detail < 3) return;
            var mark = mesh.Mark;
            var nostril = center + forward * tip * 0.50f + Vector3.UnitX * disc * 0.36f;
            Tube([new(nostril, right * 0.17f, tall * 0.26f, _head, Whole)], 4, (_, _) => new Vector3(0.01f), nostril + forward * tip * 0.09f, new Vector3(0.01f), _head, Whole);
            mesh.Mirror(mark, Opposite);
            return;
        }
        if (_r.CatFace > 0.3f)
        {
            CatNose(tip, forward, up);
            return;
        }
        if (_r.Nostrils > 0.05f)
        {
            // Two dark openings on a broad soft muzzle instead of a dog's nose.
            if (detail < 2) return;
            var mark = mesh.Mark;
            var direction = Vector3.Normalize(forward * 0.75f + Vector3.UnitX * 0.62f + up * 0.30f);
            var at = Surface(a.Nose - forward * tip * 0.6f, direction);
            var n = field.Normal(at);
            var across = Geo.SafeNormalize(Vector3.Cross(up, n), Vector3.UnitX);
            float size = tip * 0.30f * _r.Nostrils;
            Tube([new(at - n * size * 0.3f, across * size * 0.6f, Vector3.Cross(n, across) * size, _head, Whole)], detail >= 3 ? 5 : 3, (_, _) => coat.Nose, at + n * size * 0.12f, coat.Nose, _head, Whole);
            mesh.Mirror(mark, Opposite);
            return;
        }
        float width = MathF.Min(tip * 0.62f, 0.035f + tip * 0.15f);
        var base_ = Surface(a.Nose - forward * tip * 0.5f, Vector3.Normalize(forward + up * 0.45f)) - forward * tip * 0.38f;
        var rings = new List<Ring> { new(base_, Vector3.UnitX * width, Vector3.Cross(forward, Vector3.UnitX) * width * 0.75f, _head, Whole) };
        if (detail >= 3) rings.Add(new(base_ + forward * tip * 0.62f, Vector3.UnitX * width * 0.8f, Vector3.Cross(forward, Vector3.UnitX) * width * 0.55f, _head, Whole));
        Tube(rings, detail >= 3 ? 6 : 4, (_, _) => coat.Nose, base_ + forward * tip * 0.82f, coat.Nose, _head, Whole);
    }

    /// <summary>A flat triangle, wide side up, and below it the line that splits the lip and runs back under both pads.</summary>
    private void CatNose(float tip, Vector3 forward, Vector3 up)
    {
        float wide = tip * 0.50f;
        var at = Surface(a.Nose - forward * tip * 1.2f + up * tip * 0.22f, forward);
        var lean = Vector3.Normalize(forward + up * 0.45f);
        var down = -Vector3.Cross(lean, Vector3.UnitX);
        Tube([new(at - lean * tip * 0.35f, down * wide * 0.95f, Vector3.UnitX * wide * 1.1f, _head, Whole), new(at + lean * tip * 0.07f, down * wide * 0.8f, Vector3.UnitX * wide, _head, Whole)],
            3, (_, _) => coat.Nose, at + lean * tip * 0.12f, coat.Nose, _head, Whole);
        if (detail < 3) return;
        var (pad, size) = a.WhiskerPad;
        var mark = mesh.Mark;
        var line = coat.Nose * 0.35f;
        var split = pad with { X = 0 };
        Vector3[] path =
        [
            On(split, forward + up * 0.1f),
            On(split, forward - up * 0.55f),
            On(pad, forward - up * 0.85f - Vector3.UnitX * 0.1f),
            On(pad, forward * 0.6f - up * 0.75f + Vector3.UnitX * 0.6f),
            On(pad, forward * 0.05f - up * 0.45f + Vector3.UnitX),
        ];
        Limb(path, size * 0.10f, size * 0.07f, 3, line, line);
        mesh.Mirror(mark, Opposite);

        // A little proud of the skin, because the reduced mesh does not follow it exactly.
        Vector3 On(Vector3 from, Vector3 direction)
        {
            var at = Surface(from, Vector3.Normalize(direction));
            return at + field.Normal(at) * size * 0.06f;
        }
    }

    private void Hoof(Leg leg)
    {
        float size = _r.FootSize;
        var foot = a[leg.Foot];
        uint bone = (uint)leg.Foot;
        // From above the ankle's end down to the ground, wider and further forward at the bottom.
        var top = Vector3.Lerp(foot, leg.Toe, 0.42f);
        var bottom = new Vector3(leg.Toe.X, 0.001f, leg.Toe.Z - size * 0.72f);
        Tube([new(top, Vector3.UnitX * size * 0.66f, Vector3.UnitZ * size * 0.70f, bone, Whole), new(bottom, Vector3.UnitX * size * 0.80f, Vector3.UnitZ * size * 1.0f, bone, Whole)],
            detail == 3 ? 6 : 4, (_, _) => coat.Foot, bottom, coat.Foot, bone, Whole);
    }

    private void Tusk()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, size = _r.TuskSize;
        var root = Surface(a.Nose - a.HeadForward * (tip + _r.MuzzleLength * 0.18f) - a.HeadUp * tip * 0.35f, Vector3.UnitX) - Vector3.UnitX * size * 0.1f;
        var out_ = Vector3.Normalize(Vector3.UnitX + a.HeadForward * 0.3f);
        Limb([root, root + out_ * size * 0.38f + a.HeadUp * size * 0.25f, root + out_ * size * 0.45f + a.HeadUp * size * 0.95f - a.HeadForward * size * 0.1f], size * 0.15f, size * 0.10f, detail >= 2 ? 4 : 3, coat.Horn, coat.Horn);
    }

    private void NoseHorns()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper;
        var up = Vector3.Normalize(a.HeadUp + a.HeadForward * (a.Reptile ? 1.6f : 0.35f));
        for (int i = 0; i < (a.Reptile ? 1 : 2); i++)
        {
            float size = _r.NoseHorn * (i == 0 ? 1 : 0.42f);
            var root = Surface(a.Nose - a.HeadForward * (tip * 0.25f + i * _r.MuzzleLength * 0.52f), a.HeadUp) with { X = 0 } - up * size * 0.16f;
            Limb([root, root + up * size * 0.42f, root + up * size * 0.80f - a.HeadForward * size * 0.10f, root + up * size * 1.1f - a.HeadForward * size * 0.30f],
                size * 0.155f, size * 0.03f, detail switch { 3 => 7, 2 => 5, _ => 3 }, coat.Horn, coat.Horn * 0.6f);
        }
    }

    private void Beard()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, length = _r.Beard;
        var root = Surface(a.Nose - a.HeadForward * (tip + _r.MuzzleLength * 0.22f), -a.HeadUp) + a.HeadUp * tip * 0.35f;
        var down = Vector3.Normalize(-Vector3.UnitY - a.HeadForward * 0.12f);
        var ahead = Vector3.Cross(Vector3.UnitX, down);
        Tube([new(root, Vector3.UnitX * tip * 0.55f, ahead * tip * 0.75f, _head, Whole), new(root + down * length * 0.45f, Vector3.UnitX * tip * 0.42f, ahead * tip * 0.60f, _head, Whole)],
            detail >= 3 ? 6 : 4, (s, _) => coat.Hair * (s == 0 ? 0.85f : 1), root + down * length - ahead * length * 0.12f, coat.Hair, _head, Whole);
    }

    private void Teats()
    {
        uint hips = (uint)a["Hips"];
        float bag = 0.135f * MathF.Pow(_r.Udder, 0.7f);
        foreach (float ahead in (ReadOnlySpan<float>)[-0.25f, 0.65f])
        {
            var at = Surface(new Vector3(bag * 0.42f, _r.HipHeight - _r.WaistDepth + bag * 0.3f, a.HipZ + 0.04f + bag * ahead), -Vector3.UnitY);
            Tube([new(at + Vector3.UnitY * 0.012f, Vector3.UnitX * 0.013f, Vector3.UnitZ * 0.013f, hips, Whole)], 3, (_, _) => coat.InnerEar, at - Vector3.UnitY * 0.035f, coat.InnerEar * 0.85f, hips, Whole);
        }
    }

    /// <summary>One curved horn. Its direction turns a little at every step, so a few angles give a cow, a goat or a ram.</summary>
    private void Horn()
    {
        const float degree = MathF.PI / 180;
        float size = _r.HeadSize;
        var (back, top) = MathF.SinCos(_r.HornTilt * degree);
        var (out_, up) = MathF.SinCos(_r.HornSplay * degree);
        var direction = (a.HeadUp * top - a.HeadForward * back) * up + Vector3.UnitX * out_;
        var at = a.Skull + a.HeadUp * size * (0.72f - 0.22f * out_) + Vector3.UnitX * size * (0.34f + 0.22f * out_) - a.HeadForward * size * 0.30f;
        for (int pair = 0; pair < _r.HornPairs; pair++)
        {
            // Further back means around the skull, and leaning with it.
            var (from, towards, grown) = (at, direction, MathF.Pow(0.78f, pair));
            if (pair > 0 || _r.HornSet != 0)
            {
                float around = _r.HornSet * 0.9f + pair * 0.62f;
                var turn = Quaternion.CreateFromAxisAngle(Vector3.UnitX, -around);
                var offset = Vector3.Transform(at - a.Skull, turn) + Vector3.UnitX * size * 0.10f * pair;
                from = Surface(a.Skull, Vector3.Normalize(offset));
                towards = Vector3.Normalize(Vector3.Transform(direction, Quaternion.CreateFromAxisAngle(Vector3.UnitX, -around * 0.6f)) + Vector3.UnitX * 0.22f * pair);
            }
            HornShape(from - towards * _r.HornThickness * 0.8f, towards, _r.HornLength * grown, _r.HornCurl, _r.HornLift, _r.HornKnob, pair == 0 ? 1 : grown);
        }
    }

    private void HornShape(Vector3 at, Vector3 direction, float length, float curl, float lift, float knob, float thick = 1)
    {
        const float degree = MathF.PI / 180;
        float bend = MathF.Max(MathF.Abs(curl), MathF.Abs(lift)), thickness = _r.HornThickness * thick, twist = _r.HornTwist > 0.02f && _ornament >= 2 ? _r.HornTwist : 0;
        int rings = detail switch { 3 => 3 + (int)(bend / 40), 2 => 2 + (int)(bend / 60), 1 => 2 + (int)(bend / 120), _ => 1 };
        int sides = detail switch { 3 => 6, 2 => 4, _ => 3 };
        if (twist > 0) (rings, sides) = (rings + (_ornament >= 3 ? 4 : 1), 6);
        const int small = 8;
        var turn = Quaternion.CreateFromAxisAngle(a.HeadForward, lift * degree / (rings * small)) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, -curl * degree / (rings * small));
        var right = Geo.Frame(direction).N;
        var list = new List<Ring>();
        for (int i = 0; i < rings; i++)
        {
            float t = i / (float)rings, radius = thickness * (1 - 0.75f * MathF.Pow(t, 1.3f) * (1 - knob) + 0.35f * knob * t * t);
            right = Vector3.Normalize(right - direction * Vector3.Dot(right, direction)); // carried along, so the horn does not twist
            if (twist > 0 && i > 0) right = Vector3.Transform(right, Quaternion.CreateFromAxisAngle(direction, 0.62f));
            list.Add(new Ring(at, right * radius, Vector3.Cross(direction, right) * radius, _head, Whole));
            for (int k = 0; k < small; k++)
            {
                at += direction * length / (rings * small);
                direction = Vector3.Normalize(Vector3.Transform(direction, turn));
            }
        }
        var dark = coat.Horn * 0.25f;
        if (knob > 0.3f) // rounded off: one more ring just before the end, and a flat top
        {
            var last = list[^1];
            list.Add(last with { Center = at });
            rings++;
            at += direction * thickness * 0.5f;
        }
        Tube(list, sides, (s, k) => (knob > 0.3f && s >= rings - 2 ? dark : Vector3.Lerp(coat.Horn, dark, MathF.Pow(s / (float)rings, 2.5f))) * (k % 2 == 1 ? 1 - 0.45f * twist : 1), at, dark, _head, Whole,
            around: twist > 0 ? k => k % 2 == 1 ? 1 - 0.35f * twist : 1 : null);
    }

    private void Antler()
    {
        float size = _r.AntlerSize;
        var root = a.Skull + a.HeadUp * _r.HeadSize * 0.72f + Vector3.UnitX * _r.HeadSize * 0.36f - a.HeadForward * _r.HeadSize * 0.05f;
        int parts = detail switch { 3 => 6, 2 => 4, 1 => 3, _ => 2 }, sides = detail switch { 3 => 5, 2 => 4, _ => 3 };
        float thick = 0.030f * (0.4f + size);
        var tipColor = Vector3.Lerp(coat.Horn, new Vector3(0.85f, 0.8f, 0.7f), 0.5f);
        if (_r.AntlerPalm > 0.05f) { Shovel(root, thick, tipColor); return; }
        Limb([.. Enumerable.Range(0, parts + 1).Select(i => Beam(i / (float)parts))], thick, thick * 0.45f, sides, coat.Horn * 0.8f, tipColor);
        if (detail == 0) return;
        int tines = _r.AntlerPoints - 1;
        for (int i = 0; i < tines; i++)
        {
            float t = tines == 1 ? 0.1f : 0.07f + 0.75f * i / (tines - 1);
            float length = size * (0.40f - 0.14f * t) * (0.85f + 0.3f * new Rng(Rng.Key(_r.Seed, 300 + i)).Value());
            var from = Beam(t);
            // Tines leave the front of the beam and turn upwards. On a beam that sweeps forwards they stand on top of it.
            var ahead = Vector3.Normalize(Vector3.Lerp(new Vector3(-0.10f + 0.1f * t, 0.30f + 0.6f * t, 0.95f - 0.35f * t), new Vector3(-0.12f, 1, 0.12f), _r.AntlerForward));
            Vector3[] path = detail >= 3 ? [from, from + ahead * length * 0.55f, from + ahead * length * 0.85f + Vector3.UnitY * length * 0.35f] : [from, from + ahead * length * 0.85f + Vector3.UnitY * length * 0.3f];
            Limb(path, thick * (0.75f - 0.25f * t), thick * 0.4f, 3 + (detail >= 3 ? 1 : 0), coat.Horn * 0.85f, tipColor);
        }

        Vector3 Beam(float t) => root + size * Vector3.Lerp(new(
            0.44f * MathF.Sin(t * 2.0f) + 0.04f * t,
            0.95f * t + 0.05f * MathF.Sin(t * MathF.PI),
            -0.42f * MathF.Sin(t * 2.6f) + 0.10f * t), new(
            0.62f * MathF.Sin(t * 2.5f) - 0.12f * t,
            0.60f * MathF.Sin(t * 1.7f),
            -0.42f * MathF.Sin(t * 2.2f) + 0.95f * t * t), _r.AntlerForward);
    }

    /// <summary>A moose's antler: a short stem, a flat blade that leans out and back, and spikes along its upper edge.</summary>
    private void Shovel(Vector3 root, float thick, Vector3 tipColor)
    {
        float size = _r.AntlerSize, wide = size * 0.30f * _r.AntlerPalm;
        float upright = _r.AntlerUpright;
        var stem = Vector3.Normalize(Vector3.Lerp(new Vector3(1, 0.22f, 0.05f), new Vector3(0.62f, 0.85f, -0.30f), upright));
        var along = Vector3.Normalize(Vector3.Lerp(new Vector3(0.62f, 0.62f, -0.48f), new Vector3(0.30f, 0.95f, -0.10f), upright));
        var across = Vector3.Normalize(Vector3.Cross(along, new Vector3(-0.55f, 0.75f, 0.1f))); // forwards, along the width of the blade
        if (across.Z < 0) across = -across;
        var face = Vector3.Cross(along, across);
        var foot = root + stem * size * 0.36f;
        float[] widths = detail >= 2 ? [0.55f, 1, 0.92f] : [0.9f];
        var rings = new List<Ring> { new(root, Vector3.UnitY * thick, Vector3.Cross(stem, Vector3.UnitY) * thick, _head, Whole) };
        for (int i = 0; i < widths.Length; i++)
            rings.Add(new(Blade((i + 0.3f) / widths.Length, 0), across * MathF.Max(thick, wide * widths[i]), face * thick * 0.55f, _head, Whole));
        Tube(rings, detail >= 2 ? 6 : 4, (s, _) => Vector3.Lerp(coat.Horn * 0.8f, coat.Horn, s / (float)rings.Count), Blade(1.12f, 0), tipColor, _head, Whole);
        if (detail == 0) return;
        if (upright > 0.3f) // a fallow buck's tines at brow and half-way up
            for (int i = 0; i < 2; i++)
            {
                var from = root + stem * size * (0.05f + 0.24f * i);
                Limb([from, from + new Vector3(0.05f, 0.30f, 0.95f) * size * 0.16f, from + new Vector3(0.08f, 0.75f, 1.1f) * size * 0.24f], thick * 0.8f, thick * 0.4f, 3, coat.Horn * 0.85f, tipColor);
            }
        int spikes = Math.Max(2, detail >= 3 ? _r.AntlerPoints : _r.AntlerPoints / 2);
        for (int i = 0; i < spikes; i++)
        {
            // From the front corner around the outer edge to the far end.
            float t = i / (spikes - 1f), length = size * (0.36f - 0.10f * t) * (0.85f + 0.3f * new Rng(Rng.Key(_r.Seed, 300 + i)).Value());
            var from = Blade(0.15f + 0.85f * t, 0.85f - 0.75f * t);
            var direction = Vector3.Normalize(across * (1 - 1.1f * t) + along * (0.35f + 0.8f * t) + Vector3.UnitY * 0.45f);
            Limb([from - direction * thick, from + direction * length], thick * 0.85f, thick * 0.4f, 3, coat.Horn, tipColor);
        }

        Vector3 Blade(float t, float side) => foot + along * size * 0.62f * t + across * wide * side + Vector3.UnitY * size * 0.10f * t * t;
    }

    /// <summary>A bent, tapering cone through the given points, attached to the head.</summary>
    private void Limb(Vector3[] path, float radiusStart, float radiusEnd, int sides, Vector3 start, Vector3 end, uint? bone = null)
    {
        uint on = bone ?? _head;
        var rings = new List<Ring>();
        for (int i = 0; i < path.Length - 1; i++)
        {
            var axis = Vector3.Normalize(path[i + 1] - path[Math.Max(i - 1, 0)]);
            var right = Vector3.Normalize(Vector3.Cross(MathF.Abs(axis.Z) < 0.8f ? Vector3.UnitZ : Vector3.UnitY, axis));
            float radius = radiusStart + (radiusEnd - radiusStart) * i / (path.Length - 1);
            rings.Add(new Ring(path[i], right * radius, Vector3.Cross(axis, right) * radius, on, Whole));
        }
        Tube(rings, sides, (s, _) => Vector3.Lerp(start, end, s / (float)rings.Count), path[^1], end, on, Whole);
    }

    /// <summary>Joins rings and closes the far end in a point. The near end is open: it is always buried in the body.</summary>
    private void Tube(IReadOnlyList<Ring> rings, int sides, Func<int, int, Vector3> color, Vector3 tip, Vector3 tipColor, uint tipJoints, Vector4 tipWeights, Func<float, float>? squash = null, Func<int, float>? around = null)
    {
        var mark = mesh.Mark;
        for (int s = 0; s < rings.Count; s++)
            for (int k = 0; k < sides; k++)
            {
                var ring = rings[s];
                var (sin, cos) = MathF.SinCos(k * MathF.Tau / sides);
                if (around is not null) (sin, cos) = (sin * around(k), cos * around(k));
                mesh.Add(new(ring.Center + ring.Right * cos + ring.Up * sin * (squash?.Invoke(sin) ?? 1), default, color(s, k), ring.Joints, ring.Weights));
            }
        int end = mesh.Add(new(tip, default, tipColor, tipJoints, tipWeights));
        for (int s = 0; s < rings.Count; s++)
            for (int k = 0; k < sides; k++)
            {
                int p = mark.Points + s * sides + k, q = mark.Points + s * sides + (k + 1) % sides;
                if (s == rings.Count - 1) { mesh.Triangle(p, q, end); continue; }
                mesh.Triangle(p, q, q + sides);
                mesh.Triangle(p, q + sides, p + sides);
            }
        mesh.SmoothNormals(mark.Points, mark.Indices);
    }

    private Vector3 Surface(Vector3 from, Vector3 direction) => field.Surface(from, direction);
}
