using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What sea reptiles have and fish do not: hind flippers, a shell and a hooked beak.</summary>
internal sealed partial class Features
{
    /// <summary>A short tube with a flat end, for breathing without showing the rest.</summary>
    private void PigNose()
    {
        var ahead = a.HeadForward;
        float size = MathF.Max(0.011f, a.Fish ? _r.HeadSize * 0.085f : _r.MuzzleThickness * _r.MuzzleTaper * 0.42f);
        var end = Surface(a.Nose - ahead * size * 4, ahead) + ahead * _r.Snorkel;
        var from = end - ahead * (_r.Snorkel + size * 1.2f);
        Tube([new(from, Vector3.UnitX * size * 1.6f, a.HeadUp * size * 1.4f, _head, Whole), new(end, Vector3.UnitX * size * 1.1f, a.HeadUp * size, _head, Whole)], detail >= 3 ? 7 : 5,
            (_, _) => coat.Face, end + ahead * size * 0.15f, coat.Nose * 0.7f, _head, Whole);
    }

    /// <summary>The outline of a flipper: narrow at the shoulder, widest before the middle, and drawn out to a point that is swept back. Across from the front edge at s 0 to the rear one at 1.</summary>
    private static float PaddleEdge(float s, float v, float wide, float length)
    {
        float chord = wide * (0.62f + 0.85f * v - 0.60f * v * v) * MathF.Pow(MathF.Max(0, 1 - MathF.Pow(v, 3.2f)), 0.8f) + wide * 0.03f;
        return (s - 0.42f) * chord + length * 0.16f * v * v;
    }

    private void HindPaddle()
    {
        var (along, back) = a.HindFrame;
        float wide = _r.HindFinWidth, length = _r.HindFin;
        var normal = Vector3.Normalize(Vector3.Cross(back, along));
        if (normal.Y < 0) normal = -normal;
        Func<float, float, Vector3> paint = (s, v) => FinColor(s, v);
        Blade(detail >= 2 ? 2 : 1, detail >= 3 ? 5 : detail >= 1 ? 3 : 1, (s, v) => OnFin(a.PaddleLine, v) - along * length * 0.06f * (1 - v) + back * PaddleEdge(s, v, wide, length),
            (_, v) => FinShare(v, "Paddle1L"), normal, MathF.Min(0.035f, wide * 0.20f), paint, Underside(paint));
    }

    /// <summary>The point of the upper beak, which hangs over the lower one. The beak itself is painted on, see Coat.</summary>
    private void Hook()
    {
        float size = _r.SeaBeak * _r.SeaHeadHeight * 0.30f, lip = a.Gape.Lip;
        var tip = Surface(Closed(), a.SwimPoint(a.HeadU * 0.35f) with { Y = lip + 0.002f }, Vector3.UnitZ);
        Tube([new(tip + new Vector3(0, size * 0.42f, -size * 0.42f), -Vector3.UnitX * size * 0.62f, Vector3.Normalize(new(0, 0.5f, 0.85f)) * size * 0.62f, _head, Whole)], detail >= 2 ? 6 : 4,
            (_, _) => coat.Horn, tip + new Vector3(0, -size * 0.85f, size * 0.10f), coat.Horn * 0.75f, _head, Whole);
    }

    // ---------------------------------------------------------------- shell

    /// <summary>A point of the shell. In plan it is a disc: x from the back's middle to the side, z from the rear at -1 to the front at 1.</summary>
    private Vector3 OnShell(float x, float z, float lift = 0)
    {
        if (a.Turtle) return a.OnTurtle(x, z, lift, scant);
        var (middle, half) = a.ShellSpan;
        float far = MathF.Min(1, x * x + z * z), wide = _r.ChestWidth * 0.5f * 1.14f * _r.Shell * (1 + 0.10f * z - 0.10f * z * z), high = _r.ChestDepth * 0.5f * (scant ? 1.45f : 1.20f); // a crude shell needs more room
        float dome = MathF.Pow(1 - far, 0.62f) + 0.02f * MathF.Pow(far, 6);
        var from = a.SwimPoint(middle);
        // The front edge arches over the neck.
        float arch = a.Necked ? _r.SeaNeckThickness * 0.85f * Coat.Smooth(0.45f, 1.05f, z) * Coat.Smooth(0.85f, 0.15f, x) : 0;
        return new(x * wide, from.Y + high * (dome + lift) - 0.10f * high * MathF.Pow(far, 4) + arch, Anatomy.SwimZ(middle) + z * half * 2);
    }

