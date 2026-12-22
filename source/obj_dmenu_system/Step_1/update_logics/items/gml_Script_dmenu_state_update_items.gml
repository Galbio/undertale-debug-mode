dmenu_parent_state = "items";
dmenu_title = dstr("Item List", "Liste d'objets");

var max_len = 33;
var range_start = 0
var range_end = 70;

for (var _id = range_start; _id < range_end; _id++)
{
	var itemname = dutils_get_itemname(_id);
	if (itemname == "" || itemname == " ")
		continue;

	var combined = string_replace_all(itemname, "#", " ");
	
	if (string_length(combined) > max_len)
		combined = string_copy(combined, 1, max_len - 3) + "...";
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, i));
}

dmenu_box = 2;
dbutton_layout = 1;
