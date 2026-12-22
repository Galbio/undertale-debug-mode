var import_path = get_open_filename("Save files|*.save;filech*|All files|*.*", "");

if (import_path == "")
{
	scr_debug_print(dstr("Import cancelled", "Importation annulée"));
	exit;
}

import_debug_save_file("", import_path, "debug_save/" + filename_name(import_path));
scr_debug_print(dstr("Save file '", "Sauvegarde '") + file_only_name + dstr("' imported successfully!", "' importée avec succès !"));
snd_play(snd_shineselect);
