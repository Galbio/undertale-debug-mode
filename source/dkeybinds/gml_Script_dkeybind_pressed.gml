var keybind_id = argument0;

if (dutils_reading_kb())
	return (false);

var pressed = ds_map_find_value(global.dmode_keybinds, keybind_id);
if (pressed == 1 || pressed == true)
	return (true);
return (false);
