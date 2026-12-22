var item_id = argument0;
var quantity = argument1;

if (quantity == 0)
	return (0);

var _remove = (quantity < 0);
for (var i = 0; i < abs(quantity); i++) {
	if (_remove)
		scr_itemremove(item_id);
	else
		scr_itemget(item_id);
}
