var lst = argument0;
var len = argument1;

for (var i = 1; i < len; i++) {
	if (!dutils_isuint(lst[i]))
		return (undefined);

	lst[i] = real(lst[i]);
}
return (lst);
