namespace FlashManFight.Core.Duel;

/// <summary>Confirmed visual/audio combat event emitted by the choreographer at exact musical anchor frames.</summary>
public readonly record struct DuelEvent(
    float Frame,
    ExchangeImpact Kind,
    Vec2 WorldPoint,
    float DurationFrames,
    string BlockID,
    bool BlueIsLead);

/// <summary>Scheduled segment span for timeline HUD inspection and verification.</summary>
public readonly record struct ScheduledSpan(
    string BlockID,
    string Title,
    float StartFrame,
    float AnchorFrame,
    float EndFrame,
    bool BlueIsLead,
    bool IsHold);

/// <summary>Compiled two-actor duel timeline ready for deterministic verification, preview, and video export.</summary>
public sealed class CompiledDuel(
    MusicCueSheet sheet,
    MonotoneCurve blueCurve,
    MonotoneCurve redCurve,
    IReadOnlyList<DuelEvent> events,
    IReadOnlyList<ScheduledSpan> spans,
    float totalFrames)
{
    public const float FPS = 60f;
    private const float BREATH_AMP = 1.4f;

    public MusicCueSheet Sheet { get; } = sheet;

    public MonotoneCurve BlueCurve { get; } = blueCurve;

    public MonotoneCurve RedCurve { get; } = redCurve;

    public IReadOnlyList<DuelEvent> Events { get; } = events;

    public IReadOnlyList<ScheduledSpan> Spans { get; } = spans;

    public float TotalFrames { get; } = totalFrames;

    public (StickPose Blue, StickPose Red) sample(float frame)
    {
        var f = Math.Clamp(frame, 0f, TotalFrames);
        var blue = BlueCurve.sample(f);
        var red = RedCurve.sample(f);
        var span = spanAt(f);
        if (span.IsHold)
        {
            var breath = BREATH_AMP * MathF.Sin(MathF.Tau * f / 64f);
            blue = blue with
            {
                HipY = blue.HipY - breath
            };
            red = red with
            {
                HipY = red.HipY - breath * .85f
            };
        }
        return (blue, red);
    }

    public ScheduledSpan spanAt(float frame) =>
        Spans.FirstOrDefault(s => frame >= s.StartFrame && frame < s.EndFrame, Spans[^1]);
}

