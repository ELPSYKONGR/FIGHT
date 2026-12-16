using System.IO;
using FlashManFight.Core.Motion3D;
using Godot;
using NumericsVector3 = System.Numerics.Vector3;

namespace FlashManFight.Desktop.Samples;

/// <summary>原生 FBX 加载、动画轨道重绑和同帧骨骼快照；所有资源仅在内存中生成。</summary>
internal sealed class Motion3DFbx
{
    private readonly AnimationPlayer m_player;
    private readonly Dictionary<string, int> m_boneIndices;
    private readonly Dictionary<float, Dictionary<string, Motion3DBone>> m_samples = new();
    private readonly Dictionary<string, float> m_durations = new();
    private readonly Dictionary<string, string> m_actionPaths = new();
    private readonly Dictionary<string, Motion3DWeaponAnalysis> m_weapons = new();
    private string m_action = "";

    public Node3D Model
    {
        get;
    }
    public Skeleton3D Skeleton
    {
        get;
    }
    public BoneAttachment3D Attachment
    {
        get;
    }
    public Node3D Weapon
    {
        get;
    }
    public string WeaponFileName
    {
        get;
    }
    public string Action => m_action;
    public float Duration => m_durations[m_action];
    public Motion3DWeaponAnalysis CurrentWeapon => m_weapons[m_action];

    public Motion3DFbx(string root)
    {
        Model = load(Path.Combine(root, "Models", "HumanM_Model.fbx"));
        Skeleton = Model.FindChildren("*", "Skeleton3D", true, false).OfType<Skeleton3D>().Single();
        m_boneIndices = Motion3DClip.RequiredBones.ToDictionary(name => name, name => Skeleton.FindBone(name));
        foreach (var (name, index) in m_boneIndices)
        {
            if (index < 0)
            {
                throw new InvalidDataException($"模型缺少必需骨骼：{name}");
            }
        }
        m_player = new AnimationPlayer { Name = "ComparisonPlayer", CallbackModeProcess = AnimationMixer.AnimationCallbackModeProcess.Manual };
        Model.AddChild(m_player);
        var library = new AnimationLibrary();
        m_player.AddAnimationLibrary("", library);
        foreach (var (key, name) in new[] { ("attack", "Attack2H01"), ("idle", "CombatIdle2H01") })
        {
            var actionPath = Path.Combine(root, "Animations", "Male", "Combat", "2H", $"HumanM@{name}.fbx");
            m_actionPaths.Add(key, actionPath);
            var source = load(actionPath);
            try
            {
                var sourcePlayer = source.FindChildren("*", "AnimationPlayer", true, false).OfType<AnimationPlayer>().Single();
                var animation = (Animation)sourcePlayer.GetAnimation(sourcePlayer.GetAnimationList().Single(item => item != "RESET")).Duplicate();
                if (!double.IsFinite(animation.Length) || animation.Length <= 0)
                {
                    throw new InvalidDataException($"动作时长无效：{name}");
                }
                var mapped = new HashSet<string>();
                for (var track = animation.GetTrackCount() - 1; track >= 0; track--)
                {
                    var path = animation.TrackGetPath(track);
                    if (path.GetSubNameCount() != 1 || Skeleton.FindBone(path.GetSubName(0)) < 0)
                    {
                        // 跳过动画 FBX 中仅用于源绑定工具的辅助代理轨道（如 B-spineProxy）
                        animation.RemoveTrack(track);
                        continue;
                    }
                    var bone = path.GetSubName(0).ToString();
                    mapped.Add(bone);
                    animation.TrackSetPath(track, new NodePath($"{Model.GetPathTo(Skeleton)}:{bone}"));
                }
                if (Motion3DClip.RequiredBones.Any(name => !mapped.Contains(name)))
                {
                    throw new InvalidDataException($"{name} 没有覆盖全部必需骨骼。");
                }
                animation.LoopMode = Animation.LoopModeEnum.None;
                library.AddAnimation(key, animation);
                m_durations.Add(key, (float)animation.Length);
                GD.Print($"MOTION3D_FBX_LOADED action={key} duration={animation.Length:F6} bones={mapped.Count} tracks={animation.GetTrackCount()}");
            }
            finally
            {
                source.Free();
            }
        }
        Attachment = new BoneAttachment3D { Name = "GreatswordAttachment", BoneName = "B-handProp.R" };
        Skeleton.AddChild(Attachment);
        WeaponFileName = "Human_Greatsword.fbx";
        Weapon = load(Path.Combine(root, "Models", "Weapons", WeaponFileName));
        Attachment.AddChild(Weapon);
        // 原武器沿局部 +Y，原点已位于握柄；保留 FBX 原始尺寸、朝向和握点。
        select("attack");
    }

