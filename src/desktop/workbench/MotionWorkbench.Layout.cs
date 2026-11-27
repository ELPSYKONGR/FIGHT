using FlashManFight.Core.Samples;
using Godot;
using static FlashManFight.Desktop.Workbench.WorkbenchStyle;

namespace FlashManFight.Desktop.Workbench;

public partial class MotionWorkbench
{
    private readonly List<Button> m_actions = [];
    private readonly List<Button> m_keys = [];
    private readonly MotionReviewStage m_stage = new() { ClipContents = true, SizeFlagsVertical = SizeFlags.ExpandFill };
    private readonly HSlider m_slider = new() { Step = 1, Scrollable = false, CustomMinimumSize = new(0, 24) };
    private readonly TextEdit m_note = new() { WrapMode = TextEdit.LineWrappingMode.Boundary, PlaceholderText = "这一帧有什么需要调整？", CustomMinimumSize = new(0, 108) };
    private readonly ItemList m_history = new() { AllowReselect = true, SizeFlagsVertical = SizeFlags.ExpandFill, CustomMinimumSize = new(0, 58) };
    private readonly OptionButton m_verdict = new();
    private readonly Label m_title = label("", 25);
    private readonly Label m_meta = label("", 13, Muted);
    private readonly Label m_frameLabel = label("", 17, Accent);
    private readonly Label m_measure = label("", 13, Muted);
    private readonly Label m_focus = label("", 14, Muted);
    private readonly Label m_noteTitle = label("", 15);
    private readonly Label m_count = label("", 14, Muted);
    private readonly Label m_status = label("", 13, Muted);
    private readonly Label m_empty = label("还没有帧意见", 14, Muted);
    private readonly HBoxContainer m_landmarks = row(5);
    private readonly Button m_play = new();
    private readonly Button m_save = new() { Text = "保存意见" };
    private readonly Button m_reload = new() { Text = "放弃未存修改并重读", Visible = false };
    private Texture2D m_playIcon = null!;
    private Texture2D m_pauseIcon = null!;

    private void buildLayout()
    {
        Theme = theme();
        var root = column(0);
        AddChild(root);
        root.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var head = panel(new Color("191c20"), 22, 9);
        root.AddChild(head);
        var bar = row(17);
        head.AddChild(bar);
        bar.AddChild(label("FIGHT", 22, Accent));
        bar.AddChild(new VSeparator());
        bar.AddChild(label("动作工作台", 19));
        bar.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        bar.AddChild(label("霓虹交锋  /  单人拆片", 14, Muted));

        var body = row(1);
        body.SizeFlagsVertical = SizeFlags.ExpandFill;
        root.AddChild(body);
        var library = Section(Rail, 170, 13, 16, 5);
        var stage = Section(Canvas, 0, 18, 14, 8);
        var notes = Section(Rail, 238, 16, 16, 8);
        buildLibrary(library);
        buildStage(stage);
        buildInspector(notes);

        VBoxContainer Section(Color color, int width, int side, int top, int gap)
        {
            var surface = panel(color, side, top);
            surface.CustomMinimumSize = new(width, 0);
            if (width == 0)
            {
                surface.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            }
            body.AddChild(surface);
            var group = column(gap);
            surface.AddChild(group);
            return group;
        }
    }

