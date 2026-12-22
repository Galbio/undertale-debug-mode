audio_set_master_gain(0, 0);

global.enemies_id_map = dmode_init_enemies_id_map();
global.item_id_map = dmode_init_item_id_map();

audio_stop_all();
audio_set_master_gain(0, 1);
