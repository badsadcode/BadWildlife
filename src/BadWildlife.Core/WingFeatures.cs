using System.Numerics;

namespace BadWildlife.Core;

/// <summary>The wings of griffins and dragons, built folded; <see cref="WingRig"/> opens them.</summary>
internal sealed partial class Features
{
    private void Wings(WingRig rig)
    {
        bool skin = _r.WingsSkin > 0.5f;
        uint wing = (uint)a["WingL"], fore = (uint)a["ForearmL"], fan = (uint)a["FanAL"];
        float size = _r.Wings, thick = size * (skin ? 0.018f : 0.030f);
        var bone = skin ? coat.WingsTip : coat.Wings;
        int sides = _ornament >= 3 ? 5 : _ornament == 2 ? 4 : 3;

        var plane = Flank(rig);
        // Starts behind the joint, which is inside the body whether the wing is open or not.
        Bone(rig.Shoulder - Vector3.Normalize(rig.Elbow - rig.Shoulder) * _r.ChestWidth * 0.18f, Place(rig.Elbow), thick * 1.7f, thick, wing);
        Bone(Place(rig.Elbow), Place(rig.Wrist), thick * 1.05f, thick * 0.8f, fore);
        if (!skin && _ornament >= 1) Bone(Place(rig.Wrist), Place(rig.Fan(WingRig.Fans - 1, 0.28f)), thick * 0.85f, thick * 0.35f, fan + WingRig.Fans - 1);
        // The skin in front of the elbow, a line while the wing is folded.
        if (_ornament >= 1) Sheet([(rig.Shoulder, wing), (rig.Elbow, fore), (rig.Wrist, fore)], [(0, 1, 2)], skin ? coat.Wings * 0.9f : coat.Wings);
        if (skin) Skin(); else Feathers();

        void Feathers()
        {
            int flight = _ornament switch { 3 => 15, 2 => 11, 1 => 8, _ => 5 };
            float half = MathF.Min(size * 0.60f / flight, size * 0.06f) * (0.75f + 0.25f * _r.WingsWidth);
            for (int i = 0; i < flight; i++)
            {
                float u = 0.25f + (WingRig.Fans - 1.25f) * i / (flight - 1);
                // The outermost feathers are the longest but one, and slim.
                Feather(u, 0.02f, 1 - 0.10f * MathF.Max(0, u - 3.4f), half * (u > 2 ? 0.95f : 1.15f), 0, i % 2 == 0 ? 1 : 0.88f, coat.WingsTip);
            }
            if (_ornament >= 1) Cover(flight * 2 / 3, 0.56f, 0.014f, 0.97f);
            if (_ornament >= 2) Cover(flight * 3 / 5, 0.32f, 0.028f, 1.06f);
            if (_ornament >= 2) Cover(flight / 2, 0.42f, -0.020f, 0.95f); // underneath, around the arm

            void Cover(int count, float reach, float above, float shade)
            {
                float wide = MathF.Min(size * 0.52f / count, size * 0.06f) * (0.75f + 0.25f * _r.WingsWidth);
                for (int i = 0; i < count; i++)
                {
                    float u = 0.12f + (WingRig.Fans - 1.3f) * i / (count - 1);
                    Feather(u, 0, reach, wide, above, i % 2 == 0 ? shade : shade * 0.94f, Vector3.Lerp(coat.Wings, coat.WingsTip, 0.45f));
                }
            }
        }

        // A flat blade with an upper and a lower face.
        void Feather(float u, float from, float to, float half, float above, float shade, Vector3 tip)
        {
            above += (WingRig.Fans - u) * 0.0025f; // each lies on its neighbour further out
            (float T, float Wide)[] rows = _ornament >= 3 && to > 0.5f ? [(0, 0.45f), (0.45f, 0.95f), (0.86f, 0.80f)] : [(0, 0.5f), (0.72f, 1)];
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                foreach (var (t, wide) in rows)
                    foreach (int edge in (ReadOnlySpan<int>)[-1, 1])
                        Point(t, edge * half * wide, face);
                int end = Point(1, 0, face), last = mark.Points + (rows.Length - 1) * 2;
                for (int row = mark.Points; row < last; row += 2) { Face(row, row + 1, row + 3); Face(row, row + 3, row + 2); }
                Face(last, last + 1, end);
                mesh.SmoothNormals(mark.Points, mark.Indices);

                void Face(int p, int q, int s) { if (face > 0) mesh.Triangle(p, s, q); else mesh.Triangle(p, q, s); }
            }

            int Point(float t, float ahead, int face)
            {
                var color = Vector3.Lerp(coat.Wings, tip, Coat.Smooth(0.45f, 0.95f, t)) * shade * (face > 0 ? 1 : 0.85f);
                return Fan(u, from + (to - from) * t, ahead, above + face * 0.001f, color);
            }
        }

