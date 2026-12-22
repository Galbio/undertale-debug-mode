var parent_y = defarg(argument0, dvertical_index, 0, argument_count);
var new_state = defarg(argument1, undefined, 1, argument_count);

while (parent_y > 0) {
	if (dbuttons[parent_y].type == "category")
		break;
	parent_y--;
}

var cate_id = dbuttons[parent_y].category;
var nb_collapsed = darray_length(dcollapsed_categories);
var collapsed_id = -1;

for (var i = 0; i < nb_collapsed; i++) {
	if (dcollapsed_categories[i] != cate_id)
		continue;

	collapsed_id = i;
	break;
}

if (new_state == undefined)
	new_state = (collapsed_id != -1);

var expand = (new_state == true);
var collapse = !expand;

if ((expand && collapsed_id == -1) || (collapse && collapsed_id != -1))
	exit;

if (collapse)
	dcollapsed_categories = darray_push(dcollapsed_categories, cate_id);
else if (expand)
	dcollapsed_categories = darray_delete(dcollapsed_categories, collapsed_id, 1);

dvertical_index = parent_y;
