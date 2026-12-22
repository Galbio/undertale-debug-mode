var target_path = dload_options.target_path;
var res = dconsole_exec('dsave_load "' + string(target_path) + '"');

if (res == 0)
	script_execute(dmenu_reset_menu());
