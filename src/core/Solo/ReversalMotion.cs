using System.Numerics;

namespace FlashManFight.Core.Solo;

// 《武器大师》原版 F530～543，裁框 (320, 20, 960, 540) 缩至 800×450 后的坐标。
public static class ReversalMotion
{
    public const int FIRST_SOURCE_FRAME = 530;
    public const int LAST_SOURCE_FRAME = 543;
    public const int LAST_FRAME = 33;
    public const float HEAD_RADIUS = 21f;
    private static readonly StudySize s_size = new(HEAD_RADIUS * 2, 55, 52, 73, 76);

    // 画面底部遮挡脚尖，选择同一背景标记下的固定支撑点。
    // B 脚到 F542 保持支撑，A 脚经过收步后在向左的第一步重新落地。
    private static readonly SparkyTrack.Mark[] s_keys =
    [
        new(0, 0, new(638, 221), new(599, 232), new(573, 284), new(621, 272), new(583, 266), new(566, 212), new(553, 250), new(628, 338), new(600, 338), new(607, 395), new(554, 403)),
        new(1, 0, new(635, 197), new(597, 217), new(574, 275), new(602, 248), new(562, 263), new(574, 213), new(562, 261), new(623, 333), new(594, 326), new(630, 397), new(554, 403)),
        new(3, 0, new(609, 176), new(581, 204), new(568, 272), new(594, 230), new(579, 275), new(559, 229), new(546, 270), new(613, 320), new(584, 316), new(631, 398), new(554, 403)),
        new(5, 0, new(567, 166), new(569, 204), new(575, 268), new(569, 248), new(551, 290), new(582, 230), new(577, 264), new(606, 319), new(572, 316), new(630, 403), new(554, 403)),
        new(6, 0, new(567, 166), new(569, 204), new(575, 268), new(569, 248), new(551, 290), new(582, 230), new(577, 264), new(606, 319), new(572, 316), new(630, 403), new(554, 403)),
        new(7, 0, new(523, 160), new(538, 197), new(551, 258), new(546, 242), new(540, 287), new(568, 218), new(582, 265), new(591, 321), new(551, 311), new(625, 398), new(554, 403)),
        new(9, 0, new(492, 162), new(512, 194), new(541, 255), new(518, 235), new(505, 274), new(554, 210), new(584, 248), new(558, 314), new(532, 316), new(612, 380), new(554, 403)),
        new(10, 0, new(451, 171), new(477, 199), new(513, 270), new(471, 248), new(433, 262), new(514, 199), new(553, 231), new(490, 325), new(515, 321), new(551, 351), new(554, 403)),
        new(11, 0, new(398, 180), new(424, 211), new(482, 270), new(400, 258), new(380, 218), new(462, 186), new(516, 197), new(422, 317), new(487, 317), new(463, 351), new(554, 403)),
        new(12, 0, new(363, 190), new(393, 220), new(455, 280), new(395, 271), new(349, 242), new(430, 186), new(478, 216), new(399, 326), new(476, 329), new(405, 372), new(554, 403)),
        new(13, 0, new(323, 198), new(356, 225), new(427, 282), new(375, 265), new(333, 282), new(395, 197), new(433, 232), new(386, 326), new(465, 331), new(383, 403), new(535, 394))
    ];

    public static SoloPose sample(float frame)
    {
        if (!float.IsFinite(frame) || frame < 0 || frame > LAST_FRAME)
        {
            throw new ArgumentOutOfRangeException(nameof(frame));
        }
        var sourceFrame = MathF.Min(LAST_SOURCE_FRAME - FIRST_SOURCE_FRAME, frame * (24f / 60));
        var key = SparkyTrack.sample(sourceFrame, s_keys);
        var u = Math.Clamp((sourceFrame - 7) / 3, 0, 1);
        var toeA = 6 - 12 * u * u * (3 - 2 * u);
        return SparkyStudy.solve(key, s_size, new Vector2(400, 403), .85f, new(toeA, -4)).Pose;
    }
}
