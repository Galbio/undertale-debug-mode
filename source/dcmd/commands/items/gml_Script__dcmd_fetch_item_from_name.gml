var target_name = argument0;

var name_is_id = dutils_isuint(target_name);
if (name_is_id) {
	return (real(target_name));
}

var itemtype_lst = ds_map_find_value(global.item_id_map, "items");
if (itemtype_lst == undefined) {
	scr_derror_print("Error: no item map defined");
	return (undefined);
}

for (var j = 0; j < darray_length(itemtype_lst); j++) {
	var _item = itemtype_lst[j];
	if (_item == undefined)
		continue;

	var item_id = _item[0];
	var item_id_name = _item[2];
	if (item_id_name == target_name)
		return (item_id);
}

scr_derror_print("Error: no item found with name '" + target_name + "'");
return (undefined);
