using System.Numerics;

namespace FlashManFight.Core.Motion3D;

public readonly record struct Motion3DRig(
    Vector2 Head, Vector2 Neck, Vector2 Chest, Vector2 Spine, Vector2 Hip,
    Vector2 LeftShoulder, Vector2 LeftElbow, Vector2 LeftHand,
    Vector2 RightShoulder, Vector2 RightElbow, Vector2 RightHand,
    Vector2 LeftKnee, Vector2 LeftAnkle, Vector2 LeftHeel, Vector2 LeftToe, Vector2 LeftSole,
    Vector2 RightKnee, Vector2 RightAnkle, Vector2 RightHeel, Vector2 RightToe, Vector2 RightSole,
    Vector2 Grip, Vector2 Axis);

/// <summary>先按定稿段长重定向真实 3D 骨骼方向，再正交投影；仅双手握持在屏幕空间约束。</summary>
public static class Motion3DRetarget
{
    public const float DIAMETER = 57.2f;
    public const float SECOND_GRIP = .22f * DIAMETER;
    private const float FOOT_RADIUS = .11f * DIAMETER;

    public static Vector2 project(Vector3 point, float yawDegrees)
    {
        if (!float.IsFinite(yawDegrees) || !float.IsFinite(point.X) ||
            !float.IsFinite(point.Y) || !float.IsFinite(point.Z))
        {
            throw new ArgumentException("投影坐标与角度必须有限。");
        }
        var radians = (yawDegrees % 360f) * (MathF.PI / 180f);
        return new(point.X * MathF.Cos(radians) - point.Y * MathF.Sin(radians), -point.Z);
    }

    public static Motion3DRig sample(Motion3DClip clip, float timeSeconds, float yawDegrees, bool mirrorX = false)
    {
        ArgumentNullException.ThrowIfNull(clip);
        return sample(clip.sampleBone, timeSeconds, yawDegrees, mirrorX);
    }

