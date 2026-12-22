var ctrl = keyboard_check_direct(vk_control);
var alt = keyboard_check_direct(vk_alt);
var shift = keyboard_check_direct(vk_shift);

var callfunc = undefined;

if (ctrl && keyboard_check_pressed(ord("A")))
	callfunc = "ctrl_a";

else if (ctrl && keyboard_check_pressed(ord("C")))
	callfunc = "ctrl_c";

else if (ctrl && keyboard_check_pressed(ord("V")))
	callfunc = "ctrl_v";

else if (ctrl && keyboard_check_pressed(ord("X")))
	callfunc = "ctrl_x";

if (callfunc == undefined) {
	callres = 0;
	exit;
}


// Logic
callres = 1;

if (callfunc == "ctrl_a")
{
	if (!text_len)
		exit;

	dkb_api("set_cursor_pos", 0);
	dkb_api("set_selected_ranges", 0, text_len);
	is_selecting = true;
}

if (callfunc == "ctrl_c" || callfunc == "ctrl_x")
{
	if (!is_selecting)
		exit;

	var cur_text = dkb_api("get_selected_text");
	dkb_api("kbcopy_text", cur_text);
}

if (callfunc == "ctrl_x")
{
	if (!is_selecting)
		exit;

	dkb_api("erase_cursor");
}

if (callfunc == "ctrl_v")
{
	var clipboard_text = dkb_api("get_clipboard_text");
	dkb_api("add_text", clipboard_text);
}
