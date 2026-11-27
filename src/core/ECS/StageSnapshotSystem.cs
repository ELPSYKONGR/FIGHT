namespace FlashManFight.Core.ECS;

/// <summary>Projects positioned entities into a detached, deterministic presentation input.</summary>
public static class StageSnapshotSystem
{
    /// <summary>Ordinal ID order is independent of locale and dictionary insertion order.</summary>
    public static IReadOnlyList<(EntityID ID, StagePositionComponent Position)> capture(ECSWorld world)
    {
        var rows = world.Positions.OrderBy(pair => pair.Key.Value, StringComparer.Ordinal)
            .Select(pair => (pair.Key, pair.Value)).ToArray();
        return Array.AsReadOnly(rows);
    }
}
