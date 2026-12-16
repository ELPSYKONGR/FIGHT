namespace FlashManFight.Core.Duel;

/// <summary>
/// High-tension library of reusable two-actor lightsaber exchange blocks faithfully distilled from
/// reference/01_BV1WV411R7Rk_光剑决斗.mp4 (0:08.95 - 0:15.40 Blue vs Red 1v1 segment, 52-cell reference grid).
/// </summary>
public static class SaberDuelLibrary
{
    public const float FAR_OFFSET = 252f;
    public const float CLOSE_OFFSET = 104f;

    /// <summary>
    /// Far standoff matching Grid Row 3 Cells 1-4:
    /// Lead in deep predatory cat-crouch with extended rear leg &amp; saber angled back; Follow poised in wide low guard.
    /// </summary>
    public static (StickPose Lead, StickPose Follow) farGuardPoses() =>
    (
        pose(-FAR_OFFSET, -80, 36, 8, -196, 0, -342, 0, 6, -30, -126, 0f, 110, -48, 1, back: true),
        pose(FAR_OFFSET, -96, 18, 4, 204, 0, 328, 0, 44, -36, -58, 1f, 34, -36, -1)
    );

    /// <summary>Low-slung wide combat guard with taut extended rear legs matching reference silhouettes.</summary>
    public static (StickPose Lead, StickPose Follow) closeGuardPoses() =>
    (
        pose(-CLOSE_OFFSET, -92, 22, 5, -54, 0, -186, 0, 50, -32, -50, 1f, 38, -32, 1),
        pose(CLOSE_OFFSET, -92, 20, 5, 54, 0, 186, 0, 48, -32, -52, 1f, 36, -32, -1)
    );

    /// <summary>Grid Cell 20: Whiffing attacker coiled high vs defender crouched ultra-low with taut rear leg.</summary>
    public static (StickPose Lead, StickPose Follow) duckCounterPoses() =>
    (
        pose(-82, -102, 8, 2, -36, 0, -162, 0, 28, -96, -132, .8f, 20, -88, 1, back: true),
        pose(112, -68, 46, 10, 62, 0, 212, 0, 26, -18, -172, .6f, 52, -16, -1, back: true)
    );

    /// <summary>
    /// Grid Cells 47-52 iconic martial-arts finisher stance:
    /// Defender (Follow) holds wide taut lunge with empty arm extended straight horizontally and saber angled down-back;
    /// Attacker (Lead) poised in wide guarded retreat.
    /// </summary>
    public static (StickPose Lead, StickPose Follow) martialStandoffPoses() =>
    (
        pose(-182, -94, 15, 4, -132, 0, -258, 0, 32, -32, 26, 1f, 44, -36, 1),
        pose(156, -88, 20, 4, 98, 0, 240, 0, -14, -26, 154, 0f, 110, -65.7785f, -1)
    );

