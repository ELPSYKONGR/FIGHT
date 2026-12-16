namespace FlashManFight.Core.Duel;

/// <summary>L1 shared duel boundary stances acting as sockets between reusable exchange blocks.</summary>
public enum DuelStance
{
    FarGuard,
    CloseGuard,
    DuckCounterReady,
    MartialStandoff,
}

/// <summary>High-level musical cue categories driving exchange block selection and timing alignment.</summary>
public enum CueKind
{
    SustainLock,
    WeakSyncopation,
    StrongAccent,
    RapidBeat,
    WideSweep,
    PhraseClimax,
}

/// <summary>Outcome feedback type emitted at an exchange's anchor frame.</summary>
public enum ExchangeImpact
{
    None,
    WhiffWhoosh,
    ClashMedium,
    ClashHeavy,
    BladeLockStart,
    BladeLockBreak,
}

/// <summary>Additional combat hit or whiff inside a multi-hit combo exchange block (offset relative to block start).</summary>
public readonly record struct SubContact(float LocalFrame, ExchangeImpact Kind);

/// <summary>
/// A reusable two-actor combat building block extracted from the reference duel.
/// Authored in canonical coordinates around X = 0 (Lead on left facing +1, Follow on right facing -1).
/// Can be mirrored for role reversal, shifted along world X, and anchored to any musical beat via ContactFrame.
/// </summary>
public sealed record DuelExchangeBlock(
    string ID,
    string Title,
    DuelStance EntryStance,
    DuelStance ExitStance,
    float ContactFrame,
    float TotalFrames,
    float StageAdvanceX,
    bool SwapsInitiative,
    ExchangeImpact Impact,
    IReadOnlyList<CueKind> PreferredCues,
    IReadOnlyList<(float Frame, StickPose Key)> LeadKeys,
    IReadOnlyList<(float Frame, StickPose Key)> FollowKeys,
    IReadOnlyList<SubContact>? ExtraContacts = null);
