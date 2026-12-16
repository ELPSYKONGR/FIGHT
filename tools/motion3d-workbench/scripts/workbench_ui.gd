extends Control

const FbxLoader = preload("res://scripts/fbx_loader.gd")
const Retarget = preload("res://scripts/retarget.gd")
const StickPanel = preload("res://scripts/stick_panel.gd")

var m_loader
var m_retarget
var m_recipePaths: Array[String] = []
var m_profilePaths: Array[String] = []
var m_currentRecipePath: String = ""
var m_recipe: Dictionary = {}
var m_rig: Dictionary = {}
var m_samples: Array = []
var m_firstSample: Dictionary = {}
var m_frames: Array = []
var m_analysis: Dictionary = {}
var m_frameIndex: int = 0
var m_isPlaying: bool = true
var m_speed: float = 1.0
var m_accum: float = 0.0
var m_isUpdatingUI: bool = false

# UI 引用
var m_viewport3D: SubViewport
var m_world3D: Node3D
var m_cameraPivot: Node3D
var m_stickPanel: Control
var m_hudLabel: Label
var m_statusLabel: Label
var m_recipeOption: OptionButton
var m_profileOption: OptionButton
var m_yawSlider: HSlider
var m_yawSpin: SpinBox
var m_mirrorCheck: CheckBox
var m_weaponOption: OptionButton
var m_trimStartSpin: SpinBox
var m_trimEndSpin: SpinBox
var m_phaseInfoLabel: Label
var m_frameSlider: HSlider
var m_frameLabel: Label
var m_playButton: Button
var m_speedOption: OptionButton
var m_fileDialog: FileDialog

var m_uiCheckOut: String = ""
var m_uiCheckFramesLeft: int = -1

func _ready():
	m_loader = FbxLoader.new()
	m_retarget = Retarget.new()
	buildUI()
	scanProfiles()
	scanRecipes()

	var args = OS.get_cmdline_user_args()
	for i in range(args.size()):
		if args[i] == "--ui-check":
			m_uiCheckOut = args[i + 1] if i + 1 < args.size() else ProjectSettings.globalize_path("res://exports/workbench_preview.png")
			m_isPlaying = false

	if not m_recipePaths.is_empty():
		var startIndex = 0
		for i in range(m_recipePaths.size()):
			if m_recipePaths[i].get_file() == "attack2h01.recipe.json":
				startIndex = i
				break
		m_recipeOption.select(startIndex)
		loadRecipeFromPath(m_recipePaths[startIndex])

	if m_uiCheckOut != "":
		var targetFrame = mini(24, maxi(0, m_frames.size() - 1))
		setFrameIndex(targetFrame)
		m_uiCheckFramesLeft = 4

