var flags = argument0;
var enc_id = defarg(argument1, -1, 1, argument_count);

global.battlegroup = enc_id;

global.msg[0] = "* Oh non des ennemis !";

global.msc = 0;
global.battlelv = 0;
global.actfirst = 0;
global.extraintro = 0;

if (dcmd_flag_used(flags, "hit-all"))
	global.dfight_opt_target_all = true;
