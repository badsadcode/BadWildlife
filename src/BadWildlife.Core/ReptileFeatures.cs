using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What a reptile has besides its flesh: a mouth that opens, teeth, a tongue, plates, spines, a frill and long toes.</summary>
internal sealed partial class Features
{
    private void BuildReptile()
    {
        if (_r.SpikeSize > 0.01f) Spikes();
        if (_r.Sail > 0.01f) Sail();
        if (_r.NoseHorn > 0.02f) NoseHorns();
        if (detail >= 1) Tongue();
        Jaws();
        if (_r.Scutes > 0.05f && detail >= 1 && !a.Turtle) Scutes();
        if (a.Snake && _r.Rattle > 0.02f) Rattle();
        if (a.Dino) DinoMiddle();
        if (a.Find("Sac") >= 0 && detail >= 1) VocalSac();
        var left = mesh.Mark;
        if (_r.HornLength > 0.02f) Horn();
        if (detail >= 1) Eye();
        if (detail >= 3) Nostril();
        if (detail >= 3 && (a.Frog || _r.EyesHigh < 0.6f && _r.EyeBulge < 0.5f && !a.Snake && !a.Turtle)) EarDrum();
        if (_r.Teeth > 0.02f && detail >= 2) Teeth();
        if (_r.Thorns > 0.01f && detail >= 1) Thorns();
        if (a.Frog && _r.Warts > 0.02f) Warts();
        if (_r.Fringe > 0.01f && detail >= 1) Fringe();
        if (_r.Frill > 0.02f) Frill();
        if (a.Turtle) { Shell(); if (_r.Snorkel > 0.02f && detail >= 1) PigNose(); if (_r.SeaBeak > 0.05f && detail >= 1) TurtleHook(); if (_r.CheekPatch > 0.02f && detail >= 1) Cheek(); }
        if (a.Snake && _r.Fangs > 0.005f && detail >= 2) PoisonFang();
        if (a.Dino) DinoLeft(); else if (detail >= 1) foreach (var leg in a.Legs.Where(l => l.Left)) Fingers(leg);
        mesh.Mirror(left, Opposite);
    }

    // ---------------------------------------------------------------- mouth

    private float MouthEnd => _r.HeadSize * 0.7f + _r.MuzzleLength;

    /// <summary>Half the width of the upper jaw at its lip.</summary>
    private float LipWidth(float ahead)
    {
        var from = a.HeadPoint(0, a.Mouth.Height + (a.Snake ? 0.007f : 0.004f), ahead);
        return field.Distance(from) >= 0 ? 0 : Surface(from, Vector3.UnitX).X;
    }

    /// <summary>Places along the mouth, from the hinge to just before the tip.</summary>
    private (float Ahead, float Wide, float Deep)[] MouthStations(int count)
    {
        float from = a.Mouth.Hinge, to = MouthEnd, hs = _r.HeadSize, tip = _r.MuzzleThickness * _r.MuzzleTaper;
        while (LipWidth(to) < 0.004f && to > 0) to -= 0.004f;
        // As deep as the throat it continues.
        var throat = a.HeadPoint(0, a.Mouth.Height - 0.004f, from - 0.012f);
        float root = field.Distance(throat) < 0 ? MathF.Min(hs * 1.1f, Vector3.Distance(throat, Surface(throat, -a.HeadUp)) * (a.Snake ? 0.84f : 0.96f)) : hs * 0.6f;
        return [.. Enumerable.Range(0, count).Select(i =>
        {
            float t = 1 - MathF.Pow(1 - i / (count - 1f), 1.35f), ahead = from + (to - from) * MathF.Min(t, 0.985f);
            float deep = Mix(root, tip * 0.75f, MathF.Pow(t, 0.62f));
            return (ahead, MathF.Max(0.006f, LipWidth(ahead)), i == count - 1 ? deep * 0.6f : deep);
        })];
    }

