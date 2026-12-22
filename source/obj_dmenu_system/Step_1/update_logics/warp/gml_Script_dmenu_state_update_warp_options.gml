dmenu_title = dstr("Warp Options", "Options du saut");
dbuttons = darray(
		dmenu_makebt(dstr("Cancel", "Annuler"), "cancel"),
		dmenu_makebt(dstr("Plot Value: ", "Valeur de plot : "), "plot")
);

var plot_string = dkeyboard_texts[0];
dbuttons[1].data = string_length(dbuttons[1].text);
dbuttons[1].text += dutils_reading_kb() ? plot_string : string(drooms_options.target_plot);
dmenu_set_bttype(dbuttons[1], "keyboard");

dbuttons = darray_push(dbuttons, dmenu_makebt(dstr("Warp", "Sauter"), "warp"));
