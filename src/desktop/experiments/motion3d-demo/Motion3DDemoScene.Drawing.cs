using FlashManFight.Core.Motion3D;
using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class Motion3DDemoScene
{
    private void drawStickActor(Motion3DRig rig, Color ink)
    {
        drawLeg(rig.Hip, rig.LeftKnee, rig.LeftAnkle, rig.LeftHeel, rig.LeftToe, ink);
        drawLeg(rig.Hip, rig.RightKnee, rig.RightAnkle, rig.RightHeel, rig.RightToe, ink);
        drawSpine(rig.Hip, rig.Spine, rig.Chest, rig.Neck, rig.Head, .25f * DIAMETER, ink);
        drawLimb(rig.LeftShoulder, rig.LeftElbow, rig.LeftHand, .20f * DIAMETER, ink);
        drawLimb(rig.RightShoulder, rig.RightElbow, rig.RightHand, .20f * DIAMETER, ink);
        DrawCircle(toGd(rig.Head), DIAMETER * .5f, ink, true, -1, true);
    }

    private void drawSpine(System.Numerics.Vector2 hip, System.Numerics.Vector2 spine,
        System.Numerics.Vector2 chest, System.Numerics.Vector2 neck, System.Numerics.Vector2 head, float width, Color ink)
    {
        var h = toGd(hip);
        var m = toGd(spine);
        var c = toGd(chest);
        var n = toGd(neck);
        var hd = toGd(head);
        var pts = new Vector2[12];
        for (var i = 0; i < 10; i++)
        {
            var u = i / 9f;
            pts[i] = (1 - u) * (1 - u) * h + 2 * (1 - u) * u * m + u * u * c;
        }
        pts[10] = n;
        pts[11] = hd;
        DrawPolyline(pts, ink, width, true);
        DrawCircle(h, width * .5f, ink, true, -1, true);
        DrawCircle(c, width * .5f, ink, true, -1, true);
    }

    private void drawLeg(System.Numerics.Vector2 hip, System.Numerics.Vector2 knee,
        System.Numerics.Vector2 ankle, System.Numerics.Vector2 heel, System.Numerics.Vector2 toe, Color ink)
    {
        drawLimb(hip, knee, ankle, .21f * DIAMETER, ink);
        var hl = toGd(heel);
        var t = toGd(toe);
        DrawLine(hl, t, ink, .22f * DIAMETER, true);
        DrawCircle(hl, 6.3f, ink, true, -1, true);
        DrawCircle(t, 6.3f, ink, true, -1, true);
    }

    private void drawLimb(System.Numerics.Vector2 from, System.Numerics.Vector2 bend,
        System.Numerics.Vector2 to, float width, Color ink)
    {
        var f = toGd(from);
        var b = toGd(bend);
        var t = toGd(to);
        var entry = b.Lerp(f, .40f);
        var exit = b.Lerp(t, .40f);
        var line = new Vector2[15];
        line[0] = f;
        line[^1] = t;
        for (var i = 0; i <= 12; i++)
        {
            var u = i / 12f;
            line[i + 1] = entry.Lerp(b, u).Lerp(b.Lerp(exit, u), u);
        }
        DrawPolyline(line, ink, width, true);
        DrawCircle(f, width * .5f, ink, true, -1, true);
        DrawCircle(t, width * .5f, ink, true, -1, true);
    }

    private static Vector2 toGd(System.Numerics.Vector2 value) => new(value.X, value.Y);
}
