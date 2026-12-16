using System.IO;
using FlashManFight.Core.Motion3D;
using Godot;

namespace FlashManFight.Desktop.Samples;

/// <summary>
/// 1280x540 side-by-side comparison scene:
/// Left 640x540 = native FBX 3D model + greatsword animation in SubViewport;
/// Right 640x540 = real-time Motion3DRetarget 2D RedStickman + Lightsaber smear driven by the exact same frame.
/// </summary>
public partial class Motion3DDemoScene : Node2D
{
    private const int PANEL_W = 640;
    private const int VIEW_W = PANEL_W * 2;
    private const int VIEW_H = 540;
    private const float GROUND_Y = 472f;
    private const float STAGE_SCALE = 1.24f;
    private const float DIAMETER = Motion3DRetarget.DIAMETER;
    private const float CAPTURE_FPS = 60f;
    private const int SMEAR_SUBSTEPS = 18;
    private const float SMEAR_WINDOW_SECONDS = 0.085f;
    private const float CAMERA_DISTANCE = 5.0f;
    private const float CAMERA_TARGET_Y = 0.95f;
    private const float CAMERA_ORTHO_SIZE = 2.75f;

    private static readonly Color s_redBody = new("dc1100");
    private static readonly Color s_redSaber = new("ff1b05");

    private Motion3DFbx? m_fbx;
    private SubViewport? m_viewport;
    private Camera3D? m_camera;
    private Motion3DRig m_currentRig;
    private (Vector2 Grip, Vector2 Axis)[] m_currentSmear = [];
    private float m_time;
    private float m_yawDegrees = -90f;
    private float m_speed = 1f;
    private bool m_paused;
    private bool m_capture;

    public override async void _Ready()
    {
        GetWindow().Title = "FlashManFight · 原 FBX 3D 模型 vs 2D 光剑火柴人同屏对比 ([1] Attack2H01 | [2] CombatIdle2H01 | [Q/E] 旋转视角)";
        GetWindow().ContentScaleSize = new(VIEW_W, VIEW_H);

        var args = OS.GetCmdlineUserArgs();
        var fbxRoot = resolveFbxRoot(args);
        if (string.IsNullOrWhiteSpace(fbxRoot) || !Directory.Exists(fbxRoot))
        {
            GD.PushError($"FBX root directory not found. Set FLASHMAN_FBX_ROOT or pass --fbx-root <dir>. Got: {fbxRoot}");
            GetTree().Quit(1);
            return;
        }

        try
        {
            m_fbx = new Motion3DFbx(fbxRoot);
        }
        catch (Exception ex)
        {
            GD.PushError($"Failed to load FBX assets: {ex.Message}");
            GetTree().Quit(1);
            return;
        }

        setupLeftViewport(m_fbx);
        m_fbx.analyzeWeapons();
        updateCamera();
        sampleCurrentFrame();

        var positional = stripFlagArgs(args);
        if (positional.Length == 0)
        {
            return;
        }
        m_capture = true;
        if (positional is ["check"])
        {
            var ok = runChecks();
            GetTree().Quit(ok ? 0 : 1);
            return;
        }
        if (positional is ["capture", var actionKey, var outDir] && Directory.Exists(outDir))
        {
            m_fbx.select(actionKey);
            m_yawDegrees = -90f;
            updateCamera();
            var totalFrames = Math.Max(2, (int)MathF.Ceiling(m_fbx.Duration * CAPTURE_FPS));
            for (var f = 0; f < totalFrames; f++)
            {
                m_time = MathF.Min(m_fbx.Duration, f / CAPTURE_FPS);
                sampleCurrentFrame();
                QueueRedraw();
                // Wait two post-draw frames on frame 0 so the 3D SubViewport texture is freshly updated
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (f == 0)
                {
                    await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                }
                if (GetViewport().GetTexture().GetImage().SavePng(Path.Combine(outDir, $"frame-{f:D4}.png")) != Error.Ok)
                {
                    GetTree().Quit(1);
                    return;
                }
            }
            GD.Print($"MOTION3D_CAPTURE_OK action={actionKey} yaw={m_yawDegrees:F0} frames={totalFrames}");
            GetTree().Quit();
            return;
        }
        GD.PushError("Expected: check | capture <attack|idle> <existing folder>");
        GetTree().Quit(1);
    }

