var dsave_path = argument0;
var output_path = defarg(argument1, ".temp", 1, argument_count);

if (!file_exists(dsave_path))
	exit;

var _content = json_decode(dutils_read_file(dsave_path));
dutils_write_file(output_path, ds_map_find_value(_content, "save_content"));
ds_map_clear(_content);
