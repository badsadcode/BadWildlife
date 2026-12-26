using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What a swimmer has besides its flesh: fins, a jaw, gills, and the odd things that grow on some noses.</summary>
internal sealed partial class Features
{
    private Field? _closed;
    /// <summary>The body with its mouth shut and in one piece.</summary>
    private Field Closed() => _closed ??= a.Jawed ? FishFlesh.Build(a, closed: true) : field;

    private void BuildSwimmer()
    {
        if (a.Fish)
        {
            if (_r.DorsalFin > 0.01f) MiddleFin(_r.DorsalPlace, _r.DorsalBase, _r.DorsalFin, _r.DorsalFringe, 1);
            if (_r.SecondDorsal > 0.01f && detail >= 1) MiddleFin(MathF.Min(0.92f, MathF.Max(0.72f, _r.DorsalPlace + _r.DorsalBase / 2 + 0.03f)), MathF.Min(0.15f, _r.SecondDorsal * 0.95f), _r.SecondDorsal, 0, 1);
            if (_r.AnalFin > 0.01f && detail >= 1)
            {
                float along = Math.Clamp(_r.DorsalBase * 0.6f, 0.08f, 0.95f);
                MiddleFin(MathF.Max(0.5f, 0.94f - along / 2), along, _r.AnalFin, _r.DorsalFringe, -1);
            }
            if (_r.SeaBeak > 0.02f && detail >= 1) Hook();
            if (_r.Snorkel > 0.02f && detail >= 1) PigNose();
            if (_r.Finlets > 0.02f && detail >= 2) Finlets();
            if (!_r.Flukes && _r.TailSpan > 0.04f) TailFin();
            if (a.Ray) Whip();
            if (_r.Sword > 0.02f) Sword();
            if (_r.Tusk > 0.02f) SpiralTusk();
            if (_r.Lamp > 0.02f) Lamp();
        }
        else if (detail >= 1) SealNose();
        if (a.Jawed && !(scant && _r.HindFin > 0.02f)) SwimJaw(); // too far away to see it
        var left = mesh.Mark;
        if (_r.Flukes && _r.TailSpan > 0.04f) TailFin();
        if (a.Ray) RayWing(); else if (_r.SideFin > 0.02f) SideFin();
        if (a.PaddleLine.Count > 0) HindPaddle();
        if (_r.Shell > 0.02f) Shell();
        if (_r.BellyFins > 0.01f && detail >= 1) BellyFin();
        if (_r.HeadFins > 0.02f) HeadFin();
        if (_r.Gills > 0 && detail >= 2) Gills();
        if (_r.Grooves > 0.02f && detail >= 2) Grooves();
        if (_r.Barbels > 0.02f && detail >= 1) Barbels();
        if (_r.Teeth > 0.004f && a.Jawed && detail >= 2) SwimTeeth();
        if (_r.Thorns > 0.01f && detail >= 1) Prickles();
        if (a.Seal)
        {
            HindFlipper();
            if (_r.TuskLength > 0.02f) SealTusk();
            if (_r.EarLength > 0.005f && detail >= 2) SealEar();
            if (_r.Whiskers > 0.05f && detail >= 3) SealWhiskers();
        }
        if (detail >= 1) Eye();
        mesh.Mirror(left, Opposite);
    }

    // ---------------------------------------------------------------- fins

