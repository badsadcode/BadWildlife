using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Beak, comb, wattles, wings, tail feathers and scaly legs.</summary>
internal sealed partial class Features
{
    private void BuildBird()
    {
        uint tail = (uint)a["Tail1"];
        Beak();
        Comb();
        if (_r.Snood > 0.02f && detail >= 1) Snood();
        TailFeathers(tail);
        var left = mesh.Mark;
        if (detail >= 1) Eye();
        if (_r.Wattles > 0.02f && detail >= 1) Wattle();
        if (_r.Sickles > 0.02f && !scant) Sickles(tail);
        if (_r.AntlerSize > 0.05f) Antler();
        if (_r.HornLength > 0.02f) Horn();
        if (_r.FaceDisc > 0.05f) FaceDisc();
        if (_r.EarTufts > 0.05f) EarTuft();
        if (_r.Frown > 0.05f && detail >= 2) Frown();
        Wing();
        BirdLeg(a.Legs.First(l => l.Left));
        mesh.Mirror(left, Opposite);
    }

    private void Beak()
    {
        Vector3 forward = Vector3.Normalize(a.Nose - (a.Skull + a.HeadForward * _r.HeadSize * 0.6f - a.HeadUp * _r.HeadSize * 0.12f)), up = Vector3.Cross(forward, Vector3.UnitX);
        float thick = _r.MuzzleThickness, bill = _r.Bill, wide = thick * _r.MuzzleTaper;
        var root = a.Nose - forward * (_r.MuzzleLength + _r.HeadSize * 0.15f);
        float length = Vector3.Distance(root, a.Nose);
        if (a.Find("Jaw") is >= 0 and var jaw && detail >= 1)
        {
            // Two halves that open; the lower one is shorter and tucked under the upper.
            int around = detail switch { 3 => 5, 2 => 4, _ => 3 };
            Tube([At(0, 1, 0.72f, 0.28f), At(0.5f, 0.80f, 0.62f, 0.30f)], around, (_, _) => coat.Beak, a.Nose, coat.Beak * 0.8f, _head, Whole);
            Tube([At(0, 0.85f, 0.45f, -0.42f) with { Joints = (uint)jaw }], around, (_, _) => coat.Beak * 0.8f, root + forward * length * 0.86f - up * thick * 0.22f, coat.Beak * 0.75f, (uint)jaw, Whole);
            return;
        }
        if (_r.Hook > 0.05f && detail >= 1)
        {
            // The upper half arches over and ends in a point below the lower one.
            float hook = _r.Hook;
            var arch = new List<Ring> { At(0, 1, 1, 0), At(0.48f, 0.90f, 0.90f + 0.12f * hook, 0.12f + 0.05f * hook) };
            if (detail >= 2) arch.Add(At(0.84f, 0.55f, 0.62f + 0.10f * hook, 0.02f - 0.25f * hook));
            Tube(arch, detail switch { 3 => 6, 2 => 5, _ => 4 }, (s, _) => s == 0 ? coat.Beak : coat.BeakTip(s / 2f * 0.7f), a.Nose - up * thick * 1.4f * hook - forward * length * 0.10f * hook, coat.BeakTip(1), _head, Whole);
            return;
        }
        var rings = new List<Ring> { At(0, 1, 1, 0) };
        if (detail >= 1) rings.Add(At(0.5f, Mix(0.80f, 1.15f), Mix(0.80f, 0.42f), Mix(0.10f, -0.05f)));
        if (detail >= 2 && bill > 0.3f || detail == 0 && bill > 0.5f) rings.Add(At(0.86f, Mix(0.4f, 1.25f), Mix(0.45f, 0.24f), 0));
        Tube(rings, detail switch { 3 => 6, 2 => 5, 1 => 4, _ => 3 }, (_, k) => coat.Beak * (detail >= 2 && k > 3 ? 0.8f : 1), a.Nose, coat.Beak * (bill > 0.5f ? 1 : 0.8f), _head, Whole);

        float Mix(float pointed, float flat) => pointed + (flat - pointed) * bill;
        Ring At(float t, float width, float height, float lift) => new(root + forward * length * t + up * thick * lift, Vector3.UnitX * wide * width, -Vector3.Cross(Vector3.UnitX, forward) * thick * height, _head, Whole);
    }

