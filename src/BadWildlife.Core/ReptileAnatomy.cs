using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// The skeleton of an animal whose legs leave the body sideways. Its lengths are shares of a trunk, not of a shoulder height,
/// because a crocodile has hardly any height to measure by. The tail simply continues the back.
/// </summary>
public sealed partial class Anatomy
{
    /// <summary>Scales, a mouth that opens, and no ears: lizards, crocodiles, snakes, and frogs without the scales.</summary>
    public bool Reptile => Recipe.Body is BodyKind.Reptile or BodyKind.Snake or BodyKind.Frog or BodyKind.Dinosaur;
    public const int ReptileTailBones = 8, FrillRibs = 4;

    /// <summary>The middle of a reptile's body at the shoulders and at the hips.</summary>
    public Vector3 ChestMiddle { get; private set; }
    public Vector3 HipMiddle { get; private set; }

    /// <summary>The line where a reptile's jaws meet, in the head's own directions: how far ahead of the skull it starts, and how high it lies.</summary>
    public (float Hinge, float Height) Mouth => (-Recipe.HeadSize * 0.35f, -Recipe.HeadSize * 0.30f);
    public Vector3 HeadPoint(float aside, float up, float ahead) => Skull + Vector3.UnitX * aside + HeadUp * up + HeadForward * ahead;

    /// <summary>The bump an eye sits in, its radius, and the direction the eye looks.</summary>
    public (Vector3 At, float Radius, Vector3 Look) EyeSpot
    {
        get
        {
            float hs = Recipe.HeadSize, high = Recipe.EyesHigh, bulge = Recipe.EyeBulge;
            var at = HeadPoint(hs * Recipe.HeadFlat * (0.66f - 0.24f * high), hs * (0.26f + 0.50f * high), hs * (0.42f - 0.20f * high));
            return (at + Vector3.UnitX * hs * 0.32f * bulge, MathF.Max(Recipe.EyeSize * 1.25f, hs * (0.30f + 0.20f * bulge)), Vector3.Normalize(Vector3.UnitX + HeadForward * (0.25f + 0.35f * Recipe.EyesForward) + HeadUp * (0.14f + 0.35f * high)));
        }
    }

    private const int TailSteps = 96;
    private Vector3[] _tail = [];

    /// <summary>Where the roots of a snake's long teeth are, ahead of the skull.</summary>
    internal float FangsAhead => (Recipe.HeadSize * 0.7f + Recipe.MuzzleLength) * 0.66f;

    private void PlaceTrunk(AnimalRecipe r)
    {
        if (Snake) { (ChestMiddle, HipMiddle) = (SnakeAt(ShoulderZ), SnakeAt(HipZ)); return; }
        if (Frog) { PlaceFrog(r); return; }
        if (Dino) { PlaceDino(r); return; }
        if (Turtle) { PlaceTurtle(r); return; }
        ChestMiddle = new(0, r.BellyClear + r.ChestDepth / 2, ShoulderZ);
        HipMiddle = new(0, r.BellyClear + r.WaistDepth / 2, HipZ);
    }

    /// <summary>Leaves the hips at the droop asked for, levels out before it would sink into the ground, and rolls up towards its end.</summary>
    private Vector3[] ReptileTail(AnimalRecipe r)
    {
        var points = new Vector3[TailSteps + 1];
        points[0] = TailRoot;
        float droop = Radians(r.TailAngle), curl = Radians(r.TailCurl), step = r.TailLength / TailSteps;
        for (int i = 0; i < TailSteps; i++)
        {
            float t = i / (float)TailSteps;
            float room = points[i].Y - TailRadius(t) - 0.006f;
            float down = MathF.Min(droop, MathF.Max(0, room) * 2.2f); // the closer to the ground, the flatter
            if (droop < 0) down = droop;
            down -= curl * t * t;
            points[i + 1] = points[i] + new Vector3(0, -MathF.Sin(down), -MathF.Cos(down)) * step;
        }
        // Whatever the curl does, the tail stays above the ground.
        float lowest = Enumerable.Range(0, TailSteps + 1).Min(i => points[i].Y - TailRadius(i / (float)TailSteps));
        if (lowest < 0.004f) for (int i = 0; i <= TailSteps; i++) points[i].Y += (0.004f - lowest) * Coat.Smooth(0, 0.5f, i / (float)TailSteps);
        return points;
    }

