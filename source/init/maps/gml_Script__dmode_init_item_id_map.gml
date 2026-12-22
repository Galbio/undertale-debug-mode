var lst = darray();
var _limit = 50;

for (var _id = 0; _id < _limit; _id++) {
	var _name = scr_gettext("item_name_" + string(_id));
	if (_name == "" || _name == " ")
		continue;

	var new_node = darray(_id, _name, dutils_normalize_id(_name));
	lst = darray_push(lst, new_node);
}

return (lst);
