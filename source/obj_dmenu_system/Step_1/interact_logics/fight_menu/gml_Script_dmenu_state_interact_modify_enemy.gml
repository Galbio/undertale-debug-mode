var _id = cur_btn.data;
var _selected_enemy_x = dfight_menu.selected_enemy;
var _base_enemy = dfight_menu.enemies[_selected_enemy_x];

if (_id == "dup_enemy") {
	script_execute(_dmenu_state_inteact_back_add_enemy, _base_enemy, -1);
}

else if (_id == "change_enemy") {
	dmenu_state = "add_enemy";
}

else if (_id == "remove_enemy") {
	dfight_menu.enemies = darray_delete(dfight_menu.enemies, _selected_enemy_x, 1);
	if (_selected_enemy_x != 0)
		dfight_menu.selected_enemy--;
	dfight_menu.nb_enemies--;
}

script_execute(dpop_history);
