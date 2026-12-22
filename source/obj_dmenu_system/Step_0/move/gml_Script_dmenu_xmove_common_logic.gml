var callfunc = undefined;

switch (dbutton_layout) {
	case 0:
		callfunc = dmenu_xmove_common_2d;
		break;

	case 1:
	case 2:
		callfunc = dmenu_xmove_default_logic;
		break;

	case 3:
		callfunc = dmenu_xmove_textbox_type;
		break;
}

if (callfunc == undefined)
	return (1);

var invalid_movement = script_execute(callfunc);
return (invalid_movement);
