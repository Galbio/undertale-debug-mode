if (dvertical_index == 1 && dhorizontal_index == 0) {
	var cmd = 'export_dsave "' + dload_options.target_path + '"';
	dconsole_exec(cmd);
}

script_execute(dpop_history);