    /// <summary>
    /// Grid Cells 1-14: Low ground-grazing slide-in vs high airborne jump-chop ->
    /// tight diagonal-aligned blade lock (Cells 5-12) -> simultaneous huge floor-skimming fan shove apart (Cell 13).
    /// </summary>
    public static DuelExchangeBlock createClashLock(float sustainFrames)
    {
        var holdFrames = Math.Clamp(MathF.Round(sustainFrames), 24f, 96f);
        var (leadStart, followStart) = farGuardPoses();

        var lead = new List<(float Frame, StickPose Key)>
        {
            (0, leadStart),
            // Cell 2-3: Ultra-low sprint/slide entry, rear leg stretched taut, left hand grazing floor
            (8, pose(-214, -68, 46, 10, -156, 12, -314, 6, 68, -22, 24, 0f, 42, 4, 1, airborne: true)),
            (16, pose(-138, -76, 38, 8, -80, 10, -234, 8, 74, -62, 36, .8f, 56, -54, 1, airborne: true)),
            // Cell 4 (F24): High-leverage downward diagonal press (+46 deg) locking along the exact same diagonal as Follow!
            (24, pose(-72, -88, 32, 6, -18, 0, -164, 0, 62, -78, 46, 1f, 50, -72, 1)),
            (29, pose(-74, -89, 31, 6, -18, 0, -164, 0, 61, -78, 46, 1f, 49, -72, 1)),
        };

        var follow = new List<(float Frame, StickPose Key)>
        {
            (0, followStart),
            // Cell 2-3: High coiled leap from right with wide forward-extended two-handed chop
            (7, pose(226, -116, 6, -2, 184, 18, 286, 20, 38, -98, -124, 1f, 28, -90, -1, back: true, airborne: true)),
            (14, pose(154, -134, 14, 0, 108, 26, 212, 30, 74, -84, -72, 1f, 56, -76, -1, airborne: true)),
            (19, pose(104, -106, 24, 4, 52, 12, 182, 14, 72, -44, -52, 1f, 54, -40, -1, airborne: true)),
            // Cell 4 (F24): Low-to-high diagonal brace (-46 deg) aligning flush against Lead's +46 deg blade!
            (24, pose(104, -88, 30, 6, 52, 0, 192, 0, 72, -34, -46, 1f, 58, -34, -1)),
            (29, pose(106, -89, 29, 6, 52, 0, 192, 0, 71, -34, -47, 1f, 57, -34, -1)),
        };

        // Cells 5-12: Tense leaning struggle with high/low leverage shifts
        var t = 29f;
        var lockEnd = 24f + holdFrames;
        var pulse = 0;
        while (t + 8f < lockEnd)
        {
            t += 8f;
            var highPress = pulse % 3 == 2;
            var push = (pulse % 2 == 0 ? 3.5f : -3.0f);
            var lGy = highPress ? -84f : -78f;
            var fGy = highPress ? -44f : -34f;
            var angShift = highPress ? -6f : (pulse % 2 == 0 ? 2f : -2f);
            lead.Add((t, pose(-73 + push, highPress ? -92 : -88, 31, 6, -18, 0, -160, 0, 62, lGy, 46 + angShift, 1f, 50, lGy + 6, 1)));
            follow.Add((t, pose(105 + push, highPress ? -92 : -88, 29, 6, 52, 0, 192, 0, 72, fGy, -46 - angShift, 1f, 58, fGy, -1)));
            pulse++;
        }

        // Cell 13-14: Huge floor-skimming downward-outward smear fans & dynamic slide-hop apart to edges!
        var b0 = lockEnd;
        lead.Add((b0, pose(-70, -86, 33, 6, -18, 0, -160, 0, 64, -76, 44, 1f, 50, -70, 1)));
        lead.Add((b0 + 6, pose(-132, -86, 30, 6, -82, 12, -218, 12, 64, -46, -38, .4f, 42, -32, 1, airborne: true)));
        lead.Add((b0 + 12, pose(-198, -83, 34, 8, -148, 12, -286, 12, 18, -32, -108, 0f, 92, -34, 1, back: true, airborne: true)));
        lead.Add((b0 + 17, pose(-242, -81, 36, 8, -196, 4, -334, 6, 8, -26, -124, 0f, 96, -34, 1, back: true, airborne: true)));
        lead.Add((b0 + 20, leadStart));

        follow.Add((b0, pose(104, -86, 31, 6, 52, 0, 192, 0, 74, -34, -44, 1f, 60, -34, -1)));
        // Follow whips a massive 98-deg red-white floor-skimming crescent (-44 -> +54)!
        follow.Add((b0 + 6, pose(134, -90, 26, 5, 84, 12, 218, 12, 62, -40, 54, .3f, 38, -30, -1, airborne: true)));
        follow.Add((b0 + 12, pose(198, -94, 21, 5, 148, 12, 280, 12, 48, -36, -12, .8f, 36, -34, -1, airborne: true)));
        follow.Add((b0 + 17, pose(242, -95, 19, 4, 204, 4, 320, 6, 44, -36, -50, 1f, 34, -36, -1, airborne: true)));
        follow.Add((b0 + 20, followStart));

        return buildBlock(
            "EX_01_SlideClashLock",
            "滑铲飞劈·重压锁剑与双扫震退",
            DuelStance.FarGuard,
            DuelStance.FarGuard,
            24f,
            b0 + 20f,
            0f,
            false,
            ExchangeImpact.BladeLockStart,
            [CueKind.SustainLock],
            lead,
            follow);
    }

