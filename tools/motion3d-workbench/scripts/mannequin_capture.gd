extends SceneTree

func _initialize():
    call_deferred("run")

func run():
    var args = OS.get_cmdline_user_args()
    var loader = load("res://scripts/fbx_loader.gd").new()
    var source = loader.loadScene(args[0])
    root.add_child(source)
    var source_skeleton = loader.findType(source, "Skeleton3D")
    var player = loader.findType(source, "AnimationPlayer")
    var viewport = SubViewport.new()
    viewport.size = Vector2i(260, 400)
    viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    viewport.own_world_3d = true
    root.add_child(viewport)
    var model = loader.loadScene(args[1])
    viewport.add_child(model)
    var target = loader.findType(model, "Skeleton3D")
    var binding = []
    for index in target.get_bone_count():
        var src_index = source_skeleton.find_bone(target.get_bone_name(index))
        if src_index >= 0:
            binding.append([index, src_index])
    assert(binding.size() >= 20, "白模骨骼映射不完整")
    var meshes = model.find_children("*", "MeshInstance3D", true, false)
    assert(not meshes.is_empty(), "白模 FBX 缺少网格")
    var material = StandardMaterial3D.new()
    material.albedo_color = Color("#e8edf1")
    material.roughness = 0.86
    for mesh in meshes:
        mesh.material_override = material

    var environment = WorldEnvironment.new()
    environment.environment = Environment.new()
    environment.environment.background_mode = Environment.BG_COLOR
    environment.environment.background_color = Color("#263740")
    environment.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.environment.ambient_light_color = Color("#d9e5f2")
    environment.environment.ambient_light_energy = 0.44
    viewport.add_child(environment)
    var light = DirectionalLight3D.new()
    light.rotation_degrees = Vector3(-36, 65, 0)
    light.light_energy = 1.0
    viewport.add_child(light)
    var head_idx = target.find_bone("head")
    var toe_idx = target.find_bone("toes.l")
    var head = target.global_transform * target.get_bone_global_pose(head_idx).origin
    var toes = target.global_transform * target.get_bone_global_pose(toe_idx).origin
    var h = maxf(absf(head.y - toes.y), 0.1)
    var center = Vector3(head.x, toes.y + h * 0.86, head.z)
    var camera = Camera3D.new()
    camera.projection = Camera3D.PROJECTION_ORTHOGONAL
    camera.size = h * 2.4
    viewport.add_child(camera)
    camera.position = center + Vector3(h * 4, 0, 0)
    camera.look_at(center, Vector3.UP)
    camera.current = true
    for take in ["Running_A", "Walking_A"]:
        player.play(take)
        var count = int(floor(player.get_animation(take).length * 60.0))
        for frame in range(count + 1):
            player.seek(frame / 60.0, true)
            source_skeleton.force_update_all_bone_transforms()
            for pair in binding:
                target.set_bone_pose_position(pair[0], source_skeleton.get_bone_pose_position(pair[1]))
                target.set_bone_pose_rotation(pair[0], source_skeleton.get_bone_pose_rotation(pair[1]))
                target.set_bone_pose_scale(pair[0], source_skeleton.get_bone_pose_scale(pair[1]))
            target.force_update_all_bone_transforms()
            await RenderingServer.frame_post_draw
            var image = viewport.get_texture().get_image()
            var output = args[2].path_join("%s-%03d.png" % [take, frame])
            if image.save_png(output) != OK:
                push_error("白模截图写入失败 " + output)
                quit(1)
                return
        print("MANNEQUIN_CAPTURE_OK ", take, " ", count + 1, " bones=", binding.size())
    quit()