    /// <summary>
    /// A turtle's: five plates along the back, four on each side, and a rim of small ones, each a little raised, with dark
    /// seams. Without plates it is leather over five ridges.
    /// </summary>
    private void Shell()
    {
        uint hips = (uint)a["Hips"];
        Vector3 plate = coat.Spike, seam = coat.Spike * 0.36f;
        // The rim takes the lowest third of the dome, wherever that is.
        float Inner = a.Turtle ? Math.Clamp(MathF.Sqrt(1 - MathF.Pow(0.30f, 1 / (0.85f - 0.45f * _r.ShellSteep))), 0.84f, 0.97f) : 0.86f;
        var ink = Geo.Color(_r.ShellMarkColor);
        bool drawn = a.Turtle && detail >= 2 && MathF.Max(_r.ShellStar, _r.ShellBlotch) > 0.03f;
        // Where the rim is divided, in degrees from the front. The plates of the sides end at the same points.
        float[] turns = detail >= 2 ? [0, 17.6f, 35, 50, 65, 78, 92, 106, 120, 134, 148, 162.4f, 180] : scant ? a.Turtle ? [0, 58, 122, 180] : [0, 45, 90, 135, 180] : [0, 35, 65, 92, 120, 148, 180];
        if (a.Turtle) seam = Vector3.Lerp(seam, ink, MathF.Min(0.85f, _r.ShellBlotch * 1.6f));
        var mark = mesh.Mark;
        if (detail >= 2 && _r.ShellPlates > 0.35f)
        {
            float[] cuts = [0.82f, 0.50f, 0.17f, -0.17f, -0.50f, -0.82f];
            float[] mids = [0.66f, 0.335f, 0, -0.335f, -0.66f];
            const float Narrow = 0.26f, Wide = 0.38f;
            Vector2 Edge(int i) => Round(turns[i], Inner);
            for (int i = 0; i < 5; i++)
            {
                // Half a six-sided plate; the mirror makes the other half.
                List<Vector2> corners = [new(0, i == 0 ? Inner : cuts[i]), i == 0 ? Edge(1) : new(Narrow, cuts[i]), new(Wide, mids[i]), i == 4 ? Edge(11) : new(Narrow, cuts[i + 1]), new(0, i == 4 ? -Inner : cuts[i + 1])];
                Plate(corners, new(0, mids[i]), true);
            }
            for (int i = 0; i < 4; i++)
            {
                List<Vector2> corners = [];
                if (i == 0) corners.Add(Edge(1));
                corners.AddRange([new(Wide, mids[i]), new(Narrow, cuts[i + 1]), new(Wide, mids[i + 1])]);
                if (i == 3) corners.Add(Edge(11));
                int first = i switch { 0 => 1, 1 => 4, 2 => 6, _ => 8 }, last = i switch { 0 => 4, 1 => 6, 2 => 8, _ => 11 };
                for (int k = last - (i == 3 ? 1 : 0); k >= first + (i == 0 ? 1 : 0); k--) corners.Add(Edge(k));
                Plate(corners, new(0.62f, (mids[i] + mids[i + 1]) / 2 * 0.95f), false);
            }
        }
        else
        {
            // Rings around the top, with ridges that run to the rear.
            float[] rings = detail >= 2 ? [0, 0.30f, 0.60f, Inner] : scant ? [0, Inner] : [0, Inner * 0.6f, Inner];
            for (int k = 0; k + 1 < rings.Length; k++)
                for (int i = 0; i + 1 < turns.Length; i++)
                {
                    Vector2 p = Round(turns[i], rings[k]), q = Round(turns[i + 1], rings[k]), s = Round(turns[i + 1], rings[k + 1]), t = Round(turns[i], rings[k + 1]);
                    Quad(p, q, s, t);
                }
        }
        for (int i = 0; i + 1 < turns.Length; i++)
        {
            Vector2 p = Round(turns[i], Inner), q = Round(turns[i + 1], Inner), s = Round(turns[i + 1], 1), t = Round(turns[i], 1);
            if (a.Turtle && _r.ShellSaw > 0.02f && i > 0 && i + 1 < turns.Length)
            {
                (s, t) = (Saw(i + 1), Saw(i));
                Vector2 Saw(int k) => Round(turns[k], 1 + (k % 2 == 1 ? 0.17f : -0.02f) * _r.ShellSaw * Coat.Smooth(70, 130, turns[k]));
            }
            bool plates = _r.ShellPlates > 0.35f;
            Vector3 inside = plates ? seam : plate * 0.9f, outside = plate * (plates ? (i % 2 == 0 ? 1.12f : 0.92f) : 0.8f);
            if (a.Turtle && _r.ShellEdge > 0.02f) outside = Vector3.Lerp(outside, ink, _r.ShellEdge * (i % 2 == 0 ? 1 : 0.55f));
            int first = mesh.Mark.Points;
            foreach (var (at, color) in new[] { (p, inside), (q, inside), (s, outside), (t, outside) }) Point(OnShell(at.X, at.Y), color);
            Turned(first, first + 1, first + 2, Vector3.UnitY); Turned(first, first + 2, first + 3, Vector3.UnitY);
            if (a.Turtle) { BellyPlate(p, q, s, t); continue; }
            // The underside of the rim, back to the body.
            if (scant) continue;
            first = mesh.Mark.Points;
            foreach (var at in new[] { t, s }) Point(OnShell(at.X, at.Y), coat.Belly * 0.7f);
            foreach (var at in new[] { s, t }) Point(Under(at), coat.Belly * 0.55f);
            Turned(first, first + 1, first + 2, -Vector3.UnitY); Turned(first, first + 2, first + 3, -Vector3.UnitY);
        }
        mesh.SmoothNormals(mark.Points, mark.Indices);
        // Points that lie on each other get the same normal, the ones in the middle also with their mirror image.
        foreach (var group in Enumerable.Range(mark.Points, mesh.Mark.Points - mark.Points).GroupBy(i => ((int)MathF.Round(mesh[i].Position.X * 2000), (int)MathF.Round(mesh[i].Position.Y * 2000), (int)MathF.Round(mesh[i].Position.Z * 2000), mesh[i].Normal.Y > 0)))
        {
            var n = group.Aggregate(Vector3.Zero, (sum, i) => sum + mesh[i].Normal);
            if (group.Key.Item1 == 0) n.X = 0;
            foreach (int i in group) mesh[i] = mesh[i] with { Normal = Geo.SafeNormalize(n, Vector3.UnitY) };
        }

        Vector3 Under(Vector2 at) { var p = OnShell(at.X * 0.42f, at.Y * 0.60f); return p with { Y = OnShell(at.X, at.Y).Y - _r.ChestDepth * 0.03f }; }
        static Vector2 Round(float degrees, float radius) { var (sin, cos) = MathF.SinCos(degrees * MathF.PI / 180); return new(MathF.Max(0, sin * radius), cos * radius); }
        int Point(Vector3 p, Vector3 color) => mesh.Add(new(p, default, color, hips, Whole));

        void Plate(List<Vector2> corners, Vector2 middle, bool half)
        {
            if (drawn) corners = [.. corners.SelectMany((c, i) => new[] { c, (c + corners[(i + 1) % corners.Count]) / 2 })]; // room for the drawing
            float raised = 0.035f * _r.ShellPlates, peak = 0.065f * _r.ShellPlates;
            if (a.Turtle) (raised, peak) = (raised + 0.07f * _r.ShellKnobs, peak + 0.42f * _r.ShellKnobs + (half ? 0.22f * _r.ShellKeel : 0));
            int count = corners.Count, first = mesh.Mark.Points;
            for (int i = 0; i < count; i++) // what was added lies on the line between its neighbours, or gaps would open
                Point(drawn && i % 2 == 1 ? (OnShell(corners[i - 1].X, corners[i - 1].Y) + OnShell(corners[(i + 1) % count].X, corners[(i + 1) % count].Y)) / 2 : OnShell(corners[i].X, corners[i].Y), seam);
            int turn = 0;
            foreach (var c in corners)
            {
                var q = Vector2.Lerp(c, middle, 0.20f);
                if (half && c.X == 0) q.X = 0;
                var at = OnShell(q.X, q.Y, raised);
                Point(at, drawn ? Drawn(at, turn++ % 2 == 0) : plate);
            }
            int center = Point(OnShell(middle.X, middle.Y, peak), drawn && _r.ShellStar > 0.03f ? Vector3.Lerp(plate, ink, _r.ShellStar) : Vector3.Lerp(Vector3.Lerp(plate, coat.Horn, 0.30f), ink, a.Turtle ? 0.5f * Blot(OnShell(middle.X, middle.Y, peak)) : 0));
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                if (half && corners[i].X == 0 && corners[j].X == 0) continue; // the seam between the halves is not there
                Turned(first + i, first + j, first + count + j, Vector3.UnitY); Turned(first + i, first + count + j, first + count + i, Vector3.UnitY);
                Turned(first + count + i, first + count + j, center, Vector3.UnitY);
            }
        }

