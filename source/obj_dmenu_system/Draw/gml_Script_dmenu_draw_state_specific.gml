var callfunc = undefined;

switch (dmenu_state)
{
	case "debug":
		callfunc = dmenu_draw_main_menu_specific;
		break;
}

if (dmenu_parent_state == "items")
	callfunc = dmenu_draw_items_specific;

if (callfunc == undefined)
	exit;

script_execute(callfunc);