    /// <summary>
    /// Grid Cells 15-20: Predatory cat-crouch coil -> explosive full-stage sprint &amp; 140-deg upward cyan fan slash
    /// whiffing cleanly over Follow's ultra-low horizontal duck. Swaps initiative to Follow!
    /// </summary>
    public static DuelExchangeBlock whiffDuckBlock()
    {
        var (l0, f0) = farGuardPoses();
        var (lEnd, fEnd) = duckCounterPoses();

        return buildBlock(
            "EX_02_CatDashWhiff",
            "猫步暴起·满弓上撩挥空与贴地潜避",
            DuelStance.FarGuard,
            DuelStance.DuckCounterReady,
            32f,
            42f,
            0f,
            true,
            ExchangeImpact.WhiffWhoosh,
            [CueKind.WeakSyncopation],
            [
                (0, l0),
                // Cells 16-18: Coils even lower in taut cat-stance before explosive launch
                (14, pose(-252, -75, 40, 9, -196, 0, -342, 0, 4, -24, -132, 0f, 98, -32, 1, back: true)),
                // Cell 19: Blistering dash across the stage, dragging blade from low (+34) into huge upward crescent (-54 -> -132)
                (22, pose(-172, -84, 34, 7, -114, 14, -252, 16, 44, -26, 34, .5f, 38, -24, 1, back: true, airborne: true)),
                (28, pose(-108, -90, 24, 5, -52, 10, -184, 12, 66, -28, 6, .8f, 46, -26, 1, airborne: true)),
                (32, pose(-86, -98, 16, 3, -36, 0, -162, 6, 62, -58, -54, .9f, 44, -52, 1)),
                (37, pose(-83, -101, 10, 2, -36, 0, -162, 0, 40, -90, -112, .8f, 28, -82, 1, back: true)),
                (42, lEnd),
            ],
            [
                (0, f0),
                (14, pose(252, -94, 20, 4, 204, 0, 328, 0, 44, -34, -54, 1f, 34, -34, -1)),
                // Steps in slightly & drops chest nearly parallel to floor with stretched rear leg as cyan fan sweeps overhead
                (24, pose(162, -82, 34, 8, 108, 12, 238, 14, 36, -22, -120, .7f, 44, -20, -1, back: true, airborne: true)),
                (32, pose(112, -68, 46, 10, 62, 0, 212, 0, 26, -18, -172, .6f, 52, -16, -1, back: true)),
                (42, fEnd),
            ]);
    }

    /// <summary>
    /// Grid Cells 21-26: Explosive 3-hit counter combo from deep crouch:
    /// 1) Rising upward fan clash (F9) -> 2) Horizontal wrap-around fan press (F19) ->
    /// 3) Leaping 154-deg full-moon cleave vs low wide fan block (F30).
    /// </summary>
    public static DuelExchangeBlock crouchCounterBlock()
    {
        var (prevWhiffLead, prevDuckFollow) = duckCounterPoses();
        var leadStart = prevDuckFollow.mirror();
        var followStart = prevWhiffLead.mirror();
        var (leadEnd, followEnd) = closeGuardPoses();

        return buildBlock(
            "EX_03_RisingWrapCombo",
            "潜蹲暴起·回环满月三连重斩",
            DuelStance.DuckCounterReady,
            DuelStance.CloseGuard,
            9f,
            42f,
            0f,
            false,
            ExchangeImpact.ClashMedium,
            [CueKind.StrongAccent],
            [
                (0, leadStart),
                // Hit 1 (Cell 21, F9): Explosive upward rising slash from +32 to -44 clashing at (+2, -175)
                (4, pose(-102, -82, 28, 6, -64, 0, -172, 8, 44, -14, 32, .8f, 34, -18, 1)),
                (9, pose(-88, -104, 14, 2, -50, 8, -152, 0, 54, -36, -44, 1f, 40, -34, 1)),
                // Hit 2 (Cells 22-24, F14-F23): Coils behind head & whips horizontal diamond fan driving Follow back
                (14, pose(-84, -102, 12, 2, -42, 0, -146, 8, 28, -88, -134, .8f, 20, -80, 1, back: true)),
                (19, pose(-76, -94, 24, 5, -34, 8, -138, 0, 66, -44, -8, .9f, 46, -38, 1)),
                // Hit 3 Windup (Cell 24, F24): Leaps high coiling saber behind back (-138 deg)
                (24, pose(-84, -112, 12, -2, -40, 16, -146, 14, 34, -86, -138, 1f, 24, -80, 1, back: true, airborne: true)),
                // Hit 3 Cleave (Cell 25, F30): Massive 130-deg full-moon cleave (-138 -> -52 -> -8) clashing deep at (+31, -131)!
                (27, pose(-82, -104, 20, 4, -34, 8, -152, 6, 64, -64, -52, 1f, 46, -56, 1, airborne: true)),
                (30, pose(-82, -86, 28, 6, -32, 0, -156, 0, 66, -38, -8, 1f, 48, -34, 1)),
                // Smooth forward recovery into CloseGuard (Cell 26)
                (36, pose(-94, -90, 24, 5, -46, 10, -162, 8, 56, -34, -32, 1f, 42, -32, 1, airborne: true)),
                (42, leadEnd),
            ],
            [
                (0, followStart),
                // Catches Hit 1 at (+2, -175)
                (5, pose(86, -98, 16, 4, 42, 8, 148, 0, 52, -36, -68, 1f, 38, -34, -1)),
                (9, pose(88, -96, 22, 5, 46, 0, 152, 0, 54, -28, -52, 1f, 40, -28, -1)),
                // Driven back by Hit 2 horizontal fan, raising forward-extended high guard (Cell 23-24)
                (19, pose(106, -98, 14, 3, 62, 10, 170, 8, 64, -56, -78, 1f, 48, -50, -1, airborne: true)),
                (25, pose(112, -94, 18, 4, 62, 0, 180, 0, 64, -48, -80, 1f, 48, -42, -1)),
                // Cell 25 (F30): Sweeps wide low cyan fan (-86 -> -46) catching full-moon cleave mid-blade at (+31, -131)!
                (30, pose(108, -88, 24, 6, 58, 0, 178, 0, 50, -18, -46, 1f, 38, -20, -1)),
                (36, pose(106, -90, 21, 5, 58, 8, 172, 8, 48, -26, -49, 1f, 36, -26, -1, airborne: true)),
                (42, followEnd),
            ],
            [new SubContact(30f, ExchangeImpact.ClashHeavy)]);
    }