    private Vector3 ReptileTailPoint(float t)
    {
        if (t <= 0) return _tail[0] + (_tail[0] - _tail[1]) * -t * TailSteps;
        if (t >= 1) return _tail[^1] + (_tail[^1] - _tail[^2]) * (t - 1) * TailSteps;
        int low = Math.Min((int)(t * TailSteps), TailSteps - 1);
        return Vector3.Lerp(_tail[low], _tail[low + 1], t * TailSteps - low);
    }

    /// <summary>Half the height of the tail. A fat one swells behind the hips.</summary>
    private float ReptileTailRadius(float t)
    {
        t = Math.Clamp(t, 0, 1);
        if (Snake) return SnakeRadius(Along(HipZ - t * Recipe.TailLength));
        float thin = MathF.Pow(1 - t, 0.85f), fat = MathF.Sin(MathF.PI * MathF.Pow(t, 0.62f)) * 0.95f;
        return MathF.Max(0.0135f, Recipe.TailThickness * (thin * (1 - 0.45f * Recipe.TailFat) + fat * Recipe.TailFat));
    }

    private void Limbs(AnimalRecipe r, int hips, int chest, Action<string, int, int, Vector3, Vector3, Vector3, Vector3, Vector3> add)
    {
        float fs = r.FootSize;
        foreach (int side in new[] { 1, -1 })
        {
            if (Turtle) { TurtleLimbs(side, hips, chest, Limb); continue; }
            Limb("Front", chest, ChestMiddle + new Vector3(r.ChestWidth * 0.36f, -r.ChestDepth * 0.12f, -0.01f), r.LegLength * 0.92f, 0.03f, new(0.6f, 0.55f, -0.55f), 0.45f);
            Limb("Hind", hips, HipMiddle + new Vector3(r.HipWidth * 0.34f, -r.WaistDepth * 0.08f, 0), r.LegLength, 0.06f, new(0.6f, 0.55f, 0.60f), 0.75f);

            void Limb(string name, int parent, Vector3 joint, float length, float ahead, Vector3 pole, float turnedOut)
            {
                float angle = turnedOut * r.Sprawl;
                var pointing = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle));
                float drop = joint.Y - fs * 0.62f, most = length * 0.90f;
                // A leg too short to reach the ground beside the body stands closer to it.
                float aside = MathF.Min(length * r.Sprawl, MathF.Sqrt(MathF.Max(0.0004f, most * most - drop * drop)));
                var wrist = new Vector3(joint.X + aside, fs * 0.62f, joint.Z + ahead * length);
                var elbow = Elbow(joint, wrist, length * 0.5f, length * 0.5f, pole);
                var knuckles = wrist + pointing * fs * 1.1f - Vector3.UnitY * fs * 0.32f;
                add(name, side, parent, joint, elbow, wrist, knuckles, new Vector3(0, -knuckles.Y, 0));
            }
        }
    }

    /// <summary>The third corner of a triangle with two known sides, on the side of <paramref name="pole"/>.</summary>
    internal static Vector3 Elbow(Vector3 from, Vector3 to, float upper, float lower, Vector3 pole)
    {
        var line = to - from;
        float distance = Math.Clamp(line.Length(), MathF.Abs(upper - lower) + 1e-3f, (upper + lower) * 0.9995f);
        var along = Geo.SafeNormalize(line, -Vector3.UnitY);
        var out_ = Geo.SafeNormalize(pole - along * Vector3.Dot(pole, along), Vector3.UnitX);
        float x = (upper * upper - lower * lower + distance * distance) / (2 * distance);
        return from + along * x + out_ * MathF.Sqrt(MathF.Max(0, upper * upper - x * x));
    }

    /// <summary>One rib of the frill on the left: where it is hinged, where it points when folded along the neck, and when spread.</summary>
    public (Vector3 At, Vector3 Folded, Vector3 Open) FrillRib(int i)
    {
        float hs = Recipe.HeadSize, angle = Radians(20 + 46 * i); // from the crown around to the throat
        var out_ = Vector3.UnitX * MathF.Sin(angle) + HeadUp * MathF.Cos(angle);
        var at = HeadPoint(0, 0, -hs * 0.55f) + (Vector3.UnitX * MathF.Sin(angle) * Recipe.HeadFlat + HeadUp * MathF.Cos(angle)) * hs * 0.72f;
        // Folded, all ribs lie against the side of the neck.
        float drop = i switch { 0 => -0.16f, 1 => -0.18f, 2 => -0.10f, _ => 0.02f };
        return (at, Vector3.Normalize(-HeadForward + Vector3.UnitX * 0.22f + HeadUp * drop), Vector3.Normalize(out_ - HeadForward * 0.10f));
    }
}
