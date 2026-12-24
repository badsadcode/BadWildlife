using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Toes and claws.</summary>
internal sealed partial class Features
{
    /// <summary>Short rounded toes side by side. The middle ones reach furthest, which is what makes a paw round instead of a human foot.</summary>
    private void Toes(Leg leg)
    {
        float size = _r.FootSize;
        var foot = a[leg.Foot];
        uint bone = (uint)leg.Foot;
        int toes = detail switch { >= 3 => _r.Toes, 2 => Math.Min(_r.Toes, 3), _ => 1 };
        const float half = 0.90f; // of the paw's width, in foot sizes
        float wide = half / toes * 1.16f, tall = MathF.Min(toes == 1 ? 0.38f : 0.34f, wide * 1.05f);
        bool broad = _r.Toes == 2;
        for (int i = 0; i < toes; i++)
        {
            float side = toes == 1 ? 0 : (i + 0.5f) / toes * 2 - 1, reach = 1.25f - (toes > 2 ? 0.42f * side * side : 0.10f);
            var root = new Vector3(foot.X + side * half * 0.86f * size, 0.44f * size, foot.Z + 0.12f * size);
            var end = new Vector3(foot.X + side * half * (broad ? 1.12f : 1.02f) * size, tall * 0.92f * size, foot.Z + (reach - tall * 0.62f) * size);
            var tip = end + new Vector3(0, -tall * 0.22f, tall * 0.62f) * size;
            Tube([At(root, 1.02f, 1.10f), At(end, 0.94f, 0.92f)], detail >= 3 ? 6 : 5, (s, k) => Skin(s == 0 ? root : end) * (s == 0 ? 0.70f : MathF.Abs(MathF.Cos(k * MathF.Tau / 6)) > 0.7f ? 0.88f : 1), tip, Skin(tip), bone, Whole);
            if (detail < 3) continue;
            if (broad) // a camel's nail on top of the end of each toe
                Tube([new(end + new Vector3(0, tall * 0.30f, tall * 0.10f) * size, Vector3.UnitX * size * 0.17f, new Vector3(0, 0.80f, -0.6f) * size * 0.16f, bone, Whole)], 4, (_, _) => coat.Foot, tip + new Vector3(0, 0.12f, 0.10f) * size, coat.Foot * 0.8f, bone, Whole);
            else if (_r.Claws > 0.015f)
            {
                var claw = tip + new Vector3(0, 0.10f, -0.10f) * size;
                var point = new Vector3(claw.X + side * size * 0.05f, MathF.Max(0.004f, claw.Y - _r.Claws * 0.45f), claw.Z + _r.Claws);
                Tube([new(claw, Vector3.UnitX * size * 0.09f, Vector3.Normalize(new Vector3(0, point.Z - claw.Z, claw.Y - point.Y)) * size * 0.11f, bone, Whole)], 3, (_, _) => coat.Horn, point, coat.Horn, bone, Whole);
            }
        }

        Ring At(Vector3 center, float across, float up) => new(center, Vector3.UnitX * wide * size * across, Vector3.UnitY * tall * size * up, bone, Whole);

        // The leg's own colour at that place.
        Vector3 Skin(Vector3 p)
        {
            Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
            parts[(int)Part.Foot] = 1;
            return coat.Pattern(p, Vector3.Normalize(new Vector3(0.3f, 0.7f, 0.6f)), parts, inside: false);
        }
    }
}
