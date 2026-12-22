argc = argument0;
argv = argument1;
flags = argument2;

if (argc == 1)
	return (0);

var global_str = argv[1];
var end_value = undefined;
var update_global = (argc == 3);
if (update_global)
	end_value = dutils_parse_strvar(argv[argc - 1]);

var access_list = dutils_get_global_access_list(argv[1]);
if (access_list == undefined)
	return (1);

var access_list_len = darray_length(access_list);
var global_name = access_list[0];

var res = _dcmd_set_global(access_list, access_list_len, end_value);
return (res);
