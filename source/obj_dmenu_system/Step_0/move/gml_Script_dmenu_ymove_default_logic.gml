var up = (dvertical_index == 0) ? up_pressed : up_held;
var down = (dvertical_index == (nb_button - 1)) ? down_pressed : down_held;

if (!up && !down)
	return (2);

var old_y = dvertical_index;
var new_y = old_y

if (up)
	new_y--;

if (down)
	new_y++;

if (new_y == -1)
	new_y = nb_button - 1;
else if (new_y == nb_button)
	new_y = 0;

if (new_y == old_y)
	return (2);

dvertical_index = new_y;

var new_bt = dbuttons[dvertical_index];
dhorizontal_index = clamp(dhorizontal_index, new_bt.xranges[0], new_bt.xranges[1]);
return (0);
