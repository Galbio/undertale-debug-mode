var item_name = dgiver_infos.item_name;
var quantity = string(dhorizontal_index);

var cmd = 'gitem "' + item_name + '" ' + quantity;
dconsole_exec(cmd);

script_execute(dpop_history);
dmenu_active = false;
global.interact = 0;
