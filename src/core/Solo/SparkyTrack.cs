using System.Numerics;

namespace FlashManFight.Core.Solo;

// 以 F1236 为零点，原图裁框 (338, 146, 768, 432)。下列像素标注按原画面 Y 向下。
// 两臂和两腿按起始画面左、右分别跟踪，重叠时根据前后轮廓估计。
internal static class SparkyTrack
{
    internal readonly record struct Mark(int F, float Pan, Vector2 Head, Vector2 Chest, Vector2 Hip,
        Vector2 ElbowA, Vector2 WristA, Vector2 ElbowB, Vector2 WristB,
        Vector2 KneeA, Vector2 KneeB, Vector2 FootA, Vector2 FootB);

    // Pan 由画面底部白色轮廓估算。脚底为目标接地点，含对原画中拖步的修正。
    private static readonly Mark[] s_keys =
    [
        new(0, 0, new(327, 231), new(315, 247), new(286, 291), new(259, 272), new(261, 254), new(378, 244), new(359, 225), new(205, 321), new(330, 326), new(135, 377), new(317, 377)),
        new(3, 12, new(336, 238), new(324, 253), new(285, 298), new(285, 273), new(297, 256), new(372, 271), new(356, 248), new(205, 325), new(336, 327), new(147, 377), new(329, 377)),
        new(6, 35, new(330, 249), new(311, 273), new(287, 305), new(296, 282), new(303, 273), new(334, 279), new(319, 292), new(204, 326), new(343, 329), new(170, 377), new(352, 377)),
        new(8, 59, new(303, 258), new(296, 282), new(290, 308), new(279, 291), new(268, 280), new(318, 287), new(337, 290), new(213, 328), new(355, 333), new(194, 377), new(376, 377)),
        new(10, 90, new(293, 252), new(300, 271), new(304, 293), new(273, 283), new(256, 270), new(345, 282), new(361, 270), new(242, 323), new(365, 330), new(225, 377), new(394, 372)),
        new(12, 128, new(305, 230), new(316, 246), new(326, 287), new(272, 273), new(274, 251), new(354, 266), new(352, 251), new(264, 322), new(385, 330), new(263, 377), new(413, 367)),
        new(14, 167, new(341, 221), new(346, 244), new(359, 281), new(301, 264), new(307, 240), new(384, 257), new(378, 241), new(302, 320), new(416, 316), new(302, 377), new(430, 377)),
        new(18, 236, new(407, 216), new(410, 235), new(425, 281), new(366, 258), new(370, 240), new(447, 250), new(443, 232), new(371, 318), new(483, 316), new(371, 377), new(499, 377)),
        new(20, 260, new(431, 262), new(446, 265), new(454, 302), new(383, 285), new(394, 266), new(478, 267), new(463, 253), new(384, 330), new(521, 330), new(395, 377), new(523, 377)),
        new(21, 269, new(444, 224), new(461, 249), new(471, 286), new(406, 252), new(398, 275), new(486, 251), new(497, 267), new(404, 329), new(521, 332), new(404, 377), new(532, 377)),
        new(22, 277, new(456, 197), new(472, 228), new(487, 272), new(425, 220), new(421, 239), new(513, 244), new(509, 266), new(429, 332), new(516, 322), new(420, 364), new(540, 377)),
        new(23, 283, new(477, 185), new(493, 211), new(505, 256), new(465, 171), new(447, 190), new(526, 232), new(521, 255), new(475, 286), new(513, 321), new(454, 315), new(546, 377)),
        new(24, 288, new(504, 173), new(514, 193), new(520, 251), new(484, 159), new(453, 171), new(541, 228), new(510, 239), new(459, 258), new(521, 315), new(470, 294), new(551, 377)),
        new(25, 292, new(522, 171), new(528, 194), new(530, 239), new(505, 185), new(514, 175), new(541, 212), new(534, 231), new(475, 259), new(526, 270), new(488, 294), new(533, 325)),
        new(26, 295, new(534, 170), new(537, 196), new(539, 238), new(512, 204), new(528, 201), new(553, 195), new(515, 206), new(498, 254), new(507, 279), new(533, 292), new(480, 325)),
        new(28, 296, new(536, 169), new(539, 197), new(540, 238), new(514, 205), new(531, 202), new(555, 195), new(516, 206), new(501, 254), new(510, 280), new(534, 292), new(481, 325)),
        new(30, 296, new(548, 167), new(549, 190), new(549, 239), new(494, 194), new(489, 216), new(582, 187), new(555, 202), new(491, 239), new(520, 296), new(516, 270), new(502, 358)),
        new(32, 293, new(546, 167), new(547, 190), new(546, 239), new(491, 194), new(487, 216), new(579, 187), new(552, 202), new(489, 239), new(517, 296), new(514, 270), new(499, 358)),
        new(33, 291, new(548, 167), new(549, 189), new(548, 240), new(500, 182), new(478, 197), new(591, 178), new(608, 186), new(520, 249), new(542, 276), new(500, 299), new(532, 321)),
        new(34, 288, new(550, 175), new(552, 196), new(550, 249), new(514, 178), new(468, 190), new(594, 173), new(625, 183), new(493, 285), new(534, 298), new(447, 318), new(552, 302)),
        new(36, 282, new(558, 185), new(559, 206), new(553, 267), new(527, 185), new(529, 209), new(622, 220), new(640, 242), new(489, 266), new(553, 309), new(479, 313), new(593, 377)),
        new(38, 273, new(581, 218), new(572, 238), new(560, 282), new(547, 217), new(534, 240), new(601, 252), new(632, 279), new(492, 288), new(596, 327), new(476, 326), new(584, 377)),
        new(39, 268, new(581, 251), new(568, 264), new(560, 299), new(544, 248), new(532, 268), new(610, 268), new(637, 283), new(501, 307), new(605, 343), new(464, 344), new(579, 377)),
        new(40, 264, new(582, 286), new(567, 282), new(556, 317), new(544, 283), new(520, 295), new(615, 282), new(643, 285), new(502, 324), new(610, 346), new(455, 363), new(575, 377)),
        new(42, 258, new(566, 296), new(548, 293), new(533, 322), new(519, 288), new(490, 285), new(608, 284), new(639, 278), new(482, 321), new(601, 343), new(440, 371), new(569, 377)),
        new(44, 254, new(554, 310), new(538, 303), new(523, 334), new(505, 298), new(481, 296), new(604, 297), new(637, 292), new(472, 331), new(594, 352), new(416, 375), new(565, 377)),
        new(46, 250, new(537, 304), new(530, 298), new(521, 330), new(499, 300), new(461, 304), new(591, 296), new(626, 300), new(463, 328), new(578, 342), new(403, 377), new(561, 377)),
        new(47, 250, new(502, 294), new(514, 303), new(512, 331), new(457, 302), new(448, 321), new(550, 301), new(612, 309), new(468, 330), new(567, 343), new(387, 371), new(561, 377)),
        new(48, 250, new(482, 287), new(494, 297), new(501, 329), new(448, 296), new(445, 322), new(536, 318), new(586, 327), new(442, 352), new(557, 346), new(375, 377), new(561, 377)),
        new(49, 251, new(471, 260), new(480, 276), new(492, 318), new(447, 275), new(427, 305), new(516, 296), new(521, 325), new(436, 338), new(539, 342), new(376, 377), new(562, 377))
    ];

