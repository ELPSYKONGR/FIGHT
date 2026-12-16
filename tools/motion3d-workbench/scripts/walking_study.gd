extends SceneTree

func _initialize():
    call_deferred("run")

func run():
    var args = OS.get_cmdline_user_args()
    var loader = load("res://scripts/fbx_loader.gd").new()
    var retarget = load("res://scripts/retarget.gd").new()
    var model = loader.loadScene(args[0])
    root.add_child(model)
    var player = loader.findType(model, "AnimationPlayer")
    var skeleton = loader.findType(model, "Skeleton3D")
    var name = args[2] if args.size() > 2 else "Walking_A"
    if not player.has_animation(name):
        push_error("找不到动作 " + name)
        model.free()
        quit(1)
        return
    var bones = {"hips":"hips", "spine":"spine", "chest":"chest", "head":"head", "upper_arm_r":"upperarm.r",
        "upper_arm_l":"upperarm.l", "forearm_r":"lowerarm.r", "forearm_l":"lowerarm.l",
        "hand_l":"hand.l", "hand_r":"hand.r", "thigh_l":"upperleg.l", "thigh_r":"upperleg.r",
        "shin_l":"lowerleg.l", "shin_r":"lowerleg.r", "foot_l":"foot.l", "foot_r":"foot.r",
        "toe_l":"toes.l", "toe_r":"toes.r"}
    var indices = {}
    for key in bones:
        var idx = skeleton.find_bone(bones[key])
        assert(idx >= 0, "缺少骨骼 " + bones[key])
        indices[key] = idx
    player.play(name)
    var count = int(floor(player.get_animation(name).length * 60.0))
    var first = snapshot(player, skeleton, indices, 0.0)
    var frames = []
    var source = []
    var native_views = []
    var scale = 64.0 / maxf(0.001, first.points.thigh_l.distance_to(first.points.shin_l))
    for i in range(count + 1):
        var raw = snapshot(player, skeleton, indices, i / 60.0)
        var views = []
        for yaw in [90, 55]:
            views.append(retarget.sampleFrame(raw, first, {"yaw_degrees":yaw, "mirror_x":false, "record_floor_shift":true}, false))
        frames.append(views)
        var p = raw.points.hips - first.points.hips
        var foot = raw.points.foot_l
        var other = raw.points.foot_r
        source.append({"hip":[p.x,p.y,p.z], "foot_l":[foot.x,foot.y,foot.z], "foot_r":[other.x,other.y,other.z],
            "toe_l_y":raw.points.toe_l.y, "toe_r_y":raw.points.toe_r.y})
        var view = {}
        var aliases = {"hip":"hips", "spine":"spine", "chest":"chest", "neck":"neck", "head":"head"}
        for side in ["l", "r"]:
            for pair in [["shoulder_", "upper_arm_"], ["elbow_", "forearm_"], ["hand_", "hand_"],
                    ["knee_", "shin_"], ["ankle_", "foot_"], ["toe_", "toe_"], ["sole_", "toe_"]]:
                aliases[pair[0] + side] = pair[1] + side
        for key in aliases:
            var point = (raw.points[aliases[key]] - first.points.hips) * scale
            view[key] = [-point.z, -point.y]
        native_views.append(view)
    var output = FileAccess.open(args[1], FileAccess.WRITE)
    assert(output != null, "无法写入转换结果")
    output.store_string(JSON.stringify({"clip":name,"fps":60,"yaw":[90,55],"frames":frames,"source":source,
        "source_scale":scale,"native_views":native_views}))
    output.close()
    print("GAIT_2D_OK clip=", name, " frames=", frames.size())
    model.free()
    quit()

func snapshot(player, skeleton, indices, time):
    player.seek(time, true)
    skeleton.force_update_all_bone_transforms()
    var points = {}
    var directions = {}
    for key in indices:
        var pose = skeleton.global_transform * skeleton.get_bone_global_pose(indices[key])
        points[key] = pose.origin
        directions[key] = pose.basis.y.normalized()
    points.neck = points.chest.lerp(points.head, 0.55)
    directions.weapon_prop = (points.hand_r - points.forearm_r).normalized()
    return {"points":points,"directions":directions}
