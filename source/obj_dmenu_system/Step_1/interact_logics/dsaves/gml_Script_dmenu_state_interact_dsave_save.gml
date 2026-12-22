var target_path = dload_options.target_path;
var cmd = 'dsave_save "' + target_path + '"';

dconsole_exec(cmd);
script_execute(dmenu_reset_menu);
