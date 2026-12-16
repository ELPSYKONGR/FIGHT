namespace FlashManFight.Core.Solo;

public enum ActionPhase
{
    Ready, Preparing, Executing, Released, Interrupted, Unbalanced, Recovering
}

public enum ActionResult
{
    None, Completed, Cancelled, Redirected, Interrupted, LostBalance
}

public enum ActionSignal
{
    Execute, Release, TouchDown, Finish, Cancel, Disturb, LoseBalance, Regain, Settle
}

// 每人一个实例。姿态轨道报告实际事件，状态机不以经过时间推定已接地。
public sealed class ActionFlow
{
    public ActionPhase Phase
    {
        get; private set;
    }
    public ActionResult Result
    {
        get; private set;
    }
    public MoveKind? Current
    {
        get; private set;
    }
    public MoveKind? Pending
    {
        get; private set;
    }
    public bool HasReleased
    {
        get; private set;
    }
    public bool IsAirborne
    {
        get; private set;
    }

    private bool CanWithdraw => Phase is ActionPhase.Preparing or ActionPhase.Executing;

    public bool request(MoveKind intent)
    {
        if (intent is not (MoveKind.Move or MoveKind.Jump or MoveKind.Turn)
            || Phase is ActionPhase.Interrupted or ActionPhase.Unbalanced || intent == Pending)
        {
            return false;
        }
        if (Phase == ActionPhase.Ready)
        {
            Current = intent;
            Result = ActionResult.None;
            Phase = ActionPhase.Preparing;
            return true;
        }
        if (CanWithdraw)
        {
            if (Current == intent)
            {
                return false;
            }
            Result = ActionResult.Redirected;
            Phase = ActionPhase.Recovering;
        }
        // 已经释放的动作保留结果。收势前只保留最后一个后继请求。
        Pending = intent;
        return true;
    }

    public bool apply(ActionSignal signal)
    {
        switch (signal)
        {
            case ActionSignal.Execute when Phase == ActionPhase.Preparing:
                Phase = ActionPhase.Executing;
                break;
            case ActionSignal.Release when Phase == ActionPhase.Executing:
                Phase = ActionPhase.Released;
                HasReleased = true;
                IsAirborne = Current == MoveKind.Jump;
                break;
            case ActionSignal.TouchDown when IsAirborne:
                IsAirborne = false;
                break;
            case ActionSignal.Finish when Phase == ActionPhase.Released && !IsAirborne:
                Result = ActionResult.Completed;
                Phase = ActionPhase.Recovering;
                break;
            case ActionSignal.Cancel when CanWithdraw:
                Result = ActionResult.Cancelled;
                Phase = ActionPhase.Recovering;
                break;
            case ActionSignal.Disturb when Phase is not (ActionPhase.Interrupted or ActionPhase.Unbalanced):
                Pending = null;
                if (Phase != ActionPhase.Recovering)
                {
                    Result = ActionResult.Interrupted;
                }
                Phase = ActionPhase.Interrupted;
                break;
            case ActionSignal.LoseBalance when Phase != ActionPhase.Unbalanced:
                Pending = null;
                if (Phase is not (ActionPhase.Interrupted or ActionPhase.Recovering))
                {
                    Result = ActionResult.LostBalance;
                }
                Phase = ActionPhase.Unbalanced;
                break;
            case ActionSignal.Regain when !IsAirborne && Phase is ActionPhase.Interrupted or ActionPhase.Unbalanced:
                Phase = ActionPhase.Recovering;
                break;
            case ActionSignal.Settle when Phase == ActionPhase.Recovering:
                var next = Pending;
                Pending = null;
                Current = null;
                HasReleased = false;
                Phase = ActionPhase.Ready;
                if (next.HasValue)
                {
                    return request(next.Value);
                }
                break;
            default:
                return false;
        }
        return true;
    }
}
