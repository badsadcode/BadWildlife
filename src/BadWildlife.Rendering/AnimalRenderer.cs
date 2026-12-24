using System.Numerics;
using BadWildlife.Core;
using Silk.NET.OpenGL;

namespace BadWildlife.Rendering;

public enum ViewMode { Shaded, Wireframe, Skeleton }

/// <param name="Lod">Level to show, or -1 for all of them next to each other.</param>
/// <param name="Travel">Metres walked so far: the ground slides past underneath.</param>
public readonly record struct Scene(int Framebuffer, int Width, int Height, Vector3 Eye, Vector3 Target, float Distance, ViewMode Mode, int Lod, float Travel);

/// <summary>Draws one skinned animal into a 4x MSAA target, then resolves to Avalonia's framebuffer. Works on GL 3.3 and GLES 3.0.</summary>
public sealed unsafe class AnimalRenderer : IDisposable
{
    private const int Samples = 4;

    private sealed record GpuLod(uint Vao, uint LineVao, uint Vertices, uint Indices, uint Lines, int Count, int LineCount);

    private readonly GL _gl;
    private readonly uint _animalProgram, _boneProgram, _groundProgram, _skyProgram, _resolveProgram, _emptyVao, _boneVao, _boneBuffer;
    private readonly List<(GpuLod Body, GpuLod? Fur)> _lods = [];
    private float _gloss;
    private uint _furTexture;
    private Animal? _animal;
    private uint _msaa, _msaaColor, _msaaDepth, _resolve, _resolveTexture;
    private (int Width, int Height) _size;
    private Vector3 _extent;
    private bool _textured;

    public GpuTimer Timer { get; }