    /// <summary>Must be called after Model is added to the scene tree so Skeleton.GlobalTransform is valid.</summary>
    public void analyzeWeapons()
    {
        var previous = m_action;
        foreach (var key in m_durations.Keys)
        {
            select(key);
            beginFrame();
            var analysis = Motion3DWeaponAnalyzer.analyze(sampleBone, Duration, m_actionPaths[key], WeaponFileName);
            m_weapons[key] = analysis;
            GD.Print($"MOTION3D_WEAPON_ANALYZED action={key} kind={analysis.WeaponKind} grip={analysis.GripStyle} vfx={analysis.HasWeaponVfx} twoHand={analysis.TwoHandRatio * 100f:F0}% spacing={analysis.AvgHandSpacingMeters:F2}m");
        }
        select(string.IsNullOrEmpty(previous) ? "attack" : previous);
    }

    public void select(string action)
    {
        if (!m_durations.ContainsKey(action))
        {
            throw new ArgumentException("动作只能是 attack 或 idle。", nameof(action));
        }
        m_action = action;
        m_samples.Clear();
        m_player.Play(action);
    }

    public void beginFrame()
    {
        m_samples.Clear();
    }

    public void seek(float time)
    {
        m_player.Seek(Math.Clamp(time, 0, Duration), true);
        Attachment.OnSkeletonUpdate();
    }

    public Motion3DBone sampleBone(string name, float time)
    {
        time = Math.Clamp(time, 0, Duration);
        if (!m_samples.TryGetValue(time, out var snapshot))
        {
            seek(time);
            snapshot = new();
            foreach (var (boneName, index) in m_boneIndices)
            {
                var pose = Skeleton.GlobalTransform * Skeleton.GetBoneGlobalPose(index);
                var children = Skeleton.GetBoneChildren(index);
                // 非末端用连续关节作尾点；末端沿 Blender 骨骼局部 +Y 延伸。
                var nextName = boneName.Replace("upperArm", "forearm").Replace("forearm", "hand");
                if (boneName.Contains("upperArm", StringComparison.Ordinal))
                {
                    nextName = boneName.Replace("upperArm", "forearm");
                }
                var next = nextName != boneName ? Skeleton.FindBone(nextName) : -1;
                if (next < 0 && children.Length > 0)
                {
                    next = children[0];
                }
                var tail = next >= 0 ? (Skeleton.GlobalTransform * Skeleton.GetBoneGlobalPose(next)).Origin
                    : pose * new Vector3(0, .1f, 0);
                // 道具轴必须与原剑 +Y 一致，不能取手指或其他子骨骼。
                if (boneName.Contains("handProp", StringComparison.Ordinal))
                {
                    tail = pose * new Vector3(0, .1f, 0);
                }
                snapshot.Add(boneName, new(toZUp(pose.Origin), toZUp(tail)));
            }
            m_samples.Add(time, snapshot);
        }
        return snapshot[name];
    }

    public Vector3 worldBone(string name) =>
        (Skeleton.GlobalTransform * Skeleton.GetBoneGlobalPose(m_boneIndices[name])).Origin;

    public static NumericsVector3 toZUp(Vector3 point) => new(point.X, -point.Z, point.Y);

    private static Node3D load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("缺少外部 FBX 文件。请设置 FLASHMAN_FBX_ROOT 或 --fbx-root。", path);
        }
        using var document = new FbxDocument();
        using var state = new FbxState();
        var result = document.AppendFromFile(path, state);
        if (result != Error.Ok)
        {
            throw new InvalidDataException($"FBX 加载失败：{path} ({result})");
        }
        return document.GenerateScene(state, 60, false, false) as Node3D
            ?? throw new InvalidDataException($"FBX 没有生成 3D 场景：{path}");
    }
}
