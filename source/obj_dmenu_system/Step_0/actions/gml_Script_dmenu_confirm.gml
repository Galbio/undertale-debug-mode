var bt_type = cur_btn.type;
switch (bt_type)
{
	case "keyboard":
		dutils_toggle_kb(true);
		break;

	case "category":
		script_execute(dmenu_toggle_category, dvertical_index);
		break;
}

script_execute(dmenu_set_reindex, true);
snd_play(snd_select);

if (bt_type != undefined)
	exit;

dmenu_popped_index = false;
var old_state = dmenu_state;

script_execute(dmenu_state_interact, dmenu_state);

if (dmenu_state == old_state || dmenu_popped_index)
	exit;

var new_state = dmenu_state;
dmenu_state = old_state;

script_execute(dmenu_save_history);

dmenu_state = new_state;
