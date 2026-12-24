using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Wings of skin, hooked toes, and the odd things bats grow on their faces to hear better.</summary>
internal sealed partial class Features
{
    private void BuildBat()
    {
        if (_r.TailLength > 0.12f && detail >= 1) Tail(a.Tails[0]);
        if (_r.SpikeSize > 0.01f) Spikes();
        Nose();
        if (_r.NoseLeaf > 0.05f && detail >= 1) NoseLeaf();
        var left = mesh.Mark;
        BatWings(a.Arms!);
        if (_r.Fangs > 0.01f && detail >= 1) Fangs();
        Ear();
        if (_r.Tragus > 0.05f && detail >= 2) Tragus();
        if (detail >= 1) Eye();
        if (_r.HornLength > 0.02f) Horn();
        if (detail >= 1) BatToes(a.Legs.First(l => l.Left));
        mesh.Mirror(left, Opposite);
    }

    private void BatWings(BatWing wing)
    {
        uint chest = (uint)a["Chest"], hips = (uint)a["Hips"], first = (uint)a["WingL"];
        uint thigh = (uint)a["HindUpperL"], shin = (uint)a["HindLowerL"];
        var (at, end) = (wing.At, wing.End);
        var leg = a.Legs.First(l => l.Left);
        Vector3 shoulder = at[0], elbow = at[1], wrist = at[2], ankle = a[leg.Shank];
        float thick = 0.055f * MathF.Sqrt(_r.Wings);
        // Shares of the bones at one point of the skin.
        var shares = new float[a.Bones.Count];

        // From the arm back to the ankle, and from the flank out to the fifth finger.
        int rows = _ornament switch { 3 => 4, _ => 2 };
        float[] columns = _ornament >= 3 ? [0, 0.25f, 0.5f, 1] : [0, 0.5f, 1];
        int middle = a["SkinAL"], rear = a["SkinBL"];
        Sheet(columns, rows, (u, v) =>
        {
            // Evenly shared between the flank, the bones in the middle, and the finger.
            float across = u <= 0.5f ? u * 2 : 2 - u * 2, down = v <= 0.5f ? v * 2 : 1, back = v <= 0.5f ? 0 : v * 2 - 1;
            shares[middle] += across * down * (1 - back);
            shares[rear] += across * back;
            shares[u < 0.5f ? (int)first : (int)first + 1] += across * (1 - down);
            if (u < 0.5f) ShareFlank(v, 1 - across); else if (u > 0.5f) ShareFinger(7, v, 1 - across);
            return BatWing.Stretched(u, v, shoulder, elbow, wrist, a.WingHip, ankle, at[8], end[8]);
        });
        // Between the fingers.
        foreach (int f in (ReadOnlySpan<int>)[7, 5])
            Sheet(_ornament >= 2 ? [0, 0.5f, 1] : [0, 1], rows, (u, v) =>
            {
                float within = v * (1 - 0.16f * v * MathF.Sin(MathF.PI * u));
                ShareFinger(f, v, 1 - u);
                ShareFinger(f - 2, v, u);
                return Vector3.Lerp(Finger(f, within), Finger(f - 2, within), u);
            });
        // In front of the elbow.
        if (_ornament >= 1)
        {
            var neck = shoulder + new Vector3(-_r.ChestWidth * 0.12f, 0, 0.18f);
            Sheet([0, 0.5f, 1], 1, (u, v) =>
            {
                shares[u == 0 ? chest : u < 1 ? first : first + 1] += 1;
                var arm = u == 0 ? shoulder : u < 1 ? elbow : wrist;
                var edge = u == 0 ? neck : u < 1 ? Vector3.Lerp(elbow, (neck + wrist) / 2, 0.75f) : wrist;
                return Vector3.Lerp(edge, arm, v);
            });
        }
        // From leg to leg, with the tail in the middle.
        if (_r.TailSkin > 0.03f && _ornament >= 1)
        {
            float tail = MathF.Max(_r.TailLength, 0.05f), reach = MathF.Max(tail * 0.94f, (a.TailRoot.Z - ankle.Z) * 0.62f * _r.TailSkin);
            Sheet([0, 0.5f, 1], _ornament >= 2 ? 2 : 1, (u, v) =>
            {
                float along = MathF.Min(1, v * reach / tail);
                var middle = along < 1 ? a.TailPoint(along) : a.TailRoot + a.TailDirection * v * reach;
                var side = LegLine(v);
                int bone = Math.Clamp((int)(along * a.TailBones), 0, a.TailBones - 1);
                shares[v < 0.01f ? (int)hips : a.Tails[0].Bones[bone]] += 1 - u;
                shares[v < 0.01f ? hips : v < 0.55f ? thigh : shin] += u;
                var p = Vector3.Lerp(middle, side, u);
                return p + new Vector3(0, 0, 0.14f * v * v * MathF.Sin(MathF.PI * u) * _r.LegLength);
            });
        }

        int sides = _ornament >= 3 ? 5 : _ornament == 2 ? 4 : 3;
        var paint = coat.WingsTip;
        if (_ornament >= 1) Rod(shoulder - Vector3.UnitX * _r.ChestWidth * 0.12f, elbow, thick * 1.9f, thick * 1.05f, 0);
        Rod(elbow, wrist, thick * 1.35f, thick * 0.75f, 1);
        if (_ornament >= 1)
            for (int i = 3; i < at.Length; i++) Rod(at[i], end[i], thick * (i % 2 == 1 ? 0.62f : 0.45f), thick * (i % 2 == 1 ? 0.45f : 0.16f), i);
        if (_ornament >= 2)
        {
            Rod(at[2], Vector3.Lerp(at[2], end[2], 0.72f), thick * 0.8f, thick * 0.55f, 2);
            var tip = Vector3.Lerp(at[2], end[2], 0.68f);
            Limb([tip, tip + (end[2] - tip) * 0.7f - Vector3.UnitY * 0.01f, end[2] - Vector3.UnitY * 0.09f * _r.Wings], thick * 0.42f, thick * 0.26f, 3, coat.Foot, coat.Foot, first + 2);
        }

        Vector3 Finger(int f, float v) => v < 0.5f ? Vector3.Lerp(at[f], end[f], v * 2) : Vector3.Lerp(at[f + 1], end[f + 1], v * 2 - 1);
        void ShareFinger(int f, float v, float share)
        {
            float outer = Coat.Smooth(0.40f, 0.60f, v);
            shares[first + f] += share * (1 - outer);
            shares[first + f + 1] += share * outer;
        }
        void ShareFlank(float v, float share)
        {
            float rear = Coat.Smooth(0.15f, 0.40f, v), leg = Coat.Smooth(0.52f, 0.70f, v);
            shares[chest] += share * (1 - rear);
            shares[hips] += share * rear * (1 - leg);
            shares[v < 0.8f ? thigh : shin] += share * leg;
        }
        Vector3 LegLine(float v) => v < 0.5f ? Vector3.Lerp(a[leg.Upper], a[leg.Lower], v * 2) : Vector3.Lerp(a[leg.Lower], ankle, v * 2 - 1);

        // A grid with an upper and a lower face.
        void Sheet(float[] across, int deep, Func<float, float, Vector3> point)
        {
            int wide = across.Length - 1;
            foreach (int face in (ReadOnlySpan<int>)[1, -1])
            {
                var mark = mesh.Mark;
                for (int i = 0; i <= wide; i++)
                    for (int j = 0; j <= deep; j++)
                    {
                        Array.Clear(shares);
                        float u = across[i], v = j / (float)deep;
                        var p = point(u, v);
                        var (joints, weights) = Animal.Strongest(shares);
                        // Thinner and lighter away from the bones.
                        float thin = MathF.Sin(MathF.PI * u) * MathF.Sin(MathF.PI * MathF.Min(1, 0.15f + v * 0.85f));
                        mesh.Add(new(p, default, coat.Wings * (0.82f + 0.30f * thin) * (face > 0 ? 1 : 0.92f), joints, weights));
                    }
                for (int i = 0; i < wide; i++)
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
                    if (n.Length() < 1e-6f) return; // fingers start in one point
                    if (n.Y * face > 0) mesh.Triangle(p, q, s); else mesh.Triangle(p, s, q);
                }
            }
        }

