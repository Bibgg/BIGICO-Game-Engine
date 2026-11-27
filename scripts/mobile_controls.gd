extends Control

## On-screen controls: hold the left stick to move, drag the right side to look,
## and press the jump button once. Supports simultaneous touch pointers.
signal move_changed(direction: Vector2)
signal look_changed(relative_delta: Vector2)
signal jump_requested

const STICK_RADIUS := 76.0
const THUMB_RADIUS := 31.0
const JUMP_RADIUS := 54.0
const EDGE_MARGIN := 112.0

var _stick_finger := -1
var _look_finger := -1
var _jump_finger := -1
var _stick_origin := Vector2.ZERO
var _stick_vector := Vector2.ZERO
var _jump_center := Vector2.ZERO
var _controls_active := false

func _ready() -> void:
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	_controls_active = OS.has_feature("mobile") or DisplayServer.is_touchscreen_available()
	visible = _controls_active
	set_process_input(_controls_active)
	queue_redraw()

func _input(event: InputEvent) -> void:
	if not _controls_active:
		return
	if event is InputEventScreenTouch:
		_handle_touch(event)
	elif event is InputEventScreenDrag:
		_handle_drag(event)

func _handle_touch(event: InputEventScreenTouch) -> void:
	var point := event.position
	if event.pressed:
		if _is_jump_area(point):
			if _jump_finger == -1:
				_jump_finger = event.index
				jump_requested.emit()
			get_viewport().set_input_as_handled()
			return
		elif point.x < size.x * 0.48 and _stick_finger == -1:
			_stick_finger = event.index
			_stick_origin = point
			_update_stick(point)
			get_viewport().set_input_as_handled()
		elif point.x >= size.x * 0.48 and _look_finger == -1:
			_look_finger = event.index
			get_viewport().set_input_as_handled()
	else:
		if event.index == _stick_finger:
			_stick_finger = -1
			_stick_vector = Vector2.ZERO
			move_changed.emit(Vector2.ZERO)
			queue_redraw()
		elif event.index == _look_finger:
			_look_finger = -1
		elif event.index == _jump_finger:
			_jump_finger = -1

func _handle_drag(event: InputEventScreenDrag) -> void:
	if event.index == _stick_finger:
		_update_stick(event.position)
		get_viewport().set_input_as_handled()
	elif event.index == _look_finger:
		look_changed.emit(event.relative)
		get_viewport().set_input_as_handled()

func _update_stick(point: Vector2) -> void:
	var offset := (point - _stick_origin).limit_length(STICK_RADIUS)
	_stick_vector = offset / STICK_RADIUS
	move_changed.emit(_stick_vector)
	queue_redraw()

func _is_jump_area(point: Vector2) -> bool:
	return point.x >= size.x - EDGE_MARGIN * 1.8 and point.y >= size.y - EDGE_MARGIN * 1.8

func _draw() -> void:
	if not _controls_active:
		return
	var stick_center := Vector2(EDGE_MARGIN, size.y - EDGE_MARGIN)
	if _stick_finger != -1:
		stick_center = _stick_origin
	draw_circle(stick_center, STICK_RADIUS, Color(0.08, 0.12, 0.19, 0.42))
	draw_arc(stick_center, STICK_RADIUS, 0.0, TAU, 48, Color(0.75, 0.85, 1.0, 0.55), 3.0)
	var thumb_center := stick_center + _stick_vector * STICK_RADIUS
	draw_circle(thumb_center, THUMB_RADIUS, Color(0.35, 0.65, 1.0, 0.78))
	_jump_center = Vector2(size.x - EDGE_MARGIN, size.y - EDGE_MARGIN)
	draw_circle(_jump_center, JUMP_RADIUS, Color(0.12, 0.58, 0.95, 0.65))
	draw_arc(_jump_center, JUMP_RADIUS, 0.0, TAU, 48, Color(0.85, 0.94, 1.0, 0.9), 3.0)
	draw_string(ThemeDB.fallback_font, _jump_center + Vector2(-20.0, 7.0), "JUMP", HORIZONTAL_ALIGNMENT_LEFT, -1, 16, Color.WHITE)
