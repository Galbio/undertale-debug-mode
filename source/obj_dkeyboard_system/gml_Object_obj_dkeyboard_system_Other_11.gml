for (var i = 0; i < nb_special_keys; i++) {
	var key = special_keys[i];
	if (!keyboard_check_pressed(key))
		continue;

	pressed_key = key;
	exit;
}

if (pressing_special) {
	if (keyboard_check(current_key)) {
		pressed_key = current_key;
		exit;
	}
}

var keyboard_strlen = string_length(keyboard_string);
if (keyboard_strlen == 0) {
	exit;
}

var newchar = ord(string_char_at(keyboard_string, 1));
pressed_key = newchar
