using FlashManFight.Core.Samples;
using Godot;
using WorldPoint = System.Numerics.Vector2;

namespace FlashManFight.Desktop.Samples;

/// <summary>Read-only stage for one shot. Every trail, scarf and spark can be sampled from cold at any time.</summary>
public partial class NeonDuelStage : Node2D
{
    private static readonly Color s_cyan = new("45eeff");
    private static readonly Color s_red = new("ff4b62");
    private static readonly Color s_gold = new("ffca80");
    private static readonly Color s_ivory = new("fff3dc");
    private ShaderMaterial m_light = null!;
    private DuelSound m_sound = null!;
    private DuelPose m_cyan;
    private DuelPose m_red;
    private float m_time;
    public bool IsSpectrumVisible { get; set; } = true;

    internal void bind(DuelSound sound)
    {
        m_sound = sound;
        m_light = (ShaderMaterial)GetNode<ColorRect>("Light").Material;
    }

    public void showTime(float seconds)
    {
        m_time = seconds;
        m_cyan = NeonDuelTake.Cyan.sample(seconds);
        m_red = NeonDuelTake.Red.sample(seconds);
        var slamAge = seconds - NeonDuelTake.SLAM;
        var blockAge = seconds - NeonDuelTake.BLOCK;
        var slam = decay(slamAge, 13);
        var block = decay(blockAge, 24);
        Position = new(slam * 6 * MathF.Sin(78 * slamAge) - block * 2, slam * 7 * MathF.Cos(87 * slamAge));
        m_light.SetShaderParameter("cyan_grip", point(m_cyan.Grip));
        m_light.SetShaderParameter("cyan_tip", point(m_cyan.getTip(NeonDuelTake.Cyan.BladeLength)));
        m_light.SetShaderParameter("red_grip", point(m_red.Grip));
        m_light.SetShaderParameter("red_tip", point(m_red.getTip(NeonDuelTake.Red.BladeLength)));
        m_light.SetShaderParameter("impact", point(blockAge >= 0 ? NeonDuelTake.BladeContact : NeonDuelTake.GroundContact));
        m_light.SetShaderParameter("impact_light", blockAge >= 0 ? block * 0.72f : slam);
        m_light.SetShaderParameter("palette_phase", Mathf.SmoothStep(0.77f, 1.32f, seconds));
        m_light.SetShaderParameter("rise_light", Mathf.SmoothStep(0.25f, 0.64f, seconds) * (1 - Mathf.SmoothStep(0.75f, 1.2f, seconds)));
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (m_sound is null)
        {
            return;
        }
        if (IsSpectrumVisible)
        {
            for (var i = 0; i < DuelSound.BANDS; ++i)
            {
                var height = m_sound.bandHeight(m_time, i);
                DrawRect(new(i * 28, 722 - height, 23, height), new Color("a06cac70"));
            }
        }
        DrawLine(new(-16, NeonDuelTake.FLOOR), new(1296, NeonDuelTake.FLOOR), new Color("e7d4df8a"), 1.5f, true);
        drawShadow(m_cyan, s_cyan);
        drawShadow(m_red, s_red);
        drawGroundWave(m_time - NeonDuelTake.SLAM);
        drawTrail(NeonDuelTake.Cyan, s_cyan);
        drawTrail(NeonDuelTake.Red, s_red);
        drawActor(m_red, NeonDuelTake.Red, s_red, -1, 1.20f);
        drawActor(m_cyan, NeonDuelTake.Cyan, s_cyan, 1, 0.94f);
        drawBurst(m_time - NeonDuelTake.SLAM, point(NeonDuelTake.GroundContact), true);
        drawBurst(m_time - NeonDuelTake.BLOCK, point(NeonDuelTake.BladeContact), false);
    }

    private static Vector2 point(WorldPoint p) => new(p.X, p.Y);
    private static float decay(float age, float rate) => age < 0 ? 0 : MathF.Exp(-rate * age);

    private void drawShadow(DuelPose pose, Color accent)
    {
        var height = NeonDuelTake.FLOOR - Math.Max(pose.LeadFoot.Y, pose.RearFoot.Y);
        var center = new Vector2((pose.LeadFoot.X + pose.RearFoot.X) * 0.5f, NeonDuelTake.FLOOR + 2.5f);
        var weight = MathF.Exp(-height / 96);
        DrawEllipse(center, 31 + weight * 14, 2 + weight * 1.5f, new Color(0.02f, 0.014f, 0.035f, weight * 0.78f + 0.06f));
        DrawLine(center + new Vector2(-28, 1), center + new Vector2(28, 1), new Color(accent, weight * 0.18f), 1, true);
    }

