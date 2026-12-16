using System.Numerics;
using FlashManFight.Core.Duel;
using FlashManFight.Core.Solo;
using static FlashManFight.Core.Solo.ActionPhase;
using static FlashManFight.Core.Solo.ActionSignal;
using static FlashManFight.Core.Solo.MoveKind;

namespace FlashManFight.Core.Smoke;

internal static class ActionFlowTests
{
    public static void runAll()
    {
        var flow = new ActionFlow();
        check(flow.apply(Disturb) && flow.Current == null && flow.apply(Regain) && flow.apply(Settle), "静止时受扰");
        check(!flow.apply(Release) && !flow.request(Land), "不能空放或主动要求落地");
        check(flow.request(Jump) && flow.Phase == Preparing, "产生意图");
        check(!flow.apply(Release) && !flow.request(Jump), "不能跳过预备或重复请求");
        check(flow.apply(Cancel) && flow.Result == ActionResult.Cancelled, "预备中主动取消");
        check(!flow.apply(Execute) && flow.apply(Settle) && flow.Phase == Ready, "取消后收势");

        check(flow.request(Jump) && flow.apply(Execute) && flow.request(Turn), "执行中改变意图");
        check(flow.Result == ActionResult.Redirected && flow.Pending == Turn && flow.Current == Jump, "原意图与后继分开");
        check(flow.apply(Settle) && flow.Current == Turn && flow.Pending == null && flow.Phase == Preparing, "恢复后重新预备");
        check(flow.apply(Execute) && flow.apply(Release) && !flow.apply(Release), "只释放一次");
        check(!flow.apply(Cancel) && flow.apply(Finish) && flow.Result == ActionResult.Completed, "正常完成");
        check(flow.apply(Settle) && flow.Phase == Ready, "恢复后可复用");

        check(flow.request(Jump) && flow.apply(Execute) && flow.apply(Disturb), "执行中受干扰");
        check(flow.Phase == Interrupted && !flow.HasReleased && !flow.apply(Settle), "不能直接站稳");
        check(flow.apply(LoseBalance) && flow.Phase == Unbalanced && flow.Result == ActionResult.Interrupted, "保留失衡诱因");
        check(!flow.request(Move) && !flow.apply(Release) && flow.apply(Regain) && flow.apply(Settle), "重新建立支撑才恢复");
        check(flow.request(Move) && flow.apply(LoseBalance) && flow.Result == ActionResult.LostBalance, "自身失衡");
        check(flow.apply(Regain) && flow.apply(Settle), "失衡后恢复");
        check(flow.request(Jump) && flow.apply(Execute) && flow.apply(Release), "离地");
        check(!flow.apply(Cancel) && !flow.apply(Finish) && flow.request(Turn), "腾空不能取消或完成，可以排队");
        check(flow.apply(Disturb) && flow.HasReleased && flow.Pending == null, "外力清除旧计划，不能撤销释放");
        check(!flow.apply(Regain) && flow.apply(TouchDown) && flow.apply(Regain) && flow.apply(Settle), "空中干扰必须先落地");
        check(flow.Phase == Ready && flow.Current == null, "无残留意图");
        check(flow.request(Jump) && flow.apply(Execute) && flow.apply(Release) && flow.request(Turn), "离地后改意图");
        check(flow.apply(TouchDown) && !flow.apply(TouchDown) && flow.apply(Finish), "只落地一次");
        check(flow.Result == ActionResult.Completed && flow.apply(Settle) && flow.Current == Turn && !flow.HasReleased, "新动作释放标记重置");
        check(flow.apply(Cancel) && flow.request(Move) && flow.request(Jump) && !flow.request(Jump), "收势时只保留最新后继");
        check(flow.apply(Disturb) && flow.Pending == null && flow.Result == ActionResult.Cancelled, "收势再受扰不改写原结果");
        check(flow.apply(Regain) && flow.apply(Settle) && flow.Phase == Ready, "清空旧计划");
        checkPreviews();
        Console.WriteLine("ACTION_FLOW_OK 状态分支与恢复");
    }

    private static void checkPreviews()
    {
        var baseline = new ActionPreview(ActionExample.Normal).Path;
        var disturbed = new ActionPreview(ActionExample.Disturbed).Path;
        foreach (var example in Enum.GetValues<ActionExample>())
        {
            var preview = new ActionPreview(example);
            var path = preview.Path;
            var marks = preview.Marks;
            check(marks[^1].Phase == Ready && marks[^1].Frame == path.Duration, "完整收势");
            var isJump = example is ActionExample.Normal or ActionExample.Queued;
            check(path.Flights.Count == (isJump ? 1 : 0), "释放次数");
            check(marks.Any(m => m.Phase == Unbalanced) == (example == ActionExample.Stumble), "失衡分支");
            check(marks.Any(m => m.Current == Turn) == (example is ActionExample.Redirected or ActionExample.Queued), "意图切换");
            var previous = path.sample(0);
            for (var i = 1; i <= path.Duration * 4; i++)
            {
                var t = i / 4f;
                var pose = path.sample(t);
                if (example == ActionExample.Stumble && t <= 37)
                {
                    check(pose == disturbed.sample(t), $"失衡前的扰动应相同 F{t}");
                }
                if (t <= 30 || example == ActionExample.Queued && t <= baseline.Duration)
                {
                    check(pose == baseline.sample(t), $"后续选择不能改写前段 {example} F{t}");
                }
                var step = pose.points().Zip(previous.points(), Vector3.Distance).Max();
                check(step < .60f * StickRig.DIAMETER / 4, $"关节跳变 {example} F{t} {step}");
                var isFlying = path.Flights.Any(f => t > f.Start && t < f.End);
                var floor = MathF.Min(pose.Left.Sole.Y, pose.Right.Sole.Y);
                check(isFlying ? floor > 0 : floor == 0, $"脚底支撑 {example} F{t}");
                foreach (var (side, last) in new[] { (pose.Left, previous.Left), (pose.Right, previous.Right) })
                {
                    check(MathF.Abs(Vector3.Distance(side.Hip, side.Knee) - StickRig.THIGH) < .01f, $"腿长 {example} F{t}");
                    if (side.Sole.Y == 0 && last.Sole.Y == 0)
                    {
                        check(Vector3.Distance(side.Sole, last.Sole) < .001f, $"脚滑 {example} F{t}");
                    }
                }
                previous = pose;
            }
            Console.WriteLine($"分支 {example} {path.Duration} 帧");
        }
    }

    private static void check(bool isValid, string label)
    {
        if (!isValid)
        {
            throw new InvalidOperationException(label);
        }
    }
}
