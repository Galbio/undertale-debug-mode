dmenu_active = false;

script_execute(dmenu_update_history, "init");

dbutton_max_visible = 5;
dmenu_popup_launch = 0;
dhinter_text = "";
cur_btn = undefined;

instance_create(0, 0, dgiver_infos);

script_execute(dmenu_init_warps);
script_execute(dmenu_init_items);
script_execute(dmenu_init_flags);
script_execute(dmenu_init_global_changer);
script_execute(dmenu_init_dsaves);
script_execute(dmenu_init_fight_menu);

dkeyboard_texts = darray_create(5, "");

dcategories_holder = darray();
dkeys_helper = 0;
