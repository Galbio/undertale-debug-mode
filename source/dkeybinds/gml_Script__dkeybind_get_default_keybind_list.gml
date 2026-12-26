var keybind_lst = darray(
	darray(
		"toggle_dmode", "f10"
	),
	darray(
		"toggle_dmenu", "D"
	),
	darray(
		"toggle_dconsole", "f5"
	),
	darray(,
		"toggle_godmode", "G"
	),
	darray(
		"toggle_noclip", "mouse_right held", "gameplay"
	),


	darray(
		"load_save", "L"
	),
	darray(
		"save_game", "S", "gameplay"
	),
	darray(
		"heal_team", "H", "gameplay"
	),

	darray(
		"reload_room", "R"
	),
	darray(
		"restart_game", "backspace R"
	),
	darray(
		"goto_next_room", "insert", "gameplay"
	),
	darray(
		"goto_prev_room", "delete", "gameplay"
	),

	darray(
		"toggle_fps", "O"
	),
	darray(
		"toggle_1fps", "P", "gameplay"
	),
	darray(
		"toggle_fastfps", "192"
	),
	darray(
		"mute_game", "M"
	),
	darray(
		"restart_audio", "shift M", "gameplay"
	),

	darray(
		"escape_battle", "E", "gameplay"
	),
	darray(
		"skip_turn", "V", "gameplay"
	),
	darray(
		"end_fight", "W", "gameplay"
	),
	darray(
		"end_fight_kill", "shift W", "gameplay"
	),
	darray(
		"pause_dialogues", "alt P"
	),

	darray(
		"skip_device_contact", "backspace", "gameplay"
	)
);

return (keybind_lst);
