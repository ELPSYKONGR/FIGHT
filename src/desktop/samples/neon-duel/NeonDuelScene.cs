using FlashManFight.Core.Samples;
using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>Two clocks, one take: audible playback position in preview, integer frame index for offline rendering.</summary>
public partial class NeonDuelScene : Node
{
    private NeonDuelStage m_stage = null!;
    private AudioStreamPlayer m_audio = null!;
    private bool m_isRecording;
    private string m_captureDir = "";
    private bool m_isPaused;
    private int m_movieFrame;
    private float m_time;
    private double m_outputLatency;

    public override void _Ready()
    {
        GetWindow().ContentScaleSize = new(1280, 720);
        GetWindow().Title = "FIGHT  /  Neon Duel";
        m_stage = GetNode<NeonDuelStage>("Stage");
        m_audio = GetNode<AudioStreamPlayer>("Audio");
        var sound = new DuelSound();
        m_stage.bind(sound);
        m_audio.Stream = sound.Mix;
        var args = OS.GetCmdlineUserArgs();
        m_isRecording = args is ["--capture-to", _];
        if (m_isRecording)
        {
            // Mux this exact PCM at zero, independently of the capture machine's audio output latency.
            m_captureDir = args[1];
            var error = sound.Mix.SaveToWav(Path.Combine(m_captureDir, "mix.wav"));
            if (error != Error.Ok)
            {
                throw new IOException($"Could not write take audio: {error}");
            }
            RenderingServer.FramePostDraw += captureFrame;
        }
        else if (DisplayServer.GetName() == "headless")
        {
            // A windowless scene smoke loads the actual mix but has no listener or preview clock.
            m_isPaused = true;
        }
        else
        {
            sound.Mix.LoopEnd = (int)MathF.Round(NeonDuelTake.DURATION * sound.Mix.MixRate);
            sound.Mix.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
            m_outputLatency = AudioServer.GetOutputLatency();
            m_audio.Play();
        }
        m_stage.showTime(0);
        GD.Print($"DUEL_READY revision={NeonDuelTake.REVISION}");
    }

    public override void _Process(double delta)
    {
        if (m_isRecording)
        {
            m_time = (float)m_movieFrame / NeonDuelTake.FPS;
        }
        else if (!m_isPaused)
        {
            var audible = m_audio.GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix() - m_outputLatency;
            m_time = (float)(Math.Max(0, audible) % NeonDuelTake.DURATION);
        }
        m_stage.showTime(m_time);
    }

    private void captureFrame()
    {
        using var image = GetViewport().GetTexture().GetImage();
        if (image.GetSize() != new Vector2I(1280, 720) || image.SavePng(Path.Combine(m_captureDir, $"f{m_movieFrame:D3}.png")) != Error.Ok)
        {
            GD.PushError($"Could not capture full-resolution frame {m_movieFrame} in {m_captureDir}");
            GetTree().Quit(1);
            return;
        }
        if (++m_movieFrame == (int)MathF.Round(NeonDuelTake.FPS * NeonDuelTake.DURATION))
        {
            GD.Print($"DUEL_CAPTURED revision={NeonDuelTake.REVISION} frames={m_movieFrame}");
            RenderingServer.FramePostDraw -= captureFrame;
            m_isRecording = false;
            GetTree().Quit();
        }
    }

    public override void _ExitTree()
    {
        if (m_isRecording)
        {
            RenderingServer.FramePostDraw -= captureFrame;
        }
        m_audio.Stop();
        m_audio.Stream = null;
    }

    public override void _UnhandledKeyInput(InputEvent input)
    {
        if (m_isRecording || input is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }
        switch (key.Keycode)
        {
            case Key.Space:
                m_isPaused = !m_isPaused;
                if (m_isPaused)
                {
                    m_audio.Stop();
                }
                else
                {
                    m_audio.Play(m_time);
                }
                break;
            case Key.Left:
            case Key.Right:
                m_isPaused = true;
                m_audio.Stop();
                var frame = (int)MathF.Round(m_time * NeonDuelTake.FPS) + (key.Keycode == Key.Left ? -1 : 1);
                m_time = (float)Math.Clamp(frame, 0, (int)MathF.Round(NeonDuelTake.DURATION * NeonDuelTake.FPS) - 1) / NeonDuelTake.FPS;
                break;
            case Key.R:
                m_time = 0;
                m_isPaused = false;
                m_audio.Play();
                break;
            case Key.B:
                m_stage.IsSpectrumVisible = !m_stage.IsSpectrumVisible;
                break;
            default:
                return;
        }
        m_stage.showTime(m_time);
        GetViewport().SetInputAsHandled();
    }
}
