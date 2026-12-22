if (!reading_kb && !back_read_this_frame) {
	if (current_key != undefined)
		dkb_api("set_pressed_key", undefined);

	exit;
}

back_read_this_frame = false;
pressed_key = undefined;
event_user(1); // read kb key
keyboard_string = "";

if (pressed_key == current_key)
	dkb_api("update_hold_timer");

dkb_api("set_pressed_key", pressed_key);

if (!reading_kb)
	exit;

if (scr_debug() && keyboard_check_pressed(vk_control))
{
	; // Info stuff for when reading ig
}

event_user(3); // Check for keyboard shortcuts
if (callres == 1)
	exit;

if (!dkb_api("valid_key_input"))
	exit;

var is_char = true;
for (var i = 0; i < nb_special_keys; i++) {
	if (pressed_key != special_keys[i])
		continue;

	is_char = false;
	break;
}

if (is_char) {
	dkb_api("add_text", chr(pressed_key));
}

else if (pressed_key == vk_left)
	dkb_api("move_cursor_left");

else if (pressed_key == vk_right)
	dkb_api("move_cursor_right");

else if (pressed_key == vk_backspace || pressed_key == vk_delete)
	dkb_api("erase_cursor");
