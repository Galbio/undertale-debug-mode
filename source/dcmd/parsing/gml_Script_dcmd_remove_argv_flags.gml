var argv = argument0;
var argc = darray_length(argv);

var flags_saw = 0;
var flag_suffix = "--";
var flag_suf_len = string_length(flag_suffix);

for (var i = 1; i < argc; i++)
{
	var arg = argv[i];
	
	if (arg == flag_suffix)
	{
		flags_saw++;
		break;
	}
	
	var arg_len = string_length(arg);
	if (arg_len >= 2 && (string_copy(arg, 1, flag_suf_len) == flag_suffix))
	{
		flags_saw++;
		for (var j = i; j < (argc - flags_saw); j++)
			argv[j] = argv[j + 1];
	}
}

darray_resize(argv, argc - flags_saw);
return (argv);
