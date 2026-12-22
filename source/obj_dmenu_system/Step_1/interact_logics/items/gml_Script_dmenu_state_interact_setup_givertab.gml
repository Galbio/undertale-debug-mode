script_execute(dmenu_setup_dgiver_infos);

if (dmenu_state == "armors" || dmenu_state == "weapons")
{
	if (dmenu_state == "armors")
		global.armor = dgiver_infos.item_id;
	else
		global.weapon = dgiver_infos.item_id;
	exit;
}
dmenu_state = "givertab";
