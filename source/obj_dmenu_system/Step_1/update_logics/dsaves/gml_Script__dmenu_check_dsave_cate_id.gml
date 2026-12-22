var cat_name = argument0;
var cat_lst = argument1;

var nb_cat = darray_length(cat_lst);
for (var i = 0; i < nb_cat; i++) {
	if (cat_lst[i] == cat_name)
		return (i);
}
cat_lst = darray_push(cat_lst, cat_name);
return (nb_cat);
