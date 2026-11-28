using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class BasicMotion : Node2D
{
    private enum Move { Ready, Step, Back, Turn, RunStart, RunStride, RunStop, Slash, SlashRecover, Reverse, Rise, RiseRecover, Down }
    private enum Attack { None, Quick, Heavy }
    private readonly record struct Keys(bool Forward = false, bool Back = false, bool Run = false, bool Turn = false,
        Attack Attack = Attack.None);

    private const float DIAMETER = 57.2f;
    private static readonly Color s_ink = new("dc1100");
    private Move m_move;
    private Attack m_keyAttack;
    private Attack m_branch;
    private bool m_turnKey, m_runBrake, m_leftLead, m_capture;
    private int m_frame, m_facing = 1;
    private float m_world;
    private float m_camera;
    private float m_captureX = 768 / 2f;

    private Track? Current => m_move switch
    {
        Move.Step => s_step, Move.Back => s_back, Move.Turn => s_turn,
        Move.RunStart => s_startRun, Move.RunStride => s_strideTrack, Move.RunStop => m_leftLead ? s_stopLeft : s_stopRight,
        Move.Slash => s_slash, Move.SlashRecover => s_slashRecovery, Move.Reverse => s_reverse,
        Move.Rise => s_rise, Move.RiseRecover => s_highRecovery, Move.Down => s_down, _ => null,
    };

    private Pose at(float frame)
    {
        var pose = Current?.at(frame) ?? s_ready;
        if (m_move == Move.RunStride && m_leftLead)
        {
            pose = pose.swapFeet();
        }
        return (m_facing < 0 ? pose.flip() : pose).shift(m_world);
    }

    private void start(Move next)
    {
        m_move = next;
        m_frame = 0;
        m_branch = Attack.None;
        if (next == Move.RunStart)
        {
            m_runBrake = m_leftLead = false;
        }
    }

    private void tick(Keys keys)
    {
        if (m_move == Move.Ready)
        {
            if (keys.Attack == Attack.Quick)
            {
                start(Move.Slash);
            }
            else if (keys.Turn)
            {
                start(Move.Turn);
            }
            else if (keys.Forward)
            {
                start(keys.Run ? Move.RunStart : Move.Step);
            }
            else if (keys.Back)
            {
                start(Move.Back);
            }
            return;
        }

        if (m_branch == Attack.None && keys.Attack != Attack.None && (m_move == Move.Slash ||
            (m_move == Move.Rise && keys.Attack == Attack.Heavy) || (keys.Attack == Attack.Quick &&
            m_move is Move.Step or Move.Back or Move.Turn or Move.RunStart or Move.RunStride or Move.RunStop)))
        {
            m_branch = keys.Attack;
        }
        if (m_move is Move.RunStart or Move.RunStride)
        {
            m_runBrake |= !(keys.Forward && keys.Run) || m_branch == Attack.Quick;
        }
        if (++m_frame < Current!.End)
        {
            return;
        }

        var next = Move.Ready;
        switch (m_move)
        {
            case Move.Step: m_world += 50 * m_facing; break;
            case Move.Back: m_world -= 48 * m_facing; break;
            case Move.Turn: m_facing *= -1; break;
            case Move.RunStart:
            case Move.RunStride:
                if (m_move == Move.RunStart)
                {
                    m_world += 55 * m_facing;
                }
                else
                {
                    m_world += 82 * m_facing;
                    m_leftLead = !m_leftLead;
                }
                var queuedSlash = m_branch;
                start(m_runBrake ? Move.RunStop : Move.RunStride);
                m_branch = queuedSlash;
                return;
            case Move.RunStop: m_world += 48 * m_facing; break;
            case Move.Slash:
                start(m_branch == Attack.Quick ? Move.Reverse : m_branch == Attack.Heavy ? Move.Rise : Move.SlashRecover);
                return;
            case Move.Rise:
                start(m_branch == Attack.Heavy ? Move.Down : Move.RiseRecover);
                return;
        }
        if (m_branch == Attack.Quick)
        {
            next = Move.Slash;
        }
        start(next);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }
        if (key.PhysicalKeycode == Key.J)
        {
            m_keyAttack = Attack.Quick;
        }
        if (key.PhysicalKeycode == Key.K)
        {
            m_keyAttack = Attack.Heavy;
        }
        if (key.PhysicalKeycode == Key.Q)
        {
            m_turnKey = true;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (m_capture)
        {
            return;
        }
        tick(new(Input.IsPhysicalKeyPressed(Key.D), Input.IsPhysicalKeyPressed(Key.A),
            Input.IsPhysicalKeyPressed(Key.Shift), m_turnKey, m_keyAttack));
        var x = at(m_frame).Hip.X;
        m_camera = Mathf.Clamp(m_camera, x - 160, x + 160);
        m_keyAttack = Attack.None;
        m_turnKey = false;
        QueueRedraw();
    }

    public override async void _Ready()
    {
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
        if (args is not ["capture", var take, var output])
        {
            GetTree().Quit(1);
            return;
        }

        const int LEAD = 8;
        var length = take switch
        {
            "step" => 23, "backstep" => 25, "turn" => 30, "run" => 72, "run-to-slash" => 100,
            "slash" => 38, "reverse" => 24, "rise" => 41, "down" => 44, "quick-route" => 65, "heavy-route" => 80,
            _ => 0,
        };
        if (length == 0)
        {
            GetTree().Quit(1);
            return;
        }
        m_captureX = take switch
        {
            "run" or "run-to-slash" => 142,
            "turn" => 384,
            _ => 292,
        };
        switch (take)
        {
            case "reverse": start(Move.Reverse); break;
            case "rise": start(Move.Rise); break;
            case "down": start(Move.Down); break;
        }
        for (var f = 0; f <= length + LEAD + 16; f++)
        {
            QueueRedraw();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            if (GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(output, $"frame-{f:D3}.png")) != Error.Ok)
            {
                GetTree().Quit(1);
                return;
            }
            if (f >= LEAD)
            {
                tick(cue(take, f - LEAD));
            }
        }
        GD.Print($"BASIC_CAPTURE_OK {take}");
        GetTree().Quit();
    }

    private static Keys cue(string take, int t) => take switch
    {
        "step" => new(Forward: t == 0), "backstep" => new(Back: t == 0), "turn" => new(Turn: t == 0),
        "run" => new(Forward: t < 41, Run: t < 41),
        "run-to-slash" => new(Forward: t < 42, Run: t < 42, Attack: t == 25 ? Attack.Quick : Attack.None),
        "slash" => new(Attack: t == 0 ? Attack.Quick : Attack.None),
        "quick-route" => new(Forward: t == 0, Attack: t is 15 or 35 ? Attack.Quick : Attack.None),
        "heavy-route" => new(Attack: t == 0 ? Attack.Quick : t is 13 or 30 ? Attack.Heavy : Attack.None),
        _ => new(),
    };

    public override void _Draw()
    {
        var pose = at(m_frame);
        var origin = new Vector2(m_capture ? m_captureX : 360 - m_camera, 404);
        DrawSetTransform(origin);
        DrawRect(new(-origin.X, -404, 768, 448), new Color("181519"));
        DrawRect(new(-origin.X, 0, 768, 44), new Color("242024"));
        DrawLine(new(-origin.X, 0), new(768 - origin.X, 0), new Color("4a3b3e"), 1, true);
        if (!m_capture)
        {
            for (var x = 64 * Mathf.CeilToInt(-origin.X / 64); x < 768 - origin.X; x += 64)
            {
                DrawLine(new(x, 2), new(x, 7), new Color("4a3b3e"), 1, true);
            }
        }
        var (head, shoulder, grip, free, elbow, freeElbow, leftKnee, rightKnee) = joints(pose);
        var axis = Vector2.FromAngle(Mathf.DegToRad(pose.Angle));
        var sweep = at(m_frame - 2.5f).Angle - pose.Angle;
        var visibility = m_move switch
        {
            Move.Slash => Glow(6, 9, 13, 16), Move.Reverse => Glow(2, 5, 8, 11) * .70f,
            Move.Rise => Glow(5, 8, 11, 15) * .80f, Move.Down => Glow(8, 11, 14, 18), _ => 0,
        };
        DrawSetTransformMatrix(new Transform2D(axis * pose.Reach, axis.Orthogonal(), origin + grip));
        this.drawReferenceSaber(Vector2.Zero, Vector2.Right, DIAMETER, sweep, visibility);
        DrawSetTransform(origin);

        leg(pose.Hip, rightKnee, pose.Right, pose.Face);
        leg(pose.Hip, leftKnee, pose.Left, pose.Face);
        limb(head, shoulder, pose.Hip, 14.4f);
        limb(shoulder, freeElbow, free, 11.5f);
        limb(shoulder, elbow, grip, 11.5f);
        DrawCircle(head, DIAMETER / 2, s_ink, true, -1, true);

        float Glow(float a, float b, float c, float d) => Mathf.SmoothStep(a, b, m_frame) * (1 - Mathf.SmoothStep(c, d, m_frame));
    }

    private static (Vector2 Head, Vector2 Shoulder, Vector2 Grip, Vector2 Free, Vector2 Elbow,
        Vector2 FreeElbow, Vector2 LeftKnee, Vector2 RightKnee) joints(Pose p)
    {
        var head = p.Hip + new Vector2(p.Lean, -105);
        var shoulder = p.Hip + new Vector2(p.Lean * .67f, -70);
        var grip = p.Hip + p.Grip;
        var free = p.Hip + p.Free;
        return (head, shoulder, grip, free,
            shoulder.Lerp(grip, .47f) + new Vector2(-p.Face * 8, 22),
            shoulder.Lerp(free, .52f) + new Vector2(-p.Face * 11, 15), Knee(p.Left), Knee(p.Right));

        Vector2 Knee(Vector2 sole)
        {
            var ankle = sole + new Vector2(0, -8.8f);
            var delta = ankle - p.Hip;
            var bend = MathF.Sqrt(MathF.Max(16, 63f * 63 - delta.LengthSquared() / 4));
            return p.Hip.Lerp(ankle, .5f) + new Vector2(delta.Y, -delta.X).Normalized() * (bend * p.Face);
        }
    }

    private void leg(Vector2 hip, Vector2 knee, Vector2 sole, float face)
    {
        var heel = sole + Vector2.Up * 6.4f;
        var toe = heel + new Vector2(7 * face, sole.Y * .16f);
        limb(hip, knee, heel + Vector2.Up * 2.4f, 12.1f);
        DrawLine(heel, toe, s_ink, 12.8f, true);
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
        DrawCircle(to, width / 2, s_ink, true, -1, true);
    }
}
