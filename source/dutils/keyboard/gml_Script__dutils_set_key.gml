var key = argument0;
var value = argument1;

var ipt_type = typeof(key);

if (ipt_type == "string")
	key = ord(key);
else if (ipt_type != "number")
	scr_debug_print("Input type = " + ipt_type);

var _control_limit = 10;
var _game_idx = -1;
for (var i = 0 i < _control_limit; i++) {
	if (global.input_k[i] != key)
		continue;

	_game_idx = i;
	break;
}

/*if (value == 0)
	keyboard_clear(key);
else
	keyboard_press(key);

if (_game_idx != -1) {
	global.input_held[_game_idx] = value;
	global.input_pressed[_game_idx] = value;
}*/
//TODO
