extends RefCounted

# FBXDocument 已将 FBX 的坐标轴和单位归一为 Godot Y-up。
func tryLoadScene(path: String):
    var document = FBXDocument.new()
    var state = FBXState.new()
    var error = document.append_from_file(path, state, 8)
    if error != OK:
        return null
    return document.generate_scene(state)

func loadScene(path: String):
    var scene = tryLoadScene(path)
    assert(scene != null, "无法加载 FBX: " + path)
    return scene

func findType(node: Node, typeName: String):
    if node.is_class(typeName):
        return node
    for child in node.get_children():
        var result = findType(child, typeName)
        if result != null:
            return result
    return null

func loadRig(recipe: Dictionary, parent: Node):
    var fbxRoot: String = recipe.fbx_root
    if fbxRoot.begins_with("res://"):
        fbxRoot = OS.get_environment("FIGHT_HUMAN_MELEE_FBX_ROOT")
        if fbxRoot.is_empty():
            fbxRoot = ProjectSettings.globalize_path(recipe.fbx_root).simplify_path()
        if not DirAccess.dir_exists_absolute(fbxRoot):
            fbxRoot = ProjectSettings.globalize_path("res://../../../flashMan/docs/plans/2026-11-28-basic-actions/materials/human-melee-free/extracted").simplify_path()
    var model = loadScene(fbxRoot.path_join(recipe.model_fbx))
    var source = loadScene(fbxRoot.path_join(recipe.animation_fbx))
    var weapon = null
    if str(recipe.get("weapon_fbx", "")) != "":
        weapon = loadScene(fbxRoot.path_join(recipe.weapon_fbx))
    parent.add_child(model)
    parent.add_child(source)
    if weapon != null:
        parent.add_child(weapon)
    var skeleton = findType(model, "Skeleton3D")
    var sourceSkeleton = findType(source, "Skeleton3D")
    var player = findType(source, "AnimationPlayer")
    assert(skeleton != null and sourceSkeleton != null and player != null, "缺少骨架或动画")
    var animation: Animation
    for name in player.get_animation_list():
        if name != "RESET":
            animation = player.get_animation(name).duplicate()
            break
    assert(animation != null, "FBX 中没有动作")
    var profile = JSON.parse_string(FileAccess.get_file_as_string("res://" + recipe.profile))
    var indices = {}
    for logical in profile.bones:
        var boneName = profile.bones[logical]
        var index = skeleton.find_bone(boneName) if boneName != "" else -1
        assert(index >= 0 or logical == "weapon_prop", "缺少骨骼: " + boneName)
        indices[logical] = index
    # 按骨名重新定位模型骨架；其余节点/曲线不参与姿态采样。
    var tracks = []
    for track in animation.get_track_count():
        var path = animation.track_get_path(track)
        if path.get_subname_count() == 0:
            continue
        var index = skeleton.find_bone(path.get_subname(0))
        if index >= 0:
            tracks.append([track, index, animation.track_get_type(track)])
    assert(not tracks.is_empty(), "没有可重绑的动画轨道")
    return {"model": model, "source": source, "weapon": weapon, "skeleton": skeleton, "animation": animation, "tracks": tracks, "indices": indices, "source_up": "Godot Y-up (FBXDocument normalized)"}

func sample(rig: Dictionary, time: float):
    var skeleton: Skeleton3D = rig.skeleton
    var animation: Animation = rig.animation
    for track in rig.tracks:
        match track[2]:
            Animation.TYPE_POSITION_3D:
                skeleton.set_bone_pose_position(track[1], animation.position_track_interpolate(track[0], time))
            Animation.TYPE_ROTATION_3D:
                skeleton.set_bone_pose_rotation(track[1], animation.rotation_track_interpolate(track[0], time))
            Animation.TYPE_SCALE_3D:
                skeleton.set_bone_pose_scale(track[1], animation.scale_track_interpolate(track[0], time))
    skeleton.force_update_all_bone_transforms()
    var points = {}
    var directions = {}
    for logical in rig.indices:
        var index: int = rig.indices[logical]
        if index < 0:
            continue
        var transform = skeleton.global_transform * skeleton.get_bone_global_pose(index)
        points[logical] = transform.origin
        directions[logical] = transform.basis.y.normalized()
    if not points.has("weapon_prop"):
        points.weapon_prop = points.hand_r
        directions.weapon_prop = (points.hand_r - points.forearm_r).normalized()
    return {"points": points, "directions": directions}
