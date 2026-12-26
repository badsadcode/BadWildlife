using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What a turtle's head has besides the usual. Its shell is in SeaReptileFeatures, next to that of its relatives in the sea.</summary>
internal sealed partial class Features
{
    /// <summary>The point of the upper beak.</summary>
    private void TurtleHook()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, size = tip * (0.40f + 0.75f * _r.SeaBeak);
        var at = Surface(a.HeadPoint(0, a.Mouth.Height + tip * 0.45f, MouthEnd - tip * 1.4f), a.HeadForward);
        var horn = coat.Face * 0.85f;
        Tube([new(at + a.HeadUp * size * 0.35f - a.HeadForward * size * 0.35f, -Vector3.UnitX * size * 0.7f, Vector3.Normalize(a.HeadUp * 0.5f + a.HeadForward) * size * 0.55f, _head, Whole)], detail >= 2 ? 6 : 4,
            (_, _) => horn, at - a.HeadUp * (tip * 0.45f + size * 0.30f) + a.HeadForward * size * 0.05f, horn * 0.7f, _head, Whole);
    }

    /// <summary>An alligator snapper's: a pink worm with two ends, on a tongue that is otherwise the colour of the mud.</summary>
    private void Lure(Vector3 root, uint low, uint high)
    {
        float hs = _r.HeadSize, thick = hs * 0.07f;
        Vector3 ahead = a.HeadForward, up = a.HeadUp, foot = root + ahead * hs * 0.75f, knot = foot + up * hs * 0.16f + ahead * hs * 0.08f;
        Ring Around(Vector3 at, float size, uint bone) => new(at, Vector3.UnitX * size, ahead * size, bone, Whole);
        Tube([Around(foot - up * hs * 0.12f, thick, low), Around(knot, thick * 1.2f, high)], 4, (_, _) => coat.Tongue, knot + up * thick, coat.Tongue, high, Whole);
        foreach (int side in new[] { 1, -1 })
        {
            var way = Vector3.Normalize(Vector3.UnitX * side + up * 0.5f + ahead * 0.35f);
            Tube([new(knot, Vector3.Cross(up, way) * thick, up * thick, high, Whole)], 3, (_, _) => coat.Tongue, knot + way * hs * 0.34f, coat.Tongue * 1.1f, high, Whole);
        }
    }

    /// <summary>A long patch behind the eye, as if painted on.</summary>
    private void Cheek()
    {
        float hs = _r.HeadSize, size = hs * 0.30f;
        var at = Surface(a.HeadPoint(0, hs * 0.16f, -hs * 0.42f), Vector3.UnitX);
        var n = field.Normal(at);
        var up = Geo.SafeNormalize(a.HeadUp - n * Vector3.Dot(a.HeadUp, n), Vector3.UnitY);
        var color = Geo.Color(_r.CheekColor);
        Tube([new(at - n * size * 0.22f, Vector3.Cross(up, n) * size * (1 + 1.3f * _r.CheekPatch), up * size * (0.35f + 0.45f * _r.CheekPatch), _head, Whole)], detail >= 3 ? 8 : 5, (_, _) => color * 0.8f, at + n * size * 0.16f, color, _head, Whole);
    }
}
