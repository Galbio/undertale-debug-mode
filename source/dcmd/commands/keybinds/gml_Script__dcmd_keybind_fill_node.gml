var cur_node = argument0;
var last_key = argument1;

if (cur_node[1] == undefined)
	cur_node[1] = (last_key) ? "pressed" : "held";

if (cur_node[2] == undefined)
	cur_node[2] = "keyboard";

return (cur_node);
