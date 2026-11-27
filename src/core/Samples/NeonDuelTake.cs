using System.Numerics;
using FlashManFight.Core.ECS;

namespace FlashManFight.Core.Samples;

/// <summary>Hand-authored landmarks in a 1280 x 720 stage. Angles are unwrapped for continuous sweeps.</summary>
public readonly record struct DuelPose(Vector2 Head, Vector2 Hip, Vector2 LeadFoot, Vector2 RearFoot, Vector2 Grip, float BladeDegrees)
{
    public Vector2 getTip(float bladeLength) => Grip + direction(BladeDegrees) * bladeLength;

    internal static Vector2 direction(float degrees)
    {
        var (sine, cosine) = MathF.SinCos(float.DegreesToRadians(degrees));
        return new(cosine, sine);
    }
}

/// <summary>A seekable actor track in this take, not a combat component or a runtime decision maker.</summary>
public sealed class DuelActorTrack
{
    private readonly (float Time, DuelPose Pose)[] m_keys;
    public EntityID ID
    {
        get;
    }
    public float BladeLength
    {
        get;
    }

    internal DuelActorTrack(string id, float bladeLength, (float, DuelPose)[] keys)
    {
        ID = new EntityID(id);
        BladeLength = bladeLength;
        m_keys = keys;
    }

    public DuelPose sample(float seconds)
    {
        for (var i = 1; i < m_keys.Length; ++i)
        {
            var (end, b) = m_keys[i];
            if (seconds > end)
            {
                continue;
            }
            var (start, a) = m_keys[i - 1];
            var u = Math.Clamp((seconds - start) / (end - start), 0, 1);
            var weight = u * u * (3 - 2 * u);
            return new(Vector2.Lerp(a.Head, b.Head, weight), Vector2.Lerp(a.Hip, b.Hip, weight),
                Vector2.Lerp(a.LeadFoot, b.LeadFoot, weight), Vector2.Lerp(a.RearFoot, b.RearFoot, weight),
                Vector2.Lerp(a.Grip, b.Grip, weight), float.Lerp(a.BladeDegrees, b.BladeDegrees, weight));
        }
        return m_keys[^1].Pose;
    }
}

/// <summary>Only the visible excerpt of run_20261123_220738_532721. See docs/样片-霓虹交锋.md for provenance.</summary>
public static class NeonDuelTake
{
    public const string REVISION = "neon-duel-r1";
    public const int FPS = 60;
    public const float DURATION = 1.65f;
    public const float FLOOR = 590;
    public const float SLAM = 0.99845805f;
    public const float BLOCK = 1.30031746f;
    public const float MISS = 1.60217687f;
    public static Vector2 GroundContact => new(683, FLOOR);
    public static Vector2 BladeContact => new(733, 526);

    // These grips define the two physical contacts; the miss deliberately has no contact point.
    private static readonly Vector2 s_landingGrip = GroundContact - DuelPose.direction(17) * 172;
    private static readonly Vector2 s_thrustGrip = BladeContact - DuelPose.direction(-4.25f) * 172;
    private static readonly Vector2 s_guardGrip = new(810, 489);
    private static float aim(Vector2 grip) => float.RadiansToDegrees(MathF.Atan2(BladeContact.Y - grip.Y, BladeContact.X - grip.X));

