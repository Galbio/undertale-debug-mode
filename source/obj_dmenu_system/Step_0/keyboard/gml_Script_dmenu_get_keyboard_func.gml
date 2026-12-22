var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case "warp_options":
		return (dmenu_kb_warp_options);

	case "flag_categories":
		return (dmenu_kb_flag_categories);

	case "globals_changer":
		return (dmenu_kb_global_changer);

	default:
		return (dmenu_default_kb);
}
return (undefined);
