using FlashManFight.Core.Solo;
using Godot;
using Point = System.Numerics.Vector3;
using IO = System.IO;

namespace FlashManFight.Desktop.Samples;

public partial class SparkyStudyScene : Node2D
{
    private static readonly Color s_body = new("dc1100");
    private static readonly Color s_text = new("ecf1f4");
    private static readonly Color s_dim = new("a5b2c3");
    private static readonly Color s_cyan = new("52d9ff");
    private static readonly Color s_gold = new("ffc67a");
    private readonly SystemFont m_font = new() { FontNames = ["Microsoft YaHei UI", "Microsoft YaHei"] };
    private readonly ImageTexture[] m_source = new ImageTexture[SparkyStudy.COUNT];
    private float m_frame;
    private bool m_isCapture;
    private bool m_isStandard;
    private bool m_isPaused;
    private bool m_isSlow;
    private bool m_hasGuide;
    private bool m_hasOverlay;

    public override async void _Ready()
    {
        GetWindow().Title = "FlashManFight · 单人动作对照";
        GetWindow().ContentScaleSize = new(1600, 800);
        var args = OS.GetCmdlineUserArgs();
        if (args is not [var folder, "preview" or "capture"] || !IO.Directory.Exists(folder))
        {
            GD.PushError("请从 scripts/fight.cmd sparky 启动场景。");
            GetTree().Quit(1);
            return;
        }
        for (var i = 0; i < m_source.Length; i++)
        {
            using var image = Image.LoadFromFile(IO.Path.Combine(folder, $"ref{i:D2}.png"));
            if (image == null || image.GetSize() != new Vector2I(768, 432))
            {
                GD.PushError($"参考帧读取失败 {i}");
                GetTree().Quit(1);
                return;
            }
            m_source[i] = ImageTexture.CreateFromImage(image);
        }
        m_isCapture = args[1] == "capture";
        if (!m_isCapture)
        {
            return;
        }
        var index = 0;
        var rows = new List<string> { "profile,sourceFrame,pan,footAHeight,footBHeight,hipCorrection,headCorrection,bluePixels,redPixels,intersection,iou" };
        foreach (var standard in new[] { false, true })
        {
            m_isStandard = standard;
            foreach (var speed in new[] { 1, 4 })
            {
                m_isSlow = speed == 4;
                for (var i = 0; i < SparkyStudy.COUNT * speed; i++)
                {
                    m_frame = (float)i / speed;
                    QueueRedraw();
                    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                    using var result = GetViewport().GetTexture().GetImage();
                    if (speed == 1)
                    {
                        var row = compare(result, i, standard);
                        if (row == null)
                        {
                            GD.PushError($"F{SparkyStudy.START + i} 缺少角色轮廓");
                            GetTree().Quit(1);
                            return;
                        }
                        rows.Add(row);
                    }
                    if (result.SavePng(IO.Path.Combine(folder, $"pair{index++:D3}.png")) != Error.Ok)
                    {
                        GetTree().Quit(1);
                        return;
                    }
                }
            }
        }
        IO.File.WriteAllLines(IO.Path.Combine(folder, "comparison.csv"), rows);
        GD.Print($"SPARKY_CAPTURE_OK {index}");
        GetTree().Quit();
    }

    // 只比较原速整数帧的两块画面，避免将慢放的重复帧和插值姿态算入轮廓分数。
    private static string? compare(Image result, int i, bool isStandard)
    {
        var blue = 0;
        var red = 0;
        var overlap = 0;
        for (var y = 146; y < 578; y++)
        {
            for (var x = 0; x < 768; x++)
            {
                var a = result.GetPixel(24 + x, y);
                var b = result.GetPixel(808 + x, y);
                var isBlue = a.B > .56f && a.B - a.R > .38f && a.G - a.R > .2f;
                var isRed = b.R > .55f && b.G < .25f && b.B < .25f;
                blue += isBlue ? 1 : 0;
                red += isRed ? 1 : 0;
                overlap += isBlue && isRed ? 1 : 0;
            }
        }
        if (blue == 0 || red == 0)
        {
            return null;
        }
        var frame = SparkyStudy.sample(i, isStandard);
        var pose = frame.Pose;
        var profile = isStandard ? "standard" : "reference";
        var score = (float)overlap / (blue + red - overlap);
        return FormattableString.Invariant($"{profile},{SparkyStudy.START + i},{frame.Pan:F2},{pose.Right.Sole.Y:F2},{pose.Left.Sole.Y:F2},{frame.HipError:F2},{frame.HeadError:F2},{blue},{red},{overlap},{score:F5}");
    }

