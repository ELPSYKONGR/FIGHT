using System.Numerics;
using System.Text.Json;

namespace FlashManFight.Core.Motion3D;

public readonly record struct Motion3DBone(Vector3 Head, Vector3 Tail);

/// <summary>读取 Z-up 世界坐标骨骼采样；时间零点为首个实际采样帧。</summary>
public sealed class Motion3DClip
{
    public static IReadOnlyList<string> RequiredBones
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        "B-hips", "B-spine", "B-chest", "B-neck", "B-head",
        "B-shoulder.L", "B-upperArm.L", "B-forearm.L", "B-hand.L", "B-handProp.L",
        "B-shoulder.R", "B-upperArm.R", "B-forearm.R", "B-hand.R", "B-handProp.R",
        "B-thigh.L", "B-shin.L", "B-foot.L", "B-toe.L",
        "B-thigh.R", "B-shin.R", "B-foot.R", "B-toe.R",
    });

    private readonly float[] m_frames;
    private readonly Dictionary<string, Motion3DBone[]> m_bones;

    public float FPS
    {
        get;
    }
    public int SampleCount => m_frames.Length;
    public float Duration => (m_frames[^1] - m_frames[0]) / FPS;

    private Motion3DClip(float fps, float[] frames, Dictionary<string, Motion3DBone[]> bones)
    {
        FPS = fps;
        m_frames = frames;
        m_bones = bones;
    }

    public static Motion3DClip parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("骨骼 JSON 不能为空。", nameof(json));
        }
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var fps = root.GetProperty("fps").GetSingle();
            var samples = root.GetProperty("samples");
            if (!float.IsFinite(fps) || fps <= 0 || samples.GetArrayLength() == 0)
            {
                throw new ArgumentException("FPS 必须为正数且至少需要一个采样。", nameof(json));
            }
            var frames = new float[samples.GetArrayLength()];
            var bones = RequiredBones.ToDictionary(name => name, _ => new Motion3DBone[frames.Length]);
            for (var i = 0; i < frames.Length; i++)
            {
                var sample = samples[i];
                frames[i] = sample.GetProperty("frame").GetSingle();
                if (!float.IsFinite(frames[i]) || (i > 0 && frames[i] <= frames[i - 1]))
                {
                    throw new ArgumentException("采样帧号必须有限且严格递增。", nameof(json));
                }
                var frameBones = sample.GetProperty("bones");
                foreach (var name in RequiredBones)
                {
                    var bone = frameBones.GetProperty(name);
                    bones[name][i] = new(readVector(bone.GetProperty("head")), readVector(bone.GetProperty("tail")));
                }
            }
            if (!float.IsFinite((frames[^1] - frames[0]) / fps))
            {
                throw new ArgumentException("采样时长溢出。", nameof(json));
            }
            return new(fps, frames, bones);
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException
            or FormatException or OverflowException)
        {
            throw new ArgumentException("骨骼 JSON 结构、坐标或必需骨骼无效。", nameof(json), error);
        }
    }

    public Motion3DBone sampleBone(string name, float timeSeconds)
    {
        if (!float.IsFinite(timeSeconds) || name is null || !m_bones.TryGetValue(name, out var bones))
        {
            throw new ArgumentException("时间必须有限，骨骼名必须存在。");
        }
        var frame = m_frames[0] + Math.Clamp(timeSeconds, 0, Duration) * FPS;
        var index = Array.BinarySearch(m_frames, frame);
        if (index >= 0)
        {
            return bones[index];
        }
        var after = Math.Clamp(~index, 1, SampleCount - 1);
        var before = after - 1;
        var weight = (frame - m_frames[before]) / (m_frames[after] - m_frames[before]);
        return new(Vector3.Lerp(bones[before].Head, bones[after].Head, weight),
            Vector3.Lerp(bones[before].Tail, bones[after].Tail, weight));
    }

    private static Vector3 readVector(JsonElement element)
    {
        if (element.GetArrayLength() != 3)
        {
            throw new ArgumentException("骨骼坐标必须为三维数组。");
        }
        var result = new Vector3(element[0].GetSingle(), element[1].GetSingle(), element[2].GetSingle());
        if (!float.IsFinite(result.X) || !float.IsFinite(result.Y) || !float.IsFinite(result.Z))
        {
            throw new ArgumentException("骨骼坐标必须有限。");
        }
        return result;
    }
}
