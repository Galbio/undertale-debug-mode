_draw_x = argument0;
_draw_y = argument1;
var str = argument2;

var _text = script_execute(dmenu_draw_sprite_tags, str);

scr_debug_print("Poopping (" + string(_draw_x) + ", " + string(_draw_y) + "):" + string(_text));
exit;
dutils_draw_monospace(_draw_x, _draw_y, _text);
