if (global.inbattle) {
	instance_create(0, 0, obj_foodsound);
}
else {
	snd_play(snd_heal_c);
}

script_execute(scr_recover, 999);
