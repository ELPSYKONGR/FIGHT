using System.IO;
using System.Text;
using FlashManFight.Core.Duel;

namespace FlashManFight.Desktop.Samples;

/// <summary>
/// Generates a deterministic 48 kHz stereo WAV combining the track's musical beat/sustain cues
/// with confirmed lightsaber combat SFX (clashes, sustain blade-lock crackle, and whiff whoosh).
/// </summary>
internal static class DuelAudioSynth
{
    public const int SAMPLE_RATE = 48000;

    public static void writeWav(CompiledDuel duel, string wavPath)
    {
        var duration = duel.TotalFrames / CompiledDuel.FPS;
        var count = (int)MathF.Ceiling(duration * SAMPLE_RATE);
        var left = new float[count];
        var right = new float[count];

        // 1. Subtle ambient dual-saber hum
        for (var i = 0; i < count; i++)
        {
            var t = i / (float)SAMPLE_RATE;
            var humL = MathF.Sin(MathF.Tau * 92f * t) * .028f + MathF.Sin(MathF.Tau * 184f * t) * .014f;
            var humR = MathF.Sin(MathF.Tau * 88f * t) * .028f + MathF.Sin(MathF.Tau * 176f * t) * .014f;
            left[i] += humL;
            right[i] += humR;
        }

        // 2. Steady underlying pulse ticks + musical cue drums/synths so the rhythm difference between Song A & B is unmistakable!
        var pulseStep = duel.Sheet.ID.Contains("song_b", StringComparison.Ordinal) ? 0.38f : 0.48f;
        for (var bt = 0.12f; bt < duration - 0.1f; bt += pulseStep)
        {
            addHiHat(left, right, bt, 0.10f);
        }

        foreach (var cue in duel.Sheet.Cues)
        {
            switch (cue.Kind)
            {
                case CueKind.SustainLock:
                    addKick(left, right, cue.TimeSeconds, 0.55f);
                    addSynthPad(left, right, cue.TimeSeconds, MathF.Max(0.4f, cue.SustainSeconds), 146.83f, 0.18f);
                    break;
                case CueKind.WeakSyncopation:
                    addSnareRim(left, right, cue.TimeSeconds, 0.28f);
                    break;
                case CueKind.StrongAccent:
                    addKick(left, right, cue.TimeSeconds, 0.52f);
                    addBassHit(left, right, cue.TimeSeconds, 110f, 0.24f);
                    break;
                case CueKind.RapidBeat:
                    addSnareRim(left, right, cue.TimeSeconds, 0.38f);
                    addKick(left, right, cue.TimeSeconds, 0.36f);
                    break;
                case CueKind.WideSweep:
                    addKick(left, right, cue.TimeSeconds, 0.48f);
                    addSnareRim(left, right, cue.TimeSeconds + 0.02f, 0.34f);
                    break;
                case CueKind.PhraseClimax:
                    addKick(left, right, cue.TimeSeconds, 0.65f);
                    addBassHit(left, right, cue.TimeSeconds, 82.41f, 0.30f);
                    break;
            }
        }

        // 3. Confirmed combat SFX strictly driven by DuelEvents
        var rng = new Random(1337);
        foreach (var ev in duel.Events)
        {
            var t0 = ev.Frame / CompiledDuel.FPS;
            var pan = Math.Clamp(ev.WorldPoint.X / 220f, -.45f, .45f);
            switch (ev.Kind)
            {
                case ExchangeImpact.WhiffWhoosh:
                    addWhoosh(left, right, t0 - 0.05f, pan, rng);
                    break;
                case ExchangeImpact.ClashMedium:
                    addSaberClash(left, right, t0, pan, 0.52f, 1480f, rng);
                    break;
                case ExchangeImpact.ClashHeavy:
                    addSaberClash(left, right, t0, pan, 0.72f, 1180f, rng);
                    break;
                case ExchangeImpact.BladeLockStart:
                    addSaberClash(left, right, t0, pan, 0.68f, 1320f, rng);
                    addLockSizzle(left, right, t0, ev.DurationFrames / CompiledDuel.FPS, pan, rng);
                    break;
                case ExchangeImpact.BladeLockBreak:
                    addSaberClash(left, right, t0, pan, 0.55f, 1760f, rng);
                    break;
            }
        }

        writePcm16Stereo(wavPath, left, right);
    }

    private static void addKick(float[] l, float[] r, float start, float amp)
    {
        var len = (int)(0.26f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var phase = MathF.Tau * (48f * t + 95f * (1f - MathF.Exp(-t * 32f)) / 32f);
            var s = MathF.Sin(phase) * MathF.Exp(-t / 0.11f) * amp;
            l[idx0 + i] += s;
            r[idx0 + i] += s;
        }
    }

    private static void addHiHat(float[] l, float[] r, float start, float amp)
    {
        var len = (int)(0.045f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        var rng = new Random(idx0 + 17);
        var prev = 0f;
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var n = (float)(rng.NextDouble() * 2.0 - 1.0);
            var hp = (n - prev) * MathF.Exp(-t / 0.012f) * amp;
            prev = n;
            l[idx0 + i] += hp;
            r[idx0 + i] += hp;
        }
    }

