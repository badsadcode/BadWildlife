using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What no real animal has: spikes, plates or a sail along the back, long fangs, a horn on the forehead, and weapons on the tail.</summary>
internal sealed partial class Features
{
    /// <summary>These give way to a tight budget before the animal itself does.</summary>
    public static bool Ornate(AnimalRecipe r) => r.Winged || r.Body == BodyKind.Bat || r.SpikeSize > 0.01f || r.Sail > 0.01f || r.Tails > 1 || r.TailClub > 0.01f || r.TailSpikes > 0.01f || r.TailFin > 0.01f || r.HornPairs > 1 || r.HornTwist > 0.02f;
    private readonly int _ornament = Math.Max(0, detail - trim);

    /// <summary>A place on the ridge of the back, and the directions away from the body and towards the head.</summary>
    private readonly record struct Ridge(Vector3 At, Vector3 Up, Vector3 Ahead, uint Joints, Vector4 Weights);

    private (float From, float To) RidgeRange => (a.Tails[0].Central && _r.TailHair < 0.02f ? -0.9f * _r.SpikeTail : 0, 1 + 0.92f * _r.SpikeNeck);

    /// <summary>The middle line inside the animal: tail from -1, back from 0 at the hips, neck from 1 to 2 behind the ears.</summary>
    private (Vector3 Inside, Vector3 Up) Core(float u)
    {
        if (u < 0)
        {
            var axis = Vector3.Normalize(a.TailPoint(-u + 0.05f) - a.TailPoint(-u - 0.05f));
            return (a.TailPoint(-u), Vector3.Normalize(Vector3.Cross(Vector3.UnitX, axis)));
        }
        Vector3 rump = new(0, _r.HipHeight - _r.WaistDepth * 0.45f, a.HipZ), withers = new(0, 1 - _r.ChestDepth * 0.42f, a.ShoulderZ - 0.05f);
        if (a.Dino)
        {
            if (u <= 1) return (a.TrunkAt(u).At, Vector3.UnitY);
            var way = Vector3.Normalize(a.NeckAt(u - 0.95f) - a.NeckAt(u - 1.05f));
            return (a.NeckAt(u - 1), Vector3.Normalize(Vector3.Lerp(Vector3.UnitY, new Vector3(0, way.Z, -way.Y), Coat.Smooth(1, 1.4f, u))));
        }
        if (a.Reptile) (rump, withers) = (a.HipMiddle, a.ChestMiddle);
        if (a.Snake) return (u <= 1 ? a.SnakePoint(a.Along(a.HipZ + _r.BodyLength * u)) : a.SnakePoint(a.Along(a.ShoulderZ + _r.NeckLength * (u - 1))), Vector3.UnitY);
        if (u <= 1) return (Vector3.Lerp(rump, withers, u) + Vector3.UnitY * _r.Arch * MathF.Sin(u * MathF.PI), Vector3.UnitY);
        Vector3 middle = a[a["Neck2"]], poll = a.Skull - a.HeadForward * _r.HeadSize * 0.15f;
        float t = u - 1;
        var at = Vector3.Lerp(Vector3.Lerp(withers, middle, t), Vector3.Lerp(middle, poll, t), t);
        var along = Vector3.Normalize(Vector3.Lerp(middle - withers, poll - middle, t));
        var up = new Vector3(0, along.Z, -along.Y);
        return (at, Vector3.Normalize(Vector3.Lerp(Vector3.UnitY, up, Coat.Smooth(0, 0.4f, t))));
    }

    private Vector3 OnRidge(float u, float aside)
    {
        var (inside, up) = Core(u);
        var direction = Vector3.Normalize(up + Vector3.UnitX * aside);
        if (u >= 0 || a.Reptile) return field.Surface(inside, direction);
        // Next to the body the tail runs straight from its sunken start, and part of it is still inside the rump.
        const float Clear = 0.16f;
        if (-u < Clear) inside = Vector3.Lerp(TailStart, a.TailPoint(Clear), -u / Clear);
        var at = inside + direction * a.TailRadius(-u);
        return field.Distance(at) < 0 ? field.Surface(inside, direction) : at;
    }

