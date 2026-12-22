argc = argument0;
argv = argument1;
flags = argument2;

var _room_index = room;
if (argc != 1)
{
	_room_index = _dcmd_get_room_id(argv[1]);
	if (_room_index == -1)
		_room_index = room;
}

if (!room_exists(_room_index))
{
	scr_debug_print("Error, room id " + string(_room_index) + " doesn't exist");
	return (1);
}

if (dcmd_flag_used(flags, "plot"))
	global.plot = real(dcmd_get_flag(flags, "plot"));

room_goto(_room_index);
return (0);
