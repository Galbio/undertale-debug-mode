var argc = argument0;
var argv = argument1;
var flags = argument2;

if (argc == 1)
	return (1);

var json_file = argv[1];
if (!file_exists(json_file))
	return (1);

var json = json_decode(dutils_read_file(json_file));
if (json == undefined) {
	scr_derror_print("Error, malformated json '" + json_file + "'");
	return (1);
}

var _key = ds_map_find_first(json);
while (_key != undefined) {
	var keynode_lst = ds_map_find_value(json, _key);
	var nb_keys = ds_list_size(keynode_lst);

	var argv_str = "";
	for (var i = 0; i < nb_keys; i++) {
		argv_str += _dcmd_keybind_get_json_keynode(
			ds_list_find_value(keynode_lst, i)
		);
	}

	var cmd = "keybind_add --nosave " + _key + " " + argv_str;
	dconsole_exec(cmd);
	_key = ds_map_find_next(json, _key);
}
return (0);
