var state = defarg(argument0, dmenu_state, 0, argument_count);
dmenu_state = state;

var nb_button = darray_length(dbuttons);
for (var i = 0; i < nb_button; i++) {
	instance_destroy(dbuttons[i]);
}

var nb_row = darray_length(dbuttons_2d);
for (var i = 0; i < nb_row; i++) {
	var nb_column = darray_length(dbuttons_2d[i]);

	for (var j = 0; j < nb_column; j++)
		instance_destroy(darray_get(dbuttons_2d, i, j));
}

dmenu_parent_state = "";
dcategories_holder = darray();
switch (state)
{
	// Main menu
	case "debug":
		script_execute(dmenu_state_update_main_menu);
		break;



	// Debug Saves
	case "debug_save":
		script_execute(dmenu_state_update_dsave_main_menu);
		break;
	
	case "debug_save_options":
		script_execute(dmenu_state_update_dsave_load);
		break;
	
	case "dsave_edit_name":
	case "dsave_edit_desc":
	case "dsave_edit_cat":
		script_execute(dmenu_state_update_dsave_metadata);
		break;
	
	case "new_debug_save":
		script_execute(dmenu_state_update_dsave_new_save);
		break;
	


	// Warp
	case "warp":
		script_execute(dmenu_state_update_warp);
		break;
	
	case "warp_options":
		script_execute(dmenu_state_update_warp_options);
		break;
	


	// Items
	case "give":
		script_execute(dmenu_state_update_items_main_menu);
		break;
	
	case "items":
	case "armors":
	case "weapons":
		script_execute(dmenu_state_update_items);
		break;
	
	case "givertab":
		script_execute(dmenu_state_update_givertab);
		break;
	


	// Flags
	case "flag_categories":
		script_execute(dmenu_state_update_flag_categories);
		break;
	
	case "flag_misc":
		script_execute(dmenu_state_update_flag);
		break;



	// Fight menu
	case "fight_menu":
		script_execute(dmenu_state_update_fight_menu);
		break;
	
	case "add_enemy":
		script_execute(dmenu_state_update_add_enemy);
		break;
	
	case "modify_enemy":
		script_execute(dmenu_state_update_modify_enemy);
		break;



	// Misc
	case "globals_changer":
		script_execute(dmenu_state_update_globals);
		break;
	
	default:
		dbuttons = darray();
		dmenu_box = 0;
		dbutton_layout = 0;
}

script_execute(dmenu_add_categories);
