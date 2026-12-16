extends RefCounted

const DIAMETER = 57.2
const SECOND_GRIP = 0.22 * DIAMETER
const FOOT_RADIUS = 0.11 * DIAMETER

func project(point: Vector3, recipe: Dictionary) -> Vector2:
    var yaw = deg_to_rad(float(recipe.yaw_degrees))
    var x = point.x * cos(yaw) - point.z * sin(yaw)
    return Vector2(-x if recipe.mirror_x else x, -point.y)

func direction(sample: Dictionary, first: String, second: String) -> Vector3:
    return (sample.points[second] - sample.points[first]).normalized()

func clampReach(point: Vector2, center: Vector2, reach: float) -> Vector2:
    return center + (point - center).limit_length(reach)

func solveElbow(shoulder: Vector2, hand: Vector2, source: Vector2, upper: float, lower: float) -> Vector2:
    # 在两段投影臂长允许的范围内，尽量贴近源动作的肘点。
    # 投影臂长可以因深度缩短，因此肘可连续穿过肩手连线。
    const REACH_TOLERANCE = 0.001
    var fromShoulder = clampReach(source, shoulder, upper)
    if fromShoulder.distance_to(hand) <= lower + REACH_TOLERANCE:
        return fromShoulder
    var fromHand = clampReach(source, hand, lower)
    if fromHand.distance_to(shoulder) <= upper + REACH_TOLERANCE:
        return fromHand

    # 两个单独的投影都越界时，最近点在两条可达边界的交点。
    var delta = hand - shoulder
    var distance = delta.length()
    var axis = delta / distance
    var along = (upper * upper - lower * lower + distance * distance) / (2 * distance)
    var height = sqrt(maxf(0, upper * upper - along * along))
    var normal = Vector2(-axis.y, axis.x)
    return shoulder + axis * along + normal * height * (1 if (source - shoulder).dot(normal) >= 0 else -1)

