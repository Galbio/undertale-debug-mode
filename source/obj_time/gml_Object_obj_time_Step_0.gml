if (!variable_global_exists("dtime"))
	global.dtime = 0;

global.dtime++;

// Debug mode activation
if (keyboard_check_pressed(vk_f10))
{
    global.debug = !global.debug;
    
    if (global.debug)
        scr_debug_print(dstr("Debug Mode activated!", "Mode Debug activé !"));
    else
        scr_debug_print(dstr("Debug Mode deactivated!", "Mode Debug désactivé !"), true);
}


// QOL keybinds
if (scr_debug() && !dutils_reading_kb())
{
    if (keyboard_check_pressed(ord("G")))
    {
		global.dgodmode = !global.dgodmode;

        if (global.dgodmode)
			scr_debug_print(dstr("Godmode enabled", "Godmode activé"));
		else
			scr_debug_print(dstr("Godmode disabled", "Godmode désactivé"));
    }

    if (keyboard_check_pressed(ord("H"))) {
        scr_debug_fullheal();
        scr_debug_print(dstr("HP fully restored", "PV restaurés"));
    }
    
    if (keyboard_check_pressed(ord("L"))) {
        scr_load();
	}

    if (keyboard_check_pressed(ord("R")))
	{
		audio_stop_all();
		global.interact = 0;
		room_restart();
	}
}


// Audio stuff
if (scr_debug() && !dutils_reading_kb())
{
	if (keyboard_check_pressed(ord("M")))
	{
		if (keyboard_check(vk_shift)) {
			audio_stop_all();
		}
		else {
			var _old = audio_get_master_gain(0);

			audio_set_master_gain(0, (_old == 0) ? 1 : 0);
		}
	}
}


// Speed related keybinds
if (scr_debug() && !dutils_reading_kb())
{
	var old_speed = global.fps_speed;
	var new_speed = old_speed;

    if (keyboard_check_pressed(ord("P")) && !keyboard_check(vk_alt))
    {
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 1;
    }

	if (keyboard_check_pressed(192))
	{
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 150 - (140 * keyboard_check(vk_control));
	}

    if (keyboard_check_pressed(ord("O")))
    {
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 60;
		else if (old_speed == 60)
			new_speed = 120;
    }

	if (new_speed != old_speed) {
		scr_debug_print(dstr("FPS to ", "FPS à ") + string(new_speed));
		global.fps_speed = new_speed;
	}
}
room_speed = global.fps_speed;
