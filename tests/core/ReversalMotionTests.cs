using System.Numerics;
using FlashManFight.Core.Solo;

namespace FlashManFight.Core.Smoke;

internal static class ReversalMotionTests
{
    public static void runAll()
    {
        var prev = ReversalMotion.sample(0);
        var largestStep = 0f;
        var slide = 0f;
        for (var i = 1; i <= ReversalMotion.LAST_FRAME * 4; i++)
        {
            var frame = i * .25f;
            var pose = ReversalMotion.sample(frame);
            var step = pose.points().Zip(prev.points(), Vector3.Distance).Max();
            largestStep = MathF.Max(largestStep, step);
            Check(float.IsFinite(step) && step < 11, frame, $"关节位移 {step:F2}");
            CheckSide(pose.Right, prev.Right, frame);
            CheckSide(pose.Left, prev.Left, frame);
            if (frame <= 30)
            {
                Check(pose.Left.Sole.Y == 0, frame, "转身到蹬离前保持支撑");
            }
            prev = pose;
        }
        var compressed = ReversalMotion.sample(0);
        var tall = ReversalMotion.sample(12.5f);
        var leaning = ReversalMotion.sample(17.5f);
        var stride = ReversalMotion.sample(33f);
        Check(tall.Head.Y - compressed.Head.Y > 35, 12.5f, "收步后站高");
        Check(leaning.Head.X < leaning.Pelvis.X - 15 && leaning.Left.Sole.Y == 0, 17.5f, "头肩先转，支撑脚仍在原处");
        Check(stride.Right.Sole.Y == 0 && stride.Left.Sole.Y > 0, 33, "反向第一步落地");
        Check(slide < .001f, 33, "支撑脚锁定");
        Console.WriteLine($"REVERSAL_OK samples={ReversalMotion.LAST_FRAME * 4 + 1} slip={slide:F5} peak={largestStep:F2}");

        void CheckSide(BodySide side, BodySide last, float frame)
        {
            Check(side.Sole.Y >= 0 && side.Toe.Y >= 0, frame, "穿地");
            if (side.Sole.Y == 0 && last.Sole.Y == 0)
            {
                slide = MathF.Max(slide, MathF.Max(Vector3.Distance(side.Sole, last.Sole), Vector3.Distance(side.Toe, last.Toe)));
            }
            Check(MathF.Abs(Vector3.Distance(side.Hip, side.Knee) - 73) < .002f, frame, "大腿骨长");
            Check(MathF.Abs(Vector3.Distance(side.Knee, side.Ankle) - 76) < .002f, frame, "小腿骨长");
            Check(MathF.Abs(Vector3.Distance(side.Shoulder, side.Elbow) - 55) < .002f, frame, "上臂骨长");
            Check(MathF.Abs(Vector3.Distance(side.Elbow, side.Wrist) - 52) < .002f, frame, "前臂骨长");
        }

        static void Check(bool isOK, float frame, string reason)
        {
            if (!isOK)
            {
                throw new InvalidOperationException($"反向复现 F{frame:F2} {reason}");
            }
        }
    }
}