func buildUI():
	set_anchors_preset(Control.PRESET_FULL_RECT)

	var bg = ColorRect.new()
	bg.color = Color("#0b131d")
	bg.set_anchors_preset(Control.PRESET_FULL_RECT)
	add_child(bg)

	var rootVBox = VBoxContainer.new()
	rootVBox.set_anchors_preset(Control.PRESET_FULL_RECT)
	rootVBox.add_theme_constant_override("separation", 6)
	add_child(rootVBox)

	# 顶部信息栏
	var topBar = HBoxContainer.new()
	topBar.custom_minimum_size = Vector2(0, 34)
	rootVBox.add_child(topBar)
	m_hudLabel = Label.new()
	m_hudLabel.text = "Motion3D Workbench"
	m_hudLabel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	topBar.add_child(m_hudLabel)
	m_statusLabel = Label.new()
	m_statusLabel.text = "就绪"
	m_statusLabel.modulate = Color("#7ce2b6")
	topBar.add_child(m_statusLabel)

	# 中部三栏：左 3D / 中 2D / 右面板
	var mainHBox = HBoxContainer.new()
	mainHBox.size_flags_vertical = Control.SIZE_EXPAND_FILL
	mainHBox.add_theme_constant_override("separation", 8)
	rootVBox.add_child(mainHBox)

	# 左栏：3D SubViewport
	var vpContainer = SubViewportContainer.new()
	vpContainer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	vpContainer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	vpContainer.stretch = true
	mainHBox.add_child(vpContainer)

	m_viewport3D = SubViewport.new()
	m_viewport3D.own_world_3d = true
	m_viewport3D.msaa_3d = Viewport.MSAA_2X
	m_viewport3D.render_target_update_mode = SubViewport.UPDATE_ALWAYS
	vpContainer.add_child(m_viewport3D)

	m_world3D = Node3D.new()
	m_viewport3D.add_child(m_world3D)

	var env = Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color("#122031")
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color("#8fb0cf")
	env.ambient_light_energy = 0.65
	var worldEnv = WorldEnvironment.new()
	worldEnv.environment = env
	m_world3D.add_child(worldEnv)

	var sun = DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-35, 40, 0)
	sun.light_energy = 1.3
	m_world3D.add_child(sun)

	var floorMesh = MeshInstance3D.new()
	var plane = PlaneMesh.new()
	plane.size = Vector2(6, 6)
	floorMesh.mesh = plane
	var floorMat = StandardMaterial3D.new()
	floorMat.albedo_color = Color("#1b2b3d")
	floorMesh.material_override = floorMat
	m_world3D.add_child(floorMesh)

	m_cameraPivot = Node3D.new()
	m_cameraPivot.position = Vector3(0, 1.0, 0)
	m_world3D.add_child(m_cameraPivot)

	var camera = Camera3D.new()
	camera.projection = Camera3D.PROJECTION_ORTHOGONAL
	camera.size = 3.2
	camera.position = Vector3(0, 0.1, 4.5)
	camera.look_at_from_position(Vector3(0, 0.1, 4.5), Vector3.ZERO, Vector3.UP)
	m_cameraPivot.add_child(camera)

	# 中栏：2D 火柴人面板
	m_stickPanel = StickPanel.new()
	m_stickPanel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_stickPanel.size_flags_vertical = Control.SIZE_EXPAND_FILL
	mainHBox.add_child(m_stickPanel)

	# 右栏：控制面板
	var scroll = ScrollContainer.new()
	scroll.custom_minimum_size = Vector2(320, 0)
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	mainHBox.add_child(scroll)

	var panel = VBoxContainer.new()
	panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	panel.add_theme_constant_override("separation", 8)
	scroll.add_child(panel)

	addSectionLabel(panel, "配方与 FBX")
	m_recipeOption = OptionButton.new()
	m_recipeOption.item_selected.connect(onRecipeSelected)
	panel.add_child(m_recipeOption)

	var openFbxBtn = Button.new()
	openFbxBtn.text = "选择新动画 FBX..."
	openFbxBtn.pressed.connect(func(): m_fileDialog.popup_centered_ratio(0.6))
	panel.add_child(openFbxBtn)

	var viewerButton = Button.new()
	viewerButton.text = "打开 FBX 查看器…"
	var viewer = preload("res://scripts/fbx_viewer.gd").new()
	viewer.hide()
	add_child(viewer)
	viewerButton.pressed.connect(func(): viewer.popup_centered())
	panel.add_child(viewerButton)

	addSectionLabel(panel, "骨架预设 (Profile)")
	m_profileOption = OptionButton.new()
	m_profileOption.item_selected.connect(onProfileSelected)
	panel.add_child(m_profileOption)

	addSectionLabel(panel, "投影视角与镜像")
	var yawBox = HBoxContainer.new()
	panel.add_child(yawBox)
	m_yawSlider = HSlider.new()
	m_yawSlider.min_value = -180
	m_yawSlider.max_value = 180
	m_yawSlider.step = 1
	m_yawSlider.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_yawSlider.value_changed.connect(onYawChanged)
	yawBox.add_child(m_yawSlider)
	m_yawSpin = SpinBox.new()
	m_yawSpin.min_value = -180
	m_yawSpin.max_value = 180
	m_yawSpin.step = 1
	m_yawSpin.value_changed.connect(onYawChanged)
	yawBox.add_child(m_yawSpin)

	m_mirrorCheck = CheckBox.new()
	m_mirrorCheck.text = "水平镜像 (Mirror X)"
	m_mirrorCheck.toggled.connect(onMirrorToggled)
	panel.add_child(m_mirrorCheck)

	addSectionLabel(panel, "武器类型覆盖")
	m_weaponOption = OptionButton.new()
	for kind in ["Auto", "Greatsword", "OneHandSword", "Lightsaber"]:
		m_weaponOption.add_item(kind)
	m_weaponOption.item_selected.connect(onWeaponChanged)
	panel.add_child(m_weaponOption)

	addSectionLabel(panel, "裁剪区间与阶段标注")
	var trimBox = HBoxContainer.new()
	panel.add_child(trimBox)
	m_trimStartSpin = SpinBox.new()
	m_trimStartSpin.prefix = "起:"
	m_trimStartSpin.min_value = 0
	m_trimStartSpin.max_value = 9999
	m_trimStartSpin.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_trimStartSpin.value_changed.connect(onTrimChanged)
	trimBox.add_child(m_trimStartSpin)
	m_trimEndSpin = SpinBox.new()
	m_trimEndSpin.prefix = "止:"
	m_trimEndSpin.min_value = -1
	m_trimEndSpin.max_value = 9999
	m_trimEndSpin.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_trimEndSpin.value_changed.connect(onTrimChanged)
	trimBox.add_child(m_trimEndSpin)

	var markRow = HBoxContainer.new()
	panel.add_child(markRow)
	var btnWindup = Button.new()
	btnWindup.text = "设蓄力末"
	btnWindup.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	btnWindup.pressed.connect(onMarkWindupEnd)
	markRow.add_child(btnWindup)
	var btnContact = Button.new()
	btnContact.text = "设打击帧"
	btnContact.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	btnContact.pressed.connect(onMarkContact)
	markRow.add_child(btnContact)
	var btnActive = Button.new()
	btnActive.text = "设有效末"
	btnActive.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	btnActive.pressed.connect(onMarkActiveEnd)
	markRow.add_child(btnActive)

	m_phaseInfoLabel = Label.new()
	m_phaseInfoLabel.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	panel.add_child(m_phaseInfoLabel)

	addSectionLabel(panel, "配方与导出")
	var saveBtn = Button.new()
	saveBtn.text = "保存配方 (Save Recipe)"
	saveBtn.pressed.connect(onSaveRecipe)
	panel.add_child(saveBtn)

	var exportBtn = Button.new()
	exportBtn.text = "导出动作资产 (Export Motion JSON)"
	exportBtn.pressed.connect(onExportMotion)
	panel.add_child(exportBtn)

	# 底部时间轴
	var timeline = HBoxContainer.new()
	timeline.custom_minimum_size = Vector2(0, 42)
	timeline.add_theme_constant_override("separation", 6)
	rootVBox.add_child(timeline)

	m_playButton = Button.new()
	m_playButton.text = "暂停"
	m_playButton.pressed.connect(onTogglePlay)
	timeline.add_child(m_playButton)

	var prevBtn = Button.new()
	prevBtn.text = "上一帧"
	prevBtn.pressed.connect(func(): stepFrame(-1))
	timeline.add_child(prevBtn)

	var nextBtn = Button.new()
	nextBtn.text = "下一帧"
	nextBtn.pressed.connect(func(): stepFrame(1))
	timeline.add_child(nextBtn)

	m_speedOption = OptionButton.new()
	for s in ["0.25x", "0.5x", "1.0x"]:
		m_speedOption.add_item(s)
	m_speedOption.select(2)
	m_speedOption.item_selected.connect(onSpeedChanged)
	timeline.add_child(m_speedOption)

	m_frameSlider = HSlider.new()
	m_frameSlider.min_value = 0
	m_frameSlider.max_value = 0
	m_frameSlider.step = 1
	m_frameSlider.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	m_frameSlider.value_changed.connect(onFrameSliderChanged)
	timeline.add_child(m_frameSlider)

	m_frameLabel = Label.new()
	m_frameLabel.custom_minimum_size = Vector2(110, 0)
	m_frameLabel.text = "0 / 0"
	timeline.add_child(m_frameLabel)

	m_fileDialog = FileDialog.new()
	m_fileDialog.file_mode = FileDialog.FILE_MODE_OPEN_FILE
	m_fileDialog.access = FileDialog.ACCESS_FILESYSTEM
	m_fileDialog.filters = PackedStringArray(["*.fbx ; FBX 动作文件"])
	m_fileDialog.file_selected.connect(onFbxFileSelected)
	add_child(m_fileDialog)

