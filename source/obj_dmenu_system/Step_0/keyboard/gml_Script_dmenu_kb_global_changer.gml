if (keyboard_check_pressed(vk_escape) || up_pressed || down_pressed)
	return (1);

var _exit = enter_pressed;
if (!_exit)
	return (-1);

script_execute(dmenu_state_interact);
return (0);
