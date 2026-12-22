var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case "flag_misc":
		return (dmenu_xmove_flag_misc);

	case "debug_save_options":
		return (dmenu_xmove_dsave_options);

	case "fight_menu":
		return (dmenu_xmove_fight_menu);
}
return (undefined);
