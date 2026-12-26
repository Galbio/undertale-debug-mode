var keynode = argument0;
var nb_keynode_info = ds_list_size(keynode);

var res = "";
for (var j = 0; j < nb_keynode_info; j++) {
	res += string(ds_list_find_value(keynode, j)) + " ";
}
return (res);
