dmenu_parent_state = "items";

dmenu_title = dstr("Item List", "Liste d'objets");
if (dmenu_state == "armors")
	dmenu_title = dstr("Armor List", "Liste d'armures");
else if (dmenu_state == "weapons")
	dmenu_title = dstr("Weapon List", "Liste d'armes");

dbuttons = darray(
	dmenu_makebt(dstr("Search", "Rechercher"))
);

dmenu_set_bttype(dbuttons[0], "keyboard");
var item_substr = dkeyboard_texts[0];
if (dutils_reading_kb() || item_substr != "") {
	dbuttons[0].text = dstr("Contains: ", "Contient : ");
	dbuttons[0].data = string_length(dbuttons[0].text);
	dbuttons[0].text += item_substr;
}
item_substr = string_lower(item_substr);


var item_lst = ds_map_find_value(global.item_id_map, dmenu_state);
var nb_item = darray_length(item_lst);
for (var i = 0; i < nb_item; i++)
{
	var item_node = item_lst[i];

	var item_id = item_node[0];
	var item_name = item_node[1];

	if (item_substr != "" && !string_pos(item_substr, string_lower(item_name))) {
		continue;
	}

	var combined = item_name;
	if (dmenu_state == "armors"  && global.armor == item_id ||
		dmenu_state == "weapons" && global.weapon == item_id)
		combined += dstr(" (Equiped)", " (Équipé)");
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, item_id));
}

dmenu_box = 2;
dbutton_layout = 1;
