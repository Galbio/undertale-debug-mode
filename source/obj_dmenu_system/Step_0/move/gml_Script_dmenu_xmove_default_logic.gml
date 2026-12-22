if (cur_btn.category != undefined) {
	var expand = true;
	if (left_pressed)
		expand = false;

	script_execute(dmenu_toggle_category, dvertical_index, expand);
	script_execute(dmenu_set_reindex, true);
	return (2);
}
var left_limit = cur_btn.xranges[0];
var right_limit = cur_btn.xranges[1];

var left_requierement = (dhorizontal_index > left_limit) ? left_held : left_pressed;
var right_requierement = (dhorizontal_index < right_limit) ? right_held : right_pressed;

if (!left_requierement && !right_requierement)
	return (2);

var invalid_movement = 0;
if (left_requierement)
{
	if (dhorizontal_index == left_limit)
		invalid_movement = 1;
	else
		dhorizontal_index--;
}
if (right_requierement)
{
	if (dhorizontal_index == right_limit)
		invalid_movement = 1;
	else
		dhorizontal_index++;
}
return (invalid_movement);
