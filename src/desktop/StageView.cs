using FlashManFight.Core.ECS;
using Godot;

namespace FlashManFight.Desktop;

/// <summary>Read-only stage renderer. No ECSWorld, rule resolver or writable store is passed in.</summary>
public partial class StageView : Node2D
{
    private IReadOnlyList<(EntityID ID, StagePositionComponent Position)> m_snapshot = [];

    /// <summary>Replace the displayed revision without gaining write access to the simulation.</summary>
    public void showSnapshot(IReadOnlyList<(EntityID ID, StagePositionComponent Position)> snapshot)
    {
        m_snapshot = snapshot;
        QueueRedraw();
    }

    /// <summary>Godot callback; draw world-space fiducials for the technical image probe.</summary>
    public override void _Draw()
    {
        var ink = new Color("e7eae5");
        var guide = new Color("515a5c");
        var marker = new Color("a9df78");
        DrawString(ThemeDB.FallbackFont, new Vector2(22, 35), "FIGHT  /  STAGE PROBE", fontSize: 16, modulate: ink);
        DrawLine(new Vector2(22, 50), new Vector2(458, 50), guide);
        DrawLine(new Vector2(22, 210), new Vector2(458, 210), guide);
        foreach (var row in m_snapshot)
        {
            var center = new Vector2(row.Position.WorldX, row.Position.WorldY);
            DrawLine(center, new Vector2(center.X, 210), guide);
            DrawCircle(center, 5, marker);
            DrawString(ThemeDB.FallbackFont, center + new Vector2(10, -7), row.ID.Value, fontSize: 14, modulate: ink);
        }
    }
}
