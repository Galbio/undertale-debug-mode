var target_all = defarg(argument0, global.dfight_opt_target_all, 0, argument_count);

if (target_all) {
	dutils_damage_all_enemies();
}
else {
	dutils_damage_all_enemies(global.mytarget);
}
