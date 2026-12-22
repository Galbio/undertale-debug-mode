var callfunc = undefined;

switch (dbutton_layout) {
	case 0:
		callfunc = dmenu_ymove_common_2d;
		break;

	case 1:
		callfunc = dmenu_ymove_default_logic;
		break;

	case 2:
		break;

	case 3:
		callfunc = dmenu_ymove_textbox_type;
		break;
}

if (callfunc == undefined)
	return (1);

var invalid_movement = script_execute(callfunc);
return (invalid_movement);
