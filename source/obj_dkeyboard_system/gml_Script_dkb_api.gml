var api_return = undefined;

with (obj_dkeyboard_system)
{
	for (var i = 0; i < argument_count; i++) {
		argv[i] = argument[i];
	}
	for (var i = argument_count; i < arg_limit; i++) {
		argv[i] = undefined;
	}

	argv[arg_limit] = undefined;
	argc = argument_count;

	event_user(2);
	api_return = callres;
}

return (api_return);
