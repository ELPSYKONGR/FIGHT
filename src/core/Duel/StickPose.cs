namespace FlashManFight.Core.Duel;

/// <summary>
/// Facing-aware character pose aligned with RedStickman and Lightsaber specs.
/// HipX, FrontX, RearX are in world space; Grip, Free, Lean, Bend, Angle are relative to the actor's Facing (+1 right, -1 left).
/// </summary>
public readonly record struct StickPose(
    float HipX,
    float HipY,
    float Lean,
    float Bend,
    float FrontX,
    float FrontLift,
    float RearX,
    float RearLift,
    float GripX,
    float GripY,
    float Angle,
    float Hands,
    float FreeX,
    float FreeY,
    int Facing = 1,
    bool Back = false,
    bool Airborne = false)
{
    public StickPose shift(float dx) => this with
    {
        HipX = HipX + dx,
        FrontX = FrontX + dx,
        RearX = RearX + dx,
    };

    /// <summary>Mirrors world X coordinates and flips Facing across X = 0 while preserving all local combat angles.</summary>
    public StickPose mirror() => this with
    {
        HipX = -HipX,
        FrontX = -FrontX,
        RearX = -RearX,
        Facing = -Facing,
    };

    public float[] pack() =>
    [
        HipX, HipY, Lean, Bend, FrontX, FrontLift, RearX, RearLift,
        GripX, GripY, Angle, Hands, FreeX, FreeY,
    ];

    public static StickPose unpack(float[] v, int facing, bool back, bool airborne) => new(
        v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7],
        v[8], v[9], v[10], Math.Clamp(v[11], 0f, 1f), v[12], v[13], facing, back, airborne);
}
