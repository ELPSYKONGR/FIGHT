using static FlashManFight.Core.Solo.ActionSignal;
using static FlashManFight.Core.Solo.MoveKind;

namespace FlashManFight.Core.Solo;

public enum ActionExample
{
    Normal, Cancelled, Disturbed, Stumble, Redirected, Queued
}

public readonly record struct ActionMark(int Frame, ActionPhase Phase, ActionResult Result,
    MoveKind? Current, MoveKind? Pending, bool HasReleased, bool IsAirborne);

// 给同一段起跳预备输入不同事件，记录动作轨道和状态沿时间的对应关系。
public sealed class ActionPreview
{
    public SoloSequence Path
    {
        get;
    }
    public IReadOnlyList<ActionMark> Marks
    {
        get;
    }

    public ActionPreview(ActionExample example)
    {
        var motion = new MotionBuilder();
        var flow = new ActionFlow();
        var marks = new List<ActionMark>();
        void Record(int frame, bool isAccepted)
        {
            if (!isAccepted || (marks.Count > 0 && frame < marks[^1].Frame))
            {
                throw new InvalidOperationException($"分支事件顺序无效 {example} @ {frame}");
            }
            marks.Add(new(frame, flow.Phase, flow.Result, flow.Current, flow.Pending, flow.HasReleased, flow.IsAirborne));
        }

        Record(0, flow.request(Jump));
        motion.append(Sink);
        Record(motion.Frame, flow.apply(Execute));
        motion.holdPreparation();
        var decision = motion.Frame;
        switch (example)
        {
            case ActionExample.Normal:
            case ActionExample.Queued:
                break;
            case ActionExample.Cancelled:
                Record(decision, flow.apply(Cancel));
                break;
            case ActionExample.Disturbed:
            case ActionExample.Stumble:
                Record(decision, flow.apply(Disturb));
                break;
            case ActionExample.Redirected:
                Record(decision, flow.request(Turn));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(example));
        }

        if (flow.Phase == ActionPhase.Executing)
        {
            motion.append(Jump);
            var takeoff = motion.Frame - MotionBuilder.AIR_FRAMES;
            Record(takeoff, flow.apply(Release));
            if (example == ActionExample.Queued)
            {
                Record(takeoff + MotionBuilder.AIR_FRAMES / 2, flow.request(Turn));
            }
            Record(motion.Frame, flow.apply(TouchDown));
            motion.append(Land);
            Record(motion.Frame, flow.apply(Finish));
        }
        else if (flow.Phase == ActionPhase.Interrupted)
        {
            if (example == ActionExample.Stumble)
            {
                Record(decision + 7, flow.apply(LoseBalance));
            }
            motion.react(flow.Phase == ActionPhase.Unbalanced);
            Record(motion.Frame, flow.apply(Regain));
        }
        motion.append(Recover);
        Record(motion.Frame, flow.apply(Settle));

        if (flow.Current == Turn)
        {
            motion.append(Sink);
            Record(motion.Frame, flow.apply(Execute));
            motion.append(Turn);
            Record(motion.Frame, flow.apply(Release));
            Record(motion.Frame, flow.apply(Finish));
            motion.append(Recover);
            Record(motion.Frame, flow.apply(Settle));
        }
        Path = motion.finishOnce();
        Marks = marks.AsReadOnly();
    }
}
