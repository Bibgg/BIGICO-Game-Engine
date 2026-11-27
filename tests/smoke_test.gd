extends SceneTree

func _initialize() -> void:
	call_deferred("_run_smoke_test")

func _run_smoke_test() -> void:
	var packed := load("res://scenes/main.tscn") as PackedScene
	if packed == null:
		_fail("Main scene could not be loaded.")
		return
	var instance := packed.instantiate()
	root.add_child(instance)
	await process_frame

	var player := instance.get_node_or_null("Player") as CharacterBody3D
	var camera := instance.get_node_or_null("Player/CameraPivot/Camera3D") as Camera3D
	var controls := instance.get_node_or_null("HUD/MobileControls")
	if player == null:
		_fail("Player node is missing or is not CharacterBody3D.")
		return
	if camera == null or not camera.current:
		_fail("Follow camera is missing or not current.")
		return
	if not controls is Control:
		_fail("Mobile controls node is missing.")
		return
	for signal_name in ["move_changed", "look_changed", "jump_requested"]:
		if not controls.has_signal(signal_name):
			_fail("Mobile controls missing signal: " + signal_name)
			return

	var move_callback := Callable(player, "_on_touch_move_changed")
	if not controls.is_connected("move_changed", move_callback):
		_fail("Player is not connected to the touch joystick move_changed signal.")
		return
	var start_position := player.global_position
	controls.emit_signal("move_changed", Vector2(0.0, -1.0))
	if player.get("_touch_move") != Vector2(0.0, -1.0):
		_fail("Joystick signal reached no movement input; received: " + str(player.get("_touch_move")))
		return
	for frame in range(3):
		await physics_frame
	if player.velocity.z >= -0.01 and player.global_position.z >= start_position.z:
		_fail("Joystick input was received but did not move the player. velocity=" + str(player.velocity) + " position_delta=" + str(player.global_position - start_position))
		return

	for frame in range(40):
		await physics_frame
	if not player.is_on_floor():
		_fail("Player did not settle onto the arena floor.")
		return
	controls.emit_signal("jump_requested")
	await physics_frame
	if player.velocity.y <= 0.0:
		_fail("Jump signal did not apply upward velocity.")
		return

	print("BIGICO smoke test passed: scene, camera, touch movement, floor collision and jump.")
	quit(0)

func _fail(message: String) -> void:
	push_error("BIGICO smoke test failed: " + message)
	quit(1)
