if (variable_global_exists("debug_init"))
	exit;

global.debug_init = true;

global.dlang = "en";
global.dgodmode = 0;
global.fps_speed = 30;
global.dpause_dialog = 1;
global.dprint_errors = true;

global.dmode_map = ds_map_create();

global.dfight_opt_target_all = false;
dinit_commands();
dinit_keybinds();
instance_create(0, 0, obj_dkeyboard_system);

instance_create_depth(0, 0, dutils_get_debug_depth("dconsole"), obj_dconsole_system);
instance_create_depth(0, 0, dutils_get_debug_depth("dmenu"), obj_dmenu_system);