    /// <summary>
    /// Grid Cells 27-34: High-speed close-quarters blade trades:
    /// Low lunging cut vs giant 114-deg vertical fan wall (F10) -> low floor sweep into overhead triangle fan clash (F28).
    /// </summary>
    public static DuelExchangeBlock spinPressBlock()
    {
        var (l0, f0) = closeGuardPoses();

        return buildBlock(
            "EX_04_RapidCloseParries",
            "近身疾拆·竖扇封挡与上下快拼",
            DuelStance.CloseGuard,
            DuelStance.CloseGuard,
            28f,
            42f,
            0f,
            false,
            ExchangeImpact.ClashHeavy,
            [CueKind.RapidBeat],
            [
                (0, l0),
                // Beat 1 (Cells 27-29, F10): Ultra-low lean-in cut clashing against Follow's tall vertical fan at (+44, -116)
                (5, pose(-96, -86, 30, 6, -44, 8, -168, 0, 56, -24, 18, .9f, 40, -24, 1)),
                (10, pose(-88, -80, 36, 8, -36, 0, -164, 0, 68, -62, -6, .8f, 46, -48, 1)),
                // Cell 30 (F18): Sweeps low triangle fan near floor (+32 deg)
                (18, pose(-96, -86, 28, 6, -46, 8, -164, 0, 54, -24, 32, .8f, 38, -24, 1)),
                // Cell 31-32 (F28): Whips upward fan (-46 deg) clashing at (+1, -172)
                (24, pose(-98, -92, 22, 5, -52, 0, -166, 6, 56, -28, -12, 1f, 40, -28, 1)),
                (28, pose(-96, -94, 20, 5, -52, 0, -166, 0, 54, -34, -46, 1f, 40, -32, 1)),
                // Cell 33-34: Low-right follow-through sweep & settle back to CloseGuard
                (35, pose(-102, -92, 22, 5, -56, 6, -168, 0, 48, -24, 22, .9f, 36, -26, 1)),
                (42, l0),
            ],
            [
                (0, f0),
                // Cell 28 (F5 -> F10): Draws tall 114-deg vertical cyan fan (+42 -> -72) blocking low thrust at (+44, -116)!
                (5, pose(104, -90, 20, 5, 56, 0, 168, 0, 46, -16, 42, .6f, 34, -22, -1)),
                (10, pose(104, -90, 16, 4, 56, 0, 168, 0, 50, -32, -72, 1f, 36, -30, -1)),
                // Cell 31 (F20): Chambers high above head (-118 deg) before chopping down triangle fan
                (20, pose(100, -96, 12, 2, 54, 6, 168, 0, 32, -88, -118, 1f, 22, -80, -1, back: true)),
                // Cell 32 (F28): Overhead triangle fan chop (-48 deg) clashing cleanly at (+1, -172)
                (28, pose(98, -94, 18, 4, 52, 0, 166, 0, 54, -34, -48, 1f, 40, -32, -1)),
                (35, pose(102, -92, 20, 5, 56, 6, 168, 0, 52, -26, -22, 1f, 38, -26, -1)),
                (42, f0),
            ],
            [new SubContact(10f, ExchangeImpact.ClashMedium)]);
    }