    public override void _Process(double delta)
    {
        if (m_fbx is null || m_capture || m_paused)
        {
            return;
        }
        m_time = Mathf.PosMod(m_time + (float)delta * m_speed, MathF.Max(0.01f, m_fbx.Duration));
        sampleCurrentFrame();
        QueueRedraw();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (m_fbx is null || @event is not InputEventKey { Pressed: true } key)
        {
            return;
        }
        switch (key.PhysicalKeycode)
        {
            case Key.Key1:
                m_fbx.select("attack");
                m_time = 0f;
                break;
            case Key.Key2:
                m_fbx.select("idle");
                m_time = 0f;
                break;
            case Key.Q:
                m_yawDegrees = Mathf.Wrap(m_yawDegrees - 10f, -180f, 180f);
                updateCamera();
                break;
            case Key.E:
                m_yawDegrees = Mathf.Wrap(m_yawDegrees + 10f, -180f, 180f);
                updateCamera();
                break;
            case Key.Space:
                m_paused = !m_paused;
                break;
            case Key.S:
                m_speed = m_speed < 1f ? 1f : .25f;
                break;
            case Key.Left or Key.Right:
                m_paused = true;
                var step = (key.PhysicalKeycode == Key.Right ? 1f : -1f) / CAPTURE_FPS;
                m_time = Mathf.PosMod(m_time + step, MathF.Max(0.01f, m_fbx.Duration));
                break;
        }
        sampleCurrentFrame();
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (m_fbx is null || m_viewport is null)
        {
            return;
        }

        // Left 640x540: Live native FBX 3D model + greatsword rendered by SubViewport
        DrawTextureRect(m_viewport.GetTexture(), new Rect2(0, 0, PANEL_W, VIEW_H), false);

        // Right 640x540: 2D RedStickman + auto-analyzed weapon driven by the exact same Skeleton3D frame
        drawRightStageBackground();
        var origin = new Vector2(PANEL_W + PANEL_W * .5f, GROUND_Y);
        DrawSetTransform(origin, 0f, new Vector2(STAGE_SCALE, STAGE_SCALE));

        drawStickActor(m_currentRig, s_redBody);
        var weapon = m_fbx.CurrentWeapon;
        if (weapon.WeaponKind == Motion3DWeaponKind.Lightsaber)
        {
            if (weapon.HasWeaponVfx)
            {
                this.drawReferenceSaberSmear(m_currentSmear, DIAMETER, s_redSaber);
            }
            this.drawReferenceSaber(toGd(m_currentRig.Grip), toGd(m_currentRig.Axis), DIAMETER, 0f, 0f, s_redSaber);
        }
        else
        {
            // Cold-steel greatsword with strictly zero weapon VFX; redraw grip fists on top of hilt wrap
            this.drawGreatsword(toGd(m_currentRig.Grip), toGd(m_currentRig.Axis), DIAMETER);
            DrawCircle(toGd(m_currentRig.RightHand), .105f * DIAMETER, s_redBody, true, -1, true);
            DrawCircle(toGd(m_currentRig.LeftHand), .105f * DIAMETER, s_redBody, true, -1, true);
        }

        DrawSetTransform(Vector2.Zero);
        DrawLine(new(PANEL_W, 0), new(PANEL_W, VIEW_H), new Color("3c628c", .9f), 2f);
        drawHud();
    }

    private void setupLeftViewport(Motion3DFbx fbx)
    {
        m_viewport = new SubViewport
        {
            Name = "LeftFbxViewport",
            Size = new Vector2I(PANEL_W, VIEW_H),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            OwnWorld3D = true,
            Msaa3D = Viewport.Msaa.Msaa4X,
        };
        AddChild(m_viewport);

        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color("0a2244"),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color("9ab8dc"),
            AmbientLightEnergy = 0.65f,
        };
        m_viewport.AddChild(new WorldEnvironment { Environment = env });

        var keyLight = new DirectionalLight3D
        {
            LightEnergy = 1.45f,
            RotationDegrees = new Vector3(-38f, 32f, 0f),
        };
        m_viewport.AddChild(keyLight);

