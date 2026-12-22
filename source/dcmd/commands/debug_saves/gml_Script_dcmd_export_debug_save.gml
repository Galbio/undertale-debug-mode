argc = argument0;
argv = argument1;
flags = argument2;

if (argc != 2)
	return (1);

var source_file = argv[1];
if (!file_exists(source_file))
{
	scr_debug_print(dstr("Error: Base save file not found", "Erreur : Fichier de sauvegarde de base introuvable"));
	snd_play(snd_shock);
	return (1);
}

var export_mode = "normal";
if (dcmd_flag_used(flags, "mode"))
	export_mode = dcmd_get_flag(flags, "mode");


if (export_mode == "normal")
	_dcmd_export_normal(source_file);

else if (export_mode == "debug")
	_dcmd_export_debug(source_file);

else
{
	scr_debug_print(dstr("Error: unrecognized export format", "Erreur : format d'export inconnu"));
	snd_play(snd_shock);
	return (1);
}
return (0);
