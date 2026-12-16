using System.IO;
using FlashManFight.Core.Duel;
using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>
/// Interactive preview and frame-accurate capture scene for music-driven two-actor lightsaber duels.
/// Press 1 for Music A (Reference 0:09-0:15 reconstruction), 2 for Music B (Remixed track reusing the same blocks).
/// </summary>
public partial class DuelChoreoScene : Node2D
{
    private const int VIEW_W = 960;
    private const int VIEW_H = 540;
    private const float GROUND_Y = 530f;
    private const float STAGE_SCALE = 1.56f;
    private const float DIAMETER = StickRig.DIAMETER;
    private const int SMEAR_SUBSTEPS = 28;
    private const float SMEAR_WINDOW_FRAMES = 5.2f;

    private static readonly Color s_blueBody = new("10b8f0");
    private static readonly Color s_blueSaber = new("18c8ff");
    private static readonly Color s_redBody = new("dc1100");
    private static readonly Color s_redSaber = new("ff1b05");

    private CompiledDuel[] m_duels = [];
    private int m_activeIndex;
    private float m_frame;
    private float m_speed = 1f;
    private float m_cameraX;
    private bool m_paused;
    private bool m_capture;
    private bool m_showHud = true;

    private CompiledDuel Active => m_duels[m_activeIndex];

    public override async void _Ready()
    {
        GetWindow().Title = "FlashManFight · Music-Driven Duel Choreographer (1: Ref Song A | 2: Remix Song B)";
        GetWindow().ContentScaleSize = new(VIEW_W, VIEW_H);

        m_duels =
        [
            DuelChoreographer.compose(MusicCueSheet.referenceMiddleSegment()),
            DuelChoreographer.compose(MusicCueSheet.upbeatRemixTrack()),
        ];

        var args = OS.GetCmdlineUserArgs();
        if (args.Length == 0)
        {
            return;
        }
        m_capture = true;
        if (args is ["check"])
        {
            var ok = runChecks();
            GetTree().Quit(ok ? 0 : 1);
            return;
        }
        if (args is ["capture", var songKey, var outDir] && Directory.Exists(outDir))
        {
            m_activeIndex = songKey.Equals("song_b", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            var duel = Active;
            DuelAudioSynth.writeWav(duel, Path.Combine(outDir, "audio.wav"));
            var total = (int)MathF.Round(duel.TotalFrames);
            m_cameraX = 0f;
            for (var f = 0; f < total; f++)
            {
                m_frame = f;
                updateCamera(f == 0);
                QueueRedraw();
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (GetViewport().GetTexture().GetImage().SavePng(Path.Combine(outDir, $"frame-{f:D4}.png")) != Error.Ok)
                {
                    GetTree().Quit(1);
                    return;
                }
            }
            GD.Print($"DUEL_CHOREO_CAPTURE_OK song={duel.Sheet.ID} frames={total}");
            GetTree().Quit();
            return;
        }
        GD.PushError("Expected: check | capture <song_a|song_b> <existing folder>");
        GetTree().Quit(1);
    }

    public override void _Process(double delta)
    {
        if (m_capture || m_paused)
        {
            return;
        }
        m_frame = Mathf.PosMod(m_frame + (float)delta * CompiledDuel.FPS * m_speed, Active.TotalFrames);
        updateCamera(false);
        QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true } key)
        {
            return;
        }
        switch (key.PhysicalKeycode)
        {
            case Key.Key1:
                m_activeIndex = 0;
                m_frame = 0f;
                updateCamera(true);
                break;
            case Key.Key2:
                m_activeIndex = 1;
                m_frame = 0f;
                updateCamera(true);
                break;
            case Key.Space:
                m_paused = !m_paused;
                break;
            case Key.S:
                m_speed = m_speed < 1f ? 1f : .25f;
                break;
            case Key.H:
                m_showHud = !m_showHud;
                break;
            case Key.Left or Key.Right:
                m_paused = true;
                m_frame = Mathf.PosMod(MathF.Round(m_frame) + (key.PhysicalKeycode == Key.Right ? 1f : -1f), Active.TotalFrames);
                updateCamera(false);
                break;
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        drawStageBackground();

        var duel = Active;
        var shake = cameraShakeOffset();
        var origin = new Vector2(VIEW_W * .5f - m_cameraX * .36f + shake.X, GROUND_Y + shake.Y);
        DrawSetTransform(origin, 0f, new Vector2(STAGE_SCALE, STAGE_SCALE));

        var (bluePose, redPose) = duel.sample(m_frame);
        var blueRig = StickRig.solve(bluePose);
        var redRig = StickRig.solve(redPose);
        var blueSmear = sampleSmearSubframes(duel, m_frame, true);
        var redSmear = sampleSmearSubframes(duel, m_frame, false);

        // 1. Behind-body sabers & smears (when chambered behind back/head)
        if (bluePose.Back)
        {
            this.drawReferenceSaberSmear(blueSmear, DIAMETER, s_blueSaber);
            this.drawReferenceSaber(toGd(blueRig.Grip), toGd(blueRig.Axis), DIAMETER, 0f, 0f, s_blueSaber);
        }
        if (redPose.Back)
        {
            this.drawReferenceSaberSmear(redSmear, DIAMETER, s_redSaber);
            this.drawReferenceSaber(toGd(redRig.Grip), toGd(redRig.Axis), DIAMETER, 0f, 0f, s_redSaber);
        }

        // 2. Pure solid stickman silhouettes (lead attacker drawn second on overlaps)
        var span = duel.spanAt(m_frame);
        if (span.BlueIsLead)
        {
            drawStickActor(redRig, s_redBody);
            drawStickActor(blueRig, s_blueBody);
        }
        else
        {
            drawStickActor(blueRig, s_blueBody);
            drawStickActor(redRig, s_redBody);
        }

        // 3. Foreground sabers & dramatic solid-white neon smear fans
        if (!bluePose.Back)
        {
            this.drawReferenceSaberSmear(blueSmear, DIAMETER, s_blueSaber);
            this.drawReferenceSaber(toGd(blueRig.Grip), toGd(blueRig.Axis), DIAMETER, 0f, 0f, s_blueSaber);
        }
        if (!redPose.Back)
        {
            this.drawReferenceSaberSmear(redSmear, DIAMETER, s_redSaber);
            this.drawReferenceSaber(toGd(redRig.Grip), toGd(redRig.Axis), DIAMETER, 0f, 0f, s_redSaber);
        }

        // 4. Reference-authentic cyan-white halo, horizontal anamorphic lens flare & white spark streaks
        drawEventsFx(duel, m_frame);

        DrawSetTransform(Vector2.Zero);
        if (m_showHud && !(m_capture && m_activeIndex == 0))
        {
            drawHud(duel);
        }
    }

