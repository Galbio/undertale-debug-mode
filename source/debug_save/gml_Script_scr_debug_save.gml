var save_path = argument0;
var _newsave = dsaves_get_file_info(save_path);

var _old_filechoice = global.filechoice;
global.filechoice = 999;
scr_saveprocess();
var raw_file_path = "file" + string(global.filechoice);
global.filechoice = _old_filechoice;

if (!file_exists(raw_file_path)) {
	scr_debug_print("Error, '" + raw_file_path + "' doesn't exist");
	exit;
}   

var save_content = dutils_read_file(raw_file_path);
file_delete(raw_file_path);

_newsave.save_content = save_content;
dutils_write_file(save_path, dsave_to_string(_newsave));
instance_destroy(_newsave);
