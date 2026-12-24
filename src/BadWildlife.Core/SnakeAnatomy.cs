using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// The skeleton of an animal that is all spine. It rests stretched out on its belly, five units long whatever its thickness;
/// the root is in the middle, with one row of bones to the head and another to the tip of the tail.
/// </summary>
public sealed partial class Anatomy
{
    public bool Snake => Recipe.Body == BodyKind.Snake;
    public const int SnakeBodyBones = 9, SnakeTailBones = 10, HoodBones = 3;
    /// <summary>Half the distance a fold of the skin leaves between belly and ground.</summary>
    private const float SnakeClear = 0.002f;

    /// <summary>The bones a snake bends in, from behind the head to the tip of the tail. Each holds the stretch of body up to the one before it.</summary>
    public IReadOnlyList<int> Coils { get; private set; } = [];
    /// <summary>The joints between them, one more than there are bones: the head's, then backwards, and the tip of the tail at the end.</summary>
    public IReadOnlyList<Vector3> CoilJoints { get; private set; } = [];

    /// <summary>From the nose to the tip of the tail.</summary>
    internal static float SnakeLength(AnimalRecipe r) => r.BodyLength + r.NeckLength + r.TailLength + r.HeadSize * 1.1f + r.MuzzleLength;

    private float SnakeHeadZ => ShoulderZ + Recipe.NeckLength;
    /// <summary>How far down the body a point lies: 0 at the back of the head, 1 at the tip of the tail.</summary>
    public float Along(float z) => (SnakeHeadZ - z) / (SnakeHeadZ - HipZ + Recipe.TailLength);

    /// <summary>Half the height of the body: a narrow neck, thickest before the middle, and a long taper.</summary>
    public float SnakeRadius(float along)
    {
        var r = Recipe;
        float full = r.ChestDepth / 2, u = Math.Clamp(along, 0, 1);
        if (u < 0.5f) return r.NeckThickness + (full - r.NeckThickness) * Coat.Smooth(0.02f, 0.34f, u);
        float late = r.TailThickness, end = r.Rattle > 0.02f ? MathF.Max(0.022f, late * 0.55f) : 0.012f;
        float thin = u < 0.85f ? full + (late - full) * Coat.Smooth(0.42f, 0.90f, u) / Coat.Smooth(0.42f, 0.90f, 0.85f) : late + (end - late) * (u - 0.85f) / 0.15f;
        // A sea snake's tail is an oar.
        return thin + r.Paddle * r.ChestDepth * 0.42f * Coat.Smooth(0.84f, 0.93f, u) * (1 - 0.55f * Coat.Smooth(0.96f, 1, u));
    }

    /// <summary>Width of the body relative to its height.</summary>
    public float SnakeFlat(float along) => 1 + (Recipe.ChestWidth / Recipe.ChestDepth - 1) * Coat.Smooth(0.02f, 0.25f, along) * Coat.Smooth(0.95f, 0.6f, along) + (0.28f - 1) * MathF.Min(1, Recipe.Paddle * 1.5f) * Coat.Smooth(0.84f, 0.91f, along);

    /// <summary>The middle of the resting body at this distance from the head.</summary>
    public Vector3 SnakePoint(float along)
    {
        float z = SnakeHeadZ - along * (SnakeHeadZ - HipZ + Recipe.TailLength);
        // The neck rises to the back of the skull.
        float head = Recipe.HeadSize * 0.92f + Recipe.MuzzleThickness * 0.2f, radius = SnakeRadius(along) + SnakeClear;
        return new(0, radius + (MathF.Max(head, radius) - radius) * Coat.Smooth(0.10f, 0, along), z);
    }

    private Vector3 SnakeAt(float z) => SnakePoint(Along(z));

    private int SnakeBody(AnimalRecipe r, int hips, Func<string, int, Vector3, int> add)
    {
        int last = hips;
        for (int i = 1; i <= SnakeBodyBones; i++) last = add($"Body{i}", last, SnakeAt(HipZ + r.BodyLength * i / (SnakeBodyBones + 1)));
        return last;
    }

    private Vector3[] SnakeTail() => [.. Enumerable.Range(0, TailSteps + 1).Select(i => SnakeAt(HipZ - Recipe.TailLength * i / TailSteps))];

    /// <summary>The spine is known; now the hood that hangs on its front.</summary>
    private void FinishSnake(AnimalRecipe r, List<Bone> bones, Action<string, int, Vector3> add)
    {
        var chain = new List<int> { _index["Neck2"], _index["Neck"] };
        for (int i = SnakeBodyBones; i > 0; i--) chain.Add(_index[$"Body{i}"]);
        chain.Add(_index["Hips"]);
        for (int i = 1; i <= SnakeTailBones; i++) chain.Add(_index[$"Tail{i}"]);
        Coils = chain;
        // Bones ahead of the root start at their rear end, those behind it at their front end.
        var joints = new List<Vector3> { bones[_index["Head"]].Position };
        joints.AddRange(chain.Take(SnakeBodyBones + 3).Select(b => bones[b].Position));
        joints.AddRange(chain.Skip(SnakeBodyBones + 4).Select(b => bones[b].Position));
        joints.Add(TailPoint(1));
        CoilJoints = joints;
        for (int i = 0; i < HoodBones && r.Hood > 0.02f; i++)
            for (int side = 1; side >= -1; side -= 2) add(Side($"Hood{i + 1}", side), chain[i], Flip((joints[i] + joints[i + 1]) / 2 + Vector3.UnitX * r.Hood * 0.5f, side));
    }

    /// <summary>Half the width of the open hood here; 0 beyond its ends.</summary>
    public float HoodWidth(float z)
    {
        float from = CoilHoodEnd, t = (z - from) / (SnakeHeadZ - 0.02f - from);
        return t is <= 0 or >= 1 || Recipe.Hood <= 0.02f ? 0 : Recipe.Hood * MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(t, 1.35f)), 0.75f);
    }
    private float CoilHoodEnd => ShoulderZ - Recipe.BodyLength / (SnakeBodyBones + 1) * 0.9f;

    /// <summary>How far skin follows the bones that fold the hood: the farther out, the more, so that the hood gets narrower as a whole.</summary>
    public float HoodShare(Vector3 p) => Math.Clamp(MathF.Abs(p.X) / Recipe.Hood, 0, 1);
}
