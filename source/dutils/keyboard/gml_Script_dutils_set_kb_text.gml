var new_text = argument0;
var cursor_pos = argument1;

dkb_api("set_text", new_text);

if (cursor_pos != undefined) {
	dutils_set_kb_cursor(cursor_pos);
}
