using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>
/// 光剑动作资产 v2 独立试作：吸收参考片与 SaberFlow 的全部物理/审美约束，新增脊柱微弯、
/// 斜劈接反撩上挑连招与锁剑卸力突刺反击，不接入或修改主框架。
/// </summary>
public partial class SaberFlowV2 : Node2D
{
    private const float DIAMETER = 57.2f;
    private const float BREATH = 1.3f;
    private const int TRAIL = 4;
    private static readonly Color s_ink = new("dc1100");
    private static readonly List<string> s_buildErrors = [];
    private static readonly List<(string Name, int Start, int End, bool Hold)> s_spans = [];
    private static readonly Curve s_curve;

    private float m_frame;
    private float m_speed = 1;
    private bool m_paused;
    private bool m_capture;

    static SaberFlowV2()
    {
        s_curve = build();
    }

    private static Curve build()
    {
        var keys = new List<(int Frame, Pose Key)>();
        foreach (var clip in s_flow)
        {
            var first = clip.Keys[0].Key;
            var start = keys.Count == 0 ? 0 : keys[^1].Frame;
            var shift = keys.Count == 0 ? 0 : keys[^1].Key.Hip.X - first.Hip.X;
            var turns = keys.Count == 0 ? 0 : keys[^1].Key.Angle - first.Angle;
            if (MathF.Abs(turns - 360 * MathF.Round(turns / 360)) > .001f)
            {
                s_buildErrors.Add($"{clip.Name}: blade angle seam");
            }
            foreach (var (frame, key) in clip.Keys)
            {
                var placed = key.shift(shift) with
                {
                    Angle = key.Angle + 360 * MathF.Round(turns / 360)
                };
                if (keys.Count > 0 && frame == 0)
                {
                    if (!same(keys[^1].Key, placed))
                    {
                        s_buildErrors.Add($"{clip.Name}: pose seam");
                    }
                    continue;
                }
                keys.Add((start + frame, placed));
            }
            s_spans.Add((clip.Name, start, keys[^1].Frame, clip.Hold));
        }
        return new Curve(keys);
    }

    private static bool same(Pose a, Pose b) =>
        a.pack().Zip(b.pack()).All(v => MathF.Abs(v.First - v.Second) < .001f);

    private static Pose sample(float frame)
    {
        var end = s_curve.End;
        frame = Mathf.PosMod(frame, end);
        var pose = s_curve.at(frame);
        var period = end / MathF.Max(1, MathF.Round(end / 100f));
        return pose with
        {
            Hip = pose.Hip + Vector2.Up * (BREATH * MathF.Sin(Mathf.Tau * frame / period))
        };
    }

    private static (string Name, int Start, int End, bool Hold) spanAt(float frame) =>
        s_spans.FirstOrDefault(s => frame >= s.Start && frame < s.End, s_spans[^1]);

