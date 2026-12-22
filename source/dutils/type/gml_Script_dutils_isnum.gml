var str = argument0;
var print_error = argument1;
var is_unsigned = defarg(argument2, false, 2, argument_count);

var str_len = string_length(str);
if (str_len == 0)
	return (false);

var saw_dot = false;
for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (i == 1 && mychar == "-" && !is_unsigned)
		continue;

	if (mychar == "." && !saw_dot) {
		saw_dot = true;
		continue;
	}

	if (dutils_isdigit(mychar))
		continue;

	if (print_error)
		scr_derror_print("Error: '" + str + "' isn't a number because of '" + mychar + "'");
	return (false);
}

return (true);
