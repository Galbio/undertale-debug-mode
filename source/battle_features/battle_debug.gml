if (scr_debug() && !dutils_reading_kb())
{
	//TODO
    /*if (keyboard_check_pressed(ord("P")) && keyboard_check(vk_alt))
    {
        global.dpause_dialog = !global.dpause_dialog;

        if (global.dpause_dialog)
            scr_debug_print(dstr("Dialog autoskip disabled", "Autoskip des dialogues désactivé"));
        else
            scr_debug_print(dstr("Dialog autoskip enabled (default)", "Autoskip des dialogues activé (par défault)"));
    }*/
    
	if (keyboard_check_pressed(ord("E")))
		scr_debug_runaway();

	if (keyboard_check_pressed(ord("H")))
		scr_debug_fullheal();

    if (keyboard_check_pressed(ord("V")))
        scr_turn_skip();
        
    if (keyboard_check_pressed(ord("W")))
    {
		var _kill = keyboard_check(vk_shift);
        scr_wincombat(_kill);
        scr_debug_print(dstr("Fight skipped", "Combat passé"));
    }
}