    internal static Mark sample(float frame) => sample(frame, s_keys);

    internal static Mark sample(float frame, Mark[] keys)
    {
        var i = Array.FindIndex(keys, 1, k => k.F >= frame);
        var a = keys[Math.Max(0, i - 2)];
        var b = keys[i - 1];
        var c = keys[i];
        var d = keys[Math.Min(i + 1, keys.Length - 1)];
        var t = (frame - b.F) / (c.F - b.F);
        // 插值前扣除摄影机位移，让踩实的脚在世界空间保持静止。
        Vector2 At(Func<Mark, Vector2> get)
        {
            Vector2 World(Mark k) => get(k) - new Vector2(k.Pan, 0);
            var u = World(a);
            var v = World(b);
            var w = World(c);
            var x = World(d);
            return new(Curve(u.X, v.X, w.X, x.X), Curve(u.Y, v.Y, w.Y, x.Y));
        }

        float Curve(float u, float v, float w, float x)
        {
            var h = c.F - b.F;
            var s = (w - v) / h;
            float Slope(float q) => s * q <= 0 ? 0 : 2 * q * s / (q + s);
            var left = Slope((v - u) / Math.Max(1, b.F - a.F));
            var right = Slope((x - w) / Math.Max(1, d.F - c.F));
            return v + (w - v) * t * t * (3 - 2 * t) + h * t * (1 - t) * ((1 - t) * left - t * right);
        }

        return new((int)frame, Curve(a.Pan, b.Pan, c.Pan, d.Pan), At(k => k.Head), At(k => k.Chest), At(k => k.Hip),
            At(k => k.ElbowA), At(k => k.WristA), At(k => k.ElbowB), At(k => k.WristB),
            At(k => k.KneeA), At(k => k.KneeB), At(k => k.FootA), At(k => k.FootB));
    }
}