        void Rod(Vector3 from, Vector3 to, float start, float finish, int bone)
        {
            var axis = Vector3.Normalize(to - from);
            var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, axis));
            var up = Vector3.Cross(axis, right);
            uint own = first + (uint)bone;
            var rings = new List<Ring> { new(from, right * start, up * start, own, Whole) };
            if (_ornament >= 3 && bone < 2) rings.Add(new(Vector3.Lerp(from, to, 0.35f), right * start * 0.95f, up * start * 0.95f, own, Whole));
            rings.Add(new(Vector3.Lerp(from, to, 0.97f), right * finish, up * finish, own, Whole));
            Tube(rings, bone < 2 ? sides : 3, (_, _) => paint, to + axis * finish * 0.8f, paint, own, Whole);
        }
    }

    /// <summary>Five hooks in a row, all pointing the same way: made for hanging.</summary>
    private void BatToes(Leg leg)
    {
        int toes = detail >= 3 ? _r.Toes : detail == 2 ? Math.Min(3, _r.Toes) : 1;
        Vector3 ankle = a[leg.Shank], foot = a[leg.Foot], ahead = Vector3.Normalize(foot - ankle), side = Vector3.Cross(Vector3.UnitY, ahead);
        float size = _r.FootSize, thick = size * (detail >= 2 ? 0.15f : 0.4f);
        for (int i = 0; i < toes; i++)
        {
            float across = toes == 1 ? 0 : i / (toes - 1f) - 0.5f;
            var root = foot + side * across * size * 0.85f - ahead * size * 0.1f;
            var direction = Vector3.Normalize(ahead + side * across * 0.5f);
            Limb([root, root + direction * size * 0.55f + Vector3.UnitY * size * 0.05f, (root + direction * size * 1.05f) with { Y = 0.006f }], thick, thick * 0.7f, 3, coat.WingsTip, coat.Foot, (uint)leg.Foot);
        }
    }

    /// <summary>A horseshoe around the nostrils and a blade of skin that stands up behind them.</summary>
    private void NoseLeaf()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, size = _r.HeadSize * 0.95f * _r.NoseLeaf;
        Vector3 ahead = a.HeadForward, up = a.HeadUp;
        var color = coat.Nose;
        var front = a.Nose + ahead * tip * 0.05f;
        if (detail >= 2)
        {
            var tall = Vector3.Cross(ahead, Vector3.UnitX);
            float round = tip * (0.85f + 0.45f * _r.NoseLeaf);
            Tube([new(front - ahead * tip * 0.3f, Vector3.UnitX * round * 0.8f, tall * round * 0.7f, _head, Whole), new(front + ahead * tip * 0.18f, Vector3.UnitX * round, tall * round * 0.85f, _head, Whole)], detail >= 3 ? 8 : 6, (_, _) => color, front + ahead * tip * 0.02f, color * 0.55f, _head, Whole);
        }
        var lean = Vector3.Normalize(up - ahead * 0.35f);
        var thin = Vector3.Cross(Vector3.UnitX, lean);
        var root = front + up * tip * 0.35f - ahead * tip * 0.25f;
        float wide = MathF.Max(tip * 0.9f, size * 0.34f);
        var rings = new List<Ring> { At(0, 0.65f), At(0.40f, 1) };
        if (detail >= 3) rings.Add(At(0.70f, 0.55f));
        Tube(rings, 4, (s, _) => color * (1 - 0.10f * s), root + lean * size, color, _head, Whole);

        Ring At(float t, float share) => new(root + lean * size * t, Vector3.UnitX * wide * share, -thin * size * 0.07f, _head, Whole);
    }

    /// <summary>The little spear that stands in front of a bat's ear hole.</summary>
    private void Tragus()
    {
        uint bone = (uint)a["EarL"];
        float splay = _r.EarSplay * MathF.PI / 180 * 0.7f, size = _r.EarLength * (0.22f + 0.25f * _r.Tragus);
        var axis = Vector3.Normalize(a.HeadUp * MathF.Cos(splay) + Vector3.UnitX * MathF.Sin(splay) + a.HeadForward * 0.15f);
        var root = a[a["EarL"]] + a.HeadForward * _r.EarWidth * 0.30f;
        var right = Vector3.Normalize(Vector3.Cross(a.HeadForward, axis));
        Tube([new(root, right * size * 0.16f, Vector3.Cross(axis, right) * size * 0.10f, bone, Whole), new(root + axis * size * 0.5f, right * size * 0.15f, Vector3.Cross(axis, right) * size * 0.08f, bone, Whole)], 3, (_, _) => coat.InnerEar * 0.8f, root + axis * size, coat.InnerEar * 0.8f, bone, Whole);
    }
}
