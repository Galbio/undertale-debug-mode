var offset = 0;
var nb_cat = darray_length(dcategories_holder);

for (var _cat = 0; _cat < nb_cat; _cat++)
{
	var category_infos = dcategories_holder[_cat];

	var cate_y = category_infos[0] + offset;
	var category_options = category_infos[1];
	var cate_id = dbuttons[cate_y].category;
	var nb_subcat = darray_length(category_options);

	for (var i = 0; i < nb_subcat; i++)
	{
		var cate_bt = category_options[i];
		if (typeof(cate_bt) == "string")	
			cate_bt = dmenu_makebt(cate_bt);

		cate_bt.text = "- " + cate_bt.text;
		cate_bt.category = cate_id;
		dbuttons = darray_insert(dbuttons, cate_y + i + 1, cate_bt);
	}
	offset += nb_subcat;
}
