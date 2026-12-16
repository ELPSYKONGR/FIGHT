using System.Numerics;
using static FlashManFight.Core.Solo.MoveKind;

namespace FlashManFight.Core.Solo;

internal sealed class MotionBuilder
{
    internal const int AIR_FRAMES = 42;
    private readonly List<MotionKey> m_keys = [];
    private readonly List<MotionSpan> m_spans = [];
    private int m_start;
    private int m_origin;
    private int m_yaw;
    private int Direction => m_yaw % 360 == 0 ? 1 : -1;

    internal MotionBuilder()
    {
        guard(0);
    }

    internal SoloSequence finish()
    {
        if (m_spans.Count == 0 || m_spans[^1].Kind != Recover || m_origin != 0 || m_yaw % 360 != 0)
        {
            throw new ArgumentException("路线必须回到初始位置、朝向和架势");
        }
        return new([.. m_keys], [.. m_spans]);
    }

    internal void append(MoveKind move)
    {
        var last = m_spans.Count == 0 ? Recover : m_spans[^1].Kind;
        switch (move)
        {
            case Move when last is Recover or Move:
                step(0, 66);
                step(30, 66);
                break;
            case Sink when last is Recover or Move:
                key(10, -7, 94, 16, 40, 0, -40, 0, new(58, 131, 12), new(1, 144, 24), -18, 6);
                key(24, 5, 71, 39, 40, 0, -40, 0, new(-36, 43, 12), new(-91, -59, 18), 20, 10);
                break;
            case Jump when last == Sink:
                jump();
                break;
            case Land when last == Jump:
                key(6, 4, 82, 25, 40, 0, -40, 0, new(60, 103, 8), new(-80, -58, 16), 16, 5);
                key(13, 15, 66, 38, 40, 0, -40, 0, new(10, 55, 16), new(-101, -69, 25), 24, 10);
                key(25, 8, 84, 22, 40, 0, -40, 0, new(42, 114, 16), new(-62, 17, 22), -8, 5);
                break;
            case Turn when last is Sink or Land or Move:
                turn();
                break;
            case Recover when last is Turn or Land or Sink:
                key(13, -6, 103, 10, 40, 0, -40, 0, new(50, 146, 10), new(-15, 112, 18), -14, -3);
                guard(29);
                guard(41);
                break;
            default:
                throw new ArgumentException($"动作不可衔接 {last} → {move}");
        }
        m_spans.Add(new(move, m_start, m_keys[^1].Frame));
        m_start = m_keys[^1].Frame;
    }

    internal int Frame => m_start;

    // 分支试验保留单程的实际朝向和位移，不补一段折返。
    internal SoloSequence finishOnce() => new([.. m_keys], [.. m_spans]);

    internal void holdPreparation()
    {
        m_start += 6;
        m_keys.Add(new(m_start, m_keys[^1].Value));
        m_spans[^1] = m_spans[^1] with
        {
            End = m_start
        };
    }

    internal void react(bool isUnbalanced)
    {
        // 同一次扰动。站得住时收回躯干，失衡时向前补半步再把后脚跟上。
        // 在分岔处共用端点和零切线，避免后一段插值提前改变受扰姿态。
        key(6, 12, 74, 46, 40, 0, -40, 0, new(9, 52, 29), new(-74, -34, 34), 24, 11);
        m_keys.Add(new(m_start + 7, m_keys[^1].Value));
        if (isUnbalanced)
        {
            key(15, 35, 79, 49, 76, 21, -40, 0, new(77, 103, 34), new(-54, -32, 41), 16, 9);
            key(23, 59, 72, 38, 106, 0, -40, 0, new(88, 117, 18), new(-41, -19, 30), 9, 8);
            key(32, 75, 89, 22, 106, 0, 4, 20, new(68, 115, 12), new(-20, 39, 29), -5, 5);
            m_origin += Direction * 66;
            key(41, 6, 94, 17, 40, 0, -40, 0, new(50, 114, 12), new(-12, 66, 13), -4, 3);
        }
        else
        {
            key(17, 14, 77, 28, 40, 0, -40, 0, new(64, 96, 26), new(-42, 9, 32), 8, 4);
        }
        m_start = m_keys[^1].Frame;
        m_spans[^1] = m_spans[^1] with
        {
            End = m_start
        };
    }

    private void guard(int t) =>
        key(t, 0, 110, 7, 40, 0, -40, 0, new(59, 128, 10), new(-29, 115, 18), 0, 2);

