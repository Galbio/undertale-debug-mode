if (scr_debug() && !dutils_reading_kb())
{
    if (keyboard_check_pressed(ord("S"))) {
		global.interact = 5;
		global.menuno = 4;
	}
}
