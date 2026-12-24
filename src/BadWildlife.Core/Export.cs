using System.Buffers.Binary;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace BadWildlife.Core;

/// <summary>Skinned glTF 2.0 binary with no extensions: one skeleton, looping clips, and a second alpha-tested material if there is fur.</summary>
public static class GlbWriter
{
    /// <summary>Every level becomes its own mesh node on the shared skeleton, with its switching distance in the node's extras.</summary>
    public static byte[] Encode(Animal animal, string name, IReadOnlyList<AnimalLod> lods)
    {
        using var bin = new MemoryStream();
        var views = new List<object>();
        var accessors = new List<object>();
        var bones = animal.Anatomy.Bones;
        float size = animal.Individual.Size;

        var nodes = new List<object>();
        for (int i = 0; i < bones.Count; i++)
        {
            var node = new Dictionary<string, object> { ["name"] = bones[i].Name };
            var offset = (bones[i].Position - (bones[i].Parent < 0 ? default : bones[bones[i].Parent].Position)) * size;
            if (offset != default) node["translation"] = Numbers(offset);
            int[] children = [.. Enumerable.Range(0, bones.Count).Where(c => bones[c].Parent == i)];
            if (children.Length > 0) node["children"] = children;
            nodes.Add(node);
        }
        var meshes = new List<object>();
        bool furry = lods.Any(l => l.Fur is not null);
        var furTexture = lods.Select(l => l.FurTexture).FirstOrDefault(t => t is not null);
        foreach (var lod in lods)
        {
            string id = $"{name}_{lod.Label}";
            object extras = float.IsFinite(lod.MaxDistance) ? new { lod = lod.Label, maxDistance = lod.MaxDistance } : new { lod = lod.Label };
            nodes.Add(new { name = id, mesh = meshes.Count, skin = 0, extras });
            meshes.Add(new { name = id, primitives = lod.Fur is null ? new[] { Geometry(lod.Mesh, 0, false) } : [Geometry(lod.Mesh, 0, false), Geometry(lod.Fur, 1, furTexture is not null)] });
        }

        int inverse = Accessor(bones.Count, 5126, "MAT4", 64, (s, i) =>
        {
            var p = -bones[i].Position * size;
            Floats(s, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, p.X, p.Y, p.Z, 1);
        }, target: 0);

        var root = new Dictionary<string, object>
        {
            ["asset"] = new { version = "2.0", generator = "BadWildlife" },
            ["scene"] = 0,
            ["scenes"] = new[] { new { name, nodes = new[] { 0 }.Concat(Enumerable.Range(bones.Count, lods.Count)) } },
            ["nodes"] = nodes,
            ["meshes"] = meshes,
            ["materials"] = furry ? new object[] { CoatMaterial(), FurMaterial() } : [CoatMaterial()],
            ["skins"] = new[] { new { name = "Skeleton", skeleton = 0, inverseBindMatrices = inverse, joints = Enumerable.Range(0, bones.Count) } },
            ["animations"] = animal.Clips.Select(Animation).ToList(),
        };
        if (furTexture is not null)
        {
            Align();
            byte[] png = furTexture.ToPng();
            views.Add(new { buffer = 0, byteOffset = (int)bin.Length, byteLength = png.Length });
            bin.Write(png);
            root["images"] = new[] { new { name = "Fur", bufferView = views.Count - 1, mimeType = "image/png" } };
            root["samplers"] = new[] { new { magFilter = 9729, minFilter = 9987, wrapS = 33071, wrapT = 33071 } };
            root["textures"] = new[] { new { source = 0, sampler = 0 } };
        }
        Align();
        root["buffers"] = new[] { new { byteLength = (int)bin.Length } };
        root["bufferViews"] = views;
        root["accessors"] = accessors;

        byte[] json = JsonSerializer.SerializeToUtf8Bytes(root);
        int padded = (json.Length + 3) & ~3;
        using var glb = new MemoryStream();
        using var w = new BinaryWriter(glb);
        w.Write(0x46546C67u); w.Write(2u); w.Write((uint)(12 + 8 + padded + 8 + bin.Length));
        w.Write((uint)padded); w.Write(0x4E4F534Au); w.Write(json);
        for (int i = json.Length; i < padded; i++) w.Write((byte)' ');
        w.Write((uint)bin.Length); w.Write(0x004E4942u); w.Write(bin.ToArray());
        w.Flush();
        return glb.ToArray();

        object CoatMaterial() => new { name = "Coat", pbrMetallicRoughness = new { metallicFactor = 0, roughnessFactor = Math.Round(0.85 - 0.65 * lods[0].Gloss, 3) } };

        object FurMaterial() => furTexture is null
            ? new { name = "Fur", pbrMetallicRoughness = new { metallicFactor = 0, roughnessFactor = 0.85 } }
            : new { name = "Fur", alphaMode = "MASK", alphaCutoff = FurTexture.Cutoff, pbrMetallicRoughness = new { baseColorTexture = new { index = 0 }, metallicFactor = 0, roughnessFactor = 0.85 } };

        object Geometry(AnimalMesh mesh, int material, bool textured)
        {
            var v = mesh.Vertices;
            var (min, max) = mesh.Bounds();
            var attributes = new Dictionary<string, int>
            {
                ["POSITION"] = Accessor(v.Length, 5126, "VEC3", 12, (s, i) => Floats(s, v[i].Position.X, v[i].Position.Y, v[i].Position.Z), range: (Numbers(min), Numbers(max))),
                ["NORMAL"] = Accessor(v.Length, 5126, "VEC3", 12, (s, i) => Floats(s, v[i].Normal.X, v[i].Normal.Y, v[i].Normal.Z)),
                ["COLOR_0"] = Accessor(v.Length, 5121, "VEC4", 4, (s, i) =>
                {
                    s[0] = Unorm8(v[i].Color.X); s[1] = Unorm8(v[i].Color.Y); s[2] = Unorm8(v[i].Color.Z); s[3] = 255;
                }, normalized: true),
                ["JOINTS_0"] = Accessor(v.Length, 5121, "VEC4", 4, (s, i) => BinaryPrimitives.WriteUInt32LittleEndian(s, v[i].Joints)),
                ["WEIGHTS_0"] = Accessor(v.Length, 5121, "VEC4", 4, (s, i) => PackWeights(s, v[i].Weights), normalized: true),
            };
            if (textured) attributes["TEXCOORD_0"] = Accessor(v.Length, 5126, "VEC2", 8, (s, i) => Floats(s, v[i].Uv.X, v[i].Uv.Y));
            bool wide = v.Length > 65535;
            int indices = Accessor(mesh.Indices.Length, wide ? 5125 : 5123, "SCALAR", wide ? 4 : 2, (s, i) =>
            {
                if (wide) BinaryPrimitives.WriteInt32LittleEndian(s, mesh.Indices[i]); else BinaryPrimitives.WriteUInt16LittleEndian(s, (ushort)mesh.Indices[i]);
            }, target: 34963);
            return new { attributes, indices, material };
        }

        object Animation(Clip clip)
        {
            int count = clip.Frames.Count;
            float step = clip.Duration / (count - 1);
            int time = Accessor(count, 5126, "SCALAR", 4, (s, i) => Floats(s, i * step), target: 0, range: ([0], [(count - 1) * step]));
            var channels = new List<object>();
            var samplers = new List<object>();
            for (int b = 0; b < bones.Count; b++)
            {
                int bone = b;
                // Bones that stay at rest in this clip cost nothing.
                var rest = bones[bone].Parent < 0 ? bones[bone].Position : bones[bone].Position - bones[bones[bone].Parent].Position;
                if (clip.Frames.Any(f => MathF.Abs(f.Rotations[bone].W) < 0.999999f))
                    Channel("rotation", Accessor(count, 5126, "VEC4", 16, (s, i) => { var q = Quaternion.Normalize(clip.Frames[i].Rotations[bone]); Floats(s, q.X, q.Y, q.Z, q.W); }, target: 0));
                if (clip.Frames.Any(f => Vector3.Distance(f.Translations[bone], rest) > 1e-6f))
                    Channel("translation", Accessor(count, 5126, "VEC3", 12, (s, i) => { var p = clip.Frames[i].Translations[bone] * size; Floats(s, p.X, p.Y, p.Z); }, target: 0));

                void Channel(string path, int output)
                {
                    channels.Add(new { sampler = samplers.Count, target = new { node = bone, path } });
                    samplers.Add(new { input = time, output, interpolation = "LINEAR" });
                }
            }
            // Godot only loops clips whose name says so.
            return new { name = clip.Name + (clip.Loops ? "-loop" : ""), channels, samplers, extras = clip.Contact is { } contact ? (object)new { loop = clip.Loops, speed = clip.Speed, contact } : new { loop = clip.Loops, speed = clip.Speed } };
        }

        void Align() { while (bin.Length % 4 != 0) bin.WriteByte(0); }

        int Accessor(int count, int componentType, string type, int stride, WriteItem write, bool normalized = false, int target = 34962, (float[] Min, float[] Max)? range = null)
        {
            Align();
            int offset = (int)bin.Length;
            Span<byte> item = stackalloc byte[stride];
            for (int i = 0; i < count; i++) { write(item, i); bin.Write(item); }
            views.Add(target == 0 ? new { buffer = 0, byteOffset = offset, byteLength = stride * count } : new { buffer = 0, byteOffset = offset, byteLength = stride * count, target });
            var accessor = new Dictionary<string, object> { ["bufferView"] = views.Count - 1, ["componentType"] = componentType, ["count"] = count, ["type"] = type };
            if (normalized) accessor["normalized"] = true;
            if (range is { } bounds) { accessor["min"] = bounds.Min; accessor["max"] = bounds.Max; }
            accessors.Add(accessor);
            return accessors.Count - 1;
        }
    }

