extends Window

const FbxLoader = preload("res://scripts/fbx_loader.gd")

var m_picker: FileDialog
var m_world: Node3D
var m_camera: Camera3D
var m_viewport: SubViewport
var m_model: Node
var m_player: AnimationPlayer
var m_skeleton: Skeleton3D
var m_bones: ImmediateMesh
var m_boneDisplay: MeshInstance3D
var m_take: OptionButton
var m_timeline: HSlider
var m_play: Button
var m_showBones: CheckBox
var m_info: Label
var m_timeLabel: Label
var m_center := Vector3.ZERO
var m_pan := Vector3.ZERO
var m_size := 3.0
var m_zoom := 1.0
var m_yaw := 30.0
var m_pitch := 12.0
var m_time := 0.0
var m_duration := 0.0
var m_isPlaying := false

func _ready():
	title = "FBX 查看器"
	size = Vector2i(1040, 640)
	min_size = Vector2i(680, 440)
	transient = true
	exclusive = true
	close_requested.connect(hide)
	var layout = VBoxContainer.new()
	layout.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(layout)
	var toolbar = HBoxContainer.new()
	layout.add_child(toolbar)
	var open = Button.new()
	open.text = "打开 FBX…"
	open.pressed.connect(func(): m_picker.popup_centered_ratio(0.82))
	toolbar.add_child(open)
	m_take = OptionButton.new()
	m_take.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_take.fit_to_longest_item = false
	m_take.clip_text = true
	m_take.item_selected.connect(selectTake)
	toolbar.add_child(m_take)
	m_showBones = CheckBox.new()
	m_showBones.text = "骨架"
	m_showBones.toggled.connect(func(isChecked):
		m_boneDisplay.visible = isChecked
		drawBones()
	)
	toolbar.add_child(m_showBones)
	var reset = Button.new()
	reset.text = "重置视角"
	reset.pressed.connect(resetCamera)
	toolbar.add_child(reset)

	var container = SubViewportContainer.new()
	container.stretch = true
	container.size_flags_vertical = Control.SIZE_EXPAND_FILL
	container.gui_input.connect(onViewInput)
	layout.add_child(container)
	m_viewport = SubViewport.new()
	m_viewport.own_world_3d = true
	m_viewport.gui_disable_input = true
	m_viewport.render_target_update_mode = SubViewport.UPDATE_WHEN_VISIBLE
	container.add_child(m_viewport)
	m_world = Node3D.new()
	m_viewport.add_child(m_world)
	var environment = Environment.new()
	environment.background_mode = Environment.BG_COLOR
	environment.background_color = Color("#162739")
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color("#eff5ff")
	environment.ambient_light_energy = 0.75
	var worldEnvironment = WorldEnvironment.new()
	worldEnvironment.environment = environment
	m_world.add_child(worldEnvironment)
	var light = DirectionalLight3D.new()
	light.rotation_degrees = Vector3(-42, 28, 0)
	m_world.add_child(light)
	m_camera = Camera3D.new()
	m_camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	m_world.add_child(m_camera)
	m_camera.make_current()
	m_bones = ImmediateMesh.new()
	m_boneDisplay = MeshInstance3D.new()
	m_boneDisplay.mesh = m_bones
	var material = StandardMaterial3D.new()
	material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	material.albedo_color = Color("#92f0d2")
	material.no_depth_test = true
	m_boneDisplay.material_override = material
	m_world.add_child(m_boneDisplay)

	var timeline = HBoxContainer.new()
	layout.add_child(timeline)
	m_play = Button.new()
	m_play.text = "播放"
	m_play.pressed.connect(func(): setPlaying(not m_isPlaying))
	timeline.add_child(m_play)
	m_timeline = HSlider.new()
	m_timeline.step = 0.001
	m_timeline.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_timeline.value_changed.connect(func(value):
		setPlaying(false)
		seek(value)
	)
	timeline.add_child(m_timeline)
	m_timeLabel = Label.new()
	timeline.add_child(m_timeLabel)
	m_info = Label.new()
	m_info.text_overrun_behavior = TextServer.OVERRUN_TRIM_ELLIPSIS
	m_info.text = "选择 FBX 文件。左键旋转，右键平移，滚轮缩放。"
	layout.add_child(m_info)

	m_picker = FileDialog.new()
	m_picker.file_mode = FileDialog.FILE_MODE_OPEN_FILE
	m_picker.access = FileDialog.ACCESS_FILESYSTEM
	m_picker.filters = PackedStringArray(["*.fbx ; FBX 文件"])
	m_picker.file_selected.connect(openFile)
	add_child(m_picker)
	var library = ProjectSettings.globalize_path("res://../../reference/fbx-library").simplify_path()
	if DirAccess.dir_exists_absolute(library):
		m_picker.current_dir = library
	m_take.disabled = true
	m_play.disabled = true
	m_timeline.editable = false
	resetCamera()

