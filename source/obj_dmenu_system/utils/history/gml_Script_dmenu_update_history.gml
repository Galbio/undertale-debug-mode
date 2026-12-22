var method = defarg(argument0, "add", 0, argument_count);

var historics = darray(
	darray("dmenu_state", "dmenu_state_history", ""),
	darray("dvertical_index", "dvertical_index_history", 0),
	darray("dmenu_start_index", "dmenu_start_index_history", 0),
	darray("dhorizontal_index", "dhorizontal_index_history", 0),
	darray("dhorizontal_page", "dhorizontal_page_history", 0),
	darray("dcollapsed_categories", "dcollapsed_categories_history", darray())
);

var _len = darray_length(historics);
for (var i = 0; i < _len; i++) {
	var _cur_hist = historics[i];

	var state_varname = _cur_hist[0];
	var historic_varname = _cur_hist[1];
	var default_val = _cur_hist[2];

	var historic = variable_instance_get(id, historic_varname);

	if (method == "add") {
		historic = darray_push(historic, variable_instance_get(id, state_varname));
		variable_instance_set(id, historic_varname, historic);
		variable_instance_set(id, state_varname, default_val);
	}
	else if (method == "pop") {
		var last_var = darray_get(historic, -1);
		historic = darray_resize(historic, -1);
		variable_instance_set(id, historic_varname, historic);
		variable_instance_set(id, state_varname, last_var);
	}
	else if (method == "init") {
		variable_instance_set(id, historic_varname, darray());
		variable_instance_set(id, state_varname, default_val);
	}
}
