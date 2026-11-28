using Godot;

namespace FlashManFight.Desktop.Samples;

public partial class BasicMotion
{
    // Left/right are anatomical. Feet are in floor space; hands are relative to the hip.
    private record struct Pose(Vector2 Hip, float Lean, Vector2 Left, Vector2 Right,
        Vector2 Grip, Vector2 Free, float Angle, float Reach, float Face)
    {
        public Pose shift(float x) => this with { Hip = Hip + Vector2.Right * x, Left = Left + Vector2.Right * x, Right = Right + Vector2.Right * x };
        public Pose swapFeet() => this with { Left = Right, Right = Left };
        public Pose flip() => this with
        {
            Hip = mirror(Hip), Left = mirror(Left), Right = mirror(Right), Lean = -Lean,
            Grip = mirror(Grip), Free = mirror(Free), Angle = 180 - Angle, Face = -Face,
        };

        private static Vector2 mirror(Vector2 v) => new(-v.X, v.Y);
    }

    private static Pose p(float x, float y, float lean, float lx, float ly, float rx, float ry,
        float gx, float gy, float fx, float fy, float angle, float reach = 1, float face = 1) =>
        new(new(x, y), lean, new(lx, ly), new(rx, ry), new(gx, gy), new(fx, fy), angle, reach, face);

    private static readonly Pose s_ready = p(0,-122,6, 30,0,-32,0, 50,-55,-23,-29, -54);
    private static readonly Pose s_left = p(10,-116,11, 30,0,-32,0, 51,-27,-43,-41, 13,.66f);
    private static readonly Pose s_high = p(8,-125,4, 30,0,-32,0, 60,-117,-40,-37, -93);
    private static readonly Pose s_stride = p(-3,-118,31, -34,-23,33,0, 48,-54,-36,-28, -49);
    private static readonly Track s_stopRight = stopRun(false);
    private static readonly Track s_stopLeft = stopRun(true);

    private sealed class Track(params (int Frame, Pose Key)[] keys)
    {
        public int End => keys[^1].Frame;

        public Pose at(float frame)
        {
            if (frame <= 0)
            {
                return keys[0].Key;
            }
            if (frame >= End)
            {
                return keys[^1].Key;
            }
            var i = 1;
            while (frame > keys[i].Frame)
            {
                i++;
            }
            var (start, a) = keys[i - 1];
            var (end, b) = keys[i];
            var (before, p) = keys[Math.Max(0, i - 2)];
            var (after, n) = keys[Math.Min(i + 1, keys.Length - 1)];
            var span = end - start;
            var u = (frame - start) / span;
            var ease = u * u * (3 - 2 * u);
            return new Pose(V(p.Hip,a.Hip,b.Hip,n.Hip, i == 1 ? speed(a) : null, i == keys.Length - 1 ? speed(b) : null),
                M(p.Lean,a.Lean,b.Lean,n.Lean), V(p.Left,a.Left,b.Left,n.Left), V(p.Right,a.Right,b.Right,n.Right),
                V(p.Grip,a.Grip,b.Grip,n.Grip), V(p.Free,a.Free,b.Free,n.Free),
                M(p.Angle,a.Angle,b.Angle,n.Angle, i == 1 ? swing(a) : null, i == keys.Length - 1 ? swing(b) : null),
                M(p.Reach,a.Reach,b.Reach,n.Reach), M(p.Face,a.Face,b.Face,n.Face));

            float M(float prev, float x, float y, float next, float? enter = null, float? exit = null)
            {
                var d = (y - x) / span;
                var v0 = enter ?? tangent((x - prev) / Math.Max(1, start - before), d);
                var v1 = exit ?? tangent(d, (next - y) / Math.Max(1, after - end));
                return Mathf.Lerp(x, y, ease) + span * u * (1 - u) * ((1 - u) * v0 - u * v1);
            }
            Vector2 V(Vector2 prev, Vector2 x, Vector2 y, Vector2 next, float? enter = null, float? exit = null) =>
                new(M(prev.X,x.X,y.X,next.X,enter,exit), M(prev.Y,x.Y,y.Y,next.Y));
        }

        private static float tangent(float a, float b) => MathF.Sign(a) == MathF.Sign(b)
            ? MathF.CopySign(MathF.Min(MathF.Abs(a), MathF.Abs(b)), a) : 0;
        private static float? swing(Pose p) => p == s_left ? 1 : p == s_high ? -.8f : null;
        private static float? speed(Pose p) => p == s_stride || p == s_stride.swapFeet() ||
            p == s_stride.swapFeet().shift(82) || p == s_stride.shift(55) ? 82f / 12 : null;
    }

    private static readonly Track s_step = new(
        (0,s_ready), (5,p(15,-121,11, 30,0,-27,-14, 49,-55,-24,-29, -52)),
        (10,p(28,-125,14, 30,0,18,0, 51,-58,-20,-32, -54)),
        (15,p(35,-123,16, 47,-25,18,0, 51,-56,-27,-27, -52)),
        (20,p(47,-120,11, 76,-8,18,0, 51,-55,-25,-28, -53)), (23,s_ready.shift(50)));

    private static readonly Track s_back = new(
        (0,s_ready), (5,p(-4,-118,13, 30,0,-41,-19, 50,-55,-25,-31, -51)),
        (12,p(-22,-118,12, 30,0,-80,0, 52,-56,-29,-35, -56)),
        (17,p(-38,-121,9, 15,-21,-80,0, 50,-57,-27,-34, -58)),
        (21,p(-45,-124,5, -12,-9,-80,0, 50,-55,-23,-32, -55)), (25,s_ready.shift(-48)));

