if (btn_data == "cancel")
	dmenu_state = "warp";

else if (btn_data == "warp")
{
	new_room = drooms_options.target_room;
	
	var cmd = "warp " + string(new_room);
	cmd += " --plot=" + string(drooms_options.target_plot);

	global.interact = 0;
	dmenu_active = false;
	dconsole_exec(cmd);
}
