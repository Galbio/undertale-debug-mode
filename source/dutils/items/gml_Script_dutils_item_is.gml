var test_id = argument0;
var check_type = argument1;

var old_armor = global.armor;
var old_def = global.adef;
var old_weapon = global.weapon;
var old_atk = global.wstrength;

global.armor = -1;
global.adef = -1;
global.weapon = -1;
global.wstrength = -1;

var res = false;
if (check_type == "armor") {
	scr_armoreq(-1, test_id);
	res = global.adef != -1;
}

else if (check_type == "weapon") {
	scr_weaponeq(-1, test_id);
	res = global.wstrength != -1;
}

scr_armoreq(-1, old_armor);
scr_weaponeq(-1, old_weapon);

return (res);
