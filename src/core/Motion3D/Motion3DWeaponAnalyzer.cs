using System.Numerics;

namespace FlashManFight.Core.Motion3D;

/// <summary>Weapon categories inferred automatically during 3D FBX-to-2D motion conversion.</summary>
public enum Motion3DWeaponKind
{
    Unknown,
    Unarmed,
    Lightsaber,
    Greatsword,
    OneHandSword,
    Polearm,
    Warhammer,
    Dagger,
}

/// <summary>Grip topology measured directly from 3D hand and prop-bone trajectories.</summary>
public enum Motion3DGripStyle
{
    Unarmed,
    OneHanded,
    TwoHandedCompact,
    TwoHandedWide,
}

/// <summary>Structured weapon classification result produced alongside FBX skeletal conversion.</summary>
public readonly record struct Motion3DWeaponAnalysis(
    Motion3DWeaponKind WeaponKind,
    Motion3DGripStyle GripStyle,
    bool HasWeaponVfx,
    float TwoHandRatio,
    float AvgHandSpacingMeters,
    float Confidence,
    string Evidence);

/// <summary>
/// Pure-C# weapon analyzer that fuses 3D skeletal kinematics (two-hand grip ratio and inter-hand spacing)
/// with FBX path/model hints to classify weapon type and VFX policy automatically.
/// </summary>
public static class Motion3DWeaponAnalyzer
{
    private const int SAMPLE_COUNT = 24;
    private const float TWO_HAND_AXIS_TOLERANCE = 0.28f;
    private const float WIDE_GRIP_THRESHOLD = 0.52f;
    private const float TWO_HAND_RATIO_THRESHOLD = 0.60f;

    public static Motion3DWeaponAnalysis analyze(
        Motion3DClip clip,
        string? sourcePath = null,
        string? weaponHint = null)
    {
        ArgumentNullException.ThrowIfNull(clip);
        return analyze(clip.sampleBone, clip.Duration, sourcePath, weaponHint);
    }

    public static Motion3DWeaponAnalysis analyze(
        Func<string, float, Motion3DBone> sampleBone,
        float durationSeconds,
        string? sourcePath = null,
        string? weaponHint = null)
    {
        ArgumentNullException.ThrowIfNull(sampleBone);
        var duration = MathF.Max(0f, durationSeconds);
        var twoHandHits = 0;
        var spacingSum = 0f;
        var steps = duration > 1e-4f ? SAMPLE_COUNT : 1;

        for (var i = 0; i < steps; i++)
        {
            var t = steps > 1 ? duration * (i / (float)(steps - 1)) : 0f;
            var handL = sampleBone("B-hand.L", t).Head;
            var handR = sampleBone("B-hand.R", t).Head;
            var propR = sampleBone("B-handProp.R", t);
            var axisVec = propR.Tail - propR.Head;
            var axis = axisVec.LengthSquared() > 1e-8f ? Vector3.Normalize(axisVec) : Vector3.UnitZ;

            var spacing = Vector3.Distance(handL, handR);
            spacingSum += spacing;

            var rel = handL - propR.Head;
            var along = Vector3.Dot(rel, axis);
            var perp = (rel - axis * along).Length();
            if (perp <= TWO_HAND_AXIS_TOLERANCE && along >= -0.85f && along <= 0.95f && spacing <= 0.95f)
            {
                twoHandHits++;
            }
        }

        var twoHandRatio = twoHandHits / (float)steps;
        var avgSpacing = spacingSum / steps;
        var gripStyle = twoHandRatio >= TWO_HAND_RATIO_THRESHOLD
            ? (avgSpacing >= WIDE_GRIP_THRESHOLD ? Motion3DGripStyle.TwoHandedWide : Motion3DGripStyle.TwoHandedCompact)
            : Motion3DGripStyle.OneHanded;

        var meta = $"{sourcePath ?? string.Empty} {weaponHint ?? string.Empty}".ToLowerInvariant();
        var (kind, confidence, metaReason) = resolveKind(gripStyle, meta);
        var hasVfx = kind == Motion3DWeaponKind.Lightsaber;
        var evidence = $"骨骼双手共握率 {twoHandRatio * 100f:F0}% (平均握距 {avgSpacing:F2}m · {gripStyle}) | {metaReason}";
        return new(kind, gripStyle, hasVfx, twoHandRatio, avgSpacing, confidence, evidence);
    }

    private static (Motion3DWeaponKind Kind, float Confidence, string Reason) resolveKind(
        Motion3DGripStyle gripStyle, string meta)
    {
        if (ContainsAny(meta, "lightsaber", "saber"))
        {
            return (Motion3DWeaponKind.Lightsaber, 0.98f, "资产线索: Lightsaber");
        }
        if (ContainsAny(meta, "greatsword", "claymore", "zweihander"))
        {
            return (Motion3DWeaponKind.Greatsword, gripStyle == Motion3DGripStyle.TwoHandedCompact ? 0.99f : 0.90f,
                "资产线索: Greatsword");
        }
        if (ContainsAny(meta, "polearm", "spear", "halberd", "lance"))
        {
            return (Motion3DWeaponKind.Polearm, 0.96f, "资产线索: Polearm");
        }
        if (ContainsAny(meta, "warhammer", "hammer", "mace"))
        {
            return (Motion3DWeaponKind.Warhammer, 0.95f, "资产线索: Warhammer");
        }
        if (ContainsAny(meta, "dagger", "knife"))
        {
            return (Motion3DWeaponKind.Dagger, 0.95f, "资产线索: Dagger");
        }
        if (ContainsAny(meta, "unarmed", "fist", "punch"))
        {
            return (Motion3DWeaponKind.Unarmed, 0.95f, "资产线索: Unarmed");
        }
        if (ContainsAny(meta, "\\2h\\", "/2h/", "2h0", "2h_"))
        {
            var kind = gripStyle == Motion3DGripStyle.TwoHandedWide
                ? Motion3DWeaponKind.Polearm
                : Motion3DWeaponKind.Greatsword;
            return (kind, 0.94f, "路径线索: 2H 双手重兵器");
        }
        if (ContainsAny(meta, "\\1h\\", "/1h/", "1h0", "sword"))
        {
            return (Motion3DWeaponKind.OneHandSword, 0.90f, "路径线索: 1H 单手剑");
        }

        // Pure skeletal fallback without any filename hints
        return gripStyle switch
        {
            Motion3DGripStyle.TwoHandedWide => (Motion3DWeaponKind.Polearm, 0.80f, "纯骨骼推导: 宽距双手长杆"),
            Motion3DGripStyle.TwoHandedCompact => (Motion3DWeaponKind.Greatsword, 0.82f, "纯骨骼推导: 紧凑双手重剑"),
            Motion3DGripStyle.OneHanded => (Motion3DWeaponKind.OneHandSword, 0.72f, "纯骨骼推导: 单手持握"),
            _ => (Motion3DWeaponKind.Unarmed, 0.65f, "纯骨骼推导: 徒手"),
        };

        static bool ContainsAny(string text, params string[] tokens) =>
            tokens.Any(token => text.Contains(token, StringComparison.Ordinal));
    }
}
