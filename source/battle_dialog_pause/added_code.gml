if (global.dpause_dialog && instance_exists(obj_base_writer))
{
	for (var i = 0; i < 3; i++) {
		if (global.monster[i] == 0)
			continue;

		var _mon = global.monsterinstance[i];
		var _timer = _mon.alarm[5];
		if (_timer > 10)
			_mon.alarm[5] = 100;
	}
}
