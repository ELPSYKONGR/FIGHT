namespace FlashManFight.Core.Duel;

/// <summary>A single musical timing anchor driving an exchange's contact moment.</summary>
public readonly record struct MusicCue(float TimeSeconds, CueKind Kind, float SustainSeconds = 0f);

/// <summary>Musical blueprint representing analyzed beats, syncopations, accents, and sustains of an imported track.</summary>
public sealed record MusicCueSheet(string ID, string Title, float DurationSeconds, IReadOnlyList<MusicCue> Cues)
{
    /// <summary>
    /// Track A: Frame-accurate musical rhythm blueprint of reference/01_BV1WV411R7Rk_光剑决斗.mp4 (0:08.95 - 0:15.40).
    /// Reconstructs all 6 signature exchanges across the 52-cell reference grid:
    /// Low Slide vs Jump-Chop Blade Lock -> Cat-Crouch Dash Fan Whiff / Deep Duck -> Red 3-Hit Full-Moon Combo ->
    /// Rapid Close Vertical-Fan Parries -> Overhead Dome &amp; Horizontal Sweep -> Deep Lunge Thrust &amp; Martial-Arts Finisher.
    /// </summary>
    public static MusicCueSheet referenceMiddleSegment() => new(
        "song_a_reference",
        "Music A · 原片中段 1:1 复刻 (光剑决斗 0:08.95-0:15.40)",
        6.45f,
        [
            new(0.40f, CueKind.SustainLock, 1.02f),
            new(2.45f, CueKind.WeakSyncopation),
            new(2.77f, CueKind.StrongAccent),
            new(3.82f, CueKind.RapidBeat),
            new(4.26f, CueKind.WideSweep),
            new(5.15f, CueKind.PhraseClimax),
        ]);

    /// <summary>
    /// Track B: A completely different upbeat battle track with reversed structure:
    /// Opens with the climax deep-lunge thrust &amp; martial finisher, transitions into rapid close parries,
    /// wide dome sweep, mid-track ducked whiff role-swap, rising combo, and ends on a sustained blade-lock shove.
    /// Reuses the EXACT SAME exchange block library without modifying a single keyframe.
    /// </summary>
    public static MusicCueSheet upbeatRemixTrack() => new(
        "song_b_remixed",
        "Music B · 换新音乐重编排 (复用同一套高张力动作积木)",
        6.45f,
        [
            new(0.82f, CueKind.PhraseClimax),
            new(2.40f, CueKind.RapidBeat),
            new(2.90f, CueKind.WideSweep),
            new(4.18f, CueKind.WeakSyncopation),
            new(4.48f, CueKind.StrongAccent),
            new(5.72f, CueKind.SustainLock, 0.42f),
        ]);
}
