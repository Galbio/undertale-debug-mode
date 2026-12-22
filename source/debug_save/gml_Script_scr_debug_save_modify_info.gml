var _file = argument0;
var update_lst = argument1;

if (!file_exists(_file))
{
	scr_debug_print(dstr(
		"Error: Save file not found on disk.",
		"Erreur : Fichier de sauvegarde introuvable"
	));
	return "";
}

var _json = dsaves_get_file_info(_file);

for (var i = 0; i < darray_length(update_lst); i++)
{
	var ini = update_lst[i];
	var ini_key = ini[0];
	var ini_value = ini[1];

	variable_instance_set(_json, ini_key, init_value);
	scr_debug_print(
		dstr("Updated ", "Mise à jour de ") + ini_key +
		dstr(" to: ", " à : ") + string(ini_value)
	);
}

dutils_write_file(_file, dsave_to_string(_json));
snd_play(snd_save);

instance_destroy(_json);