    // Columns: head, hip, lead sole, rear sole, grip and blade bearing. Feet are world-space pins, not root offsets.
    public static DuelActorTrack Cyan
    {
        get;
    } = new("actor-01", 172,
    [
        (0,     new(new(392, 490), new(390, 545), new(408, 590), new(372, 590), new(413, 502), -36)),
        (0.23f, new(new(397, 496), new(389, 550), new(408, 590), new(372, 590), new(415, 501), -48)),
        (0.32f, new(new(408, 486), new(400, 540), new(422, 585), new(372, 590), new(428, 489), -55)),
        (0.54f, new(new(480, 356), new(487, 407), new(505, 445), new(467, 430), new(503, 345), -103)),
        (0.72f, new(new(492, 328), new(502, 384), new(512, 429), new(478, 407), new(510, 320), -119)),
        (0.88f, new(new(495, 360), new(502, 411), new(514, 458), new(477, 435), new(508, 346), -90)),
        (0.95f, new(new(510, 420), new(506, 471), new(528, 512), new(485, 500), new(532, 411), -52)),
        (SLAM,  new(new(523, 519), new(507, 555), new(549, 590), new(477, 590), s_landingGrip, 17)),
        (1.03f, new(new(523, 519), new(507, 555), new(549, 590), new(477, 590), s_landingGrip, 17)),
        (1.15f, new(new(482, 497), new(472, 548), new(517, 581), new(477, 590), new(498, 525), 10)),
        (1.22f, new(new(485, 501), new(470, 551), new(510, 590), new(477, 590), new(485, 527), 11)),
        (1.26f, new(new(509, 503), new(490, 552), new(539, 579), new(477, 590), new(513, 531), 5)),
        (BLOCK, new(new(549, 508), new(517, 553), new(572, 590), new(477, 590), s_thrustGrip, aim(s_thrustGrip))),
        (1.33f, new(new(549, 508), new(517, 553), new(572, 590), new(477, 590), s_thrustGrip, aim(s_thrustGrip))),
        (1.45f, new(new(495, 483), new(484, 540), new(531, 575), new(477, 590), new(520, 495), -23)),
        (1.54f, new(new(448, 473), new(460, 526), new(480, 577), new(431, 568), new(473, 480), -45)),
        (MISS,  new(new(415, 485), new(430, 538), new(453, 590), new(411, 590), new(441, 495), -42)),
        (DURATION, new(new(411, 492), new(429, 543), new(453, 590), new(411, 590), new(438, 504), -42))
    ]);

    public static DuelActorTrack Red
    {
        get;
    } = new("actor-02", 211,
    [
        (0,     new(new(886, 447), new(890, 521), new(856, 590), new(932, 590), new(851, 461), -144)),
        (0.35f, new(new(877, 451), new(886, 524), new(856, 590), new(932, 590), new(844, 465), -143)),
        (0.67f, new(new(864, 447), new(875, 522), new(856, 590), new(932, 590), new(833, 459), -140)),
        (0.84f, new(new(892, 452), new(900, 526), new(856, 590), new(932, 590), new(858, 476), -164)),
        (0.96f, new(new(918, 458), new(918, 535), new(856, 590), new(932, 590), new(906, 483), -154)),
        (SLAM,  new(new(928, 469), new(917, 541), new(856, 590), new(932, 590), new(912, 497), -155)),
        (1.04f, new(new(928, 469), new(917, 541), new(856, 590), new(932, 590), new(912, 497), -155)),
        (1.17f, new(new(916, 451), new(907, 525), new(856, 590), new(932, 590), new(885, 472), -162)),
        (1.22f, new(new(909, 461), new(901, 531), new(840, 575), new(932, 590), new(882, 480), -204)),
        (BLOCK, new(new(854, 463), new(866, 536), new(826, 590), new(932, 590), s_guardGrip, aim(s_guardGrip) - 360)),
        (1.33f, new(new(854, 463), new(866, 536), new(826, 590), new(932, 590), s_guardGrip, aim(s_guardGrip) - 360)),
        (1.405f, new(new(900, 459), new(880, 530), new(826, 590), new(932, 590), new(886, 490), -205)),
        (1.47f, new(new(902, 447), new(883, 522), new(826, 590), new(932, 590), new(879, 463), -128)),
        (1.55f, new(new(883, 444), new(884, 519), new(819, 574), new(932, 590), new(853, 451), -101)),
        (MISS,  new(new(833, 455), new(852, 526), new(807, 590), new(932, 590), new(788, 473), -168)),
        (DURATION, new(new(816, 462), new(844, 533), new(807, 590), new(915, 578), new(770, 482), -195))
    ]);
}
