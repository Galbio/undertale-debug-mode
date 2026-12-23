var _id = cur_btn.data;

if (_id == "fight") {
	var cmd = "fight";
	for (var i = 0; i < dfight_menu.nb_enemies; i++) {
		cmd += ' "' + string(darray_get(dfight_menu.enemies[i], 0)) + '"';
	}

	script_execute(dmenu_reset_menu);
	dconsole_exec(cmd);
	exit;
}

if (_id == "enemy_list") {
	if (dfight_menu.nb_enemies == 0) {
		snd_play(snd_yeah);
		exit;
	}
	dfight_menu.selected_enemy = dhorizontal_index;
	dmenu_state = "modify_enemy";
	exit;
}

if (_id == "add_enemy") {
	dfight_menu.selected_enemy = -1;
	dmenu_state = "add_enemy";
	exit;
}
