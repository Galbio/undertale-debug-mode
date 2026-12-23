var enemy_lst = argument0;
var flags = argument1;

global.battlegroup = -1;
//global.battlegroup = 42;

global.msc = 0;
global.battlelv = 0;
global.actfirst = 0;
global.extraintro = 0;

instance_create(0, 0, obj_battler);

if (dcmd_flag_used(flags, "hit-all"))
	global.dfight_opt_target_all = true;

if (dcmd_flag_used(flags, "music")) {
	global.batmusic = dcmd_get_flag(flags, "music");
}
else {
	global.batmusic = _dcmd_fight_set_music(enemy_lst);
}
