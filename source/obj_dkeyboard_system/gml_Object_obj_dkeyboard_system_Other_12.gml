var arg_name = argv[0];
callres = undefined;

// Main functions
if (arg_name == "move_cursor")
{
	var _left = argv[1];
	var _right = argv[2];

	if ((!_left && !_right) || (_left && _right))
		exit;

	var _new_cursor_pos;

	var update_ranges = keyboard_check_direct(vk_shift);
	if (!is_selecting && update_ranges) {
		selected_range_origin = cursor_pos;
		dkb_api("reset_selected_ranges");
	}

	if (!update_ranges && is_selecting)
		_new_cursor_pos = selected_ranges[_right];

	else {
		_new_cursor_pos = dkb_api("get_next_cursor_pos", _left ? -1 : 1);
		if (update_ranges) {
			if (_new_cursor_pos <= selected_range_origin) {
				selected_ranges[0] = _new_cursor_pos;
				selected_ranges[1] = selected_range_origin;
			}
			else {
				selected_ranges[0] = selected_range_origin;
				selected_ranges[1] = _new_cursor_pos;
			}
		}
	}

	is_selecting = update_ranges;
	if (is_selecting && selected_ranges[0] == selected_ranges[1])
		is_selecting = false;

	cursor_pos = _new_cursor_pos;
}


if (arg_name == "add_text")
{
	var new_text = argv[1];
	var new_len = string_length(new_text);

	if (is_selecting)
		dkb_api("erase_cursor");

	text = string_insert(new_text, text, cursor_pos + 1);

	cursor_pos += new_len;
	text_len += new_len;
}


if (arg_name == "erase_cursor")
{
	var _direction = 1;

	if (keyboard_check(vk_backspace))
		_direction = -1;

	var erase_start = cursor_pos;
	var erase_end = cursor_pos;
	if (is_selecting) {
		erase_start = selected_ranges[0];
		erase_end = selected_ranges[1];
		is_selecting = false;
	}
	else if (_direction == -1) {
		erase_start = dkb_api("get_next_cursor_pos", _direction);
	}
	else if (_direction == 1) {
		erase_end = dkb_api("get_next_cursor_pos", _direction);
	}

	if (erase_start == erase_end)
		exit;

	var nb_deleted = erase_end - erase_start;
	text = string_delete(text, erase_start + 1, nb_deleted);

	text_len -= nb_deleted;
	cursor_pos = erase_start;
}


if (arg_name == "update_hold_timer")
{
	var new_timer = defarg(argv[1], undefined, 1, argc);

	if (new_timer == undefined)
		key_timing++;
	else {
		key_timing = new_timer;
	}
}


if (arg_name == "set_pressed_key")
{
	var new_key = argv[1];

	if (new_key == current_key)
		exit;

	pressing_special = false;
	for (var i = 0; i < nb_special_keys; i++) {
		var key = special_keys[i];

		if (new_key != key)
			continue;
		pressing_special = true;
		break;
	}

	current_key = new_key;
	dkb_api("update_hold_timer", 0);
}


if (arg_name == "get_next_cursor_pos")
{
	var _incr = argv[1];
	var new_pos = cursor_pos;

	var break_counter = 1;

	var ctrl_mode = keyboard_check_direct(vk_control);
	if (ctrl_mode) {
		if (_incr == -1 && dutils_iswhitespace(dkb_api("get_left_char")))
			break_counter = 2;
		else if (_incr == 1 && dutils_iswhitespace(dkb_api("get_right_char")))
			break_counter = 2;
	}

	while (1)
	{
		if (_incr == -1 && new_pos == 0)
			break;
		if (_incr == 1 && new_pos == text_len)
			break;

		if (break_counter == 0)
			break;

		new_pos += _incr;
		if (!ctrl_mode) {
			break_counter--;
		}

		else if (ctrl_mode) {
			var mychar = string_char_at(text, new_pos);
			var char_is_ws = dutils_iswhitespace(mychar);

			if (break_counter == 1 && char_is_ws)
				break_counter--;
			else if (break_counter == 2 && !char_is_ws)
				break_counter--;
		}
	}
	callres = new_pos;
}


if (arg_name == "get_nchar")
{
	var pos = argv[1];
	var get_after = defarg(argv[2], true, 2, argc);

	if (!get_after && pos <= 0)
		exit;
	if (get_after && pos >= text_len)
		exit;

	var _charpos = pos + (get_after ? 1 : 0);
	callres = string_char_at(text, _charpos);
}


if (arg_name == "timing_passed")
{
	callres = (key_timing == 0 || key_timing >= key_timing_threshold);
}


if (arg_name == "valid_key_input")
{
	if (current_key == undefined) {
		callres = false;
		exit;
	}

	callres = dkb_api("timing_passed");
}


// Wrappers
if (arg_name == "move_cursor_left")
{
	dkb_api("move_cursor", true, false);
}


if (arg_name == "move_cursor_right")
{
	dkb_api("move_cursor", false, true);
}


if (arg_name == "get_left_char")
{
	callres = dkb_api("get_nchar", cursor_pos, false);
}


if (arg_name == "get_right_char")
{
	callres = dkb_api("get_nchar", cursor_pos, true);
}


if (arg_name == "reset_selected_ranges")
{
	dkb_api("set_selected_ranges", cursor_pos, cursor_pos);
}


// API Functions
if (arg_name == "key_pressed")
{
	var key = argv[1];

	if (back_read_this_frame == true) {
		callres = (key == current_key);
		exit;
	}

	var ipt_type = typeof(key);

	if (ipt_type == "string")
		key = ord(key);

	if (!keyboard_check(key)) {
		callres = false;
		exit;
	}

	if (key != current_key)
		dkb_api("set_pressed_key", key);

	back_read_this_frame = true;
	var is_pressed = keyboard_check_pressed(key);
	callres = (is_pressed || dkb_api("valid_key_input"));
}


if (arg_name == "kbcopy_text")
{
	var copied_text = argv[1];

	back_clipboard = copied_text;
	dkb_api("clipboard_set_text", copied_text);
}


if (arg_name == "get_clipboard_text")
{
	if (clipboard_has_text()) {
		callres =  dkb_api("clipboard_get_text");
		exit;
	}

	callres = back_clipboard;
}


if (arg_name == "get_selected_text")
{
	if (!is_selecting) {
		callres = "";
		exit;
	}

	var _selec_start = selected_ranges[0] + 1;
	var _selec_end = selected_ranges[1] + 1;
	callres = string_copy(text, _selec_start, _selec_end - _selec_start);
}


if (arg_name == "set_selected_ranges")
{
	selected_ranges[0] = argv[1];
	selected_ranges[1] = argv[2];
}


if (arg_name == "toggle_kb")
{
	var _state = defarg(argv[1], undefined, 1, argc);

	if (_state == undefined)
		reading_kb = !reading_kb;
	else
		reading_kb = _state;

	text = "";
	keyboard_string = "";
}


if (arg_name == "get_text")
{
	callres = text;
}


if (arg_name == "set_text")
{
	text = argv[1];
	text_len = string_length(text);

	dkb_api("set_cursor_pos");
	keyboard_string = "";
}


if (arg_name == "set_cursor_pos")
{
	var new_pos = defarg(argv[1], cursor_pos, 1, argc);

	if (new_pos < 0)
		new_pos = text_len - (new_pos + 1);

	cursor_pos = clamp(new_pos, 0, text_len);
	selected_range_origin = cursor_pos;
}