    private static readonly Track s_turn = new(
        (0,s_ready), (5,p(-9,-119,4, 30,0,-32,0, 51,-55,-31,-32, -50,.96f,.85f)),
        (10,p(-18,-123,-3, 3,-19,-32,0, 49,-112,-27,-30, -70,.66f,.48f)),
        (15,p(-9,-123,1, -30,0,-32,0, 14,-148,-20,-30, -85,.55f,0)),
        (17,p(-12,-122,0, -30,0,-30,-7, -11,-147,21,-31, -95,.56f,-.16f)),
        (20,p(-15,-122,-1, -30,0,-12,-17, -43,-116,23,-31, -109,.66f,-.48f)),
        (24,p(-5,-120,-4, -30,0,21,-13, -48,-46,22,-28, -118,.88f,-.83f)),
        (30,s_ready.flip() with { Angle = -126 }));

    private static readonly Track s_startRun = new(
        (0,s_ready), (5,p(3,-114,16, 30,0,-32,0, 48,-53,-36,-37, -49)),
        (10,p(18,-119,26, 30,0,21,-45, 50,-51,-20,-27, -44)),
        (14,p(41,-117,29, 29,-9,70,-20, 49,-53,-31,-24, -46)), (16,s_stride.shift(55)));

    private static readonly Track s_strideTrack = new(
        (0,s_stride), (4,p(24,-121,30, 7,-52,33,0, 52,-54,-17,-23, -44)),
        (8,p(52,-109,27, 71,-40,33,0, 48,-55,-14,-33, -43)),
        (10,p(65,-113,31, 101,-17,40,-13, 48,-57,-28,-30, -49)), (12,s_stride.swapFeet().shift(82)));

    private static Track stopRun(bool leftLead)
    {
        Pose ByLead(Pose p) => leftLead ? p.swapFeet() : p;
        return new((0,ByLead(s_stride)), (4,ByLead(p(20,-113,16, 10,-28,33,0, 49,-55,-30,-28, -54))),
            (10,ByLead(p(39,-114,6, leftLead ? 16 : 78,0,33,0, 48,-56,-27,-32, -56))),
            (15,ByLead(p(43,-122,3, leftLead ? 16 : 78,0,leftLead ? 55 : 25,-13, 51,-57,-23,-34, -55))),
            (20,s_ready.shift(48)));
    }

    private static readonly Track s_slash = new(
        (0,s_ready), (5,p(-6,-119,-8, 30,0,-32,0, 40,-74,-25,-29, -31,.77f)),
        (8,p(0,-118,9, 30,0,-32,0, 66,-61,-31,-36, -14,.92f)),
        (11,p(8,-115,24, 30,0,-32,0, 86,-48,-33,-42, -3)),
        (14,p(13,-115,18, 30,0,-32,0, 70,-33,-41,-45, 9,.84f)), (17,s_left));

    private static readonly Track s_slashRecovery = new(
        (0,s_left), (4,p(9,-116,8, 30,0,-32,0, 48,-28,-41,-41, 17,.68f)),
        (11,p(4,-119,5, 30,0,-32,0, 49,-44,-31,-35, -25,.87f)), (20,s_ready));

    private static readonly Track s_reverse = new(
        (0,s_left), (2,p(10,-116,10, 30,0,-32,0, 52,-28,-43,-41, 15,.66f)),
        (6,p(6,-117,13, 30,0,-32,0, 75,-47,-35,-37, -8,.88f)),
        (10,p(-1,-118,2, 30,0,-32,0, 54,-66,-27,-35, -27,.77f)),
        (17,p(-3,-122,1, 30,0,-32,0, 42,-61,-22,-29, -59,.92f)), (24,s_ready));

    private static readonly Track s_rise = new(
        (0,s_left), (4,p(11,-114,9, 30,0,-32,0, 56,-22,-43,-39, 17,.70f)),
        (7,p(13,-115,15, 30,0,-32,0, 77,-34,-44,-33, -6,.91f)),
        (10,p(15,-121,11, 30,0,-32,0, 80,-78,-42,-36, -57)),
        (14,p(11,-125,6, 30,0,-32,0, 66,-111,-41,-39, -89)), (18,s_high));

    private static readonly Track s_highRecovery = new(
        (0,s_high), (5,p(7,-124,4, 30,0,-32,0, 58,-112,-38,-37, -97)),
        (13,p(3,-123,6, 30,0,-32,0, 59,-81,-29,-35, -66)), (23,s_ready));

    private static readonly Track s_down = new(
        (0,s_high), (5,p(4,-125,-3, 30,0,-32,0, 55,-117,-40,-42, -105)),
        (8,p(9,-122,13, 30,0,-32,0, 76,-106,-44,-42, -68)),
        (11,p(19,-114,29, 30,0,-32,0, 88,-69,-41,-46, -9)),
        (14,p(22,-106,31, 30,0,-32,0, 85,-41,-36,-50, 44)),
        (20,p(24,-103,27, 30,0,-32,0, 72,-33,-34,-48, 49,.96f)),
        (30,p(11,-113,15, 30,0,-32,0, 56,-48,-31,-42, 17,.88f)), (44,s_ready));
}
