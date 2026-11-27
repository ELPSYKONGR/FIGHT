using FlashManFight.Core.ECS;
using Godot;

namespace FlashManFight.Desktop;

/// <summary>Composition root for a neutral fixture, not a combat or export preset.</summary>
public partial class ProbeScene : Node
{
    /// <summary>Godot callback: publish only the detached snapshot to the view.</summary>
    public override void _Ready()
    {
        var world = new ECSWorld();
        AddMarker("M03", 370, 159);
        AddMarker("M01", 92, 149);
        AddMarker("M02", 222, 94);
        var snapshot = StageSnapshotSystem.capture(world);
        GetNode<StageView>("StageView").showSnapshot(snapshot);
        GD.Print($"STAGE_PROBE_READY ids={string.Join(",", snapshot.Select(row => row.ID.Value))}");
        GD.Print($"STAGE_USER_DIR={OS.GetUserDataDir()}");

        // Fixture values are deliberately separate from any reviewed rule or asset.
        void AddMarker(string markerID, int worldX, int worldY)
        {
            var entityID = new EntityID(markerID);
            world.addEntity(entityID);
            world.setPosition(entityID, new StagePositionComponent(worldX, worldY));
        }
    }
}