        float Blot(Vector3 at) => MathF.Min(0.92f, _r.ShellBlotch * 2.5f) * Coat.Smooth(-0.05f, 0.12f, coat.Cloud(at * 9.5f + new Vector3(3.1f, 0.4f, 0.2f)) + 0.10f + 0.7f * (_r.ShellBlotch - 0.55f));
        Vector3 Drawn(Vector3 at, bool ray)
        {
            var c = ray ? Vector3.Lerp(plate, ink, _r.ShellStar) : plate * (1 - 0.25f * _r.ShellStar);
            return Vector3.Lerp(c, ink, Blot(at));
        }

        // A walking turtle's shell is closed: from the edge down to the belly plate, and across to the middle.
        void BellyPlate(Vector2 p, Vector2 q, Vector2 s, Vector2 t)
        {
            // Skin shows where the legs and the head come out.
            Vector3 Wall(Vector2 at) => Vector3.Lerp(coat.Belly * 0.8f, coat.Plain * 0.42f, Coat.Smooth(0.40f, 0.62f, MathF.Abs(at.Y)));
            Vector3 below = a.UnderTurtle(q), beside = a.UnderTurtle(p);
            int first = mesh.Mark.Points;
            Point(OnShell(t.X, t.Y), Wall(p) * 0.8f); Point(OnShell(s.X, s.Y), Wall(q) * 0.8f); Point(below, Wall(q)); Point(beside, Wall(p));
            var out_ = new Vector3(p.X + q.X, -0.5f, p.Y + q.Y);
            Turned(first, first + 1, first + 2, out_); Turned(first, first + 2, first + 3, out_);
            first = mesh.Mark.Points;
            Point(beside, coat.Belly); Point(below, coat.Belly); Point(a.UnderTurtle(default), coat.Belly * 0.9f);
            Turned(first, first + 1, first + 2, -Vector3.UnitY);
        }

