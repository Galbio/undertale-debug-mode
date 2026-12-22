dmenu_title = "Debug save";
dbuttons = darray(
	dmenu_makebt(dstr("New save", "Nouvelle sauvegarde"), -2),
	dmenu_makebt(dstr("Search", "Recherche"), -2)
);

dmenu_set_bttype(dbuttons[1], "keyboard");

var save_substr = dkeyboard_texts[0];
if (save_substr != "" || dutils_reading_kb())
{
	dbuttons[1].text = dstr("Contains: ", "Contient : ");
	dbuttons[1].data = string_length(dbuttons[1].text);
	dbuttons[1].text += save_substr;
}

var subs = darray();
var categories = darray();
var nb_debug_save = darray_length(debug_saves);
for (var i = 0; i < nb_debug_save; i++)
{
	var _save = debug_saves[i];

	var _cate_id = _dmenu_check_dsave_cate_id(_save.Category, categories);
	if (_cate_id == darray_length(subs))
		subs = darray_push(subs, darray());

	if (save_substr != "" && !string_pos(save_substr, _save.SaveName))
		continue;

	var save_bt = dmenu_makebt(_save.SaveName, _save);
	if (_save.Category == "")
		dbuttons = darray_push(dbuttons, save_bt);
	else
		subs[_cate_id] = darray_push(subs[_cate_id], save_bt)
}

var nb_base_bt = darray_length(dbuttons);
var nb_categories = darray_length(categories);
var _dbuttons_index = nb_base_bt;
for (var i = 0; i < nb_categories; i++) {
	if (!darray_length(subs[i]) || categories[i] == "")
		continue;

	dbuttons[_dbuttons_index] = dmenu_makebt(categories[i]);
	dmenu_create_category(_dbuttons_index++, subs[i]);
}
dmenu_box = 1;
dbutton_layout = 1;