    /// <summary>
    /// Grid Cells 35-40: Giant 150-deg overhead dome fan clash (F12) ->
    /// razor-sharp horizontal sweep over ducking defender (F25) -> defender low-rear fan counter &amp; high coil.
    /// </summary>
    public static DuelExchangeBlock wideDomeSweepBlock()
    {
        var (l0, f0) = closeGuardPoses();

        return buildBlock(
            "EX_05_DomeAndHorizSweep",
            "天幕圆弧斩·平扫潜避与反手低抽",
            DuelStance.CloseGuard,
            DuelStance.CloseGuard,
            12f,
            46f,
            0f,
            false,
            ExchangeImpact.ClashHeavy,
            [CueKind.WideSweep, CueKind.RapidBeat],
            [
                (0, l0),
                // Cell 35-36 (F5 -> F12): Huge 142-deg overhead dome fan (-156 -> -88 -> -16) clashing at (+28, -148)!
                (5, pose(-100, -100, 6, 0, -56, 0, -168, 0, 18, -86, -156, .8f, 16, -78, 1, back: true)),
                (8, pose(-94, -100, 14, 3, -48, 8, -162, 6, 38, -92, -88, 1f, 28, -84, 1, back: true, airborne: true)),
                (12, pose(-88, -94, 24, 5, -42, 0, -156, 0, 60, -38, -16, 1f, 44, -34, 1)),
                // Cell 37-38 (F19 -> F25): Sharp horizontal shoulder-height sweep over ducking Follow
                (19, pose(-90, -100, 16, 3, -42, 0, -156, 0, 38, -76, -32, .8f, 28, -68, 1)),
                (25, pose(-84, -102, 18, 4, -42, 0, -156, 0, 66, -82, -8, .8f, 44, -72, 1)),
                // Cell 39-40 (F34 -> F41): Steps back half-pace & coils high overhead fan (-124 deg)
                (34, pose(-98, -102, 8, 1, -52, 8, -168, 6, 34, -92, -124, 1f, 24, -84, 1, back: true, airborne: true)),
                (41, pose(-104, -96, 18, 4, -56, 0, -168, 0, 48, -48, -62, 1f, 36, -44, 1)),
                (46, l0),
            ],
            [
                (0, f0),
                // Cell 35: Raises forward-extended high guard then catches dome cleave at (+28, -148) on F12
                (6, pose(104, -98, 12, 3, 56, 0, 168, 0, 58, -66, -80, 1f, 44, -60, -1)),
                (12, pose(102, -92, 18, 4, 56, 0, 168, 0, 52, -24, -58, 1f, 38, -24, -1)),
                // Cell 38 (F25): Drops into deep duck (Head Y = -138, 56px clear below Y = -194 sweep!)
                (20, pose(110, -76, 38, 8, 62, 8, 182, 6, 46, -24, -12, .8f, 38, -22, -1, airborne: true)),
                (25, pose(116, -68, 46, 10, 64, 0, 188, 0, 48, -22, 16, .7f, 42, -18, -1)),
                // Cell 39-40 (F31 -> F37): Whips bold low-front cyan fan (-12 -> +48 -> -24) cleanly above floor!
                (31, pose(110, -88, 24, 5, 60, 8, 178, 6, 54, -28, 48, .5f, 42, -28, -1, airborne: true)),
                (38, pose(106, -92, 20, 5, 56, 0, 168, 0, 52, -30, -24, 1f, 38, -30, -1)),
                (46, f0),
            ],
            [new SubContact(25f, ExchangeImpact.WhiffWhoosh)]);
    }

