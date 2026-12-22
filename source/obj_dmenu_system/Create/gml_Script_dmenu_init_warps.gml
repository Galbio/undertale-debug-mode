drooms = darray();
instance_create(0, 0, drooms_options);

var cur_room = room_first;
var cur_room_id = 0;
while (cur_room != -1) {
	cur_room = room_next(cur_room);

	var room_info = darray(
		room_get_name(cur_room),
		cur_room
	);
	drooms[cur_room_id++] = room_info;
}
drooms[cur_room_id] = undefined;
