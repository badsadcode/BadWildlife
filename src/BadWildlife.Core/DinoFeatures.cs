using System.Numerics;

namespace BadWildlife.Core;

/// <summary>What only dinosaurs have: a shield over the neck, crests, a horny beak, hands, a sickle claw, feathers, and three-toed or column feet.</summary>
internal sealed partial class Features
{
    /// <summary>In the middle of the body, or on both sides at once.</summary>
    private void DinoMiddle()
    {
        if (_r.Shield > 0.03f) Shield();
        if (_r.CrestTube > 0.03f) CrestTube();
        if (_r.HornBeak > 0.05f && detail >= 1) BeakTips();
        if (_r.HeadDome > 0.4f && _r.Biped && detail >= 3) DomeKnobs();
        if (_r.TailClub > 0.01f || _r.TailSpikes > 0.01f || _r.TailFin > 0.01f) TailEnd(a.Tails[0]);
    }

    /// <summary>On the left; the caller mirrors it.</summary>
    private void DinoLeft()
    {
        if (_r.CrestPair > 0.03f) CrestPair();
        if (_r.Biped) Hand();
        if (_r.Plumes > 0.05f) Plumage();
        foreach (var leg in a.Legs.Where(l => l.Left))
            if (scant) continue; // so few triangles leave no shins for them to hang on
            else if (_r.Foot == FootKind.Pad) Sole(leg); else ClawedFoot(leg);
    }

