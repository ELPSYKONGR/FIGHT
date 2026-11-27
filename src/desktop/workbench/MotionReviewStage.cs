using FlashManFight.Core.Samples;
using FlashManFight.Desktop.Samples;
using Godot;
using WorldPoint = System.Numerics.Vector2;

namespace FlashManFight.Desktop.Workbench;

/// <summary>Silent single-actor inspection. The default camera is fixed for the entire clip.</summary>
internal partial class MotionReviewStage : Control
{
    private MotionReviewClip? m_clip;
    private int m_frame;
    private Rect2 m_bounds;
    internal bool AreMarkersVisible { get; set; } = true;
    internal bool IsTrailVisible
    {
        get; set;
    }
    internal bool IsCloseUp
    {
        get; set;
    }

    internal void showFrame(MotionReviewClip clip, int frame)
    {
        if (m_clip != clip)
        {
            m_clip = clip;
            m_bounds = bounds(clip, clip.FirstFrame, clip.LastFrame);
        }
        m_frame = clip.clampFrame(frame);
        QueueRedraw();
    }

    private static Vector2 point(WorldPoint p) => new(p.X, p.Y);

    private static Rect2 bounds(MotionReviewClip clip, int first, int last)
    {
        var box = new Rect2(point(clip.sample(first).Hip), Vector2.Zero);
        for (var f = first; f <= last; f++)
        {
            var p = clip.sample(f);
            box = box.Expand(point(p.Head) - new Vector2(18, 20)).Expand(point(p.Head) + new Vector2(18, 18));
            box = box.Expand(point(p.Head) + new Vector2(clip.Track == NeonDuelTake.Cyan ? -80 : 90, 32));
            box = box.Expand(point(p.LeadFoot)).Expand(point(p.RearFoot)).Expand(point(p.Grip)).Expand(point(p.getTip(clip.Track.BladeLength)));
        }
        return box.Grow(12);
    }

    public override void _Draw()
    {
        DrawRect(new(Vector2.Zero, Size), new Color("171c22"));
        if (m_clip is not { } clip || Size.X < 80 || Size.Y < 80)
        {
            return;
        }
        var box = IsCloseUp ? bounds(clip, m_frame, m_frame) : m_bounds;
        var zoom = Math.Min(2.75f, Math.Min((Size.X - 70) / box.Size.X, (Size.Y - 42) / box.Size.Y));
        var origin = Size / 2 - box.GetCenter() * zoom;
        var grid = new Color("283037");
        var floor = origin.Y + NeonDuelTake.FLOOR * zoom;
        for (var x = origin.X % (50 * zoom); x < Size.X; x += 50 * zoom)
        {
            DrawLine(new(x, 0), new(x, Size.Y), grid);
        }
        for (var y = floor % (50 * zoom); y < Size.Y; y += 50 * zoom)
        {
            DrawLine(new(0, y), new(Size.X, y), grid);
        }
        DrawLine(new(0, floor), new(Size.X, floor), new Color("738383"), 1.2f);
        if (floor <= Size.Y - 9 && floor > 24)
        {
            DrawString(GetThemeDefaultFont(), new(12, floor - 7), "地面", fontSize: 12, modulate: new Color("a3b2b6"));
        }
        var pose = clip.sample(m_frame);
        var cyan = clip.Track == NeonDuelTake.Cyan;
        var accent = new Color(cyan ? "45eeff" : "ff4b62");
        DrawSetTransform(origin, 0, Vector2.One * zoom);
        if (IsTrailVisible)
        {
            // Absolute frame samples, not a particle buffer: reverse seeking gives the identical trajectory.
            var prev = point(clip.sample(clip.FirstFrame).getTip(clip.Track.BladeLength));
            for (var f = clip.FirstFrame + 1; f <= m_frame; f++)
            {
                var next = point(clip.sample(f).getTip(clip.Track.BladeLength));
                if (prev.DistanceSquaredTo(next) > 0.01f)
                {
                    DrawLine(prev, next, new Color(accent, 0.65f), 1.5f / zoom, true);
                }
                prev = next;
            }
        }
        this.drawActor(pose, clip.Track, accent, cyan ? 1 : -1, cyan ? 0.94f : 1.20f,
            m_frame / (float)NeonDuelTake.FPS, clip.FirstFrame / (float)NeonDuelTake.FPS);
        if (AreMarkersVisible)
        {
            var gold = new Color("ffc675");
            DrawArc(point(pose.Grip), 7 / zoom, 0, MathF.Tau, 32, gold, 1.5f / zoom, true);
            foreach (var foot in new[] { pose.LeadFoot, pose.RearFoot })
            {
                var pos = point(foot) + Vector2.Down * (3 / zoom);
                var tint = NeonDuelTake.FLOOR - foot.Y <= 1 ? gold : new Color("94a4b0");
                DrawLine(pos - Vector2.Right * (5 / zoom), pos + Vector2.Right * (5 / zoom), tint, 2 / zoom, true);
            }
        }
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }
}
