cur_btn = undefined;

if (dbutton_layout == 0 || dbutton_layout == 3) {
	cur_btn = darray_get(dbuttons_2d, dvertical_index, dhorizontal_index);
}
else {
	cur_btn = dbuttons[dvertical_index];
	nb_button = darray_length(dbuttons);
}

btn_data = cur_btn.data;
