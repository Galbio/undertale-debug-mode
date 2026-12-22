var _state = defarg(argument0, "debug", 0, argument_count);

script_execute(dmenu_reset_menu);
script_execute(dmenu_state_update, _state);

dmenu_active = 1;
global.interact = 1;
snd_play(snd_elecdoor_open);
