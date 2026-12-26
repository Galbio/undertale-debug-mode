var keybind = argument0;

var nb_keys = darray_length(keybind);
if (nb_keys == 0)
	return (false);

for (var i = 0; i < nb_keys; i++) {
	var node = keybind[i];

	var _key = node[0];
	var _method = node[1];
	var _control = node[2];

	var _pressed = false;
	if (_control == "keyboard" || _control == "key") {
		_pressed = _dkeybind_keyboard_pressed(_key, _method);
	}
	if (_control == "mouse") {
		_pressed = _dkeybind_mouse_pressed(_key, _method);
	}

	if (!_pressed)
		return (false);
}
return (true);
