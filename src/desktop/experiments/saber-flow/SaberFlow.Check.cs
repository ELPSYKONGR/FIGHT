using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class SaberFlow
{
    /// <summary>
    /// 物理合理性检查（四分之一帧采样）：肢长不被拉伸、脚不穿地不滑步、始终有支撑脚、
    /// 静止段质心落在两脚之间、剑不入地不穿头身、片段交接与循环无跳变，并统计速度峰值。
    /// </summary>
    private static bool check()
    {
        var errors = new List<string>(s_buildErrors);
        var samples = 0;
        float minLeg = float.MaxValue, minArm = float.MaxValue, peakTip = 0, peakHand = 0, peakJoint = 0;
        var previous = sample(0);
        var previousRig = solve(previous);
        for (var t = 0f; t <= s_curve.End; t += .25f)
        {
            var p = sample(t);
            var r = solve(p);
            var span = spanAt(t);
            samples++;

            foreach (var (hip, sole) in new[] { (r.Hip, r.FrontSole), (r.Hip, r.RearSole) })
            {
                var slack = THIGH + SHIN - hip.DistanceTo(sole + s_ankle);
                minLeg = MathF.Min(minLeg, slack);
                Verify(slack >= 1, "leg overstretched", t);
            }
            foreach (var hand in new[] { r.Grip, r.LeftHand })
            {
                var slack = UPPER_ARM + FOREARM - r.Shoulder.DistanceTo(hand);
                minArm = MathF.Min(minArm, slack);
                Verify(slack >= .5f, "arm overstretched", t);
            }

            Verify(p.Front.Y >= -.001f && p.Rear.Y >= -.001f, "sole below ground", t);
            Verify(MathF.Min(p.Front.Y, p.Rear.Y) < .001f, "no supporting foot", t);
            Verify(!Slides(previous.Front, p.Front) && !Slides(previous.Rear, p.Rear), "planted foot slides", t);
            if (span.Hold)
            {
                var mass = r.MassX;
                Verify(mass > MathF.Min(p.Front.X, p.Rear.X) && mass < MathF.Max(p.Front.X, p.Rear.X), "hold off balance", t);
            }

            Verify(MathF.Max(r.Tip.Y, r.Emitter.Y) < -2.2f, "blade hits ground", t);
            if (!p.Back)
            {
                Verify(r.Head.DistanceTo(Geometry2D.GetClosestPointToSegment(r.Head, r.Emitter, r.Tip)) > DIAMETER / 2 + 2.2f,
                    "blade crosses head", t);
                for (var i = 0; i <= 8; i++)
                {
                    var point = r.Shoulder.Lerp(r.Hip, i / 8f);
                    Verify(point.DistanceTo(Geometry2D.GetClosestPointToSegment(point, r.Emitter, r.Tip)) > 9.4f,
                        "blade crosses torso", t);
                }
            }

            // 每帧位移（px/帧）：剑尖可以很快，身体关节不能瞬移。
            if (t > 0)
            {
                peakTip = MathF.Max(peakTip, 4 * r.Tip.DistanceTo(previousRig.Tip));
                peakHand = MathF.Max(peakHand, 4 * r.Grip.DistanceTo(previousRig.Grip));
                foreach (var (a, b) in new[] { (r.Head, previousRig.Head), (r.Hip, previousRig.Hip),
                    (r.FrontKnee, previousRig.FrontKnee), (r.RearKnee, previousRig.RearKnee),
                    (r.RightElbow, previousRig.RightElbow), (r.LeftElbow, previousRig.LeftElbow), (r.LeftHand, previousRig.LeftHand) })
                {
                    peakJoint = MathF.Max(peakJoint, 4 * a.DistanceTo(b));
                }
            }
            previous = p;
            previousRig = r;
        }
        Verify(peakJoint < .6f * DIAMETER, $"joint pops {peakJoint:F1} px/frame");
        var head = s_curve.at(0);
        var tail = s_curve.at(s_curve.End);
        Verify(same(head, tail with
        {
            Angle = tail.Angle - 360 * MathF.Round((tail.Angle - head.Angle) / 360)
        }), "loop seam");

        foreach (var error in errors)
        {
            GD.PushError(error);
        }
        if (errors.Count == 0)
        {
            GD.Print($"FLOW_CHECK_OK samples={samples} clips={s_flow.Length} frames={s_curve.End} " +
                $"legSlack>={minLeg:F1}px armSlack>={minArm:F1}px peakTip={peakTip / DIAMETER:F2}D/f " +
                $"peakGrip={peakHand / DIAMETER:F2}D/f peakJoint={peakJoint / DIAMETER:F2}D/f");
            foreach (var (name, start, end, isHold) in s_spans)
            {
                GD.Print($"FLOW_SPAN {name,-8} F{start:D3}-F{end:D3} {(end - start) / 60f:F2}s{(isHold ? " hold" : "")}");
            }
        }
        return errors.Count == 0;

        void Verify(bool condition, string label, float time = -1)
        {
            if (!condition && !errors.Any(e => e.StartsWith(label, StringComparison.Ordinal)))
            {
                errors.Add(time < 0 ? label : $"{label} @ F{time:F2} ({spanAt(time).Name} F{time - spanAt(time).Start:F2})");
            }
        }
        static bool Slides(Vector2 a, Vector2 b) => a.Y < .001f && b.Y < .001f && MathF.Abs(a.X - b.X) > .001f;
    }
}