        var fillLight = new DirectionalLight3D
        {
            LightEnergy = 0.65f,
            LightColor = new Color("a6d2ff"),
            RotationDegrees = new Vector3(-18f, -145f, 0f),
        };
        m_viewport.AddChild(fillLight);

        m_viewport.AddChild(createFloorGrid());
        m_viewport.AddChild(fbx.Model);

        m_camera = new Camera3D
        {
            Projection = Camera3D.ProjectionType.Orthogonal,
            Size = CAMERA_ORTHO_SIZE,
            Near = 0.05f,
            Far = 40f,
        };
        m_viewport.AddChild(m_camera);
    }

    private static Node3D createFloorGrid()
    {
        var root = new Node3D { Name = "FloorStage" };
        var floorMesh = new PlaneMesh { Size = new Vector2(8f, 8f) };
        var floorMat = new StandardMaterial3D
        {
            AlbedoColor = new Color("060a14"),
            Roughness = 0.92f,
        };
        root.AddChild(new MeshInstance3D { Mesh = floorMesh, MaterialOverride = floorMat });

        var lines = new ImmediateMesh();
        var lineMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = new Color("22446e"),
        };
        lines.SurfaceBegin(Mesh.PrimitiveType.Lines, lineMat);
        for (var i = -4; i <= 4; i++)
        {
            var p = i * 0.5f;
            lines.SurfaceAddVertex(new Vector3(p, 0.003f, -2f));
            lines.SurfaceAddVertex(new Vector3(p, 0.003f, 2f));
            lines.SurfaceAddVertex(new Vector3(-2f, 0.003f, p));
            lines.SurfaceAddVertex(new Vector3(2f, 0.003f, p));
        }
        lines.SurfaceEnd();
        root.AddChild(new MeshInstance3D { Mesh = lines });
        return root;
    }

    private void updateCamera()
    {
        if (m_camera is null)
        {
            return;
        }
        // Align 3D Camera right-vector (cos yaw, 0, sin yaw) identically to Motion3DRetarget.project(toZUp(p), yaw)
        var rad = Mathf.DegToRad(m_yawDegrees);
        var backDir = new Vector3(-MathF.Sin(rad), 0f, MathF.Cos(rad));
        var target = new Vector3(0f, CAMERA_TARGET_Y, 0f);
        m_camera.LookAtFromPosition(target + backDir * CAMERA_DISTANCE, target, Vector3.Up);
    }

    private void sampleCurrentFrame()
    {
        if (m_fbx is null)
        {
            return;
        }
        m_fbx.beginFrame();
        if (m_fbx.CurrentWeapon.HasWeaponVfx)
        {
            var smear = new (Vector2 Grip, Vector2 Axis)[SMEAR_SUBSTEPS + 1];
            for (var i = 0; i <= SMEAR_SUBSTEPS; i++)
            {
                var u = i / (float)SMEAR_SUBSTEPS;
                var t = MathF.Max(0f, m_time - SMEAR_WINDOW_SECONDS * (1f - u));
                var subRig = Motion3DRetarget.sample(m_fbx.sampleBone, t, m_yawDegrees, false);
                smear[i] = (toGd(subRig.Grip), toGd(subRig.Axis));
                if (i == SMEAR_SUBSTEPS)
                {
                    m_currentRig = subRig;
                }
            }
            m_currentSmear = smear;
        }
        else
        {
            m_currentSmear = [];
            m_currentRig = Motion3DRetarget.sample(m_fbx.sampleBone, m_time, m_yawDegrees, false);
        }
        // Restore 3D Skeleton & Greatsword to exact m_time so Left 3D model and Right 2D rig match frame-for-frame!
        m_fbx.seek(m_time);
    }

    private bool runChecks()
    {
        if (m_fbx is null)
        {
            return false;
        }
        foreach (var actionKey in new[] { "attack", "idle" })
        {
            m_fbx.select(actionKey);
            var steps = (int)MathF.Ceiling(m_fbx.Duration * CAPTURE_FPS);
            for (var i = 0; i <= steps; i++)
            {
                m_time = MathF.Min(m_fbx.Duration, i / CAPTURE_FPS);
                m_fbx.beginFrame();
                var rig = Motion3DRetarget.sample(m_fbx.sampleBone, m_time, -90f, false);
                var lowestSole = MathF.Max(rig.LeftSole.Y, rig.RightSole.Y);
                if (MathF.Abs(lowestSole) > 0.5f)
                {
                    GD.PushError($"{actionKey} @ t={m_time:F2}s: foot grounding drifted ({lowestSole:F2}px)");
                    return false;
                }
                if (!float.IsFinite(rig.Grip.X) || !float.IsFinite(rig.Axis.X))
                {
                    GD.PushError($"{actionKey} @ t={m_time:F2}s: non-finite saber transform");
                    return false;
                }
            }
            GD.Print($"MOTION3D_DEMO_OK action={actionKey} duration={m_fbx.Duration:F2}s");
        }
        return true;
    }

    private void drawRightStageBackground()
    {
        const int BANDS = 28;
        for (var i = 0; i < BANDS; i++)
        {
            var u0 = i / (float)BANDS;
            var u1 = (i + 1) / (float)BANDS;
            var col = new Color("041b40").Lerp(new Color("0b3e78"), MathF.Pow(MathF.Sin(u0 * MathF.PI * .88f), 0.8f));
            DrawRect(new(PANEL_W, GROUND_Y * u0, PANEL_W, GROUND_Y * (u1 - u0) + 1.5f), col);
        }
        var center = new Vector2(PANEL_W + PANEL_W * .5f, GROUND_Y * .54f);
        for (var r = 10; r >= 1; r--)
        {
            var t = r / 10f;
            DrawCircle(center, 290f * t, new Color("155ca6", 0.032f * (1.1f - t)));
        }
        DrawRect(new(PANEL_W, GROUND_Y, PANEL_W, VIEW_H - GROUND_Y), new Color("030408"));
        DrawLine(new(PANEL_W, GROUND_Y), new(VIEW_W, GROUND_Y), new Color("1b3556"), 1.5f, true);
    }

    private void drawHud()
    {
        if (m_fbx is null)
        {
            return;
        }
        var font = ThemeDB.FallbackFont;
        var actionLabel = m_fbx.Action == "idle" ? "HumanM@CombatIdle2H01.fbx (双手战斗待机)" : "HumanM@Attack2H01.fbx (双手斜劈重斩)";
        var weapon = m_fbx.CurrentWeapon;
        var vfxTag = weapon.HasWeaponVfx ? "含光效" : "无特效";
        DrawRect(new(0, 0, VIEW_W, 42), new Color("020a18", .72f));
        DrawString(font, new(16, 20), $"左：原 FBX 3D 模型 + 重剑  ·  {actionLabel}", fontSize: 13, modulate: new Color("dcecff"));
        DrawString(font, new(PANEL_W + 16, 20),
            $"右：2D 火柴人重定向  ·  自动识别: {weapon.WeaponKind} ({vfxTag})  ·  Yaw {m_yawDegrees:F0}°  ·  {m_time:F2}s / {m_fbx.Duration:F2}s",
            fontSize: 13, modulate: new Color("ffcfbd"));
        DrawString(font, new(PANEL_W + 16, 36), weapon.Evidence, fontSize: 11, modulate: new Color("9cb8d8", .88f));
        if (!m_capture)
        {
            DrawString(font, new(16, VIEW_H - 14),
                "[1] Attack2H01 重斩   [2] CombatIdle2H01 待机   [Q/E] 左右同步旋转3D视角   [Space] 暂停   [S] 慢放   [←/→] 逐帧",
                fontSize: 12, modulate: new Color("9cc0e6", .88f));
        }
    }

    private static string resolveFbxRoot(string[] args)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--fbx-root")
            {
                return args[i + 1];
            }
        }
        var fromEnv = System.Environment.GetEnvironmentVariable("FLASHMAN_FBX_ROOT");
        if (!string.IsNullOrWhiteSpace(fromEnv))
        {
            return fromEnv;
        }
        var repoRoot = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", ".."));
        return Path.GetFullPath(Path.Combine(repoRoot, "..", "flashMan", "docs", "plans",
            "2026-11-28-basic-actions", "materials", "human-melee-free", "extracted"));
    }

    private static string[] stripFlagArgs(string[] args)
    {
        var list = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--fbx-root")
            {
                i++;
                continue;
            }
            list.Add(args[i]);
        }
        return list.ToArray();
    }
}