    /// <summary>
    /// Grid Cells 41-52: Iconic ultra-deep wide-lunge horizontal thrust + chest-grazing vertical parry freeze (F12..F28) ->
    /// sweeping downward deflection (F33) -> iconic open-palm extended martial-arts finisher stance!
    /// </summary>
    public static DuelExchangeBlock lungeThrustBlock()
    {
        var (l0, f0) = closeGuardPoses();
        var (lEnd, fEnd) = martialStandoffPoses();

        return buildBlock(
            "EX_06_DeepLungeFinisher",
            "超深弓步直刺·贴胸竖挡与宗师亮掌收势",
            DuelStance.CloseGuard,
            DuelStance.MartialStandoff,
            12f,
            56f,
            0f,
            true,
            ExchangeImpact.ClashHeavy,
            [CueKind.PhraseClimax],
            [
                (0, l0),
                // Coils at hip then explodes into taut ultra-deep wide lunge with fully extended horizontal sword arm!
                (5, pose(-108, -94, 12, 3, -52, 0, -192, 0, 18, -42, -6, .6f, 14, -40, 1)),
                (9, pose(-80, -88, 24, 5, -24, 14, -168, 8, 78, -52, -2, .2f, -16, -38, 1, airborne: true)),
                // Cells 42-44 (F12..F28): Tense 16-frame freeze! Straight rear leg & straight horizontal sword arm!
                (12, pose(-58, -84, 32, 6, -4, 0, -152, 0, 110, -106, -1, 0f, -28, -36, 1)),
                (20, pose(-56, -83, 33, 6, -4, 0, -152, 0, 111, -106, -1, 0f, -28, -36, 1)),
                (28, pose(-58, -84, 32, 6, -4, 0, -152, 0, 110, -106, -1, 0f, -28, -36, 1)),
                // Cell 45-47 (F33..F48): Blade knocked downward (+24 deg), steps cleanly back into wide guarded poise
                (33, pose(-86, -88, 24, 5, -36, 12, -178, 8, 78, -34, 22, .4f, 18, -38, 1, airborne: true)),
                (41, pose(-142, -92, 18, 4, -96, 12, -230, 10, 36, -32, 26, 1f, 44, -36, 1, airborne: true)),
                (48, lEnd),
                (56, lEnd),
            ],
            [
                (0, f0),
                // Cell 41 (F5 -> F9): Flourishes wide upper-left fan (-132 -> -88 -> -84) into vertical chest parry!
                (5, pose(118, -96, 10, 2, 70, 8, 202, 6, 32, -84, -132, .8f, 24, -76, -1, back: true, airborne: true)),
                (9, pose(138, -96, 2, 0, 92, 8, 218, 6, 34, -52, -84, 1f, 28, -48, -1, airborne: true)),
                // 胸前屈肘共握，剑轴连续转入向上的竖挡，不跨越 ±180 度。
                (12, pose(152, -96, -4, -2, 102, 0, 228, 0, 28, -40, -84, 1f, 24, -40, -1)),
                (20, pose(154, -96, -5, -2, 102, 0, 228, 0, 29, -40, -84, 1f, 24, -40, -1)),
                (28, pose(152, -96, -4, -2, 102, 0, 228, 0, 28, -40, -84, 1f, 24, -40, -1)),
                // Cell 45-46 (F32 -> F41): Sweeps blade down-back while extending empty palm 100% straight horizontally!
                (32, pose(154, -96, 12, 3, 100, 6, 232, 8, 54, -48, 28, .6f, 62, -54, -1, airborne: true)),
                (36, pose(155, -99, 16, 3, 100, 4, 236, 8, 42, -58, 90, .3f, 88, -60, -1, back: true, airborne: true)),
                (39, pose(156, -96, 18, 4, 98, 2, 240, 6, 38, -42, 146, 0f, 108, -66, -1, back: true, airborne: true)),
                (41, pose(156, -94, 19, 4, 98, 0, 240, 4, -10, -28, 154, 0f, 108, -66, -1, back: true, airborne: true)),
                (47, fEnd),
                (56, fEnd),
            ],
            [new SubContact(32f, ExchangeImpact.ClashMedium)]);
    }

    public static DuelExchangeBlock stepInBlock()
    {
        var (l0, f0) = farGuardPoses();
        var (l1, f1) = closeGuardPoses();
        return buildBlock(
            "EX_00_StepIn",
            "疾步欺身逼近",
            DuelStance.FarGuard,
            DuelStance.CloseGuard,
            9f,
            18f,
            0f,
            false,
            ExchangeImpact.None,
            [CueKind.RapidBeat],
            [
                (0, l0),
                (9, pose(-172, -84, 30, 6, -120, 14, -244, 12, 32, -28, -78, .6f, 36, -26, 1, back: true, airborne: true)),
                (18, l1),
            ],
            [
                (0, f0),
                (9, pose(172, -92, 20, 5, 122, 14, 232, 12, 44, -34, -55, 1f, 34, -34, -1, airborne: true)),
                (18, f1),
            ]);
    }

