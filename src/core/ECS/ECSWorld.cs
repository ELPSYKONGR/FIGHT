namespace FlashManFight.Core.ECS;

/// <summary>Owns entity membership and the probe's one typed component store.</summary>
public sealed class ECSWorld
{
    private readonly HashSet<EntityID> m_entities = new();
    private readonly Dictionary<EntityID, StagePositionComponent> m_positions = new();

    internal IReadOnlyDictionary<EntityID, StagePositionComponent> Positions => m_positions;

    /// <summary>Registration is explicit: duplicate IDs must not merge two entities.</summary>
    public void addEntity(EntityID entityID)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityID.Value); // also rejects default(EntityID)
        if (!m_entities.Add(entityID))
        {
            throw new ArgumentException($"Duplicate entity: {entityID.Value}", nameof(entityID));
        }
    }

    /// <summary>Attach or replace a position, never create an actor as a side effect.</summary>
    public void setPosition(EntityID entityID, StagePositionComponent position)
    {
        if (!m_entities.Contains(entityID))
        {
            throw new KeyNotFoundException($"Unknown entity: {entityID.Value}");
        }
        m_positions[entityID] = position;
    }
}
