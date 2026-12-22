var lst = argument0;

var lookup = lst;
for (var i = 1; i < argument_count; i++) {
	lookup = lookup[argument[i]];
}

return (lookup);