func addSectionLabel(parent: Control, title: String):
	var label = Label.new()
	label.text = title
	label.modulate = Color("#8fb8de")
	parent.add_child(label)

func scanProfiles():
	m_profilePaths.clear()
	m_profileOption.clear()
	var dirPath = ProjectSettings.globalize_path("res://profiles")
	for name in DirAccess.get_files_at(dirPath):
		if name.ends_with(".json"):
			var rel = "profiles/" + name
			m_profilePaths.append(rel)
			m_profileOption.add_item(name.get_basename())

func scanRecipes():
	m_recipePaths.clear()
	m_recipeOption.clear()
	var dirPath = ProjectSettings.globalize_path("res://recipes")
	for name in DirAccess.get_files_at(dirPath):
		if name.ends_with(".recipe.json"):
			var full = dirPath.path_join(name)
			m_recipePaths.append(full)
			m_recipeOption.add_item(name.replace(".recipe.json", ""))

func clearRig():
	if not m_rig.is_empty():
		for key in ["model", "source", "weapon"]:
			var node = m_rig.get(key, null)
			if node != null and is_instance_valid(node):
				node.queue_free()
		m_rig.clear()

func loadRecipeFromPath(path: String):
	var parsed = JSON.parse_string(FileAccess.get_file_as_string(path))
	if not (parsed is Dictionary):
		setStatus("配方解析失败: " + path, true)
		return
	m_currentRecipePath = path
	m_recipe = parsed
	syncControlsFromRecipe()
	rebuildFromRecipe()

