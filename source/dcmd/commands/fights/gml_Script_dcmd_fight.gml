argc = argument0;
argv = argument1;
flags = argument2;

if (argc == 1)
	return (0);

enemy_lst = _dcmd_fight_fetch_enemies(argc, argv);	
if (enemy_lst == undefined)
	return (1);

ds_map_add(global.dmode_map, "dcmd_fight_enemies", enemy_lst);
_dcmd_start_battle_back(enemy_lst, flags);

dcs_api("deactivate_menu");
global.interact = 1;
return (0);
