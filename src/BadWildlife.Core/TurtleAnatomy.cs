using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// Tortoises and pond turtles: a reptile whose trunk is a shell that never bends. The shell is closed all around, so whatever
/// is drawn into it is out of sight. Sea turtles are built like fish, see FishAnatomy.
/// </summary>
public sealed partial class Anatomy
{
    public bool Turtle => Recipe.Body == BodyKind.Reptile && Recipe.Shell > 0.02f;

    /// <summary>The tongue carries a worm of flesh that calls fish into the open mouth.</summary>
    public bool Lure => Turtle && Recipe.Attack == AttackKind.Snap;

    /// <summary>Half the length of the shell, half its width, and the height of its edge above the ground.</summary>
    public (float Long, float Wide, float Edge) ShellSize => (0.70f * Recipe.BodyLength * Recipe.Shell, Recipe.ChestWidth / 2, Recipe.BellyClear + Recipe.ChestDepth * Recipe.ShellRim);

    /// <summary>A point of the upper shell. In plan it is a disc: x from the middle to the side, z from the rear at -1 to the front at 1.</summary>
    /// <param name="lift">Above the smooth dome, as a share of its height.</param>
    /// <param name="roomy">Higher, for a crude shell over a crude body.</param>
    internal Vector3 OnTurtle(float x, float z, float lift, bool roomy = false)
    {
        var r = Recipe;
        var (length, wide, edge) = ShellSize;
        float far = MathF.Min(1, x * x + z * z), high = r.ChestDepth * (1 - r.ShellRim) * (roomy ? 1.12f : 1);
        float dome = MathF.Pow(1 - far, 0.85f - 0.45f * r.ShellSteep);
        // The front edge of a saddleback arches up, so that it can stretch its neck.
        float saddle = r.ShellSaddle * high * 0.60f * Coat.Smooth(0.30f, 1, z) * Coat.Smooth(1, 0.35f, x);
        return new(x * wide * (1 - r.ShellPear * 0.45f * z), edge + high * (dome + lift) + saddle, z * length);
    }

    /// <summary>The edge of the belly plate below that point of the shell's edge.</summary>
    internal Vector3 UnderTurtle(Vector2 at)
    {
        var (length, wide, _) = ShellSize;
        return new(at.X * wide * 0.70f, Recipe.BellyClear, at.Y * length * 0.88f);
    }

    /// <summary>Halfway between the belly plate and the edge: where head and legs come out.</summary>
    private float Opening => Recipe.BellyClear + Recipe.ChestDepth * Recipe.ShellRim * 0.50f;

    private void PlaceTurtle(AnimalRecipe r)
    {
        ChestMiddle = new(0, Opening, ShoulderZ * 0.9f);
        HipMiddle = new(0, Opening, HipZ * 0.9f);
        // Leaves the shell flat and rises, or sinks, only in front of it.
        _neck = new Vector3[NeckSteps + 1];
        _neck[0] = new(0, Opening + r.ChestDepth * r.ShellRim * 0.05f, ShellSize.Long * 0.80f);
        for (int i = 0; i < NeckSteps; i++)
        {
            float t = (i + 0.5f) / NeckSteps, angle = Radians(r.NeckAngle) * 1.5f * Coat.Smooth(0.05f, 0.55f, t) * (1 - 0.45f * Coat.Smooth(0.6f, 1, t));
            _neck[i + 1] = _neck[i] + new Vector3(0, MathF.Sin(angle), MathF.Cos(angle)) * r.NeckLength / NeckSteps;
        }
    }

    private Vector3 TurtleNeck(float t)
    {
        float at = Math.Clamp(t, 0, 1) * NeckSteps;
        int low = Math.Min((int)at, NeckSteps - 1);
        return Vector3.Lerp(_neck[low], _neck[low + 1], at - low);
    }

    private Vector3 TurtleTailRoot => new(0, Recipe.BellyClear + Recipe.ChestDepth * Recipe.ShellRim * 0.45f, -ShellSize.Long * 0.82f);

    private void TurtleLimbs(int side, int hips, int chest, Action<string, int, Vector3, float, float, Vector3, float> limb)
    {
        var r = Recipe;
        var (length, wide, _) = ShellSize;
        limb("Front", chest, new Vector3(wide * 0.50f * (1 - r.ShellPear * 0.28f), Opening, length * 0.62f), r.LegLength * 0.95f, 0.16f, new(0.6f, 0.1f, -0.8f), 0.55f);
        limb("Hind", hips, new Vector3(wide * 0.50f * (1 + r.ShellPear * 0.28f), Opening, -length * 0.62f), r.LegLength, -0.10f, new(0.6f, 0.1f, 0.8f), 0.65f);
    }
}
