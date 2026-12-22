var source_file = argument0;
var filename = filename_name(source_file);
var export_path = get_save_filename("Debug save (*.save)|*.save", filename);

if (file_exists(export_path))
	file_delete(export_path);

file_copy(source_file, export_path);
scr_debug_print(dstr("Exported custom .save successfully!", "Fichier .save exporté avec succès !"));
snd_play(snd_shineselect);
