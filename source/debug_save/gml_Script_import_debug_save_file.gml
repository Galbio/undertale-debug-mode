var fileprefix = argument0;
var filesuffix = argument1;
var output_path = argument2;


var target_path = fileprefix + "/" + filesuffix;
var file_content = dutils_read_file(target_path);

if (dutils_strend_with(target_path, ".save"))
{
	dutils_copy_file(target_path, output_path);
	return (1);
}

var _newsave = instance_create(0, 0, obj_dsave_json);
_newsave.save_content = file_content;

var path_parts = dutils_string_split(filesuffix, "/");
var p_len = darray_length(path_parts);

var ext_cat = "Imported";
if (p_len >= 3)
{
	ext_name = path_parts[p_len - 2];
	ext_cat = path_parts[p_len - 3];
}
else
{
	ext_name = path_parts[0];
}

_newsave.SaveName = ext_name;
_newsave.Category = ext_cat;
_newsave.Description = "Raw save imported from folder structure.";

var base_dir = "debug_save/";
if (!directory_exists(base_dir))
	directory_create(base_dir);

var cat_dir = base_dir + ext_cat;
if (!directory_exists(cat_dir))
	directory_create(cat_dir);

var new_file_path = cat_dir + "/" + ext_name + ".save";
dutils_write_file(new_file_path, dsave_to_string(_newsave));
instance_destroy(_newsave);

return (1);