    private bool runChecks()
    {
        for (var i = 0; i < m_duels.Length; i++)
        {
            var d = m_duels[i];
            var errs = DuelVerifier.verify(d);
            if (errs.Count > 0)
            {
                foreach (var e in errs)
                {
                    GD.PushError($"{d.Sheet.ID}: {e}");
                }
                return false;
            }
            var seq = string.Join(" -> ", d.Spans.Where(s => !s.IsHold).Select(s => $"{(s.BlueIsLead ? "B" : "R")}:{s.BlockID}"));
            GD.Print($"DUEL_CHOREO_OK {d.Sheet.ID} frames={d.TotalFrames:F0} sequence=[{seq}]");
        }
        return true;
    }

    private void updateCamera(bool snap)
    {
        var (b, r) = Active.sample(m_frame);
        var target = (b.HipX + r.HipX) * .5f;
        m_cameraX = snap ? target : Mathf.Lerp(m_cameraX, target, .15f);
    }

    private Vector2 cameraShakeOffset()
    {
        var sx = 0f;
        var sy = 0f;
        foreach (var ev in Active.Events)
        {
            var age = (m_frame - ev.Frame) / CompiledDuel.FPS;
            if (ev.Kind is ExchangeImpact.ClashMedium or ExchangeImpact.ClashHeavy or ExchangeImpact.BladeLockStart
                && age >= 0f && age < 0.18f)
            {
                var amp = (ev.Kind == ExchangeImpact.ClashHeavy ? 5.5f : 3.5f) * MathF.Exp(-age / 0.055f);
                sx += amp * MathF.Sin(age * 135f);
                sy += amp * MathF.Cos(age * 165f);
            }
        }
        return new(sx, sy);
    }

