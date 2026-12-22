/* Api Documentation

Other_11 = read key function (used in Step 0)
Other_12 = Core back function
Other_13 = Keyboard shortcut stuff

*/


// Main stuff
text = "";
text_len = 0;
reading_kb = false;
current_key = undefined;
pressing_special = false;


// Not that important stuff
key_timing = 0;
back_read_this_frame = false;
key_timing_threshold = 10;
cursor_pos = 0;
is_selecting = false;
selected_range_origin = 0;
selected_ranges = darray(0, 0);


// Shortcut stuff
back_clipboard = "";


// Settings
allow_movement = true;

special_keys = darray(
	vk_left, vk_right, vk_up, vk_down,
	vk_backspace, vk_delete,
	vk_enter, vk_escape
);

nb_special_keys = darray_length(special_keys);

// API stuff
arg_limit = 5;
argv = darray_create(arg_limit);
argc = 0;
callres = 0;
