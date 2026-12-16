extends SceneTree

func _initialize():
    call_deferred("run")

func run():
    var loader = load("res://scripts/fbx_loader.gd").new()
    var retarget = load("res://scripts/retarget.gd").new()
    var args = OS.get_cmdline_user_args()
    var target = args[0] if not args.is_empty() else "res://recipes"
    var files = []
    if DirAccess.dir_exists_absolute(target):
        for name in DirAccess.get_files_at(target):
            if name.ends_with(".recipe.json"):
                files.append(target.path_join(name))
    else:
        files.append(target)
    assert(not files.is_empty(), "找不到配方")
    for path in files:
        var recipe = JSON.parse_string(FileAccess.get_file_as_string(path))
        assert(recipe is Dictionary and recipe.recipe_version == 1 and recipe.fps == 60, "配方版本或 FPS 无效")
        assert(str(recipe.id).is_valid_filename(), "无效动作 ID")
        var rig = loader.loadRig(recipe, root)
        var duration: float = rig.animation.length
        var start = int(recipe.trim_start_frame)
        var end = int(recipe.trim_end_frame)
        if end < 0:
            end = int(floor(duration * recipe.fps))
        assert(start >= 0 and end >= start and end <= int(floor(duration * recipe.fps)), "裁剪超出范围")
        var samples = []
        for index in range(start, end + 1):
            samples.append(loader.sample(rig, float(index) / recipe.fps))
        var analysis = retarget.analyze(recipe, samples)
        var frames = []
        var first = loader.sample(rig, 0.0)
        for index in samples.size():
            var frame = retarget.sampleFrame(samples[index], first, recipe, analysis.two_handed)
            frame.time = float(index) / recipe.fps
            frames.append(frame)
        var asset = {"motion_version": 1, "id": recipe.id, "fps": recipe.fps, "frame_count": frames.size(), "source": recipe, "coordinate_system": "2D x-right y-down; floor=0", "source_up": rig.source_up, "diameter": retarget.DIAMETER, "weapon_analysis": analysis, "phases": recipe.phases, "contact_frame": recipe.contact_frame, "frames": frames}
        var out = "res://exports/" + recipe.id + ".motion.json"
        var output = FileAccess.open(out, FileAccess.WRITE)
        assert(output != null, "无法写入导出")
        output.store_string(JSON.stringify(asset))
        output.close()
        assert(JSON.parse_string(FileAccess.get_file_as_string(out)) is Dictionary)
        print("WORKBENCH_CONVERT_OK %s frames=%d path=%s" % [recipe.id, frames.size(), ProjectSettings.globalize_path(out)])
        rig.model.free()
        rig.source.free()
        rig.weapon.free()
    quit(0)
