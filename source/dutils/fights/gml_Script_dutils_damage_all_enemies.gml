var _my_target = defarg(argument0, undefined, 0, argument_count);
for (var i = 0; i < 3; i++) {
	if (global.monster[i] == 0)
		continue;

	var monster = global.monsterinstance[i];
	global.hurtanim[i] = 1;
	monster.takedamage = global.damage;;
}
