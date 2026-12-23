var enemy_lst = argument0;

var nb_enemies = darray_length(enemy_lst);
for (var i = 0; i < nb_enemies; i++) {
	var _enn = darray_get(enemy_lst[i], 0);

	if (_enn == 68)
		return ("zz_megalovania");

	if (_enn == 99)
		return ("xpart");

	if (_enn == 100)
		return ("a2");

	if (_enn == 52)
		return ("vsasgore");

	if (_enn == 10)
		return ("boss1");

	if (_enn == 65)
		return ("x_undyne");

	if (_enn == 41)
		return ("undyneboss");

	if (_enn == 51)
		return ("mettaton_ex");

	if (_enn == 67)
		return ("mettaton_neo");

	if (_enn == 25)
		return ("papyrusboss");

	if (_enn == 39)
		return ("spider");

	if (_enn == 11)
		return ("ghostbattle");

	if (_enn == 31)
		return ("dummybattle");

	if (_enn >= 53 && _enn <= 57) {
		return ("amalgam");
	}
}

return (undefined);
