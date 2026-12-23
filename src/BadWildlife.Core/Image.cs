using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace BadWildlife.Core;

/// <param name="Pixels">sRGB, straight alpha, four bytes per pixel, top row first.</param>
public sealed record Image(int Width, int Height, byte[] Pixels)
{
    public static Image Blank(int width, int height, byte r, byte g, byte b)
    {
        var pixels = new byte[width * height * 4];
        for (int i = 0; i < pixels.Length; i += 4) { pixels[i] = r; pixels[i + 1] = g; pixels[i + 2] = b; pixels[i + 3] = 255; }
        return new Image(width, height, pixels);
    }

    /// <summary>Lays another picture over this one.</summary>
    public void Draw(Image image, int left, int top)
    {
        for (int y = 0; y < image.Height; y++)
            for (int x = 0; x < image.Width; x++)
            {
                int s = (y * image.Width + x) * 4, d = ((top + y) * Width + left + x) * 4, a = image.Pixels[s + 3];
                for (int k = 0; k < 3; k++) Pixels[d + k] = (byte)((image.Pixels[s + k] * a + Pixels[d + k] * (255 - a)) / 255);
                Pixels[d + 3] = Math.Max(Pixels[d + 3], (byte)a);
            }
    }

    public byte[] ToPng()
    {
        using var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true))
            for (int y = 0; y < Height; y++)
            {
                z.WriteByte(0);
                z.Write(Pixels, y * Width * 4, Width * 4);
            }
        using var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, Width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), Height);
        header[8] = 8; header[9] = 6;
        Chunk("IHDR", header);
        Chunk("IDAT", raw.ToArray());
        Chunk("IEND", []);
        return png.ToArray();

        void Chunk(string type, byte[] data)
        {
            byte[] body = [.. Encoding.ASCII.GetBytes(type), .. data];
            Span<byte> number = stackalloc byte[4];
            BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
            png.Write(number);
            png.Write(body);
            BinaryPrimitives.WriteUInt32BigEndian(number, Crc32(body));
            png.Write(number);
        }
    }

    private static uint Crc32(byte[] data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1;
        }
        return ~crc;
    }
}
