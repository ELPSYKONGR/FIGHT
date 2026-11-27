namespace FlashManFight.Core.ECS;

/// <summary>A caller-assigned logical ID, independent of roles, nodes and insertion order.</summary>
public readonly record struct EntityID
{
    public string Value
    {
        get;
    }

    /// <summary>Preserve the exact case of the source ID; never mint one implicitly.</summary>
    public EntityID(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }
}
