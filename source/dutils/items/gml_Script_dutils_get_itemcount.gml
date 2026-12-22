var item_id = argument0;

var storage_size = dutils_get_storage_space(item_type);
var item_list;

switch (item_type) {
	case "item":
		item_list = global.item;
		break;
}

var res = 0;
for (var i = 0; i < storage_size; i++) {
	if (item_list[i] == item_id)
		res++;
}
return (res);
