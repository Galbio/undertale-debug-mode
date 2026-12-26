var map = global.dmode_keybinds;
var all_keybinds = ds_map_find_value(map, "all");
var nb_keybinds = darray_length(all_keybinds);

var longest_keybind_len = -1;
var pressed_keybinds = darray();
var nb_pressed = 0;

for (var i = 0; i < nb_keybinds; i++) {
	var keybind = all_keybinds[i];

	var keybind_id = keybind[0];
	var key_nodes = keybind[1];

	ds_map_set(map, keybind_id, 0);
	var _pressed = _dkeybind_simple_pressed(key_nodes);
	if (!_pressed)
		continue;

	var nb_keys = darray_length(key_nodes);
	if (nb_keys == 0) // just in case
		continue;

	if (nb_keys >= longest_keybind_len) {
		pressed_keybinds[nb_pressed++] = darray(keybind_id, nb_keys);
		longest_keybind_len = nb_keys;
	}
}

for (var i = 0; i < nb_pressed; i++) {
	var keybind = pressed_keybinds[i];

	var keybind_id = keybind[0];
		var nb_keys = keybind[1];

		if (nb_keys >= longest_keybind_len)
			ds_map_set(map, keybind_id, 1);
	}