    public static DuelExchangeBlock stepOutBlock()
    {
        var (l0, f0) = closeGuardPoses();
        var (l1, f1) = farGuardPoses();
        return buildBlock(
            "EX_00_StepOut",
            "滑步撤身蓄势",
            DuelStance.CloseGuard,
            DuelStance.FarGuard,
            9f,
            18f,
            0f,
            false,
            ExchangeImpact.None,
            [CueKind.SustainLock],
            [
                (0, l0),
                (9, pose(-176, -86, 30, 6, -126, 14, -246, 12, 22, -28, -96, .4f, 42, -24, 1, back: true, airborne: true)),
                (18, l1),
            ],
            [
                (0, f0),
                (9, pose(176, -94, 19, 4, 130, 14, 236, 12, 44, -34, -55, 1f, 34, -34, -1, airborne: true)),
                (18, f1),
            ]);
    }

    public static DuelExchangeBlock martialToCloseBlock()
    {
        // Note: MartialStandoff was exited with SwapsInitiative = true, so Lead is now the martial-pose actor!
        var (prevLead, prevFollow) = martialStandoffPoses();
        var l0 = prevFollow.mirror();
        var f0 = prevLead.mirror();
        var (l1, f1) = closeGuardPoses();
        return buildBlock(
            "EX_00_MartialToClose",
            "收掌转剑欺身",
            DuelStance.MartialStandoff,
            DuelStance.CloseGuard,
            8f,
            16f,
            0f,
            false,
            ExchangeImpact.None,
            [CueKind.RapidBeat],
            [
                (0, l0),
                (5, pose(-142, -98, 18, 4, -90, 10, -210, 8, 12, -54, 92, .2f, 76, -50, 1, back: true, airborne: true)),
                (11, pose(-116, -95, 21, 5, -66, 10, -182, 8, 42, -40, 8, .8f, 44, -36, 1, airborne: true)),
                (16, l1),
            ],
            [
                (0, f0),
                (8, pose(140, -93, 18, 4, 92, 12, 200, 10, 28, -28, -16, .6f, 40, -36, -1, back: true, airborne: true)),
                (16, f1),
            ]);
    }

    public static DuelExchangeBlock martialToFarBlock()
    {
        var (prevLead, prevFollow) = martialStandoffPoses();
        var l0 = prevFollow.mirror();
        var f0 = prevLead.mirror();
        var (l1, f1) = farGuardPoses();
        return buildBlock(
            "EX_00_MartialToFar",
            "收掌退步蓄势",
            DuelStance.MartialStandoff,
            DuelStance.FarGuard,
            8f,
            16f,
            0f,
            false,
            ExchangeImpact.None,
            [CueKind.SustainLock],
            [
                (0, l0),
                (8, pose(-202, -84, 28, 6, -150, 12, -274, 10, -8, -24, 178, 0f, 68, -38, 1, back: true, airborne: true)),
                (16, l1),
            ],
            [
                (0, f0),
                (8, pose(212, -95, 17, 4, 168, 12, 268, 10, 20, -30, -18, .6f, 38, -38, -1, back: true, airborne: true)),
                (16, f1),
            ]);
    }

    public static IReadOnlyList<DuelExchangeBlock> standardBlocks(float defaultSustainFrames = 61f) =>
    [
        createClashLock(defaultSustainFrames),
        stepInBlock(),
        stepOutBlock(),
        martialToCloseBlock(),
        martialToFarBlock(),
        whiffDuckBlock(),
        crouchCounterBlock(),
        spinPressBlock(),
        wideDomeSweepBlock(),
        lungeThrustBlock(),
    ];

    private static DuelExchangeBlock buildBlock(
        string id,
        string title,
        DuelStance entry,
        DuelStance exit,
        float contactFrame,
        float totalFrames,
        float advanceX,
        bool swaps,
        ExchangeImpact impact,
        IReadOnlyList<CueKind> cues,
        IReadOnlyList<(float Frame, StickPose Key)> lead,
        IReadOnlyList<(float Frame, StickPose Key)> follow,
        IReadOnlyList<SubContact>? extra = null) =>
        new(id, title, entry, exit, contactFrame, totalFrames, advanceX, swaps, impact, cues,
            sanitizeFootLocks(lead), sanitizeFootLocks(follow), extra);

