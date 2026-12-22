dmenu_title = dstr("Add how many to inventory?", "Ajouter combien à l'inventaire ?");

dhorizontal_index = 1;
if (dgiver_infos.storage_space == 0)
	dhorizontal_index = 0;

scr_debug_print("[" + string(-dgiver_infos.owned_amt) + ", " + string(dgiver_infos.storage_space) + "]");
dbuttons = darray(
	dmenu_makebt("", -1, darray(-dgiver_infos.owned_amt, dgiver_infos.storage_space))
);

dmenu_box = 0;
dbutton_layout = 2;