func openFile(path: String) -> bool:
	var fileName = path.get_file()
	if path.get_extension().to_lower() != "fbx" or not FileAccess.file_exists(path):
		m_info.text = "找不到 FBX 文件：" + fileName
		return false
	var loader = FbxLoader.new()
	var nextModel = loader.tryLoadScene(path)
	if nextModel == null:
		m_info.text = "无法读取 FBX：" + fileName
		return false
	if m_model != null:
		m_model.free()
	m_model = nextModel
	m_world.add_child(m_model)
	m_player = loader.findType(m_model, "AnimationPlayer")
	m_skeleton = loader.findType(m_model, "Skeleton3D")
	m_take.clear()
	if m_player != null:
		for take in m_player.get_animation_list():
			if take != "RESET":
				m_take.add_item(take)
	m_take.disabled = m_take.item_count == 0
	fitModel()
	m_showBones.set_pressed_no_signal(m_skeleton != null and loader.findType(m_model, "MeshInstance3D") == null)
	m_boneDisplay.visible = m_showBones.button_pressed
	m_showBones.disabled = m_skeleton == null
	m_info.text = "%s · %d 个动画 · 左键旋转，右键平移，滚轮缩放" % [fileName, m_take.item_count]
	m_info.tooltip_text = path
	if m_take.item_count > 0:
		m_take.select(0)
		selectTake(0)
	else:
		m_duration = 0.0
		m_timeline.max_value = 0.0
		m_timeline.editable = false
		m_play.disabled = true
		setPlaying(false)
		seek(0.0)
	return true

func selectTake(index: int):
	var take = m_take.get_item_text(index)
	m_player.play(take)
	m_player.pause()
	m_duration = m_player.get_animation(take).length
	m_timeline.max_value = m_duration
	m_timeline.editable = m_duration > 0
	m_play.disabled = m_duration <= 0
	seek(0.0)
	setPlaying(m_duration > 0)

func setPlaying(isPlaying: bool):
	m_isPlaying = isPlaying
	m_play.text = "暂停" if isPlaying else "播放"

func seek(time: float):
	m_time = clampf(time, 0.0, m_duration)
	if m_player != null and m_duration > 0.0:
		m_player.seek(m_time, true)
	m_timeline.set_value_no_signal(m_time)
	m_timeLabel.text = "%.2f / %.2f 秒" % [m_time, m_duration]
	drawBones()

func _process(delta: float):
	if visible and m_isPlaying and m_duration > 0.0:
		seek(fposmod(m_time + delta, m_duration))

func drawBones():
	m_bones.clear_surfaces()
	if m_skeleton == null or not m_boneDisplay.visible:
		return
	m_skeleton.force_update_all_bone_transforms()
	m_bones.surface_begin(Mesh.PRIMITIVE_LINES)
	for index in m_skeleton.get_bone_count():
		var parent = m_skeleton.get_bone_parent(index)
		if parent >= 0:
			m_bones.surface_add_vertex(m_skeleton.to_global(m_skeleton.get_bone_global_pose(parent).origin))
			m_bones.surface_add_vertex(m_skeleton.to_global(m_skeleton.get_bone_global_pose(index).origin))
	m_bones.surface_end()

func fitModel():
	var bounds := AABB()
	var hasBounds := false
	for child in m_model.find_children("*", "MeshInstance3D", true, false):
		if child.mesh != null:
			var box: AABB = child.global_transform * child.get_aabb()
			bounds = bounds.merge(box) if hasBounds else box
			hasBounds = true
	if not hasBounds and m_skeleton != null and m_skeleton.get_bone_count() > 0:
		m_skeleton.force_update_all_bone_transforms()
		bounds.position = m_skeleton.to_global(m_skeleton.get_bone_global_pose(0).origin)
		for index in m_skeleton.get_bone_count():
			bounds = bounds.expand(m_skeleton.to_global(m_skeleton.get_bone_global_pose(index).origin))
	m_center = bounds.get_center()
	m_size = maxf(bounds.size.length() * 1.35, 0.3)
	resetCamera()

func resetCamera():
	m_pan = Vector3.ZERO
	m_zoom = 1.0
	m_yaw = 30.0
	m_pitch = 12.0
	updateCamera()

func updateCamera():
	var rotation = Basis.from_euler(Vector3(deg_to_rad(-m_pitch), deg_to_rad(m_yaw), 0))
	var distance = maxf(m_size * 2.0, 1.0)
	m_camera.far = distance + m_size * 4.0
	m_camera.size = m_size * m_zoom
	var target = m_center + m_pan
	m_camera.look_at_from_position(target + rotation * Vector3(0, 0, distance), target)

func onViewInput(event: InputEvent):
	if event is InputEventMouseMotion and event.button_mask & MOUSE_BUTTON_MASK_LEFT:
		m_yaw -= event.relative.x * 0.4
		m_pitch = clampf(m_pitch + event.relative.y * 0.4, -85.0, 85.0)
	elif event is InputEventMouseMotion and event.button_mask & MOUSE_BUTTON_MASK_RIGHT:
		var scale = m_camera.size / maxf(1.0, m_viewport.size.y)
		var basis = m_camera.global_transform.basis
		m_pan += (-basis.x * event.relative.x + basis.y * event.relative.y) * scale
	elif event is InputEventMouseButton and event.pressed and event.button_index in [MOUSE_BUTTON_WHEEL_UP, MOUSE_BUTTON_WHEEL_DOWN]:
		m_zoom = clampf(m_zoom * (0.88 if event.button_index == MOUSE_BUTTON_WHEEL_UP else 1.14), 0.15, 8.0)
	else:
		return
	updateCamera()
