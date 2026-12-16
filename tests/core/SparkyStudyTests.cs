using FlashManFight.Core.Solo;
using System.Numerics;

namespace FlashManFight.Core.Smoke;

internal static class SparkyStudyTests
{
    public static void runAll()
    {
        foreach (var isStandard in new[] { false, true })
        {
            var maxSlip = 0f;
            var maxStep = 0f;
            var headError = 0f;
            var prev = SparkyStudy.sample(0, isStandard);
            var size = SparkyStudy.dimensions(isStandard);
            for (var i = 0; i <= 196; i++)
            {
                var f = i * .25f;
                var frame = SparkyStudy.sample(f, isStandard);
                var p = frame.Pose;
                var isAir = f > 24 && f < 36;
                Check((p.Left.Sole.Y > 0 && p.Right.Sole.Y > 0) == isAir, "支撑时序");
                Check((p.Right.Sole.Y == 0) == (f <= 21 || f == 46 || f >= 48), "A 脚换步");
                Check((p.Left.Sole.Y == 0) == (f <= 8 || f is >= 14 and <= 24 || f >= 36), "B 脚换步");
                Check(frame.HeadError <= (isStandard ? 10 : .1f), "头部偏离标注");
                if (f == 28)
                {
                    Check(frame.Pan == 296 && MathF.Abs(p.Head.X + frame.Pan - 536) < .1f, "横移与头部投影");
                }
                CheckSide(p.Left, prev.Pose.Left);
                CheckSide(p.Right, prev.Pose.Right);
                var peak = p.points().Zip(prev.Pose.points(), (a, b) => Vector2.Distance(new(a.X, a.Y), new(b.X, b.Y))).Max();
                maxStep = MathF.Max(maxStep, peak);
                Check(float.IsFinite(peak) && peak < 24, $"关节跳变 {peak}");
                headError = MathF.Max(headError, frame.HeadError);
                prev = frame;

                void CheckSide(BodySide side, BodySide last)
                {
                    Check(side.Sole.Y >= 0 && side.Toe.Y >= 0, "穿地");
                    if (side.Sole.Y == 0 && last.Sole.Y == 0)
                    {
                        var slip = Vector3.Distance(last.Sole, side.Sole);
                        maxSlip = Math.Max(slip, maxSlip);
                        Check(slip < .001f, $"支撑滑移 {slip}");
                    }
                    Bone(side.Hip, side.Knee, size.Thigh);
                    Bone(side.Knee, side.Ankle, size.Shank);
                    Bone(side.Shoulder, side.Elbow, size.Upper);
                    Bone(side.Elbow, side.Wrist, size.Forearm);
                }

                void Bone(Vector3 a, Vector3 b, float length)
                {
                    Check(MathF.Abs(Vector3.Distance(a, b) - length) < .002f, "骨长");
                }

                void Check(bool isOK, string reason)
                {
                    if (!isOK)
                    {
                        throw new InvalidOperationException($"F{f + SparkyStudy.START} {reason}");
                    }
                }
            }
            Console.WriteLine($"SPARKY_OK standard={isStandard} maxSlip={maxSlip:F4} maxStep={maxStep:F2} headError={headError:F2}");
        }
    }
}
