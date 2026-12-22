var access_list = dutils_get_global_access_list(argument0);
if (access_list == undefined)
	return ("");

var access_len = darray_length(access_list);

var global_name = access_list[0];
if (!variable_global_exists(global_name))
	return ("");

var glob_value = variable_global_get(global_name);
if (access_len == 1)
	return (string(glob_value));

for (var i = 1; i < access_len; i++) {
	var access_index_str = access_list[i];
	if (!dutils_isuint(access_index_str)) {
		scr_debug_print("Error: invalid number '" + access_index_str + "'");
		return (undefined);
	}

	var access_index = real(access_index_str);
	if (typeof(glob_value) != "array")
		return (dstr("(Not an array)", "(Pas un tableau)"));

	if (i == (access_len - 1))
		return (string(glob_value[access_index]));
	glob_value = glob_value[access_index];
}
return ("");
