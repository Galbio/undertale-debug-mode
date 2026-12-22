if (!dutils_reading_kb() && keyboard_check_pressed(ord("D")))
{
	dmenu_active = !dmenu_active;

	if (dmenu_active) {
		var _update_state = dmenu_state;
		if (dmenu_state == "")
			_update_state = "debug";

		script_execute(dmenu_state_update, _update_state);
		snd_play(snd_elecdoor_open);
	}
	
	else {
		snd_play(snd_elecdoor_close);
	}

	global.interact = dmenu_active;
}

if (!dmenu_active)
	exit;

left_held = dutils_key_pressed(vk_left);
right_held = dutils_key_pressed(vk_right);
up_held = dutils_key_pressed(vk_up);
down_held = dutils_key_pressed(vk_down);

enter_pressed = control_check_pressed(0);
cancel_pressed = control_check_pressed(1);
left_pressed = keyboard_check_pressed(vk_left);
right_pressed = keyboard_check_pressed(vk_right);
up_pressed = keyboard_check_pressed(vk_up);
down_pressed = keyboard_check_pressed(vk_down);

script_execute(dmenu_get_curbtn);

script_execute(dmenu_set_reindex, false);
if (dutils_reading_kb())
{
	script_execute(dmenu_update_keyboard);
}

if (!dutils_reading_kb())
{
	var original_page = dhorizontal_page;
	var original_x = dhorizontal_index;
	var original_y = dvertical_index;

	script_execute(dmenu_check_misc_keys);
	script_execute(dmenu_xmove);
	script_execute(dmenu_ymove);

	var changed_x = original_x != dhorizontal_index;
	var changed_y = original_y != dvertical_index;
	var changed_page = original_page != dhorizontal_page;

	if (changed_x || changed_y || changed_page)
		snd_play(snd_select);

	if (dbutton_layout != 2 && (changed_x || changed_page))
		script_execute(dmenu_set_reindex, true);

    if (enter_pressed)
		script_execute(dmenu_confirm);
    
    if (cancel_pressed)
		script_execute(dmenu_cancel);

	if (dhorizontal_page != original_page)
		script_execute(dmenu_set_reindex, true);
}

if (!dmenu_active)
	exit;

if (dmenu_step_reindex == true)
{
	script_execute(dmenu_state_update, dmenu_state);
}

script_execute(dmenu_fix_start_index);
script_execute(dmenu_get_curbtn);
