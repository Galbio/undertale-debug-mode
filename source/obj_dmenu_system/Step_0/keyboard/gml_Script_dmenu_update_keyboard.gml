if (dutils_cur_kb_key() == undefined)
	exit;

script_execute(dmenu_set_reindex, true);
script_execute(dmenu_handle_kb);

var keyboard_func = script_execute(dmenu_get_keyboard_func);
if (keyboard_func == undefined)
	exit;

var kill_method = script_execute(keyboard_func);
if (kill_method == -1 || kill_method == undefined) // keep reading
	exit;

snd_play(snd_select);
enter_pressed = false;
dutils_clear_key(vk_enter);

if (kill_method == 0) // success reading, reset variables
{
	script_execute(dmenu_reset_kb);
}

if (kill_method == 1) // an error occured
{
	snd_play(snd_yeah);
	script_execute(dmenu_reset_kb);
}

else if (kill_method == 2) // keep text variables
{
	dutils_toggle_kb(false);
}
