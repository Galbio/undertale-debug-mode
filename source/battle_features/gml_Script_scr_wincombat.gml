scr_turn_skip();

instance_destroy(OBJ_WRITER);

var _kill = defarg(argument0, false, 0, argument_count);
if (_kill) {
	var _dmg = 9999;
	global.damage = _dmg;
}

for (var i = 0; i < 3; i++) {
	if (global.monster[i] == 0)
		continue;

	var monster = global.monsterinstance[i];
	if (_kill) {
		global.monsterhp[i] = -1;
		monster.takedamage = _dmg;
		monster.shudder = 8;
		monster.alarm[3] = 5;
	}
	else {
		monster.mercymod = 9999;
		instance_destroy(monster);
	}
}

if (!_kill) {
	global.myfight = 4;
	global.mercyuse = 0;
}
else {
	global.bmenuno = 1
	global.myfight = 1;
	obj_heart.x = -200;
	obj_heart.x = 278;
}

caster_free(global.batmusic);
control_clear(0);
