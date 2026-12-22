var import_dir = "debug_save/import/";
var import_dir_len = string_length(import_dir);

if (!directory_exists(import_dir))
{
	directory_create(import_dir);
	scr_debug_print(dstr("Created 'import' folder. Place your folders/saves inside!", "Dossier 'import' créé. Placez y vos dossiers/sauvegardes !"));
	snd_play(snd_noise);
	exit;
}

var dirs_to_scan = darray(import_dir);
var files_to_import = darray();

while (darray_length(dirs_to_scan) > 0)
{
	var current_dir = darray_pop(dirs_to_scan);
	var f_name = file_find_first(current_dir + "*", 16);
	
	while (f_name != "")
	{
		if (f_name != "." && f_name != "..")
		{
			var full_path = current_dir + f_name;
			
			if (directory_exists(full_path))
				dirs_to_scan = darray_push(dirs_to_scan, full_path + "/");
			else
				files_to_import = darray_push(files_to_import, full_path);
		}
		
		f_name = file_find_next();
	}
	file_find_close();
}

var nb_files_to_import = darray_length(files_to_import);
if (nb_files_to_import == 0)
{
	scr_debug_print(dstr(
		"No files found to import",
		"Aucun fichier à importer trouvé"
	));
	exit;
}

var success_count = 0;

for (var f = 0; f < nb_files_to_import; f++)
{
	var fullpath = files_to_import[f];
	
	var filesuffix = string_copy(fullpath, import_dir_len, string_length(fullpath) - import_dir_len);
	var output_path = "debug_save/" + filesuffix;
	success_count += import_debug_save_file(import_dir, filesuffix, output_path);
}

if (directory_exists(import_dir))
	directory_destroy(import_dir);

scr_debug_print(string(success_count) + dstr(
	" files imported successfully!",
	" fichiers importés avec succès !"
));
snd_play(snd_shineselect);