func sampleFrame(sample: Dictionary, first: Dictionary, recipe: Dictionary, twoHanded: bool) -> Dictionary:
    var scale = 64.0 / maxf(0.001, first.points.thigh_l.distance_to(first.points.shin_l))
    var hip = (sample.points.hips - first.points.hips) * scale
    var chestDirection = direction(sample, "hips", "neck")
    var chest = hip + chestDirection * 70
    var headDirection = direction(sample, "neck", "head")
    var shoulderAxis = direction(sample, "upper_arm_r", "upper_arm_l")
    var frame = {"head": project(chest + headDirection * 35, recipe), "neck": project(chest + headDirection * 12, recipe), "chest": project(chest, recipe), "spine": project(hip + direction(sample, "hips", "chest") * 38, recipe), "hip": project(hip, recipe)}
    var lengths = {}
    for side in ["l", "r"]:
        var shoulder = chest + shoulderAxis * (0.05 * DIAMETER) * (1 if side == "l" else -1)
        var upper = direction(sample, "upper_arm_" + side, "forearm_" + side) * 46
        var lower = direction(sample, "forearm_" + side, "hand_" + side) * 44
        frame["shoulder_" + side] = project(shoulder, recipe)
        frame["elbow_" + side] = project(shoulder + upper, recipe)
        frame["hand_" + side] = project(shoulder + upper + lower, recipe)
        lengths[side] = [maxf(0.01, project(upper, recipe).length()), maxf(0.01, project(lower, recipe).length())]
        var knee = hip + direction(sample, "thigh_" + side, "shin_" + side) * 64
        var ankle = knee + direction(sample, "shin_" + side, "foot_" + side) * 62
        var footDirection: Vector3 = sample.directions["toe_" + side]
        footDirection.y = 0
        if footDirection.length_squared() < 0.000001:
            footDirection = Vector3.FORWARD
        frame["knee_" + side] = project(knee, recipe)
        frame["ankle_" + side] = project(ankle, recipe)
        frame["heel_" + side] = project(ankle, recipe) + Vector2(0, 8.8 - FOOT_RADIUS)
        frame["toe_" + side] = frame["heel_" + side] + project(footDirection.normalized(), recipe) * (0.126 * DIAMETER)
    var axis = project(sample.directions.weapon_prop, recipe).normalized()
    if axis.length_squared() < 0.5:
        axis = Vector2.UP
    var grip: Vector2 = frame.hand_r
    if twoHanded:
        grip = (frame.hand_r + frame.hand_l - axis * SECOND_GRIP) * 0.5
        for iteration in 24:
            grip = clampReach(grip, frame.shoulder_r, lengths.r[0] + lengths.r[1] - 0.001)
            grip = clampReach(grip, frame.shoulder_l - axis * SECOND_GRIP, lengths.l[0] + lengths.l[1] - 0.001)
        frame.hand_r = grip
        frame.hand_l = grip + axis * SECOND_GRIP
        for side in ["l", "r"]:
            frame["elbow_" + side] = solveElbow(frame["shoulder_" + side], frame["hand_" + side], frame["elbow_" + side], lengths[side][0], lengths[side][1])
    var bottom = maxf(maxf(frame.heel_l.y, frame.toe_l.y), maxf(frame.heel_r.y, frame.toe_r.y)) + FOOT_RADIUS
    frame.grip = grip
    for key in frame.keys():
        frame[key] -= Vector2(0, bottom)
    for side in ["l", "r"]:
        frame["sole_" + side] = Vector2(frame["heel_" + side].x, maxf(frame["heel_" + side].y, frame["toe_" + side].y) + FOOT_RADIUS)
    frame.axis = axis
    for key in frame:
        var point: Vector2 = frame[key]
        assert(is_finite(point.x) and is_finite(point.y), "非有限坐标")
        frame[key] = [point.x, point.y]
    frame.support = {"left": absf(frame.sole_l[1]) < 0.01, "right": absf(frame.sole_r[1]) < 0.01}
    if recipe.get("record_floor_shift", false):
        frame.floor_shift = bottom
    assert(frame.support.left or frame.support.right, "没有接地支撑")
    # 正交投影只会缩短段长；双手 IK 保留投影后的臂长。
    for side in ["l", "r"]:
        for segment in [["shoulder_", "elbow_", 46.0], ["elbow_", "hand_", 44.0], ["knee_", "ankle_", 62.0]]:
            var a = frame[segment[0] + side]
            var b = frame[segment[1] + side]
            assert(Vector2(a[0], a[1]).distance_to(Vector2(b[0], b[1])) <= segment[2] + 0.05, "段长超限")
    return frame

func analyze(recipe: Dictionary, samples: Array) -> Dictionary:
    var hits = 0
    var spacing = 0.0
    for sample in samples:
        var relative: Vector3 = sample.points.hand_l - sample.points.weapon_prop
        var axis: Vector3 = sample.directions.weapon_prop
        var along = relative.dot(axis)
        var distance = sample.points.hand_l.distance_to(sample.points.hand_r)
        spacing += distance
        if (relative - axis * along).length() <= 0.28 and along >= -0.85 and along <= 0.95 and distance <= 0.95:
            hits += 1
    var ratio = float(hits) / samples.size()
    var hint = (str(recipe.weapon_fbx) + str(recipe.animation_fbx)).to_lower()
    var kind = "Greatsword" if "greatsword" in hint or ratio >= 0.6 else "OneHandSword"
    if "lightsaber" in hint or "saber" in hint:
        kind = "Lightsaber"
    if recipe.weapon_override != null:
        kind = str(recipe.weapon_override)
    assert(kind in ["Greatsword", "OneHandSword", "Lightsaber"], "不支持的武器类型")
    return {"kind": kind, "has_weapon_vfx": kind == "Lightsaber", "two_hand_ratio": ratio, "average_hand_spacing": spacing / samples.size(), "two_handed": ratio >= 0.6}
