var old_flag6 = global.flag[6];
var old_armor = global.armor;

global.flag[6] = 0;
global.armor = 4;
script_execute(scr_runaway);

global.myfight = 4;
obj_heart.y = 278;
control_clear(0);  


global.armor = old_armor;
global.flag[6] = old_flag6;
