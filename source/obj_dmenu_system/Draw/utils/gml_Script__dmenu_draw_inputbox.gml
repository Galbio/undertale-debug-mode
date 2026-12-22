var border = 1 * d;
draw_set_color((dvertical_index == 0 && !dutils_reading_kb()) ? c_yellow : c_white);

for (var i = 0; i < border; i++) {
	draw_rectangle(
		(argument0 - border) + i,
		(argument1 - border) + i,
		(argument2 + border) - i,
		(argument3 + border) - i,
		true
	);
}
