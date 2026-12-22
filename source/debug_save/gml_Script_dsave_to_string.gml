var save = argument0;
var pretty = defarg(argument1, false, 1, argument_count);

var _map = ds_map_create();
var _save_fields = darray(
	"save_content",
	"SaveName",
	"Category",
	"Description"
);
var nb_fields = darray_length(_save_fields);

for (var i = 0; i < nb_fields; i++) {
	var _key = _save_fields[i];
	var _value = variable_instance_get(save, _key);

	ds_map_add(_map, _key, _value);
}

var str = json_encode(_map, pretty);
ds_map_destroy(_map);

return (str);
