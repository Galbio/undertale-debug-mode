var path = argument0;
if (argument_count == 0)
	path = undefined;

var _path_content = dutils_read_file(path);
var _save = undefined;
if (_path_content != undefined) {
	_save = json_decode(_path_content);
}

var filename = filename_name(path);
var filepath = filename_path(path);

var res_json = instance_create(0, 0, obj_dsave_json);
res_json._path = path;
res_json.save_content = _dsaves_fetch_json_info(_save, "save_content", "");

res_json.SaveName = _dsaves_fetch_json_info(_save, "SaveName", dutils_remove_file_extension(filename));
res_json.Category = _dsaves_fetch_json_info(_save, "Category", filename_name(filepath));
res_json.Description = _dsaves_fetch_json_info(_save, "Description", "A save file");

return (res_json);
