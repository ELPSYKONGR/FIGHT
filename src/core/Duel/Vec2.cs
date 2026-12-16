namespace FlashManFight.Core.Duel;

/// <summary>Engine-independent 2D vector and segment distance helpers for duel choreography and verification.</summary>
public readonly record struct Vec2(float X, float Y)
{
    public static Vec2 Zero => new(0, 0);

    public float Length => MathF.Sqrt(X * X + Y * Y);

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 v, float s) => new(v.X * s, v.Y * s);

    public static Vec2 operator *(float s, Vec2 v) => new(v.X * s, v.Y * s);

    public float distanceTo(Vec2 other) => (this - other).Length;

    public Vec2 normalized()
    {
        var len = Length;
        return len > 1e-6f ? new(X / len, Y / len) : new(1, 0);
    }

    public Vec2 rotated(float radians)
    {
        var c = MathF.Cos(radians);
        var s = MathF.Sin(radians);
        return new(X * c - Y * s, X * s + Y * c);
    }

    public Vec2 lerp(Vec2 target, float weight) =>
        new(X + (target.X - X) * weight, Y + (target.Y - Y) * weight);

    public static float dot(Vec2 a, Vec2 b) => a.X * b.X + a.Y * b.Y;

    public static float pointToSegmentDistance(Vec2 p, Vec2 a, Vec2 b)
    {
        var ab = b - a;
        var denom = dot(ab, ab);
        if (denom < 1e-6f)
        {
            return p.distanceTo(a);
        }
        var t = Math.Clamp(dot(p - a, ab) / denom, 0f, 1f);
        return p.distanceTo(a + ab * t);
    }

    public static (float Distance, Vec2 Midpoint) segmentToSegmentClosest(Vec2 a0, Vec2 a1, Vec2 b0, Vec2 b1)
    {
        // High-precision sample + endpoint projection for blade-to-blade intersection/proximity.
        var bestDist = float.MaxValue;
        var bestMid = (a0 + b0) * .5f;
        const int STEPS = 16;
        for (var i = 0; i <= STEPS; i++)
        {
            var p = a0.lerp(a1, i / (float)STEPS);
            var ab = b1 - b0;
            var denom = dot(ab, ab);
            var t = denom > 1e-6f ? Math.Clamp(dot(p - b0, ab) / denom, 0f, 1f) : 0f;
            var q = b0 + ab * t;
            var d = p.distanceTo(q);
            if (d < bestDist)
            {
                bestDist = d;
                bestMid = (p + q) * .5f;
            }
        }
        for (var i = 0; i <= STEPS; i++)
        {
            var q = b0.lerp(b1, i / (float)STEPS);
            var aa = a1 - a0;
            var denom = dot(aa, aa);
            var t = denom > 1e-6f ? Math.Clamp(dot(q - a0, aa) / denom, 0f, 1f) : 0f;
            var p = a0 + aa * t;
            var d = p.distanceTo(q);
            if (d < bestDist)
            {
                bestDist = d;
                bestMid = (p + q) * .5f;
            }
        }
        return (bestDist, bestMid);
    }
}