    /// <summary>The lower jaw hangs on its own bone. Together with the roof of the mouth it closes the cut in the head.</summary>
    private void Jaws()
    {
        uint jaw = (uint)a["Jaw"];
        var (hinge, lip) = a.Mouth;
        var stations = MouthStations(detail switch { 3 => 7, 2 => 5, 1 => 4, _ => (a.Dino || a.Turtle) && scant ? 2 : 3 });
        float gap = a.Snake ? 0.0016f : 0.004f;
        Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
        parts[(int)Part.Head] = 1;

        // Outside: lip, cheek, chin, cheek, lip.
        var mark = mesh.Mark;
        // A frog's throat is as wide as its jaw, and would come away from it when the head nods: the jaw goes on inside.
        var outside = a.Frog && detail >= 1 ? [(hinge - _r.HeadSize * 0.35f, stations[0].Wide * 0.93f, stations[0].Deep * 0.93f), .. stations] : stations;
        foreach (var (ahead, wide, deep) in outside)
            foreach (var (x, y) in new[] { (0.99f, 0f), (0.82f, 0.62f), (0f, 1f), (-0.82f, 0.62f), (-0.99f, 0f) })
            {
                var p = a.HeadPoint(x * wide, lip - gap - y * deep, ahead);
                var n = Vector3.Normalize(Vector3.UnitX * x + a.HeadUp * (y == 0 ? 0.2f : -y));
                mesh.Add(new(p, default, coat.Pattern(p, n, parts, inside: false) * (y == 0 ? 0.85f : 1), jaw, Whole));
            }
        for (int s = 0; s + 1 < outside.Length; s++)
            for (int k = 0; k < 4; k++) Quad(mark.Points + s * 5 + k, mark.Points + s * 5 + k + 1, 5);
        var last = stations[^1];
        int end = mark.Points + (outside.Length - 1) * 5;
        var chin = a.HeadPoint(0, lip - gap - last.Deep * 0.3f, last.Ahead + last.Wide * 0.45f);
        int point = mesh.Add(new(chin, default, coat.Pattern(chin, a.HeadForward, parts, inside: false) * 0.9f, jaw, Whole));
        for (int k = 0; k < 4; k++) mesh.Triangle(end + k + 1, end + k, point);
        mesh.Triangle(end, end + 4, point);
        mesh.SmoothNormals(mark.Points, mark.Indices);

        // Inside: the floor on the jaw, the roof and the throat on the head.
        Plate(jaw, lip - gap, 0.985f, up: true);
        Plate(_head, lip - gap * 0.4f, 0.94f, up: false);
        if (detail >= 1)
        {
            var (_, w, d) = stations[0];
            mark = mesh.Mark;
            foreach (var (x, y) in new[] { (0.96f, 0f), (0.8f, 0.6f), (-0.8f, 0.6f), (-0.96f, 0f) })
                mesh.Add(new(a.HeadPoint(x * w, lip - y * d, hinge + 0.006f), a.HeadForward, coat.Mouth * 0.35f, _head, Whole));
            mesh.Triangle(mark.Points, mark.Points + 3, mark.Points + 1);
            mesh.Triangle(mark.Points + 1, mark.Points + 3, mark.Points + 2);
        }

        void Plate(uint bone, float height, float share, bool up)
        {
            // Dark along the lip, so that a closed mouth is a dark line; pink in the middle.
            var from = mesh.Mark;
            float[] across = detail >= 2 ? [1, 0.55f, -0.55f, -1] : [1, -1];
            for (int s = 0; s < stations.Length; s++)
                foreach (float x in across)
                    mesh.Add(new(a.HeadPoint(x * stations[s].Wide * share, height - (up && MathF.Abs(x) < 1 ? 0.002f : 0), stations[s].Ahead), up ? a.HeadUp : -a.HeadUp, MathF.Abs(x) == 1 && detail >= 1 ? coat.Mouth * 0.05f : coat.Mouth * (0.45f + 0.55f * s / (stations.Length - 1)), bone, Whole));
            for (int s = 0; s + 1 < stations.Length; s++)
                for (int k = 0; k + 1 < across.Length; k++)
                {
                    int l = from.Points + s * across.Length + k, r = l + 1, w = across.Length;
                    if (!up) { mesh.Triangle(l, l + w, r); mesh.Triangle(r, l + w, r + w); }
                    else { mesh.Triangle(l, r, l + w); mesh.Triangle(r, r + w, l + w); }
                }
        }
        void Quad(int p, int q, int along) { mesh.Triangle(p, q + along, q); mesh.Triangle(p, p + along, q + along); }
    }

