var arg_name = argv[0];
callres = undefined;


if (arg_name == "deactivate_menu")
{
	if (dconsole_active == false)
		exit;

	global.interact = argv[1];
	dconsole_active = false;
	dutils_toggle_kb(false);
	io_clear();
}


if (arg_name == "init_history_slot")
{
	dinput_text = "";
	dutils_set_kb_text(dinput_text);

	dconsole_history[dconsole_cmd_count] = dinput_text;
}


if (arg_name == "exec_command")
{
	if (dinput_text == "")
		exit;

	dconsole_log[dconsole_cmd_count] = dconsole_prefix + dinput_text;
	dconsole_history[dconsole_cmd_count] = dinput_text;
	dconsole_cmd_count++;

	dconsole_exec(dinput_text);

	dcs_api("init_history_slot");
	sel_history_count = dconsole_cmd_count;
	dcs_api("reset_blink");
}


if (arg_name == "reset_blink")
{
	draw_blink = true;
	blink_timer = 0;
}