    private void drawStageBackground()
    {
        // Deep royal navy backdrop with subtle center spotlight & pure black stage floor matching reference
        const int BANDS = 28;
        for (var i = 0; i < BANDS; i++)
        {
            var u0 = i / (float)BANDS;
            var u1 = (i + 1) / (float)BANDS;
            var col = new Color("041b40").Lerp(new Color("0b3e78"), MathF.Pow(MathF.Sin(u0 * MathF.PI * .88f), 0.8f));
            DrawRect(new(0, GROUND_Y * u0, VIEW_W, GROUND_Y * (u1 - u0) + 1.5f), col);
        }
        // Soft center radial glow matching reference vignette
        var center = new Vector2(VIEW_W * .5f, GROUND_Y * .54f);
        for (var r = 10; r >= 1; r--)
        {
            var t = r / 10f;
            DrawCircle(center, 410f * t, new Color("155ca6", 0.032f * (1.1f - t)));
        }
        DrawRect(new(0, GROUND_Y, VIEW_W, VIEW_H - GROUND_Y), new Color("020306"));
    }

    private static (Vector2 Grip, Vector2 Axis)[] sampleSmearSubframes(CompiledDuel duel, float frame, bool isBlue)
    {
        var arr = new (Vector2 Grip, Vector2 Axis)[SMEAR_SUBSTEPS + 1];
        for (var i = 0; i <= SMEAR_SUBSTEPS; i++)
        {
            var u = i / (float)SMEAR_SUBSTEPS;
            var f = Math.Clamp(frame - SMEAR_WINDOW_FRAMES * (1f - u), 0f, duel.TotalFrames);
            var (bp, rp) = duel.sample(f);
            var rig = StickRig.solve(isBlue ? bp : rp);
            arr[i] = (toGd(rig.Grip), toGd(rig.Axis));
        }
        return arr;
    }

    private void drawStickActor(StickRig rig, Color ink)
    {
        drawLeg(rig.Hip, rig.RearKnee, rig.RearSole, rig.Facing, ink);
        drawLeg(rig.Hip, rig.FrontKnee, rig.FrontSole, rig.Facing, ink);
        drawSpine(rig.Hip, rig.SpineMid, rig.Shoulder, rig.Head, .25f * DIAMETER, ink);
        drawLimb(rig.LeftShoulder, rig.LeftElbow, rig.LeftHand, .20f * DIAMETER, ink);
        drawLimb(rig.RightShoulder, rig.RightElbow, rig.Grip, .20f * DIAMETER, ink);
        DrawCircle(toGd(rig.Head), DIAMETER * .5f, ink, true, -1, true);
    }

    private void drawSpine(Vec2 hip, Vec2 mid, Vec2 shoulder, Vec2 head, float width, Color ink)
    {
        var h = toGd(hip);
        var m = toGd(mid);
        var s = toGd(shoulder);
        var hd = toGd(head);
        var pts = new Vector2[12];
        for (var i = 0; i < 10; i++)
        {
            var u = i / 9f;
            pts[i] = (1 - u) * (1 - u) * h + 2 * (1 - u) * u * m + u * u * s;
        }
        pts[10] = s.Lerp(hd, .5f);
        pts[11] = hd;
        DrawPolyline(pts, ink, width, true);
        DrawCircle(h, width * .5f, ink, true, -1, true);
        DrawCircle(s, width * .5f, ink, true, -1, true);
    }

    private void drawLeg(Vec2 hip, Vec2 knee, Vec2 sole, int facing, Color ink)
    {
        var s = toGd(sole);
        var heel = s + Vector2.Up * 6.4f;
        var toe = heel + new Vector2(facing * 7f, s.Y * .16f);
        drawLimb(hip, knee, new Vec2(heel.X, heel.Y - 2.4f), .21f * DIAMETER, ink);
        DrawLine(heel, toe, ink, .22f * DIAMETER, true);
        DrawCircle(heel, 6.4f, ink, true, -1, true);
        DrawCircle(toe, 6.4f, ink, true, -1, true);
    }

