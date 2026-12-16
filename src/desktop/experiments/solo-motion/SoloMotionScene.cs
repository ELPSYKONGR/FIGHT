using FlashManFight.Core.Solo;
using Godot;
using Point = System.Numerics.Vector3;

namespace FlashManFight.Desktop.Samples;

public partial class SoloMotionScene : Node2D
{
    private const float FLOOR = 568;
    private const float SCALE = 1.48f;
    private static readonly Color s_ink = new("202b37");
    private static readonly Color s_muted = new("586b7d");
    private static readonly Color s_blue = new("1458cc");
    private static readonly Color s_red = new("dc1100");
    private static readonly string[] s_names = ["移动", "下沉", "起跳", "落地", "转身", "恢复"];
    private static readonly (int Start, string Label)[] s_reversalPhases =
    [
        (0, "收步"), (7, "站高"), (16, "头肩换向"), (23, "蹬离"), (31, "下一步落地")
    ];
    private readonly SoloSequence[] m_routes = [SoloSequence.forward(), SoloSequence.pivotFirst()];
    private readonly SystemFont m_font = new() { FontNames = ["Microsoft YaHei UI", "Microsoft YaHei"] };
    private int m_route;
    private float m_frame;
    private bool m_isPaused;
    private bool m_isSlow;
    private bool m_hasRig;
    private bool m_isCapture;
    private bool m_isReversal;
    private bool m_isConstrained = true;
    private SoloSequence Path => m_routes[m_route];
    private int Duration => m_isReversal ? ReversalMotion.LAST_FRAME + 1 : m_isBranchView ? branchDuration() : Path.Duration;

    public override async void _Ready()
    {
        var window = GetWindow();
        window.Title = "FlashManFight · 单人基础运动";
        window.ContentScaleSize = new(1280, 720);
        var args = OS.GetCmdlineUserArgs();
        if (args.Length == 0)
        {
            return;
        }
        if (args[0] is "reversal" or "reversal-capture")
        {
            m_isReversal = true;
            window.Title = "FlashManFight · 反向启动原片复现";
            if (args is ["reversal"])
            {
                return;
            }
        }
        m_isCapture = true;
        if (args is not ["capture" or "reversal-capture" or "branch-capture", var folder] || !System.IO.Directory.Exists(folder))
        {
            GetTree().Quit(1);
            return;
        }
        var index = 0;
        if (args[0] == "branch-capture")
        {
            m_isBranchView = true;
            m_isSlow = true;
            for (m_frame = 0; m_frame < Duration; m_frame += .5f)
            {
                QueueRedraw();
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (!saveFrame(folder, index++))
                {
                    GetTree().Quit(1);
                    return;
                }
            }
            GD.Print($"BRANCH_CAPTURE_OK {index}");
            GetTree().Quit();
            return;
        }
        if (m_isReversal)
        {
            for (var speed = 1; speed <= 2; speed++)
            {
                m_isSlow = speed == 2;
                for (var i = 0; i < Duration * speed; i++)
                {
                    m_frame = MathF.Min(ReversalMotion.LAST_FRAME, (float)i / speed);
                    QueueRedraw();
                    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    if (!saveFrame(folder, index++))
                    {
                        GetTree().Quit(1);
                        return;
                    }
                }
            }
            GD.Print($"REVERSAL_CAPTURE_OK {index}");
            GetTree().Quit();
            return;
        }
        for (m_route = 0; m_route < m_routes.Length; m_route++)
        {
            for (m_frame = 0; m_frame < Path.Duration; m_frame++)
            {
                m_hasRig = m_frame >= Path.Duration / 2;
                QueueRedraw();
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (!saveFrame(folder, index++))
                {
                    GetTree().Quit(1);
                    return;
                }
            }
        }
        m_route = 0;
        m_frame = 0;
        GD.Print($"SOLO_CAPTURE_OK {index}");
        GetTree().Quit();
    }

    private bool saveFrame(string folder, int index)
    {
        using var image = GetViewport().GetTexture().GetImage();
        return image.SavePng(System.IO.Path.Combine(folder, $"f{index:D4}.png")) == Error.Ok;
    }

    public override void _Process(double delta)
    {
        if (!m_isPaused && !m_isCapture)
        {
            m_frame += (float)delta * (m_isSlow ? 30 : 60);
            if (m_isReversal && m_frame >= ReversalMotion.LAST_FRAME)
            {
                m_frame = ReversalMotion.LAST_FRAME;
                m_isPaused = true;
            }
            else
            {
                m_frame %= Duration;
            }
            QueueRedraw();
        }
    }

