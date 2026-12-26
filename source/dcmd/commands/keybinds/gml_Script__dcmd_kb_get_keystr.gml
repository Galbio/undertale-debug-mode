var key = argument0;
var key_char = dutils_keycode_to_str(key);

if (key_char == undefined)
	return (string(key));

return ('"' + key_char + '"');
