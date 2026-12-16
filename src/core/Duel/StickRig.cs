namespace FlashManFight.Core.Duel;

/// <summary>Two-bone IK rig solver strictly adhering to RedStickman and Lightsaber proportions.</summary>
public readonly record struct StickRig(
    Vec2 Head,
    Vec2 Shoulder,
    Vec2 SpineMid,
    Vec2 Hip,
    Vec2 FrontSole,
    Vec2 FrontKnee,
    Vec2 RearSole,
    Vec2 RearKnee,
    Vec2 Grip,
    Vec2 RightElbow,
    Vec2 LeftHand,
    Vec2 LeftElbow,
    Vec2 Axis,
    int Facing)
{
    public const float DIAMETER = 57.2f;
    public const float SHOULDER = 70f;
    public const float HEAD = 105f;
    public const float THIGH = 64f;
    public const float SHIN = 62f;
    public const float UPPER_ARM = 46f;
    public const float FOREARM = 44f;
    public const float SECOND_GRIP = .22f * DIAMETER;
    public const float EMITTER_OFFSET = .62f * DIAMETER;
    public const float TIP_OFFSET = 2.43f * DIAMETER;
    private const float SHOULDER_HALF_WIDTH = .05f * DIAMETER;
    public static readonly Vec2 s_ankleOffset = new(0, -8.8f);

    public Vec2 Emitter => Grip + Axis * EMITTER_OFFSET;

    public Vec2 Tip => Grip + Axis * TIP_OFFSET;

    public Vec2 RightShoulder => Shoulder + new Vec2(Facing * SHOULDER_HALF_WIDTH, 0);

    public Vec2 LeftShoulder => Shoulder - new Vec2(Facing * SHOULDER_HALF_WIDTH, 0);

    public float MassX => .08f * Head.X + .46f * SpineMid.X +
        .05f * (RightElbow.X + LeftElbow.X) + .18f * (FrontKnee.X + RearKnee.X);

    public static StickRig solve(StickPose p)
    {
        var f = p.Facing >= 0 ? 1f : -1f;
        var lean = p.Lean * (MathF.PI / 180f);
        var spine = new Vec2(f * MathF.Sin(lean), -MathF.Cos(lean));
        var forward = new Vec2(f * MathF.Cos(lean), MathF.Sin(lean));
        var hip = new Vec2(p.HipX, p.HipY);
        var shoulder = hip + spine * SHOULDER;
        var spineMid = hip.lerp(shoulder, .5f) - forward * p.Bend;
        var headDir = (shoulder - spineMid).normalized();
        var head = shoulder + headDir * (HEAD - SHOULDER);

        var ang = p.Angle * (MathF.PI / 180f);
        var axis = new Vec2(f * MathF.Cos(ang), MathF.Sin(ang));
        var grip = new Vec2(p.HipX + f * p.GripX, p.HipY + p.GripY);
        var free = new Vec2(p.HipX + f * p.FreeX, p.HipY + p.FreeY);
        var left = free.lerp(grip + axis * SECOND_GRIP, p.Hands);

        var front = new Vec2(p.FrontX, -p.FrontLift);
        var rear = new Vec2(p.RearX, -p.RearLift);

        // 双肩落在躯干实心轮廓内；主手与副手保持各自的解剖身份。
        var rightShoulder = shoulder + new Vec2(f * SHOULDER_HALF_WIDTH, 0);
        var leftShoulder = shoulder - new Vec2(f * SHOULDER_HALF_WIDTH, 0);
        return new(
            head,
            shoulder,
            spineMid,
            hip,
            front,
            solveTwoBone(hip, front + s_ankleOffset, THIGH, SHIN, -f),
            rear,
            solveTwoBone(hip, rear + s_ankleOffset, THIGH, SHIN, -f),
            grip,
            solveArm(rightShoulder, grip),
            left,
            solveArm(leftShoulder, left),
            axis,
            p.Facing >= 0 ? 1 : -1);
    }

    private static Vec2 solveArm(Vec2 shoulder, Vec2 hand)
    {
        var span = hand - shoulder;
        var d = Math.Clamp(span.Length, UPPER_ARM - FOREARM + .01f, UPPER_ARM + FOREARM - .01f);
        var dir = span.normalized();
        var along = (UPPER_ARM * UPPER_ARM - FOREARM * FOREARM + d * d) / (2f * d);
        var height = MathF.Sqrt(MathF.Max(0f, UPPER_ARM * UPPER_ARM - along * along));

        // 肘部朝下的极向随手越过肩下方连续转动，不能用 sign 突然翻面。
        // pole 是定长双骨肘圆的屏幕投影；其余偏移在景深方向，不拉伸任一骨段。
        var pole = span.X / MathF.Sqrt(span.X * span.X + 40f * 40f);
        return shoulder + dir * along + dir.rotated(MathF.PI / 2f) * (height * pole);
    }

    private static Vec2 solveTwoBone(Vec2 root, Vec2 end, float a, float b, float side)
    {
        var span = end - root;
        var d = Math.Clamp(span.Length, MathF.Abs(a - b) + .01f, a + b - .01f);
        var dir = span.normalized();
        var along = (a * a - b * b + d * d) / (2f * d);
        var height = MathF.Sqrt(MathF.Max(0f, a * a - along * along));
        return root + dir * along + dir.rotated(side * MathF.PI / 2f) * height;
    }
}
