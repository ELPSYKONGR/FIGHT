using FlashManFight.Core.Samples;
using Godot;
using WorldPoint = System.Numerics.Vector2;

namespace FlashManFight.Desktop.Samples;

/// <summary>Draws one sampled actor, independent of cameras, audio, and whether another actor is present.</summary>
internal static class DuelActorDrawing
{
    private static Vector2 point(WorldPoint p) => new(p.X, p.Y);

    internal static void drawActor(this CanvasItem canvas, DuelPose pose, DuelActorTrack track, Color accent, int facing, float size, float seconds, float clipStart = 0)
    {
        var head = point(pose.Head);
        var hip = point(pose.Hip);
        var grip = point(pose.Grip);
        var shoulder = head.Lerp(hip, 0.26f);
        var front = point(pose.LeadFoot);
        var rear = point(pose.RearFoot);
        var pushed = Math.Clamp((track.sample(Math.Max(clipStart, seconds - 0.045f)).Head.X - head.X) * facing * -0.5f, -10, 16);
        var ink = new Color("fbf1e6");
        var far = new Color("a69ba6");
        var hem = shoulder - new Vector2(facing * 3, 3);
        var tail = hem;
        for (var i = 1; i <= 7; ++i)
        {
            var u = i / 7f;
            var next = hem + new Vector2(-facing * (62 * size + pushed) * u,
                (10 + 4 * size) * u + 5.2f * MathF.Sin(u * 7 - seconds * 17 + facing) * u);
            canvas.stroke(tail, next, (5.8f - 3.9f * u) * size, new Color(accent, 0.94f - 0.14f * u));
            tail = next;
        }
        Leg(rear, 0.42f, far);
        var backElbow = shoulder.Lerp(hip, 0.60f) - new Vector2(facing * 13 * size, 0);
        canvas.stroke(shoulder, backElbow, 5.4f * size, far);
        canvas.stroke(backElbow, hip - new Vector2(facing * 19 * size, 11 * size), 4.6f * size, far);
        Leg(front, 1.0f, ink);
        canvas.stroke(hip, shoulder, 7.2f * size, ink);
        var elbow = shoulder.Lerp(grip, 0.50f) + new Vector2(-facing * 3, 13) * size;
        canvas.stroke(shoulder, elbow, 5.8f * size, ink);
        canvas.stroke(elbow, grip, 5.1f * size, ink);
        canvas.DrawCircle(head, 14.1f * size, ink, true, -1, true);
        canvas.DrawCircle(head, 9.6f * size, new Color("231d2b"), true, -1, true);
        var tip = point(pose.getTip(track.BladeLength));
        var axis = (tip - grip).Normalized();
        var guard = grip + axis * 5;
        canvas.stroke(grip - axis * 12, guard, 5.5f, new Color("b8a9a9"));
        canvas.stroke(guard - axis.Orthogonal() * 4.5f, guard + axis.Orthogonal() * 4.5f, 2.9f, ink);
        canvas.stroke(guard + axis * 2, tip, 7.2f, accent);
        canvas.stroke(guard + axis * 3, tip, 3.3f, new Color("fffaf1"));
        canvas.DrawCircle(grip - axis * 2, 3.8f * size, ink, true, -1, true);

        void Leg(Vector2 foot, float bend, Color color)
        {
            var gap = foot - hip;
            var fold = Math.Clamp(48 * size - gap.Length() * 0.41f, 4, 23);
            var knee = hip.Lerp(foot, 0.48f) + new Vector2(gap.Y, -gap.X).Normalized() * facing * fold * bend;
            var ankle = foot - new Vector2(facing * 4 * size, 2 * size);
            canvas.stroke(hip, knee, 6.5f * size, color);
            canvas.stroke(knee, ankle, 5.2f * size, color);
            canvas.stroke(ankle, foot + new Vector2(facing * 3, -1.7f) * size, 3.5f * size, color);
        }
    }

    private static void stroke(this CanvasItem canvas, Vector2 start, Vector2 end, float width, Color tint)
    {
        canvas.DrawLine(start, end, tint, width, true);
        canvas.DrawCircle(end, width / 2, tint, true, -1, true);
    }
}