func syncControlsFromRecipe():
	m_isUpdatingUI = true
	var pIdx = m_profilePaths.find(str(m_recipe.get("profile", "profiles/blender_human.json")))
	if pIdx >= 0:
		m_profileOption.select(pIdx)
	var yaw = float(m_recipe.get("yaw_degrees", -90.0))
	m_yawSlider.value = yaw
	m_yawSpin.value = yaw
	m_mirrorCheck.button_pressed = bool(m_recipe.get("mirror_x", false))
	var rawOverride = m_recipe.get("weapon_override", null)
	var overrideKind = "" if rawOverride == null else str(rawOverride)
	var wIdx = 0
	for i in range(1, m_weaponOption.item_count):
		if m_weaponOption.get_item_text(i) == overrideKind:
			wIdx = i
			break
	m_weaponOption.select(wIdx)
	m_trimStartSpin.value = int(m_recipe.get("trim_start_frame", 0))
	m_trimEndSpin.value = int(m_recipe.get("trim_end_frame", -1))
	updatePhaseInfoLabel()
	m_isUpdatingUI = false

func rebuildFromRecipe():
	clearRig()
	m_rig = m_loader.loadRig(m_recipe, m_world3D)
	if m_rig.source != null:
		m_rig.source.visible = false
	if m_rig.weapon != null and m_rig.indices.get("weapon_prop", -1) >= 0:
		var boneName = m_rig.skeleton.get_bone_name(m_rig.indices.weapon_prop)
		var att = BoneAttachment3D.new()
		att.bone_name = boneName
		m_rig.skeleton.add_child(att)
		m_rig.weapon.reparent(att, false)
	recomputeSamplesAndFrames()
	updateCameraYaw()
	setFrameIndex(clampi(m_frameIndex, 0, maxi(0, m_frames.size() - 1)))
	setStatus("已加载: " + str(m_recipe.get("id", "")) + " (%d 帧)" % m_frames.size(), false)

func recomputeSamplesAndFrames():
	if m_rig.is_empty():
		return
	var fps = int(m_recipe.get("fps", 60))
	var maxFrame = int(floor(m_rig.animation.length * fps))
	var start = clampi(int(m_recipe.get("trim_start_frame", 0)), 0, maxFrame)
	var end = int(m_recipe.get("trim_end_frame", -1))
	if end < 0 or end > maxFrame:
		end = maxFrame
	if end < start:
		end = start
	m_samples.clear()
	for idx in range(start, end + 1):
		m_samples.append(m_loader.sample(m_rig, float(idx) / fps))
	m_firstSample = m_loader.sample(m_rig, 0.0)
	recomputeRetargetOnly()

