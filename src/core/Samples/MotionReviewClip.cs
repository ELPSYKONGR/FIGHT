namespace FlashManFight.Core.Samples;

public readonly record struct MotionLandmark(int Frame, string Name);

/// <summary>A read-only window into one actor of the take. Frame numbers are absolute and inclusive.</summary>
public sealed record MotionReviewClip(string ID, string Name, DuelActorTrack Track, int FirstFrame, int LastFrame,
    string Focus, IReadOnlyList<MotionLandmark> Landmarks)
{
    public int FrameCount => LastFrame - FirstFrame + 1;
    public int clampFrame(int frame) => Math.Clamp(frame, FirstFrame, LastFrame);
    public DuelPose sample(int frame) => Track.sample(clampFrame(frame) / (float)NeonDuelTake.FPS);

    // Two adjacent actions can share a recovery/entry pose. They never share a review record.
    public static IReadOnlyList<MotionReviewClip> All
    {
        get;
    } = Array.AsReadOnly<MotionReviewClip>(
    [
        new("cyan-jump-slam", "腾空下砸", NeonDuelTake.Cyan, 0, 69, "看起跳时后脚何时离地，落地时剑尖与双脚能否同时稳住。",
            [new(0, "起势"), new(19, "蹬地"), new(43, "最高点"), new(57, "下劈"), new(60, "落地"), new(69, "回收")]),
        new("cyan-low-thrust", "踏步低刺", NeonDuelTake.Cyan, 69, 87, "看后脚是否留在原地，以及前脚落定与伸剑的先后。",
            [new(69, "收身"), new(73, "压剑"), new(76, "踏出"), new(79, "伸剑"), new(87, "收剑")]),
        new("cyan-retreat", "撤步回护", NeonDuelTake.Cyan, 80, 98, "看前脚离地、髋部后移与末段落脚，剑是否跟手。",
            [new(80, "起步"), new(87, "收剑"), new(92, "腾挪"), new(96, "落脚"), new(98, "回护")]),
        new("red-brace", "沉身稳架", NeonDuelTake.Red, 0, 70, "双脚固定时，分清髋部后移和躯干下沉。",
            [new(0, "持架"), new(40, "前倾"), new(58, "后压"), new(60, "沉身"), new(70, "复位")]),
        new("red-low-guard", "低位格挡", NeonDuelTake.Red, 70, 84, "看前脚踏出与护剑下压，停姿时握点是否稳定。",
            [new(70, "预备"), new(73, "迈步"), new(79, "定架"), new(84, "卸力")]),
        new("red-counter-swing", "回身反挥", NeonDuelTake.Red, 84, 98, "看引剑、跨步与挥过后的余势。原片到此截断，没有完整收招。",
            [new(84, "起势"), new(88, "引剑"), new(93, "蓄势"), new(96, "反挥"), new(98, "余势")])
    ]);
}