    private void drawLimb(Vec2 from, Vec2 bend, Vec2 to, float width, Color ink)
    {
        var f = toGd(from);
        var b = toGd(bend);
        var t = toGd(to);
        var entry = b.Lerp(f, .40f);
        var exit = b.Lerp(t, .40f);
        var line = new Vector2[15];
        line[0] = f;
        line[^1] = t;
        for (var i = 0; i <= 12; i++)
        {
            var u = i / 12f;
            line[i + 1] = entry.Lerp(b, u).Lerp(b.Lerp(exit, u), u);
        }
        DrawPolyline(line, ink, width, true);
        DrawCircle(f, width * .5f, ink, true, -1, true);
        DrawCircle(t, width * .5f, ink, true, -1, true);
    }

    private void drawEventsFx(CompiledDuel duel, float frame)
    {
        foreach (var ev in duel.Events)
        {
            if (ev.Kind == ExchangeImpact.WhiffWhoosh || ev.Kind == ExchangeImpact.None)
            {
                continue;
            }
            // Sustain blade lock: large soft cyan-white aura + periodic anamorphic horizontal lens flare
            if (ev.Kind == ExchangeImpact.BladeLockStart && frame >= ev.Frame && frame <= ev.Frame + ev.DurationFrames)
            {
                var (bp, rp) = duel.sample(frame);
                var (_, lockPt) = Vec2.segmentToSegmentClosest(
                    StickRig.solve(bp).Emitter, StickRig.solve(bp).Tip,
                    StickRig.solve(rp).Emitter, StickRig.solve(rp).Tip);
                var p = toGd(lockPt);
                var lockAge = frame - ev.Frame;
                var wave = MathF.Max(0f, MathF.Sin(lockAge * 0.34f));
                var auraScale = 0.78f + 0.52f * wave * wave;

                drawSoftClashHalo(p, 136f * auraScale, 0.65f + 0.35f * wave);
                var streakAlpha = 0.38f + 0.62f * MathF.Pow(MathF.Max(0f, MathF.Sin(lockAge * 0.34f - 0.5f)), 2f);
                drawAnamorphicStreak(p, 210f * (0.72f + 0.45f * streakAlpha), streakAlpha);

                var seed = (int)(frame / 2f);
                for (var k = 0; k < 4; k++)
                {
                    var ang = (seed * 1.9f + k * 1.57f) % Mathf.Tau;
                    var dist = 10f + ((frame * 6f + k * 9f) % 28f);
                    var sp = p + Vector2.FromAngle(ang) * dist;
                    DrawLine(sp, sp + Vector2.FromAngle(ang) * 9f, new Color(Colors.White, .88f), 1.8f, true);
                }
            }

            // Transient clash burst: crisp white spark streaks + horizontal anamorphic lens flare + cyan-white core
            var age = (frame - ev.Frame) / CompiledDuel.FPS;
            if (age < 0f || age > 0.22f)
            {
                continue;
            }
            var center = toGd(ev.WorldPoint);
            var fade = MathF.Exp(-age / 0.052f);
            var scale = ev.Kind == ExchangeImpact.ClashHeavy ? 1.32f : 1.0f;

            drawSoftClashHalo(center, 124f * scale * fade, fade);
            drawAnamorphicStreak(center, 225f * scale * fade, fade);

            // Secondary subtle cross glint on heavy clashes / parries
            if (ev.Kind == ExchangeImpact.ClashHeavy)
            {
                var vLen = 36f * scale * fade;
                DrawLine(center + new Vector2(0, -vLen), center + new Vector2(0, vLen), new Color(Colors.White, .75f * fade), 2.2f, true);
            }

            for (var k = 0; k < 10; k++)
            {
                var ang = -MathF.PI * 0.85f + k * 0.36f + (ev.Frame % 7f) * 0.21f;
                var speed = 195f + (k % 3) * 85f;
                var pos = center + new Vector2(MathF.Cos(ang) * speed * age, MathF.Sin(ang) * speed * age + 180f * age * age);
                var tail = pos - Vector2.FromAngle(ang) * (13f * MathF.Max(0.25f, fade));
                DrawLine(tail, pos, new Color("bfefff", 0.45f * (1f - age / .22f)), 3.6f, true);
                DrawLine(tail, pos, new Color(Colors.White, Math.Clamp(1.1f - age / .20f, 0f, 1f)), 1.7f, true);
            }
        }
    }

