script_execute(dmenu_reset_kb);

dmenu_popped_index = true;
if (darray_length(dmenu_state_history) == 0)
{
	script_execute(dmenu_reset_menu);
	script_execute(dmenu_state_update);
	exit;
}

script_execute(dmenu_update_history, "pop");
