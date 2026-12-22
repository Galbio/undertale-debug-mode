dvertical_index = 0;

dmenu_state = cur_btn.data;

if (dmenu_state == "warp")
	script_execute(dmenu_state_interact_init_warps);

else if (dmenu_state == "recruits")
	dhorizontal_page = 0;

else if (dmenu_state == "debug_save")
	script_execute(scr_get_debug_save_list);

else if (dmenu_state == "fight_menu")
	script_execute(dmenu_state_interact_init_fight_menu);
