var item_lst = _dmode_init_get_itemlst();
var res_map = ds_map_create();

var res_item_lst = darray();
var res_armor_lst = darray();
var res_weapon_lst = darray();

var nb_item = darray_length(item_lst);
for (var i = 0; i < nb_item; i++) {
	var item_node = item_lst[i];

	var item_id = item_node[0];
	var item_type = item_node[1];
	var item_name = item_node[2];
	var id_name = dutils_normalize_id(item_name);

	var new_node = darray(item_id, item_name, id_name);

	res_item_lst = darray_push(res_item_lst, new_node);
	if (item_type == "armor")
		res_armor_lst = darray_push(res_armor_lst, new_node);

	else if (item_type == "weapon")
		res_weapon_lst = darray_push(res_weapon_lst, new_node);
}

ds_map_add(res_map, "items", res_item_lst);
ds_map_add(res_map, "armors", res_armor_lst);
ds_map_add(res_map, "weapons", res_weapon_lst);

return (res_map);
