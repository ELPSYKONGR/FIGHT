namespace FlashManFight.Core.ECS;

/// <summary>Pure position data in world pixels, not viewport or screen coordinates.</summary>
public readonly record struct StagePositionComponent
{
    public int WorldX
    {
        get;
    }

    public int WorldY
    {
        get;
    }

    /// <summary>Construct one immutable probe position; quantization is not a product rule.</summary>
    public StagePositionComponent(int worldX, int worldY)
    {
        WorldX = worldX;
        WorldY = worldY;
    }
}