    public override void _Process(double delta)
    {
        if (!m_isPaused && !m_isCapture)
        {
            m_frame = (m_frame + (float)delta * SparkyStudy.FPS * (m_isSlow ? .25f : 1)) % SparkyStudy.COUNT;
            QueueRedraw();
        }
    }

    public override void _UnhandledInput(InputEvent evt)
    {
        if (m_isCapture)
        {
            return;
        }
        if (evt is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click && click.Position.Y is >= 622 and <= 724)
        {
            m_isPaused = true;
            m_frame = Mathf.Clamp(MathF.Floor((click.Position.X - 40) / 1520 * SparkyStudy.COUNT), 0, SparkyStudy.COUNT - 1);
        }
        if (evt is InputEventKey { Pressed: true } key)
        {
            if (key.Echo && key.Keycode is not (Key.Left or Key.Right))
            {
                return;
            }
            switch (key.Keycode)
            {
                case Key.Space:
                    m_isPaused = !m_isPaused;
                    break;
                case Key.Left or Key.Right:
                    m_isPaused = true;
                    m_frame = Mathf.PosMod(MathF.Floor(m_frame) + (key.Keycode == Key.Left ? -1 : 1), SparkyStudy.COUNT);
                    break;
                case Key.S:
                    m_isSlow = !m_isSlow;
                    break;
                case Key.R:
                    m_isStandard = !m_isStandard;
                    break;
                case Key.B:
                    m_hasGuide = !m_hasGuide;
                    break;
                case Key.V:
                    m_hasOverlay = !m_hasOverlay;
                    break;
            }
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        var index = (int)m_frame;
        if (m_source[index] == null)
        {
            return;
        }
        var frame = SparkyStudy.sample(m_frame, m_isStandard);
        var pose = frame.Pose;
        var size = SparkyStudy.dimensions(m_isStandard);
        var color = m_hasOverlay ? new Color(s_body, .68f) : s_body;
        DrawRect(new(0, 0, 1600, 800), new Color("111820"));
        DrawTexture(m_source[index], new(24, 146));
        DrawRect(new(808, 146, 768, 432), new Color("373e44"));
        DrawRect(new(808, 490, 768, 88), new Color("24282b"));
        if (m_hasOverlay)
        {
            DrawTexture(m_source[index], new(808, 146));
        }
        else
        {
            // 地面刻度随镜头移动，方便分辨支撑脚滑动与摄影机平移。
            for (var x = 808 + frame.Pan % 48; x < 1576; x += 48)
            {
                DrawLine(new(x, 540), new(x, 549), new Color("596269"), 2);
            }
            foreach (var foot in new[] { pose.Right.Sole, pose.Left.Sole })
            {
                if (foot.Y == 0)
                {
                    var x = Screen(foot).X;
                    DrawLine(new(x - 14, 527), new(x + 14, 527), s_cyan, 2);
                }
            }
        }
        Vector2 Screen(Point point) => new(808 + point.X + frame.Pan, 146 + SparkyStudy.FLOOR - point.Y);
        void Stroke(float width, params Point[] points)
        {
            var line = points.Select(Screen).ToArray();
            for (var i = 1; i < line.Length; i++)
            {
                DrawLine(line[i - 1], line[i], color, width, true);
            }
            foreach (var q in line)
            {
                DrawCircle(q, width * .5f, color, true, -1, true);
            }
        }
        void Limb(Point a, Point joint, Point b, float width)
        {
            var p = Point.Lerp(joint, a, .15f);
            var q = Point.Lerp(joint, b, .15f);
            Stroke(width, a, p, (p + joint * 2 + q) / 4, q, b);
        }
        void Side(BodySide side, Point heel)
        {
            Limb(side.Hip, side.Knee, side.Ankle, m_isStandard ? 12.1f : 15);
            Limb(side.Shoulder, side.Elbow, side.Wrist, m_isStandard ? 11.5f : 14);
            var lift = Point.UnitY * 6.4f;
            Stroke(12.8f, heel + lift, side.Ankle, side.Toe + lift);
        }
        Side(pose.Right, frame.HeelA);
        Side(pose.Left, frame.HeelB);
        Stroke(m_isStandard ? 14.4f : 16, pose.Pelvis, frame.Waist, frame.Rib, pose.Chest, pose.Neck, pose.Head);
        DrawCircle(Screen(pose.Head), size.Head / 2, color, true, -1, true);
        if (m_hasGuide)
        {
            foreach (var p in pose.points().Concat([frame.Waist, frame.Rib, frame.HeelA, frame.HeelB]))
            {
                DrawCircle(Screen(p), 3, Colors.White, true, -1, true);
            }
            DrawCircle(Screen(pose.Center), 5, s_gold, true, -1, true);
            DrawLine(new(808, 523), new(1576, 523), s_gold);
        }
        drawLabels(index, pose);
    }

    private void drawLabels(int i, SoloPose pose)
    {
        void Label(float x, int y, string text, int size, Color ink) =>
            DrawString(m_font, new(x, y), text, fontSize: size, modulate: ink);
        var number = SparkyStudy.START + i;
        var isAir = pose.Right.Sole.Y > 0 && pose.Left.Sole.Y > 0;
        var support = isAir ? "腾空" : pose.Right.Sole.Y == pose.Left.Sole.Y ? "双脚支撑" : "单脚支撑";
        Label(36, 63, "单人动作对照", 34, s_text);
        Label(300, 61, "SPARKY    /    25.750 – 26.792 s", 22, s_dim);
        Label(1105, 60, $"F {number}      {number / 48f:00.000} s", 24, s_text);
        Label(1440, 60, m_isPaused ? "暂停" : m_isSlow ? "0.25 ×" : "1.00 ×", 24, s_gold);
        Label(36, 119, "01    原片局部", 23, s_cyan);
        Label(820, 119, m_isStandard ? "02    重建   /   项目定稿比例" : "02    重建   /   参考估算比例", 23, s_gold);
        Label(1430, 119, support, 20, s_text);

        (int Start, string Name)[] phases = [(0, "侧倾"), (6, "换向"), (14, "回稳"), (18, "下沉"),
            (21, "起跳"), (25, "腾空"), (36, "落地"), (40, "压低"), (46, "回收")];
        for (var j = 0; j < phases.Length; j++)
        {
            var (start, name) = phases[j];
            var end = j + 1 < phases.Length ? phases[j + 1].Start : SparkyStudy.COUNT;
            var x = 40 + start * 30.4f;
            var isActive = i >= start && i < end;
            DrawRect(new(x, 649, (end - start) * 30.4f - 4, 5), isActive ? s_cyan : new Color("435060"));
            Label(x, 696, name, 21, isActive ? s_cyan : s_dim);
        }
        DrawCircle(new(40 + m_frame * 30.4f, 651), 8, s_text, true, -1, true);
        Label(40, 763, m_isCapture ? "原片按帧显示    /    慢放时右侧每隔四分之一帧重新求解姿态"
            : "空格   播放 / 暂停      ← →   逐帧      S   慢放      R   切换比例      B   关节点      V   叠影", 19, s_dim);
        Label(1365, 763, "FLASHMAN  /  48 FPS", 18, s_dim);
    }
}
