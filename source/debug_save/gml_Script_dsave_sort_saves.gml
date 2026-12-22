var save1 = argument0;
var save2 = argument1;

if (save1.cat == "" && save2.cat != "")
	return -1;

if (save1.cat != "" && save2.cat == "")
	return 1;

if (save1.cat != save2.cat)
{
	var cat_a = string_lower(save1.cat);
	var cat_b = string_lower(save2.cat);
	
	if (cat_a < cat_b)
		return -1;
	
	if (cat_a > cat_b)
		return 1;
}

var name_a = string_lower(save1.name);
var name_b = string_lower(save2.name);

if (name_a < name_b)
	return -1;

if (name_a > name_b)
	return 1;

return 0;
