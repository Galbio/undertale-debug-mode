var msg = argument0;
var force_print = argument1;

if (argument_count == 1)
	force_print = true;

if (global.debug == 0 && !force_print)
{
	exit;
}

var d = instance_create(__view_get("x", 0) + 10, __view_get("y", 0) + 10, obj_debug_gui);
d.depth = dutils_get_debug_depth("dprint");
d.debugmessage = msg;
