using System.Text.Json;
using FlashManFight.Core.Samples;
using FlashManFight.Data;
using Godot;
using static FlashManFight.Desktop.Workbench.WorkbenchStyle;

namespace FlashManFight.Desktop.Workbench;

public partial class MotionWorkbench : Control
{
    private int m_index = -1;
    private int m_frame;
    private double m_playhead;
    private double m_speed = 0.5;
    private bool m_isPlaying;
    private bool m_isSyncing;
    private bool m_hasChanges;
    private double m_saveDelay;
    private string m_directory = "";
    private MotionReviewFile? m_record;
    private MotionReviewClip Clip => MotionReviewClip.All[m_index];

    public override void _Ready()
    {
        var window = GetWindow();
        window.ContentScaleSize = new(1120, 650);
        window.ContentScaleAspect = Window.ContentScaleAspectEnum.Expand;
        if (DisplayServer.GetName() != "headless")
        {
            var area = DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
            window.MinSize = new(Math.Min(950, area.Size.X - 18), Math.Min(545, area.Size.Y - 54));
            var size = window.Size.Clamp(window.MinSize, new(area.Size.X - 16, area.Size.Y - 48));
            if (window.Size != size)
            {
                window.Size = size;
                window.Position = area.Position + (area.Size - size) / 2;
            }
        }
        var args = OS.GetCmdlineUserArgs();
        var official = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "..", "docs", "motion-reviews"));
        m_directory = args is ["--review-dir", var directory] ? Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)) : official;
        window.Title = string.Equals(m_directory, official, StringComparison.OrdinalIgnoreCase)
            ? "FIGHT · 单角色动作评审（正式记录）" : "FIGHT · 单角色动作评审（独立记录）";
        buildLayout();
        selectClip(0);
        GetTree().AutoAcceptQuit = false;
        window.CloseRequested += () =>
        {
            if (flush())
            {
                GetTree().Quit();
            }
        };
        GD.Print($"MOTION_WORKBENCH_READY {NeonDuelTake.REVISION} clips={MotionReviewClip.All.Count} dir={m_directory}");
    }

    private void selectClip(int index, bool discard = false)
    {
        if (!discard && !flush())
        {
            updateSelection();
            return;
        }
        setPlaying(false);
        m_isSyncing = true;
        m_index = index;
        m_hasChanges = false;
        m_reload.Visible = false;
        m_title.Text = Clip.Name;
        m_meta.Text = $"{(Clip.Track == NeonDuelTake.Cyan ? "青方" : "红方")}   /   源帧 {Clip.FirstFrame:D3}–{Clip.LastFrame:D3}";
        m_focus.Text = Clip.Focus;
        try
        {
            m_record = new(m_directory, Clip);
            status(m_record.FrameNotes.Count > 0 || m_record.Verdict != MotionVerdict.Pending ? "已读取本地记录" : "暂无修改");
        }
        catch (Exception error) when (fileError(error))
        {
            m_record = null;
            status("记录无法读取；原文件未改动。", error);
            m_reload.Visible = true;
        }
        m_verdict.Disabled = m_record is null;
        m_note.Editable = m_record is not null;
        m_save.Disabled = m_record is null;
        m_verdict.Select((int)(m_record?.Verdict ?? MotionVerdict.Pending));
        m_slider.MinValue = Clip.FirstFrame;
        m_slider.MaxValue = Clip.LastFrame;
        foreach (var key in m_keys)
        {
            m_landmarks.RemoveChild(key);
            key.QueueFree();
        }
        m_keys.Clear();
        foreach (var landmark in Clip.Landmarks)
        {
            var button = new Button
            {
                Text = $"{landmark.Frame:D3}\n{landmark.Name}",
                ToggleMode = true,
                TooltipText = $"定位源帧 {landmark.Frame:D3}：{landmark.Name}",
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            button.AddThemeFontSizeOverride("font_size", 13);
            button.Pressed += () => seek(landmark.Frame);
            m_landmarks.AddChild(button);
            m_keys.Add(button);
        }
        updateSelection();
        refreshHistory();
        m_isSyncing = false;
        showFrame(Clip.FirstFrame);
    }

    private void updateSelection()
    {
        for (var i = 0; i < m_actions.Count; i++)
        {
            m_actions[i].SetPressedNoSignal(i == m_index);
        }
    }

    private void seek(int frame)
    {
        if (m_isSyncing)
        {
            return;
        }
        setPlaying(false);
        if (flush())
        {
            showFrame(Clip.clampFrame(frame));
        }
        else
        {
            m_slider.SetValueNoSignal(m_frame);
        }
    }

    private void showFrame(int frame)
    {
        m_isSyncing = true;
        m_frame = frame;
        var pose = Clip.sample(frame);
        var lead = NeonDuelTake.FLOOR - pose.LeadFoot.Y <= 1;
        var rear = NeonDuelTake.FLOOR - pose.RearFoot.Y <= 1;
        var dx = pose.Hip.X - Clip.sample(Clip.FirstFrame).Hip.X;
        m_measure.Text = $"{(lead && rear ? "双脚触地" : lead ? "前脚触地" : rear ? "后脚触地" : "腾空")}   ·   髋移 X {dx:+0;-0;0} px";
        m_frameLabel.Text = $"F{frame:D3}   /   {frame / (double)NeonDuelTake.FPS:0.000} s";
        m_noteTitle.Text = $"帧意见   F{frame:D3}";
        m_slider.SetValueNoSignal(frame);
        for (var i = 0; i < m_keys.Count; i++)
        {
            m_keys[i].SetPressedNoSignal(frame == Clip.Landmarks[i].Frame);
        }
        var text = m_record?.FrameNotes.GetValueOrDefault(frame) ?? "";
        if (m_note.Text != text)
        {
            m_note.Text = text;
        }
        m_stage.showFrame(Clip, frame);
        m_isSyncing = false;
    }

    private void togglePlayback()
    {
        if (flush())
        {
            setPlaying(!m_isPlaying);
        }
    }

    private void setPlaying(bool play)
    {
        m_isPlaying = play;
        m_playhead = m_frame;
        m_play.Text = play ? "暂停" : "播放";
        m_play.Icon = play ? m_pauseIcon : m_playIcon;
    }

    public override void _Process(double delta)
    {
        if (m_hasChanges && m_saveDelay > 0 && (m_saveDelay -= delta) <= 0)
        {
            flush();
        }
        if (m_isPlaying)
        {
            m_playhead = Clip.FirstFrame + (m_playhead - Clip.FirstFrame + delta * m_speed * NeonDuelTake.FPS) % Clip.FrameCount;
            if ((int)m_playhead != m_frame)
            {
                showFrame((int)m_playhead);
            }
        }
    }

    public override void _Input(InputEvent input)
    {
        if (m_index < 0 || input is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }
        if (key.CtrlPressed && key.Keycode == Key.S)
        {
            flush();
        }
        else if (m_note.HasFocus() || key.CtrlPressed || key.AltPressed || key.MetaPressed)
        {
            return; // Space and arrow keys edit text here, not the playhead.
        }
        else if (key.Keycode == Key.Space)
        {
            togglePlayback();
        }
        else if (key.Keycode is Key.Left or Key.Right)
        {
            seek(m_frame + (key.Keycode == Key.Left ? -1 : 1));
        }
        else
        {
            return;
        }
        GetViewport().SetInputAsHandled();
    }

    private void markDirty()
    {
        if (m_isSyncing || m_record is null)
        {
            return;
        }
        m_hasChanges = m_note.Text != (m_record.FrameNotes.GetValueOrDefault(m_frame) ?? "") || m_verdict.Selected != (int)m_record.Verdict;
        m_saveDelay = 0.65;
        status(m_hasChanges ? "等待保存…" : "暂无修改");
    }

    private void changeVerdict()
    {
        setPlaying(false);
        markDirty();
        flush();
    }

    private bool flush()
    {
        if (m_record is null)
        {
            return true;
        }
        // TextEdit can defer TextChanged until idle; a same-tick seek or close must still read the live buffer.
        var note = string.IsNullOrWhiteSpace(m_note.Text) ? "" : m_note.Text;
        m_hasChanges = note != (m_record.FrameNotes.GetValueOrDefault(m_frame) ?? "") || m_verdict.Selected != (int)m_record.Verdict;
        if (!m_hasChanges)
        {
            return true;
        }
        try
        {
            m_record.save(m_frame, note, (MotionVerdict)m_verdict.Selected);
            m_hasChanges = false;
            m_reload.Visible = false;
            status("已保存到本机");
            refreshHistory();
            return true;
        }
        catch (Exception error) when (fileError(error))
        {
            m_saveDelay = 0;
            setPlaying(false);
            status("未保存，请检查文件或复制意见后重读。", error);
            m_reload.Visible = true;
            return false;
        }
    }

    private void refreshHistory()
    {
        m_history.Clear();
        if (m_record is not null)
        {
            foreach (var (frame, text) in m_record.FrameNotes)
            {
                var index = m_history.AddItem($"F{frame:D3}   {text.Split('\n')[0]}");
                m_history.SetItemMetadata(index, frame);
                m_history.SetItemTooltip(index, text);
            }
        }
        m_count.Text = $"已标注帧   {m_history.ItemCount}";
        m_empty.Visible = m_history.ItemCount == 0;
        m_history.Visible = !m_empty.Visible;
    }

    private void status(string text, Exception? error = null)
    {
        m_status.Text = text;
        m_status.AddThemeColorOverride("font_color", error is null ? Muted : new Color("ffb084"));
        m_status.TooltipText = error?.Message ?? m_directory;
    }

    private static bool fileError(Exception ex) => ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException;
}
