dother_options = darray();
var real_index = dbuttons[dvertical_index].data;

var nb_option = darray_length(dother_all_options);
for (var i = 0; i < nb_option; i++)
{
	options = dother_all_options[i];
	
	if (options[0] == real_index)
		dother_options = darray_push(dother_options, options);
}

dmenu_state = "flag_misc";
