using System.Numerics;

namespace BadWildlife.Core;

/// <summary>
/// The animal's knees give way, it topples onto its left side and lies still. How it comes to rest is fitted to the real
/// body, so a thin deer and a round bear both lie on the ground, and a stag's head is propped up by its antlers.
/// </summary>
internal sealed class Death
{
    private readonly Anatomy _a;
    private readonly (Vector3 Position, Vertex Skin)[] _skin;
    private readonly int[] _all, _solid;

    public Death(Anatomy a, AnimalMesh body)
    {
        _a = a;
        _skin = [.. body.Vertices.Select(v => (v.Position / a.Recipe.Size, v))];
        _all = [.. Enumerable.Range(0, _skin.Length)];
        _solid = a.Bat ? _all : Points(b => !IsEar(b)); // a bat's ears can be as long as its body
    }

    /// <summary>Seconds from the first stagger to lying still. Big animals take longer to fall.</summary>
    public float Duration => Math.Clamp(2.4f * MathF.Sqrt(_a.Recipe.Size), 1.3f, 3.2f);

    /// <param name="stand">The pose for a given amount of buckling, 0 to 1, with the feet on the ground.</param>
    public Func<float, Pose> Build(Func<float, Pose> stand)
    {
        var lying = Lie();
        float pressed = MathF.Min(0, Lowest(lying, _solid)); // flesh that flattens under the animal's weight
        if (_a.Bat) pressed = MathF.Max(pressed, -0.04f);
        int hips = _a["Hips"];
        var speed = new (float Start, float Length)[_a.Bones.Count];
        for (int b = 0; b < speed.Length; b++)
            speed[b] = _a.Bat && IsEar(b) ? (0.12f, 0.20f) : Under(b, _a["Neck"]) ? (0.30f, 0.42f) : Under(b, _a["Tail1"]) || _a.SideTails.Any(s => s.Bones.Contains(b)) ? (0.34f, 0.44f) : Under(b, _a.Find("Chest")) ? (0.22f, 0.44f) : (0.27f, 0.44f);

        return t =>
        {
            var pose = stand(Ease(t / 0.36f));
            // Falls faster and faster, then rebounds once, barely.
            float fall = Math.Clamp((t - 0.20f) / 0.38f, 0, 1);
            float rebound = t > 0.58f && t < 0.72f ? MathF.Sin((t - 0.58f) / 0.14f * MathF.PI) * 0.035f : 0;
            float over = fall * fall * (1.6f - 0.6f * fall) - rebound;
            for (int b = 0; b < pose.Rotations.Length; b++)
                pose.Rotations[b] = Quaternion.Slerp(pose.Rotations[b], lying.Rotations[b], b == hips ? over : Ease((t - speed[b].Start) / speed[b].Length));
            // The legs fold under the weight; stiff ones would push the body up as it rolls.
            float fold = MathF.Sin(MathF.PI * Math.Clamp((t - 0.16f) / 0.50f, 0, 1));
            foreach (var leg in _a.Reptile && !_a.Dino || _a.Bat ? [] : _a.Legs)
            {
                pose.Rotations[leg.Upper] *= Pitch(leg.Front ? 0.35f * fold : -0.45f * fold);
                pose.Rotations[leg.Lower] *= Pitch(leg.Front ? -0.85f * fold : 0.85f * fold);
                pose.Rotations[leg.Shank] *= Pitch(leg.Front ? 1.0f * fold : -0.65f * fold);
            }
            pose.Translations[hips] = Vector3.Lerp(pose.Translations[hips], lying.Translations[hips], over);
            // Something always touches the ground: neither sinking in nor hovering.
            pose.Translations[hips] += Vector3.UnitY * (pressed - Lowest(pose, _solid)) * (_a.Bat ? 1 : Ease(t / (_a.Reptile && !_a.Dino ? 0.10f : 0.25f)));
            return pose;
        };
    }

