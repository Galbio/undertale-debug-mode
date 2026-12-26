var base_y = argument0
var category_options = argument1;

var nb_bt = darray_length(dbuttons);
for (var i = base_y; i < nb_bt; i++) {
	if (dbuttons[i].category != undefined)
		continue;

	base_y = i;
	break;
}

var cate_parent_btn = dbuttons[base_y];
var cate_id = cate_parent_btn.data;

if (cate_id == undefined) {
	cate_id = cate_parent_btn.text;
	cate_parent_btn.data = cate_id;
}

cate_parent_btn.category = cate_id;
script_execute(dmenu_set_bttype, cate_parent_btn, "category");

var collapsed = script_execute(dmenu_category_collapsed, cate_id);
cate_parent_btn.text += (!collapsed) ? " v" : " ^";

if (collapsed)
	exit;

dcategories_holder = darray_push(dcategories_holder, 
	darray(base_y, category_options)
);
