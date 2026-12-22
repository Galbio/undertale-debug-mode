var cate_enum = 0;
var nb_option = 0;

var TEMP = cate_enum++;

dother_categories = darray(
	dstr("Test")
);

dother_all_options = darray();
dother_options = darray();


dother_all_options[nb_option++] = darray(
	TEMP, dstr("Umbrella", "Parapluie"), 85,
	darray(
		darray(dstr("No", "Non"), 0),
		darray(dstr("Yes", "Oui"), 1)
	)
);

dother_all_options[nb_option] = undefined;
dflag_categories_len = darray_create(cate_enum, 0);

for (i = 0; i < nb_option; i++) {
	var cur_option = dother_all_options[i];
	dflag_categories_len[cur_option[0]] += 1;
}