    private static void addSnareRim(float[] l, float[] r, float start, float amp)
    {
        var len = (int)(0.14f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        var rng = new Random(idx0 + 31);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var body = MathF.Sin(MathF.Tau * 215f * t) * .5f + (float)(rng.NextDouble() * 2.0 - 1.0) * .5f;
            var s = body * MathF.Exp(-t / 0.045f) * amp;
            l[idx0 + i] += s;
            r[idx0 + i] += s;
        }
    }

    private static void addBassHit(float[] l, float[] r, float start, float freq, float amp)
    {
        var len = (int)(0.35f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var s = (MathF.Sin(MathF.Tau * freq * t) + .35f * MathF.Sin(MathF.Tau * 2f * freq * t)) * MathF.Exp(-t / 0.18f) * amp;
            l[idx0 + i] += s;
            r[idx0 + i] += s;
        }
    }

    private static void addSynthPad(float[] l, float[] r, float start, float dur, float freq, float amp)
    {
        var len = (int)(dur * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var env = Math.Min(1f, t / 0.04f) * Math.Min(1f, (dur - t) / 0.08f);
            var wL = MathF.Sin(MathF.Tau * freq * t) + .4f * MathF.Sin(MathF.Tau * freq * 1.5f * t);
            var wR = MathF.Sin(MathF.Tau * (freq * 1.004f) * t) + .4f * MathF.Sin(MathF.Tau * freq * 1.498f * t);
            l[idx0 + i] += wL * env * amp;
            r[idx0 + i] += wR * env * amp;
        }
    }

    private static void addWhoosh(float[] l, float[] r, float start, float pan, Random rng)
    {
        var len = (int)(0.18f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        var phase = 0f;
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var f = 125f + 220f * MathF.Sin(MathF.PI * t / 0.18f);
            phase += MathF.Tau * f / SAMPLE_RATE;
            var env = MathF.Pow(MathF.Sin(MathF.PI * t / 0.18f), 1.3f);
            var s = (MathF.Sin(phase) * .30f + MathF.Sin(2f * phase) * .15f + (float)(rng.NextDouble() - .5) * .08f) * env;
            l[idx0 + i] += s * (1f - pan * .5f);
            r[idx0 + i] += s * (1f + pan * .5f);
        }
    }

    private static void addSaberClash(float[] l, float[] r, float start, float pan, float amp, float ringFreq, Random rng)
    {
        var len = (int)(0.28f * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var burst = (float)(rng.NextDouble() * 2.0 - 1.0) * MathF.Exp(-t / 0.022f) * .45f;
            var ring = (MathF.Sin(MathF.Tau * ringFreq * t) * .35f +
                        MathF.Sin(MathF.Tau * (ringFreq * 1.62f) * t) * .25f +
                        MathF.Sin(MathF.Tau * 320f * t) * .25f) * MathF.Exp(-t / 0.075f);
            var s = (burst + ring) * amp;
            l[idx0 + i] += s * (1f - pan * .5f);
            r[idx0 + i] += s * (1f + pan * .5f);
        }
    }

    private static void addLockSizzle(float[] l, float[] r, float start, float dur, float pan, Random rng)
    {
        var len = (int)(dur * SAMPLE_RATE);
        var idx0 = (int)(start * SAMPLE_RATE);
        for (var i = 0; i < len && idx0 + i < l.Length; i++)
        {
            if (idx0 + i < 0)
            {
                continue;
            }
            var t = i / (float)SAMPLE_RATE;
            var mod = .65f + .35f * MathF.Sin(MathF.Tau * 26f * t);
            var s = (MathF.Sin(MathF.Tau * 240f * t) * .12f +
                     MathF.Sin(MathF.Tau * 1120f * t) * .06f +
                     (float)(rng.NextDouble() * 2.0 - 1.0) * .10f) * mod * .55f;
            l[idx0 + i] += s * (1f - pan * .5f);
            r[idx0 + i] += s * (1f + pan * .5f);
        }
    }

    private static void writePcm16Stereo(string path, float[] left, float[] right)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs);
        var dataBytes = left.Length * 4;
        bw.Write(Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + dataBytes);
        bw.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        bw.Write(16);
        bw.Write((short)1);
        bw.Write((short)2);
        bw.Write(SAMPLE_RATE);
        bw.Write(SAMPLE_RATE * 4);
        bw.Write((short)4);
        bw.Write((short)16);
        bw.Write(Encoding.ASCII.GetBytes("data"));
        bw.Write(dataBytes);
        for (var i = 0; i < left.Length; i++)
        {
            var cl = (short)Math.Clamp(left[i] * 30000f, short.MinValue, short.MaxValue);
            var cr = (short)Math.Clamp(right[i] * 30000f, short.MinValue, short.MaxValue);
            bw.Write(cl);
            bw.Write(cr);
        }
    }
}
