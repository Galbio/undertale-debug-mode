if (btn_data == "save")
	script_execute(dmenu_state_interact_dsave_save);

else if (btn_data == "load")
	script_execute(dmenu_state_interact_dsave_load);

else if (btn_data == "delete")
	script_execute(dmenu_state_interact_dsave_delete);

else if (btn_data == "export_debug")
	script_execute(dmenu_state_interact_dsave_export_dsave);

else if (btn_data == "export_vanilla")
	script_execute(dmenu_state_interact_dsave_export_normal);

else
	script_execute(dmenu_state_interact_dsave_update_metadata);
