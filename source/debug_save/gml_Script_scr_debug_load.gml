var file = string(argument0);

if (dutils_strend_with(file, ".save")) {
	var output_file = ".temp";
	dsave_export_savedata(file, output_file);
	file = output_file;
}

var option_flags = darray();
var nb_cached_options = darray_length(option_flags);
var cache_option_flags = darray();
for (var i = 0; i < nb_cached_options; i++)
{
	_cur_flag = option_flags[i];
	cache_option_flags[_cur_flag] = global.flag[_cur_flag];
}

scr_load(file);

for (var i = 0; i < nb_cached_options; i++)
{
	_cur_flag = option_flags[i];
	global.flag[_cur_flag] = cache_option_flags[_cur_flag];
}
