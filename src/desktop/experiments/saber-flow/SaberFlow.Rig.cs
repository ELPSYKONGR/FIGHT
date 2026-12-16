using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class SaberFlow
{
    // 体型（px，头径 D = 57.2）：沿用 RedStickman 定稿；肢段长度固定，靠两段 IK 求肘、膝，避免手脚被拉长。
    private const float SHOULDER = 70f;
    private const float HEAD = 105f;
    private const float THIGH = 64f;
    private const float SHIN = 62f;
    private const float UPPER_ARM = 46f;
    private const float FOREARM = 44f;
    private const float SECOND_GRIP = .22f * DIAMETER;
    private static readonly Vector2 s_ankle = new(0, -8.8f);

    /// <summary>
    /// 姿态关键量。Hip 为世界坐标（地面 y = 0，向上为负）；Front/Rear 为左脚/右脚的 (x, 离地高度)；
    /// Grip（右手握点）与 Free（左手空手位置）相对髋部；Hands 为左手搭柄程度 0–1；
    /// Back 表示该段剑身在身体后侧回旋（只豁免穿身检查，不改变绘制层级）。
    /// </summary>
    private readonly record struct Pose(Vector2 Hip, float Lean, Vector2 Front, Vector2 Rear, Vector2 Grip,
        float Angle, float Hands, Vector2 Free, bool Back = false)
    {
        public Pose shift(float x) => this with
        {
            Hip = Hip + Vector2.Right * x,
            Front = Front + Vector2.Right * x,
            Rear = Rear + Vector2.Right * x,
        };

        public float[] pack() => [Hip.X, Hip.Y, Lean, Front.X, Front.Y, Rear.X, Rear.Y, Grip.X, Grip.Y, Angle, Hands, Free.X, Free.Y];

        public static Pose unpack(float[] v, bool back) => new(new(v[0], v[1]), v[2], new(v[3], v[4]), new(v[5], v[6]),
            new(v[7], v[8]), v[9], Mathf.Clamp(v[10], 0, 1), new(v[11], v[12]), back);
    }

    /// <summary>由姿态求出的绘制关节（世界坐标）。</summary>
    private readonly record struct Rig(Vector2 Head, Vector2 Shoulder, Vector2 Hip, Vector2 FrontSole, Vector2 FrontKnee,
        Vector2 RearSole, Vector2 RearKnee, Vector2 Grip, Vector2 RightElbow, Vector2 LeftHand, Vector2 LeftElbow, Vector2 Axis)
    {
        public Vector2 Emitter => Grip + Axis * (.62f * DIAMETER);
        public Vector2 Tip => Grip + Axis * (2.43f * DIAMETER);

        /// <summary>粗略质心：头 8%、躯干 46%、双臂 10%、双腿 36%。</summary>
        public float MassX => .08f * Head.X + .46f * (Shoulder.X + Hip.X) / 2 +
            .05f * (RightElbow.X + LeftElbow.X) + .18f * (FrontKnee.X + RearKnee.X);
    }

    private static Rig solve(Pose p)
    {
        var lean = Mathf.DegToRad(p.Lean);
        var spine = new Vector2(MathF.Sin(lean), -MathF.Cos(lean));
        var shoulder = p.Hip + spine * SHOULDER;
        var axis = Vector2.FromAngle(Mathf.DegToRad(p.Angle));
        var grip = p.Hip + p.Grip;
        var left = (p.Hip + p.Free).Lerp(grip + axis * SECOND_GRIP, p.Hands);
        var front = new Vector2(p.Front.X, -p.Front.Y);
        var rear = new Vector2(p.Rear.X, -p.Rear.Y);
        // 膝固定朝前、肘固定朝后下方：弯曲方向随肢体方向连续旋转，不会翻折。
        return new(p.Hip + spine * HEAD, shoulder, p.Hip, front, bend(p.Hip, front + s_ankle, THIGH, SHIN, -1),
            rear, bend(p.Hip, rear + s_ankle, THIGH, SHIN, -1), grip, bend(shoulder, grip, UPPER_ARM, FOREARM, 1),
            left, bend(shoulder, left, UPPER_ARM, FOREARM, 1), axis);
    }

    /// <summary>两段 IK：返回中间关节；side = +1 弯向肢体方向的顺时针侧（肘），-1 为逆时针侧（膝）。</summary>
    private static Vector2 bend(Vector2 root, Vector2 end, float a, float b, float side)
    {
        var span = end - root;
        var d = Mathf.Clamp(span.Length(), MathF.Abs(a - b) + .01f, a + b - .01f);
        var dir = span.Normalized();
        var along = (a * a - b * b + d * d) / (2 * d);
        var height = MathF.Sqrt(MathF.Max(0, a * a - along * along));
        return root + dir * along + dir.Rotated(side * Mathf.Pi / 2) * height;
    }

    /// <summary>
    /// 全流程曲线：单调保形的三次 Hermite（Fritsch–Butland 斜率）。动作经过关键帧时速度连续，
    /// 相邻关键帧数值相同时自然停住，不会越过关键值（脚不穿地、剑不额外过冲）。
    /// </summary>
    private sealed class Curve
    {
        private readonly int[] m_frames;
        private readonly float[][] m_values;
        private readonly float[][] m_slopes;
        private readonly bool[] m_back;

        public Curve(IReadOnlyList<(int Frame, Pose Key)> keys)
        {
            m_frames = keys.Select(k => k.Frame).ToArray();
            m_values = keys.Select(k => k.Key.pack()).ToArray();
            m_back = keys.Select(k => k.Key.Back).ToArray();
            m_slopes = new float[keys.Count][];
            for (var i = 0; i < keys.Count; i++)
            {
                m_slopes[i] = new float[m_values[i].Length];
                if (i == 0 || i == keys.Count - 1)
                {
                    continue;
                }
                float h0 = m_frames[i] - m_frames[i - 1];
                float h1 = m_frames[i + 1] - m_frames[i];
                for (var c = 0; c < m_values[i].Length; c++)
                {
                    var d0 = (m_values[i][c] - m_values[i - 1][c]) / h0;
                    var d1 = (m_values[i + 1][c] - m_values[i][c]) / h1;
                    var w0 = 2 * h1 + h0;
                    var w1 = h1 + 2 * h0;
                    m_slopes[i][c] = d0 * d1 <= 0 ? 0 : (w0 + w1) / (w0 / d0 + w1 / d1);
                }
            }
        }

        public int End => m_frames[^1];

        public Pose at(float frame)
        {
            frame = Mathf.Clamp(frame, 0, End);
            var i = 0;
            while (i < m_frames.Length - 2 && frame >= m_frames[i + 1])
            {
                i++;
            }
            float h = m_frames[i + 1] - m_frames[i];
            var u = (frame - m_frames[i]) / h;
            var u2 = u * u;
            var u3 = u2 * u;
            var result = new float[m_values[i].Length];
            for (var c = 0; c < result.Length; c++)
            {
                result[c] = (2 * u3 - 3 * u2 + 1) * m_values[i][c] + (u3 - 2 * u2 + u) * h * m_slopes[i][c] +
                    (-2 * u3 + 3 * u2) * m_values[i + 1][c] + (u3 - u2) * h * m_slopes[i + 1][c];
            }
            return Pose.unpack(result, m_back[i]);
        }
    }
}