    /// <summary>An owl's flat face: a shallow dish around each eye, meeting in a ridge above the beak.</summary>
    private void FaceDisc()
    {
        float hs = _r.HeadSize, wide = hs * 0.68f * _r.FaceDisc;
        var (at, normal) = EyePlace();
        normal = Vector3.Normalize(normal + a.HeadForward * 0.5f - a.HeadUp * 0.25f);
        at -= a.HeadUp * hs * 0.10f;
        Vector3 right = Vector3.Normalize(Vector3.Cross(a.HeadUp, normal)), up = Vector3.Cross(normal, right);
        var rings = new List<Ring> { new(at - normal * hs * (detail >= 2 ? 0.20f : 0.02f), right * wide, up * wide * 1.12f, _head, Whole) };
        if (detail >= 2) rings.Add(new(at + normal * hs * 0.02f, right * wide * 0.84f, up * wide * 0.95f, _head, Whole));
        Tube(rings, detail switch { 3 => 10, 2 => 7, 1 => 5, _ => 4 }, (s, _) => s == 0 && detail >= 2 ? coat.Speckle : coat.Face, at + normal * hs * 0.08f, coat.Face * 0.85f, _head, Whole);
    }

    /// <summary>Two feathers that stand up like ears.</summary>
    private void EarTuft()
    {
        float hs = _r.HeadSize, size = hs * 1.15f * _r.EarTufts;
        var direction = Vector3.Normalize(a.HeadUp + Vector3.UnitX * 0.70f - a.HeadForward * 0.35f);
        var root = Surface(a.Skull, Vector3.Normalize(a.HeadUp + Vector3.UnitX * 0.75f + a.HeadForward * 0.25f)) - direction * hs * 0.18f;
        var across = Vector3.Normalize(Vector3.Cross(direction, a.HeadForward));
        var rings = new List<Ring> { new(root, across * hs * 0.30f, Vector3.Cross(direction, across) * hs * 0.12f, _head, Whole) };
        if (detail >= 2) rings.Add(new(root + direction * size * 0.62f, across * hs * 0.20f, Vector3.Cross(direction, across) * hs * 0.07f, _head, Whole));
        Tube(rings, detail >= 2 ? 4 : 3, (s, _) => s == 0 ? coat.Head : coat.Speckle, root + direction * size, coat.Speckle, _head, Whole);
    }

    /// <summary>The ridge over an eagle's eye that makes it look cross.</summary>
    private void Frown()
    {
        float size = _r.EyeSize * (0.6f + 0.4f * _r.Frown);
        var (at, normal) = EyePlace();
        Vector3 back = Vector3.Normalize(Vector3.Cross(a.HeadUp, normal)), up = Vector3.Cross(normal, back);
        Limb([at + up * size * 0.55f - back * size * 1.7f - normal * size * 0.3f, at + up * size * 0.95f - back * size * 0.5f + normal * size * 0.45f, at + up * size * 1.35f + back * size * 2.0f - normal * size * 0.4f], size * 0.42f, size * 0.40f, 4, coat.Head * 0.82f, coat.Head * 0.82f);
    }

    /// <summary>A row of flat spikes from the beak to the back of the skull, tallest in the middle.</summary>
    private void Comb()
    {
        if (_r.Comb < 0.05f) return;
        int spikes = detail switch { 3 => 5, 2 => 4, 1 => 2, _ => 1 };
        float hs = _r.HeadSize, height = hs * 1.25f * _r.Comb, reach = hs * 2.1f;
        for (int i = 0; i < spikes; i++)
        {
            float t = (i + 0.5f) / spikes;
            var direction = a.HeadForward * (0.75f - 1.6f * t) + a.HeadUp * MathF.Sqrt(MathF.Max(0.1f, 1 - (0.75f - 1.6f * t) * (0.75f - 1.6f * t)));
            var at = Surface(a.Skull, Vector3.Normalize(direction));
            float tall = height * (0.55f + 0.45f * MathF.Sin(MathF.PI * (0.15f + 0.8f * t)));
            var up = Vector3.Normalize(a.HeadUp * 1.2f + direction * 0.4f - a.HeadForward * 0.45f * t);
            var along = Vector3.Cross(Vector3.UnitX, up);
            float half = reach / spikes * 0.62f, thin = MathF.Max(0.008f, hs * 0.13f);
            var list = new List<Ring> { new(at - up * hs * 0.25f, along * half, Vector3.UnitX * thin, _head, Whole) };
            if (detail >= 2) list.Add(new(at + up * tall * 0.45f, along * half * 0.95f, Vector3.UnitX * thin, _head, Whole));
            Tube(list, 4, (_, _) => coat.Comb, at + up * tall - a.HeadForward * half * 0.4f, coat.Comb, _head, Whole);
        }
    }

