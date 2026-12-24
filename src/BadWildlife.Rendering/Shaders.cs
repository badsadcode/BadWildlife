namespace BadWildlife.Rendering;

/// <summary>Shared by desktop GL 3.3 and GLES 3.0; the renderer adds the version header.</summary>
internal static class Shaders
{
    public const int MaxBones = BadWildlife.Core.Anatomy.MaxBones;

    private const string Sky = "const vec3 HORIZON = vec3(0.265, 0.290, 0.305);\n";

    public static readonly string AnimalVertex = $$"""
        layout(location = 0) in vec3 aPosition;
        layout(location = 1) in vec3 aNormal;
        layout(location = 2) in vec3 aColor;
        layout(location = 3) in uvec4 aJoints;
        layout(location = 4) in vec4 aWeights;
        layout(location = 5) in vec2 aUv;
        uniform mat4 uViewProjection;
        uniform mat4 uBones[{{MaxBones}}];
        uniform vec3 uOffset;
        out vec3 vNormal;
        out vec3 vColor;
        out vec2 vUv;
        out vec3 vWorld;
        void main() {
            vUv = aUv;
            mat4 skin = uBones[aJoints.x] * aWeights.x + uBones[aJoints.y] * aWeights.y + uBones[aJoints.z] * aWeights.z + uBones[aJoints.w] * aWeights.w;
            vNormal = mat3(skin) * aNormal;
            vColor = aColor;
            vWorld = (skin * vec4(aPosition, 1.0)).xyz + uOffset;
            gl_Position = uViewProjection * vec4(vWorld, 1.0);
        }
        """;

    public const string AnimalFragment = """
        in vec3 vNormal;
        in vec3 vColor;
        in vec2 vUv;
        in vec3 vWorld;
        uniform vec3 uEye;
        uniform float uGloss; // the sun and a bit of sky, mirrored by a polished skin
        uniform int uMode;
        uniform int uCutout; // 1 for tufts, whose texture has holes
        uniform sampler2D uStrands;
        uniform float uCutoff;
        out vec4 oColor;
        void main() {
            if (uMode == 1) { oColor = vec4(sqrt(vColor * 1.4 + 0.12), 1.0); return; }
            vec4 strand = texture(uStrands, vUv);
            if (uCutout == 1 && strand.a < uCutoff) discard;
            vec3 n = normalize(vNormal);
            float sun = max(dot(n, normalize(vec3(0.45, 0.8, 0.5))), 0.0);
            vec3 light = vec3(1.75, 1.6, 1.35) * sun + vec3(0.42, 0.47, 0.55) * (0.75 + 0.25 * n.y);
            vec3 c = vColor * light * (uCutout == 1 ? strand.rgb : vec3(1.0));
            if (uGloss > 0.0 && uCutout == 0) {
                vec3 v = normalize(uEye - vWorld);
                c += uGloss * (1.5 * pow(max(dot(n, normalize(normalize(vec3(0.45, 0.8, 0.5)) + v)), 0.0), 50.0) + 0.30 * pow(1.0 - max(dot(n, v), 0.0), 3.0) * (0.5 + 0.5 * n.y));
            }
            if (uMode == 2) c = mix(c, vec3(0.30), 0.75);
            oColor = vec4(sqrt(c), 1.0); // stored as square root: keeps dark fur smooth in 8 bits
        }
        """;

    public const string BoneVertex = """
        layout(location = 0) in vec3 aPosition;
        layout(location = 1) in vec3 aColor;
        uniform mat4 uViewProjection;
        out vec3 vColor;
        void main() { vColor = aColor; gl_Position = uViewProjection * vec4(aPosition, 1.0); }
        """;

    public const string BoneFragment = """
        in vec3 vColor;
        out vec4 oColor;
        void main() { oColor = vec4(vColor, 1.0); }
        """;

    public const string GroundVertex = """
        uniform mat4 uViewProjection;
        uniform vec3 uEye;
        uniform float uSize;
        out vec3 vWorld;
        void main() {
            vec2 c = vec2(gl_VertexID == 1 || gl_VertexID == 2 || gl_VertexID == 4 ? 1.0 : -1.0, gl_VertexID == 2 || gl_VertexID == 4 || gl_VertexID == 5 ? 1.0 : -1.0);
            vWorld = vec3(c.x * uSize + uEye.x, 0.0, c.y * uSize + uEye.z);
            gl_Position = uViewProjection * vec4(vWorld, 1.0);
        }
        """;

    public const string GroundFragment = Sky + """
        in vec3 vWorld;
        uniform vec3 uEye;
        uniform float uFade;
        uniform float uCell;
        uniform float uTravel;
        uniform vec2 uShadow;   // half width and half length of the soft shadow
        uniform float uSpacing; // between the animals of a comparison
        uniform int uCount;
        out vec4 oColor;
        void main() {
            vec2 g = (vWorld.xz + vec2(0.0, uTravel)) / uCell;
            vec2 cell = abs(fract(g - 0.5) - 0.5) / fwidth(g);
            float line = 1.0 - min(min(cell.x, cell.y), 1.0);
            line *= clamp(1.0 - max(fwidth(g.x), fwidth(g.y)) * 4.0, 0.0, 1.0);
            vec3 c = vec3(0.335, 0.360, 0.335) + line * 0.045;
            for (int i = 0; i < uCount; i++) {
                vec2 q = (vWorld.xz - vec2((float(i) - float(uCount - 1) * 0.5) * uSpacing, 0.0)) / uShadow;
                c *= 1.0 - 0.42 * exp(-dot(q, q));
            }
            float d = distance(vWorld, uEye) / uFade;
            oColor = vec4(mix(c, HORIZON, 1.0 - exp(-d * d)), 1.0);
        }
        """;

    public const string FullscreenVertex = """
        out vec2 vUv;
        void main() {
            vUv = vec2(gl_VertexID == 1 ? 2.0 : 0.0, gl_VertexID == 2 ? 2.0 : 0.0);
            gl_Position = vec4(vUv * 2.0 - 1.0, 0.0, 1.0);
        }
        """;

    public const string SkyFragment = Sky + """
        in vec2 vUv;
        out vec4 oColor;
        void main() { oColor = vec4(mix(HORIZON, vec3(0.14, 0.155, 0.17), clamp(vUv.y * 1.5 - 0.5, 0.0, 1.0)), 1.0); }
        """;

    public const string ResolveFragment = """
        in vec2 vUv;
        uniform sampler2D uImage;
        out vec4 oColor;
        void main() { oColor = vec4(pow(texture(uImage, vUv).rgb, vec3(0.91)), 1.0); } // from square root to sRGB
        """;
}
