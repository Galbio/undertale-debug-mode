if (!left_held && !right_held)
	exit;

var invalid_movement = script_execute(dmenu_xmove_common_logic);
if (invalid_movement) // 0 = no error
{
	if (invalid_movement == 1) // 1 = play sound
		snd_play(snd_yeah);
	exit;
}

var callfunc = script_execute(dmenu_get_xmove_callfunc);
if (callfunc == undefined)
	exit;

script_execute(callfunc);
script_execute(dmenu_state_update);
