var value = global.flag[argument0];
var lst = argument1;

var prev = 0;
var nb_option = darray_length(lst);
for (i = 0; i < nb_option; i++)
{
	if (darray_get(lst, i, 1) > value)
		break;
	
	prev = i;
}

return (prev);
