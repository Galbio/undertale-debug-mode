var category = defarg(argument0, undefined, 0, argument_count);

if (category == undefined)
	return (false);

var nb_collapsed = darray_length(dcollapsed_categories);
for (var i = 0; i < nb_collapsed; i++) {
	if (dcollapsed_categories[i] == category)
		return (true);
}
return (false);
