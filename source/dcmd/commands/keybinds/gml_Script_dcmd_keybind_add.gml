var argc = argument0;
var argv = argument1;
var flags = argument2;

if (argc <= 2)
	return (1);

var keybind_id = argv[1];
var keybind_data = _dcmd_keybind_parse_keys(argc, argv);
var context = "all";

if (dcmd_fused(flags, "context"))
	context = dcmd_get_flag(flags, "context");

var map = global.dmode_keybinds;
var all_keybinds = ds_map_find_value(map, "all");
var map_value = darray(keybind_id, keybind_data, context);

var nb_keybinds = darray_length(all_keybinds);
if (!ds_map_exists(map, keybind_id))
{
	all_keybinds[nb_keybinds++] = map_value;
	all_keybinds[nb_keybinds] = undefined;
}
else
{
	for (var i = 0; i < nb_keybinds; i++) {
		var keybind = all_keybinds[i];

		if (keybind[0] != keybind_id)
			continue;

		keybind[1] = keybind_data;
		all_keybinds[i] = keybind;
		break;
	}
}

ds_map_set(map, "all", all_keybinds);
ds_map_set(map, keybind_id, 0);

if (!dcmd_fused(flags, "nosave")) {
	scr_debug_print("Saving...");
	dconsole_exec("keybind_save");
}

return (0);
