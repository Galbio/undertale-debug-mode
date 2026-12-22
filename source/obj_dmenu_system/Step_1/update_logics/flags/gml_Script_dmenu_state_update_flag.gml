dmenu_title = dstr("Flags");
dbuttons = darray();

other_len = darray_length(dother_options);
var max_len = 40;

for (var i = 0; i < other_len; i++)
{
	var cur_option = dother_options[i];
	var flag_number = global.flag[cur_option[2]];
	var nb_options = darray_length(cur_option[3]);

	var combined = cur_option[1] + " - " + dstr("problem lol", "problème lol");
	option_index = _dmenu_find_subarray_index(cur_option[2], cur_option[3]);
	
	combined = cur_option[1] + " - "
	if (option_index != 0)
		combined += "</larrow/> "

	combined += darray_get(cur_option, 3, option_index, 0);

	if (option_index != (nb_options - 1))
		combined += "</rarrow/>";


	if (string_length(combined) > max_len && 0)
		combined = string_copy(combined, 1, max_len - 3) + "...";

	if (i == dvertical_index)
		dhorizontal_index = option_index;
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, i, nb_options));
}

dmenu_box = 2;
dbutton_layout = 1;
