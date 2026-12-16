using System.Numerics;
using FlashManFight.Core.Duel;

namespace FlashManFight.Core.Solo;

public readonly record struct StudySize(float Head, float Upper, float Forearm, float Thigh, float Shank);

public readonly record struct StudyFrame(SoloPose Pose, float Pan, Vector3 Waist, Vector3 Rib,
    Vector3 HeelA, Vector3 HeelB, float HeadError, float HipError);

public static class SparkyStudy
{
    public const int START = 1236;
    public const int COUNT = 50;
    public const int FPS = 48;
    public const float FLOOR = 377;

    // 原片用估算的长肢比例。随时可切回工程定稿，不修改公共骨骼常量。
    public static StudySize dimensions(bool isStandard) => isStandard
        ? new(StickRig.DIAMETER, StickRig.UPPER_ARM, StickRig.FOREARM, StickRig.THIGH, StickRig.SHIN)
        : new(45, 54, 52, 89, 87);

    public static StudyFrame sample(float f, bool isStandard)
    {
        if (!float.IsFinite(f) || f < 0 || f >= COUNT)
        {
            throw new ArgumentOutOfRangeException(nameof(f));
        }
        var key = SparkyTrack.sample(MathF.Min(COUNT - 1, f));
        var size = dimensions(isStandard);
        var toe = isStandard ? 9 : 4;
        return solve(key, size, new(0, FLOOR), 1, new(-toe, toe));
    }

    internal static StudyFrame solve(SparkyTrack.Mark key, StudySize size, Vector2 origin, float scale, Vector2 toe)
    {
        Vector3 World(Vector2 p) => new((p.X - origin.X) * scale, (origin.Y - p.Y) * scale, 0);
        var a = World(key.FootA);
        var b = World(key.FootB);
        var pelvis = World(key.Hip);
        var up = Vector3.UnitY;
        var ankle = up * -StickRig.s_ankleOffset.Y;
        var reach = size.Thigh + size.Shank - 1.2f;
        // 把髋投到两条腿同时可达的范围，脚底锚点优先。
        for (var i = 0; i < 6; i++)
        {
            pelvis = within(a + ankle, pelvis, reach);
            pelvis = within(b + ankle, pelvis, reach);
        }
        var shift = pelvis - World(key.Hip);
        // 髋被支撑腿拉回时，优先用躯干前倾吸收差值，超出躯干可达范围才移动头。
        var chest = within(pelvis, World(key.Chest), StickRig.SHOULDER);
        var head = within(chest, World(key.Head), StickRig.HEAD - StickRig.SHOULDER);
        var neck = Vector3.Lerp(chest, head, .36f);
        // 腰段跟随髋，胸段朝颈部切线弯曲。肩和肘各自保留相位。
        var curvature = (head - chest) - (chest - pelvis) * .5f;
        var waist = Vector3.Lerp(pelvis, chest, .32f) - curvature * .09f;
        var rib = Vector3.Lerp(pelvis, chest, .73f) - curvature * .16f;
        var spine = (waist + rib) * .5f;
        var right = Side(1, a, World(key.KneeA), World(key.ElbowA), World(key.WristA), toe.X);
        var left = Side(-1, b, World(key.KneeB), World(key.ElbowB), World(key.WristB), toe.Y);
        var pose = new SoloPose(pelvis, spine, chest, neck, head, right, left);
        return new(pose, key.Pan, waist, rib, Heel(right), Heel(left),
            Vector3.Distance(head, World(key.Head)), shift.Length());

        static Vector3 Heel(BodySide side) => side.Sole - (side.Toe - side.Sole) * .28f
            + Vector3.UnitY * MathF.Min(8, side.Sole.Y * .38f);

        BodySide Side(int sign, Vector3 sole, Vector3 kneeTarget, Vector3 elbowTarget, Vector3 wristTarget, float toeX)
        {
            var knee = joint(pelvis, kneeTarget, sole + ankle, size.Thigh, size.Shank, sign);
            // 离地后踝可以前后摆动，按脚高逐步放开深度，避免折腿时膝被拉向髋踝中点。
            if (sole.Y > 0)
            {
                var target = within(pelvis, kneeTarget, size.Thigh - .5f);
                target = within(sole + ankle, target, size.Shank - .5f);
                var weight = Math.Clamp(sole.Y / 24, 0, 1);
                var projected = Vector3.Lerp(knee, target, weight * weight * (3 - 2 * weight));
                projected.Z = 0;
                if (Vector3.DistanceSquared(projected, pelvis) <= size.Thigh * size.Thigh)
                {
                    knee = projected;
                    knee.Z = sign * MathF.Sqrt(MathF.Max(0, size.Thigh * size.Thigh - Vector3.DistanceSquared(pelvis, projected)));
                    sole.Z = knee.Z - sign * MathF.Sqrt(MathF.Max(0, size.Shank * size.Shank - Vector3.DistanceSquared(sole + ankle, projected)));
                }
            }
            var toe = sole + new Vector3(toeX, MathF.Min(6, sole.Y * .2f), 0);
            var shoulder = chest + within(Vector3.Zero, (elbowTarget - chest) * .16f, 6);
            var elbow = segment(shoulder, elbowTarget, size.Upper, sign);
            var wrist = segment(elbow, wristTarget, size.Forearm, -sign);
            return new(pelvis, knee, sole, toe, shoulder, elbow, wrist);
        }
    }

    private static Vector3 within(Vector3 origin, Vector3 p, float radius)
    {
        var d = p - origin;
        return d.LengthSquared() > radius * radius ? origin + Vector3.Normalize(d) * radius : p;
    }

    // 正交投影只能观测 XY。由固定臂长补深度，遮挡处的深度符号是约定。
    private static Vector3 segment(Vector3 origin, Vector3 target, float length, int sign)
    {
        target.Z = origin.Z;
        var p = within(origin, target, length - .5f);
        p.Z += sign * MathF.Sqrt(MathF.Max(0, length * length - Vector3.DistanceSquared(origin, p)));
        return p;
    }

    // 固定髋踝后，膝在两球交圆上，取投影最接近标注的位置。
    private static Vector3 joint(Vector3 hip, Vector3 target, Vector3 ankle, float thigh, float shank, int sign)
    {
        var span = ankle - hip;
        var d = span.Length();
        var dir = span / d;
        var along = (thigh * thigh - shank * shank + d * d) / (2 * d);
        var radius = MathF.Sqrt(MathF.Max(0, thigh * thigh - along * along));
        var middle = hip + dir * along;
        var axis = new Vector3(-dir.Y, dir.X, 0);
        var offset = Math.Clamp(Vector3.Dot(target - middle, axis), -radius, radius);
        return middle + axis * offset + Vector3.UnitZ * (sign * MathF.Sqrt(MathF.Max(0, radius * radius - offset * offset)));
    }
}