func recomputeRetargetOnly():
	if m_samples.is_empty():
		return
	m_analysis = m_retarget.analyze(m_recipe, m_samples)
	m_frames.clear()
	var fps = int(m_recipe.get("fps", 60))
	for i in range(m_samples.size()):
		var frame = m_retarget.sampleFrame(m_samples[i], m_firstSample, m_recipe, m_analysis.two_handed)
		frame.time = float(i) / fps
		m_frames.append(frame)
	m_frameSlider.max_value = maxi(0, m_frames.size() - 1)
	updateCameraYaw()
	applyCurrentFrame()

func updateCameraYaw():
	var yaw = float(m_recipe.get("yaw_degrees", -90.0))
	m_cameraPivot.rotation_degrees = Vector3(0, -yaw, 0)

func setFrameIndex(idx: int):
	if m_frames.is_empty():
		return
	m_frameIndex = clampi(idx, 0, m_frames.size() - 1)
	m_isUpdatingUI = true
	m_frameSlider.value = m_frameIndex
	m_isUpdatingUI = false
	applyCurrentFrame()

func applyCurrentFrame():
	if m_frames.is_empty() or m_rig.is_empty():
		return
	var fps = int(m_recipe.get("fps", 60))
	var start = int(m_recipe.get("trim_start_frame", 0))
	m_loader.sample(m_rig, float(start + m_frameIndex) / fps)
	var frame = m_frames[m_frameIndex]
	var kind = str(m_analysis.get("kind", "Greatsword"))
	m_stickPanel.setFrame(frame, kind)
	var sup = "BOTH" if (frame.support.left and frame.support.right) else ("L" if frame.support.left else ("R" if frame.support.right else "AIR"))
	m_frameLabel.text = "%d / %d" % [m_frameIndex, maxi(0, m_frames.size() - 1)]
	m_hudLabel.text = "ID: %s | 武器: %s | Yaw: %.0f° | 支撑: %s | 帧: %d" % [str(m_recipe.get("id", "")), kind, float(m_recipe.get("yaw_degrees", 0)), sup, m_frameIndex]

func _process(delta: float):
	if m_uiCheckFramesLeft > 0:
		m_uiCheckFramesLeft -= 1
		if m_uiCheckFramesLeft == 0:
			var img = get_viewport().get_texture().get_image()
			var err = img.save_png(m_uiCheckOut)
			assert(err == OK, "保存预览截图失败")
			print("WORKBENCH_UI_OK frames=%d path=%s" % [m_frames.size(), m_uiCheckOut])
			get_tree().quit(0)
		return
	if not m_isPlaying or m_frames.is_empty():
		return
	var fps = float(m_recipe.get("fps", 60))
	m_accum += delta * m_speed
	var step = 1.0 / fps
	if m_accum >= step:
		var adv = int(floor(m_accum / step))
		m_accum -= adv * step
		setFrameIndex((m_frameIndex + adv) % m_frames.size())

func onRecipeSelected(index: int):
	if index >= 0 and index < m_recipePaths.size():
		loadRecipeFromPath(m_recipePaths[index])

func onProfileSelected(index: int):
	if m_isUpdatingUI or index < 0 or index >= m_profilePaths.size():
		return
	m_recipe.profile = m_profilePaths[index]
	rebuildFromRecipe()

func onYawChanged(val: float):
	if m_isUpdatingUI:
		return
	m_isUpdatingUI = true
	m_yawSlider.value = val
	m_yawSpin.value = val
	m_isUpdatingUI = false
	m_recipe.yaw_degrees = val
	recomputeRetargetOnly()

func onMirrorToggled(pressed: bool):
	if m_isUpdatingUI:
		return
	m_recipe.mirror_x = pressed
	recomputeRetargetOnly()

func onWeaponChanged(index: int):
	if m_isUpdatingUI:
		return
	var text = m_weaponOption.get_item_text(index)
	m_recipe.weapon_override = null if text == "Auto" else text
	recomputeRetargetOnly()

func onTrimChanged(_val: float):
	if m_isUpdatingUI:
		return
	m_recipe.trim_start_frame = int(m_trimStartSpin.value)
	m_recipe.trim_end_frame = int(m_trimEndSpin.value)
	recomputeSamplesAndFrames()