        void Skin()
        {
            float[] rows = _ornament >= 2 ? [0, 0.5f, 1] : [0, 1];
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                int columns = (WingRig.Fans - 1) * 2 + 1;
                for (int c = 0; c < columns; c++)
                    foreach (float t in rows)
                        // Between two fingers the edge is drawn in.
                        Fan(c / 2f, t * (c % 2 == 0 ? 1 : 1 - 0.22f * t), 0, face * 0.0015f, coat.Wings * (c % 2 == 0 ? 0.80f : 1) * (1 - 0.15f * t) * (face > 0 ? 1 : 0.9f));
                for (int c = 0; c + 1 < columns; c++)
                    for (int k = 0; k + 1 < rows.Length; k++)
                    {
                        int p = mark.Points + c * rows.Length + k, q = p + rows.Length;
                        bool hinge = k == 0 && c >= 4; // fingers start in one point
                        if (!hinge) Face(p, q, q + 1);
                        Face(p, q + 1, p + 1);
                    }
                mesh.SmoothNormals(mark.Points, mark.Indices);

                void Face(int p, int q, int s) { if (face > 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q); }
            }
            if (_ornament >= 1)
                for (int i = 1; i < WingRig.Fans; i++) Bone(Place(rig.Fan(i, 0)), Place(rig.Fan(i, 1.03f)), thick * (i == 1 ? 0.35f : 0.55f), thick * 0.22f, fan + (uint)i);
            // The thumb's claw.
            if (_ornament >= 2)
            {
                var ahead = Vector3.Normalize(Vector3.UnitZ - Vector3.UnitY * 0.5f);
                Bone(Place(rig.Wrist), Place(rig.Wrist) + ahead * size * 0.06f, thick * 0.7f, thick * 0.1f, fore, coat.Horn);
            }
        }

        int Fan(float u, float along, float ahead, float above, Vector3 color)
        {
            var (low, share) = WingRig.Between(u);
            uint first = fan + (uint)low;
            var (joints, weights) = share < 0.01f ? (first, Whole) : share > 0.99f ? (first + 1, Whole) : (first | first + 1 << 8, new Vector4(1 - share, share, 0, 0));
            return mesh.Add(new(Place(rig.Fan(u, along, ahead)) + WingRig.Upper * above, default, color, joints, weights));
        }

        void Sheet((Vector3 At, uint Bone)[] points, (int, int, int)[] faces, Vector3 color)
        {
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                foreach (var (at, own) in points) mesh.Add(new(Place(at) + WingRig.Upper * face * 0.002f, default, color, own, Whole));
                foreach (var (p, q, s) in faces)
                    if (face > 0) mesh.Triangle(mark.Points + p, mark.Points + q, mark.Points + s); else mesh.Triangle(mark.Points + p, mark.Points + s, mark.Points + q);
                for (int i = 0; i < points.Length; i++) mesh[mark.Points + i] = mesh[mark.Points + i] with { Normal = WingRig.Upper * face };
            }
        }

        void Bone(Vector3 from, Vector3 to, float start, float end, uint own, Vector3? color = null)
        {
            var axis = Vector3.Normalize(to - from);
            var right = Vector3.Normalize(Vector3.Cross(WingRig.Upper, axis));
            var up = Vector3.Cross(axis, right);
            var paint = color ?? bone;
            if (!skin) { from -= WingRig.Upper * thick * 0.35f; to -= WingRig.Upper * thick * 0.35f; } // below the covering feathers
            // Joints bend too sharply for one skin, so each bone narrows towards both ends and sits in the next.
            var rings = new List<Ring> { At(0.90f, end) };
            if (_ornament >= 2 && start > thick * 0.6f) rings.InsertRange(0, [At(0, start * 0.45f), At(0.22f, start)]);
            else rings.Insert(0, At(0, start));
            Tube(rings, sides, (_, _) => paint, to + axis * end * 0.8f, paint, own, Whole);

            Ring At(float t, float radius) => new(Vector3.Lerp(from, to, t), right * radius, up * radius * 0.7f, own, Whole);
        }

        Vector3 Place(Vector3 p) => p with { X = plane.X + plane.Y * p.Y + plane.Z * p.Z };
    }

    /// <summary>
    /// The plane that lies closest to the flank without cutting into it: x = X + Y·y + Z·z. The wing has to stay flat, or
    /// its feathers would pass through each other.
    /// </summary>
    private Vector3 Flank(WingRig rig)
    {
        var points = new List<Vector3>();
        for (float u = 0; u <= WingRig.Fans - 1; u += 0.5f)
            for (float t = 0; t <= 1; t += 0.125f)
                if (rig.Fan(u, t) with { X = 0 } is var middle && field.Distance(middle) < 0) points.Add(Surface(middle, Vector3.UnitX));
        var best = new Vector3(rig.Shoulder.X, 0, 0);
        float least = float.MaxValue;
        for (float tilt = -0.6f; tilt <= 0.01f; tilt += 0.05f)
            for (float back = -0.2f; back <= 0.21f; back += 0.05f)
            {
                if (points.Count == 0) break;
                float x = points.Max(p => p.X - tilt * p.Y - back * p.Z), gap = points.Sum(p => x + tilt * p.Y + back * p.Z - p.X);
                if (gap < least) (least, best) = (gap, new Vector3(x + 0.016f, tilt, back));
            }
        return best;
    }
}
