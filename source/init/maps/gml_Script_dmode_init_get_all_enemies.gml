for (var i = 0; i < 3; i++) {
	global.monstertype[i] = 0;
}

var _lower_bound = 1;
var _upper_bound = 256;

var enemy_lst = array_create(_upper_bound, false);
var res_lst = darray();


var anti_crash_instance = darray(obj_battlebg, obj_heart, obj_borderparent);


for (var _id = _lower_bound; _id <= _upper_bound; _id++)
{
	if (_id == 100 || _id == 101) {
		continue;
	}

	global.battlegroup = _id;
	global.monstertype[0] = 0;
	scr_battlegroup();

	for (var i = 0; i < darray_length(anti_crash_instance); i++) {
		var _obj = anti_crash_instance[i];
		if (!instance_exists(_obj))
			instance_create(0, 0, _obj);
	}

	for (var i = 0; i < 3; i++) {
		var monster_id = global.monstertype[i];
		if (monster_id == 0)
			break;

		var object_id = global.monsterinstance[i].object_index;
		instance_destroy(global.monsterinstance[i]);

		if (enemy_lst[monster_id] == true)
			continue;

		var name = scr_gettext("monstername_" + string(monster_id));
		
		res_lst = darray_push(res_lst, darray(monster_id, object_id, name));
		enemy_lst[monster_id] = true;
	}
}

for (var i = 0; i < 3; i++)
	global.monstertype[i] = 0;

with (obj_battlebg)
	instance_destroy();

for (var i = 0; i < darray_length(anti_crash_instance); i++) {
	instance_destroy(anti_crash_instance[i]);
}

return (res_lst);
