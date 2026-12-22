if (!keyboard_check_pressed(ord("I")))
	exit;

script_execute(scr_debug_save_scan_imports);
script_execute(scr_get_debug_save_list);
script_execute(dmenu_set_reindex, true);
