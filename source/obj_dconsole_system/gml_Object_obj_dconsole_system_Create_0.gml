/* Api Documentation

Other_12 = Back functions

*/

dconsole_active = false;
dinput_text = "";

dconsole_history = darray();
dconsole_log = darray();
dconsole_cmd_count = 0;

dconsole_height = 200;
dconsole_max_lines = floor((dconsole_height - 65) / 20) + 1;

draw_blink = true;
blink_timer = 0;
sel_history_count = 0;
dconsole_scroll = 0;

// Api variables
arg_limit = 5;
argv = darray_create(arg_limit);
argc = 0;
callres = 0;

dutils_set_kb_text(dinput_text);
dconsole_history[dconsole_cmd_count] = dinput_text;