    /// <summary>The upper teeth stand outside the lower lip and the lower ones fit between them, as a crocodile's do.</summary>
    private void Teeth()
    {
        uint jaw = (uint)a["Jaw"];
        int count = detail >= 3 ? 8 : 5;
        float size = _r.Teeth, from = _r.HeadSize * 0.45f, to = MouthEnd, lip = a.Mouth.Height;
        while (LipWidth(to) < _r.MuzzleThickness * _r.MuzzleTaper * _r.SnoutWidth * 0.45f && to > from) to -= 0.004f;
        for (int i = 0; i < count * 2 - 1; i++)
        {
            bool upper = i % 2 == 0;
            if (!upper && detail < 3) continue;
            float ahead = Mix(to, from, i / (count * 2 - 2f)), wide = LipWidth(ahead);
            // Longest near the front and again half-way back.
            float length = size * (0.62f + 0.38f * MathF.Abs(MathF.Cos(i * 0.62f + 0.4f)));
            float down = upper ? -1 : 1;
            var root = a.HeadPoint(wide * (upper ? 0.96f : 0.92f), lip - down * length * 0.30f, ahead);
            Tube([new(root, a.HeadForward * length * 0.28f * down, Vector3.UnitX * length * 0.24f, upper ? _head : jaw, Whole)], 3, (_, _) => Ivory * 0.85f,
                root + a.HeadUp * down * length * 1.25f + Vector3.UnitX * length * 0.22f, Ivory, upper ? _head : jaw, Whole);
        }
    }
    private static readonly Vector3 Ivory = new(0.80f, 0.74f, 0.58f);

    /// <summary>Lies in the mouth. Its two bones stretch it when it shoots out.</summary>
    private void Tongue()
    {
        uint root = (uint)a["Tongue"], tip = (uint)a["TongueTip"];
        Vector3 from = a[(int)root], to = a[(int)tip];
        if (a.Lure) { Lure(from, root, tip); return; }
        float wide = MathF.Max(0.006f, MathF.Min(_r.MuzzleThickness * _r.SnoutWidth * 0.42f, _r.HeadSize * 0.32f)), lift = -0.002f;
        bool club = _r.Attack == AttackKind.Tongue;
        if (_r.TongueForked) wide *= 0.45f;
        // Flat: thinner than the slit it rests in, except a chameleon's.
        float thin = club ? wide * 0.4f : 0.0016f;
        var up = a.HeadUp;
        from += up * lift; to += up * lift;
        var list = new List<Ring> { new(from, Vector3.UnitX * wide, up * thin, root, Whole), new(to, Vector3.UnitX * wide * (club ? 0.7f : 0.85f), up * thin, tip, Whole) };
        if (club) list.Add(new(to + a.HeadForward * wide * 0.9f, Vector3.UnitX * wide * 1.0f, up * wide * 0.5f, tip, Whole));
        if (!_r.TongueForked) { Tube(list, 4, (s, _) => coat.Tongue * (s == 0 ? 0.6f : 1), to + a.HeadForward * wide * (club ? 1.8f : 1.1f), coat.Tongue, tip, Whole); return; }
        Tube(list, 4, (_, _) => coat.Tongue, to + a.HeadForward * wide * 0.8f, coat.Tongue, tip, Whole);
        foreach (int side in new[] { 1, -1 })
            Tube([new(to + Vector3.UnitX * side * wide * 0.45f, Vector3.UnitX * wide * 0.45f, up * thin, tip, Whole)], 3, (_, _) => coat.Tongue, to + Vector3.UnitX * side * wide * 1.6f + a.HeadForward * wide * 3.4f, coat.Tongue, tip, Whole);
    }

