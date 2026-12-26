var argc = argument0;
var argv = argument1;

var all_keys = darray();
var key_index = 0;

var cur_node = array_create(3, undefined);
for (var i = 2; i < argc; i++) {
	var arg = argv[i];
	var arg_type = _dcmd_keybind_get_arg_type(arg);

	if (arg_type == "method") {
		cur_node[1] = arg;
		continue;
	}
	if (arg_type == "control") {
		cur_node[2] = arg;
		continue;
	}

	var keycode = dutils_str_to_keycode(arg);
	if (cur_node[2] == undefined && _dcmd_keybind_is_mouse_key(arg))
		cur_node[2] = "mouse";

	if (cur_node[0] == undefined) {
		cur_node[0] = keycode;
		continue;
	}

	cur_node = _dcmd_keybind_fill_node(cur_node, false);
	all_keys[key_index++] = cur_node;
	cur_node = array_create(3, undefined);
	cur_node[0] = keycode;
}

if (cur_node[0] != undefined) {
	cur_node = _dcmd_keybind_fill_node(cur_node, true);
	all_keys[key_index++] = cur_node;
}

all_keys[key_index] = undefined;
return (all_keys);
