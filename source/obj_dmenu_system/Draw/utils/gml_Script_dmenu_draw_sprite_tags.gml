var str = defarg(argument0, "", 0, argument_count);

var spr_tag_start = "</";
var spr_tag_end = "/>";

var tag_start_len = string_length(spr_tag_start);
var tag_end_len = string_length(spr_tag_end);

var ret_string = "";
var ret_string_pos = 0;
var slen = string_length(str);
for (var i = 1; i <= slen; i++)
{
	var mychar = string_char_at(str, i);

	if (!dutils_strstart_with(str, spr_tag_start, i - 1)) {
		ret_string += mychar;
		ret_string_pos++;
		continue;
	}

	i += tag_start_len;
	var _temp_word = "";
	var _break_save = false;
	for (var j = i; j <= slen; j++)
	{
		var _lookup_char = string_char_at(str, j);

		if (dutils_strstart_with(str, spr_tag_start, j - 1) || (j == slen))
			_break_save = true;

		else if (dutils_strstart_with(str, spr_tag_end, j - 1)) {
			i = j + tag_end_len - 1;
			var valid_sprite = script_execute(dmenu_draw_menu_sprite, _temp_word, ret_string_pos);

			if (valid_sprite)
				break;

			_break_save = true;
		}
		
		if (_break_save)
		{
			ret_string += spr_tag_start;
			ret_string += _temp_word;
			ret_string_pos += (j - i);
			i = j - 1;
			break;
		}

		_temp_word += _lookup_char;
	}
}
scr_debug_print("Returning " + string(ret_string));
return (ret_string);
