if (dkeys_helper != 0)
	exit;

var to_add = (down_held) ? -1 : 1;
var y_size = darray_length(dbuttons_2d);

dvertical_index += to_add;
if (dvertical_index == -1)
	dvertical_index = y_size - 1;

else if (dvertical_index == y_size)
	dvertical_index = 0;

var new_row_size = darray_length(dbuttons_2d[dvertical_index]);
dhorizontal_index = min(dhorizontal_index, new_row_size - 1);
