var base_dir = "debug_save/";

instance_destroy(obj_dsave_json);

var dirs_to_scan = darray(base_dir);
var files_to_read = darray();

while (darray_length(dirs_to_scan) > 0)
{
	var current_dir = darray_get(dirs_to_scan, -1);
	dirs_to_scan = darray_resize(dirs_to_scan, -1);

	var f_name = file_find_first(current_dir + "*", 16);
	
	while (f_name != "")
	{
		if (f_name != "." && f_name != "..")
		{
			var full_path = current_dir + f_name;
			
			if (directory_exists(full_path))
				dirs_to_scan = darray_push(dirs_to_scan, full_path + "/");
			else if (dutils_strend_with(string_lower(f_name), ".save"))
				files_to_read = darray_push(files_to_read, full_path);
		}
		
		f_name = file_find_next();
	}
	
	file_find_close();
}

var nb_files = darray_length(files_to_read);
var unsorted_saves = darray_create(nb_files);
for (var i = 0; i < nb_files; i++)
{
	unsorted_saves[i] = dsaves_get_file_info(files_to_read[i]);
}

debug_saves = darray_sort(unsorted_saves, dsave_sort_saves);
return (debug_saves);