    private void Wattle()
    {
        uint bone = a.Find("Jaw") is >= 0 and var jaw ? (uint)jaw : _head; // they hang from the jaw
        float hs = _r.HeadSize, size = hs * 0.95f * _r.Wattles;
        var at = a.Skull + a.HeadForward * hs * 0.72f - a.HeadUp * hs * 0.42f + Vector3.UnitX * hs * 0.24f;
        var down = -Vector3.UnitY;
        var list = new List<Ring> { new(at, Vector3.UnitX * hs * 0.12f, Vector3.UnitZ * size * 0.25f, bone, Whole), new(at + down * size * 0.75f, Vector3.UnitX * hs * 0.15f, Vector3.UnitZ * size * 0.38f, bone, Whole) };
        Tube(list, 4, (_, _) => coat.Comb, at + down * size * 1.15f, coat.Comb, bone, Whole);
    }

    /// <summary>Hangs over the beak and down one side of it.</summary>
    private void Snood()
    {
        float hs = _r.HeadSize, size = hs * (0.8f + 1.6f * _r.Snood);
        var root = Surface(a.Skull, Vector3.Normalize(a.HeadForward + a.HeadUp * 0.45f)) - a.HeadForward * hs * 0.1f;
        var over = root + a.HeadForward * hs * 0.45f + a.HeadUp * hs * 0.12f + Vector3.UnitX * hs * 0.15f;
        Limb([root, over, over + Vector3.UnitX * (_r.MuzzleThickness * _r.MuzzleTaper + hs * 0.05f) - Vector3.UnitY * size * 0.5f, over + Vector3.UnitX * (_r.MuzzleThickness * _r.MuzzleTaper) - Vector3.UnitY * size], hs * 0.17f, hs * 0.13f, 4, coat.Comb, coat.Comb);
    }

    /// <summary>Flat feathers side by side: a fan, or folded up along the middle into a tent.</summary>
    private void TailFeathers(uint bone)
    {
        float spread = _r.TailFan * MathF.PI / 180, length = _r.TailLength;
        int most = Math.Clamp((int)(4 + _r.TailFan / 19), 5, 15), count = detail switch { 3 => most, 2 => most * 2 / 3 | 1, 1 => most / 2 | 1, _ => scant ? (_r.TailFan > 120 ? 3 : 1) : _r.TailFan > 120 ? 5 : 3 };
        var axis = a.TailDirection;
        var up = Vector3.Normalize(Vector3.Cross(axis, Vector3.UnitX));
        var root = a.TailRoot - axis * _r.ChestDepth * 0.05f;
        bool band = _r.TailTip > 0.02f && detail >= 1;
        for (int i = 0; i < count; i++)
        {
            float s = count == 1 ? 0 : 2f * i / (count - 1) - 1, angle = s * spread / 2, side = MathF.Sign(angle);
            var aside = Vector3.Normalize(Vector3.UnitX * side * (1 - 0.8f * _r.TailTent) - up * _r.TailTent + Vector3.UnitX * 1e-4f);
            var direction = Vector3.Normalize(axis * MathF.Cos(angle) + aside * MathF.Abs(MathF.Sin(angle)));
            var across = side == 0 ? Vector3.UnitX * (1 - 0.7f * _r.TailTent) + up * 0.001f : Vector3.Normalize(aside - direction * Vector3.Dot(aside, direction)) * side;
            // The feathers overlap like cards; neighbours sit a hair above each other.
            var face = Geo.SafeNormalize(Vector3.Cross(direction, across), up);
            float reach = length * (1 - 0.18f * s * s * (1 - _r.TailFan / 300));
            float half = MathF.Max(_r.ChestDepth * 0.07f, reach * spread / count * 0.62f), thin = MathF.Max(0.004f, length * 0.012f);
            var from = root + Vector3.UnitX * side * MathF.Abs(s) * _r.ChestWidth * 0.10f + up * thin * 1.5f * (i % 2);
            var rings = new List<Ring> { new(from, across * half * 0.45f, face * thin * 2, bone, Whole) };
            float edge = 1 - _r.TailTip;
            if (band) { rings.Add(Ring(edge - 0.01f)); rings.Add(Ring(edge + 0.01f)); }
            if (!band && !scant) rings.Add(Ring(0.86f));
            int cut = band ? 2 : 99;
            Tube(rings, detail >= 1 ? 4 : 3, (n, _) => n == 0 ? coat.TailFeather * 0.7f : n >= cut ? coat.TailTip : coat.TailFeather, from + direction * reach, _r.TailTip > 0.02f ? coat.TailTip : coat.TailFeather, bone, Whole);

            Ring Ring(float t) => new(from + direction * reach * t, across * half * (0.45f + 0.55f * MathF.Min(1, t * 1.25f)) * (t > 0.9f ? 0.8f : 1), face * thin, bone, Whole);
        }
    }

