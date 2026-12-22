var _json = argument0;
var _field = argument1;
var default_value = argument2;

if (_json == undefined)
	return (default_value);

var _res_value = ds_map_find_value(_json, _field);
if (_res_value == undefined)
	return (default_value);

return (_res_value);
