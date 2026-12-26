dconsole_prefix = "[" + global.charname + "]: ";

if (!dconsole_active && !dutils_reading_kb() && dkeybind_pressed("toggle_dconsole"))
{
	dconsole_active = true;
	global.interact = 1;
	sel_history_count = 0;
	dutils_toggle_kb(true);
}

dconsole_active &= global.interact;
if (!dconsole_active)
	exit;

if (keyboard_check_pressed(vk_escape))
{
	dcs_api("deactivate_menu", 0);
	exit;
}

var _old_text = dinput_text;
dinput_text = dutils_get_kb_text();
if (dinput_text != _old_text) {
	dcs_api("reset_blink");
}

if (mouse_wheel_up() || keyboard_check_pressed(vk_pageup))
{
	var _max_scroll = max(0, dconsole_cmd_count - 1);
	dconsole_scroll = min(dconsole_scroll + 1, _max_scroll);
}

if (mouse_wheel_down() || keyboard_check_pressed(vk_pagedown))
	dconsole_scroll = max(dconsole_scroll - 1, 0);

if (dutils_key_pressed(vk_left) || dutils_key_pressed(vk_right))
{
	dcs_api("reset_blink");
}

if (keyboard_check_pressed(vk_enter))
{
	dcs_api("exec_command");
}

var _down = dutils_key_pressed(vk_down);
var _up = dutils_key_pressed(vk_up);
if (_up || _down)
{
	var _len = dconsole_cmd_count;
	var _to_add = _down ? 1 : -1;
	
	sel_history_count += _to_add;
	if (sel_history_count < 0 || sel_history_count == (_len + 1)) {
		sel_history_count -= _to_add;
	}
	else {
		dinput_text = dconsole_history[sel_history_count];
		dutils_set_kb_text(dinput_text, -1);
		dcs_api("reset_blink");
	}
}

blink_timer++;
if (blink_timer > 30)
{
	draw_blink = !draw_blink;
	blink_timer = 0;
}

io_clear();