    /// <summary>A rooster's long feathers rise from the tail, arch over and hang down behind it.</summary>
    private void Sickles(uint bone)
    {
        int count = detail switch { 3 => 3, 2 => 3, 1 => 2, _ => 1 }, parts = detail switch { 3 => 5, 2 => 4, _ => 3 };
        for (int i = 0; i < count; i++)
        {
            float size = _r.Sickles * (1 - 0.16f * i), rise = 1.45f - 0.30f * i, bend = 3.3f - 0.25f * i;
            var at = a.TailRoot + new Vector3(_r.ChestWidth * (0.04f + 0.05f * i), 0.02f - 0.02f * i, 0.03f);
            var rings = new List<Ring>();
            for (int k = 0; k < parts; k++)
            {
                float t = k / (float)parts, angle = rise - bend * MathF.Pow(t, 1.5f);
                var direction = new Vector3(0.10f + 0.06f * i, MathF.Sin(angle), -MathF.Cos(angle));
                direction = Vector3.Normalize(direction);
                float half = size * 0.105f * (0.45f + 0.75f * MathF.Sin(MathF.PI * MathF.Min(1, 0.15f + t * 0.9f)));
                var over = Vector3.Normalize(Vector3.Cross(direction, Vector3.UnitX));
                rings.Add(new Ring(at, over * half, Vector3.Cross(direction, over) * size * 0.016f, bone, Whole));
                at += direction * size / parts;
            }
            var color = coat.TailFeather * (1 + 0.25f * (i % 2));
            Tube(rings, 3, (_, _) => color, at, color, bone, Whole);
        }
    }

