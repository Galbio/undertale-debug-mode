var arg = argument0;

if (dutils_isuint(arg) && room_exists(real(arg)))
	return (real(arg));

var cur_room = room_first;
while (cur_room != -1)
{
	var cur_room_name = room_get_name(cur_room)
	if (cur_room_name == arg)
		return (cur_room);

	cur_room = room_next(cur_room);
}

scr_debug_print("Error, room " + arg + " not found, defaulting to current room");
return (-1);
