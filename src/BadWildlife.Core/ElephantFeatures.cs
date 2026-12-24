using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What only elephants and mammoths have: flat ears, long tusks, round soles and a trunk with two nostrils.</summary>
internal sealed partial class Features
{
    // Outlines as (backwards, upwards) in ear heights, from the top of the hinge over the back to its lower end.
    private static readonly (float Back, float Up)[] African = [(0, 0.34f), (0.16f, 0.50f), (0.42f, 0.55f), (0.66f, 0.44f), (0.76f, 0.17f), (0.66f, -0.10f), (0.47f, -0.32f), (0.28f, -0.45f), (0.12f, -0.36f), (0, -0.16f)];
    private static readonly (float Back, float Up)[] Asian = [(0, 0.34f), (0.16f, 0.42f), (0.36f, 0.42f), (0.54f, 0.32f), (0.60f, 0.10f), (0.55f, -0.14f), (0.44f, -0.38f), (0.31f, -0.55f), (0.16f, -0.38f), (0, -0.16f)];

    private void FlapEar()
    {
        uint bone = (uint)a["EarL"];
        float size = _r.EarFlap;
        var hinge = field.Surface(a[(int)bone], Vector3.UnitX) - Vector3.UnitX * 0.02f;
        var back = Vector3.Normalize(new Vector3(0.42f, 0, -0.91f));
        var outside = Vector3.Normalize(new Vector3(0.91f, 0, 0.42f));
        int[] kept = detail >= 2 ? [0, 1, 2, 3, 4, 5, 6, 7, 8, 9] : detail == 1 ? [0, 2, 4, 6, 7, 9] : [0, 3, 5, 7];
        float[] rows = detail >= 3 ? [0.55f, 1] : [1];
        foreach (int face in (ReadOnlySpan<int>)[1, -1])
        {
            var mark = mesh.Mark;
            int middle = Point(0.02f, 0.08f, 0);
            foreach (float row in rows)
                foreach (int i in kept)
                {
                    var (b, u) = (African[i], Asian[i]);
                    Point((u.Back + (b.Back - u.Back) * _r.EarRoundness) * row, 0.08f + (u.Up + (b.Up - u.Up) * _r.EarRoundness - 0.08f) * row, row);
                }
            for (int k = 0; k < kept.Length; k++)
            {
                int next = (k + 1) % kept.Length;
                Face(middle, middle + 1 + k, middle + 1 + next);
                for (int row = 1; row < rows.Length; row++)
                {
                    int p = middle + 1 + (row - 1) * kept.Length, q = p + kept.Length;
                    Face(p + k, q + k, q + next);
                    Face(p + k, q + next, p + next);
                }
            }
            mesh.SmoothNormals(mark.Points, mark.Indices);

            int Point(float away, float up, float rim)
            {
                // Hollow like a shallow dish, and the lower corner hangs a little inwards.
                float dish = 0.10f * MathF.Sin(MathF.Min(1, away / 0.75f) * MathF.PI) - 0.10f * MathF.Max(0, -up) * away;
                var at = hinge + (back * away + Vector3.UnitY * (up - 0.13f) + outside * dish) * size + outside * face * 0.005f * (1.2f - rim);
                var color = Vector3.Lerp(coat.EarBack(0), coat.InnerEar, face > 0 ? 0.20f + 0.40f * Coat.Smooth(0.6f, 1, rim) : 0.15f);
                return mesh.Add(new(at, default, color * (face > 0 ? 1 : 0.85f), bone, Whole));
            }

            void Face(int p, int q, int s)
            {
                bool ahead = Vector3.Dot(Vector3.Cross(mesh[q].Position - mesh[p].Position, mesh[s].Position - mesh[p].Position), outside) > 0;
                if (ahead == face > 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q);
            }
        }
    }

