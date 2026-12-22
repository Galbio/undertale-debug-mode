var lst = darray();
var _limit = 70;

for (var _id = 0; _id < _limit; _id++) {
	var _name = scr_gettext("item_name_" + string(_id));
	if (_name == "" || _name == " ")
		continue;

	var item_type = "item";
	if (dutils_item_is(_id, "armor"))
		item_type = "armor";
	else if (dutils_item_is(_id, "weapon"))
		item_type = "weapon";

	var new_node = darray(_id, item_type, _name);
	lst = darray_push(lst, new_node);
}

return (lst);
