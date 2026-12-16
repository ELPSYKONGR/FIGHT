using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class SaberFlowV2
{
    private const float SHOULDER = 70f;
    private const float HEAD = 105f;
    private const float THIGH = 64f;
    private const float SHIN = 62f;
    private const float UPPER_ARM = 46f;
    private const float FOREARM = 44f;
    private const float SECOND_GRIP = .22f * DIAMETER;
    private static readonly Vector2 s_ankle = new(0, -8.8f);

    /// <summary>
    /// 姿态关键量：新增 Bend 表示脊柱弓背(+) / 反弓(-) 弯曲度，增强蓄力与下劈的躯干张力。
    /// </summary>
    private readonly record struct Pose(Vector2 Hip, float Lean, float Bend, Vector2 Front, Vector2 Rear,
        Vector2 Grip, float Angle, float Hands, Vector2 Free, bool Back = false)
    {
        public Pose shift(float x) => this with
        {
            Hip = Hip + Vector2.Right * x,
            Front = Front + Vector2.Right * x,
            Rear = Rear + Vector2.Right * x,
        };

        public float[] pack() =>
        [
            Hip.X, Hip.Y, Lean, Bend, Front.X, Front.Y, Rear.X, Rear.Y,
            Grip.X, Grip.Y, Angle, Hands, Free.X, Free.Y,
        ];

        public static Pose unpack(float[] v, bool back) => new(
            new(v[0], v[1]), v[2], v[3], new(v[4], v[5]), new(v[6], v[7]),
            new(v[8], v[9]), v[10], Mathf.Clamp(v[11], 0, 1), new(v[12], v[13]), back);
    }

    private readonly record struct Rig(Vector2 Head, Vector2 Shoulder, Vector2 SpineMid, Vector2 Hip,
        Vector2 FrontSole, Vector2 FrontKnee, Vector2 RearSole, Vector2 RearKnee,
        Vector2 Grip, Vector2 RightElbow, Vector2 LeftHand, Vector2 LeftElbow, Vector2 Axis)
    {
        public Vector2 Emitter => Grip + Axis * (.62f * DIAMETER);
        public Vector2 Tip => Grip + Axis * (2.43f * DIAMETER);

        public float MassX => .08f * Head.X + .46f * SpineMid.X +
            .05f * (RightElbow.X + LeftElbow.X) + .18f * (FrontKnee.X + RearKnee.X);
    }

    private static Rig solve(Pose p)
    {
        var lean = Mathf.DegToRad(p.Lean);
        var spine = new Vector2(MathF.Sin(lean), -MathF.Cos(lean));
        var forward = new Vector2(MathF.Cos(lean), MathF.Sin(lean));
        var shoulder = p.Hip + spine * SHOULDER;
        var spineMid = p.Hip.Lerp(shoulder, .5f) - forward * p.Bend;
        var headDir = (shoulder - spineMid).Normalized();
        var head = shoulder + headDir * (HEAD - SHOULDER);
        var axis = Vector2.FromAngle(Mathf.DegToRad(p.Angle));
        var grip = p.Hip + p.Grip;
        var left = (p.Hip + p.Free).Lerp(grip + axis * SECOND_GRIP, p.Hands);
        var front = new Vector2(p.Front.X, -p.Front.Y);
        var rear = new Vector2(p.Rear.X, -p.Rear.Y);
        return new(head, shoulder, spineMid, p.Hip,
            front, bend(p.Hip, front + s_ankle, THIGH, SHIN, -1),
            rear, bend(p.Hip, rear + s_ankle, THIGH, SHIN, -1),
            grip, bend(shoulder, grip, UPPER_ARM, FOREARM, 1),
            left, bend(shoulder, left, UPPER_ARM, FOREARM, 1), axis);
    }

    private static Vector2 bend(Vector2 root, Vector2 end, float a, float b, float side)
    {
        var span = end - root;
        var d = Mathf.Clamp(span.Length(), MathF.Abs(a - b) + .01f, a + b - .01f);
        var dir = span.Normalized();
        var along = (a * a - b * b + d * d) / (2 * d);
        var height = MathF.Sqrt(MathF.Max(0, a * a - along * along));
        return root + dir * along + dir.Rotated(side * Mathf.Pi / 2) * height;
    }

    /// <summary>Fritsch–Butland 单调保形三次 Hermite 曲线：速度连续、不过冲、落地自然锁死。</summary>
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
                var h0 = m_frames[i] - m_frames[i - 1];
                var h1 = m_frames[i + 1] - m_frames[i];
                var w0 = 2 * h1 + h0;
                var w1 = h1 + 2 * h0;
                for (var c = 0; c < m_values[i].Length; c++)
                {
                    var s0 = (m_values[i][c] - m_values[i - 1][c]) / h0;
                    var s1 = (m_values[i + 1][c] - m_values[i][c]) / h1;
                    m_slopes[i][c] = s0 * s1 > 0 ? (w0 + w1) / (w0 / s0 + w1 / s1) : 0;
                }
            }
        }

        public int End => m_frames[^1];

        public Pose at(float frame)
        {
            frame = Mathf.Clamp(frame, 0, End);
            var i = Array.BinarySearch(m_frames, (int)MathF.Floor(frame));
            if (i < 0)
            {
                i = ~i - 1;
            }
            i = Mathf.Clamp(i, 0, m_frames.Length - 2);
            var h = m_frames[i + 1] - m_frames[i];
            var u = (frame - m_frames[i]) / h;
            var u2 = u * u;
            var u3 = u2 * u;
            var h00 = 2 * u3 - 3 * u2 + 1;
            var h10 = (u3 - 2 * u2 + u) * h;
            var h01 = -2 * u3 + 3 * u2;
            var h11 = (u3 - u2) * h;
            var result = new float[m_values[i].Length];
            for (var c = 0; c < result.Length; c++)
            {
                result[c] = h00 * m_values[i][c] + h10 * m_slopes[i][c] +
                    h01 * m_values[i + 1][c] + h11 * m_slopes[i + 1][c];
            }
            return Pose.unpack(result, m_back[i] || m_back[i + 1]);
        }
    }
}
