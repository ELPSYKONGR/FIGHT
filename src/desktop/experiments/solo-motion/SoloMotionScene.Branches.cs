using FlashManFight.Core.Solo;
using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class SoloMotionScene
{
    private bool m_isBranchView;
    private static readonly string[] s_branches =
    [
        "正常起跳", "主动取消", "受扰后站稳", "受扰后失衡", "离地前改为转身", "空中改意图"
    ];
    private readonly Lazy<ActionPreview[]> m_previews = new(() =>
        Enum.GetValues<ActionExample>().Select(e => new ActionPreview(e)).ToArray());

    private int branchDuration() => m_previews.Value.Max(p => p.Path.Duration) + 24;

    private static string describe(ActionMark mark)
    {
        var isTurn = mark.Current == MoveKind.Turn;
        return mark.Phase switch
        {
            ActionPhase.Ready => "已站稳",
            ActionPhase.Preparing => isTurn ? "准备转身" : "下沉预备",
            ActionPhase.Executing => isTurn ? "转身中" : "准备离地",
            ActionPhase.Interrupted => "受到干扰",
            ActionPhase.Unbalanced => "补步找回支撑",
            ActionPhase.Released when mark.Pending != null => mark.IsAirborne ? "腾空 · 等待转身" : "落地 · 等待转身",
            ActionPhase.Released => mark.IsAirborne ? "腾空" : "落地缓冲",
            ActionPhase.Recovering when mark.Pending != null => "收势 · 等待转身",
            ActionPhase.Recovering when mark.Result == ActionResult.Cancelled => "取消 · 收势",
            _ => "恢复站姿"
        };
    }

    private void drawBranches()
    {
        void Label(int x, int y, string text, int size, Color color) =>
            DrawString(m_font, new(x, y), text, fontSize: size, modulate: color);

        DrawRect(new(0, 0, 1280, 720), new Color("edf1f6"));
        Label(40, 48, "同一次起跳预备，六种结果", 29, s_ink);
        Label(940, 46, $"F {(int)m_frame:000}    /    {Duration}           {(m_isSlow ? "0.5" : "1.0")} ×", 20, s_muted);
        const float ZOOM = .34f;
        for (var i = 0; i < m_previews.Value.Length; i++)
        {
            var preview = m_previews.Value[i];
            var pose = preview.Path.sample(MathF.Min(m_frame, preview.Path.Duration));
            var mark = preview.Marks.Last(a => a.Frame <= m_frame);
            var x = 40 + i % 3 * 404;
            var y = 72 + i / 3 * 265;
            DrawRect(new(x, y, 392, 253), Colors.White);
            Label(x + 15, y + 31, s_branches[i], 20, s_ink);
            Label(x + 184, y + 31, describe(mark), 18, s_blue);
            DrawLine(new(x + 12, y + 231), new(x + 380, y + 231), new Color("b8c4cf"), 2);
            DrawSetTransform(new(x + 161 - project(default).X * ZOOM, y + 231 - FLOOR * ZOOM), 0, new(ZOOM, ZOOM));
            drawBody(pose);
            if (m_hasRig)
            {
                foreach (var point in pose.points())
                {
                    DrawCircle(project(point), 5, Colors.White);
                }
            }
            DrawSetTransform(Vector2.Zero);
        }
        DrawLine(new(48, 628), new(1232, 628), new Color("c8d1dc"), 5);
        var cursor = 48 + 1184 * m_frame / Duration;
        DrawLine(new(48, 628), new(cursor, 628), s_blue, 5);
        DrawCircle(new(cursor, 628), 7, s_blue);
        Label(48, 688, m_isCapture ? "F030  分支选择      /      F046  离地      /      F067  空中更改意图      /      F088  首次接地"
            : "1 / 2   原路线       3   重播分支       空格   播放 / 暂停       ← →   逐帧       S   半速       B   关节", 18, s_muted);
    }

    private void drawBody(SoloPose pose)
    {
        var p = project(pose.Pelvis);
        var h = project(pose.Head);
        var c = project(pose.Spine);
        var b = project(pose.Chest);
        for (var i = 1; i <= 12; i++)
        {
            var u = i / 12f;
            var q = project(pose.Pelvis) * ((1 - u) * (1 - u)) + c * (2 * u * (1 - u)) + b * (u * u);
            stroke(p, q, 14.4f);
            p = q;
        }
        stroke(b, project(pose.Neck), 14.4f);
        stroke(project(pose.Neck), h, 14.4f);
        DrawCircle(h, (m_isReversal ? ReversalMotion.HEAD_RADIUS : 28.6f) * SCALE, s_red, true, -1, true);
        drawSide(pose.Right);
        drawSide(pose.Left);
    }
}