    private delegate void WriteItem(Span<byte> target, int index);

    private static float[] Numbers(Vector3 v) => [v.X, v.Y, v.Z];

    private static void Floats(Span<byte> target, params ReadOnlySpan<float> values)
    {
        for (int i = 0; i < values.Length; i++) BinaryPrimitives.WriteSingleLittleEndian(target[(i * 4)..], values[i]);
    }

    private static byte Unorm8(float x) => (byte)(Math.Clamp(x, 0, 1) * 255 + 0.5f);

    /// <summary>Rounds so that the four bytes add up to exactly 255. The first weight is the largest and takes the difference.</summary>
    private static void PackWeights(Span<byte> target, Vector4 w)
    {
        for (int k = 1; k < 4; k++) target[k] = Unorm8(w[k]);
        target[0] = (byte)(255 - target[1] - target[2] - target[3]);
    }
}

public static class AnimalExporter
{
    /// <summary>Writes the GLB files, a picture and the recipe. Returns the paths written.</summary>
    /// <param name="together">One file with all levels on one skeleton, instead of one complete file per level.</param>
    public static IReadOnlyList<string> Export(Animal animal, string folder, string name, bool together = false)
    {
        if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException($"'{name}' is not a usable file name.");
        Directory.CreateDirectory(folder);
        var written = new List<string>();
        if (together) Write($"{name}.glb", GlbWriter.Encode(animal, name, animal.Lods));
        else foreach (var lod in animal.Lods) Write($"{name}_{lod.Label}.glb", GlbWriter.Encode(animal, name, [lod]));
        Write($"{name}.png", Rasterizer.Draw(animal.Lods[0], 512).ToPng());
        Write($"{name}.wildlife.json", Encoding.UTF8.GetBytes(animal.Recipe.ToJson()));
        return written;

        void Write(string file, byte[] data)
        {
            string path = Path.Combine(folder, file);
            File.WriteAllBytes(path, data);
            written.Add(path);
        }
    }
}