    public override void _UnhandledInput(InputEvent evt)
    {
        if (m_isCapture)
        {
            return;
        }
        if (evt is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
            && click.Position.Y is > 590 and < 661)
        {
            m_isPaused = true;
            var u = Mathf.Clamp((click.Position.X - 48) / 1184, 0, .9999f);
            m_frame = m_isBranchView ? u * Duration : m_isReversal ? u * ReversalMotion.LAST_FRAME : u * (Path.Duration / 2)
                + (m_frame >= Path.Duration / 2 ? Path.Duration / 2 : 0);
        }
        if (evt is InputEventKey { Pressed: true, Echo: false } key)
        {
            switch (key.Keycode)
            {
                case Key.Key1 or Key.Key2 when !m_isReversal:
                    m_isBranchView = false;
                    m_route = key.Keycode == Key.Key1 ? 0 : 1;
                    m_frame = 0;
                    break;
                case Key.Key3 when !m_isReversal:
                    m_isBranchView = true;
                    m_frame = 0;
                    m_isPaused = false;
                    break;
                case Key.Space:
                    if (m_isReversal && m_frame >= ReversalMotion.LAST_FRAME)
                    {
                        m_frame = 0;
                    }
                    m_isPaused = !m_isPaused;
                    break;
                case Key.S:
                    m_isSlow = !m_isSlow;
                    break;
                case Key.B:
                    m_hasRig = !m_hasRig;
                    break;
                case Key.C:
                    m_isConstrained = !m_isConstrained;
                    break;
                case Key.Left or Key.Right:
                    m_isPaused = true;
                    m_frame = Mathf.PosMod(MathF.Floor(m_frame) + (key.Keycode == Key.Left ? -1 : 1), Duration);
                    break;
            }
        }
        QueueRedraw();
    }

    private Vector2 project(Point p) => new(640 + (p.X - (m_isReversal ? 0 : m_route == 0 ? 138 : 60)) * SCALE, FLOOR - p.Y * SCALE);

    private SoloPose sample(float frame) => m_isReversal
        ? ReversalMotion.sample(MathF.Min(frame, ReversalMotion.LAST_FRAME)) : Path.sample(frame, m_isConstrained);

    public override void _Draw()
    {
        if (m_isBranchView)
        {
            drawBranches();
            return;
        }
        var pose = sample(m_frame);
        DrawRect(new(0, 0, 1280, 720), new Color("f5f6f8"));
        DrawRect(new(0, FLOOR, 1280, 720 - FLOOR), Colors.White);
        DrawLine(new(0, FLOOR), new(1280, FLOOR), new Color("abb7c3"), 2);
        for (var x = 40; x < 1280; x += 40)
        {
            DrawLine(new(x, FLOOR), new(x, FLOOR + (x % 200 == 0 ? 10 : 5)), new Color("a3b0bf"));
        }
        drawBody(pose);
        if (m_hasRig)
        {
            var trail = new List<Vector2>();
            for (var t = MathF.Max(0, m_frame - 42); t < m_frame; t++)
            {
                trail.Add(project(sample(t).Center));
            }
            trail.Add(project(pose.Center));
            if (trail.Count > 1)
            {
                DrawPolyline([.. trail], s_blue, 2.5f, true);
            }
            foreach (var point in pose.points())
            {
                DrawCircle(project(point), 3.5f, Colors.White, true, -1, true);
            }
            DrawCircle(project(pose.Center), 7, s_blue, true, -1, true);
            DrawCircle(project(pose.Center), 8, Colors.White, false, 2, true);
        }
        if (m_isReversal)
        {
            drawReversalUI(pose);
        }
        else
        {
            drawUI(pose);
        }
    }

