argc = argument0;
argv = argument1;
flags = argument2;

if (dcmd_flag_used(flags, "enc")) {
	var _encid = dcmd_get_flag(flags, "enc");
	scr_debug_print("cool, id = " + string(_encid));
	if (_encid == "" || !dutils_isuint(_encid)) {
		scr_derror_print("Error, invalid encounter flag");
		return (1);
	}
	_dcmd_setup_battle_back(flags, real(_encid));
	return (_dcmd_fight_success_return());
}

if (argc == 1)
	return (0);

enemy_lst = _dcmd_fight_fetch_enemies(argc, argv);	
if (enemy_lst == undefined)
	return (1);

var enemy_lst_key = "dcmd_fight_enemies";
if (ds_map_exists(global.dmode_map, enemy_lst_key))
	ds_map_delete(global.dmode_map, enemy_lst_key)

ds_map_add(global.dmode_map, enemy_lst_key, enemy_lst);
_dcmd_setup_battle_back(flags);

if (dcmd_flag_used(flags, "music")) {
	global.batmusic = dcmd_get_flag(flags, "music");
}
else {
	global.batmusic = _dcmd_fight_set_music(enemy_lst);
}

return (_dcmd_fight_success_return());
