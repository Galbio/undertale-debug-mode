dmenu_title = dstr("Flags");
dbuttons = darray(
	dmenu_makebt(dstr("Custom"))
);

dmenu_set_bttype(dbuttons[0], "keyboard");

categories_len = darray_length(dother_categories);
var max_len = 40;

if (dutils_reading_kb())
{
	dbuttons[0].text = "global.flag[";
	if (dhorizontal_index == 0)
		dbuttons[0].data = string_length(dbuttons[0].text);

	dbuttons[0].text += dkeyboard_texts[0] + "] = |"
	if (dhorizontal_index == 1)
		dbuttons[0].data = string_length(dbuttons[0].text);

	dbuttons[0].text += dkeyboard_texts[1] + "|";
}

for (var i = 0; i < categories_len; i++)
{
	if (dflag_categories_len[i] == 0)
		continue;
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(dother_categories[i], i));
}

dmenu_box = 1;
dbutton_layout = 1;