    /// <summary>Alive and annoyed: a turtle on its back rocks, waves its legs and pushes with its head. One round of it, for a loop.</summary>
    public Func<float, Pose> OnItsBack()
    {
        int hips = _a["Hips"];
        return t =>
        {
            var pose = Lie();
            float at = t * MathF.Tau, effort = 0.65f + 0.35f * MathF.Sin(at);
            pose.Rotations[hips] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -MathF.PI + 0.20f * MathF.Sin(at * 2) * effort) * Pitch(0.05f * MathF.Sin(at));
            pose.Rotations[_a["Jaw"]] = Pitch(0.10f + 0.10f * MathF.Sin(at + 1));
            for (int i = 0; i < _a.NeckBones; i++) pose.Rotations[_a[_a.NeckBone(i)]] *= Yaw(0.35f / _a.NeckBones * MathF.Sin(at + 0.8f)) * Pitch(-0.30f / _a.NeckBones * effort);
            for (int i = 0; i < 4; i++)
            {
                var leg = _a.Legs[i];
                float side = leg.Left ? 1 : -1, beat = MathF.Sin(at * 3 + (leg.Front == leg.Left ? 0 : MathF.PI));
                pose.Rotations[leg.Upper] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, side * (0.10f + 0.15f * beat)) * Yaw(0.55f * beat * effort);
                pose.Rotations[leg.Lower] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, side * (-0.20f + 0.25f * MathF.Cos(at * 3 + i)));
            }
            pose.Translations[hips] = new Vector3(0, _a[hips].Y, _a[hips].Z);
            pose.Translations[hips].Y -= Lowest(pose, Points(b => b == hips));
            return pose;
        };
    }

    private Pose Lie()
    {
        var pose = new Pose(_a.Bones.Count);
        for (int i = 1; i < _a.Bones.Count; i++) pose.Translations[i] = _a[i] - _a[_a.Bones[i].Parent];
        if (_a.Dino) return LieLikeADino(pose);
        if (_a.Reptile) return LieLikeAReptile(pose);
        if (_a.Bat) return LieLikeABat(pose);
        int hips = _a["Hips"];
        pose.Rotations[hips] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -1.52f);
        if (!_a.Bird)
        {
            pose.Rotations[_a["Spine"]] = Pitch(0.05f);
            pose.Rotations[_a["Chest"]] = Pitch(0.07f);
        }
        foreach (var leg in _a.Legs)
        {
            // Limp legs: slightly bent, and the upper one of each pair a bit ahead of the lower.
            float ahead = leg.Left ? 0.06f : -0.20f;
            pose.Rotations[leg.Upper] = Pitch((leg.Front ? -0.12f : 0.10f) + ahead);
            pose.Rotations[leg.Lower] = Pitch(leg.Front ? 0.20f : -0.15f);
            pose.Rotations[leg.Shank] = Pitch(leg.Front ? 0.25f : 0.20f);
            pose.Rotations[leg.Foot] = Pitch(0.35f);
        }

        int[] trunk = [_a["Hips"], _a.Find("Spine"), _a.Find("Chest"), _a.Find("Keel")];
        var body = Points(b => trunk.Contains(b));
        pose.Translations[hips] = new Vector3(_a[hips].Y * 0.42f, _a[hips].Y, _a[hips].Z);
        pose.Translations[hips].Y -= Lowest(pose, body);
        // It lies on its folded wing, which gives way a little.
        if (_a.Wings is not null) pose.Translations[hips].Y -= 0.7f * MathF.Min(0, Lowest(pose, Points(b => Under(b, _a["WingL"]))));

        // Everything that hangs off the trunk sinks until it touches the ground.
        foreach (var leg in _a.Legs) Sink(pose, [leg.Upper], leg.Lower, -Vector3.UnitY, -0.35f, leg.Left ? 0.30f : 0.45f);
        Sink(pose, [_a["Neck"], _a["Neck2"]], _a["Head"], Vector3.Normalize(_a[_a["Head"]] - _a[_a["Neck"]]), -0.9f, 0.7f);
        Sink(pose, [_a["Head"]], _a["Head"], _a.HeadForward, -0.3f, 0.5f);
        for (int i = 1; i < Anatomy.TrunkBones && _a.Find("Trunk1") >= 0; i += 2)
            Sink(pose, [_a[$"Trunk{i}"], _a[$"Trunk{i + 1}"]], _a[$"Trunk{i}"], -Vector3.UnitY, -0.8f, 0.8f);
        foreach (string ear in _a.Bird ? [] : new[] { "EarL", "EarR" }) Sink(pose, [_a[ear]], _a[ear], _a.Recipe.EarFlap > 0.05f ? -Vector3.UnitZ : _a.Recipe.EarSplay > 110 ? -_a.HeadUp : _a.HeadUp, -1.4f, 0.3f); // hanging ears fold the other way
        // A spread fan would stand in the ground; it turns until it lies flat.
        if (_a.Bird) Sink(pose, [_a["Tail1"]], _a["Tail1"], Vector3.UnitZ, 1.45f, 0);
        if (!_a.Bird) Sink(pose, [_a["Tail1"], _a["Tail2"]], _a["Tail2"], _a.TailDirection, _a.Recipe.TailClub + _a.Recipe.TailSpikes + _a.Recipe.TailFin > 0.01f ? -1 : -0.5f, 0.6f);
        foreach (var (bones, turn, phase) in _a.SideTails)
        {
            // The fan stood upright once the animal lay on its side; the tails fall down and spread over the ground.
            var spread = Quaternion.CreateFromAxisAngle(Vector3.UnitX, phase * 3);
            pose.Rotations[bones[0]] = spread * pose.Rotations[bones[0]];
            var direction = Vector3.Normalize(Vector3.Transform(Vector3.Transform(_a.TailDirection, turn), spread));
            float level = MathF.Acos(Math.Clamp(direction.X, -1, 1)) - MathF.PI / 2; // the animal's left is down
            Sink(pose, [bones[0]], bones[0], direction, level - 0.6f, level + 0.6f);
        }
        return pose;
    }

    /// <summary>On its side, legs limp, neck and tail along the ground whatever their length.</summary>
    private Pose LieLikeADino(Pose pose)
    {
        int hips = _a["Hips"];
        pose.Rotations[hips] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -1.50f);
        pose.Rotations[_a["Spine"]] = Pitch(0.04f);
        pose.Rotations[_a["Chest"]] = Pitch(0.05f);
        pose.Rotations[_a["Jaw"]] = Pitch(0.30f);
        foreach (var leg in _a.Legs)
        {
            float ahead = leg.Left ? 0.10f : -0.25f;
            pose.Rotations[leg.Upper] = Pitch((leg.Front ? -0.15f : 0.15f) + ahead);
            pose.Rotations[leg.Lower] = Pitch(leg.Front ? 0.20f : -0.10f);
            pose.Rotations[leg.Shank] = Pitch(0.15f);
            pose.Rotations[leg.Foot] = Pitch(0.45f);
        }
        int[] trunk = [hips, _a["Spine"], _a["Chest"]];
        pose.Translations[hips] = new Vector3(_a[hips].Y * 0.42f, _a[hips].Y, _a[hips].Z);
        pose.Translations[hips].Y -= Lowest(pose, Points(b => trunk.Contains(b)));
        foreach (var leg in _a.Legs) Sink(pose, [leg.Upper], leg.Lower, -Vector3.UnitY, -0.40f, leg.Left ? 0.35f : 0.50f);
        if (_a.Recipe.Biped) foreach (string arm in new[] { "L", "R" }) Sink(pose, [_a["ArmUpper" + arm]], _a["ArmLower" + arm], -Vector3.UnitY, -0.6f, 1.0f);
        // Joint by joint, so that a long neck lies down along its length.
        for (int i = 0; i < _a.NeckBones; i += 2) Drop(pose, [_a[_a.NeckBone(i)], _a[_a.NeckBone(i + 1)]], _a[_a.NeckBone(i + 1)], Vector3.UnitY);
        Drop(pose, [_a["Head"]], _a["Head"], Vector3.UnitY);
        for (int i = 1; i < _a.TailBones; i += 2) Drop(pose, [_a[$"Tail{i}"], _a[$"Tail{i + 1}"]], _a[$"Tail{i}"], -Vector3.UnitY);
        return pose;
    }

    /// <summary>On its back, wings half open on the ground and feet curled over the belly.</summary>
    private Pose LieLikeABat(Pose pose)
    {
        int hips = _a["Hips"];
        pose.Rotations[hips] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -3.02f);
        var wings = BatWing.InTheAir(0.55f, -0.12f, 0);
        BatWing.Apply(_a, pose, wings, 1);
        BatWing.Apply(_a, pose, BatWing.InTheAir(0.42f, -0.16f, 0), -1);
        foreach (var leg in _a.Legs)
        {
            float side = leg.Left ? 1 : -1;
            pose.Rotations[leg.Upper] = Yaw(side * 0.35f) * Pitch(0.45f);
            pose.Rotations[leg.Lower] = Pitch(-1.1f);
            pose.Rotations[leg.Shank] = Pitch(0.6f);
        }
        int[] trunk = [hips, _a["Spine"], _a["Chest"]];
        pose.Translations[hips] = _a[hips];
        pose.Translations[hips].Y -= Lowest(pose, Points(b => trunk.Contains(b)));
        pose.Rotations[_a["Neck"]] = Yaw(0.35f);
        Sink(pose, [_a["Neck"], _a["Neck2"]], _a["Head"], Vector3.Normalize(_a[_a["Head"]] - _a[_a["Neck"]]), -0.9f, 0.7f);
        Sink(pose, [_a["Head"]], _a["Head"], _a.HeadForward, -0.3f, 0.5f);
        foreach (string ear in new[] { "EarL", "EarR" }) Sink(pose, [_a[ear]], _a[ear], _a.HeadUp, -2.5f, 0.3f);
        return pose;
    }

    /// <summary>Too flat to lie on its side, it ends belly up with its legs in the air. A narrow one like a chameleon does lie on its side.</summary>
    private Pose LieLikeAReptile(Pose pose)
    {
        var r = _a.Recipe;
        int hips = _a["Hips"];
        bool narrow = MathF.Max(r.ChestWidth, r.HipWidth) < MathF.Max(r.ChestDepth, r.WaistDepth) * 0.85f;
        pose.Rotations[hips] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, narrow ? -1.50f : -2.98f);
        pose.Rotations[_a["Spine"]] = Yaw(0.10f);
        pose.Rotations[_a["Chest"]] = Yaw(0.08f);
        pose.Rotations[_a["Jaw"]] = Pitch(0.22f);
        foreach (var leg in _a.Legs)
        {
            // Half folded over the belly, each a little differently.
            float side = leg.Left ? 1 : -1, odd = leg.Left == leg.Front ? 0.14f : -0.10f;
            pose.Rotations[leg.Upper] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, side * (-0.55f + odd)) * Yaw(side * (leg.Front ? 0.2f : -0.2f));
            pose.Rotations[leg.Lower] = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, side * (-0.35f - odd));
            pose.Rotations[leg.Shank] = Pitch(0.35f);
            pose.Rotations[leg.Foot] = Pitch(0.45f);
        }
        int[] trunk = [hips, _a["Spine"], _a["Chest"]];
        pose.Translations[hips] = new Vector3(_a[hips].Y * 0.5f, _a[hips].Y, _a[hips].Z);
        pose.Translations[hips].Y -= Lowest(pose, Points(b => trunk.Contains(b)));
        if (narrow) foreach (var leg in _a.Legs.Where(l => l.Left || Lowest(pose, Points(b => Under(b, l.Lower))) < 0)) Drop(pose, [leg.Upper, leg.Lower], leg.Lower, Vector3.UnitZ, 2.2f);
        // On its back what hangs down is the crown of the head and the top of the tail; on its side, the left of both.
        var axis = narrow ? Vector3.UnitY : -Vector3.UnitX;
        Drop(pose, _a.Turtle ? [.. Enumerable.Range(0, _a.NeckBones).Select(i => _a[_a.NeckBone(i)]), _a["Head"]] : [_a["Neck"], _a["Neck2"], _a["Head"]], _a["Head"], axis);
        for (int i = 1; i < _a.TailBones; i += 2) Drop(pose, [_a[$"Tail{i}"], _a[$"Tail{i + 1}"]], _a[$"Tail{i}"], axis * -1);
        return pose;
    }

    /// <summary>Turns a chain about an axis, one way or the other, until its skin just touches the ground.</summary>
    private void Drop(Pose pose, int[] chain, int tip, Vector3 axis, float range = 1)
    {
        var points = Points(b => Under(b, tip));
        if (points.Length == 0) return;
        var start = chain.Select(b => pose.Rotations[b]).ToArray();
        // Of all turns the smallest that brings the lowest point closest to the ground.
        float best = 0, miss = float.MaxValue;
        float step = 0.075f * range * chain.Length / 2;
        for (int i = 0; i <= 16; i++) Try((i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * step);
        float rough = best;
        foreach (float part in (ReadOnlySpan<float>)[-0.5f, 0.5f, -0.25f, 0.25f]) Try(rough + part * step);
        Height(best);

        void Try(float angle)
        {
            float off = MathF.Abs(Height(angle));
            if (off < miss - 0.004f) (best, miss) = (angle, off);
        }

        float Height(float angle)
        {
            for (int i = 0; i < chain.Length; i++) pose.Rotations[chain[i]] = Quaternion.CreateFromAxisAngle(Vector3.Normalize(axis), angle / chain.Length) * start[i];
            return Lowest(pose, points);
        }
    }

    private static Quaternion Yaw(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, angle);

    /// <summary>Bends a chain of bones towards the ground, or up out of it, until the part that starts at <paramref name="tip"/> just touches.</summary>
    private void Sink(Pose pose, int[] chain, int tip, Vector3 direction, float least, float most)
    {
        var points = Points(b => Under(b, tip) && (tip != _a["Head"] || !IsEar(b) && !Under(b, _a.Find("Trunk1"))));
        if (points.Length == 0) return;
        var axis = Geo.SafeNormalize(Vector3.Cross(direction, Vector3.UnitX), Vector3.UnitZ);
        var start = chain.Select(b => pose.Rotations[b]).ToArray();
        float low = least, high = most;
        if (Height(high) < 0)
        {
            for (int i = 0; i < 14; i++)
            {
                float middle = (low + high) / 2;
                if (Height(middle) < 0) high = middle; else low = middle;
            }
            Height(low);
        }

        float Height(float angle)
        {
            for (int i = 0; i < chain.Length; i++)
                pose.Rotations[chain[i]] = Quaternion.CreateFromAxisAngle(axis, angle / chain.Length) * start[i];
            return Lowest(pose, points);
        }
    }

    private bool IsEar(int bone) => bone == _a.Find("EarL") || bone == _a.Find("EarR");

    private bool Under(int bone, int ancestor)
    {
        if (ancestor < 0) return false;
        while (bone > ancestor) bone = _a.Bones[bone].Parent; // parents always come first
        return bone == ancestor;
    }

    /// <summary>Skin that mostly follows the given bones.</summary>
    private int[] Points(Func<int, bool> bones) => [.. _all.Where(i =>
    {
        float sum = 0;
        for (int k = 0; k < 4; k++) if (_skin[i].Skin.Weights[k] > 0 && bones(_skin[i].Skin.Joint(k))) sum += _skin[i].Skin.Weights[k];
        return sum > 0.5f;
    })];

    /// <summary>Height of the lowest point of the skin.</summary>
    public float Lowest(Pose pose) => Lowest(pose, _all);

    private float Lowest(Pose pose, int[] points)
    {
        var world = Motion.World(_a, pose);
        float lowest = float.MaxValue;
        foreach (int i in points)
        {
            var (p, skin) = _skin[i];
            float y = 0;
            for (int k = 0; k < 4; k++)
                if (skin.Weights[k] > 0) y += Vector3.Transform(p - _a[skin.Joint(k)], world[skin.Joint(k)]).Y * skin.Weights[k];
            lowest = MathF.Min(lowest, y);
        }
        return lowest;
    }

    private static Quaternion Pitch(float angle) => Quaternion.CreateFromAxisAngle(Vector3.UnitX, angle);
    private static float Ease(float x) { x = Math.Clamp(x, 0, 1); return x * x * (3 - 2 * x); }
}
