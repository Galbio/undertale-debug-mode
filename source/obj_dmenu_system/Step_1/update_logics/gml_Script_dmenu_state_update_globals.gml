dmenu_title = dstr("Global changer", "Changeur de global");
dbuttons = darray();

dmenu_box = 1;
dbutton_layout = 1;
reading_custom = dvertical_index == 0 && dutils_reading_kb();

set_derror_print(false);
var nb_option = darray_length(dglobal_changer_options);
for (var i = 0; i < nb_option; i++)
{
	var _cur_glob_node = dglobal_changer_options[i];

	var name = _cur_glob_node[0];
	var limit = _cur_glob_node[1];
	var display_name = _cur_glob_node[2];
	
	var text = display_name;
	var global_value = "";

	var _keyboard_textstart = -1;
	if (i == 0 && reading_custom) {
		name = dkeyboard_texts[0];
		text = "global." + name;
		if (dhorizontal_index == 0)
			_keyboard_textstart = string_length("global.");
	}

	else if (i > 0 && limit != -1) {
		var bt_index = 0;
		if (i == dvertical_index)
			bt_index = dhorizontal_index;

		var _add = "[" + string(bt_index) + "]";
		name += _add;
		display_name += _add;
		text = display_name;
	}


	if (i > 0 || reading_custom)
	{
		global_value = _dcmd_get_global_string(name);
		if (global_value == undefined)
			global_value = "";
	}

	if (dutils_reading_kb() && i == dvertical_index)
	{
		var _keyboard_text = dkeyboard_texts[reading_custom];
		if (_keyboard_text != "" || i > 0)
			global_value = _keyboard_text;
	}
	
	text += " = |";
	if (_keyboard_textstart == -1)
		_keyboard_textstart = string_length(text);
	text += string(global_value) + "|";

	var btlimit = darray(0, 0);
	if (limit != -1)
		btlimit = darray(0, limit - 1);

	dbuttons = darray_push(dbuttons, dmenu_makebt(text, _keyboard_textstart, btlimit));
	dmenu_set_bttype(dbuttons[i], "keyboard");
}
set_derror_print(true);