    public AnimalRenderer(Func<string, nint> getProcAddress, bool es)
    {
        _gl = GL.GetApi(getProcAddress);
        Timer = new GpuTimer(_gl, es);
        string header = es ? "#version 300 es\nprecision highp float;\nprecision highp int;\n" : "#version 330 core\n";
        _animalProgram = Program(header, Shaders.AnimalVertex, Shaders.AnimalFragment);
        _boneProgram = Program(header, Shaders.BoneVertex, Shaders.BoneFragment);
        _groundProgram = Program(header, Shaders.GroundVertex, Shaders.GroundFragment);
        _skyProgram = Program(header, Shaders.FullscreenVertex, Shaders.SkyFragment);
        _resolveProgram = Program(header, Shaders.FullscreenVertex, Shaders.ResolveFragment);
        _emptyVao = _gl.GenVertexArray();
        _boneVao = _gl.GenVertexArray();
        _boneBuffer = _gl.GenBuffer();
        _gl.BindVertexArray(_boneVao);
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _boneBuffer);
        for (uint i = 0; i < 2; i++)
        {
            _gl.EnableVertexAttribArray(i);
            _gl.VertexAttribPointer(i, 3, VertexAttribPointerType.Float, false, 24, (void*)(i * 12));
        }
        _gl.BindVertexArray(0);
    }

    /// <summary>Metres between neighbours when all levels are shown.</summary>
    public static float Spacing(Animal animal)
    {
        var (min, max) = animal.Lods[0].Bounds();
        return MathF.Max((max.X - min.X) * 1.5f, (max.Z - min.Z) * 0.55f);
    }

    public void Upload(Animal animal)
    {
        if (animal.Anatomy.Bones.Count > Shaders.MaxBones) throw new InvalidOperationException("Too many bones for the preview shader.");
        ReleaseLods();
        _animal = animal;
        var (min, max) = animal.Lods[0].Bounds();
        _extent = max - min;
        foreach (var lod in animal.Lods) _lods.Add((Create(lod.Mesh), lod.Fur is null ? null : Create(lod.Fur)));
        _gloss = animal.Lods[0].Gloss;
        _textured = animal.Lods.Any(l => l.FurTexture is not null);
        if (_textured && _furTexture == 0) _furTexture = Texture(FurTexture.Image);
    }

    private GpuLod Create(AnimalMesh mesh)
    {
        var lines = new int[mesh.Indices.Length * 2];
        for (int i = 0, o = 0; i < mesh.Indices.Length; i += 3)
            for (int e = 0; e < 3; e++) { lines[o++] = mesh.Indices[i + e]; lines[o++] = mesh.Indices[i + (e + 1) % 3]; }
        uint vertices = Buffer<Vertex>(BufferTargetARB.ArrayBuffer, mesh.Vertices);
        uint indices = Buffer<int>(BufferTargetARB.ArrayBuffer, mesh.Indices);
        uint lineIndices = Buffer<int>(BufferTargetARB.ArrayBuffer, lines);
        return new GpuLod(Vao(vertices, indices), Vao(vertices, lineIndices), vertices, indices, lineIndices, mesh.Indices.Length, lines.Length);
    }

    private uint Vao(uint vertices, uint indices)
    {
        uint vao = _gl.GenVertexArray(), stride = (uint)sizeof(Vertex);
        _gl.BindVertexArray(vao);
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, vertices);
        for (uint i = 0; i < 6; i++) _gl.EnableVertexAttribArray(i);
        for (uint i = 0; i < 3; i++) _gl.VertexAttribPointer(i, 3, VertexAttribPointerType.Float, false, stride, (void*)(i * 12));
        _gl.VertexAttribIPointer(3, 4, VertexAttribIType.UnsignedByte, stride, (void*)36);
        _gl.VertexAttribPointer(4, 4, VertexAttribPointerType.Float, false, stride, (void*)40);
        _gl.VertexAttribPointer(5, 2, VertexAttribPointerType.Float, false, stride, (void*)56);
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, indices);
        _gl.BindVertexArray(0);
        return vao;
    }

    /// <param name="palette">Bone matrices from <see cref="Motion.Palette"/>.</param>
    public void Render(in Scene s, Matrix4x4[] palette)
    {
        if (_animal is null) return;
        EnsureTargets(s.Width, s.Height);
        Timer.Begin();
        var projection = Matrix4x4.CreatePerspectiveFieldOfView(0.6f, s.Width / (float)s.Height, MathF.Max(s.Distance * 0.02f, 0.005f), s.Distance * 60 + 50);
        var viewProjection = Matrix4x4.CreateLookAt(s.Eye, s.Target, Vector3.UnitY) * projection;
        int shown = s.Lod < 0 ? _lods.Count : 1;
        float spacing = Spacing(_animal);

        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.Viewport(0, 0, (uint)s.Width, (uint)s.Height);
        _gl.Disable(EnableCap.ScissorTest);
        _gl.Disable(EnableCap.StencilTest);
        _gl.Disable(EnableCap.Blend);
        _gl.Disable(EnableCap.CullFace);
        _gl.Disable(EnableCap.DepthTest);
        _gl.ColorMask(true, true, true, true);
        _gl.DepthMask(true);
        _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        _gl.FrontFace(FrontFaceDirection.Ccw);
        _gl.CullFace(TriangleFace.Back);

        _gl.UseProgram(_skyProgram);
        _gl.BindVertexArray(_emptyVao);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, 3);

        // The ground is painted, not depth-tested against: feet never fight with it.
        _gl.UseProgram(_groundProgram);
        Set(_groundProgram, "uViewProjection", viewProjection);
        Set(_groundProgram, "uEye", s.Eye);
        _gl.Uniform1(At(_groundProgram, "uSize"), s.Distance * 25 + 5);
        _gl.Uniform1(At(_groundProgram, "uFade"), s.Distance * 3);
        float cell = MathF.Pow(10, MathF.Round(MathF.Log10(MathF.Max(_extent.Z, 0.01f) * 0.5f))); // 10 cm for a rabbit, 1 m for a deer
        _gl.Uniform1(At(_groundProgram, "uCell"), cell);
        _gl.Uniform1(At(_groundProgram, "uTravel"), s.Travel % cell);
        _gl.Uniform2(At(_groundProgram, "uShadow"), _extent.X * 0.62f, _extent.Z * 0.42f);
        _gl.Uniform1(At(_groundProgram, "uSpacing"), spacing);
        _gl.Uniform1(At(_groundProgram, "uCount"), shown);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, 6);

        _gl.Enable(EnableCap.DepthTest);
        _gl.DepthFunc(DepthFunction.Lequal);
        _gl.Enable(EnableCap.CullFace);
        _gl.UseProgram(_animalProgram);
        Set(_animalProgram, "uViewProjection", viewProjection);
        _gl.Uniform1(At(_animalProgram, "uMode"), (int)s.Mode);
        fixed (Matrix4x4* p = palette) _gl.UniformMatrix4(At(_animalProgram, "uBones"), (uint)palette.Length, false, (float*)p);
        _gl.Uniform1(At(_animalProgram, "uCutout"), 0);
        _gl.Uniform1(At(_animalProgram, "uStrands"), 0);
        _gl.Uniform1(At(_animalProgram, "uGloss"), _gloss);
        Set(_animalProgram, "uEye", s.Eye);
        _gl.Uniform1(At(_animalProgram, "uCutoff"), FurTexture.Cutoff);
        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(TextureTarget.Texture2D, _furTexture);
        bool wire = s.Mode == ViewMode.Wireframe;
        for (int i = 0; i < shown; i++)
        {
            var lod = _lods[s.Lod < 0 ? i : Math.Min(s.Lod, _lods.Count - 1)];
            Set(_animalProgram, "uOffset", new Vector3((i - (shown - 1) / 2f) * spacing, 0, 0));
            Draw(lod.Body);
            if (lod.Fur is null) continue;
            _gl.Uniform1(At(_animalProgram, "uCutout"), _textured ? 1 : 0);
            Draw(lod.Fur);
            _gl.Uniform1(At(_animalProgram, "uCutout"), 0);
        }
        _gl.BindTexture(TextureTarget.Texture2D, 0);

        void Draw(GpuLod mesh)
        {
            _gl.BindVertexArray(wire ? mesh.LineVao : mesh.Vao);
            _gl.DrawElements(wire ? PrimitiveType.Lines : PrimitiveType.Triangles, (uint)(wire ? mesh.LineCount : mesh.Count), DrawElementsType.UnsignedInt, null);
        }
        if (s.Mode == ViewMode.Skeleton) DrawBones(viewProjection, palette);

        _gl.Disable(EnableCap.CullFace);
        _gl.Disable(EnableCap.DepthTest);
        _gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, _msaa);
        _gl.BindFramebuffer(FramebufferTarget.DrawFramebuffer, _resolve);
        _gl.BlitFramebuffer(0, 0, s.Width, s.Height, 0, 0, s.Width, s.Height, ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, (uint)s.Framebuffer);
        _gl.Viewport(0, 0, (uint)s.Width, (uint)s.Height);
        _gl.UseProgram(_resolveProgram);
        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.Uniform1(At(_resolveProgram, "uImage"), 0);
        _gl.BindTexture(TextureTarget.Texture2D, _resolveTexture);
        _gl.BindVertexArray(_emptyVao);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, 3);
        _gl.BindVertexArray(0);
        _gl.BindTexture(TextureTarget.Texture2D, 0);
        _gl.UseProgram(0);
        Timer.End();
        var error = _gl.GetError();
        if (error != GLEnum.NoError) throw new InvalidOperationException($"OpenGL error {error} while drawing.");
    }

    /// <summary>Lines from every joint to its parent, drawn over the animal. Left is orange, right is blue.</summary>
    private void DrawBones(Matrix4x4 viewProjection, Matrix4x4[] palette)
    {
        var bones = _animal!.Anatomy.Bones;
        float size = _animal.Individual.Size;
        var points = new List<Vector3>();
        for (int i = 0; i < bones.Count; i++)
        {
            if (bones[i].Parent <= 0) continue;
            var color = bones[i].Position.X switch { > 1e-4f => new Vector3(1f, 0.65f, 0.3f), < -1e-4f => new Vector3(0.4f, 0.75f, 1f), _ => new Vector3(0.95f) };
            points.Add(Joint(i)); points.Add(color);
            points.Add(Joint(bones[i].Parent)); points.Add(color);
        }
        foreach (var leg in _animal.Anatomy.Legs) // the foot bone has no child joint to point at
        {
            var color = leg.Left ? new Vector3(1f, 0.65f, 0.3f) : new Vector3(0.4f, 0.75f, 1f);
            points.Add(Joint(leg.Foot)); points.Add(color);
            points.Add(Vector3.Transform(leg.Toe * size, palette[leg.Foot])); points.Add(color);
        }
        _gl.Disable(EnableCap.DepthTest);
        _gl.UseProgram(_boneProgram);
        Set(_boneProgram, "uViewProjection", viewProjection);
        _gl.BindVertexArray(_boneVao);
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _boneBuffer);
        var data = points.ToArray();
        fixed (Vector3* p = data) _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(data.Length * sizeof(Vector3)), p, BufferUsageARB.StreamDraw);
        _gl.DrawArrays(PrimitiveType.Lines, 0, (uint)data.Length / 2);

        Vector3 Joint(int i) => Vector3.Transform(bones[i].Position * size, palette[i]);
    }

    private void EnsureTargets(int width, int height)
    {
        if (_size == (width, height)) return;
        ReleaseTargets();
        _size = (width, height);
        _msaaColor = _gl.GenRenderbuffer();
        _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _msaaColor);
        _gl.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, Samples, InternalFormat.Rgba8, (uint)width, (uint)height);
        _msaaDepth = _gl.GenRenderbuffer();
        _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _msaaDepth);
        _gl.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, Samples, InternalFormat.DepthComponent24, (uint)width, (uint)height);
        _msaa = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _msaa);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, RenderbufferTarget.Renderbuffer, _msaaColor);
        _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment, RenderbufferTarget.Renderbuffer, _msaaDepth);
        Check();
        _resolveTexture = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, _resolveTexture);
        _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)width, (uint)height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, null);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        _resolve = _gl.GenFramebuffer();
        _gl.BindFramebuffer(FramebufferTarget.Framebuffer, _resolve);
        _gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, _resolveTexture, 0);
        Check();

        void Check()
        {
            var status = _gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
            if (status != GLEnum.FramebufferComplete) throw new InvalidOperationException($"Framebuffer incomplete: {status}");
        }
    }

    private uint Texture(Image image)
    {
        uint texture = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, texture);
        _gl.PixelStore(PixelStoreParameter.UnpackAlignment, 4);
        fixed (byte* p = image.Pixels) _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Srgb8Alpha8, (uint)image.Width, (uint)image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, p);
        _gl.GenerateMipmap(TextureTarget.Texture2D);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
        _gl.BindTexture(TextureTarget.Texture2D, 0);
        return texture;
    }

    private uint Buffer<T>(BufferTargetARB target, T[] data) where T : unmanaged
    {
        uint buffer = _gl.GenBuffer();
        _gl.BindBuffer(target, buffer);
        fixed (T* p = data) _gl.BufferData(target, (nuint)(data.Length * sizeof(T)), p, BufferUsageARB.StaticDraw);
        return buffer;
    }

    private uint Program(string header, string vertex, string fragment)
    {
        uint program = _gl.CreateProgram();
        foreach (var (type, source) in new[] { (ShaderType.VertexShader, vertex), (ShaderType.FragmentShader, fragment) })
        {
            uint shader = _gl.CreateShader(type);
            _gl.ShaderSource(shader, header + source);
            _gl.CompileShader(shader);
            if (_gl.GetShader(shader, ShaderParameterName.CompileStatus) == 0) throw new InvalidOperationException($"{type}: {_gl.GetShaderInfoLog(shader)}");
            _gl.AttachShader(program, shader);
            _gl.DeleteShader(shader);
        }
        _gl.LinkProgram(program);
        if (_gl.GetProgram(program, ProgramPropertyARB.LinkStatus) == 0) throw new InvalidOperationException(_gl.GetProgramInfoLog(program));
        return program;
    }

    private int At(uint program, string name) => _gl.GetUniformLocation(program, name);
    private void Set(uint program, string name, Matrix4x4 value) => _gl.UniformMatrix4(At(program, name), 1, false, (float*)&value);
    private void Set(uint program, string name, Vector3 value) => _gl.Uniform3(At(program, name), value.X, value.Y, value.Z);

    private void ReleaseLods()
    {
        foreach (var l in _lods.SelectMany(l => new[] { l.Body, l.Fur }).OfType<GpuLod>())
        {
            _gl.DeleteVertexArray(l.Vao); _gl.DeleteVertexArray(l.LineVao);
            _gl.DeleteBuffer(l.Vertices); _gl.DeleteBuffer(l.Indices); _gl.DeleteBuffer(l.Lines);
        }
        _lods.Clear();
    }

    private void ReleaseTargets()
    {
        if (_msaa == 0) return;
        _gl.DeleteFramebuffer(_msaa); _gl.DeleteFramebuffer(_resolve);
        _gl.DeleteRenderbuffer(_msaaColor); _gl.DeleteRenderbuffer(_msaaDepth);
        _gl.DeleteTexture(_resolveTexture);
        _msaa = 0;
        _size = default;
    }

    public void Dispose()
    {
        Timer.Dispose();
        ReleaseLods();
        ReleaseTargets();
        _gl.DeleteTexture(_furTexture);
        foreach (uint program in new[] { _animalProgram, _boneProgram, _groundProgram, _skyProgram, _resolveProgram }) _gl.DeleteProgram(program);
        _gl.DeleteVertexArray(_emptyVao);
        _gl.DeleteVertexArray(_boneVao);
        _gl.DeleteBuffer(_boneBuffer);
        _gl.Dispose();
    }
}