    /// <summary>Evenly spaced places along the ridge, from the tail to the head.</summary>
    /// <param name="aside">Lean to the left; negative for the right.</param>
    private List<Ridge> Ridges(int count, float aside, float shift)
    {
        const int fine = 60;
        var (from, to) = RidgeRange;
        var path = Enumerable.Range(0, fine + 1).Select(i => OnRidge(from + (to - from) * i / fine, 0)).ToArray();
        var far = new float[fine + 1];
        for (int i = 1; i <= fine; i++) far[i] = far[i - 1] + Vector3.Distance(path[i], path[i - 1]);
        var result = new List<Ridge>();
        Span<float> bones = stackalloc float[a.Bones.Count], parts = stackalloc float[Enum.GetValues<Part>().Length];
        for (int i = 0; i < count; i++)
        {
            float wanted = far[fine] * Math.Clamp((i + 0.5f + shift) / count, 0, 1);
            int k = 1;
            while (k < fine && far[k] < wanted) k++;
            float u = from + (to - from) * (k - 1 + (wanted - far[k - 1]) / MathF.Max(1e-5f, far[k] - far[k - 1])) / fine;
            var at = OnRidge(u, aside);
            var ahead = Vector3.Normalize(OnRidge(MathF.Min(to, u + 0.06f), aside) - OnRidge(MathF.Max(from, u - 0.06f), aside));
            var up = Vector3.Normalize(Core(u).Up + Vector3.UnitX * aside);
            up = Vector3.Normalize(up - ahead * Vector3.Dot(up, ahead));
            uint joints; Vector4 weights;
            if (u < 0 && !a.Reptile) (joints, weights) = TailWeights(-u, a.Tails[0]);
            else
            {
                field.Describe(at with { X = MathF.Abs(at.X) }, bones, parts);
                for (int b = 0; b < bones.Length; b++)
                {
                    int o = Opposite(b);
                    if (o <= b) continue;
                    if (MathF.Abs(at.X) < 0.005f) bones[b] = bones[o] = (bones[b] + bones[o]) / 2;
                    else if (at.X < 0) (bones[b], bones[o]) = (bones[o], bones[b]);
                }
                (joints, weights) = Animal.Strongest(bones);
            }
            result.Add(new Ridge(at, up, ahead, joints, weights));
        }
        return result;
    }

    /// <summary>Highest a little ahead of the middle, lower towards both ends.</summary>
    private static float Swell(float x) => 0.35f + 0.65f * MathF.Sin(MathF.PI * MathF.Pow(x, 0.85f));

    private void Spikes()
    {
        bool two = _r.SpikeRows > 1;
        int count = _ornament >= 2 ? _r.SpikeCount : _ornament == 1 ? Math.Max(3, _r.SpikeCount * 2 / 3) : Math.Max(2, _r.SpikeCount / 2);
        if (a.Dino && scant) count = Math.Min(count, two ? 3 : 5);
        foreach (int side in two ? new[] { 1, -1 } : [0])
        {
            // Two rows are staggered, like a stegosaur's.
            var row = Ridges(count, side * 0.30f, side * 0.25f);
            for (int i = 0; i < count; i++)
            {
                var (at, up, ahead, joints, weights) = row[i];
                float height = _r.SpikeSize * Swell((i + 0.5f) / count), gap = Vector3.Distance(row[Math.Min(i + 1, count - 1)].At, row[Math.Max(i - 1, 0)].At) / Math.Max(1, Math.Min(i + 1, count - 1) - Math.Max(i - 1, 0));
                float plate = _r.SpikePlate;
                // A plate stands edge to edge with its neighbours; a spike is as thick as it is wide.
                float along = Mix(height * 0.17f, MathF.Min(gap * (two ? 0.85f : 0.55f), height * 0.55f), plate), across = Mix(height * 0.15f, MathF.Min(0.02f, height * 0.10f), plate);
                float lean = _r.SpikeLean * MathF.PI / 180;
                var rise = up * MathF.Cos(lean) - ahead * MathF.Sin(lean);
                var side_ = Vector3.Normalize(Vector3.Cross(up, ahead));
                var foot = at - up * MathF.Min(0.025f, height * 0.2f);
                var rings = new List<Ring> { new(foot, ahead * along * Mix(1, 0.7f, plate), side_ * across, joints, weights) };
                if (_ornament >= 2 && (plate > 0.3f || _ornament >= 3))
                    rings.Add(new(at + rise * height * 0.42f + ahead * height * 0.04f, ahead * along * Mix(0.62f, 1, plate), side_ * across * Mix(0.62f, 0.8f, plate), joints, weights));
                Tube(rings, plate > 0.3f || _ornament < 3 ? 4 : 5, (s, _) => Vector3.Lerp(coat.Spike * 0.75f, coat.Spike, s / (float)rings.Count), at + rise * height - ahead * height * 0.06f, Vector3.Lerp(coat.Spike, Vector3.One * 0.8f, 0.15f), joints, weights);
            }
        }
    }

