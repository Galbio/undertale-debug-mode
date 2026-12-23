var enemy_name = string_lower(argument0);
var enemy_id = 0;

var enemy_map = global.enemies_id_map;
var looking_id = false;

if (dutils_isuint(enemy_name)) {
	enemy_id = real(enemy_name);
	looking_id = true;
}

var size = ds_map_size(enemy_map);
var _temp_key = ds_map_find_first(enemy_map);
for (var i = 0; i < size; i++)
{
	if (_temp_key == "") {
		_temp_key = ds_map_find_next(enemy_map, _temp_key);
		continue;
	}

	var _try_enemy = ds_map_find_value(enemy_map, _temp_key)

	if (looking_id && _try_enemy[0] == enemy_id)
		return (_try_enemy);

	if (!looking_id && string_lower(_try_enemy[2]) == enemy_name)
		return (_try_enemy);

	_temp_key = ds_map_find_next(enemy_map, _temp_key);
} 

if (looking_id)
	scr_derror_print("Error, no enemy found with ID " + string(enemy_id));
else
	scr_derror_print("Error, no enemy found with name " + string(enemy_name));
return (undefined);