/// <summary>
/// Music-driven two-actor choreographer:
/// Selects compatible exchange blocks on the L1 stance graph, flips Lead/Follow roles on initiative changes,
/// back-calculates start frames from ContactFrame to hit musical beats, and stitches world X displacements seamlessly.
/// </summary>
public static class DuelChoreographer
{
    public static CompiledDuel compose(MusicCueSheet sheet)
    {
        var totalFrames = MathF.Round(sheet.DurationSeconds * CompiledDuel.FPS);
        var stance = DuelStance.FarGuard;
        var blueIsLead = true;
        var centerX = 0f;
        var cursor = 0f;
        var lastCombatId = string.Empty;

        var (initLead, initFollow) = SaberDuelLibrary.farGuardPoses();
        var blueKeys = new List<(float Frame, StickPose Key)> { (0f, initLead) };
        var redKeys = new List<(float Frame, StickPose Key)> { (0f, initFollow) };
        var events = new List<DuelEvent>();
        var spans = new List<ScheduledSpan>();

        foreach (var cue in sheet.Cues)
        {
            var anchorFrame = MathF.Round(cue.TimeSeconds * CompiledDuel.FPS);
            var wantsFar = cue.Kind is CueKind.SustainLock or CueKind.WeakSyncopation;

            // 1. Insert automatic L1 stance transition bridge whenever current stance differs from target domain
            if (stance == DuelStance.MartialStandoff)
            {
                var recover = wantsFar ? SaberDuelLibrary.martialToFarBlock() : SaberDuelLibrary.martialToCloseBlock();
                var bridgeStart = MathF.Max(cursor, anchorFrame - 28f - recover.TotalFrames);
                AppendHoldIfGap(bridgeStart);
                AppendBlock(recover, bridgeStart, 1f);
            }
            if (wantsFar && stance == DuelStance.CloseGuard)
            {
                var stepOut = SaberDuelLibrary.stepOutBlock();
                var bridgeStart = MathF.Max(cursor, anchorFrame - 20f - stepOut.TotalFrames);
                AppendHoldIfGap(bridgeStart);
                AppendBlock(stepOut, bridgeStart, 1f);
            }
            else if (!wantsFar && stance == DuelStance.FarGuard)
            {
                var stepIn = SaberDuelLibrary.stepInBlock();
                var bridgeStart = MathF.Max(cursor, anchorFrame - 16f - stepIn.TotalFrames);
                AppendHoldIfGap(bridgeStart);
                AppendBlock(stepIn, bridgeStart, 1f);
            }

            // 2. Pick highest-scoring compatible combat block from the reusable asset pool
            var block = selectBlock(stance, cue, lastCombatId);
            var avail = anchorFrame - cursor;
            var timeScale = 1f;
            if (avail < block.ContactFrame)
            {
                timeScale = Math.Clamp(avail / MathF.Max(1f, block.ContactFrame), 0.72f, 1f);
            }
            var scaledContact = MathF.Round(block.ContactFrame * timeScale);
            var startFrame = MathF.Max(cursor, anchorFrame - scaledContact);

            AppendHoldIfGap(startFrame);
            AppendBlock(block, startFrame, timeScale);
            lastCombatId = block.ID;
        }

        if (cursor < totalFrames)
        {
            AppendHoldIfGap(totalFrames);
        }

        return new CompiledDuel(
            sheet,
            new MonotoneCurve(blueKeys),
            new MonotoneCurve(redKeys),
            events,
            spans,
            MathF.Max(totalFrames, cursor));

        void AppendHoldIfGap(float untilFrame)
        {
            if (untilFrame - cursor < 1f)
            {
                return;
            }
            var endBlue = blueKeys[^1].Key;
            var endRed = redKeys[^1].Key;
            blueKeys.Add((untilFrame, endBlue));
            redKeys.Add((untilFrame, endRed));
            spans.Add(new ScheduledSpan("HOLD", "架势蓄力对峙", cursor, cursor, untilFrame, blueIsLead, true));
            cursor = untilFrame;
        }

        void AppendBlock(DuelExchangeBlock block, float start, float scale)
        {
            var leadMapped = mapTrack(block.LeadKeys, blueIsLead, centerX, start, scale);
            var followMapped = mapTrack(block.FollowKeys, blueIsLead, centerX, start, scale);
            var bTrack = blueIsLead ? leadMapped : followMapped;
            var rTrack = blueIsLead ? followMapped : leadMapped;

            foreach (var (f, pose) in bTrack.Skip(1))
            {
                blueKeys.Add((f, pose));
            }
            foreach (var (f, pose) in rTrack.Skip(1))
            {
                redKeys.Add((f, pose));
            }

            var contactAbs = start + MathF.Round(block.ContactFrame * scale);
            var endAbs = bTrack[^1].Frame;
            var curveB = new MonotoneCurve(bTrack);
            var curveR = new MonotoneCurve(rTrack);

            if (block.Impact != ExchangeImpact.None)
            {
                EmitEventAt(contactAbs, block.Impact);
            }
            if (block.ExtraContacts is not null)
            {
                foreach (var sub in block.ExtraContacts)
                {
                    var subAbs = Math.Clamp(start + MathF.Round(sub.LocalFrame * scale), start + 1f, endAbs - 1f);
                    EmitEventAt(subAbs, sub.Kind);
                }
            }

            spans.Add(new ScheduledSpan(block.ID, block.Title, start, contactAbs, endAbs, blueIsLead, false));

            var dir = blueIsLead ? 1f : -1f;
            centerX += dir * block.StageAdvanceX;
            stance = block.ExitStance;
            if (block.SwapsInitiative)
            {
                blueIsLead = !blueIsLead;
            }
            cursor = endAbs;

            void EmitEventAt(float frameAbs, ExchangeImpact kind)
            {
                var rigB = StickRig.solve(curveB.sample(frameAbs));
                var rigR = StickRig.solve(curveR.sample(frameAbs));
                var (_, mid) = Vec2.segmentToSegmentClosest(rigB.Emitter, rigB.Tip, rigR.Emitter, rigR.Tip);
                var lockDur = kind == ExchangeImpact.BladeLockStart
                    ? MathF.Max(0f, (block.TotalFrames - block.ContactFrame - 20f) * scale)
                    : 0f;
                events.Add(new DuelEvent(frameAbs, kind, mid, lockDur, block.ID, blueIsLead));
                if (lockDur > 0f)
                {
                    events.Add(new DuelEvent(frameAbs + lockDur, ExchangeImpact.BladeLockBreak, mid, 0f, block.ID, blueIsLead));
                }
            }
        }
    }

    private static DuelExchangeBlock selectBlock(DuelStance stance, MusicCue cue, string lastId)
    {
        if (cue.Kind == CueKind.SustainLock && stance == DuelStance.FarGuard)
        {
            var sustainFrames = MathF.Max(24f, cue.SustainSeconds * CompiledDuel.FPS);
            return SaberDuelLibrary.createClashLock(sustainFrames);
        }

        var pool = SaberDuelLibrary.standardBlocks()
            .Where(b => !b.ID.StartsWith("EX_00_", StringComparison.Ordinal) && b.EntryStance == stance)
            .ToList();

        var best = pool[0];
        var bestScore = float.MinValue;
        foreach (var candidate in pool)
        {
            var score = 0f;
            var prefIndex = candidate.PreferredCues.ToList().IndexOf(cue.Kind);
            if (prefIndex == 0)
            {
                score += 100f;
            }
            else if (prefIndex > 0)
            {
                score += 60f;
            }
            if (candidate.ID == lastId)
            {
                score -= 50f;
            }
            if (score > bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }
        return best;
    }

    private static List<(float Frame, StickPose Key)> mapTrack(
        IReadOnlyList<(float Frame, StickPose Key)> rawKeys,
        bool blueIsLead,
        float centerX,
        float startFrame,
        float timeScale)
    {
        var list = new List<(float Frame, StickPose Key)>(rawKeys.Count);
        for (var i = 0; i < rawKeys.Count; i++)
        {
            var (localF, key) = rawKeys[i];
            var transformed = blueIsLead ? key : key.mirror();
            transformed = transformed.shift(centerX);
            var absF = i == 0 ? startFrame : startFrame + MathF.Max(1f, MathF.Round(localF * timeScale));
            if (list.Count > 0 && absF <= list[^1].Frame)
            {
                absF = list[^1].Frame + 1f;
            }
            list.Add((absF, transformed));
        }
        return list;
    }
}
