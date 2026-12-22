var item_id = btn_data;

dgiver_infos.item_id = item_id;
dgiver_infos.item_name = dutils_get_itemname(item_id, item_type);
dgiver_infos.owned_amt = dutils_get_itemcount(item_id, item_type);
dgiver_infos.storage_space = dutils_get_storage_left(item_type);