    // Join actual historical base/tip samples. Slow guards leave no wedge; rapid sweeps reveal the blade fan.
    private void drawTrail(DuelActorTrack track, Color accent)
    {
        const int STEPS = 18;
        const float HISTORY = 0.085f;
        var last = track.sample(m_time - HISTORY);
        float alpha = 0;
        for (var i = 1; i <= STEPS; ++i)
        {
            var u = (float)i / STEPS;
            var next = track.sample(m_time - HISTORY * (1 - u));
            var tipA = point(last.getTip(track.BladeLength));
            var tipB = point(next.getTip(track.BladeLength));
            var strength = Math.Clamp((tipA.DistanceTo(tipB) - 1) / 10, 0, 1);
            var nextAlpha = strength * (0.04f + 0.94f * u);
            if (strength > 0 || alpha > 0)
            {
                var a = point(last.Grip).Lerp(tipA, 0.14f);
                var b = point(next.Grip).Lerp(tipB, 0.14f);
                Triangle(a, tipA, tipB, alpha * 0.32f, alpha, nextAlpha);
                Triangle(a, tipB, b, alpha * 0.32f, nextAlpha, nextAlpha * 0.32f);
                DrawLine(tipA, tipB, new Color(accent, strength * u * 0.69f), 1.7f, true);
            }
            last = next;
            alpha = nextAlpha;
        }

        void Triangle(Vector2 a, Vector2 b, Vector2 c, float aOpacity, float bOpacity, float cOpacity)
        {
            if (MathF.Abs((b - a).Cross(c - a)) > 0.05f)
            {
                DrawPolygon([a, b, c], [new(accent, aOpacity), new(accent, bOpacity), new(accent, cOpacity)]);
            }
        }
    }

    private void drawActor(DuelPose pose, DuelActorTrack track, Color accent, int facing, float size)
    {
        var head = point(pose.Head);
        var hip = point(pose.Hip);
        var grip = point(pose.Grip);
        var shoulder = head.Lerp(hip, 0.26f);
        var front = point(pose.LeadFoot);
        var rear = point(pose.RearFoot);
        var pushed = Math.Clamp((track.sample(m_time - 0.045f).Head.X - head.X) * facing * -0.5f, -10, 16);
        var ink = new Color("fbf1e6");
        var far = new Color("a69ba6");
        var hem = shoulder - new Vector2(facing * 3, 3);
        var tail = hem;
        for (var i = 1; i <= 7; ++i)
        {
            var u = i / 7f;
            var next = hem + new Vector2(-facing * (62 * size + pushed) * u,
                (10 + 4 * size) * u + 5.2f * MathF.Sin(u * 7 - m_time * 17 + facing) * u);
            stroke(tail, next, (5.8f - 3.9f * u) * size, new Color(accent, 0.94f - 0.14f * u));
            tail = next;
        }
        Leg(rear, 0.42f, far);
        var backElbow = shoulder.Lerp(hip, 0.60f) - new Vector2(facing * 13 * size, 0);
        stroke(shoulder, backElbow, 5.4f * size, far);
        stroke(backElbow, hip - new Vector2(facing * 19 * size, 11 * size), 4.6f * size, far);
        Leg(front, 1.0f, ink);
        stroke(hip, shoulder, 7.2f * size, ink);
        var elbow = shoulder.Lerp(grip, 0.50f) + new Vector2(-facing * 3, 13) * size;
        stroke(shoulder, elbow, 5.8f * size, ink);
        stroke(elbow, grip, 5.1f * size, ink);
        DrawCircle(head, 14.1f * size, ink, true, -1, true);
        DrawCircle(head, 9.6f * size, new Color("231d2b"), true, -1, true);
        var tip = point(pose.getTip(track.BladeLength));
        var axis = (tip - grip).Normalized();
        var guard = grip + axis * 5;
        stroke(grip - axis * 12, guard, 5.5f, new Color("b8a9a9"));
        stroke(guard - axis.Orthogonal() * 4.5f, guard + axis.Orthogonal() * 4.5f, 2.9f, ink);
        stroke(guard + axis * 2, tip, 7.2f, accent);
        stroke(guard + axis * 3, tip, 3.3f, new Color("fffaf1"));
        DrawCircle(grip - axis * 2, 3.8f * size, ink, true, -1, true);

        void Leg(Vector2 foot, float bend, Color color)
        {
            var gap = foot - hip;
            var fold = Math.Clamp(48 * size - gap.Length() * 0.41f, 4, 23);
            var knee = hip.Lerp(foot, 0.48f) + new Vector2(gap.Y, -gap.X).Normalized() * facing * fold * bend;
            var ankle = foot - new Vector2(facing * 4 * size, 2 * size);
            stroke(hip, knee, 6.5f * size, color);
            stroke(knee, ankle, 5.2f * size, color);
            stroke(ankle, foot + new Vector2(facing * 3, -1.7f) * size, 3.5f * size, color);
        }
    }

