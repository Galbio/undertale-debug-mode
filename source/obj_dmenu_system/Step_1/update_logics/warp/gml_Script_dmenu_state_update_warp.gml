dmenu_title = dstr("Room List", "Liste des salles");
dbuttons = darray(
	dmenu_makebt(dstr("Current Room", "Salle actuelle")),
	dmenu_makebt(dstr("Search", "Recherche"))
);

dmenu_set_bttype(dbuttons[1], "keyboard");

var room_substr = dkeyboard_texts[0];
if (dutils_reading_kb() || room_substr != "") {
	dbuttons[1].text = dstr("Contains: ", "Contient : ");
	dbuttons[1].data = string_length(dbuttons[1].text);
	dbuttons[1].text += room_substr;
}

var nb_rooms = darray_length(drooms);
for (var i = 0; i < nb_rooms; i++)
{
	var _room = drooms[i];
	var _room_name = _room[0];
	var _room_id = _room[1];

	if (room_substr != "" && !string_pos(room_substr, _room_name)) {
		continue;
	}
	
	var combined = _room_name;
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, _room_id));
}

dbutton_layout = 1;
dmenu_box = 1;