    private void drawReversalUI(SoloPose pose)
    {
        void Label(int x, int y, string value, int size, Color ink) =>
            DrawString(m_font, new(x, y), value, fontSize: size, modulate: ink);
        Label(48, 51, "FLASHMAN   /   反向启动原片复现", 20, s_muted);
        Label(46, 114, s_reversalPhases.Last(p => m_frame >= p.Start).Label, 42, s_ink);
        var sourceFrame = Math.Min(ReversalMotion.LAST_SOURCE_FRAME,
            ReversalMotion.FIRST_SOURCE_FRAME + m_frame * (24f / 60));
        Label(1030, 52, $"原片 F {sourceFrame:000.0}", 22, s_ink);
        for (var i = 0; i < s_reversalPhases.Length; i++)
        {
            var (start, phase) = s_reversalPhases[i];
            var end = i == s_reversalPhases.Length - 1 ? Duration : s_reversalPhases[i + 1].Start;
            var x = 48 + 1184f * start / Duration;
            var ink = m_frame >= start && m_frame < end ? s_blue : s_muted;
            DrawRect(new(x, 602, 1184f * (end - start) / Duration - 4, 5), ink);
            Label(Math.Min((int)x, 1140), 640, phase, 19, ink);
        }
        DrawCircle(new(48 + 1184 * m_frame / Duration, 604), 7, s_blue, true, -1, true);
        if (m_hasRig)
        {
            foreach (var foot in new[] { pose.Right, pose.Left })
            {
                if (foot.Sole.Y == 0)
                {
                    var at = project(foot.Sole);
                    DrawLine(at + new Vector2(-12, 6), at + new Vector2(12, 6), s_blue, 3, true);
                }
            }
        }
        Label(48, 691, m_isCapture ? "《武器大师》  /  F530–543 的白色角色  /  60 FPS 解算"
            : "空格   播放 / 暂停       ← →   逐帧       S   半速       B   骨架与支撑脚", 17, s_muted);
    }

    private void stroke(Vector2 a, Vector2 b, float width)
    {
        width *= m_isReversal ? .74f : 1;
        DrawLine(a, b, s_red, width * SCALE, true);
        DrawCircle(a, width * SCALE * .5f, s_red, true, -1, true);
        DrawCircle(b, width * SCALE * .5f, s_red, true, -1, true);
    }

    private void drawSide(BodySide side)
    {
        Limb(project(side.Shoulder), project(side.Elbow), project(side.Wrist), 11.5f);
        Limb(project(side.Hip), project(side.Knee), project(side.Ankle), 12.1f);
        var foot = Vector2.Up * (m_isReversal ? 4.736f : 6.4f) * SCALE;
        stroke(project(side.Sole) + foot, project(side.Toe) + foot, 12.8f);

        void Limb(Vector2 a, Vector2 b, Vector2 c, float width)
        {
            var begin = b.Lerp(a, .13f);
            var end = b.Lerp(c, .13f);
            stroke(a, begin, width);
            stroke(begin, (begin + 2 * b + end) * .25f, width);
            stroke((begin + 2 * b + end) * .25f, end, width);
            stroke(end, c, width);
        }
    }

    private void drawUI(SoloPose pose)
    {
        var span = Path.Spans.First(s => m_frame < s.End);
        var half = Path.Duration / 2;
        var frame = m_frame % half;
        var support = (pose.Right.Sole.Y == 0, pose.Left.Sole.Y == 0) switch
        {
            (true, true) => "双脚支撑",
            (false, false) => "腾空",
            (true, false) => "右脚支撑",
            _ => "左脚支撑"
        };
        void Label(int x, int y, string text, int size, Color ink) =>
            DrawString(m_font, new(x, y), text, fontSize: size, modulate: ink);
        Label(48, 51, "FLASHMAN   /   单人基础运动", 20, s_muted);
        Label(46, 117, s_names[(int)span.Kind], 45, s_ink);
        Label(49, 157, support, 20, s_blue);
        Label(1020, 52, m_route == 0 ? "A    跃起后转身" : "B    转身后跃起", 23, s_ink);
        Label(1021, 90, $"F {(int)m_frame:000}  /  {Path.Duration}     {(m_isSlow ? "0.5" : "1.0")} ×", 18, s_muted);
        Label(1021, 127, m_isConstrained ? (m_hasRig ? "关节点  /  重心轨迹" : "剪影") : "未校正腾空轨迹", 18, s_blue);
        foreach (var item in Path.Spans.Take(Path.Spans.Count / 2))
        {
            var x = 48 + 1184f * item.Start / half;
            var width = 1184f * (item.End - item.Start) / half;
            var isActive = item.Start <= frame && frame < item.End;
            DrawRect(new(x, 602, width - 4, 5), isActive ? s_blue : new Color("ced6df"));
            Label((int)x, 640, s_names[(int)item.Kind], 19, isActive ? s_blue : s_muted);
        }
        DrawCircle(new(48 + 1184f * frame / half, 604), 7, s_blue, true, -1, true);
        Label(48, 691, m_isCapture ? "三维骨架   /   正交投影                                  60 FPS"
            : "1 / 2   换路线     3   动作分支     空格   播放 / 暂停     ← →   逐帧     S   半速     B   骨架     C   重心校正", 17, s_muted);
        Label(1118, 691, m_isPaused ? "已暂停" : m_frame < half ? "去程" : "返程", 17, s_muted);
    }
}