    private void buildLibrary(VBoxContainer list)
    {
        list.AddChild(label("动作目录", 19));
        for (var i = 0; i < MotionReviewClip.All.Count; i++)
        {
            var index = i;
            var clip = MotionReviewClip.All[i];
            if (i == 0 || MotionReviewClip.All[i - 1].Track != clip.Track)
            {
                list.AddChild(new Control { CustomMinimumSize = new(0, 9) });
                var cyan = clip.Track == NeonDuelTake.Cyan;
                list.AddChild(label(cyan ? "青方  /  01" : "红方  /  02", 14, new Color(cyan ? "7adee7" : "ffa0a6")));
            }
            var button = new Button
            {
                Text = clip.Name,
                Alignment = HorizontalAlignment.Left,
                ToggleMode = true,
                CustomMinimumSize = new(0, 39),
                TooltipText = $"{clip.ID}  ·  源帧 {clip.FirstFrame:D3}–{clip.LastFrame:D3}"
            };
            button.Pressed += () => selectClip(index);
            list.AddChild(button);
            m_actions.Add(button);
        }
        list.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill });
        list.AddChild(new HSeparator());
        list.AddChild(label($"6 段  ·  {NeonDuelTake.FPS} FPS", 14, Muted));
        list.AddChild(label(NeonDuelTake.REVISION, 12, Muted));
    }

    private void buildStage(VBoxContainer column)
    {
        var title = row(10);
        column.AddChild(title);
        title.AddChild(m_title);
        title.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        title.AddChild(m_meta);
        column.AddChild(m_stage);
        var overlays = row(6);
        column.AddChild(overlays);
        Toggle("握点与脚位", true, "金圈为握点；脚下金线表示距地面不超过 1 px，不代表承重。", on => m_stage.AreMarkersVisible = on);
        Toggle("剑尖轨迹", false, "从本段首帧到当前帧的剑尖轨迹。", on => m_stage.IsTrailVisible = on);
        Toggle("姿态近景", false, "跟随当前姿态放大；关闭后使用固定机位检查位移。", on => m_stage.IsCloseUp = on);
        overlays.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        overlays.AddChild(m_measure);
        column.AddChild(new HSeparator());
        var transport = row(6);
        column.AddChild(transport);
        m_playIcon = icon("play");
        m_pauseIcon = icon("pause");
        m_play.CustomMinimumSize = new(84, 34);
        m_play.TooltipText = "循环播放 / 暂停（空格）";
        m_play.Pressed += togglePlayback;
        transport.AddChild(m_play);
        Step("step-back", "上一帧（←）", -1);
        Step("step-forward", "下一帧（→）", 1);
        var speed = new OptionButton { TooltipText = "回放速度" };
        foreach (var value in new[] { "0.25×", "0.5×", "1×" })
        {
            speed.AddItem(value);
        }
        speed.Select(1);
        speed.ItemSelected += index => m_speed = index == 0 ? 0.25 : index == 1 ? 0.5 : 1;
        transport.AddChild(speed);
        transport.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        transport.AddChild(m_frameLabel);
        column.AddChild(m_slider);
        m_slider.ValueChanged += value => seek((int)value);
        column.AddChild(label("关键姿态", 14, Muted));
        column.AddChild(m_landmarks);

        void Toggle(string text, bool initial, string tip, Action<bool> set)
        {
            var button = new Button { Text = text, ToggleMode = true, ButtonPressed = initial, TooltipText = tip };
            button.Toggled += on =>
            {
                set(on);
                m_stage.QueueRedraw();
            };
            overlays.AddChild(button);
        }

        void Step(string glyph, string tip, int by)
        {
            var button = new Button
            {
                Icon = icon(glyph),
                TooltipText = tip,
                CustomMinimumSize = new(40, 34),
                AccessibilityName = tip,
                IconAlignment = HorizontalAlignment.Center
            };
            button.Pressed += () => seek(m_frame + by);
            transport.AddChild(button);
        }
    }

    private void buildInspector(VBoxContainer side)
    {
        side.AddChild(label("评审记录", 19));
        side.AddChild(label("动作结论", 14, Muted));
        foreach (var text in new[] { "待评审", "需修改", "通过" })
        {
            m_verdict.AddItem(text);
        }
        m_verdict.ItemSelected += _ => changeVerdict();
        side.AddChild(m_verdict);
        m_focus.AutowrapMode = TextServer.AutowrapMode.Arbitrary;
        m_focus.CustomMinimumSize = new(0, 51);
        side.AddChild(m_focus);
        side.AddChild(new HSeparator());
        side.AddChild(m_noteTitle);
        m_note.FocusEntered += () => setPlaying(false);
        m_note.TextChanged += markDirty;
        side.AddChild(m_note);
        m_save.Icon = icon("save");
        m_save.TooltipText = "保存本帧意见（Ctrl+S）；停止输入或切帧时也会保存。";
        m_save.Pressed += () => flush();
        side.AddChild(m_save);
        m_status.AutowrapMode = TextServer.AutowrapMode.Arbitrary;
        side.AddChild(m_status);
        m_reload.Pressed += () => selectClip(m_index, true);
        side.AddChild(m_reload);
        side.AddChild(new HSeparator());
        side.AddChild(m_count);
        m_history.ItemSelected += index => seek(m_history.GetItemMetadata((int)index).AsInt32());
        side.AddChild(m_empty);
        side.AddChild(m_history);
    }
}
