dmenu_title = dstr("Item Type", "Type d'items");
dbuttons_2d = darray(
	darray(
		dmenu_makebt(dstr("Items", "Objets"), "items"),
		dmenu_makebt(dstr("Armors", "Armures"), "armors"),
		dmenu_makebt(dstr("Weapons", "Armes"), "weapons"),
		dmenu_makebt(dstr("Key Items", "Obj Clés"), "keyitems")
	)
);
dmenu_box = 0;
dbutton_layout = 0;