    private void drawSoftClashHalo(Vector2 center, float maxRadius, float intensity)
    {
        if (maxRadius < 2f || intensity <= 0.01f)
        {
            return;
        }
        // 28 ultra-smooth concentric falloff layers so zero concentric banding is visible
        const int LAYERS = 28;
        for (var i = LAYERS; i >= 1; i--)
        {
            var u = i / (float)LAYERS;
            var col = new Color("5cc8ff").Lerp(Colors.White, MathF.Pow(1f - u, 1.8f));
            var layerAlpha = (0.022f + 0.045f * MathF.Pow(1f - u, 2.6f)) * intensity;
            DrawCircle(center, maxRadius * u, new Color(col, Math.Clamp(layerAlpha, 0f, 1f)));
        }
        DrawCircle(center, maxRadius * 0.11f, new Color(Colors.White, Math.Clamp(0.92f * intensity, 0f, 1f)));
    }

    private void drawAnamorphicStreak(Vector2 center, float halfWidth, float intensity)
    {
        if (halfWidth < 4f || intensity <= 0.02f)
        {
            return;
        }
        const int BANDS = 10;
        for (var i = BANDS; i >= 1; i--)
        {
            var u = i / (float)BANDS;
            var w = halfWidth * (0.35f + 0.65f * u);
            var h = 1.6f + 13.5f * u * u;
            var col = new Color("74dcff").Lerp(Colors.White, MathF.Pow(1f - u, 1.4f));
            var a = (0.055f + 0.14f * MathF.Pow(1f - u, 2.2f)) * intensity;
            var poly = new Vector2[]
            {
                center + new Vector2(-w, 0f),
                center + new Vector2(0f, -h),
                center + new Vector2(w, 0f),
                center + new Vector2(0f, h),
            };
            DrawColoredPolygon(poly, new Color(col, Math.Clamp(a, 0f, 1f)));
        }
    }

    private void drawHud(CompiledDuel duel)
    {
        var font = ThemeDB.FallbackFont;
        var span = duel.spanAt(m_frame);
        DrawRect(new(0, 0, VIEW_W, 44), new Color("030d20", .62f));
        var leadTag = span.IsHold ? "蓄势对峙" : (span.BlueIsLead ? "蓝方主导" : "红方主导");
        DrawString(font, new(16, 19),
            $"{duel.Sheet.Title} · {span.BlockID} ({span.Title}) [{leadTag}]" +
            (m_capture ? string.Empty : "   |   [1] Song A  [2] Song B  [Space] 暂停  [S] 慢放  [H] 隐藏HUD"),
            fontSize: 12, modulate: new Color("d2e8ff", .90f));

        const float BAR_X = 16f;
        const float BAR_W = VIEW_W - 32f;
        var k = BAR_W / duel.TotalFrames;
        foreach (var s in duel.Spans)
        {
            var x = BAR_X + s.StartFrame * k;
            var w = MathF.Max(2f, (s.EndFrame - s.StartFrame) * k - 2f);
            var barCol = s.IsHold
                ? new Color("1b2c44", .80f)
                : (s.BlueIsLead ? new Color("1478b4", .90f) : new Color("a0221c", .90f));
            DrawRect(new(x, 28, w, 8), barCol);
        }
        foreach (var cue in duel.Sheet.Cues)
        {
            var cx = BAR_X + cue.TimeSeconds * CompiledDuel.FPS * k;
            DrawLine(new(cx, 25), new(cx, 39), new Color("ffd86b", .92f), 1.8f);
        }
        DrawRect(new(BAR_X + m_frame * k - 1.2f, 24, 2.4f, 16f), Colors.White);
    }

    private static Vector2 toGd(Vec2 v) => new(v.X, v.Y);
}
