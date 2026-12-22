var fullpath = argument0;

var folder_path = filename_dir(fullpath);
var folder_name = filename_name(folder_path);
folder_path += "/";

if (folder_name == "debug_save")
	exit;

var is_empty = true;
var file = file_find_first(folder_path + "*", 16);

while (file != "")
{
	if (file != "." && file != "..")
	{
		is_empty = false;
		break;
	}
	
	file = file_find_next();
}

file_find_close();

if (is_empty && directory_exists(folder_path))
	directory_destroy(folder_path);