        void Quad(Vector2 p, Vector2 q, Vector2 s, Vector2 t)
        {
            int first = mesh.Mark.Points;
            foreach (var at in new[] { p, q, s, t }) Point(OnShell(at.X, at.Y, Ridge(at)), Vector3.Lerp(plate, coat.Horn, 0.8f * Ridge(at) / 0.07f));
            // From afar the rays run together into one colour.
            if (a.Turtle && _r.ShellPlates > 0.35f && _r.ShellStar > 0.03f) for (int i = first; i < first + 4; i++) mesh[i] = mesh[i] with { Color = Vector3.Lerp(mesh[i].Color, ink, 0.55f * _r.ShellStar) };
            if (a.Turtle && _r.ShellBlotch > 0.03f) for (int i = first; i < first + 4; i++) mesh[i] = mesh[i] with { Color = Vector3.Lerp(mesh[i].Color, ink, Blot(mesh[i].Position)) };
            Turned(first, first + 1, first + 2, Vector3.UnitY); Turned(first, first + 2, first + 3, Vector3.UnitY);
        }
        float Ridge(Vector2 at) => a.Turtle ? 0.16f * _r.ShellKnobs * MathF.Pow(MathF.Abs(MathF.Cos(at.X * MathF.PI * 2.6f)), 3) * Coat.Smooth(Inner, 0.6f, at.Length()) + 0.2f * _r.ShellKeel * Coat.Smooth(0.2f, 0, at.X) * Coat.Smooth(Inner, 0.6f, at.Length()) : 0.07f * (1 - _r.ShellPlates) * MathF.Pow(MathF.Abs(MathF.Cos(at.X * MathF.PI * 2.6f)), 3) * Coat.Smooth(Inner, 0.6f, at.Length());

        void Turned(int p, int q, int s, Vector3 way)
        {
            var n = Vector3.Cross(mesh[q].Position - mesh[p].Position, mesh[s].Position - mesh[p].Position);
            if (n.Length() < 1e-8f) return;
            if (Vector3.Dot(n, way) >= 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q);
        }
    }
}
