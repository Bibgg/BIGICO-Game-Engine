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

	var player := instance.get_node_or_null("Player")
	var camera := instance.get_node_or_null("Player/CameraPivot/Camera3D")
	var controls := instance.get_node_or_null("HUD/MobileControls")
	if not player is CharacterBody3D:
		_fail("Player node is missing or is not CharacterBody3D.")
		return
	if not camera is Camera3D or not camera.current:
		_fail("Follow camera is missing or not current.")
		return
	if not controls is Control:
		_fail("Mobile controls node is missing.")
		return
	for signal_name in ["move_changed", "look_changed", "jump_requested"]:
		if not controls.has_signal(signal_name):
			_fail("Mobile controls missing signal: " + signal_name)
			return

	print("BIGICO smoke test passed: main scene, player, camera and touch controls.")
	quit(0)

func _fail(message: String) -> void:
	push_error("BIGICO smoke test failed: " + message)
	quit(1)
