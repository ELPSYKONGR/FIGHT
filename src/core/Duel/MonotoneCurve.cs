namespace FlashManFight.Core.Duel;

/// <summary>Fritsch–Butland shape-preserving monotone cubic Hermite curve for zero-overshoot character motion.</summary>
public sealed class MonotoneCurve
{
    private readonly float[] m_frames;
    private readonly float[][] m_values;
    private readonly float[][] m_slopes;
    private readonly int[] m_facings;
    private readonly bool[] m_backs;
    private readonly bool[] m_airbornes;

    public MonotoneCurve(IReadOnlyList<(float Frame, StickPose Key)> keys)
    {
        if (keys.Count < 2)
        {
            throw new ArgumentException("Curve requires at least two keyframes.", nameof(keys));
        }
        m_frames = keys.Select(k => k.Frame).ToArray();
        m_values = keys.Select(k => k.Key.pack()).ToArray();
        m_facings = keys.Select(k => k.Key.Facing).ToArray();
        m_backs = keys.Select(k => k.Key.Back).ToArray();
        m_airbornes = keys.Select(k => k.Key.Airborne).ToArray();
        m_slopes = new float[keys.Count][];
        for (var i = 0; i < keys.Count; i++)
        {
            m_slopes[i] = new float[m_values[i].Length];
            if (i == 0 || i == keys.Count - 1)
            {
                continue;
            }
            var h0 = MathF.Max(1e-4f, m_frames[i] - m_frames[i - 1]);
            var h1 = MathF.Max(1e-4f, m_frames[i + 1] - m_frames[i]);
            var w0 = 2f * h1 + h0;
            var w1 = h1 + 2f * h0;
            for (var c = 0; c < m_values[i].Length; c++)
            {
                var s0 = (m_values[i][c] - m_values[i - 1][c]) / h0;
                var s1 = (m_values[i + 1][c] - m_values[i][c]) / h1;
                m_slopes[i][c] = s0 * s1 > 0f ? (w0 + w1) / (w0 / s0 + w1 / s1) : 0f;
            }
        }
    }

    public float End => m_frames[^1];

    public StickPose sample(float frame)
    {
        frame = Math.Clamp(frame, m_frames[0], End);
        var i = Array.BinarySearch(m_frames, frame);
        if (i < 0)
        {
            i = ~i - 1;
        }
        i = Math.Clamp(i, 0, m_frames.Length - 2);
        var h = MathF.Max(1e-4f, m_frames[i + 1] - m_frames[i]);
        var u = (frame - m_frames[i]) / h;
        var u2 = u * u;
        var u3 = u2 * u;
        var h00 = 2f * u3 - 3f * u2 + 1f;
        var h10 = (u3 - 2f * u2 + u) * h;
        var h01 = -2f * u3 + 3f * u2;
        var h11 = (u3 - u2) * h;
        var result = new float[m_values[i].Length];
        for (var c = 0; c < result.Length; c++)
        {
            result[c] = h00 * m_values[i][c] + h10 * m_slopes[i][c] +
                h01 * m_values[i + 1][c] + h11 * m_slopes[i + 1][c];
        }
        return StickPose.unpack(result, m_facings[i], m_backs[i] || m_backs[i + 1], m_airbornes[i] || m_airbornes[i + 1]);
    }
}
