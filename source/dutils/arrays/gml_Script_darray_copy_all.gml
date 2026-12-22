var src = argument0;
var dest = darray();

darray_copy(dest, 0, src, 0, darray_length(src));
return (dest);
