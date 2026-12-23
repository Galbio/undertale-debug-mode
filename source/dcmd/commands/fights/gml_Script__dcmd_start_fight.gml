instance_destroy(obj_monsterparent);
var enemy_lst = ds_map_find_value(global.dmode_map, "dcmd_fight_enemies");
nb_enemies = darray_length(enemy_lst);

global.turn = 0;
for (var i = 0; i < 4; i++) {
	global.monster[i] = 0;
}

var _create_x = 16;
if (nb_enemies == 1)
	_create_x = 270;
else if (nb_enemies == 2)
	_create_x = 114;

var _create_y = 110;
for (var myself = 0; myself < nb_enemies; myself++) {
	var _cur_enemy = enemy_lst[myself];
	var _enemy_id = _cur_enemy[0];
	var _enemy_obj = _cur_enemy[1];

	global.monstertype[myself] = _enemy_id;

	var _inst = instance_create(_create_x, _create_y, _enemy_obj);
	global.monsterinstance[myself] = _inst;
	_create_x += 200;
}

global.msg[0] = "* Oh non des ennemis !";
if (global.batmusic == undefined) {
	global.batmusic = caster_load("music/battle" + string(irandom(1) + 1) + ".ogg");
}

if (global.batmusic == mus_zz_megalovania)
	exit;

caster_loop(global.batmusic, 0.75, 1);
