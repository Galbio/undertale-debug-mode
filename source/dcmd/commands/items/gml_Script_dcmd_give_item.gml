argc = argument0;
argv = argument1;
flags = argument2;

var item_id;
var item_name;
var quantity;

if (argc == 1) {
	scr_derror_print("Error, not enough arguments");
	return (1);
}

if (argc >= 3) {
	item_name = argv[1];
	quantity = argv[2];
}

if (argc == 2) {
	item_name = argv[1];
	quantity = 1;
}

item_name = dutils_normalize_id(item_name);
var item_id = _dcmd_fetch_item_from_name(item_name);
if (item_id == undefined) {
	scr_derror_print("Error: couldn't find infos for item '" + item_name + "'");
	return (1);
}

if (!dutils_isint(string(quantity))) {
	scr_derror_print("Error: not enough information to give item '" + argv[1] + "'");
	return (1);
}
quantity = real(quantity);

dutils_give_item(item_id, quantity);
return (0);
