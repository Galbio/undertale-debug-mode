var enemy_lst = argument0;
var mus_id = _dcmd_fight_get_fight_music(enemy_lst);
if (mus_id == undefined)
	return (undefined);

var full_mus_id = "music/" + string(mus_id) + ".ogg";
return (caster_load(full_mus_id));