    /// <summary>The folded wing: a leaf that lies on the flank and stands free behind it.</summary>
    private void Wing()
    {
        uint bone = (uint)a["WingL"], hand = (uint)Math.Max(a.Find("HandL"), 0);
        var (center, ahead, above) = a.Trunk;
        float length = _r.WingLength, depth = _r.WingDepth, body = _r.BodyLength;
        var start = center + ahead * body * 0.38f + above * _r.ChestDepth * 0.08f;
        var back = Vector3.Normalize(-ahead + above * 0.04f);
        float edge = 1 - _r.WingTip * 0.75f, bar = _r.WingBar * 0.22f;
        // Two rings at every change of colour keep it sharp.
        var stops = new List<(float T, Vector3 Color)>();
        foreach (float t in detail switch { 3 => new[] { 0f, 0.14f, 0.36f, 0.60f, 0.84f }, 2 => [0f, 0.2f, 0.55f, 0.85f], 1 => [0f, 0.4f, 0.8f], _ => scant ? [0.25f] : [0.05f, 0.45f] }) stops.Add((t, Color(t)));
        if (detail >= 1 && _r.WingTip > 0.02f) { stops.Add((edge - 0.006f, bar > 0.01f ? coat.WingBar : coat.Wing)); stops.Add((edge + 0.006f, coat.WingTip)); }
        if (detail >= 1 && bar > 0.01f) { stops.Add((edge - bar - 0.006f, coat.Wing)); stops.Add((edge - bar + 0.006f, coat.WingBar)); }
        stops.Sort((x, y) => x.T.CompareTo(y.T));
        float proud = detail switch { 3 => 0.034f, 2 => 0.055f, _ => 0.085f }; // the body has fewer corners too, and must not poke through
        var rings = new List<Ring>();
        float last = 0;
        foreach (var (t, _) in stops)
        {
            float wide = depth / 2 * MathF.Min(0.30f + 3.2f * t, 1) * (1 - 0.80f * MathF.Pow(MathF.Max(0, t - 0.25f) / 0.75f, 1.5f));
            var middle = start + back * length * t;
            Vector3 top = Side(middle + above * wide), low = Side(middle - above * wide), flank = Side(middle);
            last = flank.X;
            var c = (top + low) / 2;
            rings.Add(new Ring(c, (top - low) / 2, Vector3.UnitX * (MathF.Max(0, flank.X - c.X) * (detail == 1 ? 1.08f : 1.17f) + proud), Joints(bone, hand, t), Weights(t)));
        }
        var tip = Side(start + back * length) + Vector3.UnitX * 0.004f;
        Tube(rings, detail switch { 3 => 6, 2 => 6, 1 => 4, _ => 3 }, (s, k) => stops[s].Color * (detail >= 2 && k is 2 or 3 ? 0.86f : 1), tip, _r.WingTip > 0.02f ? coat.WingTip : coat.Wing, Joints(bone, hand, 1), Weights(1), front => front < 0 ? 0.25f : 1);

        if (a.Find("QuillsL") is >= 0 and var quills && !scant) Quills((uint)quills, (uint)a["HandQuillsL"]);

        // The inner half stretches when the wing opens, so its skin passes slowly from one bone to the other. A chick's stub has one bone.
        float Outer(float t) => hand == 0 ? 0 : Math.Clamp((t - 0.12f) / 0.40f, 0, 1);
        uint Joints(uint inner, uint outer, float t) => Outer(t) switch { <= 0 => inner, >= 1 => outer, _ => inner | outer << 8 };
        Vector4 Weights(float t) => Outer(t) is > 0 and < 1 and var s ? new(1 - s, s, 0, 0) : Whole;

        // Flight feathers: a thin sheet with a saw edge that lies hidden inside the folded wing, one tooth for each feather.
        void Quills(uint own, uint outer)
        {
            int count = detail switch { 3 => 7, 2 => 5, 1 => 3, _ => 2 };
            float first = stops[0].T + 0.06f, end = stops[^1].T, low = detail == 0 ? -0.42f : -0.80f; // a three-sided wing is narrower below
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                for (int i = 0; i < count; i++)
                {
                    float t0 = first + (end - first) * i / count, t1 = first + (end - first) * (i + 1) / count;
                    var color = Color((t0 + t1) / 2) * (i % 2 == 0 ? 0.94f : 0.82f);
                    int p = Point(t0, low), q = Point(t1, low), tip = Point(t1, 0.80f), dent = Point(t0, 0.55f);
                    if (face > 0) { mesh.Triangle(p, q, tip); mesh.Triangle(p, tip, dent); }
                    else { mesh.Triangle(p, tip, q); mesh.Triangle(p, dent, tip); }

                    int Point(float t, float d) => mesh.Add(new(Inside(t, d) + Vector3.UnitX * 0.003f * face, default, color, Joints(own, outer, t), Weights(t)));
                }
                mesh.SmoothNormals(mark.Points, mark.Indices);
            }
        }

        // Between the middle of the wing and its outer skin, but well inside: the sheet is flat where the skin curves.
        Vector3 Inside(float t, float d)
        {
            int k = 0;
            while (k < rings.Count - 2 && stops[k + 1].T < t) k++;
            float s = Math.Clamp((t - stops[k].T) / MathF.Max(stops[k + 1].T - stops[k].T, 1e-4f), 0, 1);
            return Vector3.Lerp(On(rings[k]), On(rings[k + 1]), s);
            Vector3 On(Ring r) => r.Center + r.Right * d + r.Up * MathF.Sqrt(1 - d * d) * 0.2f;
        }