    /// <summary>
    /// Ensures any horizontal foot repositioning lifts cleanly before translating and plants cleanly after arriving,
    /// eliminating spline micro-slides while preserving exact authored contact poses.
    /// </summary>
    private static List<(float Frame, StickPose Key)> sanitizeFootLocks(IReadOnlyList<(float Frame, StickPose Key)> raw)
    {
        var result = new List<(float Frame, StickPose Key)> { raw[0] };
        for (var i = 0; i < raw.Count - 1; i++)
        {
            var (f0, p0) = raw[i];
            var (f1, p1) = raw[i + 1];
            var span = f1 - f0;
            var frontMoves = MathF.Abs(p1.FrontX - p0.FrontX) > 0.04f;
            var rearMoves = MathF.Abs(p1.RearX - p0.RearX) > 0.04f;

            if (span >= 3f && (frontMoves || rearMoves))
            {
                var needStartLift = (frontMoves && p0.FrontLift < 0.5f) || (rearMoves && p0.RearLift < 0.5f);
                var needEndLift = (frontMoves && p1.FrontLift < 0.5f) || (rearMoves && p1.RearLift < 0.5f);
                var bothGrounded = (frontMoves && p0.FrontLift < 0.5f && p1.FrontLift < 0.5f)
                    || (rearMoves && p0.RearLift < 0.5f && p1.RearLift < 0.5f);

                if (needStartLift && span >= 4f)
                {
                    var u = MathF.Min(0.22f, 1f / span);
                    result.Add((f0 + span * u, LerpPose(p0, p1, u,
                        frontMoves ? MathF.Max(p0.FrontLift, 4f) : p0.FrontLift,
                        rearMoves ? MathF.Max(p0.RearLift, 4f) : p0.RearLift,
                        frontXOverride: frontMoves && p0.FrontLift < 0.5f ? p0.FrontX : null,
                        rearXOverride: rearMoves && p0.RearLift < 0.5f ? p0.RearX : null)));
                }
                if (bothGrounded)
                {
                    result.Add((f0 + span * 0.5f, LerpPose(p0, p1, 0.5f,
                        frontMoves ? MathF.Max(10f, p0.FrontLift) : p0.FrontLift,
                        rearMoves ? MathF.Max(10f, p0.RearLift) : p0.RearLift)));
                }
                if (needEndLift && span >= 4f)
                {
                    var u = MathF.Max(0.78f, 1f - 1f / span);
                    result.Add((f0 + span * u, LerpPose(p0, p1, u,
                        frontMoves ? MathF.Max(p1.FrontLift, 4f) : p1.FrontLift,
                        rearMoves ? MathF.Max(p1.RearLift, 4f) : p1.RearLift,
                        frontXOverride: frontMoves && p1.FrontLift < 0.5f ? p1.FrontX : null,
                        rearXOverride: rearMoves && p1.RearLift < 0.5f ? p1.RearX : null)));
                }
            }
            result.Add((f1, p1));
        }
        return result;

        static StickPose LerpPose(StickPose a, StickPose b, float u, float fLift, float rLift,
            float? frontXOverride = null, float? rearXOverride = null)
        {
            var va = a.pack();
            var vb = b.pack();
            var vm = new float[va.Length];
            for (var k = 0; k < vm.Length; k++)
            {
                vm[k] = va[k] + (vb[k] - va[k]) * u;
            }
            vm[4] = ClampSoleX(vm[0], vm[1], frontXOverride ?? vm[4], fLift);
            vm[5] = fLift;
            vm[6] = ClampSoleX(vm[0], vm[1], rearXOverride ?? vm[6], rLift);
            vm[7] = rLift;
            var needAirborne = fLift > 0.04f && rLift > 0.04f;
            return StickPose.unpack(vm, a.Facing, a.Back || b.Back, a.Airborne || b.Airborne || needAirborne);
        }

        static float ClampSoleX(float hipX, float hipY, float soleX, float lift)
        {
            const float MAX_REACH = StickRig.THIGH + StickRig.SHIN - 2.4f;
            var dy = (-lift - 8.8f) - hipY;
            var maxDx = MathF.Sqrt(MathF.Max(16f, MAX_REACH * MAX_REACH - dy * dy));
            return Math.Clamp(soleX, hipX - maxDx, hipX + maxDx);
        }
    }

    private static StickPose pose(float hx, float hy, float lean, float bend, float fx, float fl, float rx, float rl,
        float gx, float gy, float angle, float hands, float px, float py, int facing, bool back = false, bool airborne = false) =>
        new(hx, hy, lean, bend, fx, fl, rx, rl, gx, gy, angle, hands, px, py, facing, back, airborne);
}
