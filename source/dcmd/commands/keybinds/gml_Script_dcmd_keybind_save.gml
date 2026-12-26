var argc = argument0;
var argv = argument1;
var flags = argument2;

var filename = "dmode_keys.json";

if (argc == 2) {
	var _try_name = argv[1];
	if (directory_exists(_try_name))
		filename = _try_name + "/" + filename;
	else
		filename = _try_name;
}


var keybinds = ds_map_find_value(global.dmode_keybinds, "all");
var nb_keybinds = darray_length(keybinds);

var newline = string_hash_to_newline("#");
var file_output = "{" + newline;
var indent = 1;
for (var i = 0; i < nb_keybinds; i++) {
	var keybind = keybinds[i];

	var k_id = keybind[0];
	var keys = keybind[1];

	file_output += _dcmd_kb_apply_ind(indent);
	file_output += '"' + k_id + '": [' + newline;

	indent++;
	var nb_keys = darray_length(keys);
	for (var j = 0; j < nb_keys; j++) {
		var keynode = keys[j];
		file_output += _dcmd_kb_apply_ind(indent);
		file_output += "[ ";

		file_output += _dcmd_kb_get_keystr(keynode[0]) + ", ";
		file_output += '"' + string(keynode[1]) + '", ';
		file_output += '"' + string(keynode[2]) + '"';

		file_output += " ]";
		if (j != (nb_keys - 1))
			file_output += ",";
		file_output += newline;
	}
	indent--;

	file_output += _dcmd_kb_apply_ind(indent);
	file_output += "]";
	if (i != (nb_keybinds - 1))
		file_output += ",";
	file_output += newline;
}
file_output += "}";

dutils_write_file(filename, file_output);
return (0);
