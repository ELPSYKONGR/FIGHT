using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class BasicMotion
{
    private static bool check()
    {
        var errors = new HashSet<string>();
        var samples = 0;
        var tracks = new (string Name, Track Curve)[] { ("step", s_step), ("back", s_back), ("turn", s_turn),
            ("run-start", s_startRun), ("run-stride", s_strideTrack), ("brake-right", s_stopRight), ("brake-left", s_stopLeft),
            ("slash", s_slash), ("slash-recover", s_slashRecovery), ("reverse", s_reverse),
            ("rise", s_rise), ("rise-recover", s_highRecovery), ("down", s_down) };
        foreach (var (name, curve) in tracks)
        {
            var last = curve.at(0);
            for (var t = 0f; t <= curve.End; t += .25f)
            {
                var p = curve.at(t);
                samples++;
                Verify(p.Left.Y <= .001f && p.Right.Y <= .001f, $"{name}: sole below ground", t);
                Verify(!Slides(last.Left, p.Left) && !Slides(last.Right, p.Right), $"{name}: slide", t);
                if (!name.StartsWith("run") && !name.StartsWith("brake"))
                {
                    Verify(MathF.Abs(MathF.Max(p.Left.Y, p.Right.Y)) < .001f, $"{name}: lost support", t);
                }
                var (head, shoulder, grip, _, _, _, _, _) = joints(p);
                var axis = Vector2.FromAngle(Mathf.DegToRad(p.Angle)) * p.Reach;
                var emitter = grip + axis * (.62f * DIAMETER);
                var tip = grip + axis * (2.43f * DIAMETER);
                Verify(MathF.Max(tip.Y, emitter.Y) < -2.2f, $"{name}: blade hits ground", t);
                Verify(head.DistanceTo(Geometry2D.GetClosestPointToSegment(head, emitter, tip)) > DIAMETER / 2 + 2.2f,
                    $"{name}: blade crosses head", t);
                for (var i = 0; i <= 8; i++)
                {
                    var point = shoulder.Lerp(p.Hip, i / 8f);
                    Verify(point.DistanceTo(Geometry2D.GetClosestPointToSegment(point, emitter, tip)) > 9.4f,
                        $"{name}: blade crosses torso", t);
                }
                last = p;
            }
        }
        Verify(s_slash.at(s_slash.End) == s_reverse.at(0) && s_slash.at(s_slash.End) == s_rise.at(0), "different left side joint");
        Verify(s_rise.at(s_rise.End) == s_down.at(0), "different high joint");
        Verify(s_step.at(s_step.End) == s_slash.at(0).shift(50), "step to slash gap");
        Verify(s_stopRight.at(s_stopRight.End) == s_slash.at(0).shift(48) &&
            s_stopLeft.at(s_stopLeft.End) == s_slash.at(0).shift(48), "stop to slash gap");
        Verify(s_startRun.at(s_startRun.End) == s_strideTrack.at(0).shift(55), "start to run gap");
        Verify(s_strideTrack.at(s_strideTrack.End) == s_strideTrack.at(0).swapFeet().shift(82), "run loop gap");

        Route("slash", [Move.Slash, Move.SlashRecover, Move.Ready]);
        Route("quick-route", [Move.Step, Move.Slash, Move.Reverse, Move.Ready]);
        Route("heavy-route", [Move.Slash, Move.Rise, Move.Down, Move.Ready]);
        Route("rise-only", [Move.Slash, Move.Rise, Move.RiseRecover, Move.Ready]);
        Route("run", [Move.RunStart, Move.RunStride, Move.RunStop, Move.Ready]);
        Route("run-to-slash", [Move.RunStart, Move.RunStride, Move.RunStop, Move.Slash, Move.SlashRecover, Move.Ready]);
        Route("turn", [Move.Turn, Move.Ready]);
        Route("step", [Move.Step, Move.Ready]);
        Route("backstep", [Move.Back, Move.Ready]);
        foreach (var error in errors)
        {
            GD.PushError(error);
        }
        if (errors.Count == 0)
        {
            GD.Print($"BASIC_CHECK_OK {samples} quarter-frame samples; 9 input routes");
        }
        return errors.Count == 0;

        void Route(string take, Move[] expected)
        {
            var probe = new BasicMotion();
            var states = new List<Move>();
            for (var t = 0; t < 130; t++)
            {
                var input = take == "rise-only" ? new Keys(Attack: t == 0 ? Attack.Quick : t == 13 ? Attack.Heavy : Attack.None) : cue(take, t);
                var before = probe.at(probe.m_frame + 1);
                probe.tick(input);
                if (states.Count == 0 || states[^1] != probe.m_move)
                {
                    states.Add(probe.m_move);
                }
                if (probe.m_frame != 0)
                {
                    continue;
                }
                var after = probe.at(0);
                var angle = Mathf.PosMod(before.Angle - after.Angle + 180, 360) - 180;
                Verify((before with { Angle = 0 }) == (after with { Angle = 0 }) && MathF.Abs(angle) < .001f, $"{take}: seam jump", t);
            }
            Verify(states.SequenceEqual(expected), $"{take}: {string.Join(", ", states)}");
            probe.Free();
        }

        void Verify(bool condition, string label, float time = -1)
        {
            if (!condition && !errors.Any(e => e.StartsWith(label, StringComparison.Ordinal)))
            {
                errors.Add(time < 0 ? label : $"{label} @ {time:F2}");
            }
        }
        static bool Slides(Vector2 a, Vector2 b) => a.Y == 0 && b.Y == 0 && MathF.Abs(a.X - b.X) > .001f;
    }
}
