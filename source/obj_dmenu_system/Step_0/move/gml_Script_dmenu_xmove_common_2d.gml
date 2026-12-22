if (dkeys_helper != 0)
	exit;

var to_add = (left_held) ? -1 : 1;
var y_size = darray_length(dbuttons_2d);

dhorizontal_index += to_add;

if (dhorizontal_index == -1)
{
	dvertical_index--;
	if (dvertical_index == -1)
		dvertical_index = y_size - 1;

	dhorizontal_index = darray_length(dbuttons_2d[dvertical_index]) - 1;
}
if (dhorizontal_index == darray_length(dbuttons_2d[dvertical_index]))
{
	dvertical_index++;
	if (dvertical_index == y_size)
		dvertical_index = 0;

	dhorizontal_index = 0;
}
