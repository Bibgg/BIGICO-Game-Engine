extends CharacterBody3D

## Mobile-first third-person controller.
## Keyboard arrows/WASD are retained for desktop testing.
@export var move_speed: float = 6.0
@export var jump_velocity: float = 4.5
@export var mouse_sensitivity: float = 0.003
@export var touch_look_sensitivity: float = 0.006
@export var acceleration: float = 22.0
@export var deceleration: float = 28.0

var gravity: float = float(ProjectSettings.get_setting("physics/3d/default_gravity"))
var _touch_move: Vector2 = Vector2.ZERO

@onready var camera_pivot := get_node_or_null("CameraPivot") as Node3D
@onready var mobile_controls := get_node_or_null("../HUD/MobileControls") as Control

func _ready() -> void:
	if camera_pivot == null:
		push_error("Player is missing CameraPivot.")
		set_physics_process(false)
		return
	if mobile_controls != null:
		if mobile_controls.has_signal("move_changed"):
			mobile_controls.move_changed.connect(_on_touch_move_changed)
		if mobile_controls.has_signal("look_changed"):
			mobile_controls.look_changed.connect(_on_touch_look_changed)
		if mobile_controls.has_signal("jump_requested"):
			mobile_controls.jump_requested.connect(_on_jump_requested)
	if not OS.has_feature("mobile"):
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		_rotate_camera(event.relative, mouse_sensitivity)
	elif event.is_action_pressed("ui_cancel"):
		Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
	elif event is InputEventMouseButton and event.pressed and Input.mouse_mode == Input.MOUSE_MODE_VISIBLE and not OS.has_feature("mobile"):
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y -= gravity * delta
	elif Input.is_action_just_pressed("ui_accept"):
		velocity.y = jump_velocity

	var keyboard_input := _get_keyboard_input()
	var input_vector := _touch_move if _touch_move.length() > 0.05 else keyboard_input
	var move_direction := (transform.basis * Vector3(input_vector.x, 0.0, input_vector.y)).normalized()

	var target_x := move_direction.x * move_speed
	var target_z := move_direction.z * move_speed
	var rate := acceleration if move_direction.length() > 0.01 else deceleration
	velocity.x = move_toward(velocity.x, target_x, rate * delta)
	velocity.z = move_toward(velocity.z, target_z, rate * delta)
	move_and_slide()

func _get_keyboard_input() -> Vector2:
	var direction := Vector2.ZERO
	if Input.is_key_pressed(KEY_A) or Input.is_key_pressed(KEY_LEFT):
		direction.x -= 1.0
	if Input.is_key_pressed(KEY_D) or Input.is_key_pressed(KEY_RIGHT):
		direction.x += 1.0
	if Input.is_key_pressed(KEY_W) or Input.is_key_pressed(KEY_UP):
		direction.y -= 1.0
	if Input.is_key_pressed(KEY_S) or Input.is_key_pressed(KEY_DOWN):
		direction.y += 1.0
	return direction.normalized()

func _on_touch_move_changed(direction: Vector2) -> void:
	_touch_move = direction.limit_length(1.0)

func _on_touch_look_changed(relative_delta: Vector2) -> void:
	_rotate_camera(relative_delta, touch_look_sensitivity)

func _on_jump_requested() -> void:
	if is_on_floor():
		velocity.y = jump_velocity

func _rotate_camera(relative_delta: Vector2, sensitivity: float) -> void:
	rotate_y(-relative_delta.x * sensitivity)
	camera_pivot.rotate_x(-relative_delta.y * sensitivity)
	camera_pivot.rotation.x = clamp(camera_pivot.rotation.x, -0.75, 0.35)
