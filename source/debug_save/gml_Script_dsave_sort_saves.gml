var save1 = argument0;
var save2 = argument1;

var cat1 = save1.Category;
var cat2 = save2.Category;

if (cat1 == "" && cat2 != "")
	return -1;

if (cat1 != "" && cat2 == "")
	return 1;

if (cat1 != cat2)
{
	var cat_a = string_lower(cat1);
	var cat_b = string_lower(cat2);
	
	if (cat_a < cat_b)
		return -1;
	
	if (cat_a > cat_b)
		return 1;
}

var name_a = string_lower(save1.SaveName);
var name_b = string_lower(save2.SaveName);

if (name_a > name_b)
	return -1;

if (name_a < name_b)
	return 1;

return 0;
