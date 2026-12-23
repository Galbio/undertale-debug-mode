var emap = ds_map_create();
var all_enemies = dmode_init_get_all_enemies();
var nb_enemies = darray_length(all_enemies);

ds_map_add(emap, "", all_enemies);
for (var i = 0; i < nb_enemies; i++) {
	var _enemy = all_enemies[i];
	var _enemy_name = _enemy[2];

	var key_name = dutils_normalize_id(_enemy_name) + ":" + string(_enemy[0]);
	ds_map_add(emap, key_name, _enemy);
}

return (emap);
