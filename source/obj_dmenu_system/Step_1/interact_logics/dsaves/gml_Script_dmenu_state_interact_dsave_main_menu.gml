if (dvertical_index == 0)
{
	dmenu_state = "new_debug_save";
	exit;
}

var _save = dbuttons[dvertical_index].data;
dload_options.target_path = _save._path;
dload_options.target_name = _save.SaveName;
dload_options.target_section = _save.Category;

dmenu_state = "debug_save_options";
