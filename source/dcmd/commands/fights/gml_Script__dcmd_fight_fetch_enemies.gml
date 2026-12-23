var argc = argument0;
var argv = argument1;

var res_lst = darray();
for (var i = 1; i < argc; i++) {
	var _new_enemy = _dcmd_fight_fetch_enemy(argv[i]);

	if (_new_enemy == undefined)
		return (undefined);

	res_lst = darray_push(res_lst, _new_enemy);
}
return (res_lst);
