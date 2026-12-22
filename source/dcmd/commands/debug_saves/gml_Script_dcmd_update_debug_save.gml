argc = argument0;
argv = argument1;
flags = argument2;

if (argc != 2)
	return (1);

var save_path = argv[1];
var update_key_lst = darray(
	darray("savename", "SaveName"),
	darray("description", "Description"),
	darray("category", "Category")
);

var update_lst = darray();
for (var i = 0; i < darray_length(update_key_lst); i++)
{
	var cur_key = update_key_lst[i];

	var target_flag = cur_key[0];
	var target_ini_key = cur_key[1];

	if (dcmd_flag_used(flags, target_flag))
		update_lst = darray_push(update_lst, darray(target_ini_key, dcmd_get_flag(flags, target_flag)));
}

scr_debug_save_modify_info(save_path, update_lst);
return (0);
