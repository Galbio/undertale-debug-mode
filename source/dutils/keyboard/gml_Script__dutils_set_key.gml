var key = argument0;
var value = argument1;

var ipt_type = typeof(key);

if (ipt_type == "string")
	key = ord(key);
else if (ipt_type != "number")
	scr_debug_print("Input type = " + ipt_type);

var _game_idx = -1;
if (key == ord("Z") || key == vk_enter)
	_game_idx = 0;
if (key == ord("X") || key == vk_shift)
	_game_idx = 1;
if (key == ord("C") || key == vk_control)
	_game_idx = 2;


/*if (value == 0)
	keyboard_key_release(key);
else
	keyboard_key_press(key);*/

if (_game_idx != -1) {
	global.control_pressed[_game_idx] = value;
	global.control_state[_game_idx] = value;
}
