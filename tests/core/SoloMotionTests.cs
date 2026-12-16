using System.Numerics;
using FlashManFight.Core.Duel;
using FlashManFight.Core.Solo;

namespace FlashManFight.Core.Smoke;

internal static class SoloMotionTests
{
    public static void runAll()
    {
        try
        {
            SoloSequence.compose([MoveKind.Jump, MoveKind.Recover]);
            throw new InvalidOperationException("不应允许没有下沉的起跳");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("PASS 非法动作入口被拒绝");
        }
        var entrances = new HashSet<float>();
        foreach (var path in new[] { SoloSequence.forward(), SoloSequence.pivotFirst() })
        {
            var prev = path.sample(0);
            var maxStep = 0f;
            var maxSlip = 0f;
            var maxArcError = 0f;
            var rawArcError = 0f;
            var minSlack = float.MaxValue;
            for (var i = 1; i <= path.Duration * 4; i++)
            {
                var t = i / 4f;
                var pose = path.sample(t);
                var step = pose.points().Zip(prev.points(), Vector3.Distance).Max();
                maxStep = MathF.Max(step, maxStep);
                Check(step < .60f * StickRig.DIAMETER / 4, "关节跳变", t);
                CheckSide(pose.Right, prev.Right);
                CheckSide(pose.Left, prev.Left);
                var flight = path.Flights.FirstOrDefault(a => t > a.Start && t < a.End);
                if (flight != default)
                {
                    var error = Vector3.Distance(pose.Center, flight.target(t));
                    rawArcError = MathF.Max(rawArcError, Vector3.Distance(path.sample(t, false).Center, flight.target(t)));
                    maxArcError = MathF.Max(error, maxArcError);
                    Check(error < .001f && pose.Left.Sole.Y > 0 && pose.Right.Sole.Y > 0, "腾空轨迹", t);
                }
                else
                {
                    Check(MathF.Min(pose.Left.Sole.Y, pose.Right.Sole.Y) == 0, "地面支撑", t);
                }
                prev = pose;

                void CheckSide(BodySide side, BodySide last)
                {
                    Check(side.Sole.Y >= 0, "穿地", t);
                    if (side.Sole.Y == 0 && last.Sole.Y == 0)
                    {
                        var slip = Vector3.Distance(side.Sole, last.Sole);
                        maxSlip = MathF.Max(maxSlip, slip);
                        Check(slip < .001f, "滑步", t);
                    }
                    var slack = StickRig.THIGH + StickRig.SHIN - Vector3.Distance(side.Hip, side.Ankle);
                    minSlack = MathF.Min(slack, minSlack);
                    Check(slack >= 1, $"腿部余量 {slack}", t);
                    Check(Vector3.Distance(side.Shoulder, side.Wrist) <= 89.5f, "臂伸展", t);
                    Bone(side.Hip, side.Knee, StickRig.THIGH);
                    Bone(side.Knee, side.Ankle, StickRig.SHIN);
                    Bone(side.Shoulder, side.Elbow, StickRig.UPPER_ARM);
                    Bone(side.Elbow, side.Wrist, StickRig.FOREARM);
                }

                void Bone(Vector3 a, Vector3 b, float length)
                {
                    Check(MathF.Abs(Vector3.Distance(a, b) - length) < .001f, "骨长", t);
                }
            }
            Check(prev.points().Zip(path.sample(0).points(), Vector3.Distance).Max() < .001f, "闭环", path.Duration);
            Check(path.Spans.Select(s => s.Kind).Distinct().Count() == 6 && path.Flights.Count == 2, "动作覆盖", 0);
            Check(rawArcError > maxArcError + 1, "腾空校正对照", 0);
            var turn = path.Spans.First(s => s.Kind == MoveKind.Turn);
            entrances.Add(path.sample(turn.Start + 9).Pelvis.Y);
            foreach (var hold in path.Spans.Where(s => s.Kind == MoveKind.Recover))
            {
                var rest = path.sample(hold.End);
                Check((rest.Center.X - rest.Right.Sole.X) * (rest.Center.X - rest.Left.Sole.X) < 0, "静止平衡", hold.End);
            }
            foreach (var flight in path.Flights)
            {
                for (var frame = flight.Start + 1; frame < flight.End; frame++)
                {
                    var accel = path.sample(frame + 1).Center + path.sample(frame - 1).Center - 2 * path.sample(frame).Center;
                    Check((accel + Vector3.UnitY * Flight.GRAVITY).Length() < .001f, "腾空加速度", frame);
                }
            }
            var mid = path.sample(turn.Start + 19);
            Check(mid.Right.Knee.X > mid.Left.Knee.X, "转身中段双膝交叉", turn.Start + 19);
            var maxSeam = 0f;
            foreach (var span in path.Spans.Skip(1))
            {
                if (span.Kind == MoveKind.Land)
                {
                    continue;
                }
                var t = span.Start;
                var a = path.sample(t - .05f).points();
                var b = path.sample(t).points();
                var c = path.sample(t + .05f).points();
                for (var j = 0; j < b.Length; j++)
                {
                    maxSeam = MathF.Max(maxSeam, (a[j] - 2 * b[j] + c[j]).Length() / .05f);
                }
            }
            Check(maxSeam < 1, $"非冲击接缝速度差 {maxSeam}", 0);
            Console.WriteLine($"SOLO_OK frames={path.Duration} slip={maxSlip:F5} arc={rawArcError:F2}->{maxArcError:F5} slack={minSlack:F2} step={maxStep:F2} seam={maxSeam:F3} turnHeight={path.sample(turn.Start + 9).Pelvis.Y}");
        }

        Check(entrances.Count == 2, "不同前序动作应选择不同转身入口", 0);

        static void Check(bool isValid, string label, float t)
        {
            if (!isValid)
            {
                throw new InvalidOperationException($"单人动作 {label} @ {t:F2}");
            }
        }
    }
}
