var sprite_id = argument0;
var _xpos = argument1;
var valid = true;

var mono_spacing = 8;
var dx = _draw_x + (_xpos * mono_spacing);
var dy = _draw_y;

var spr = undefined;
var spr_frame = 0;
var spr_angle = 0;
var xscale = 1;
var yscale = 1;
var spr_alpha = 1;
var timing = global.dtime;

switch (sprite_id)
{
	case "larrow":
	case "rarrow":
		var _left = (sprite_id == "larrow");

		var _arrow_scale = 1.5;

		spr = spr_pianoarrow;
		var siner = (2 * sin(timing / 10));
		if (!_left)
			dx += siner + 4;
		else
			dx -= siner + 5;

		dy += 4;
		xscale = _arrow_scale;
		yscale = _arrow_scale;
		spr_frame = (_left) ? 0 : 2;
		break;

	default:
		valid = false;
		break;
}

if (!valid)
	return (false);

draw_sprite_ext(
	spr, spr_frame,
	dx, dy, xscale, yscale,
	spr_angle, c_white, spr_alpha
);

return (true);