    private void step(int t, int advance)
    {
        key(t + 6, 7, 91, 23, 57, 15, -40, 0, new(-27, 77, 12), new(36, 126, 8), 18, 6);
        key(t + 13, 32, 90, 27, 40 + advance, 0, -40, 0, new(-58, 8, 16), new(54, 138, 12), 20, 8);
        key(t + 21, 56, 105, 17, 40 + advance, 0, -5, 27, new(7, 106, 12), new(4, 111, 8), -5, 4);
        m_origin += Direction * advance;
        key(t + 30, 0, 100, 14, 40, 0, -40, 0, new(41, 119, 9), new(-28, 89, 14), -12, 3);
    }

    private void jump()
    {
        // 两脚离地后，姿态只定义身体内部的相对运动，整体平移由重心轨迹决定。
        const int TAKEOFF = 16;
        key(6, 3, 66, 43, 40, 0, -40, 0, new(-65, -15, 14), new(-104, -83, 12), 22, 9);
        key(TAKEOFF, 17, 117, 14, 40, 0, -40, 12, new(54, 106, 12), new(23, 96, 12), -12, -4);
        key(24, 42, 114, 6, 97, 37, -26, 41, new(113, 151, 14), new(54, 149, 32), -24, -6);
        key(35, 76, 111, 9, 131, 78, 13, 46, new(108, 142, 12), new(-89, -39, 16), -12, 3);
        key(46, 103, 113, 17, 177, 47, 29, 34, new(73, 120, 6), new(-99, -67, 12), 4, 6);
        m_origin += Direction * 144;
        key(TAKEOFF + AIR_FRAMES, -12, 115, 13, 40, 0, -40, 17, new(58, 116, 14), new(-66, -37, 17), 8, 2);
    }

    private void turn()
    {
        // 肩带先转，骨盆随后。双脚分次提起，前后脚与解剖左右分开。
        var entrance = m_keys.Count;
        key(9, -4, 92, 15, 40, 10, -40, 0, new(60, 131, 10), new(-33, 64, 24), 29, 4, 10);
        key(9, 0, 79, 30, 40, 10, -40, 0, new(13, 92, 13), new(-67, -11, 22), 26, 8, 10);
        key(9, -5, 101, 11, 40, 10, -40, 0, new(38, 111, 9), new(-6, 92, 24), 15, 3, 10);
        key(19, -10, 113, 5, 40, 0, -40, 0, new(72, 112, 64), new(49, 96, 83), 21, -4, 79);
        matchEntrance(entrance);
        key(31, -13, 97, 18, 40, 0, -40, 12, new(-60, -8, 13), new(76, 110, 12), 8, 5, 160);
        m_yaw = 180 - m_yaw;
        key(41, 9, 83, 27, 40, 0, -40, 0, new(56, 102, 10), new(-58, 26, 20), -9, 6);
    }

    // 在相同支撑条件下，比较进入、离开候选帧时全身各点的速度变化。
    private void matchEntrance(int first)
    {
        var previous = m_keys[first - 2];
        var start = m_keys[first - 1];
        var next = m_keys[^1];
        var a = SoloPose.solve(previous.Value).points();
        var b = SoloPose.solve(start.Value).points();
        var d = SoloPose.solve(next.Value).points();
        var count = m_keys.Count - first - 1;
        var best = m_keys.GetRange(first, count).MinBy(Cost);
        m_keys.RemoveRange(first, count);
        m_keys.Insert(first, best);

        float Cost(MotionKey candidate)
        {
            var c = SoloPose.solve(candidate.Value).points();
            var cost = 0f;
            for (var i = 0; i < c.Length; i++)
            {
                var before = (b[i] - a[i]) / (start.Frame - previous.Frame);
                var into = (c[i] - b[i]) / (candidate.Frame - start.Frame);
                var after = (d[i] - c[i]) / (next.Frame - candidate.Frame);
                cost += Vector3.DistanceSquared(before, into) + Vector3.DistanceSquared(into, after);
            }
            return cost;
        }
    }

    // 相对站位、髋高、前倾、两脚锚点、上臂/前臂/外展角、肩髋扭转、脊柱弯曲和偏航。
    private void key(int frame, int x, int height, int lean, int front, int frontLift, int rear, int rearLift,
        Vector3 lead, Vector3 follow, int twist, int bend, int yaw = 0)
    {
        var d = Direction;
        var right = d > 0;
        m_keys.Add(new(m_start + frame, new(
            new(m_origin + d * x, lean, m_yaw + d * yaw),
            new(twist * d, bend, lean * .56f),
            new(height, right ? frontLift : rearLift, right ? rearLift : frontLift),
            new(m_origin + d * (right ? front : rear), m_origin + d * (right ? rear : front), 0),
            right ? lead : follow, right ? follow : lead)));
    }
}
