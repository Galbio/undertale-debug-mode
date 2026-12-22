drooms_options.target_room = -1;
if (dvertical_index != 0)
	drooms_options.target_room = dbuttons[dvertical_index].data;

drooms_options.target_plot = global.plot;
dmenu_state = "warp_options";
