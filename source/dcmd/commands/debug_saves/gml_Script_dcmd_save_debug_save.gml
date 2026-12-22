argc = argument0;
argv = argument1;
flags = argument2;

if (argc > 2)
	return (1);

var target_name = "Untitled";
var base_folder = "debug_save/";
if (argc == 2)
	target_name = argv[1];

target_name = format_dsave_name(target_name);

scr_debug_save(target_name);
scr_debug_print(dstr("Save created: ", "Sauvegarde créée : ") + target_name);
snd_play(snd_save);                                                              
