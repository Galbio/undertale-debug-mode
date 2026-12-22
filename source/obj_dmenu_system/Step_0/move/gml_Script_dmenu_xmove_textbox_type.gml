if (!left_pressed && !right_pressed)
	exit;

var row_len = darray_length(dbuttons_2d[dvertical_index]);
var to_add = (left_pressed) ? -1 : 1;

dhorizontal_index += to_add;

if (dhorizontal_index == -1)
	dhorizontal_index = row_len - 1;
else if (dhorizontal_index == row_len)
	dhorizontal_index = 0;
