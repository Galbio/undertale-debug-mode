// screw you gms2 and its parent gms1

var access_lst = argument0;
var access_lst_len = argument1;
var end_value = argument2;

access_lst = _dcmd_check_access_lst(access_lst, access_lst_len);
if (access_lst == undefined)
	return (1);

var glob_name = access_lst[0];
var glob_value = variable_global_get(glob_name);

var lst = access_lst;
if (access_lst_len == 1) {
	glob_value = end_value;
}
else if (access_lst_len == 2) {
	glob_value = darray_set(glob_value, lst[1], end_value);
}
else if (access_list_len == 3) {
	glob_value = darray_set(glob_value, lst[1], lst[2], end_value);
}
else if (access_list_len == 4) {
	glob_value = darray_set(glob_value, lst[1], lst[2], lst[3], end_value);
}
else if (access_list_len == 5) {
	glob_value = darray_set(glob_value, lst[1], lst[2], lst[3], lst[4], end_value);
}
else if (access_list_len == 6) {
	glob_value = darray_set(glob_value, lst[1], lst[2], lst[3], lst[4], lst[5], end_value);
}

variable_global_set(glob_name, glob_value);
return (0);
