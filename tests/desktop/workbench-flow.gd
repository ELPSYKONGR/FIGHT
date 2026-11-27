# Runs in two independent Godot processes, only against a scratch directory supplied by the test runner.
extends SceneTree

var m_hasFailure := false

func _initialize() -> void:
	run.call_deferred()

func run() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() != 2 or args[0] != "--review-dir" or not "/scratch/workbench-" in args[1].replace(String.chr(92), "/"):
		push_error("The workbench fixture requires its own scratch directory.")
		quit(1)
		return
	var dir := args[1]
	var existing := FileAccess.file_exists(dir.path_join("neon-duel-r1/cyan-jump-slam.json"))
	change_scene_to_file("res://workbench/MotionWorkbench.tscn")
	await scene_changed
	await process_frame
	check(root.title.ends_with("（独立记录）"), "a scratch review is visibly distinct from official records")
	var note := current_scene.find_children("*", "TextEdit", true, false)[0] as TextEdit
	var slider := current_scene.find_children("*", "HSlider", true, false)[0] as HSlider
	var history := current_scene.find_children("*", "ItemList", true, false)[0] as ItemList
	var verdict: OptionButton
	for node in current_scene.find_children("*", "OptionButton", true, false):
		if node.get_item_text(0) == "待评审":
			verdict = node
	check(button("腾空下砸").button_pressed and slider.value == 0 and button("播放") != null, "first action opens paused")
	if existing:
		check(verdict.selected == 1 and history.item_count == 2 and note.text == "", "restored whole-action verdict and annotation index")
		history.item_selected.emit(1)
		check(slider.value == 60 and note.text == "落地观察 A", "restored note links to its original source frame")
		button("沉身稳架").pressed.emit()
		button("060\n沉身").pressed.emit()
		check(note.text == "沉身观察 B" and verdict.selected == 0, "other actor's note survived a process restart")
		if not m_hasFailure:
			print("WORKBENCH_REOPEN_OK")
	else:
		check(verdict.selected == 0 and history.item_count == 0 and note.text == "", "new action has no invented reviews")
		button("060\n落地").pressed.emit()
		check(slider.value == 60, "landmark seeks to the source frame")
		note.grab_focus()
		note.insert_text_at_caret("落地观察 A")
		sendKey(KEY_LEFT)
		check(slider.value == 60, "arrow belongs to the focused note editor")
		button("沉身稳架").pressed.emit()
		button("060\n沉身").pressed.emit()
		check(note.text == "", "action switch flushed draft; same source frame is isolated")
		note.insert_text_at_caret("沉身观察 B")
		button("保存意见").pressed.emit()
		button("腾空下砸").pressed.emit()
		history.item_selected.emit(0)
		check(slider.value == 60 and note.text == "落地观察 A", "annotation index returns to the original pose")
		note.release_focus()
		sendKey(KEY_RIGHT)
		check(slider.value == 61 and note.text == "", "step is exactly one frame")
		slider.value = 43
		note.insert_text_at_caret("最高点观察")
		await create_timer(1.0).timeout
		check(history.item_count == 2, "idle typing is saved without leaving the frame")
		verdict.select(1)
		verdict.item_selected.emit(1)
		slider.value = 69
		sendKey(KEY_RIGHT)
		check(slider.value == 69, "last authored output frame is inclusive")
		button("播放").pressed.emit()
		await create_timer(0.16).timeout
		check(button("暂停") != null and slider.value < 69, "loop playback wraps within the selected action")
		button("暂停").pressed.emit()
		button("043\n最高点").pressed.emit()
		if DisplayServer.get_name() != "headless":
			await RenderingServer.frame_post_draw
			check(root.get_texture().get_image().save_png(dir.path_join("window.png")) == OK, "GPU screenshot")
		if not m_hasFailure:
			print("WORKBENCH_WRITE_OK")
	quit(1 if m_hasFailure else 0)

func button(text: String) -> Button:
	for node in current_scene.find_children("*", "Button", true, false):
		if node.text == text:
			return node
	return null

func sendKey(code: Key) -> void:
	var event := InputEventKey.new()
	event.keycode = code
	event.pressed = true
	root.push_input(event, true)
	event.pressed = false
	root.push_input(event, true)

func check(ok: bool, contract: String) -> void:
	if not ok:
		push_error(contract)
		m_hasFailure = true
