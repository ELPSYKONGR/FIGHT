using System.Buffers.Binary;
using FlashManFight.Core.Samples;
using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>The original music excerpt and three authored Foley cues. The resulting PCM is shared by both players.</summary>
internal sealed class DuelSound
{
    private const int RATE = 48000;
    public const int BANDS = 44;
    public AudioStreamWav Mix
    {
        get;
    }
    private readonly float[,] m_bands = new float[(int)MathF.Round(NeonDuelTake.DURATION * NeonDuelTake.FPS), BANDS];

    public DuelSound()
    {
        using var music = AudioStreamWav.LoadFromFile("res://samples/neon-duel/melody.wav");
        if (music is null || music.Stereo || music.MixRate != RATE || music.Format != AudioStreamWav.FormatEnum.Format16Bits)
        {
            throw new InvalidDataException("Expected the fixed mono, 48 kHz, PCM16 music stem.");
        }
        var pcm = music.Data;
        var count = pcm.Length / sizeof(short);
        if (count != (int)MathF.Round(RATE * NeonDuelTake.DURATION))
        {
            throw new InvalidDataException($"Wrong take length: {count} samples.");
        }
        var mono = new float[count];
        for (var i = 0; i < count; ++i)
        {
            mono[i] = BinaryPrimitives.ReadInt16LittleEndian(pcm.AsSpan(i * 2)) / 32768f;
        }
        measureBands(mono);
        uint noiseState = 4751;
        float previousNoise = 0;
        for (var i = 0; i < count; ++i)
        {
            var time = (float)i / RATE;
            noiseState = unchecked(noiseState * 1664525u + 1013904223u);
            var noise = (noiseState >> 8) / 8388608f - 1;
            var high = (noise - previousNoise) * 0.5f;
            previousNoise = noise;
            var slam = time - NeonDuelTake.SLAM;
            var block = time - NeonDuelTake.BLOCK;
            var miss = time - (NeonDuelTake.MISS - 0.043f);
            var value = 0.62f * mono[i];
            if (slam is >= 0 and < 0.30f)
            {
                value += 0.42f * MathF.Exp(-19 * slam) * MathF.Sin(MathF.Tau * (54 * slam + 1 - MathF.Exp(-55 * slam)))
                    + 0.32f * high * MathF.Exp(-53 * slam);
            }
            if (block is >= 0 and < 0.19f)
            {
                value += MathF.Exp(-36 * block) * (0.18f * MathF.Sin(9300 * block) + 0.12f * MathF.Sin(14570 * block))
                    + 0.20f * high * MathF.Exp(-98 * block);
            }
            if (miss is >= 0 and < 0.086f)
            {
                var envelope = MathF.Sin(MathF.PI * miss / 0.086f);
                value += 0.13f * noise * envelope * envelope; // Air only; no impact transient.
            }
            value *= Math.Clamp(Math.Min(time, (float)(count - 1 - i) / RATE) / 0.006f, 0, 1);
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * 2), (short)(Math.Clamp(value, -0.88f, 0.88f) * 32767));
        }
        Mix = new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = RATE, Data = pcm };
    }

    // Windowed Goertzel magnitudes of the music only. Seeking never depends on the audio device or on the previous frame.
    private void measureBands(float[] mono)
    {
        const int WINDOW = 2048;
        var window = new float[WINDOW];
        for (var i = 0; i < WINDOW; ++i)
        {
            window[i] = 0.5f - 0.5f * MathF.Cos(MathF.Tau * i / (WINDOW - 1));
        }
        for (var band = 0; band < BANDS; ++band)
        {
            var hz = 42 * Math.Pow(2, band / 5.9);
            var coeff = 2 * Math.Cos(Math.Tau * hz / RATE);
            for (var frame = 0; frame < m_bands.GetLength(0); ++frame)
            {
                var first = frame * RATE / NeonDuelTake.FPS - WINDOW / 2;
                double a = 0, b = 0;
                for (var i = 0; i < WINDOW; ++i)
                {
                    var at = first + i;
                    var next = coeff * a - b + ((uint)at < mono.Length ? mono[at] * window[i] : 0);
                    b = a;
                    a = next;
                }
                var amplitude = 4 * Math.Sqrt(Math.Max(0, a * a + b * b - coeff * a * b)) / WINDOW;
                m_bands[frame, band] = (float)Math.Min(79, 115 * Math.Sqrt(Math.Max(0, amplitude - 0.001)));
            }
        }
    }

    public float bandHeight(float seconds, int band) => m_bands[Math.Clamp((int)MathF.Round(seconds * NeonDuelTake.FPS), 0, m_bands.GetLength(0) - 1), band];
}
