using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What a frog has that lizards do not: warts, webbed toes and a bubble under its throat.</summary>
internal sealed partial class Features
{
    /// <summary>Low bumps all over the back and the thighs.</summary>
    private void Warts()
    {
        int count = (int)(detail switch { 3 => 34, 2 => 14, _ => 0 } * MathF.Sqrt(_r.Warts));
        for (int i = 0; i < count; i++)
        {
            var rng = new Rng(Rng.Key(_r.Seed, 4300 + i));
            float u = (i + 0.2f + 0.6f * rng.Value()) / count, around = 0.10f + 1.25f * (i * 0.618034f % 1);
            var (inside, up) = Core(u);
            var (sin, cos) = MathF.SinCos(around);
            var at = Surface(inside, Vector3.Normalize(up * cos + Vector3.UnitX * sin * 1.2f));
            var n = field.Normal(at);
            var (right, ahead) = Geo.Frame(n);
            float size = 0.042f * (0.6f + 0.8f * rng.Value());
            var (joints, weights) = SkinAt(at);
            Tube([new(at - n * size * 0.35f, right * size, ahead * size, joints, weights)], 4, (_, _) => coat.Spike * 0.9f, at + n * size * 0.75f, coat.Spike, joints, weights);
        }
    }

    /// <summary>A ball inside the chest. When the frog croaks, its bone pushes it out under the chin.</summary>
    private void VocalSac()
    {
        uint bone = (uint)a["Sac"];
        var (at, size, _) = a.Sac;
        int sides = detail >= 3 ? 9 : 6, rows = detail >= 3 ? 5 : 3;
        var rings = Enumerable.Range(0, rows).Select(i =>
        {
            float angle = MathF.PI * (i + 0.35f) / (rows + 0.35f);
            var (sin, cos) = MathF.SinCos(angle);
            return new Ring(at + a.HeadUp * size * cos, -Vector3.UnitX * size * sin * 1.12f, a.HeadForward * size * sin, bone, Whole);
        }).ToList();
        Tube(rings, sides, (_, _) => coat.Belly * 0.96f, at - a.HeadUp * size, coat.Belly, bone, Whole);
    }

    /// <summary>Skin between two neighbouring toes, drawn in at its edge.</summary>
    private void Web(IReadOnlyList<(Vector3 Root, Vector3 Middle, Vector3 End)> toes, Vector3 color, uint bone)
    {
        if (detail < 2) return;
        foreach (int face in (ReadOnlySpan<int>)[1, -1])
            for (int i = 0; i + 1 < toes.Count; i++)
            {
                var (p, q) = (toes[i], toes[i + 1]);
                float reach = 0.45f + 0.45f * _r.Webbed;
                Vector3 left = Vector3.Lerp(p.Middle, p.End, reach), right = Vector3.Lerp(q.Middle, q.End, reach), rim = Vector3.Lerp((p.Middle + q.Middle) / 2, (left + right) / 2, 0.55f);
                int first = mesh.Mark.Points;
                foreach (var at in new[] { (p.Root + q.Root) / 2, left, rim, right })
                    mesh.Add(new(at with { Y = MathF.Max(0.006f, at.Y * 0.5f) }, Vector3.UnitY * face, color * 0.88f, bone, Whole));
                Face(0, 1, 2); Face(0, 2, 3);

                void Face(int x, int y, int z)
                {
                    var up = Vector3.Cross(mesh[first + y].Position - mesh[first + x].Position, mesh[first + z].Position - mesh[first + x].Position).Y;
                    if (up * face > 0) mesh.Triangle(first + x, first + y, first + z); else mesh.Triangle(first + x, first + z, first + y);
                }
            }
    }
}
