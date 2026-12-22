var new_kb_state = defarg(argument0, undefined, 0, argument_count);
var new_text = defarg(argument1, "", 1, argument_count);

dkb_api("toggle_kb", new_kb_state);
dutils_set_kb_text(new_text);
