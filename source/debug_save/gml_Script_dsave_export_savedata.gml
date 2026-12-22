var dsave_path = argument0;
var output_path = argument1;

if (argument_count == 0)
	output_path = ".temp";

if (!file_exists(dsave_path))
	exit;

var _content = json_decode(dutils_read_file(dsave_path));
dutils_write_file(output_path, ds_map_find_value(_content, "save_file"));
ds_map_clear(_content);