func getPhasesDict() -> Dictionary:
	var raw = m_recipe.get("phases", null)
	if raw is Dictionary:
		return raw
	return {"windup": [0, 0], "active": [0, 0], "recovery": [0, maxi(0, m_frames.size() - 1)]}

func onMarkWindupEnd():
	var phases = getPhasesDict()
	phases.windup = [0, m_frameIndex]
	phases.active = [m_frameIndex + 1, maxi(m_frameIndex + 1, int(phases.active[1]))]
	m_recipe.phases = phases
	updatePhaseInfoLabel()

func onMarkContact():
	m_recipe.contact_frame = m_frameIndex
	updatePhaseInfoLabel()

func onMarkActiveEnd():
	var phases = getPhasesDict()
	phases.active = [mini(int(phases.active[0]), m_frameIndex), m_frameIndex]
	phases.recovery = [m_frameIndex + 1, maxi(m_frameIndex + 1, m_frames.size() - 1)]
	m_recipe.phases = phases
	updatePhaseInfoLabel()

func updatePhaseInfoLabel():
	var phases = getPhasesDict()
	var contact = m_recipe.get("contact_frame", null)
	var contactText = "未设" if contact == null else str(contact)
	m_phaseInfoLabel.text = "蓄力: %s | 有效: %s | 恢复: %s | 打击帧: %s" % [str(phases.get("windup", [])), str(phases.get("active", [])), str(phases.get("recovery", [])), contactText]

func onFbxFileSelected(path: String):
	var base = path.get_file().get_basename().to_lower().replace("@", "_")
	m_recipe.id = base
	m_recipe.fbx_root = path.get_base_dir()
	m_recipe.animation_fbx = path.get_file()
	if not FileAccess.file_exists(m_recipe.fbx_root.path_join(str(m_recipe.get("model_fbx", "")))):
		m_recipe.model_fbx = path.get_file()
		m_recipe.weapon_fbx = ""
	m_recipe.trim_start_frame = 0
	m_recipe.trim_end_frame = -1
	m_currentRecipePath = ProjectSettings.globalize_path("res://recipes/" + base + ".recipe.json")
	syncControlsFromRecipe()
	rebuildFromRecipe()

func onSaveRecipe():
	if m_currentRecipePath == "":
		return
	var f = FileAccess.open(m_currentRecipePath, FileAccess.WRITE)
	if f == null:
		setStatus("保存配方失败", true)
		return
	f.store_string(JSON.stringify(m_recipe, "  "))
	f.close()
	setStatus("已保存配方: " + m_currentRecipePath.get_file(), false)

func onExportMotion():
	if m_frames.is_empty():
		return
	var asset = {"motion_version": 1, "id": m_recipe.id, "fps": m_recipe.fps, "frame_count": m_frames.size(), "source": m_recipe, "coordinate_system": "2D x-right y-down; floor=0", "source_up": m_rig.source_up, "diameter": m_retarget.DIAMETER, "weapon_analysis": m_analysis, "phases": m_recipe.get("phases", {}), "contact_frame": m_recipe.get("contact_frame", 0), "frames": m_frames}
	var out = "res://exports/" + str(m_recipe.id) + ".motion.json"
	var f = FileAccess.open(out, FileAccess.WRITE)
	if f == null:
		setStatus("导出失败", true)
		return
	f.store_string(JSON.stringify(asset))
	f.close()
	setStatus("已导出: exports/" + str(m_recipe.id) + ".motion.json", false)

func onTogglePlay():
	m_isPlaying = not m_isPlaying
	m_playButton.text = "暂停" if m_isPlaying else "播放"

func stepFrame(delta: int):
	m_isPlaying = false
	m_playButton.text = "播放"
	if not m_frames.is_empty():
		setFrameIndex((m_frameIndex + delta + m_frames.size()) % m_frames.size())

func onSpeedChanged(index: int):
	var speeds = [0.25, 0.5, 1.0]
	m_speed = speeds[clampi(index, 0, speeds.size() - 1)]

func onFrameSliderChanged(val: float):
	if m_isUpdatingUI:
		return
	setFrameIndex(int(val))

func setStatus(msg: String, isError: bool):
	m_statusLabel.text = msg
	m_statusLabel.modulate = Color("#ff7b7b") if isError else Color("#7ce2b6")
