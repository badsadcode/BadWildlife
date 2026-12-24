using System.Numerics;

namespace BadWildlife.Core;

/// <summary>Small orthographic software renderer. Needs no GPU, so thumbnails and contact sheets work in the command line and in tests.</summary>
public static class Rasterizer
{
    private const int Samples = 3; // per pixel and direction
    private static readonly Vector3 Sun = Vector3.Normalize(new Vector3(0.45f, 0.8f, 0.5f));

    /// <summary>Lit picture on a transparent background. Yaw 0 looks at the face, 1.57 at the left flank.</summary>
    /// <param name="frame">Bounds to fit in view; the animal's own if left out. Pass the same ones for every frame of a movement.</param>
    /// <summary>The sun and a bit of sky, mirrored by a polished skin. The app's shader does the same.</summary>
    private static float Shine(Vector3 normal, Vector3 back) =>
        1.5f * MathF.Pow(MathF.Max(0, Vector3.Dot(normal, Vector3.Normalize(Sun + back))), 50) + 0.30f * MathF.Pow(1 - MathF.Max(0, Vector3.Dot(normal, back)), 3) * (0.5f + 0.5f * normal.Y);

    public static Image Draw(AnimalLod lod, int size, float yaw = 0.95f, float pitch = 0.18f, (Vector3 Min, Vector3 Max)? frame = null)
    {
        var back = new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
        var right = new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
        var up = Vector3.Cross(back, right);
        var (min, max) = frame ?? lod.Bounds();
        Vector2 low = new(float.MaxValue), high = new(float.MinValue);
        for (int i = 0; i < 8; i++)
        {
            var corner = new Vector3((i & 1) == 0 ? min.X : max.X, (i & 2) == 0 ? min.Y : max.Y, (i & 4) == 0 ? min.Z : max.Z);
            var p = new Vector2(Vector3.Dot(corner, right), Vector3.Dot(corner, up));
            low = Vector2.Min(low, p);
            high = Vector2.Max(high, p);
        }
        var center = (low + high) / 2;
        int n = size * Samples;
        float scale = n / (MathF.Max(MathF.Max(high.X - low.X, high.Y - low.Y), 1e-5f) * 1.06f);
        var depth = new float[n * n];
        Array.Fill(depth, float.MinValue);
        var color = new Vector3[n * n];
        Paint(lod.Mesh, false);
        if (lod.Fur is not null) Paint(lod.Fur, true);

        void Paint(AnimalMesh mesh, bool fur)
        {
            var points = new Vector3[mesh.Vertices.Length];
            for (int i = 0; i < points.Length; i++)
            {
                var p = mesh.Vertices[i].Position;
                points[i] = new((Vector3.Dot(p, right) - center.X) * scale + n / 2f, n / 2f - (Vector3.Dot(p, up) - center.Y) * scale, Vector3.Dot(p, back));
            }
            for (int t = 0; t < mesh.Indices.Length; t += 3)
            {
                int ia = mesh.Indices[t], ib = mesh.Indices[t + 1], ic = mesh.Indices[t + 2];
                Vector3 a = points[ia], b = points[ib], c = points[ic];
                float area = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
                if (area >= 0) continue; // y points down here, so front faces have negative area
                int x0 = Math.Max(0, (int)MathF.Min(a.X, MathF.Min(b.X, c.X))), x1 = Math.Min(n - 1, (int)MathF.Max(a.X, MathF.Max(b.X, c.X)));
                int y0 = Math.Max(0, (int)MathF.Min(a.Y, MathF.Min(b.Y, c.Y))), y1 = Math.Min(n - 1, (int)MathF.Max(a.Y, MathF.Max(b.Y, c.Y)));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float px = x + 0.5f, py = y + 0.5f;
                        float wa = ((b.X - px) * (c.Y - py) - (b.Y - py) * (c.X - px)) / area, wb = ((c.X - px) * (a.Y - py) - (c.Y - py) * (a.X - px)) / area, wc = 1 - wa - wb;
                        if (wa < 0 || wb < 0 || wc < 0) continue;
                        float z = a.Z * wa + b.Z * wb + c.Z * wc;
                        int at = y * n + x;
                        if (z <= depth[at]) continue;
                        var paint = mesh.Vertices[ia].Color * wa + mesh.Vertices[ib].Color * wb + mesh.Vertices[ic].Color * wc;
                        if (fur && lod.FurTexture is { } texture)
                        {
                            var (light, alpha) = texture.Sample(mesh.Vertices[ia].Uv * wa + mesh.Vertices[ib].Uv * wb + mesh.Vertices[ic].Uv * wc);
                            if (alpha < FurTexture.Cutoff) continue;
                            paint *= light;
                        }
                        depth[at] = z;
                        var normal = Vector3.Normalize(mesh.Vertices[ia].Normal * wa + mesh.Vertices[ib].Normal * wb + mesh.Vertices[ic].Normal * wc);
                        color[at] = paint * (new Vector3(1.75f, 1.6f, 1.35f) * MathF.Max(0, Vector3.Dot(normal, Sun)) + new Vector3(0.42f, 0.47f, 0.55f) * (0.75f + 0.25f * normal.Y));
                        if (lod.Gloss > 0 && !fur) color[at] += new Vector3(Shine(normal, back) * lod.Gloss);
                    }
            }
        }
        var pixels = new byte[size * size * 4];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Vector3 sum = default;
                int hits = 0;
                for (int s = 0; s < Samples * Samples; s++)
                {
                    int at = (y * Samples + s / Samples) * n + x * Samples + s % Samples;
                    if (depth[at] == float.MinValue) continue;
                    sum += color[at];
                    hits++;
                }
                if (hits == 0) continue;
                sum /= hits;
                int d = (y * size + x) * 4;
                pixels[d] = Byte(sum.X); pixels[d + 1] = Byte(sum.Y); pixels[d + 2] = Byte(sum.Z);
                pixels[d + 3] = (byte)(255 * hits / (Samples * Samples));
            }
        return new Image(size, size, pixels);

        static byte Byte(float linear) => (byte)(Geo.LinearToSrgb(linear) * 255 + 0.5f);
    }
}