    private void Nostril()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper;
        var direction = Vector3.Normalize(a.HeadUp * (0.45f + 0.5f * _r.EyesHigh) + Vector3.UnitX * 0.8f + a.HeadForward * 0.4f);
        var at = Surface(a.HeadPoint(tip * 0.12f, a.Mouth.Height + tip * 0.95f, MouthEnd - tip * 1.05f), direction);
        var n = field.Normal(at);
        var across = Geo.SafeNormalize(Vector3.Cross(a.HeadUp, n), Vector3.UnitX);
        float size = tip * 0.17f;
        Tube([new(at - n * size * 0.4f, across * size * 1.3f, Vector3.Cross(n, across) * size, _head, Whole)], 4, (_, _) => new Vector3(0.01f), at + n * size * 0.15f, new Vector3(0.006f), _head, Whole);
    }

    /// <summary>A lizard's ear is a dark round skin; an iguana wears a big pale scale below it.</summary>
    private void EarDrum()
    {
        float hs = _r.HeadSize;
        bool shield = _r.Dewlap > 0.1f;
        var at = Surface(a.HeadPoint(0, hs * (shield ? -0.55f : 0.02f), -hs * (shield ? 0.55f : a.Frog ? 0.40f : 0.62f)), Vector3.UnitX);
        var n = field.Normal(at);
        var up = Geo.SafeNormalize(a.HeadUp - n * Vector3.Dot(a.HeadUp, n), Vector3.UnitY);
        float size = hs * (shield ? 0.24f : a.Frog ? 0.20f : 0.13f);
        var color = shield ? Vector3.Lerp(coat.Plain, Vector3.One, 0.35f) : coat.Plain * (a.Frog ? 0.62f : 0.35f);
        Tube([new(at - n * size * 0.15f, Vector3.Cross(up, n) * size, up * size, _head, Whole)], shield ? 7 : 5, (_, _) => color * 0.8f, at + n * size * (shield ? 0.28f : 0.1f), color, _head, Whole);
    }

    /// <summary>Lies folded back along the roof of the mouth. Its bone swings it down and ahead.</summary>
    private void PoisonFang()
    {
        uint bone = (uint)a["Fangs"];
        float size = _r.Fangs, wide = MathF.Max(0.004f, LipWidth(a.FangsAhead) * 0.62f), thick = MathF.Max(0.005f, size * 0.11f);
        var root = a.HeadPoint(wide, a.Mouth.Height + 0.006f + thick, a.FangsAhead); // hidden in the upper jaw
        Limb([root, root - a.HeadForward * size * 0.55f - a.HeadUp * size * 0.02f, root - a.HeadForward * size + a.HeadUp * size * 0.14f], thick, thick * 0.5f, 3, Ivory, Ivory, bone);
    }

    /// <summary>A string of hollow beads at the end of the tail.</summary>
    private void Rattle()
    {
        uint bone = (uint)a.Coils[^1];
        int beads = detail switch { 3 => 6, 2 => 4, _ => 1 };
        float thick = 0.045f * MathF.Sqrt(_r.Rattle), length = 0.24f * _r.Rattle;
        Vector3 from = a.CoilJoints[^1] + Vector3.UnitZ * 0.02f, back = -Vector3.UnitZ;
        from.Y = MathF.Max(from.Y, thick * 1.05f);
        var list = new List<Ring>();
        for (int i = 0; i < beads; i++)
        {
            float t = i / (float)beads, size = thick * (1 - 0.35f * t);
            if (detail >= 2) list.Add(At(t, size * 0.62f));
            list.Add(At(t + 0.5f / beads, size));
        }
        Tube(list, detail >= 3 ? 6 : 4, (s, _) => coat.Horn * (detail >= 2 && s % 2 == 0 ? 0.55f : 1), from + back * length, coat.Horn * 0.8f, bone, Whole);

        Ring At(float t, float size) => new(from + back * length * t, Vector3.UnitX * size * 0.7f, Vector3.Cross(back, Vector3.UnitX) * size, bone, Whole);
    }

    // ---------------------------------------------------------------- armour

    /// <summary>Low keeled plates in rows along the back, running into a comb on the tail: two rows that become one.</summary>
    private void Scutes()
    {
        int rows = detail >= 3 ? _r.ScuteRows : 2, along = detail switch { 3 => 11, 2 => 7, _ => 4 };
        float size = _r.Scutes * 0.05f, reach = _r.ChestWidth * 0.30f;
        var dark = coat.Spike;
        for (int row = 0; row < rows; row++)
        {
            float x = rows == 1 ? 0 : (row / (rows - 1f) * 2 - 1) * reach;
            for (int i = 0; i < along; i++)
            {
                float u = (i + 0.5f + (row % 2) * 0.3f) / along, z = Mix(a.HipZ - 0.02f, a.ShoulderZ + 0.04f, u), narrow = 0.72f + 0.35f * MathF.Sin(MathF.PI * u);
                var p = Surface(new(0, Mix(a.HipMiddle.Y, a.ChestMiddle.Y, u), z), Vector3.Normalize(new Vector3(x * narrow, _r.ChestDepth * 0.5f, 0)));
                // A dinosaur's armour lies low and broad, one big plate after a small one.
                float broad = !a.Dino ? 0 : (row + i) % 2 == 0 ? 1.25f : 0.85f;
                Keel(p, field.Normal(p), Vector3.UnitZ, a.Dino ? size * 0.55f * broad : size, (a.ShoulderZ - a.HipZ) / along * (a.Dino ? 0.42f * broad : 0.46f), reach / Math.Max(1, rows - 1) * (a.Dino ? 0.80f * broad : 0.78f));
            }
        }
        int comb = detail switch { 3 => 15, 2 => 9, _ => 6 };
        for (int i = 0; i < comb; i++)
        {
            float t = 0.03f + 0.94f * i / comb;
            bool pair = t < 0.50f;
            var axis = Vector3.Normalize(a.TailPoint(t - 0.02f) - a.TailPoint(t + 0.02f));
            var up = Vector3.Normalize(Vector3.Cross(axis, Vector3.UnitX));
            float high = size * (0.8f + 1.0f * MathF.Sin(MathF.PI * MathF.Pow(t, 0.75f))) * (1.1f - 0.4f * t), length = _r.TailLength / comb * 0.52f;
            foreach (int side in pair ? new[] { 1, -1 } : [0])
            {
                var direction = Vector3.Normalize(up + Vector3.UnitX * side * Mix(0.75f, 0.35f, t * 2));
                var p = Surface(a.TailPoint(t), direction);
                Keel(p, direction, axis, high, length, MathF.Max(0.006f, high * 0.22f));
            }
        }

        // A four-sided pyramid whose ridge leans back.
        void Keel(Vector3 at, Vector3 up, Vector3 ahead, float high, float length, float wide)
        {
            ahead = Vector3.Normalize(ahead - up * Vector3.Dot(ahead, up));
            var side = Vector3.Cross(up, ahead);
            var (joints, weights) = SkinAt(at);
            var foot = at - up * high * 0.25f;
            Tube([new(foot, ahead * length, side * wide, joints, weights)], 4, (_, _) => dark * 0.75f, at + up * high - ahead * length * 0.55f, dark, joints, weights);
        }
    }

    /// <summary>Bone shares of the skin at any point of either side.</summary>
    private (uint, Vector4) SkinAt(Vector3 at)
    {
        Span<float> bones = stackalloc float[a.Bones.Count], parts = stackalloc float[Enum.GetValues<Part>().Length];
        field.Describe(at with { X = MathF.Abs(at.X) }, bones, parts);
        if (at.X < 0) for (int b = 0; b < bones.Length; b++) if (Opposite(b) is var o && o > b) (bones[b], bones[o]) = (bones[o], bones[b]);
        return Animal.Strongest(bones);
    }

    /// <summary>Cones all over the back and the tail.</summary>
    private void Thorns()
    {
        int count = detail switch { 3 => 46, 2 => 24, _ => 10 };
        for (int i = 0; i < count; i++)
        {
            var rng = new Rng(Rng.Key(_r.Seed, 4100 + i));
            // Evenly along the body, from the neck to well down the tail; by the golden angle around it.
            float u = Mix(1.55f, -0.62f, (i + 0.3f + 0.4f * rng.Value()) / count), around = 0.12f + 1.35f * (i * 0.618034f % 1);
            var (inside, up) = Core(u);
            var (sin, cos) = MathF.SinCos(around);
            Thorn(Surface(inside, Vector3.Normalize(up * cos + Vector3.UnitX * sin * 1.3f)), _r.Thorns * (0.7f + 0.5f * rng.Value()) * (u < 0 ? 1 + 0.7f * u : 1), 0.25f);
        }
    }

    /// <summary>A row of spines where back and belly meet, and a beard of them behind the jaw.</summary>
    private void Fringe()
    {
        int count = detail switch { 3 => 14, 2 => 8, _ => 4 };
        for (int i = 0; i < count; i++)
        {
            float u = (i + 0.5f) / count;
            Thorn(Surface(Core(u).Inside, Vector3.Normalize(new Vector3(1, -0.12f, 0))), _r.Fringe * (0.7f + 0.45f * MathF.Sin(MathF.PI * u)), 0.7f);
        }
        int beard = detail switch { 3 => 7, 2 => 4, _ => 2 };
        for (int i = 0; i < beard; i++)
        {
            float angle = Mix(1.2f, 2.95f, (i + 0.5f) / beard);
            var (sin, cos) = MathF.SinCos(angle);
            Thorn(Surface(a.HeadPoint(0, -_r.HeadSize * 0.1f, -_r.HeadSize * 0.65f), Vector3.Normalize(Vector3.UnitX * sin + a.HeadUp * cos)), _r.Fringe * 1.15f, 0.9f);
        }
    }

    private void Thorn(Vector3 at, float size, float lean)
    {
        var up = Geo.SafeNormalize(field.Normal(at) - Vector3.UnitZ * lean, Vector3.UnitY);
        var (n, b) = Geo.Frame(up);
        var (joints, weights) = SkinAt(at);
        Tube([new(at - up * size * 0.25f, n * size * 0.26f, b * size * 0.26f, joints, weights)], 3, (_, _) => coat.Spike * 0.7f, at + up * size, coat.Spike, joints, weights);
    }

    /// <summary>A skin between ribs behind the head. It is built folded along the neck; the ribs' bones spread it.</summary>
    private void Frill()
    {
        float length = _r.Frill;
        const int ribs = Anatomy.FrillRibs;
        foreach (bool front in new[] { true, false })
        {
            var mark = mesh.Mark;
            for (int i = 0; i < ribs; i++)
            {
                var (at, folded, open) = a.FrillRib(i);
                var n = Vector3.Normalize(open - folded * Vector3.Dot(open, folded)) * (front ? 1 : -1);
                uint bone = (uint)a[$"Frill{i + 1}L"];
                float reach = length * (i == ribs - 1 ? 0.85f : 1);
                var color = Vector3.Lerp(coat.Frill, coat.Plain, front ? 0.3f : 0.8f);
                mesh.Add(new(at, n, Vector3.Lerp(coat.Plain, color, 0.4f), bone, Whole));
                mesh.Add(new(at + folded * reach * 0.6f, n, color, bone, Whole));
                mesh.Add(new(at + folded * reach, n, color * 0.55f, bone, Whole));
                if (i + 1 == ribs) continue;
                // The edge dips between two ribs.
                var (at2, folded2, open2) = a.FrillRib(i + 1);
                uint next = (uint)a[$"Frill{i + 2}L"];
                mesh.Add(new((at + folded * reach * 0.97f + at2 + folded2 * reach * 0.97f) / 2, n, color * 0.7f, bone | next << 8, new(0.5f, 0.5f, 0, 0)));
            }
            for (int i = 0; i + 1 < ribs; i++)
            {
                int p = mark.Points + i * 4, q = p + 4;
                Face(p, p + 1, q + 1); Face(p, q + 1, q); Face(p + 1, p + 2, p + 3); Face(p + 1, p + 3, q + 1); Face(p + 3, q + 2, q + 1);
            }
            void Face(int x, int y, int z) { if (front) mesh.Triangle(x, z, y); else mesh.Triangle(x, y, z); }
        }
    }

    // ---------------------------------------------------------------- toes

    /// <summary>Long separate toes, spread like a fan, the fourth of the hind foot the longest.</summary>
    private void Fingers(Leg leg)
    {
        int toes = detail switch { 3 => _r.Toes, 2 => Math.Min(_r.Toes, 4), _ => 2 };
        float fs = _r.FootSize, length = fs * 1.9f * _r.ToeLength * (leg.Front ? 0.85f : 1.1f), thick = MathF.Max(0.0075f, fs * 0.20f);
        Vector3 knuckles = a[leg.Foot], pointing = Vector3.Normalize((knuckles - a[leg.Shank]) with { Y = 0 }), side = new(pointing.Z, 0, -pointing.X); // outwards on the left
        uint bone = (uint)leg.Foot;
        Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
        parts[(int)Part.Foot] = 1;
        var skin = coat.Pattern(knuckles, Vector3.Normalize(new Vector3(0.3f, 1, 0.2f)), parts, inside: false);
        bool pincer = _r.Toes == 2;
        if (a.Frog && leg.Front) toes = Math.Min(toes, 4);
        var web = new List<(Vector3, Vector3, Vector3)>();
        for (int i = 0; i < toes; i++)
        {
            float t = toes == 1 ? 0.5f : i / (toes - 1f); // from the inner toe outwards
            var (sin, cos) = MathF.SinCos(pincer ? (t - 0.5f) * 1.5f : Mix(-0.75f, 0.85f, t));
            var direction = pointing * cos + side * sin;
            float reach = length * (pincer ? 1 : 0.62f + 0.42f * MathF.Sin(MathF.PI * MathF.Pow(t * 0.85f + 0.08f, leg.Front ? 1 : 1.6f)));
            var root = knuckles + side * fs * 0.42f * (t * 2 - 1) * 0.9f - pointing * fs * 0.1f;
            var middle = root + direction * reach * 0.5f; middle.Y = MathF.Max(knuckles.Y, thick) + thick * 0.35f;
            var end = root + direction * reach; end.Y = thick * 0.7f;
            web.Add((root, middle, end));
            var list = new List<Ring> { Ring(root, 1.15f), Ring(middle, 0.95f) };
            if (_r.ToePads > 0.05f && detail >= 3)
            {
                // A flat round disc instead of a claw.
                float pad = thick * (1 + 1.3f * _r.ToePads);
                list.Add(Ring(end - direction * pad * 0.9f, 0.8f));
                list.Add(new(end, side * pad, Vector3.UnitY * thick * 0.55f, bone, Whole));
                Tube(list, 4, (s, _) => skin * (s == 3 ? 1.15f : 1), end + direction * pad, skin, bone, Whole);
                continue;
            }
            float claw = MathF.Max(thick, _r.Claws);
            list.Add(Ring(end - direction * thick, 0.72f));
            Tube(detail >= 3 ? list : [list[0], list[2]], 3, (_, _) => skin, _r.Claws > 0.012f ? end : end + Vector3.UnitY * -thick * 0.4f, _r.Claws > 0.012f ? skin * 0.8f : coat.Horn, bone, Whole);
            if (_r.Claws > 0.012f && detail >= 3)
            {
                var from = end - direction * thick * 0.8f + Vector3.UnitY * thick * 0.35f;
                Tube([new(from, side * thick * 0.6f, Vector3.Normalize(Vector3.UnitY + direction * 0.4f) * thick * 0.7f, bone, Whole)], 3, (_, _) => coat.Horn, (from + direction * claw) with { Y = 0.003f }, coat.Horn * 0.7f, bone, Whole);
            }

            Ring Ring(Vector3 at, float by) => new(at, side * thick * by, Vector3.UnitY * thick * by * 0.9f, bone, Whole);
        }
        if (_r.Webbed > 0.05f && (!leg.Front || a.Turtle) && toes > 2) Web(web, skin, bone);
    }
}
