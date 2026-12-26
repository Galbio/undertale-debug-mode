if (scr_debug() && !dutils_reading_kb())
{
	if (dkeybind_pressed("escape_battle"))
		scr_debug_runaway();

    if (dkeybind_pressed("skip_turn"))
        scr_turn_skip();
        
	if (dkeybind_pressed("end_fight"))
    {
        scr_wincombat(false);
        scr_debug_print(dstr("Fight skipped", "Combat passé"));
    }

	if (dkeybind_pressed("end_fight_kill"))
	{
        scr_wincombat(true);
        scr_debug_print(dstr("Fight skipped", "Combat passé"));
	}
}
