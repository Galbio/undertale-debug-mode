cur_options = dother_options[dvertical_index];

var new_val = darray_get(cur_options, 3, dhorizontal_index, 1);
global.flag[cur_options[2]] = new_val;
scr_debug_print(
	dstr("Updated ", "Mise à jour de ") +
	"global.flag[" + string(cur_options[2]) + "]" +
	dstr(" to ", " à ") + "|" + 
	string(new_val) + "|"
);
