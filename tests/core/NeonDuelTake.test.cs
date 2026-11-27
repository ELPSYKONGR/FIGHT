using System.Numerics;
using FlashManFight.Core.Samples;

internal static class NeonDuelChecks
{
    public static void run()
    {
        var cyan = NeonDuelTake.Cyan;
        var red = NeonDuelTake.Red;
        var landing = cyan.sample(NeonDuelTake.SLAM);
        Check(Vector2.Distance(landing.getTip(cyan.BladeLength), NeonDuelTake.GroundContact) < 0.01f, "slam tip on floor");
        var stab = cyan.sample(NeonDuelTake.BLOCK);
        var guard = red.sample(NeonDuelTake.BLOCK);
        Check(Vector2.Distance(stab.getTip(cyan.BladeLength), NeonDuelTake.BladeContact) < 0.01f &&
            PointDistance(NeonDuelTake.BladeContact, guard.Grip, guard.getTip(red.BladeLength)) < 0.01f, "same contact on both blades");
        Check(cyan.sample(0.72f).LeadFoot.Y < NeonDuelTake.FLOOR - 150 && red.sample(0).LeadFoot == red.sample(1.04f).LeadFoot,
            "one airborne, responder planted");
        Check(cyan.ID.Value == "actor-01" && red.ID.Value == "actor-02", "actor identities do not depend on role or palette");
        var frames = Enumerable.Range(0, 99).Select(i => (cyan.sample(i / 60f), red.sample(i / 60f))).ToArray();
        Check(Enumerable.Range(0, 99).Reverse().All(i => (cyan.sample(i / 60f), red.sample(i / 60f)) == frames[i]), "cold backwards seeks match forwards sampling");
        for (var i = 0; i <= 792; ++i)
        {
            var t = i / 480f;
            var a = cyan.sample(t);
            var b = red.sample(t);
            var aTip = a.getTip(cyan.BladeLength);
            var bTip = b.getTip(red.BladeLength);
            Check(Math.Max(aTip.Y, bTip.Y) <= NeonDuelTake.FLOOR + 0.01f, $"no blade penetrates floor at {t}");
            var clearance = BladeDistance(a.Grip, aTip, b.Grip, bTip);
            if (t < NeonDuelTake.BLOCK - 0.0001f || t > 1.3301f)
            {
                Check(clearance > 0, $"blades meet outside the authored guard hold at {t}");
            }
            if (t >= 0.95f && t <= 1.045f)
            {
                Check(clearance > 32, $"no false blade clash on landing at {t}");
            }
            if (t >= 1.55f)
            {
                Check(clearance > 32 &&
                    Math.Min(b.Grip.X, bTip.X) > a.Head.X + 80, $"readable miss and body clearance at {t}");
            }
        }
        Console.WriteLine("DUEL_GEOMETRY_OK");

        static float BladeDistance(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            var ab = b - a;
            var cd = d - c;
            var denominator = Cross(ab, cd);
            if (denominator != 0 && Cross(c - a, cd) / denominator is >= 0 and <= 1 && Cross(c - a, ab) / denominator is >= 0 and <= 1)
            {
                return 0;
            }
            return Math.Min(Math.Min(PointDistance(a, c, d), PointDistance(b, c, d)),
                Math.Min(PointDistance(c, a, b), PointDistance(d, a, b)));
        }

        static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;

        static float PointDistance(Vector2 p, Vector2 start, Vector2 end)
        {
            var d = end - start;
            return Vector2.Distance(p, start + d * Math.Clamp(Vector2.Dot(p - start, d) / d.LengthSquared(), 0, 1));
        }

        static void Check(bool isValid, string message)
        {
            if (!isValid)
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
