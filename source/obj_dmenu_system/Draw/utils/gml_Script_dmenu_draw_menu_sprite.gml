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

		var side_arrows_mult = darray(12, 5);
		var _arrow_scale = 1.5;

		spr = spr_pianoarrow;
		dx += floor(mono_spacing / 2) + (2 * sin(timing / 10));
		dy += side_arrows_mult[_left];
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
