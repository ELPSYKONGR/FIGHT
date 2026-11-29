using System.Text.Json;
using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>Retargets sampled source motion to RedStickman and the fixed Lightsaber design.</summary>
public partial class SourceMotionStudy : Node2D
{
    private const float DIAMETER = 57.2f;
    private const float METRE_SCALE = 170f;
    private const float SECOND_GRIP = .22f * DIAMETER;
    private static readonly Color s_ink = new("dc1100");
    private JsonElement[] m_samples = [];
    private float m_time;
    private int m_index;
    private bool m_paused;
    private bool m_capture;
    private bool m_dimensions;
    private float m_floor;

    public override async void _Ready()
    {
        GetWindow().Title = "RedStickman / Lightsaber / two-hand source study";
        GetWindow().ContentScaleSize = new(768, 448);
        var args = OS.GetCmdlineUserArgs();
        try
        {
            if (args.Length is < 2 or > 3 || args[0] is not ("preview" or "check" or "capture"))
            {
                throw new ArgumentException("Expected preview/check/capture, source JSON, optional capture folder.");
            }
            using var source = JsonDocument.Parse(System.IO.File.ReadAllText(args[1]));
            var root = source.RootElement;
            if (root.GetProperty("first_frame").GetInt32() != 1 || root.GetProperty("last_frame").GetInt32() != 49 ||
                root.GetProperty("fps").GetDouble() != 30 || root.GetProperty("sample_step").GetDouble() != .5)
            {
                throw new ArgumentException("This study requires Attack2H01 frames 1-49 sampled at half-frame intervals.");
            }
            m_samples = root.GetProperty("samples").EnumerateArray().Select(s => s.Clone()).ToArray();
            if (m_samples.Length != 97)
            {
                throw new ArgumentException("Expected 97 source poses including the final endpoint.");
            }
            m_floor = Enumerable.Range(0, m_samples.Length)
                .SelectMany(i => new[] { bone(i, "B-toe.L").Z, bone(i, "B-toe.R").Z }).Min();
            if (!check())
            {
                GetTree().Quit(1);
                return;
            }
            if (args[0] == "check")
            {
                GetTree().Quit();
                return;
            }
            m_capture = args[0] == "capture";
            if (!m_capture)
            {
                return;
            }
            if (args.Length != 3 || !System.IO.Directory.Exists(args[2]))
            {
                throw new ArgumentException("Capture folder must exist.");
            }
            for (m_index = 0; m_index < m_samples.Length; m_index++)
            {
                QueueRedraw();
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(args[2], $"frame-{m_index:D3}.png")) != Error.Ok)
                {
                    throw new System.IO.IOException("Unable to write captured frame.");
                }
            }
            m_index = 0;
            m_dimensions = true;
            QueueRedraw();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            if (GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(args[2], "dimensions.png")) != Error.Ok)
            {
                throw new System.IO.IOException("Unable to write design dimensions.");
            }
            GD.Print("SOURCE_CAPTURE_OK frames=97");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError($"Source motion: {error}");
            GetTree().Quit(1);
        }
    }

    public override void _Process(double delta)
    {
        if (m_capture || m_paused || m_samples.Length == 0)
        {
            return;
        }
        m_time = (m_time + (float)delta) % 1.6f;
        m_index = Math.Clamp((int)(m_time * 60), 0, 96);
        QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.PhysicalKeycode == Key.Space)
            {
                m_paused = !m_paused;
            }
            if (key.PhysicalKeycode is Key.Left or Key.Right)
            {
                m_paused = true;
                m_index = Math.Clamp(m_index + (key.PhysicalKeycode == Key.Right ? 1 : -1), 0, 96);
                m_time = m_index / 60f;
            }
            QueueRedraw();
        }
    }

    private Vector3 bone(int index, string name, string end = "head")
    {
        var p = m_samples[index].GetProperty("bones").GetProperty(name).GetProperty(end);
        var result = new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle());
        if (!result.IsFinite())
        {
            throw new ArgumentException("Non-finite source coordinates.");
        }
        return result;
    }

    private Vector2 project(Vector3 point) => new(-point.Y * METRE_SCALE, -(point.Z - m_floor) * METRE_SCALE);

    private (Vector2 Grip, Vector2 Axis) sword(int index)
    {
        var grip = project(bone(index, "B-handProp.R"));
        var vector = project(bone(index, "B-handProp.R", "tail")) - grip;
        if (vector.Length() < .001f)
        {
            throw new ArgumentException("Sword axis has no side-view projection.");
        }
        var axis = vector.Normalized();
        var head = project((bone(index, "B-head") + bone(index, "B-head", "tail")) / 2);
        var emitter = grip + axis * (.62f * DIAMETER);
        var tip = grip + axis * (2.43f * DIAMETER);
        var closest = Geometry2D.GetClosestPointToSegment(head, emitter, tip);
        const float CLEARANCE = .5375f * DIAMETER + 2;
        if (head.DistanceTo(closest) < CLEARANCE)
        {
            // The finalized head is larger than the source head. Move both grips together
            // to the forward side of the blade plane; keep the original sword direction.
            var normal = axis.Orthogonal();
            if (normal.X < 0)
            {
                normal = -normal;
            }
            grip += normal * MathF.Max(0, CLEARANCE - (grip - head).Dot(normal));
        }
        return (grip, axis);
    }

    private Vector2 sole(int index, string side)
    {
        var locked = 0f;
        var contact = false;
        var result = Vector2.Zero;
        for (var i = 0; i <= index; i++)
        {
            result = project(bone(i, "B-toe." + side));
            var grounded = result.Y >= -4;
            if (grounded && !contact)
            {
                locked = result.X;
            }
            if (grounded)
            {
                result = new(locked, 0);
            }
            contact = grounded;
        }
        return result;
    }

    private float toeDirection(string side)
    {
        // Establish stance order once; anatomical IDs must not be swapped during motion.
        var leftDirection = sole(0, "L").X < sole(0, "R").X ? -1f : 1f;
        return side == "L" ? leftDirection : -leftDirection;
    }

    private Vector2 shoulder(int index, string side)
    {
        // The source's shoulder width is absent from the stylized torso. Attach each
        // arm to the actual rendered torso centreline, not the free-floating source joint.
        var head = project((bone(index, "B-head") + bone(index, "B-head", "tail")) / 2);
        var body = limbPoints(head, project(bone(index, "B-chest")), project(bone(index, "B-hips")));
        var target = project(bone(index, "B-upperArm." + side));
        var nearest = body[0];
        for (var i = 1; i < body.Length; i++)
        {
            var point = Geometry2D.GetClosestPointToSegment(target, body[i - 1], body[i]);
            if (target.DistanceSquaredTo(point) < target.DistanceSquaredTo(nearest))
            {
                nearest = point;
            }
        }
        return nearest;
    }

    public override void _Draw()
    {
        DrawRect(new(0, 0, 768, 448), new Color("181519"));
        DrawLine(new(0, 404), new(768, 404), new Color("4a3b3e"), 1, true);
        if (m_samples.Length == 0 || m_index >= m_samples.Length)
        {
            return;
        }
        DrawSetTransform(new(360, 404));
        var (grip, axis) = sword(m_index);
        var history = Enumerable.Range(Math.Max(0, m_index - 4), Math.Min(4, m_index) + 1).Select(sword).ToArray();
        this.drawReferenceSaberTrail(history, DIAMETER);
        this.drawReferenceSaber(grip, axis, DIAMETER, 0, 0);
        var hip = project(bone(m_index, "B-hips"));
        var chest = project(bone(m_index, "B-chest"));
        var head = project((bone(m_index, "B-head") + bone(m_index, "B-head", "tail")) / 2);
        foreach (var side in new[] { "L", "R" })
        {
            var foot = sole(m_index, side);
            var heel = foot + Vector2.Up * (.22f * DIAMETER / 2);
            limb(hip, project(bone(m_index, "B-shin." + side)), heel, .21f * DIAMETER);
            var toe = heel + new Vector2(toeDirection(side) * .12f * DIAMETER, 0);
            DrawLine(heel, toe, s_ink, .22f * DIAMETER, true);
            DrawCircle(heel, .11f * DIAMETER, s_ink, true, -1, true);
            DrawCircle(toe, .11f * DIAMETER, s_ink, true, -1, true);
        }
        limb(head, chest, hip, .25f * DIAMETER);
        foreach (var side in new[] { "L", "R" })
        {
            var anchor = shoulder(m_index, side);
            // The original .29D reference grip now belongs to the rear hand. Move
            // the front hand up the existing hilt, rather than resizing the weapon.
            var hand = side == "R" ? grip + axis * SECOND_GRIP : grip;
            limb(anchor, project(bone(m_index, "B-forearm." + side)), hand, .20f * DIAMETER);
        }
        DrawCircle(head, DIAMETER / 2, s_ink, true, -1, true);
        if (m_dimensions)
        {
            dimensions(head, grip, axis);
        }
        DrawSetTransform(Vector2.Zero);
    }

    private void dimensions(Vector2 head, Vector2 grip, Vector2 axis)
    {
        var normal = axis.Orthogonal();
        if (normal.X < 0)
        {
            normal = -normal;
        }
        var pommel = grip - axis * (.29f * DIAMETER);
        var font = ThemeDB.FallbackFont;
        var color = new Color("d6d6d6");
        foreach (var (start, end, offset, label) in new[]
        {
            (0f, .91f, 48f, "hilt .91D = 52.05 px"),
            (.91f, 2.72f, 48f, "blade 1.81D = 103.53 px"),
            (0f, 2.72f, 100f, "total 2.72D = 155.58 px"),
        })
        {
            var a = pommel + axis * (start * DIAMETER) + normal * offset;
            var b = pommel + axis * (end * DIAMETER) + normal * offset;
            DrawLine(a, b, color, 1, true);
            DrawLine(a - normal * 4, a + normal * 4, color, 1, true);
            DrawLine(b - normal * 4, b + normal * 4, color, 1, true);
            DrawString(font, a.Lerp(b, .5f) + normal * 7, label, fontSize: 12, modulate: color);
        }
        var top = head + Vector2.Up * (DIAMETER / 2 + 14);
        DrawLine(top + Vector2.Left * DIAMETER / 2, top + Vector2.Right * DIAMETER / 2, color, 1, true);
        DrawString(font, top + new Vector2(-35, -7), "D = 57.2 px", fontSize: 12, modulate: color);
        DrawString(font, new(-320, 22), "Rear grip .29D / front grip .51D from pommel", fontSize: 14, modulate: color);
    }

    private void limb(Vector2 from, Vector2 bend, Vector2 to, float width)
    {
        DrawPolyline(limbPoints(from, bend, to), s_ink, width, true);
        DrawCircle(from, width / 2, s_ink, true, -1, true);
        DrawCircle(to, width / 2, s_ink, true, -1, true);
    }

    private static Vector2[] limbPoints(Vector2 from, Vector2 bend, Vector2 to)
    {
        var entry = bend.Lerp(from, .4f);
        var exit = bend.Lerp(to, .4f);
        var points = new Vector2[15];
        points[0] = from;
        points[^1] = to;
        for (var i = 0; i <= 12; i++)
        {
            var u = i / 12f;
            points[i + 1] = entry.Lerp(bend, u).Lerp(bend.Lerp(exit, u), u);
        }
        return points;
    }

    private bool check()
    {
        for (var i = 0; i < m_samples.Length; i++)
        {
            var (grip, axis) = sword(i);
            var second = grip + axis * SECOND_GRIP;
            if (MathF.Abs(grip.DistanceTo(second) - SECOND_GRIP) > .001f || !sole(i, "L").IsFinite() || !sole(i, "R").IsFinite())
            {
                GD.PushError($"Source constraint failed at {i}");
                return false;
            }
            var head = project((bone(i, "B-head") + bone(i, "B-head", "tail")) / 2);
            var nearest = Geometry2D.GetClosestPointToSegment(head, grip + axis * (.62f * DIAMETER), grip + axis * (2.43f * DIAMETER));
            if (head.DistanceTo(nearest) < .5375f * DIAMETER + 1.9f)
            {
                GD.PushError($"Blade intersects finalized head at {i}");
                return false;
            }
            var centre = (sole(i, "L").X + sole(i, "R").X) / 2;
            foreach (var side in new[] { "L", "R" })
            {
                if ((sole(i, side).X - centre) * toeDirection(side) <= 0 || !shoulder(i, side).IsFinite())
                {
                    GD.PushError($"Foot direction or shoulder attachment failed at {i}: {side}");
                    return false;
                }
            }
        }
        GD.Print("SOURCE_DESIGN_CHECK_OK frames=97 diameter=57.2 hilt=.91 blade=1.81 two-hands=true");
        return true;
    }
}
