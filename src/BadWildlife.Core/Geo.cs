using System.Globalization;
using System.Numerics;

namespace BadWildlife.Core;

public static class Geo
{
    /// <summary>Two unit vectors perpendicular to <paramref name="t"/>, with n × b = t.</summary>
    public static (Vector3 N, Vector3 B) Frame(Vector3 t)
    {
        var helper = MathF.Abs(t.X) < 0.8f ? Vector3.UnitX : Vector3.UnitZ;
        var b = Vector3.Normalize(Vector3.Cross(t, helper));
        return (Vector3.Cross(b, t), b);
    }

    public static Vector3 SafeNormalize(Vector3 v, Vector3 fallback) =>
        v.LengthSquared() > 1e-12f ? Vector3.Normalize(v) : fallback;

    /// <summary>Shares of the corners in the point of a triangle that is closest to <paramref name="p"/>.</summary>
    public static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a, bp = p - b, cp = p - c;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap), d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp), d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d1 <= 0 && d2 <= 0) return Vector3.UnitX;
        if (d3 >= 0 && d4 <= d3) return Vector3.UnitY;
        if (d6 >= 0 && d5 <= d6) return Vector3.UnitZ;
        float vc = d1 * d4 - d3 * d2, vb = d5 * d2 - d1 * d6, va = d3 * d6 - d5 * d4;
        if (vc <= 0 && d1 >= 0 && d3 <= 0) { float t = d1 / MathF.Max(d1 - d3, 1e-12f); return new(1 - t, t, 0); }
        if (vb <= 0 && d2 >= 0 && d6 <= 0) { float t = d2 / MathF.Max(d2 - d6, 1e-12f); return new(1 - t, 0, t); }
        if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) { float t = (d4 - d3) / MathF.Max(d4 - d3 + (d5 - d6), 1e-12f); return new(0, 1 - t, t); }
        float sum = MathF.Max(va + vb + vc, 1e-20f);
        return new(va / sum, vb / sum, vc / sum);
    }

    /// <summary>sRGB hex to linear RGB.</summary>
    public static Vector3 Color(string hex)
    {
        var s = hex.AsSpan().TrimStart('#');
        if (s.Length == 8) s = s[2..]; // #AARRGGBB
        if (s.Length != 6 || !uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint v))
            throw new FormatException($"'{hex}' is not a #RRGGBB colour.");
        return new Vector3(ToLinear((v >> 16) & 255), ToLinear((v >> 8) & 255), ToLinear(v & 255));
        static float ToLinear(uint c) => SrgbToLinear(c / 255f);
    }

    /// <summary>Mixes two hex colours as they look, not as light.</summary>
    public static string MixHex(string a, string b, float share)
    {
        Vector3 x = Color(a), y = Color(b);
        return "#" + string.Concat(Enumerable.Range(0, 3).Select(i => ((int)MathF.Round((LinearToSrgb(x[i]) * (1 - share) + LinearToSrgb(y[i]) * share) * 255)).ToString("X2", CultureInfo.InvariantCulture)));
    }

    public static float SrgbToLinear(float c) => c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f);
    public static float LinearToSrgb(float c) =>
        Math.Clamp(c <= 0.0031308f ? c * 12.92f : 1.055f * MathF.Pow(c, 1 / 2.4f) - 0.055f, 0, 1);
}
