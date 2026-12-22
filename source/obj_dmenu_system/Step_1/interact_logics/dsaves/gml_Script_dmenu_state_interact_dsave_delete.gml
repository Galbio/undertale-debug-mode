var target_path = dload_options.target_path;

var cmd = 'dsave_delete "' + string(target_path) + '"';
var res = dconsole_exec(cmd);

script_execute(dpop_history);
dvertical_index = 0;
dbutton_layout = 0;
dmenu_start_index = 0;
