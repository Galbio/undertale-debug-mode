var state = defarg(argument0, dmenu_state, 0, argument_count);
dmenu_state = state;

selected_name = "";
if (dbutton_layout == 0 || dbutton_layout == 3)
{
	var _cur_row = dbuttons_2d[dvertical_index];
	var safe_h_index = min(dhorizontal_index, darray_length(_cur_row) - 1);
	selected_name = string(_cur_row[safe_h_index]);
}
else
{
	selected_name = string(dbuttons[dvertical_index].text);
}

switch (state)
{
	// Main menu
	case "debug":
		script_execute(dmenu_state_interact_main_menu);
		break;
	

	// Debug Saves
	case "debug_save":
		script_execute(dmenu_state_interact_dsave_main_menu);
		break;
	
	case "debug_save_options":
		script_execute(dmenu_state_interact_dsave_load_menu);
		break;
	
	case "dsave_edit_name":
	case "dsave_edit_desc":
	case "dsave_edit_cat":
		script_execute(dmenu_state_interact_dsave_update_metadata_confirm);
		break;
	
	case "new_debug_save":
		script_execute(dmenu_state_interact_new_dsave);
		break;
	


	// Warp
	case "warp":
		script_execute(dmenu_state_interact_warp_setup);
		break;
	
	case "warp_options":
		script_execute(dmenu_state_interact_warp);
		break;
	


	// Items
	case "give":
		script_execute(dmenu_state_interact_set_itemgiver_type);
		break;
	
	case "items":
	case "armors":
	case "weapons":
		script_execute(dmenu_state_interact_setup_givertab);
		break;
	
	case "givertab":
		script_execute(dmenu_state_interact_givertab);
		break;
	


	// Flags
	case "flag_categories":
		script_execute(dmenu_state_interact_flag_categories);
		break;
	
	case "flag_misc":
		script_execute(dmenu_state_interact_flags);
		break;
	


	// Fight menu
	case "fight_menu":
		script_execute(dmenu_state_interact_fight_menu);
		break;

	case "add_enemy":
		script_execute(dmenu_state_interact_add_enemy);
		break;

	case "modify_enemy":
		script_execute(dmenu_state_interact_modify_enemy);
		break;



	// Other
	case "globals_changer":
		script_execute(dmenu_state_interact_globals);
		break;
	
	default:
		snd_play(snd_yeah);
		scr_debug_print(dstr("Invalid selection!", "Sélection invalide !"));
}