    /// <summary>A skin stretched over spines along the back, scalloped between them.</summary>
    private void Sail()
    {
        int count = _ornament switch { 3 => 15, 2 => 11, 1 => 7, _ => 5 };
        var row = Ridges(count, 0, 0);
        var mark = mesh.Mark;
        for (int i = 0; i < count; i++)
        {
            var (at, up, ahead, joints, weights) = row[i];
            bool spine = i % 2 == 0;
            float height = _r.Sail * MathF.Pow(Swell(a.Dino ? Math.Clamp(i / (count - 1f), 0.03f, 0.97f) : (i + 0.5f) / count), a.Dino ? 0.9f : 1.3f) * (spine ? 1 : a.Dino ? 0.95f : 0.80f);
            float lean = _r.SpikeLean * MathF.PI / 180;
            var rise = up * MathF.Cos(lean) - ahead * MathF.Sin(lean);
            var root = at - up * 0.02f;
            var color = coat.Spike * (spine ? 1 : 0.8f);
            foreach (var (p, c) in new[] { (root + Vector3.UnitX * 0.012f, color * 0.7f), (root - Vector3.UnitX * 0.012f, color * 0.7f), (at + rise * height, color) }) mesh.Add(new(p, default, c, joints, weights));
        }
        for (int i = 0; i + 1 < count; i++)
        {
            int l = mark.Points + i * 3, r = l + 1, t = l + 2;
            mesh.Triangle(l, t, l + 3); mesh.Triangle(l + 3, t, t + 3);
            mesh.Triangle(r, r + 3, t); mesh.Triangle(r + 3, t + 3, t);
        }
        int last = mark.Points + (count - 1) * 3, first = mark.Points;
        mesh.Triangle(first, first + 1, first + 2);
        mesh.Triangle(last, last + 2, last + 1);
        mesh.SmoothNormals(mark.Points, mark.Indices);
    }