    /// <summary>
    /// A fin: two faces that meet at the edge, thicker in the middle of its root, so that it does not look like cut from paper.
    /// s runs from the front edge to the rear one, v from the root to the tip.
    /// </summary>
    private void Blade(int across, int deep, Func<float, float, Vector3> at, Func<float, float, (uint, Vector4)> share, Vector3 normal, float thick, Func<float, float, Vector3> color, Func<float, float, Vector3>? under = null)
    {
        foreach (int face in (ReadOnlySpan<int>)[1, -1])
        {
            var mark = mesh.Mark;
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= deep; j++)
                {
                    float s = i / (float)across, v = j / (float)deep;
                    var (joints, weights) = share(s, v);
                    mesh.Add(new(at(s, v) + normal * (face * thick * 4 * s * (1 - s) * MathF.Pow(1 - v, 0.7f)), default, face < 0 && under is not null ? under(s, v) : color(s, v), joints, weights));
                }
            for (int i = 0; i < across; i++)
                for (int j = 0; j < deep; j++)
                {
                    int p = mark.Points + i * (deep + 1) + j, q = p + deep + 1;
                    Face(p, q, q + 1);
                    Face(p, q + 1, p + 1);
                }
            mesh.SmoothNormals(mark.Points, mark.Indices);

            void Face(int p, int q, int s)
            {
                var n = Vector3.Cross(mesh[q].Position - mesh[p].Position, mesh[s].Position - mesh[p].Position);
                if (n.Length() < 1e-7f) return; // some fins end in a point
                if (Vector3.Dot(n, normal) * face > 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q);
            }
        }
    }

    /// <summary>Paler or darker rays, and the edge in its own colour.</summary>
    private Vector3 FinColor(float s, float v, Vector3? root = null)
    {
        var c = Vector3.Lerp(root ?? coat.Wings, coat.WingsTip, _r.FinTips <= 0 ? 0 : Coat.Smooth(1.02f - _r.FinTips, 1.12f - _r.FinTips * 0.9f, v));
        return c * (0.90f + 0.14f * v);
    }
    /// <summary>The lower face of a fin is as pale as the belly.</summary>
    private Func<float, float, Vector3>? Underside(Func<float, float, Vector3> above) => _r.BellySharp > 0.01f ? (s, v) => Vector3.Lerp(coat.Belly * 0.95f, above(s, v), Coat.Smooth(0.75f, 1, v) * 0.7f) : null;

    /// <summary>A fin on the back or the belly, in the middle of the body.</summary>
    private void MiddleFin(float place, float along, float height, float fringe, int side)
    {
        int across = detail switch { 3 => fringe > 0.4f ? 6 : 3, 2 => fringe > 0.4f ? 4 : 2, _ => 2 }, deep = detail >= 3 && height > 0.12f ? 2 : 1;
        if (along > 0.9f && detail >= 2) across += 2;
        Vector3 Root(float u) => a.SwimPoint(u) + Vector3.UnitY * side * a.SwimRadius(u) * 0.88f;
        float U(float s) => MathF.Min(0.995f, place + s * along / 2);
        Blade(across, deep, (s, v) =>
        {
            var root = Root(U(s));
            // A shark's: swept back to a tip, hollow behind.
            float chord = along * (0.97f * MathF.Pow(1 - v, 0.8f) + 0.03f);
            var blade = new Vector3(0, root.Y + (Root(place).Y - root.Y) * v * 0.6f + side * height * v * (1 - 0.10f * s), Anatomy.SwimZ(place) - height * 0.80f * MathF.Pow(v, 1.25f) - s * chord);
            // A perch's: follows the back, highest in front.
            float rise = (1 - MathF.Pow(1 - MathF.Min(1, s / 0.22f), 2)) * (1 - 0.62f * s) + 0.03f;
            var sail = root + new Vector3(0, side * height * 1.12f * rise * v, -0.38f * height * v);
            return Vector3.Lerp(blade, sail, fringe);
        }, (s, v) => SkinShare(Root(U(v == 0 || fringe > 0.6f ? s : 0.4f)), Vector3.UnitY * side), Vector3.UnitX, MathF.Min(0.03f, height * 0.09f), (s, v) => FinColor(s, v));
    }

    private void Finlets()
    {
        int count = detail >= 3 ? 6 : 3;
        for (int i = 0; i < count; i++)
            foreach (int side in new[] { 1, -1 })
            {
                float u = 0.80f + 0.15f * i / count, size = 0.05f * (0.6f + 0.6f * _r.Finlets);
                var root = a.SwimPoint(u) + Vector3.UnitY * side * a.SwimRadius(u) * 0.85f;
                Blade(1, 1, (s, v) => root + new Vector3(0, side * size * v * (1 - 0.7f * s) * 0.8f, -size * (s * 0.8f * (1 - v) + v * 0.95f)), (_, _) => a.SwimShare(u), Vector3.UnitX, 0, (_, _) => coat.WingsTip);
            }
    }

    /// <summary>A fan, a fork or a sickle; upright for fish, level for whales, of which only the left half is made here.</summary>
    private void TailFin()
    {
        bool flat = _r.Flukes;
        uint fin = (uint)a["TailFin"], end = (uint)a["TailEnd"];
        int across = detail switch { 3 => 8, 2 => 6, 1 => 4, _ => 2 }, deep = detail >= 2 ? 2 : 1;
        if (flat) across = Math.Max(2, across / 2);
        float span = _r.TailSpan / 2, length = _r.TailFinLength, fork = _r.TailFork, stalk = a.SwimRadius(1);
        var from = a.SwimPoint(1);
        var paint = _r.TailTip > 0.01f ? coat.TailTip : coat.Wings;
        Blade(across, deep, (s, v) =>
        {
            float w = flat ? s : 1 - 2 * s, far = MathF.Abs(w), lobe = flat ? 1 : 1 + MathF.Sign(w) * _r.TailLobe;
            // Rounded without a fork; with one, the points reach farthest back.
            float back = Mix(MathF.Sqrt(MathF.Max(0, 1 - far * far * 0.80f)), Mix(0.22f, 1, MathF.Pow(far, 1.15f)), MathF.Min(1, fork * 1.25f)) * length * (0.5f + 0.5f * lobe);
            float edge = MathF.Pow(far, 0.75f);
            var root = new Vector2(w * stalk * 0.95f, 0.05f);
            var tip = new Vector2(w * span * lobe, -back);
            // The front edge bows forward.
            var p = Vector2.Lerp(root, tip, v) + new Vector2(0, 0.12f * length * edge * MathF.Sin(MathF.PI * v));
            return flat ? new Vector3(p.X, from.Y, from.Z + p.Y) : new Vector3(0, from.Y + p.X, from.Z + p.Y);
        }, (s, v) =>
        {
            float beyond = Coat.Smooth(0.25f, 0.95f, v) * 0.85f;
            return beyond < 0.01f ? (fin, Whole) : (fin | end << 8, new(1 - beyond, beyond, 0, 0));
        }, flat ? Vector3.UnitY : Vector3.UnitX, stalk * (flat ? 0.5f : 0.35f), (s, v) => FinColor(s, v, paint), flat ? Underside((s, v) => FinColor(s, v, paint)) : null);
    }

    private (uint, Vector4) FinShare(float t, string root = "Fin1L")
    {
        uint first = (uint)a[root];
        float f = Math.Clamp(t, 0, 1) * Anatomy.FinBones;
        int k = Math.Min((int)f, Anatomy.FinBones - 1);
        float into = f - k;
        // The skin bends over a third of each bone.
        if (k > 0 && into < 0.34f) { float own = 0.5f + into * 1.47f; return (first + (uint)k | first + (uint)k - 1 << 8, new(own, 1 - own, 0, 0)); }
        if (k < Anatomy.FinBones - 1 && into > 0.66f) { float next = (into - 0.66f) * 1.47f; return (first + (uint)k | first + (uint)k + 1 << 8, new(1 - next, next, 0, 0)); }
        return (first + (uint)k, Whole);
    }

    private Vector3 OnFin(float t) => OnFin(a.FinLine, t);
    private static Vector3 OnFin(IReadOnlyList<Vector3> line, float t)
    {
        float f = Math.Clamp(t, 0, 1) * Anatomy.FinBones;
        int k = Math.Min((int)f, Anatomy.FinBones - 1);
        return Vector3.Lerp(line[k], line[k + 1], f - k);
    }

    private void SideFin()
    {
        var (along, back) = a.FinFrame;
        float wide = _r.SideFinWidth, length = _r.SideFin;
        bool paddle = _r.HindFin > 0.02f;
        int deep = paddle && detail >= 3 ? 5 : detail >= 1 ? 3 : 1, across = detail >= 2 ? 2 : 1;
        var normal = Vector3.Normalize(Vector3.Cross(back, along));
        if (normal.Y < 0) normal = -normal;
        if (_r.Gills == 1)
        {
            // Bony fish hold their fins like open hands, thumbs up.
            var turn = Quaternion.CreateFromAxisAngle(along, 1.05f);
            if (Vector3.Transform(back, turn).Y > 0) turn = Quaternion.Conjugate(turn);
            (back, normal) = (Vector3.Transform(back, turn), Vector3.Transform(normal, turn));
        }
        if (a.Seal) (back, normal) = (Vector3.Normalize(new(back.X, 0, back.Z)), Vector3.UnitY);
        Func<float, float, Vector3> paint = (s, v) => FinColor(s, v);
        Blade(across, deep, (s, v) =>
        {
            if (paddle) return OnFin(v) - along * length * 0.06f * (1 - v) + back * PaddleEdge(s, v, wide, length);
            float chord = wide * ((a.Seal ? 0.45f + 1.0f * v - 1.2f * v * v * v : 0.72f + 0.55f * v - 1.05f * v * v * v));
            float ahead = (a.Seal ? 0.22f : 0.42f) * wide * (1 - v) - length * 0.10f * v * v;
            return OnFin(v) - along * length * (a.Seal ? 0.16f : 0.06f) * (1 - v) + back * (s * chord - ahead);
        }, (_, v) => a.Seal && v < 0.01f ? ((uint)a["Chest"], Whole) : FinShare(v), normal, MathF.Min(0.035f, wide * (a.Seal || _r.Flukes || _r.HindFin > 0.02f ? 0.20f : 0.10f)), paint, Underside(paint));
    }

    private void BellyFin()
    {
        float u = MathF.Min(0.72f, _r.Deepest + 0.14f), length = _r.BellyFins, wide = MathF.Min(0.22f, length * 0.62f), radius = a.SwimRadius(u);
        var root = a.SwimPoint(u) + new Vector3(radius * a.SwimFlat(u) * 0.38f, -radius * 0.82f, 0);
        var along = Vector3.Normalize(new Vector3(0.34f, -0.72f, -0.62f));
        var normal = Vector3.Normalize(Vector3.Cross(Vector3.UnitZ, along));
        var share = SkinShare(root, -Vector3.UnitY);
        Blade(detail >= 3 ? 2 : 1, detail >= 3 ? 2 : 1, (s, v) => root + along * length * v - Vector3.UnitZ * (s * wide * (1 - 0.85f * v) - wide * 0.4f * (1 - v)), (_, _) => share, normal, wide * 0.06f, (s, v) => FinColor(s, v));
    }

    /// <summary>A ray's wing: as thick as the body where it starts, and nothing at its edge.</summary>
    private void RayWing()
    {
        int across = detail switch { 3 => 6, 2 => 4, _ => 2 }, deep = detail switch { 3 => 6, 2 => 4, 1 => 3, _ => 2 };
        float front = Anatomy.SwimZ(_r.DiscFrom), rear = Anatomy.SwimZ(_r.TailFrom), tip = Mix(front, rear, _r.DiscPoint), sharp = _r.DiscSharp, from = a.FinLine[0].X;
        float height = a.SwimPoint(0.5f * (_r.DiscFrom + _r.TailFrom)).Y;
        Func<float, float, Vector3> paint = (s, v) => WingPaint(At(s, v), v);
        // The thickness has to follow the body, so this is not a plain blade.
        foreach (int face in new[] { 1, -1 })
        {
            var mark = mesh.Mark;
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= deep; j++)
                {
                    float s = i / (float)across, v = j / (float)deep;
                    var p = At(s, v);
                    float u = Anatomy.SwimU(p.Z), thick = a.SwimRadius(MathF.Min(u, _r.TailFrom)) * 0.86f * MathF.Pow(1 - v, 1.15f) * MathF.Pow(MathF.Max(0, 4 * s * (1 - s)), 0.6f);
                    var (joints, weights) = v == 0 ? a.SwimShare(u) : FinShare((p.X - from) / (_r.Disc - from));
                    var c = face > 0 ? paint(s, v) : Vector3.Lerp(coat.Belly, paint(s, v), Coat.Smooth(0.82f, 1, v) * 0.6f);
                    mesh.Add(new(p + Vector3.UnitY * (face * thick), default, c, joints, weights));
                }
            for (int i = 0; i < across; i++)
                for (int j = 0; j < deep; j++)
                {
                    int p = mark.Points + i * (deep + 1) + j, q = p + deep + 1;
                    Face(p, q, q + 1);
                    Face(p, q + 1, p + 1);
                }
            mesh.SmoothNormals(mark.Points, mark.Indices);
            if (face > 0 && detail >= 2 && _r.Spots > 0.01f) WingSpots(mark.Points, across, deep);

            void Face(int p, int q, int s)
            {
                var n = Vector3.Cross(mesh[q].Position - mesh[p].Position, mesh[s].Position - mesh[p].Position);
                if (n.Length() < 1e-7f) return;
                if (n.Y * face > 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q);
            }
        }

        Vector3 At(float s, float v)
        {
            float lead = Mix(front, tip, MathF.Pow(v, Mix(3.2f, 1.45f, sharp))), trail = Mix(rear, tip - 0.02f, MathF.Pow(v, Mix(2.8f, 0.62f, sharp)));
            return new(_r.Disc * v, height, Mix(lead, trail, s));
        }
    }

    /// <summary>A wing has too few corners to paint spots on, so they lie on top of it.</summary>
    private void WingSpots(int first, int across, int deep)
    {
        float size = 0.24f * _r.SpotSize + 0.012f, area = _r.Disc * (a.FinLine[0].Z + 1) * 0.5f, start = _r.Seed % 89 / 89f;
        int count = (int)MathF.Min(detail >= 3 ? 16 : 8, _r.Spots * area * 0.16f / (size * size)), corners = detail >= 3 ? 6 : 4;
        var color = coat.Speckle;
        for (int i = 0; i < count; i++)
        {
            // Evenly strewn, as seeds are in a sunflower, and thinner towards the tips.
            float s = 0.13f + 0.74f * Fraction(start + i * 0.7549f), v = 0.20f + 0.62f * MathF.Pow(Fraction(start * 3 + i * 0.5698f), 1.25f);
            var (middle, n) = Lie(s, v);
            float radius = MathF.Min(size * (0.7f + 0.6f * Fraction(i * 0.381f)), 0.5f * (0.9f - v));
            var (joints, weights) = FinShare((middle.X - a.FinLine[0].X) / (_r.Disc - a.FinLine[0].X));
            var right = Vector3.Normalize(Vector3.Cross(n, Vector3.UnitZ));
            var ahead = Vector3.Cross(right, n);
            int at = mesh.Mark.Points;
            for (int k = 0; k < corners; k++)
            {
                var (sin, cos) = MathF.SinCos(k * MathF.Tau / corners);
                mesh.Add(new(middle + (right * cos + ahead * sin) * radius, n, color, joints, weights));
            }
            for (int k = 1; k + 1 < corners; k++)
            {
                if (Vector3.Dot(Vector3.Cross(mesh[at + k].Position - mesh[at].Position, mesh[at + k + 1].Position - mesh[at].Position), n) > 0) mesh.Triangle(at, at + k, at + k + 1);
                else mesh.Triangle(at, at + k + 1, at + k);
            }
        }

        (Vector3, Vector3) Lie(float s, float v)
        {
            float x = s * across, y = v * deep;
            int i = Math.Min((int)x, across - 1), j = Math.Min((int)y, deep - 1), p = first + i * (deep + 1) + j, q = p + deep + 1;
            Vector3 At(Func<int, Vector3> of) => Vector3.Lerp(Vector3.Lerp(of(p), of(q), x - i), Vector3.Lerp(of(p + 1), of(q + 1), x - i), y - j);
            var n = Vector3.Normalize(At(k => mesh[k].Normal));
            return (At(k => mesh[k].Position) + n * 0.010f, n);
        }
        static float Fraction(float x) => x - MathF.Floor(x);
    }

    private Vector3 WingPaint(Vector3 p, float v)
    {
        Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
        parts[(int)Part.Torso] = 1;
        var c = coat.Pattern(p, Vector3.UnitY, parts, inside: _r.Spots > 0.01f ? false : null); // see WingSpots
        return Vector3.Lerp(c, coat.WingsTip, _r.FinTips <= 0 ? 0 : Coat.Smooth(1.02f - _r.FinTips, 1.12f - _r.FinTips * 0.9f, v));
    }

    /// <summary>A ray's thin tail, with the sting that gave some of them their name.</summary>
    private void Whip()
    {
        int rings = detail switch { 3 => 8, 2 => 5, _ => 2 };
        var list = new List<Ring>();
        for (int i = 0; i < rings; i++)
        {
            float t = i / (float)rings, u = Mix(_r.TailFrom - 0.05f, 1, t), radius = MathF.Max(0.004f, _r.Stalk * 0.5f * (1.15f - 0.95f * t));
            var (joints, weights) = a.SwimShare(u);
            list.Add(new(a.SwimPoint(u), -Vector3.UnitX * radius, Vector3.UnitY * radius, joints, weights));
        }
        var last = a.SwimShare(1);
        Tube(list, detail >= 2 ? 5 : 3, (_, _) => coat.Plain * 0.8f, a.SwimPoint(1), coat.Plain * 0.6f, last.Joints, last.Weights);
        if (_r.Attack != AttackKind.Lash || detail < 1) return;
        float at = Mix(_r.TailFrom, 1, 0.38f);
        var share = a.SwimShare(at);
        var root = a.SwimPoint(at);
        Tube([new(root + Vector3.UnitY * _r.Stalk * 0.2f, -Vector3.UnitX * 0.016f, Vector3.UnitY * 0.012f, share.Joints, share.Weights)], 3, (_, _) => Ivory * 0.8f, root + new Vector3(0, _r.Stalk * 0.5f + 0.05f, -0.24f), Ivory, share.Joints, share.Weights);
    }

    /// <summary>The rolled lobes a manta steers its food with.</summary>
    private void HeadFin()
    {
        float size = _r.HeadFins, u = _r.DiscFrom + 0.04f;
        var root = a.SwimPoint(u) with { X = a.SwimRadius(u) * a.SwimFlat(u) * 0.86f };
        var along = Vector3.Normalize(new Vector3(0.10f, -0.22f, 1));
        Blade(detail >= 2 ? 2 : 1, detail >= 2 ? 2 : 1, (s, v) => root + along * size * (v * 1.1f - 0.12f) + new Vector3(-0.06f * v * v, (0.5f - s) * size * 0.42f * (1 - 0.45f * v), 0), (_, _) => (_head, Whole), Vector3.UnitX, size * 0.09f, (s, v) => FinColor(s, v, coat.Plain));
    }

    // ---------------------------------------------------------------- mouth

    /// <summary>Places along the mouth, from the hinge to the tip of the lower jaw.</summary>
    private (float Z, float Wide)[] JawStations(int count)
    {
        var (hinge, lip) = a.Gape;
        float tip = 1 + _r.MuzzleLength + 0.1f;
        while (tip > hinge + 0.02f && Closed().Distance(new(0, lip - 0.003f, tip)) > -0.004f) tip -= 0.004f;
        return [.. Enumerable.Range(0, count).Select(i =>
        {
            float t = 1 - MathF.Pow(1 - i / (count - 1f), 1.5f), z = Mix(hinge, tip, t * 0.985f);
            var from = new Vector3(0, lip - 0.002f, z);
            return (z, Closed().Distance(from) >= 0 ? 0.004f : MathF.Max(0.004f, Surface(Closed(), from, Vector3.UnitX).X));
        })];
    }

    private static Vector3 Surface(Field on, Vector3 from, Vector3 direction) => on.Distance(from) >= 0 ? from : on.Surface(from, direction);

    /// <summary>The lower jaw is the piece that was cut out of the head, hung on its own bone.</summary>
    private void SwimJaw()
    {
        uint jaw = (uint)a["Jaw"];
        var (hinge, lip) = a.Gape;
        var stations = JawStations(detail switch { 3 => 7, 2 => 5, 1 => 4, _ => 3 });
        int around = (detail >= 2 ? 6 : 4) + (_r.HeadFlat > 1.5f && detail >= 1 ? 4 : 0);
        float narrow = 1 - _r.JawNarrow, gap = 0.0015f;
        Span<float> bones = stackalloc float[a.Bones.Count], parts = stackalloc float[Enum.GetValues<Part>().Length];
        var mark = mesh.Mark;
        int rows = stations.Length + 1;
        for (int s = 0; s < rows; s++)
        {
            // The first ring hides behind the hinge, inside the throat.
            float z = s == 0 ? hinge - 0.03f : stations[s - 1].Z, share = s == 0 ? 0.80f : 1;
            var from = new Vector3(0, lip - gap, z);
            // On a broad flat head, even angles would miss the corners of the mouth, and the palate would show through.
            float squash = 1;
            if (_r.HeadFlat > 1.5f)
            {
                float wide = Surface(Closed(), from, Vector3.UnitX).X, deep = from.Y - Surface(Closed(), from, -Vector3.UnitY).Y;
                squash = wide > 0.001f ? Math.Clamp(deep / wide, 0.05f, 1) : 1;
            }
            for (int k = 0; k <= around; k++)
            {
                var (sin, cos) = MathF.SinCos(MathF.PI * k / around);
                var on = Surface(Closed(), from, new Vector3(cos, -MathF.Max(0.02f, sin * squash), 0));
                var p = from + (on - from) * share * new Vector3(narrow, 1 - _r.JawNarrow * 0.45f, 1);
                if (k == 0 || k == around) p.Y = lip - gap;
                var n = Vector3.Normalize(new Vector3(cos, -sin - 0.05f, 0.1f));
                Closed().Describe(p with { X = MathF.Abs(p.X) }, bones, parts);
                var c = coat.Pattern(p with { X = MathF.Abs(p.X) }, n, parts, right: p.X < 0) * coat.Mottle(p with { X = MathF.Abs(p.X) });
                var smooth = Closed().Normal(on with { X = MathF.Abs(on.X) });
                mesh.Add(new(p, on.X < 0 ? smooth with { X = -smooth.X } : smooth, k == 0 || k == around ? c * 0.75f : c, jaw, Whole));
            }
        }
        for (int s = 0; s + 1 < rows; s++)
            for (int k = 0; k < around; k++)
            {
                int p = mark.Points + s * (around + 1) + k, q = p + around + 1;
                mesh.Triangle(p, q + 1, p + 1);
                mesh.Triangle(p, q, q + 1);
            }
        // Closed by a point at the tip.
        int end = mark.Points + (rows - 1) * (around + 1);
        Vector3 middle = default;
        for (int k = 0; k <= around; k++) middle += mesh[end + k].Position / (around + 1);
        int point = mesh.Add(new(middle + Vector3.UnitZ * stations[^1].Wide * 0.35f, Vector3.UnitZ, mesh[end + around / 2].Color, jaw, Whole));
        for (int k = 0; k < around; k++) mesh.Triangle(end + k + 1, end + k, point);
        mesh.Triangle(end, end + around, point);

        Plate(jaw, lip - gap, 0.985f * narrow, true);
        Plate(_head, lip - gap * 0.3f, 0.985f, false);
        if (detail >= 1)
        {
            // The throat.
            float w = stations[0].Wide, deep = lip - Surface(Closed(), new(0, lip - gap, hinge), -Vector3.UnitY).Y;
            mark = mesh.Mark;
            foreach (var (x, y) in new[] { (0.96f, 0f), (0.72f, 0.66f), (-0.72f, 0.66f), (-0.96f, 0f) })
                mesh.Add(new(new(x * w, lip - y * deep, hinge + 0.004f), Vector3.UnitZ, coat.Mouth * 0.30f, _head, Whole));
            mesh.Triangle(mark.Points, mark.Points + 3, mark.Points + 1);
            mesh.Triangle(mark.Points + 1, mark.Points + 3, mark.Points + 2);
        }

        void Plate(uint bone, float height, float share, bool up)
        {
            var from = mesh.Mark;
            float[] across = detail >= 2 ? [1, 0.55f, -0.55f, -1] : [1, -1];
            for (int s = 0; s < stations.Length; s++)
                foreach (float x in across)
                    mesh.Add(new(new(x * stations[s].Wide * share, height - (up && MathF.Abs(x) < 1 ? 0.0015f : 0), stations[s].Z), up ? Vector3.UnitY : -Vector3.UnitY, MathF.Abs(x) == 1 && detail >= 1 ? coat.Mouth * 0.12f : coat.Mouth * (0.40f + 0.60f * s / (stations.Length - 1)), bone, Whole));
            for (int s = 0; s + 1 < stations.Length; s++)
                for (int k = 0; k + 1 < across.Length; k++)
                {
                    int l = from.Points + s * across.Length + k, r = l + 1, w = across.Length;
                    if (!up) { mesh.Triangle(l, l + w, r); mesh.Triangle(r, l + w, r + w); }
                    else { mesh.Triangle(l, r, l + w); mesh.Triangle(r, r + w, l + w); }
                }
        }
    }

    /// <summary>Rows of points along both jaws, which only show when the mouth opens.</summary>
    private void SwimTeeth()
    {
        uint jaw = (uint)a["Jaw"];
        var (hinge, lip) = a.Gape;
        var stations = JawStations(9);
        int count = (detail >= 3 ? 7 : 4) + (_r.HindFin > 0.02f ? 3 : 0);
        float size = _r.Teeth;
        for (int i = 0; i < count; i++)
            foreach (int side in new[] { -1, 1 }) // hanging, standing
            {
                float t = (i + (side > 0 ? 0.65f : 0.15f)) / count, f = (0.25f + 0.72f * t) * 8;
                int k = Math.Min((int)f, 7);
                float z = Mix(stations[k].Z, stations[k + 1].Z, f - k), wide = Mix(stations[k].Wide, stations[k + 1].Wide, f - k) * (side > 0 ? 0.88f * (1 - _r.JawNarrow) + 0.16f * _r.TeethOut : 0.93f + 0.09f * _r.TeethOut);
                float tall = size * (0.65f + 0.35f * t);
                var root = new Vector3(wide, lip - side * 0.002f, z);
                // Turned with the bow of the jaw, and hidden in it while the mouth is shut.
                var along = Vector3.Normalize(new Vector3(-(stations[k].Wide - stations[k + 1].Wide) - 0.001f, 0, stations[k + 1].Z - stations[k].Z));
                var thick = Vector3.Cross(Vector3.UnitY, along) * side;
                Tube([new(root, along * tall * 0.36f, thick * tall * 0.14f, side > 0 ? jaw : _head, Whole)], 3, (_, _) => Ivory, root + new Vector3(-tall * 0.15f, side * tall, 0), new Vector3(0.92f, 0.90f, 0.82f), side > 0 ? jaw : _head, Whole);
            }
    }

    // ---------------------------------------------------------------- skin

    /// <summary>Which bones carry the skin here, the ones that blow it up included.</summary>
    private (uint, Vector4) SkinShare(Vector3 p, Vector3 n)
    {
        float u = Anatomy.SwimU(p.Z);
        var (joints, weights) = a.SwimShare(u);
        if (_r.Puff <= 0.02f || a.Seal) return (joints, weights);
        var shares = new float[a.Bones.Count];
        float share = a.PuffShare(u);
        for (int k = 0; k < 4; k++) if (weights[k] > 0) shares[joints >> k * 8 & 255] += weights[k] * (1 - share * (1 - n.Z * n.Z));
        a.Puffed(shares, p.X > 0.001f ? n : n with { X = 0 }, share * (1 - n.Z * n.Z));
        return Animal.Strongest(shares);
    }

    /// <summary>A narrow band drawn on the left side of the body.</summary>
    private void Strip(Vector3[] line, float width, Vector3 color)
    {
        var mark = mesh.Mark;
        for (int i = 0; i < line.Length; i++)
        {
            var n = Closed().Normal(line[i]);
            var along = Vector3.Normalize(line[Math.Min(i + 1, line.Length - 1)] - line[Math.Max(i - 1, 0)]);
            var side = Vector3.Normalize(Vector3.Cross(n, along)) * width * (i == 0 || i == line.Length - 1 ? 0.15f : 1);
            var (joints, weights) = a.Jawed && line[i].Z > a.Gape.Hinge && line[i].Y < a.Gape.Lip ? ((uint)a["Jaw"], Whole) : SkinShare(line[i], n);
            foreach (int k in new[] { 1, -1 }) mesh.Add(new(line[i] + side * k + n * 0.0045f, n, color, joints, weights));
        }
        for (int i = 0; i + 1 < line.Length; i++)
        {
            int p = mark.Points + i * 2;
            mesh.Triangle(p, p + 1, p + 2);
            mesh.Triangle(p + 1, p + 3, p + 2);
        }
    }

    private Vector3 Around(float u, float angle) => Surface(Closed(), a.SwimPoint(u), new(MathF.Sin(angle), MathF.Cos(angle), 0));

    private void Gills()
    {
        // Lost among bars, and in the way of them.
        if (_r.Gills == 1 && _r.Stripes > 0.01f) return;
        bool cover = _r.Gills == 1;
        int points = detail >= 3 ? 5 : 3;
        for (int i = 0; i < _r.Gills; i++)
        {
            float u = cover ? a.HeadU * 0.94f : a.HeadU + 0.004f + i * 0.021f;
            var line = Enumerable.Range(0, points).Select(k =>
            {
                float t = k / (points - 1f);
                // A shark's are on its flank, a ray's underneath.
                float angle = a.Ray ? 2.70f - 0.22f * t : Mix(cover ? 0.95f : 1.25f, cover ? 2.45f : 2.05f, t);
                return Around(u + (cover ? 0.035f : 0.008f) * MathF.Sin(MathF.PI * t), angle);
            }).ToArray();
            Strip(line, cover ? 0.007f + 0.012f * _r.ChestDepth : 0.0065f, (cover ? coat.Plain * 0.55f : coat.Plain * 0.28f));
        }
    }

    /// <summary>The pleats under a whale's throat, which open when it gulps.</summary>
    private void Grooves()
    {
        int count = detail >= 3 ? 5 : 3;
        for (int i = 0; i < count; i++)
        {
            float angle = MathF.PI - 0.10f - 0.95f * i / count;
            Strip([.. Enumerable.Range(0, 5).Select(k => Around(Mix(0.035f, 0.20f + 0.26f * _r.Grooves, k / 4f), angle))], 0.007f, coat.Belly * 0.42f);
        }
    }

    private void Barbels()
    {
        uint jaw = a.Jawed ? (uint)a["Jaw"] : _head;
        float size = _r.Barbels, lip = a.Gape.Lip, thick = 0.010f + 0.012f * size;
        var stations = JawStations(5);
        var corner = new Vector3(stations[2].Wide * 0.9f, lip + 0.02f, stations[2].Z);
        Whisker(corner, new(0.85f, 0.12f, 0.45f), size, _head);
        if (detail >= 2) Whisker(new(stations[3].Wide * 0.6f, Surface(Closed(), new(0, lip - 0.01f, stations[2].Z), -Vector3.UnitY).Y + 0.02f, stations[2].Z), new(0.35f, -0.85f, 0.2f), size * 0.5f, jaw);
        if (detail >= 3) Whisker(new(stations[1].Wide * 0.6f, Surface(Closed(), new(0, lip - 0.01f, stations[1].Z), -Vector3.UnitY).Y + 0.03f, stations[1].Z), new(0.55f, -0.7f, 0), size * 0.6f, jaw);

        void Whisker(Vector3 from, Vector3 way, float length, uint bone)
        {
            way = Vector3.Normalize(way);
            var bend = new Vector3(0.1f, -0.25f, -0.55f) * length;
            Limb([from - way * 0.02f, from + way * length * 0.35f + bend * 0.08f, from + way * length * 0.65f + bend * 0.40f, from + way * length * 0.8f + bend], thick, thick * 0.35f, 3, coat.Plain * 0.8f, coat.Plain * 0.6f, bone);
        }
    }

    /// <summary>A pufferfish's prickles stand all over it, and go apart with the skin.</summary>
    private void Prickles()
    {
        int count = detail switch { 3 => 44, 2 => 22, _ => 10 };
        float size = _r.Thorns, golden = MathF.PI * (3 - MathF.Sqrt(5));
        for (int i = 0; i < count; i++)
        {
            float t = (i + 0.5f) / count, u = Mix(a.HeadU * 0.75f, 0.84f, t), angle = Wrapped(i * golden);
            if (angle is < 0.12f or > 3.02f) continue;
            var at = Around(u, angle);
            var n = field.Normal(at);
            if (field.Distance(at) > 0.02f) continue; // in the mouth
            var right = Geo.SafeNormalize(Vector3.Cross(Vector3.UnitZ, n), Vector3.UnitX);
            var (joints, weights) = SkinShare(at, n);
            Tube([new(at - n * 0.01f, right * size * 0.16f, Vector3.Cross(n, right) * size * 0.16f, joints, weights)], 3, (_, _) => coat.Spike * 0.8f, at + Vector3.Normalize(n - Vector3.UnitZ * 0.8f) * size, coat.Spike, joints, weights);
        }
        static float Wrapped(float x) { x %= MathF.Tau; return x > MathF.PI ? MathF.Tau - x : x; }
    }

    // ---------------------------------------------------------------- noses

    private void Sword()
    {
        float length = _r.Sword, thick = 0.030f + 0.012f * length;
        var from = new Vector3(0, a.Nose.Y + 0.012f, 1 - 0.10f);
        int sides = detail >= 2 ? 6 : 4;
        Tube([new(from, -Vector3.UnitX * thick * 1.7f, Vector3.UnitY * thick * 1.2f, _head, Whole), new(from + new Vector3(0, 0, 0.12f + length * 0.25f), -Vector3.UnitX * thick * 1.05f, Vector3.UnitY * thick * 0.55f, _head, Whole)], sides,
            (s, k) => s == 0 ? coat.Plain : coat.Horn, from + new Vector3(0, 0.02f * length, 0.10f + length), coat.Horn * 0.8f, _head, Whole);
    }

    /// <summary>A narwhal's tooth: grows out of the left side of its lip, with a twist.</summary>
    private void SpiralTusk()
    {
        float length = _r.Tusk, thick = 0.020f + 0.010f * length;
        var from = a.Nose + new Vector3(0.035f, -0.03f, -0.10f);
        int rings = detail switch { 3 => 10, 2 => 6, _ => 2 };
        var list = new List<Ring>();
        for (int i = 0; i < rings; i++)
        {
            float t = i / (float)rings, size = thick * (1 - 0.72f * t);
            var (sin, cos) = MathF.SinCos(t * 9);
            // Oval rings that turn make the grooves.
            Vector3 right = new(cos, sin, 0), up = new(-sin, cos, 0);
            list.Add(new(from + new Vector3(0, -0.02f * t, (length + 0.1f) * t), -right * size * 1.12f, up * size * 0.80f, _head, Whole));
        }
        Tube(list, detail >= 2 ? 5 : 3, (s, k) => Ivory * (k % 2 == 0 ? 1.12f : 0.82f), from + new Vector3(0, -0.02f, length + 0.1f), Ivory * 1.1f, _head, Whole);
    }

    private void Lamp()
    {
        uint rod = (uint)a["Rod"], lamp = (uint)a["Lamp"];
        var line = a.LampLine;
        float size = _r.Lamp, thick = 0.010f + 0.012f * size;
        Vector3 up = Vector3.Normalize(line[1] - line[0]), on = Vector3.Normalize(line[2] - line[1]);
        Tube([At(line[0] - up * 0.03f, up, thick * 1.4f, rod), At(line[1], Vector3.Normalize(up + on), thick, lamp)], detail >= 2 ? 4 : 3, (_, _) => coat.Plain * 0.8f, line[2], coat.Plain, lamp, Whole);
        float bulb = 0.03f + 0.09f * size;
        Tube([At(line[2] - on * bulb * 0.7f, on, bulb * 0.5f, lamp), At(line[2] - on * bulb * 0.1f, on, bulb * 0.85f, lamp), At(line[2] + on * bulb * 0.5f, on, bulb * 0.6f, lamp)], detail >= 2 ? 6 : 4, (s, _) => coat.Horn * (s == 0 ? 0.7f : 1), line[2] + on * bulb, coat.Horn, lamp, Whole);

        static Ring At(Vector3 p, Vector3 along, float size, uint bone)
        {
            var right = -Vector3.UnitX;
            return new(p, right * size, Vector3.Cross(along, right) * size, bone, Whole);
        }
    }

    // ---------------------------------------------------------------- seals

    private void SealNose()
    {
        float mt = _r.MuzzleThickness;
        var at = Surface(new(0, a.Nose.Y + mt * 0.15f, 1 - mt), Vector3.Normalize(new(0, 0.42f, 1)));
        var n = Vector3.Normalize(new Vector3(0, 0.40f, 1));
        float size = mt * 0.42f;
        var up = Vector3.Cross(n, -Vector3.UnitX);
        if (up.Y < 0) up = -up;
        Tube([new(at - n * size * 0.4f, Vector3.Cross(up, n) * size, up * size * 0.75f, _head, Whole)], detail >= 3 ? 6 : 4, (_, _) => coat.Nose, at + n * size * 0.28f, coat.Nose * 0.8f, _head, Whole);
    }

    private void HindFlipper()
    {
        uint upper = (uint)a["HindL"], end = (uint)a["HindEndL"];
        var line = a.HindLine;
        float wide = _r.TailSpan * 0.5f, length = _r.TailFinLength;
        var along = Vector3.Normalize(line[2] - line[0]);
        var back = new Vector3(-along.Z, 0, along.X); // to the outside
        Func<float, float, Vector3> paint = (s, v) => FinColor(s, v);
        Blade(2, detail >= 2 ? 3 : detail >= 1 ? 2 : 1, (s, v) => line[0] + along * length * (v * (1 - 0.16f * MathF.Sin(MathF.PI * s) * v) - 0.08f) + back * (s - 0.5f) * wide * (0.45f + 0.75f * MathF.Pow(v, 1.4f)) - Vector3.UnitY * MathF.Max(0, line[0].Y - 0.022f) * Coat.Smooth(0, 0.6f, v),
            (_, v) => v < 0.35f ? (upper, Whole) : v < 0.65f ? (upper | end << 8, new(0.4f, 0.6f, 0, 0)) : (end, Whole), Vector3.UnitY, MathF.Min(0.03f, wide * 0.22f), paint);
    }

    /// <summary>A walrus's teeth: down from the upper lip, a little apart.</summary>
    private void SealTusk()
    {
        float length = _r.TuskLength, mt = _r.MuzzleThickness;
        var root = new Vector3(mt * 0.50f, a.Gape.Lip + mt * 0.30f, 1 - mt * 0.26f);
        Limb([root, root + new Vector3(0.05f, -0.55f, 0.02f) * length, root + new Vector3(0.10f, -1, -0.10f) * length], 0.016f + 0.035f * length, 0.010f, detail >= 2 ? 5 : 3, Ivory * 1.1f, Ivory * 1.1f);
    }

    private void SealEar()
    {
        float hs = _r.HeadSize, size = _r.EarLength;
        var at = Surface(a.Skull, Vector3.Normalize(new(1, 0.28f, -0.45f)));
        var way = Vector3.Normalize(new Vector3(0.45f, -0.10f, -1));
        var right = Vector3.Normalize(Vector3.Cross(way, Vector3.UnitY));
        Tube([new(at, right * size * 0.25f, Vector3.Cross(way, right) * size * 0.32f, _head, Whole)], 4, (_, _) => coat.Plain * 0.75f, at + way * size, coat.Plain * 0.6f, _head, Whole);
    }

    private void SealWhiskers()
    {
        var pad = FishFlesh.WhiskerPad(a);
        float mt = _r.MuzzleThickness, length = mt * (0.7f + 1.5f * _r.Whiskers);
        for (int i = 0; i < 5; i++)
        {
            var way = Vector3.Normalize(new Vector3(0.9f, -0.55f + 0.16f * i, 0.45f - 0.18f * (i % 3)));
            var at = Surface(pad, way);
            var right = Vector3.Normalize(Vector3.Cross(way, Vector3.UnitY));
            float thick = 0.0022f + 0.0016f * _r.Whiskers;
            Tube([new(at - way * 0.004f, right * thick, Vector3.Cross(way, right) * thick, _head, Whole)], 3, (_, _) => coat.Horn, at + way * length - Vector3.UnitY * length * 0.25f, coat.Horn, _head, Whole);
        }
    }
}
