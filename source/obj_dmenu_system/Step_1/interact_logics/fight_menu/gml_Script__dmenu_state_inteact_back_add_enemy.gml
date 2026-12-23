var _enemy = argument0;
var _new_id = argument1;

if (_new_id == -1) {
	_new_id = dfight_menu.nb_enemies++;
	dfight_menu.selected_enemy = _new_id;
}

dfight_menu.enemies[_new_id] = _enemy;
dfight_menu.enemies[dfight_menu.nb_enemies] = undefined;
