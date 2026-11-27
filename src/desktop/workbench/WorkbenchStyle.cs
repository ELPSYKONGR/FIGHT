using Godot;

namespace FlashManFight.Desktop.Workbench;

internal static class WorkbenchStyle
{
    internal static Color Ink { get; } = new("eff1f1");
    internal static Color Muted { get; } = new("b1b9bd");
    internal static Color Accent { get; } = new("8ce4d0");
    internal static Color Rail { get; } = new("24272c");
    internal static Color Canvas { get; } = new("202328");

    internal static StyleBoxFlat box(Color color, int radius = 0, int horizontal = 0, int vertical = 0)
    {
        var style = new StyleBoxFlat
        {
            BgColor = color,
            ContentMarginLeft = horizontal,
            ContentMarginRight = horizontal,
            ContentMarginTop = vertical,
            ContentMarginBottom = vertical
        };
        style.SetCornerRadiusAll(radius);
        return style;
    }

    internal static Theme theme()
    {
        var theme = new Theme
        {
            DefaultFont = new SystemFont { FontNames = ["Microsoft YaHei UI", "Microsoft YaHei", "Noto Sans CJK SC", "Segoe UI"] },
            DefaultFontSize = 15
        };
        foreach (var type in new[] { "Button", "OptionButton" })
        {
            theme.SetStylebox("normal", type, box(new Color("34383e"), 4, 10, 5));
            theme.SetStylebox("hover", type, box(new Color("444c51"), 4, 10, 5));
            theme.SetStylebox("pressed", type, box(new Color("345952"), 4, 10, 5));
            theme.SetStylebox("hover_pressed", type, box(new Color("42675e"), 4, 10, 5));
            theme.SetStylebox("disabled", type, box(new Color("2a2d32"), 4, 10, 5));
            theme.SetColor("font_color", type, Ink);
            theme.SetColor("font_pressed_color", type, Accent);
        }
        var focus = box(Colors.Transparent, 4);
        focus.DrawCenter = false;
        focus.BorderColor = Accent;
        focus.SetBorderWidthAll(2);
        foreach (var type in new[] { "Button", "OptionButton", "TextEdit", "ItemList" })
        {
            theme.SetStylebox("focus", type, focus);
        }
        foreach (var type in new[] { "TextEdit", "ItemList" })
        {
            var well = box(new Color("1c2025"), 4, 10, 8);
            well.SetBorderWidthAll(1);
            well.BorderColor = new Color("465052");
            theme.SetStylebox(type == "ItemList" ? "panel" : "normal", type, well);
        }
        theme.SetColor("font_placeholder_color", "TextEdit", Muted);
        theme.SetColor("font_color", "Label", Ink);
        return theme;
    }

    internal static Label label(string text, int size = 15, Color? tint = null)
    {
        var label = new Label { Text = text, VerticalAlignment = VerticalAlignment.Center };
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", tint ?? Ink);
        return label;
    }

    internal static PanelContainer panel(Color color, int horizontal, int vertical)
    {
        var panel = new PanelContainer();
        panel.AddThemeStyleboxOverride("panel", box(color, 0, horizontal, vertical));
        return panel;
    }

    internal static VBoxContainer column(int gap)
    {
        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", gap);
        return column;
    }

    internal static HBoxContainer row(int gap)
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", gap);
        return row;
    }

    internal static Texture2D icon(string name)
    {
        // Load the shipped SVG directly, including on a clean checkout without an editor import pass.
        var svg = Godot.FileAccess.GetFileAsString($"res://workbench/icons/{name}.svg").Replace("currentColor", "#ffffff");
        using var image = new Image();
        if (image.LoadSvgFromString(svg, 0.75f) != Error.Ok)
        {
            throw new InvalidDataException($"Missing workbench icon: {name}");
        }
        return ImageTexture.CreateFromImage(image);
    }
}