    /// <summary>The upper eye teeth, up to a sabre-toothed cat's. They leave the lip at the side, so they hang down past the lower jaw.</summary>
    private void Fangs()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, size = _r.Fangs, thick = MathF.Min(size * 0.16f, tip * 0.24f);
        Vector3 up = a.HeadUp, ahead = a.HeadForward;
        var from = a.Nose - ahead * tip * (_r.CatFace > 0.3f ? 0.95f : 1.15f) - up * tip * 0.15f;
        var root = Surface(from, Vector3.Normalize(Vector3.UnitX * 0.85f + ahead * 0.25f - up * 0.55f)) - Vector3.UnitX * thick * 0.55f + up * thick * 1.2f;
        var ivory = new Vector3(0.80f, 0.74f, 0.60f);
        Vector3[] path = detail >= 3 && size > 0.05f
            ? [root, root - up * size * 0.5f + ahead * size * 0.05f + Vector3.UnitX * size * 0.04f, root - up * size - ahead * size * 0.10f]
            : [root, root - up * size - ahead * size * 0.08f];
        Limb(path, thick, thick * 0.55f, detail >= 2 ? 4 : 3, ivory, ivory);
    }

    /// <summary>A unicorn's horn, or a longer pair's third.</summary>
    private void MiddleHorn()
    {
        var (forward, up) = MathF.SinCos(_r.MiddleHornTilt * MathF.PI / 180);
        var direction = a.HeadUp * up + a.HeadForward * forward;
        var at = Surface(a.Skull, Vector3.Normalize(a.HeadUp + a.HeadForward * 0.45f)) with { X = 0 };
        HornShape(at - direction * _r.HornThickness * 1.0f, direction, _r.MiddleHorn, 0, 0, 0);
    }

    /// <summary>Club, spikes and fin at the end of one tail.</summary>
    private void TailEnd(TailChain tail)
    {
        uint bone = (uint)tail.Bones[^1];
        Vector3 end = a.TailPoint(1, tail), axis = Vector3.Normalize(end - a.TailPoint(0.9f, tail)), right = Vector3.Transform(Vector3.UnitX, tail.Turn);
        right = Vector3.Normalize(right - axis * Vector3.Dot(right, axis));
        var up = Vector3.Cross(axis, right);
        int sides = _ornament switch { 3 => 7, 2 => 6, _ => 4 };
        float club = _r.TailClub;
        if (club > 0.01f)
        {
            float neck = MathF.Min(club * 0.6f, a.TailRadius(0.95f));
            Ring At(float t, float radius) => new(end + axis * club * t, right * radius, up * radius, bone, Whole);
            Tube(_ornament >= 2 ? [At(-0.2f, neck), At(0.35f, club * 0.9f), At(1.1f, club), At(1.7f, club * 0.55f)] : [At(-0.2f, neck), At(0.75f, club)], sides,
                (s, _) => s == 0 ? coat.Tail(1, 0) : coat.Spike * 0.85f, end + axis * club * 1.95f, coat.Spike * 0.85f, bone, Whole);
        }
        if (_r.TailSpikes > 0.01f)
        {
            float size = _r.TailSpikes;
            int around = _ornament >= 2 ? 5 : 3;
            if (club > 0.01f)
                for (int i = 0; i < around; i++) // a morning star
                {
                    var (sin, cos) = MathF.SinCos((i + 0.25f) * MathF.Tau / around);
                    Spike(end + axis * club * 0.8f, right * cos + up * sin, club * 0.7f);
                }
            else
                for (int i = 0; i < (_ornament >= 1 ? 2 : 1); i++)
                    foreach (int side in new[] { 1, -1 }) Spike(end - axis * (0.03f + i * size * 0.45f), Vector3.Normalize(right * side + up * 0.35f + axis * 0.35f), 0);

            void Spike(Vector3 from, Vector3 direction, float inside)
            {
                var frame = Geo.Frame(direction).N;
                Tube([new(from + direction * inside, frame * size * 0.16f, Vector3.Cross(direction, frame) * size * 0.16f, bone, Whole)], _ornament >= 2 ? 4 : 3, (_, _) => coat.Spike * 0.8f, from + direction * (inside + size), coat.Spike, bone, Whole);
            }
        }
        if (_r.TailFin > 0.01f)
        {
            // A flat arrowhead, thin from above to below.
            float size = _r.TailFin, thin = MathF.Max(0.006f, size * 0.05f);
            var from = end + axis * MathF.Max(0, club * 1.5f);
            // The stem starts where the tail is still thick, so the two never come apart.
            float stem = a.TailRadius(0.78f) * 0.9f;
            Tube([new(a.TailPoint(0.78f, tail), right * stem, up * stem, bone, Whole), new(from + axis * size * 0.12f, right * size * 0.52f, up * thin, bone, Whole), new(from + axis * size * 0.5f, right * size * 0.30f, up * thin, bone, Whole)],
                4, (_, _) => coat.Spike * 0.9f, from + axis * size, coat.Spike, bone, Whole);
        }
    }

    private static float Mix(float x, float y, float t) => x + (y - x) * t;
}
