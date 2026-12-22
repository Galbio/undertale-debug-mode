var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case "flag_misc":
	case "fight_menu":
	case "warp_options":
		return (dmenu_state_update);
}
return (undefined);
