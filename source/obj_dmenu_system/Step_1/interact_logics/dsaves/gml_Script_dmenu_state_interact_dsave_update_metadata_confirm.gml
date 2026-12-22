if (!(dvertical_index == 1 && dhorizontal_index == 0)) {
	script_execute(dpop_history);
	exit;
}

var target_path = dload_options.target_path;
var final_text = dkeyboard_texts[0];
var cmd_arg = "";
var ini_key = "";

if (dmenu_state == "dsave_edit_name")
	cmd_arg = "savename";
else if (dmenu_state == "dsave_edit_desc")
	cmd_arg = "description";
else if (dmenu_state == "dsave_edit_cat")
	cmd_arg = "category";

cmd_arg = "--" + cmd_arg + '="' + final_text + '"';
var cmd = 'dsave_update "' + string(target_path) + '" ' + cmd_arg;
var res = dconsole_exec(cmd);

if (typeof(res) == "string")
	global.debug_selected_save_section = res;

if (dmenu_state == "dsave_edit_name" && final_text != "")
	global.debug_selected_save_name = final_text;

script_execute(dpop_history);
