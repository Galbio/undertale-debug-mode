var source_file = argument0;

var _route_suffix = "";
if (variable_global_exists("filechoice_route"))
	_route_suffix = string(global.filechoice_route);

var suggested_name = "filech" + string(global.chapter) + "_0" + _route_suffix;
var export_path = get_save_filename("Deltarune Save|*", suggested_name);

if (export_path == "")
{
	scr_debug_print(dstr("Export cancelled", "Exportation annulée"));
	exit;
}

var _save = dsaves_get_file_info(source_file);
dsave_export_savedata(_save, export_path)

scr_debug_print("'" + _save.SaveName + "' exporté avec succès !");
snd_play(snd_shineselect);
