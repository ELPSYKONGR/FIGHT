using System.Numerics;

namespace FlashManFight.Core.Solo;

public enum MoveKind
{
    Move, Sink, Jump, Land, Turn, Recover
}

public readonly record struct MotionSpan(MoveKind Kind, int Start, int End);

public readonly record struct Flight(int Start, int End, Vector3 From, Vector3 To)
{
    // 约 1.7 米身高对应约 255 像素，按 60 Hz 计算重力。
    public const float GRAVITY = 1470f / (60 * 60);

    public Vector3 target(float t) => Vector3.Lerp(From, To, (t - Start) / (End - Start))
        + Vector3.UnitY * (.5f * GRAVITY * (t - Start) * (End - t));
}

internal readonly record struct MotionKey(int Frame, Controls Value);

public sealed class SoloSequence
{
    private readonly MotionKey[] m_keys;
    private readonly Controls[] m_slopes;
    private readonly Controls[] m_incoming;
    public IReadOnlyList<MotionSpan> Spans
    {
        get;
    }
    public IReadOnlyList<Flight> Flights
    {
        get;
    }
    public int Duration => m_keys[^1].Frame;

    public static SoloSequence forward() => compose([MoveKind.Move, MoveKind.Sink, MoveKind.Jump,
        MoveKind.Land, MoveKind.Turn, MoveKind.Recover]);

    public static SoloSequence pivotFirst() => compose([MoveKind.Move, MoveKind.Sink, MoveKind.Turn,
        MoveKind.Recover, MoveKind.Sink, MoveKind.Jump, MoveKind.Land, MoveKind.Recover]);

    public static SoloSequence compose(params ReadOnlySpan<MoveKind> moves)
    {
        var builder = new MotionBuilder();
        // 同一段沿相反朝向再走一次，闭环时不强行重置位置和左右脚。
        for (var pass = 0; pass < 2; pass++)
        {
            foreach (var move in moves)
            {
                builder.append(move);
            }
        }
        return builder.finish();
    }

    internal SoloSequence(MotionKey[] keys, MotionSpan[] spans)
    {
        m_keys = keys;
        Spans = Array.AsReadOnly(spans);
        m_slopes = new Controls[keys.Length];
        for (var i = 1; i < keys.Length - 1; i++)
        {
            var a = keys[i - 1];
            var b = keys[i];
            var c = keys[i + 1];
            var l = b.Frame - a.Frame;
            var r = c.Frame - b.Frame;
            Vector3 Slope(Vector3 x, Vector3 y, Vector3 z)
            {
                var p = (y - x) / l;
                var q = (z - y) / r;
                float Tangent(float u, float v) => u * v <= 0 ? 0 :
                    3 * (l + r) / ((l + 2 * r) / u + (2 * l + r) / v);
                return new(Tangent(p.X, q.X), Tangent(p.Y, q.Y), Tangent(p.Z, q.Z));
            }
            m_slopes[i] = new(Slope(a.Value.Body, b.Value.Body, c.Value.Body),
                Slope(a.Value.Twist, b.Value.Twist, c.Value.Twist),
                Slope(a.Value.Heights, b.Value.Heights, c.Value.Heights),
                Slope(a.Value.Feet, b.Value.Feet, c.Value.Feet),
                Slope(a.Value.RightArm, b.Value.RightArm, c.Value.RightArm),
                Slope(a.Value.LeftArm, b.Value.LeftArm, c.Value.LeftArm));
        }

        m_incoming = (Controls[])m_slopes.Clone();
        var flights = new List<Flight>();
        foreach (var span in spans.Where(s => s.Kind == MoveKind.Jump))
        {
            var start = span.End - MotionBuilder.AIR_FRAMES;
            var from = raw(start).Center;
            var to = raw(span.End).Center;
            flights.Add(new(start, span.End, from, to));
            // 让离地和落地外侧的骨盆速度与重心抛物线相接。
            var drift = (to - from) / (span.End - start);
            var speed = Flight.GRAVITY * (span.End - start) / 2;
            SetVelocity(m_incoming, start, drift.X, drift.Y + speed);
            SetVelocity(m_slopes, span.End, drift.X, drift.Y - speed);
        }
        Flights = flights.AsReadOnly();

        void SetVelocity(Controls[] track, int frame, float vx, float vy)
        {
            var index = Array.FindIndex(keys, k => k.Frame == frame);
            var slope = m_slopes[index];
            track[index] = slope with
            {
                Body = new(vx, slope.Body.Y, slope.Body.Z),
                Heights = new(vy, slope.Heights.Y, slope.Heights.Z)
            };
        }
    }

    public SoloPose sample(float frame, bool isConstrained = true)
    {
        if (!float.IsFinite(frame) || frame < 0 || frame > Duration)
        {
            throw new ArgumentOutOfRangeException(nameof(frame));
        }
        var c = interpolate(frame);
        var pose = SoloPose.solve(c);
        if (isConstrained)
        {
            foreach (var flight in Flights)
            {
                if (frame > flight.Start && frame < flight.End)
                {
                    var offset = flight.target(frame) - pose.Center;
                    return pose.translate(offset);
                }
            }
        }
        return pose;
    }

    private SoloPose raw(int frame) => SoloPose.solve(interpolate(frame));

    private Controls interpolate(float frame)
    {
        var i = 0;
        while (m_keys[i + 1].Frame < frame)
        {
            i++;
        }
        var a = m_keys[i];
        var b = m_keys[i + 1];
        var h = b.Frame - a.Frame;
        var u = (frame - a.Frame) / h;
        var v = 1 - u;
        var p = m_slopes[i];
        var q = m_incoming[i + 1];
        Vector3 Blend(Vector3 x, Vector3 y, Vector3 s, Vector3 t) =>
            x + (y - x) * (u * u * (3 - 2 * u)) + h * u * v * (v * s - u * t);
        return new(Blend(a.Value.Body, b.Value.Body, p.Body, q.Body),
            Blend(a.Value.Twist, b.Value.Twist, p.Twist, q.Twist),
            Blend(a.Value.Heights, b.Value.Heights, p.Heights, q.Heights),
            Blend(a.Value.Feet, b.Value.Feet, p.Feet, q.Feet),
            Blend(a.Value.RightArm, b.Value.RightArm, p.RightArm, q.RightArm),
            Blend(a.Value.LeftArm, b.Value.LeftArm, p.LeftArm, q.LeftArm));
    }
}
