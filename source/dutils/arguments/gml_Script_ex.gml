var callfunc = argument0;

switch (argument_count) {
	case 1:
		script_execute(callfunc);
		break;

	case 2:
		script_execute(callfunc, argument1);
		break;

	case 3:
		script_execute(callfunc, argument1, argument2);
		break;

	case 4:
		script_execute(callfunc, argument1, argument2, argument3);
		break;

	case 5:
		script_execute(callfunc, argument1, argument2, argument3, argument4);
		break;

	case 6:
		script_execute(callfunc, argument1, argument2, argument3, argument4, argument5);
		break;

	case 7:
		script_execute(callfunc, argument1, argument2, argument3, argument4, argument5, argument6);
		break;
}