        Vector3 Color(float t) => t > edge && _r.WingTip > 0.02f ? coat.WingTip : t > edge - bar && bar > 0.01f ? coat.WingBar : coat.Wing;
        // On the skin, or beside where the body has already ended.
        Vector3 Side(Vector3 p)
        {
            float x = field.Distance(p) < 0 ? Surface(p, Vector3.UnitX).X : 0;
            return p with { X = MathF.Max(x, last * 0.80f) };
        }
    }

    private void BirdLeg(Leg leg)
    {
        float thick = _r.LegThickness, toe = _r.FootSize * 1.5f;
        Vector3 knee = a[leg.Lower], ankle = a[leg.Shank], foot = a[leg.Foot];
        uint lower = (uint)leg.Lower, shank = (uint)leg.Shank, bone = (uint)leg.Foot;
        int sides = detail switch { 3 => 5, 2 => 4, _ => 3 };
        var down = Vector3.Normalize(foot - ankle);
        var right = Vector3.UnitX;
        var side = Vector3.Cross(down, right);
        var rings = new List<Ring> { new(Vector3.Lerp(knee, ankle, 0.72f), right * thick * 0.6f, side * thick * 0.6f, lower, Whole) };
        rings.Add(new(ankle, right * thick * 0.62f, side * thick * 0.66f, lower | shank << 8, new Vector4(0.5f, 0.5f, 0, 0)));
        if (detail >= 2) rings.Add(new(Vector3.Lerp(ankle, foot, 0.25f), right * thick * 0.46f, side * thick * 0.5f, shank, Whole));
        if (scant)
        {
            // Shank and foot in one, pointing at the toes.
            rings.RemoveAt(0);
            rings.Add(new(foot, right * thick, Vector3.UnitY * thick * 0.4f, bone, Whole));
            Tube(rings, 3, (_, _) => coat.Leg, leg.Toe, coat.Leg, bone, Whole);
            return;
        }
        rings.Add(new(foot + Vector3.UnitY * thick * 0.25f, right * thick * 0.48f, side * thick * 0.5f, shank | bone << 8, new Vector4(0.5f, 0.5f, 0, 0)));
        Tube(rings, sides, (s, _) => s == 0 ? coat.Leg * 0.8f : coat.Leg, foot - Vector3.UnitY * thick * 0.35f, coat.Leg, bone, Whole);

        var claw = Vector3.Lerp(coat.Leg, coat.Horn, 0.5f);
        if (_r.Webbed > 0.5f)
        {
            // One skin between the toes.
            var front = foot + Vector3.UnitZ * toe * 0.88f;
            Tube([Flat(foot - Vector3.UnitZ * thick * 0.3f, thick * 0.5f, thick * 0.45f), Flat(front, toe * 0.56f, thick * 0.12f)], 4, (_, _) => coat.Leg * 0.92f, front with { Y = 0.004f, Z = front.Z + toe * 0.16f }, coat.Leg, bone, Whole);
        }
        if (detail == 0 && _r.Webbed > 0.5f) return;
        for (int i = -1; i <= 1; i++)
        {
            if (detail == 0 && i == 0) continue;
            Toe(i * 0.52f, toe, thick * (0.42f + 0.22f * _r.Talons));
        }
        if (detail >= 1) Toe(MathF.PI - 0.25f, toe * (_r.Webbed > 0.5f ? 0.3f : 0.5f), thick * (0.36f + 0.20f * _r.Talons));

        Ring Flat(Vector3 at, float wide, float tall) => new(at with { Y = MathF.Max(tall, 0.004f) }, Vector3.UnitX * wide, Vector3.UnitY * tall, bone, Whole);

        void Toe(float angle, float length, float radius)
        {
            var (sin, cos) = MathF.SinCos(angle);
            var direction = new Vector3(sin, 0, cos);
            var across = new Vector3(cos, 0, -sin);
            var root = foot with { Y = radius * 1.05f };
            var list = new List<Ring> { new(root, across * radius, Vector3.UnitY * radius, bone, Whole) };
            if (_r.Talons > 0.1f && detail >= 2)
            {
                // Arched toes with a black hook at the end.
                var end = root + direction * length * 0.80f + Vector3.UnitY * radius * 0.35f;
                list.Add(new(root + direction * length * 0.45f + Vector3.UnitY * radius * 0.6f, across * radius * 0.9f, Vector3.UnitY * radius * 0.9f, bone, Whole));
                Tube(list, 3, (_, _) => coat.Leg, end + direction * radius * 0.6f, coat.Leg, bone, Whole);
                Tube([new(end - direction * radius * 0.5f + Vector3.UnitY * radius * 0.15f, across * radius * 0.7f, Vector3.UnitY * radius * 0.75f, bone, Whole)], 3, (_, _) => coat.Horn, (end + direction * length * (0.15f + 0.20f * _r.Talons)) with { Y = 0.003f }, coat.Horn, bone, Whole);
                return;
            }
            if (detail >= 3) list.Add(new(root + direction * length * 0.72f, across * radius * 0.8f, Vector3.UnitY * radius * 0.8f, bone, Whole));
            Tube(list, 3, (_, _) => coat.Leg, root + direction * length - Vector3.UnitY * radius * 0.8f, claw, bone, Whole);
        }
    }
}