    /// <summary>从实时骨架或离线片段采样同一套 Z-up 骨骼契约，不依赖引擎。</summary>
    public static Motion3DRig sample(Func<string, float, Motion3DBone> sampleBone,
        float timeSeconds, float yawDegrees, bool mirrorX = false)
    {
        ArgumentNullException.ThrowIfNull(sampleBone);
        var sourceHip = Bone("B-hips").Head;
        var firstHip = sampleBone("B-hips", 0).Head;
        var sourceThigh = sampleBone("B-thigh.L", 0);
        var scale = 64f / MathF.Max(.001f, Vector3.Distance(sourceThigh.Head, sourceThigh.Tail));
        var hip = (sourceHip - firstHip) * scale;
        var chestDirection = direction(Bone("B-chest").Tail - sourceHip, Vector3.UnitZ);
        var chest = hip + chestDirection * 70f;
        var spine = hip + direction(Bone("B-spine").Tail - sourceHip, chestDirection) * 38f;
        var headDirection = direction(Bone("B-neck").Tail - Bone("B-neck").Head, chestDirection);
        var head = chest + headDirection * 35f;
        var neck = chest + headDirection * 12f;
        var shoulderAxis = direction(Bone("B-upperArm.L").Head - Bone("B-upperArm.R").Head, Vector3.UnitX);
        var leftShoulder = chest + shoulderAxis * (.05f * DIAMETER);
        var rightShoulder = chest - shoulderAxis * (.05f * DIAMETER);
        var leftArm = Arm("L", leftShoulder);
        var rightArm = Arm("R", rightShoulder);
        var leftLeg = Leg("L");
        var rightLeg = Leg("R");

        // 使用道具骨骼的真实剑轴；深度轴退化时保留相邻时刻的可见朝向。
        var prop = Bone("B-handProp.R");
        var axis = Project(prop.Tail - prop.Head);
        if (axis.LengthSquared() < 1e-8f)
        {
            var previous = sampleBone("B-handProp.R", MathF.Max(0, timeSeconds - 1f / 60));
            axis = Project(previous.Tail - previous.Head);
        }
        axis = axis.LengthSquared() > 1e-8f ? Vector2.Normalize(axis) : -Vector2.UnitY;
        var right = Project(rightShoulder);
        var left = Project(leftShoulder);
        var grip = (rightArm.Hand + leftArm.Hand - axis * SECOND_GRIP) * .5f;
        var rightReach = rightArm.Upper + rightArm.Lower - .001f;
        var leftReach = leftArm.Upper + leftArm.Lower - .001f;
        for (var i = 0; i < 24; i++)
        {
            grip = clampReach(grip, right, rightReach);
            grip = clampReach(grip, left - axis * SECOND_GRIP, leftReach);
        }
        var leftHand = grip + axis * SECOND_GRIP;
        var rightElbow = solveElbow(right, grip, rightArm.Elbow, rightArm.Upper, rightArm.Lower);
        var leftElbow = solveElbow(left, leftHand, leftArm.Elbow, leftArm.Upper, leftArm.Lower);

        // 以脚掌胶囊底缘接地，而非脚踝接地；统一平移保留抬脚高度差。
        var bottom = MathF.Max(MathF.Max(leftLeg.Heel.Y, leftLeg.Toe.Y),
            MathF.Max(rightLeg.Heel.Y, rightLeg.Toe.Y)) + FOOT_RADIUS;
        var offset = new Vector2(0, -bottom);
        return new(Project(head) + offset, Project(neck) + offset, Project(chest) + offset,
            Project(spine) + offset, Project(hip) + offset,
            left + offset, leftElbow + offset, leftHand + offset,
            right + offset, rightElbow + offset, grip + offset,
            leftLeg.Knee + offset, leftLeg.Ankle + offset, leftLeg.Heel + offset, leftLeg.Toe + offset,
            new Vector2(leftLeg.Heel.X, MathF.Max(leftLeg.Heel.Y, leftLeg.Toe.Y) + FOOT_RADIUS) + offset,
            rightLeg.Knee + offset, rightLeg.Ankle + offset, rightLeg.Heel + offset, rightLeg.Toe + offset,
            new Vector2(rightLeg.Heel.X, MathF.Max(rightLeg.Heel.Y, rightLeg.Toe.Y) + FOOT_RADIUS) + offset,
            grip + offset, axis);

        Motion3DBone Bone(string name) => sampleBone(name, timeSeconds);
        Vector2 Project(Vector3 point)
        {
            var projected = project(point, yawDegrees);
            return new(mirrorX ? -projected.X : projected.X, projected.Y);
        }
        Vector3 Direction(string name)
        {
            var bone = Bone(name);
            return direction(bone.Tail - bone.Head, Vector3.UnitZ);
        }
        (Vector2 Elbow, Vector2 Hand, float Upper, float Lower) Arm(string side, Vector3 shoulder)
        {
            var upper = Direction($"B-upperArm.{side}") * 46f;
            var lower = Direction($"B-forearm.{side}") * 44f;
            return (Project(shoulder + upper), Project(shoulder + upper + lower),
                MathF.Max(.01f, Project(upper).Length()), MathF.Max(.01f, Project(lower).Length()));
        }
        (Vector2 Knee, Vector2 Ankle, Vector2 Heel, Vector2 Toe) Leg(string side)
        {
            var knee = hip + Direction($"B-thigh.{side}") * 64f;
            var ankle = knee + Direction($"B-shin.{side}") * 62f;
            var toeBone = Bone($"B-toe.{side}");
            var footDirection = toeBone.Tail - toeBone.Head;
            footDirection.Z = 0;
            var heel = Project(ankle) + Vector2.UnitY * (8.8f - FOOT_RADIUS);
            var toe = heel + Project(direction(footDirection, -Vector3.UnitY)) * (.126f * DIAMETER);
            return (Project(knee), Project(ankle), heel, toe);
        }
    }

    private static Vector3 direction(Vector3 value, Vector3 fallback) =>
        value.LengthSquared() > 1e-10f ? Vector3.Normalize(value) : fallback;

    private static Vector2 clampReach(Vector2 point, Vector2 center, float reach)
    {
        var delta = point - center;
        return delta.Length() > reach ? center + Vector2.Normalize(delta) * MathF.Max(.001f, reach) : point;
    }

    private static Vector2 solveElbow(Vector2 shoulder, Vector2 hand, Vector2 sourceElbow, float upper, float lower)
    {
        var delta = hand - shoulder;
        var distance = delta.Length();
        if (distance < 1e-5f)
        {
            return shoulder + Vector2.UnitY * upper;
        }
        var axis = delta / distance;
        var along = (upper * upper - lower * lower + distance * distance) / (2 * distance);
        var height = MathF.Sqrt(MathF.Max(0, upper * upper - along * along));
        var normal = new Vector2(-axis.Y, axis.X);
        var side = Vector2.Dot(sourceElbow - shoulder, normal) >= 0 ? 1f : -1f;
        return shoulder + axis * along + normal * (height * side);
    }
}