    private void LongTusk()
    {
        const float degree = MathF.PI / 180;
        float length = _r.TuskLength, thick = MathF.Min(0.045f, 0.018f + length * 0.035f);
        int rings = detail switch { 3 => 4 + (int)(MathF.Abs(_r.TuskCurl) / 40), 2 => 3 + (int)(MathF.Abs(_r.TuskCurl) / 80), 1 => 2 + (int)(MathF.Abs(_r.TuskCurl) / 110), _ => 2 };
        var face = _r.Trunked ? a.TrunkPoint(0) : a.Nose - a.HeadForward * _r.MuzzleThickness;
        float half = _r.Trunked ? _r.TrunkThickness : _r.MuzzleThickness;
        var at = face + Vector3.UnitX * half * 0.72f - a.HeadUp * half * 0.10f + a.HeadForward * thick * 0.5f;
        var path = new List<Vector3>();
        const int small = 6;
        for (int i = 0; i <= rings * small; i++)
        {
            if (i % small == 0) path.Add(at);
            float t = (i + 0.5f) / (rings * small);
            float pitch = (-_r.HeadAngle * 0.85f + _r.TuskCurl * t) * degree, aside = _r.TuskSpread * (1 - 1.9f * t) * degree;
            at += new Vector3(MathF.Sin(aside), MathF.Sin(pitch) * MathF.Cos(aside), MathF.Cos(pitch) * MathF.Cos(aside)) * length / (rings * small);
        }
        Limb([.. path], thick, thick * 0.35f, detail switch { 3 => 6, 2 => 5, 1 => 4, _ => 3 }, coat.Horn * 0.85f, coat.Horn);
    }

    /// <summary>A broad flat sole under the leg, with toenails around its front.</summary>
    private void Sole(Leg leg)
    {
        float size = _r.FootSize;
        var foot = a[leg.Foot];
        uint bone = (uint)leg.Foot;
        var center = new Vector3(foot.X, 0, foot.Z + size * 0.06f);
        var rings = new List<Ring> { At(0.80f, 0.70f), At(0.38f, 1.0f), At(0.01f, 1.03f) };
        if (detail < 3) rings.RemoveAt(1);
        Tube(rings, detail >= 3 ? 8 : 6, (s, _) => coat.Sole * (s == rings.Count - 1 ? 0.8f : 1), center + Vector3.UnitY * 0.001f, coat.Sole * 0.5f, bone, Whole);
        if (detail < 3) return;
        for (int i = 0; i < 4; i++)
        {
            float around = (i - 1.35f) * 0.62f;
            var ahead = new Vector3(MathF.Sin(around), 0, MathF.Cos(around));
            var nail = center + ahead * size * 0.95f + Vector3.UnitY * size * 0.24f;
            Tube([new(nail - ahead * size * 0.08f, Vector3.Cross(Vector3.UnitY, ahead) * size * 0.20f, Vector3.UnitY * size * 0.21f, bone, Whole)], 5, (_, _) => coat.Foot, nail + ahead * size * 0.13f - Vector3.UnitY * size * 0.06f, coat.Foot, bone, Whole);
        }

        Ring At(float height, float wide) => new(center + Vector3.UnitY * size * height, Vector3.UnitX * size * wide, Vector3.UnitZ * size * wide, bone, Whole);
    }

    private void TrunkTip()
    {
        if (detail < 3) return;
        var mark = mesh.Mark;
        uint bone = (uint)a[$"Trunk{Anatomy.TrunkBones}"];
        var axis = Vector3.Normalize(a.TrunkPoint(1) - a.TrunkPoint(0.96f));
        float size = a.TrunkRadius(1);
        var up = Vector3.Cross(axis, Vector3.UnitX);
        var at = field.Surface(a.TrunkPoint(1) + Vector3.UnitX * size * 0.36f, axis);
        Tube([new(at - axis * size * 0.10f, Vector3.UnitX * size * 0.25f, up * size * 0.42f, bone, Whole)], 5, (_, _) => coat.Nose, at + axis * size * 0.08f, coat.Nose, bone, Whole);
        mesh.Mirror(mark, Opposite);
    }
}
