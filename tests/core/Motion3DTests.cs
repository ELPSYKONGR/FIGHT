using System.Numerics;
using System.Text.Json;
using FlashManFight.Core.Motion3D;

namespace FlashManFight.Core.Smoke;

internal static class Motion3DTests
{
    public static void runAll()
    {
        // 仅用于解析及投影契约的合成夹具，绝不作为演示动作素材。
        var bones = Motion3DClip.RequiredBones.ToDictionary(name => name,
            _ => new { head = new[] { 0f, 0f, 1f }, tail = new[] { 0f, 0f, 2f } });
        var json = JsonSerializer.Serialize(new
        {
            schema_version = 1,
            source_name = "parser-fixture",
            fps = 30,
            first_frame = 1,
            last_frame = 2,
            samples = new[] { new { frame = 1f, bones }, new { frame = 2f, bones } },
        });
        var clip = Motion3DClip.parse(json);
        check(clip.SampleCount == 2 && MathF.Abs(clip.Duration - 1f / 30) < 1e-6f, "source timing");
        check(clip.sampleBone("B-hips", .01f).Head == Vector3.UnitZ, "source coordinates");
        check(Motion3DRetarget.sample(clip, .01f, 38f) ==
            Motion3DRetarget.sample(clip.sampleBone, .01f, 38f), "live sampler matches clip");
        var point = new Vector3(2, 3, 4);
        check(Vector2.Distance(Motion3DRetarget.project(point, 0), new(2, -4)) < 1e-5f, "Z-up projection");
        check(Vector2.Distance(Motion3DRetarget.project(point, 90), new(-3, -4)) < 1e-5f, "yaw rotates real depth");
        check(Motion3DRetarget.project(Vector3.UnitX, 90).Length() < 1e-5f, "depth foreshortening");
        rejects(json.Replace("\"fps\":30", "\"fps\":0"));
        rejects(json.Replace("\"frame\":2", "\"frame\":1"));
        rejects(json.Replace("B-head", "missing-head"));

        // 武器类型自动分析契约：纯骨骼推导 + 元数据融合 + 无特效判定
        var compactTwoHand = Motion3DWeaponAnalyzer.analyze(
            (name, _) => name switch
            {
                "B-hand.R" => new(new(0f, 0f, 1.0f), new(0f, 0f, 1.1f)),
                "B-hand.L" => new(new(0f, 0f, 0.78f), new(0f, 0f, 0.88f)),
                "B-handProp.R" => new(new(0f, 0f, 1.0f), new(0f, 0f, 1.2f)),
                _ => new(Vector3.Zero, Vector3.UnitZ),
            },
            1.0f,
            "Animations/Male/Combat/2H/HumanM@Attack2H01.fbx",
            "Human_Greatsword.fbx");
        check(compactTwoHand.WeaponKind == Motion3DWeaponKind.Greatsword
            && compactTwoHand.GripStyle == Motion3DGripStyle.TwoHandedCompact
            && !compactTwoHand.HasWeaponVfx
            && compactTwoHand.TwoHandRatio >= 0.99f, "weapon analyzer detects Greatsword with no VFX");

        var wideTwoHand = Motion3DWeaponAnalyzer.analyze(
            (name, _) => name switch
            {
                "B-hand.R" => new(new(0f, 0f, 1.2f), new(0f, 0f, 1.3f)),
                "B-hand.L" => new(new(0f, 0f, 0.55f), new(0f, 0f, 0.65f)),
                "B-handProp.R" => new(new(0f, 0f, 1.2f), new(0f, 0f, 1.4f)),
                _ => new(Vector3.Zero, Vector3.UnitZ),
            },
            1.0f);
        check(wideTwoHand.WeaponKind == Motion3DWeaponKind.Polearm
            && wideTwoHand.GripStyle == Motion3DGripStyle.TwoHandedWide, "weapon analyzer infers Polearm from wide grip");

        var oneHand = Motion3DWeaponAnalyzer.analyze(
            (name, _) => name switch
            {
                "B-hand.R" => new(new(0.4f, 0f, 1.0f), new(0.4f, 0f, 1.1f)),
                "B-hand.L" => new(new(-0.45f, 0f, 0.9f), new(-0.45f, 0f, 1.0f)),
                "B-handProp.R" => new(new(0.4f, 0f, 1.0f), new(0.4f, 0f, 1.2f)),
                _ => new(Vector3.Zero, Vector3.UnitZ),
            },
            1.0f);
        check(oneHand.WeaponKind == Motion3DWeaponKind.OneHandSword
            && oneHand.GripStyle == Motion3DGripStyle.OneHanded, "weapon analyzer infers OneHandSword");

        Console.WriteLine("MOTION3D_CONTRACT_OK");
    }

    private static void rejects(string json)
    {
        try
        {
            Motion3DClip.parse(json);
        }
        catch (ArgumentException)
        {
            return;
        }
        throw new InvalidOperationException("Invalid source data was accepted.");
    }

    private static void check(bool isValid, string name)
    {
        if (!isValid)
        {
            throw new InvalidOperationException(name);
        }
        Console.WriteLine($"PASS motion3d {name}");
    }
}