    public override async void _Ready()
    {
        GetWindow().Title = "RedStickman / Lightsaber / saber flow v2 test";
        GetWindow().ContentScaleSize = new(768, 448);
        var args = OS.GetCmdlineUserArgs();
        if (args.Length == 0)
        {
            return;
        }
        m_capture = true;
        if (args is ["check"])
        {
            GetTree().Quit(check() ? 0 : 1);
            return;
        }
        if (args is not ["capture", var output] || !System.IO.Directory.Exists(output))
        {
            GD.PushError("Expected: check | capture <existing folder>");
            GetTree().Quit(1);
            return;
        }
        for (var f = 0; f < s_curve.End; f++)
        {
            m_frame = f;
            QueueRedraw();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            if (GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(output, $"frame-{f:D4}.png")) != Error.Ok)
            {
                GetTree().Quit(1);
                return;
            }
        }
        GD.Print($"FLOW_V2_CAPTURE_OK frames={s_curve.End}");
        GetTree().Quit();
    }

    public override void _Process(double delta)
    {
        if (m_capture || m_paused)
        {
            return;
        }
        m_frame = Mathf.PosMod(m_frame + (float)delta * 60 * m_speed, s_curve.End);
        QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true } key)
        {
            return;
        }
        switch (key.PhysicalKeycode)
        {
            case Key.Space:
                m_paused = !m_paused;
                break;
            case Key.S:
                m_speed = m_speed < 1 ? 1 : .25f;
                break;
            case Key.Left or Key.Right:
                m_paused = true;
                m_frame = Mathf.PosMod(MathF.Round(m_frame) + (key.PhysicalKeycode == Key.Right ? 1 : -1), s_curve.End);
                break;
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        var origin = new Vector2(364, 404);
        DrawRect(new(0, 0, 768, 448), new Color("181519"));
        DrawRect(new(0, 404, 768, 44), new Color("242024"));
        DrawLine(new(0, 404), new(768, 404), new Color("4a3b3e"), 1, true);
        DrawSetTransform(origin);

        var rig = solve(sample(m_frame));
        var history = Enumerable.Range(0, TRAIL + 1).Select(i => solve(sample(m_frame - TRAIL + i)))
            .Select(r => (r.Grip, r.Axis)).ToArray();
        this.drawReferenceSaberTrail(history, DIAMETER);
        this.drawReferenceSaber(rig.Grip, rig.Axis, DIAMETER, 0, 0);

        leg(rig.Hip, rig.RearKnee, rig.RearSole);
        leg(rig.Hip, rig.FrontKnee, rig.FrontSole);
        spineCurve(rig.Hip, rig.SpineMid, rig.Shoulder, rig.Head, .25f * DIAMETER);
        limb(rig.Shoulder, rig.LeftElbow, rig.LeftHand, .20f * DIAMETER);
        limb(rig.Shoulder, rig.RightElbow, rig.Grip, .20f * DIAMETER);
        DrawCircle(rig.Head, DIAMETER / 2, s_ink, true, -1, true);
        DrawSetTransform(Vector2.Zero);
        hud();
    }

    private void spineCurve(Vector2 hip, Vector2 mid, Vector2 shoulder, Vector2 head, float width)
    {
        var pts = new Vector2[12];
        for (var i = 0; i < 10; i++)
        {
            var u = i / 9f;
            pts[i] = (1 - u) * (1 - u) * hip + 2 * (1 - u) * u * mid + u * u * shoulder;
        }
        pts[10] = shoulder.Lerp(head, .5f);
        pts[11] = head;
        DrawPolyline(pts, s_ink, width, true);
        DrawCircle(hip, width / 2, s_ink, true, -1, true);
        DrawCircle(shoulder, width / 2, s_ink, true, -1, true);
    }

    private void hud()
    {
        var font = ThemeDB.FallbackFont;
        var span = spanAt(m_frame);
        var text = new Color("bdb3b5");
        DrawString(font, new(14, 24), $"v2 · {span.Name}  F{(int)m_frame - span.Start:D2}   total F{(int)m_frame:D3}/{s_curve.End}",
            fontSize: 14, modulate: text);
        if (!m_capture)
        {
            DrawString(font, new(14, 44), "Space pause  S 1/4 speed  Left/Right step", fontSize: 12, modulate: new Color(text, .6f));
        }
        const float BAR_LEFT = 14;
        const float BAR_WIDTH = 740;
        var scale = BAR_WIDTH / s_curve.End;
        foreach (var (name, start, end, isHold) in s_spans)
        {
            var color = isHold ? new Color("3a3236") : new Color("6a2a24");
            DrawRect(new(BAR_LEFT + start * scale + 1, 424, (end - start) * scale - 2, 8), color);
            if (!isHold)
            {
                DrawString(font, new(BAR_LEFT + start * scale + 2, 444), name, fontSize: 10, modulate: new Color(text, .7f));
            }
        }
        DrawRect(new(BAR_LEFT + m_frame * scale - 1, 420, 2, 16), new Color("ff1b05"));
    }

    private void leg(Vector2 hip, Vector2 knee, Vector2 sole)
    {
        var heel = sole + Vector2.Up * 6.4f;
        var toe = heel + new Vector2(7, sole.Y * .16f);
        limb(hip, knee, heel + Vector2.Up * 2.4f, .21f * DIAMETER);
        DrawLine(heel, toe, s_ink, .22f * DIAMETER, true);
        DrawCircle(heel, 6.4f, s_ink, true, -1, true);
        DrawCircle(toe, 6.4f, s_ink, true, -1, true);
    }

    private void limb(Vector2 from, Vector2 bend, Vector2 to, float width)
    {
        var entry = bend.Lerp(from, .40f);
        var exit = bend.Lerp(to, .40f);
        var line = new Vector2[15];
        line[0] = from;
        line[^1] = to;
        for (var i = 0; i <= 12; i++)
        {
            var u = i / 12f;
            line[i + 1] = entry.Lerp(bend, u).Lerp(bend.Lerp(exit, u), u);
        }
        DrawPolyline(line, s_ink, width, true);
        DrawCircle(from, width / 2, s_ink, true, -1, true);
        DrawCircle(to, width / 2, s_ink, true, -1, true);
    }
}
