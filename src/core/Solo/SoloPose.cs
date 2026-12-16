using System.Numerics;
using FlashManFight.Core.Duel;

namespace FlashManFight.Core.Solo;

// 坐标为 Y 向上、Z 朝镜头。左右始终按解剖身份编号。
public readonly record struct BodySide(Vector3 Hip, Vector3 Knee, Vector3 Sole, Vector3 Toe,
    Vector3 Shoulder, Vector3 Elbow, Vector3 Wrist)
{
    public Vector3 Ankle => Sole + Vector3.UnitY * -StickRig.s_ankleOffset.Y;
    internal BodySide translate(Vector3 d) => new(Hip + d, Knee + d, Sole + d, Toe + d,
        Shoulder + d, Elbow + d, Wrist + d);
}

public readonly record struct SoloPose(Vector3 Pelvis, Vector3 Spine, Vector3 Chest, Vector3 Neck,
    Vector3 Head, BodySide Right, BodySide Left)
{
    // 沿用角色设计给出的质量权重，并扩展到三维。
    public Vector3 Center => .08f * Head + .46f * Spine + .05f * (Right.Elbow + Left.Elbow)
        + .18f * (Right.Knee + Left.Knee);

    internal SoloPose translate(Vector3 d) => new(Pelvis + d, Spine + d, Chest + d, Neck + d,
        Head + d, Right.translate(d), Left.translate(d));

    public Vector3[] points() =>
    [
        Pelvis, Spine, Chest, Neck, Head,
        Right.Hip, Right.Knee, Right.Ankle, Right.Sole, Right.Toe, Right.Shoulder, Right.Elbow, Right.Wrist,
        Left.Hip, Left.Knee, Left.Ankle, Left.Sole, Left.Toe, Left.Shoulder, Left.Elbow, Left.Wrist
    ];

    internal static SoloPose solve(Controls c)
    {
        const float RAD = MathF.PI / 180;
        var up = Vector3.UnitY;
        var facing = Forward(c.Body.Z);
        var chestDir = Forward(c.Body.Z + c.Twist.X);
        var lean = c.Body.Y * RAD;
        var axis = up * MathF.Cos(lean) + facing * MathF.Sin(lean);
        var pelvis = new Vector3(c.Body.X, c.Heights.X, 0);
        var spine = pelvis + axis * 35 - (facing * MathF.Cos(lean) - up * MathF.Sin(lean)) * c.Twist.Y;
        var chest = pelvis + axis * StickRig.SHOULDER;
        var neck = chest + Vector3.Normalize(chest - spine) * 12;
        var head = neck + (up * MathF.Cos(c.Twist.Z * RAD) + chestDir * MathF.Sin(c.Twist.Z * RAD)) * 23;
        return new(pelvis, spine, chest, neck, head, Side(1, c.RightArm, c.Feet.X, c.Heights.Y),
            Side(-1, c.LeftArm, c.Feet.Y, c.Heights.Z));

        static Vector3 Forward(float degrees) => new(MathF.Cos(degrees * RAD), 0, MathF.Sin(degrees * RAD));

        BodySide Side(int sign, Vector3 arm, float x, float lift)
        {
            var outDir = Forward(c.Body.Z - sign * 90);
            var hip = pelvis + outDir * 4;
            var sole = new Vector3(x, lift, 0);
            var ankle = sole - up * StickRig.s_ankleOffset.Y;
            var span = ankle - hip;
            var length = span.Length();
            var dir = span / length;
            var along = (StickRig.THIGH * StickRig.THIGH - StickRig.SHIN * StickRig.SHIN + length * length) / (2 * length);
            var pole = facing + outDir * .28f;
            var bend = Vector3.Normalize(pole - dir * Vector3.Dot(dir, pole));
            var knee = hip + dir * along + bend * MathF.Sqrt(MathF.Max(0, StickRig.THIGH * StickRig.THIGH - along * along));
            var toe = sole + facing * 13.4f + up * MathF.Min(6, lift * .16f);
            var shoulder = chest + Forward(c.Body.Z + c.Twist.X - sign * 90) * 6;
            var armDir = Forward(c.Body.Z + c.Twist.X - arm.Z * sign);
            Vector3 Segment(float a) => armDir * MathF.Sin(a * RAD) - up * MathF.Cos(a * RAD);
            var elbow = shoulder + Segment(arm.X) * StickRig.UPPER_ARM;
            var wrist = elbow + Segment(arm.Y) * StickRig.FOREARM;
            return new(hip, knee, sole, toe, shoulder, elbow, wrist);
        }
    }
}

internal readonly record struct Controls(Vector3 Body, Vector3 Twist, Vector3 Heights, Vector3 Feet,
    Vector3 RightArm, Vector3 LeftArm);
