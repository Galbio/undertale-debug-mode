dmenu_title = dstr("Debug Menu", "Menu Debug");

dmenu_state = "debug";
dmenu_parent_state = "";

dbuttons = darray();
dbuttons_2d = darray(
	darray(
		dmenu_makebt(dstr("Warps", "Sauts"), "warp"),
		dmenu_makebt(dstr("Items"), "give"),
		dmenu_makebt(dstr("Flags"), "flag_categories")
	),
	darray(
		dmenu_makebt(dstr("Debug save"), "debug_save"),
		dmenu_makebt(dstr("Fight"), "fight_menu"),
		dmenu_makebt(dstr("Globals"), "globals_changer")
	)
);

dmenu_box = 0;
dbutton_layout = 0;