    private void stroke(Vector2 start, Vector2 end, float width, Color tint)
    {
        DrawLine(start, end, tint, width, true);
        DrawCircle(end, width / 2, tint, true, -1, true);
    }

    private void drawGroundWave(float age)
    {
        if (age < 0 || age >= 0.51f)
        {
            return;
        }
        var center = point(NeonDuelTake.GroundContact);
        var u = age / 0.51f;
        var radius = 19 + 565 * (1 - (1 - u) * (1 - u));
        DrawEllipse(center, radius, radius * 0.082f, new Color(s_gold, (1 - u) * 0.15f), false, 6, true);
        DrawEllipse(center, radius, radius * 0.082f, new Color(s_gold, (1 - u) * 0.81f), false, 1.7f, true);
        for (var branch = 0; branch < 6; ++branch)
        {
            var previous = center;
            for (var i = 1; i <= 5; ++i)
            {
                var x = (branch % 2 == 0 ? -1 : 1) * (15 + branch * 4) * i;
                var y = (3 + branch % 3 * 2) * i + 4 * MathF.Sin(branch * 11 + i * 2);
                var next = center + new Vector2(x, y) * Math.Min(1, 0.3f + age * 12);
                DrawLine(previous, next, new Color(s_gold, (1 - u) * (0.81f - 0.08f * i)), 1.6f, true);
                previous = next;
            }
        }
    }

    private void drawBurst(float age, Vector2 center, bool isGround)
    {
        var life = isGround ? 0.38f : 0.22f;
        if (age < 0 || age >= life)
        {
            return;
        }
        var u = age / life;
        var radius = 8 + (isGround ? 340 : 156) * (1 - (1 - u) * (1 - u));
        var ring = isGround ? s_gold.Lerp(s_ivory, 0.65f) : s_red.Lerp(s_ivory, 0.75f);
        DrawArc(center, radius, 0, MathF.Tau, 96, new Color(ring, (1 - u) * 0.19f), 6.5f, true);
        DrawArc(center, radius, 0, MathF.Tau, 96, new Color(ring, (1 - u) * 0.85f), 1.9f, true);
        var count = isGround ? 28 : 17;
        for (var i = 0; i < count; ++i)
        {
            var angle = isGround ? -0.10f - i * 2.94f / (count - 1) : i * 2.39996f + 0.36f;
            var direction = Vector2.FromAngle(angle);
            var speed = 150 + (i * 137 % 661);
            var end = center + direction * (5 + speed * age * (1 - 0.25f * u)) + Vector2.Down * (190 * age * age);
            var tint = i % 7 == 0 ? s_cyan : i % 4 == 0 ? s_red : s_gold;
            DrawLine(end - direction * (4 + 15 * (1 - u)), end, new Color(tint, (1 - u) * 0.94f), 1.6f + i % 3 * 0.45f, true);
        }
        var flash = MathF.Exp(-age * (isGround ? 19 : 25));
        if (flash < 0.035f)
        {
            return; // The remaining star is subpixel; only the ring and particles are still visible.
        }
        for (var i = 0; i < 4; ++i)
        {
            var axis = Vector2.FromAngle(i * MathF.PI / 4 + (isGround ? 0 : -0.16f));
            var reach = flash * (i == 0 ? 216 : i == 2 ? 124 : 93) * (isGround ? 1 : 0.65f);
            var waist = axis.Orthogonal() * (4.6f * flash + 0.3f);
            DrawColoredPolygon([center - axis * reach, center + waist, center + axis * reach, center - waist], new Color(s_ivory, Math.Min(1, flash * 1.3f)));
        }
        DrawCircle(center, 2 + (isGround ? 28 : 19) * flash, new Color(s_ivory, Math.Min(1, flash * 1.25f)), true, -1, true);
    }
}
