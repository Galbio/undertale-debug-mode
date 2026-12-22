var x_limit = 0;
if (dmenu_state == "flag_categories" || (dmenu_state == "globals_changer" && dvertical_index == 0))
	x_limit = 1;

var old_horizontal = dhorizontal_index;
if (left_held && dhorizontal_index != 0)
	dhorizontal_index--;

if (right_held && dhorizontal_index < x_limit)
	dhorizontal_index++;

var kb_text = dkeyboard_texts[dhorizontal_index];
if (old_horizontal != dhorizontal_index)
	dutils_set_kb_text(kb_text);

dkeyboard_texts[dhorizontal_index] = dutils_get_kb_text();