    /// <summary>A bony sheet that rises from the back of the skull: thick at the rim, scalloped or spiked along it.</summary>
    private void Shield()
    {
        int around = detail switch { 3 => 14, 2 => 10, 1 => 8, _ => scant ? 4 : 6 };
        float size = _r.Shield, hs = _r.HeadSize, thick = 0.012f + size * 0.035f;
        // Leans back over the neck.
        const float lean = 0.88f;
        Vector3 rise = Vector3.Normalize(a.HeadUp * MathF.Cos(lean) - a.HeadForward * MathF.Sin(lean)), front = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, rise));
        if (Vector3.Dot(front, a.HeadForward) < 0) front = -front;
        var center = a.HeadPoint(0, hs * 0.10f, -hs * 0.45f);
        Vector3 dark = coat.Plain * 0.75f, rim = Vector3.Lerp(coat.Frill, coat.Horn, 0.35f);
        var mark = mesh.Mark;
        // Rings from the inside out: front near the skull, front half-way, the rim, back half-way.
        for (int i = 0; i <= around; i++)
        {
            float angle = Mix(-2.05f, 2.05f, i / (float)around);
            var (sin, cos) = MathF.SinCos(angle);
            float reach = size * (0.72f + 0.28f * MathF.Max(0, cos)) * (i % 2 == 0 ? 1 : 1.05f);
            var out_ = Vector3.UnitX * sin * _r.ShieldWidth + rise * cos;
            // The sides bend back like a saddle.
            Vector3 Bent(float t) => center + out_ * (hs * 0.55f + (reach - hs * 0.1f) * t) - front * size * 0.16f * sin * sin * t * t;
            mesh.Add(new(Bent(0) + front * thick, default, coat.Plain, _head, Whole));
            mesh.Add(new(Bent(0.55f) + front * thick, default, coat.Frill, _head, Whole));
            mesh.Add(new(Bent(1), default, rim, _head, Whole));
            mesh.Add(new(Bent(0.5f) - front * thick, default, dark, _head, Whole));
            mesh.Add(new(Bent(-0.1f) - front * thick, default, dark, _head, Whole));
        }
        for (int i = 0; i < around; i++)
            for (int k = 0, on = scant ? 2 : 1; k < 4; k += on)
            {
                int p = mark.Points + i * 5 + k, q = p + 5;
                mesh.Triangle(p, p + on, q); mesh.Triangle(q, p + on, q + on);
            }
        mesh.SmoothNormals(mark.Points, mark.Indices);
        if (detail < 1) return;
        int count = detail switch { 3 => 11, 2 => 7, _ => 5 };
        float longest = _r.ShieldSpikes, knob = 0.05f * size + 0.008f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (count - 1f) * 2 - 1, angle = t * 1.75f;
            var (sin, cos) = MathF.SinCos(angle);
            var out_ = Vector3.Normalize(Vector3.UnitX * sin * _r.ShieldWidth + rise * cos);
            float reach = size * (0.72f + 0.28f * MathF.Max(0, cos));
            var at = center + (Vector3.UnitX * sin * _r.ShieldWidth + rise * cos) * (hs * 0.45f + reach) - front * size * 0.16f * sin * sin;
            // The longest beside the middle, as on a styracosaur; the one in the middle would hide between them.
            float length = MathF.Max(knob * 1.4f, longest * MathF.Exp(-MathF.Pow((MathF.Abs(t) - 0.30f) / 0.42f, 2)));
            if (MathF.Abs(t) < 0.05f) length = MathF.Max(knob * 1.4f, longest * 0.25f);
            float wide = MathF.Max(knob, length * 0.14f);
            var along = Vector3.Normalize(Vector3.Cross(out_, front));
            Tube([new(at - out_ * wide * 0.7f, along * wide, Vector3.Cross(out_, along) * MathF.Max(thick * 0.8f, wide * 0.6f), _head, Whole)], detail >= 3 && longest > 0.05f ? 5 : 4, (_, _) => coat.Horn * 0.75f, at + out_ * length - front * length * 0.25f, coat.Horn, _head, Whole);
        }
    }

    /// <summary>A parasaurolophus's trombone: from the forehead back over the neck, bent down a little.</summary>
    private void CrestTube()
    {
        float hs = _r.HeadSize, length = _r.CrestTube, thick = MathF.Max(0.012f, hs * 0.40f);
        Vector3 start = a.HeadPoint(0, hs * 0.55f, hs * 0.55f), back = Vector3.Normalize(-a.HeadForward + a.HeadUp * 0.62f);
        int steps = detail switch { 3 => 5, 2 => 4, _ => 2 }, sides = detail switch { 3 => 7, 2 => 5, _ => 4 };
        var rings = new List<Ring>();
        for (int i = 0; i < steps; i++)
        {
            float t = i / (float)steps;
            rings.Add(At(t, thick * (0.95f - 0.35f * t + 0.10f * MathF.Sin(MathF.PI * t))));
        }
        Tube(rings, sides, (s, k) => Vector3.Lerp(coat.Plain, coat.Frill, Coat.Smooth(0.15f, 0.55f, s / (float)steps)), At(1, 0).Center, coat.Frill * 0.8f, _head, Whole);

        Ring At(float t, float size)
        {
            var at = start + back * length * t - a.HeadUp * length * 0.22f * t * t;
            var along = Vector3.Normalize(back * length - a.HeadUp * length * 0.44f * t);
            return new(at, Vector3.UnitX * size * 0.72f, Vector3.Cross(along, Vector3.UnitX) * size, _head, Whole);
        }
    }

    /// <summary>One of two thin half-moons that stand on the snout like the visor of a helmet.</summary>
    private void CrestPair()
    {
        float hs = _r.HeadSize, high = _r.CrestPair, from = hs * 0.75f + _r.MuzzleLength * 0.75f, to = -hs * 0.65f, aside = hs * 0.30f * _r.HeadFlat;
        int steps = detail switch { 3 => 7, 2 => 5, _ => 3 };
        var mark = mesh.Mark;
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps, ahead = Mix(from, to, t);
            float up = high * MathF.Pow(MathF.Sin(MathF.PI * Mix(0.04f, 0.90f, t)), 0.8f);
            var foot = Surface(a.HeadPoint(aside * 0.5f, a.Mouth.Height + _r.MuzzleThickness * 0.6f, ahead), Vector3.Normalize(a.HeadUp + Vector3.UnitX * 0.25f));
            var color = Vector3.Lerp(coat.Frill, coat.Plain, 0.2f);
            mesh.Add(new(foot + Vector3.UnitX * 0.006f - a.HeadUp * 0.01f, default, color * 0.8f, _head, Whole));
            mesh.Add(new(foot - Vector3.UnitX * 0.006f - a.HeadUp * 0.01f, default, color * 0.8f, _head, Whole));
            mesh.Add(new(foot + a.HeadUp * up + Vector3.UnitX * up * 0.22f, default, coat.Frill, _head, Whole));
        }
        for (int i = 0; i < steps; i++)
        {
            int l = mark.Points + i * 3, r = l + 1, t = l + 2;
            mesh.Triangle(l, l + 3, t); mesh.Triangle(l + 3, t + 3, t);
            mesh.Triangle(r, t, r + 3); mesh.Triangle(r + 3, t, t + 3);
        }
        mesh.SmoothNormals(mark.Points, mark.Indices);
    }

    /// <summary>The horny edge of the upper jaw, drawn out into a hook in front of the lower one.</summary>
    private void BeakTips()
    {
        float tip = _r.MuzzleThickness * _r.MuzzleTaper, hook = _r.HornBeak, wide = tip * _r.SnoutWidth;
        Vector3 ahead = a.HeadForward, up = a.HeadUp;
        var from = a.HeadPoint(0, a.Mouth.Height + tip * 0.70f, MouthEnd - tip * 1.0f);
        Tube([new(from, Vector3.UnitX * wide * 0.92f, up * tip * 0.86f, _head, Whole), new(from + ahead * tip * 0.75f - up * tip * 0.05f, Vector3.UnitX * wide * 0.66f, up * tip * 0.74f, _head, Whole)],
            detail >= 3 ? 8 : 5, (_, _) => coat.Horn, from + ahead * tip * (1.05f + 0.25f * hook) - up * tip * (0.55f + 0.9f * hook), coat.Horn * 0.75f, _head, Whole);
    }

    /// <summary>A garland of bony lumps around the back of a pachycephalosaur's dome.</summary>
    private void DomeKnobs()
    {
        float hs = _r.HeadSize;
        for (int i = 0; i < 9; i++)
        {
            float angle = Mix(-2.0f, 2.0f, i / 8f);
            var (sin, cos) = MathF.SinCos(angle);
            var out_ = Vector3.Normalize(Vector3.UnitX * sin - a.HeadForward * cos + a.HeadUp * 0.12f);
            var at = Surface(a.HeadPoint(0, hs * 0.12f, -hs * 0.05f), out_);
            float size = hs * (0.20f + 0.10f * cos);
            var (n, b) = Geo.Frame(out_);
            Tube([new(at - out_ * size * 0.3f, n * size * 0.6f, b * size * 0.6f, _head, Whole)], 4, (_, _) => coat.Horn * 0.8f, at + out_ * size, coat.Horn, _head, Whole);
        }
    }

    // ---------------------------------------------------------------- hands and feet

    private Vector3 Limbs()
    {
        Span<float> parts = stackalloc float[Enum.GetValues<Part>().Length];
        parts[(int)Part.Foot] = 1;
        return coat.Pattern(new Vector3(0.1f, 0.05f, 0), Vector3.Normalize(new Vector3(0.3f, 1, 0.2f)), parts, inside: false);
    }

    private void Hand()
    {
        if (detail < 1) return;
        var (_, _, wrist, tip) = a.Arm;
        uint bone = (uint)a["HandL"];
        var pointing = Vector3.Normalize(tip - wrist);
        var across = Geo.SafeNormalize(Vector3.UnitX - pointing * pointing.X, Vector3.UnitZ);
        var palm = Vector3.Cross(pointing, across);
        float length = Vector3.Distance(wrist, tip), thick = MathF.Max(0.007f, _r.ArmThickness * 0.42f);
        var skin = Limbs();
        if (detail < 2)
        {
            // Far away the flesh of a thin arm is simplified out of existence; this keeps the hand from floating.
            var (_, elbow, _, _) = a.Arm;
            float arm = _r.ArmThickness * 0.8f;
            uint lower = (uint)a["ArmLowerL"], upper = (uint)a["ArmUpperL"];
            var shoulder = a.Arm.Shoulder;
            Tube([new(shoulder, across * arm, palm * arm, upper, Whole), new(elbow, across * arm * 0.9f, palm * arm * 0.9f, lower, Whole), new(wrist, across * arm * 0.7f, palm * arm * 0.7f, bone, Whole)], 3, (_, _) => skin, tip, skin, bone, Whole);
        }
        int fingers = detail >= 2 ? _r.HandFingers : _r.HandClaws > 0.15f ? 2 : 0;
        for (int i = 0; i < fingers; i++)
        {
            float t = fingers == 1 ? 0 : i / (fingers - 1f) * 2 - 1;
            var direction = Vector3.Normalize(pointing + across * t * 0.42f);
            Vector3 root = Vector3.Lerp(wrist, tip, 0.30f) + across * t * _r.ArmThickness * 0.45f, end = root + direction * length * (0.72f + 0.12f * (1 - MathF.Abs(t)));
            Claw(root, end, direction, palm, thick, _r.HandClaws, bone, skin);
        }
    }

    /// <summary>One finger or toe with a curved claw.</summary>
    private void Claw(Vector3 root, Vector3 end, Vector3 direction, Vector3 down, float thick, float claw, uint bone, Vector3 skin)
    {
        var side = Vector3.Normalize(Vector3.Cross(direction, down));
        var up = Vector3.Cross(side, direction);
        Tube([new(root, side * thick * 1.1f, up * thick * 1.1f, bone, Whole), new(end - direction * thick * 0.4f, side * thick * 0.85f, up * thick * 0.85f, bone, Whole)], detail >= 3 ? 4 : 3, (_, _) => skin, end + direction * thick * 0.4f, skin * 0.8f, bone, Whole);
        if (claw < 0.008f) return;
        var from = end - direction * thick * 0.5f;
        float wide = MathF.Max(thick * 0.55f, claw * 0.13f);
        var rings = new List<Ring> { new(from, side * wide, up * wide * 1.25f, bone, Whole) };
        if (detail >= 3) rings.Add(new(from + direction * claw * 0.62f + down * claw * 0.10f, side * wide * 0.62f, up * wide * 0.85f, bone, Whole));
        Tube(rings, detail >= 3 ? 4 : 3, (_, _) => coat.Horn, from + direction * claw + down * claw * 0.42f, coat.Horn * 0.7f, bone, Whole);
    }

    /// <summary>Three strong toes ahead and a small one behind. A raptor holds the inner toe up, with its sickle.</summary>
    private void ClawedFoot(Leg leg)
    {
        float fs = _r.FootSize, thick = MathF.Max(0.008f, fs * 0.30f), length = fs * 1.75f * _r.ToeLength * (leg.Front ? 0.75f : 1);
        uint bone = (uint)leg.Foot;
        var knuckles = a[leg.Foot];
        var skin = Limbs();
        if (detail < 1) // one wedge for the whole foot
        {
            var heel = knuckles with { Y = thick * 0.9f } - Vector3.UnitZ * fs * 0.35f;
            Tube([new(heel, Vector3.UnitX * fs * 0.62f, Vector3.UnitY * thick * 0.85f, bone, Whole)], 4, (_, _) => skin, heel + Vector3.UnitZ * (length + fs * 0.35f) - Vector3.UnitY * thick * 0.7f, skin, bone, Whole);
            return;
        }
        int toes = detail >= 1 ? leg.Front && !_r.Biped ? 4 : 3 : 0;
        bool sickle = _r.Sickle > 0.01f && !leg.Front;
        for (int i = 0; i < toes; i++)
        {
            float t = i / (toes - 1f) * 2 - 1; // from the inner toe outwards
            var (sin, cos) = MathF.SinCos(t * 0.50f + 0.05f);
            Vector3 direction = new(sin, 0, cos), side = new(cos, 0, -sin);
            var root = knuckles with { Y = thick * 1.05f } + Vector3.UnitX * t * fs * 0.30f - Vector3.UnitZ * fs * 0.10f;
            float reach = length * (1 - 0.22f * MathF.Abs(t));
            if (sickle && i == 0)
            {
                var raised = Vector3.Normalize(direction * 0.55f + Vector3.UnitY * 0.85f);
                var joint = root + Vector3.UnitY * thick * 0.4f + raised * reach * 0.42f;
                Claw(root, joint, raised, Vector3.Normalize(direction - raised * Vector3.Dot(direction, raised)), thick * 0.85f, 0, bone, skin);
                Claw(joint - direction * thick * 0.4f, joint + direction * thick * 0.9f, direction, -Vector3.UnitY, thick * 0.8f, _r.Sickle, bone, skin);
                continue;
            }
            var end = (root + direction * reach) with { Y = thick * 0.72f };
            var middle = Vector3.Lerp(root, end, 0.52f) with { Y = thick * 0.95f };
            var list = new List<Ring> { new(root, side * thick * 1.1f, Vector3.UnitY * thick, bone, Whole), new(middle, side * thick, Vector3.UnitY * thick * 0.92f, bone, Whole), new(end, side * thick * 0.78f, Vector3.UnitY * thick * 0.70f, bone, Whole) };
            if (detail < 3) list.RemoveAt(1);
            Tube(list, detail >= 3 ? 5 : 4, (_, _) => skin, end + direction * thick * 0.5f, skin * 0.8f, bone, Whole);
            if (_r.Claws < 0.008f || detail < 2) continue;
            var from = end + Vector3.UnitY * thick * 0.15f;
            float wide = MathF.Max(thick * 0.5f, _r.Claws * 0.20f);
            Tube([new(from, side * wide, Vector3.UnitY * wide * 0.8f, bone, Whole)], 4, (_, _) => coat.Horn, (end + direction * (_r.Claws + thick * 0.3f)) with { Y = 0.003f }, coat.Horn * 0.7f, bone, Whole);
        }
        if (_r.Biped && detail >= 3) // the hind toe
        {
            var heel = Vector3.Lerp(knuckles, a[leg.Shank], 0.18f) - Vector3.UnitX * thick * 0.6f;
            Claw(heel, heel + new Vector3(-0.3f, -0.55f, -0.6f) * fs * 0.6f, Vector3.Normalize(new Vector3(-0.3f, -0.55f, -0.6f)), Vector3.Normalize(new Vector3(0, -0.7f, 0.6f)), thick * 0.55f, _r.Claws * 0.5f, bone, skin);
        }
        if (leg.Front && _r.ThumbSpike > 0.01f && detail >= 1)
        {
            var at = Vector3.Lerp(a[leg.Shank], knuckles, 0.35f) - Vector3.UnitX * fs * 0.3f;
            var direction = Vector3.Normalize(new Vector3(-0.75f, 0.25f, 0.6f));
            var (n, b) = Geo.Frame(direction);
            Tube([new(at, n * _r.ThumbSpike * 0.17f, b * _r.ThumbSpike * 0.17f, (uint)leg.Shank, Whole)], 5, (_, _) => coat.Horn, at + direction * _r.ThumbSpike, coat.Horn * 0.8f, (uint)leg.Shank, Whole);
        }
    }

    // ---------------------------------------------------------------- feathers

    /// <summary>Quills along the forearm, a fan at the end of the tail and a crest on the head. Too small to fly with, just right to show off.</summary>
    private void Plumage()
    {
        if (detail < 1) return;
        float size = _r.Plumes;
        if (_r.Biped)
        {
            var (_, elbow, wrist, tip) = a.Arm;
            int quills = detail switch { 3 => 8, 2 => 5, _ => 3 };
            for (int i = 0; i < quills; i++)
            {
                float t = i / (quills - 1f);
                bool hand = t > 0.62f;
                var at = hand ? Vector3.Lerp(wrist, tip, (t - 0.62f) * 1.3f) : Vector3.Lerp(elbow, wrist, t / 0.62f);
                var out_ = Vector3.Normalize(new Vector3(0.30f + 0.10f * t, -0.75f + 0.35f * t, -0.60f - 0.35f * t));
                Feather(at, out_, hand ? tip - wrist : wrist - elbow, _r.ArmLength * size * (0.60f + 0.35f * MathF.Sin(MathF.PI * (0.25f + 0.6f * t))), _r.ArmLength * (detail >= 3 ? 0.10f : 0.15f), (uint)a[hand ? "HandL" : "ArmLowerL"], coat.Wings, coat.WingsTip);
            }
        }
        int pairs = detail switch { 3 => 7, 2 => 4, _ => 3 };
        for (int i = 0; i < pairs; i++)
        {
            float t = Mix(0.52f, 0.97f, i / (pairs - 1f));
            var axis = Vector3.Normalize(a.TailPoint(t + 0.02f) - a.TailPoint(t - 0.02f));
            var out_ = Vector3.Normalize(axis + Vector3.UnitX * Mix(1.0f, 0.35f, i / (pairs - 1f)));
            uint bone = (uint)a[$"Tail{Math.Clamp((int)(t * a.TailBones) + 1, 1, a.TailBones)}"];
            Feather(a.TailPoint(t), out_, Vector3.Normalize(Vector3.Cross(out_, Vector3.UnitY)), size * 0.38f * (0.75f + 0.25f * i / (pairs - 1f)), 0.034f, bone, coat.Wings, coat.WingsTip);
        }
        if (detail < 2 || _r.Casque > 0.1f || _r.CrestTube > 0.03f || _r.CrestPair > 0.03f || _r.HeadDome > 0.4f) return;
        float hs = _r.HeadSize;
        for (int i = 0; i < 3; i++)
        {
            var at = Surface(a.HeadPoint(0, 0, hs * (0.1f - 0.40f * i)), Vector3.Normalize(a.HeadUp + Vector3.UnitX * 0.22f));
            Feather(at - a.HeadUp * hs * 0.15f, Vector3.Normalize(a.HeadUp * (0.85f - 0.25f * i) - a.HeadForward + Vector3.UnitX * 0.12f), Vector3.Normalize(a.HeadForward + a.HeadUp), hs * 1.5f * size, hs * 0.17f, _head, coat.Wings, coat.WingsTip);
        }
    }

    /// <summary>A flat blade: narrow at its quill, widest past the middle, with a coloured tip.</summary>
    private void Feather(Vector3 root, Vector3 direction, Vector3 towards, float length, float wide, uint bone, Vector3 color, Vector3 end)
    {
        var side = Geo.SafeNormalize(towards - direction * Vector3.Dot(towards, direction), Vector3.UnitX);
        var thin = Vector3.Cross(direction, side) * 0.0035f;
        var rings = new List<Ring> { new(root, side * wide * 0.5f, thin, bone, Whole) };
        if (detail >= 3) rings.Add(new(root + direction * length * 0.62f, side * wide, thin, bone, Whole));
        Tube(rings, 4, (s, _) => s == 0 ? color * 0.8f : Vector3.Lerp(color, end, 0.35f), root + direction * length, end, bone, Whole);
    }
}
