using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using Underanalyzer;
using Underanalyzer.Decompiler;

using UndertaleModLib;
using UndertaleModLib.Compiler;
using UndertaleModLib.Decompiler;
using UndertaleModLib.Models;

EnsureDataLoaded();

bool isFrenchPatch = false;
foreach (var str in Data.Strings)
{
    if (str.Content == "Français")
    {
        isFrenchPatch = true;
        break;
    }
}
string defaultLang = isFrenchPatch ? "fr" : "en";

static public class DPatcherUtils
{
	public static UndertaleData Data { get; set; }
	public static CodeImportGroup importGroup { get; set; }
	public static GlobalDecompileContext GlobalContext;
	public static DecompileSettings decompilerSettings;

	public static void init(UndertaleData baseData)
	{
		Data = baseData;
		decompilerSettings = new();
		importGroup = null;

		updateImportGroup();
	}

	public static CodeImportGroup updateImportGroup()
	{
		if (importGroup != null)
			importGroup.Import();

		GlobalContext = new(Data);
		importGroup = new(Data, GlobalContext, decompilerSettings)
		{
			ThrowOnNoOpFindReplace = true,
		};

		return (importGroup);
	}

	public static string readCode(string gmlName)
	{
		UndertaleCode codeEntry = Data.Code.ByName(gmlName);
		return new DecompileContext(GlobalContext, codeEntry, decompilerSettings).DecompileToString();
	}

	public static UndertaleGameObject registerObject(string objName, bool Visible = true,
			bool Persistent = false, bool Awake = true)
	{
		if (Data.GameObjects.ByName(objName) != null)
			throw new Exception($"Error, object `{objName}' already exist.");

		UndertaleGameObject new_obj = new UndertaleGameObject()
		{
			Name = Data.Strings.MakeString(objName),
			Visible = Visible,
			Persistent = Persistent,
			Awake = Awake
		};
		Data.GameObjects.Add(new_obj);
		return (new_obj);
	}
}

DPatcherUtils.init(Data);

var importGroup = DPatcherUtils.importGroup;



// --- COMMON CODE ---


UndertaleGameObject obj_dsave_json = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("obj_dsave_json"),
	Visible = false,
	Persistent = false,
	Awake = true
};

Data.GameObjects.Add(obj_dsave_json);



importGroup.QueueAppend("gml_Object_obj_dsave_json_Create_0",
@"save_content = """";

SaveName = """";
Category = """";
Description = """";
");


UndertaleGameObject obj_dmenu_bt = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("obj_dmenu_bt"),
	Visible = false,
	Persistent = true,
	Awake = true
};

Data.GameObjects.Add(obj_dmenu_bt);



importGroup.QueueAppend("gml_Object_obj_dmenu_bt_Create_0",
@"text = """";
data = undefined;
type = undefined;

xranges = undefined;
category = undefined;
");


UndertaleGameObject dgiver_infos = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("dgiver_infos"),
	Visible = false,
	Persistent = true,
	Awake = true
};

Data.GameObjects.Add(dgiver_infos);



importGroup.QueueAppend("gml_Object_dgiver_infos_Create_0",
@"item_id = 0;
item_name = """";
owned_amt = 0;
storage_space = 0;
");


UndertaleGameObject drooms_options = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("drooms_options"),
	Visible = false,
	Persistent = true,
	Awake = true
};

Data.GameObjects.Add(drooms_options);



importGroup.QueueAppend("gml_Object_drooms_options_Create_0",
@"target_room = room_start;
target_plot = global.plot;
");


UndertaleGameObject dfight_menu = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("dfight_menu"),
	Visible = false,
	Persistent = true,
	Awake = true
};

Data.GameObjects.Add(dfight_menu);



importGroup.QueueAppend("gml_Object_dfight_menu_Create_0",
@"all_enemies = undefined;
enemies[0] = undefined;
nb_enemies = 0;
selected_enemy = 0;
encounterno = 0;
");


UndertaleGameObject dload_options = new UndertaleGameObject()
{
	Name = Data.Strings.MakeString("dload_options"),
	Visible = false,
	Persistent = true,
	Awake = true
};

Data.GameObjects.Add(dload_options);



importGroup.QueueAppend("gml_Object_dload_options_Create_0",
@"target_name = """";
target_path = """";
target_section = """";
target_keep_inv = false;
");


importGroup = DPatcherUtils.updateImportGroup();



importGroup.QueueFindReplace(@"gml_Script_SCR_GAMESTART",
@"global.debug = 0;",
@"global.debug = variable_global_exists(""debug"") ? global.debug : 0"
);


importGroup.QueueAppend("gml_Script_SCR_GAMESTART",
@"dinit_debug_mode();
");




importGroup.QueueAppend("gml_Script_dmode_init_get_all_enemies",
@"for (var i = 0; i < 3; i++) {
	global.monstertype[i] = 0;
}

var _lower_bound = 1;
var _upper_bound = 256;

var enemy_lst = array_create(300, false);
var res_lst = darray();


var anti_crash_instance = darray(obj_battlebg, obj_heart, obj_borderparent);
scr_debug_print(string(anti_crash_instance));


for (var _id = _lower_bound; _id <= _upper_bound; _id++)
{
	if (_id == 100 || _id == 101) {
		continue;
	}

	global.battlegroup = _id;
	global.monstertype[0] = 0;
	scr_battlegroup();

	if (!instance_exists(obj_battlebg))
		 instance_create(0, 0, obj_battlebg);
	if (!instance_exists(obj_heart))
		 instance_create(0, 0, obj_heart);
	if (!instance_exists(obj_borderparent))
		 instance_create(0, 0, obj_borderparent);

	for (var i = 0; i < 3; i++) {
		var monster_id = global.monstertype[i];
		if (monster_id == 0)
			break;

		var object_id = global.monsterinstance[i].object_index;
		instance_destroy(global.monsterinstance[i]);

		if (enemy_lst[monster_id] == true)
			continue;

		var name = scr_gettext(""monstername_"" + string(monster_id));
		
		res_lst = darray_push(res_lst, darray(monster_id, object_id, name));
		enemy_lst[id] = true;
	}
}

for (var i = 0; i < 3; i++)
	global.monstertype[i] = 0;

with (obj_battlebg)
	instance_destroy();

for (var i = 0; i < darray_length(anti_crash_instance); i++) {
	with (anti_crash_instance[i])
		instance_destroy();
}

return (res_lst);
");


importGroup.QueueAppend("gml_Script_dmode_init_enemies_id_map",
@"var emap = ds_map_create();
var all_enemies = dmode_init_get_all_enemies();
var nb_enemies = darray_length(all_enemies);

for (var i = 0; i < nb_enemies; i++) {
	var _enemy = all_enemies[i];
	var _enemy_name = _enemy[2];

	var key_name = dutils_normalize_id(_enemy_name) + "":"" + string(_enemy[0]);
	ds_map_add(emap, key_name, _enemy);
}

return (emap);
");


importGroup.QueueAppend("gml_Script_dmode_init_item_id_map",
@"var res_map = ds_map_create();

ds_map_add(res_map, ""item"",	_dmode_init_item_id_map(""item""));

return (res_map);
");


importGroup.QueueAppend("gml_Script__dmode_init_item_id_map",
@"var lst = darray();
var _limit = 50;

for (var _id = 0; _id < _limit; _id++) {
	var _name = scr_gettext(""item_name_"" + string(_id));
	if (_name == """" || _name == "" "")
		continue;

	var new_node = darray(_id, _name, dutils_normalize_id(_name));
	lst = darray_push(lst, new_node);
}

return (lst);
");


importGroup.QueueAppend("gml_Script_dinit_commands",
@"audio_set_master_gain(0, 0);

global.enemies_id_map = dmode_init_enemies_id_map();
global.item_id_map = dmode_init_item_id_map();

audio_stop_all();
audio_set_master_gain(0, 1);
");


importGroup.QueueAppend("gml_Script_dinit_debug_mode",
@"if (variable_global_exists(""debug_init""))
	exit;

global.debug_init = true;

global.dlang = ""en"";
global.dgodmode = 0;
global.fps_speed = 30;
global.dpause_dialog = 0;
global.dprint_errors = true;

global.dfight_opt_target_all = false;

dinit_commands();

instance_create(0, 0, obj_dkeyboard_system);
instance_create_depth(0, 0, dutils_get_debug_depth(""dconsole""), obj_dconsole_system);
instance_create_depth(0, 0, dutils_get_debug_depth(""dmenu""), obj_dmenu_system);
");


importGroup.QueueAppend("gml_Script___view_get",
@"var __prop = argument0;
var __index = argument1;

switch (__prop)
{
	case ""x"":
		__res = view_xview[__index];
		break;

	case ""y"":
		__res = view_yview[__index];
		break;

	case ""w"":
	case ""width"":
		__res = view_wview[__index];
		break;

	case ""h"":
	case ""height"":
		__res = view_hview[__index];
		break;

	case ""a"":
	case ""angle"":
		__res = view_angle[__index];
		break;

	case ""hborder"":
		__res = view_hborder[__index];
		break;

	case ""vborder"":
		__res = view_vborder[__index];
		break;

	case ""object"":
		__res = view_object[__index];
		break;

	default:
		break;
}

return __res;
");


importGroup.QueueAppend("gml_Script_button1_p",
@"return (control_check_pressed(1));
");


importGroup.QueueAppend("gml_Script_button2_p",
@"return (control_check_pressed(2));
");


importGroup.QueueAppend("gml_Script_button3_p",
@"return (control_check_pressed(3));
");


importGroup.QueueAppend("gml_Script_camerax",
@"return (__view_get(""x"", 0));
");


importGroup.QueueAppend("gml_Script_cameray",
@"return (__view_get(""y"", 0));
");


importGroup.QueueAppend("gml_Script_i_ex",
@"var obj = argument0;

return (instance_exists(obj));
");


importGroup.QueueReplace("gml_Script_debug_print",
@"scr_debug_print(argument0);
");


importGroup.QueueReplace("gml_Script_print_message",
@"scr_debug_print(argument0);
");


importGroup.QueueReplace("gml_Script_scr_debug_clear_all",
@";//scr_debug_clear_persistent();
//TODO
");


importGroup.QueueReplace("gml_Script_scr_debug_print",
@"var msg = argument0;
var force_print = argument1;

if (argument_count == 1)
	force_print = true;

if (global.debug == 0 && !force_print)
{
	exit;
}

var d = instance_create(__view_get(""x"", 0) + 10, __view_get(""y"", 0) + 10, obj_debug_gui);
d.depth = dutils_get_debug_depth(""dprint"");
d.debugmessage = msg;
");


importGroup.QueueReplace("gml_Script_scr_derror_print",
@"if (global.dprint_errors == false)
	exit;

scr_debug_print(argument0);
");


importGroup.QueueReplace("gml_Script_set_derror_print",
@"if (argument0 == undefined)
	global.dprint_errors = !global.dprint_errors;
else
	global.dprint_errors = argument0;
");


importGroup.QueueReplace("gml_Object_obj_debug_gui_Create_0",
@"debugmessage = """";
_timer = 90;
_debug_y = 0;

with (obj_debug_gui)
{
	_debug_y++;
}
_debug_y = 0;
");


importGroup.QueueReplace("gml_Object_obj_debug_gui_Step_0",
@"_timer--;
if (_timer <= 0 || _debug_y > 100)
{
	instance_destroy();
}
");


importGroup.QueueReplace("gml_Object_obj_debug_gui_Draw_64",
@"draw_set_font(fnt_comicsans);
var col = draw_get_color();
draw_set_color(c_black);

var yy = _debug_y * 16;
draw_text_transformed(7, yy + 7, string_hash_to_newline(debugmessage), 1, 1, 0);
draw_text_transformed(9, yy + 7, string_hash_to_newline(debugmessage), 1, 1, 0);
draw_text_transformed(9, yy + 9, string_hash_to_newline(debugmessage), 1, 1, 0);
draw_text_transformed(7, yy + 9, string_hash_to_newline(debugmessage), 1, 1, 0);

draw_set_color(c_red);
draw_text_transformed(8, yy + 8, string_hash_to_newline(debugmessage), 1, 1, 0);

draw_set_color(col);
");


importGroup.QueueReplace("gml_Object_obj_debug_gui_CleanUp_0",
@"event_inherited();");


{

string _perstistent_create_code = @"
message[0] = """";
debugmessage = """";
newtext = """";
messagecount = 0;
";

importGroup.QueueAppend("gml_Object_obj_debug_gui_persistent_Create_0", _perstistent_create_code);

}



importGroup.QueueReplace("gml_Object_obj_debug_gui_persistent_Step_0",
@"if (messagecount <= 0)
{
    instance_destroy();
}
else
{
    var _rebuild = false;
    i = messagecount - 1;
    
    while (i >= 0)
    {
        messagetimer[i]--;
        
        if (messagetimer[i] <= 0)
        {
            for (var j = i; j < (messagecount - 1); j++)
            {
                message[j] = message[j + 1];
                messagetimer[j] = messagetimer[j + 1];
            }
            
            messagecount--;
            _rebuild = true;
        }
        
        i--;
    }
    
    if (messagecount <= 0)
    {
        instance_destroy();
        exit;
    }
    
    if (_rebuild)
    {
        debugmessage = message[0];
        
        for (i = 1; i < messagecount; i++)
            debugmessage += (""#"" + message[i]);
    }
}");


importGroup.QueueReplace("gml_Object_obj_debug_gui_persistent_Draw_64",
@"draw_set_font(fnt_comicsans);
var col = draw_get_color();
draw_set_halign(fa_right);
draw_set_color(c_black);
draw_text_transformed(631, 40, string_hash_to_newline(debugmessage), 0.5, 0.5, 0);
draw_set_color(c_red);
draw_text_transformed(630, 39, string_hash_to_newline(debugmessage), 0.5, 0.5, 0);
draw_set_halign(fa_left);
draw_set_color(col);
");




importGroup.QueueAppend("gml_Script_dutils_ischar",
@"var char = argument0;
var print_error = argument1;

if (string_length(char) != 1) {
	if (print_error)
		scr_derror_print(""Error: '"" + char + ""' isn't a char because len isn't 1"");
	return (false);
}

var res = ((char >= ""a"" && char <= ""z"") || (char >= ""A"" && char <= ""Z""));
if (!res && print_error)
	scr_derror_print(""Error: '"" + char + ""' is an invalid char"");

return (res);;
");


importGroup.QueueAppend("gml_Script_dutils_isdigit",
@"var char = argument0;
var print_error = argument1;

if (string_length(char) != 1) {
	if (print_error)
		scr_derror_print(""Error: '"" + char + ""' isn't a digit because len isn't 1"");
	return (false);
}

var res = (char >= ""0"" && char <= ""9"");
if (!res && print_error)
	scr_derror_print(""Error: '"" + char + ""' is an invalid digit"");

return (res);
");


importGroup.QueueAppend("gml_Script_dutils_isint",
@"var str = argument0;
var print_error = argument1;
var is_uint = argument2;

var str_len = string_length(str);
if (str_len == 0)
	return (false);

for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (i == 1 && mychar == ""-"" && !is_uint)
		continue;

	if (dutils_isdigit(mychar))
		continue;

	if (print_error)
		scr_derror_print(""Error: '"" + str + ""' isn't a integer because if '"" + mychar + ""'"");
	return (false);
}

return (true);
");


importGroup.QueueAppend("gml_Script_dutils_isnum",
@"var str = argument0;
var print_error = argument1;
var is_unsigned = argument2;

var str_len = string_length(str);
if (str_len == 0)
	return (false);

var saw_dot = false;
for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (i == 1 && mychar == ""-"" && !is_unsigned)
		continue;

	if (mychar == ""."" && !saw_dot) {
		saw_dot = true;
		continue;
	}

	if (dutils_isdigit(mychar))
		continue;

	if (print_error)
		scr_derror_print(""Error: '"" + str + ""' isn't a number because of '"" + mychar + ""'"");
	return (false);
}

return (true);
");


importGroup.QueueAppend("gml_Script_dutils_istype",
@"var variable = argument0;
var type = argument1;
var print_error = argument2;

switch (type) {
	case ""char"":
		return (dutils_ischar(variable, print_error));

	case ""ws"":
	case ""whitespace"":
		return (dutils_iswhitespace(variable, print_error));

	case ""digit"":
		return (dutils_isdigit(variable, print_error));

	case ""int"":
		return (dutils_isint(variable, print_error));

	case ""uint"":
		return (dutils_isuint(variable, print_error));

	case ""var"":
		return (dutils_isvar(variable, print_error));

	case ""num"":
	case ""real"":
	case ""number"":
		return (dutils_isnum(variable, print_error));
}

return (false);
");


importGroup.QueueAppend("gml_Script_dutils_isuint",
@"return (dutils_isint(argument0, argument1, true));
");


importGroup.QueueAppend("gml_Script_dutils_isvar",
@"var str = argument0;
var print_error = argument1;

var str_len = string_length(str);
if (str_len == 0)
	return (false);

for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (dutils_ischar(mychar) || mychar == ""_"")
		continue;
	if (i > 1 && dutils_isdigit(mychar))
		continue;

	if (print_error)
		scr_derror_print(""Error: '"" + str + ""' isn't a variable because of '"" + mychar + ""'"");
	return (false);
}

return (true);
");


importGroup.QueueAppend("gml_Script_dutils_iswhitespace",
@"var char = argument0;
var print_error = argument1;

if (char == undefined)
	return (false);

if (string_length(char) != 1) {
	if (print_error)
		scr_derror_print(""Error: '"" + char + ""' isn't a whitespace because len isn't 1"");
	return (false);
}

var res = (char == "" "" || (char >= ""\t"" && char <= ""\r""))
if (!res && print_error)
	scr_derror_print(""Error: '"" + char + ""' is an invalid char"");

return (res);
");




importGroup.QueueAppend("gml_Script_dutils_boxbound_string",
@"var str = argument0;
var max_width = argument1;

if (max_width == undefined)
	max_width = -1;

if (max_width <= 0)
	max_width = 9999999;

var ret_str = """";
var line_len = 0;

var cur_word = """";
var word_len = 0;

var str_len = string_length(str);
for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	var is_sep = (mychar == "" "" || mychar == ""\n"");
	if (!is_sep) {
		cur_word += mychar;
		word_len++;
	}

	if (is_sep || i == str_len) {
		if (line_len != 0 && (word_len + line_len) > max_width) {
			ret_str += ""\n"";
			line_len = 0;
		}

		for (var j = 1; j <= word_len; j++) {
			var c = string_char_at(cur_word, j);

			if (line_len == max_width) {
				ret_str += ""\n"";
				line_len = 0;
			}
			ret_str += c;
			line_len++;
		}
		cur_word = """";
		word_len = 0;

		if (is_sep)
			ret_str += mychar;

		line_len++;
		if (mychar == ""\n"")
			line_len = 0;
	}
}

return (ret_str);
");


importGroup.QueueAppend("gml_Script_dutils_get_global_access_list",
@"var global_str = argument0;

var ipt_len = string_length(global_str);
var access_list = darray();
var access_list_len = 0;

var cur_word = """";
var bracket_balance = 0;
for (var i = 1; i <= ipt_len; i++) {
	var mychar = string_char_at(global_str, i);
	var is_brack = (mychar == ""["" || mychar == ""]"");

	if (mychar == ""["") {
		bracket_balance++;
		if (access_list_len == 0) {
			access_list[access_list_len++] = cur_word;
			cur_word = """";
		}
	}
	else if (mychar == ""]"") {
		if (bracket_balance == 0) {
			scr_derror_print(""Error: bracket parsing error"");
			return (undefined);
		}
		bracket_balance--;
		access_list[access_list_len++] = cur_word;
		cur_word = """";
	}

	if (!is_brack) {
		cur_word += mychar;
		if (i == ipt_len && access_list_len == 0)
			access_list[access_list_len++] = cur_word;
	}
}

if (bracket_balance != 0) {
	scr_derror_print(""Error: bracket parsing error"");
	return (undefined);
}

if (access_list_len == 0) {
	scr_derror_print(""Error: no data for global extraction"");
	return (undefined);
}

var global_name = access_list[0];
if (!dutils_isvar(global_name)) {
	scr_derror_print(""Error: '"" + global_name + ""' isn't a valid global name"");
	return (undefined);
}

access_list[access_list_len] = undefined;
return (access_list);
");


importGroup.QueueAppend("gml_Script_dutils_normalize_id",
@"var str = argument0;

str = string_lower(str);
str = string_replace(str, "" "", """");

return (str);
");


importGroup.QueueAppend("gml_Script_dutils_parse_strvar",
@"var str = argument0;
var str_len = string_length(str);

if (str_len == 0)
	return ("""");

if (string_char_at(str, 1) == ""\\"")
	return (string_copy(str, 2, str_len - 1));

if (str == ""undefined"")
	return (undefined);

if (str == ""NaN"")
	return (NaN);

if (str == ""true"")
	return (true);

if (str == ""false"")
	return (false);

if (dutils_isnum(str))
	return (real(str));

return (str);
");


importGroup.QueueAppend("gml_Script_dutils_string_join",
@"var delimiter = argument0;
var lst = argument1;

var _size = darray_length(lst);
var res = """";

for (var i = 0; i < _size; i++) {
	if (i != 0)
		res += delimiter;

	res += lst[i];
}

return (res);
");


importGroup.QueueAppend("gml_Script_dutils_string_split",
@"var str = argument0;
var delimiter = argument1;
var remove_empty = argument2;

if (argument_count < 3)
	remove_empty = false;

var res = darray();
var res_len = 0;

var delim_len = string_length(delimiter);
var str_len = string_length(str);

var cur_part = """";
for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (string_copy(str, i, delim_len) == delimiter) {
		res[res_len++] = cur_part;
		i += (delim_len - 1);
	}
	else {
		cur_part += string_char_at(str, i);
	}
}

if (cur_part != """")
	res[res_len++] = cur_part;

res[res_len] = undefined;
return (res);
");


importGroup.QueueAppend("gml_Script_dutils_strend_with",
@"var str = argument0;
var _end = argument1;

var str_len = string_length(str);
var end_len = string_length(_end);

if (end_len > str_len)
	return (false);

var offset = str_len - end_len;
for (var i = 1; i <= end_len; i++) {
	var str_char = string_char_at(str, i + offset);
	var end_char = string_char_at(_end, i);

	if (str_char != end_char)
		return (false);
}

return (true);
");


importGroup.QueueAppend("gml_Script_dutils_strstart_with",
@"var str = argument0;
var start = argument1;
var offset = argument2;

if (offset == undefined)
	offset = 0;

var str_len = string_length(str);
var start_len = string_length(start);

if (start_len > (str_len - offset))
	return (false);

for (var i = 1; i <= start_len; i++) {
	var str_char = string_char_at(str, i + offset);
	var start_char = string_char_at(start, i);

	if (str_char != start_char)
		return (false);
}

return (true);
");




importGroup.QueueAppend("gml_Script_defarg",
@"var arg_passed_value = argument0;
var default_value = argument1;
var asked_arg = argument2;
var nb_arg = argument3;

if (argument_count == 0)
	return (undefined);

if (argument_count < 4)
	return (arg_passed_value);

if (asked_arg < nb_arg)
	return (arg_passed_value);

return (default_value);
");


importGroup.QueueAppend("gml_Script_ex",
@"var callfunc = argument0;

switch (argument_count) {
	case 1:
		script_execute(callfunc);
		break;

	case 2:
		script_execute(callfunc, argument1);
		break;

	case 3:
		script_execute(callfunc, argument1, argument2);
		break;

	case 4:
		script_execute(callfunc, argument1, argument2, argument3);
		break;

	case 5:
		script_execute(callfunc, argument1, argument2, argument3, argument4);
		break;

	case 6:
		script_execute(callfunc, argument1, argument2, argument3, argument4, argument5);
		break;

	case 7:
		script_execute(callfunc, argument1, argument2, argument3, argument4, argument5, argument6);
		break;
}
");




importGroup.QueueAppend("gml_Script_dutils_draw_kbtext",
@"var _x = argument0;
var _y = argument1;
var _draw_cursor = argument2;
var _draw_color = argument3;

if (argument_count < 3)
	_draw_cursor = true;

if (argument_count < 4)
	_draw_color = c_white;

var kb_text = dutils_get_kb_text();

var _char_offset = 2;
if (_draw_cursor)
{
	var _cursor_pos = dutils_get_kb_cursor();
	var _text_before_cursor = string_copy(kb_text, 1, _cursor_pos);

	draw_set_color(c_white);
	draw_set_alpha(1);

	var _cursor_x = _x + string_width(_text_before_cursor);
	var _cursor_y_start = _y - _char_offset
	var _cursor_y_end = _y + string_height(""|"") + _char_offset

	draw_line(_cursor_x, _cursor_y_start, _cursor_x, _cursor_y_end);
}

var _selected_ranges = dutils_get_kb_selection_range();
if (_selected_ranges != undefined)
{
	var _selec_start = _selected_ranges[0];
	var _selec_end = _selected_ranges[1];

	var _text_before_selec = string_copy(kb_text, 1, _selec_start);
	var _selec_text = string_copy(kb_text, _selec_start, _selec_end - _selec_start);

	draw_set_color(c_blue);
	draw_set_alpha(0.6);

	var _start_x = _x + string_width(_text_before_selec);
	var _end_x = _start_x + string_width(_selec_text);
	var _left_y = _y - _char_offset;
	var _right_y = _y + string_height(""|"") + _char_offset;

	draw_rectangle(_start_x, _left_y, _end_x, _right_y, false);
}

draw_set_color(_draw_color);
draw_set_alpha(1);
draw_text(_x, _y, dutils_get_kb_text());
");


importGroup.QueueAppend("gml_Script_dutils_draw_monospace_ext",
@"var _start_x = argument0;
var _start_y = argument1;
var _text = string(argument2);
var _line_sep = argument3;
var _max_width = argument4;

if (argument_count < 4)
	_line_sep = 0;

if (argument_count < 5)
	_max_width = 0;

var _char_sep = 8;
var _draw_x = _start_x;
var _draw_y = _start_y;
var _current_word = """";
var _text_len = string_length(_text);

for (var i = 1; i <= _text_len; i++)
{
	var _char = string_char_at(_text, i);
	
	if (_char != "" "" && _char != ""\n"") {
		_current_word += _char;
		if (i != _text_len)
			continue;
	}
	
	var _word_width = string_length(_current_word) * _char_sep;
	
	if (_max_width > 0 && ((_draw_x + _word_width) - _start_x) > _max_width)
	{
		if (_draw_x != _start_x)
		{
			_draw_x = _start_x;
			_draw_y += _line_sep;
		}
	}
	
	for (var w = 1; w <= string_length(_current_word); w++)
	{
		if (_max_width > 0 && ((_draw_x + _char_sep) - _start_x) > _max_width)
		{
			_draw_x = _start_x;
			_draw_y += _line_sep;
		}
		
		draw_text(_draw_x, _draw_y, string_char_at(_current_word, w));
		_draw_x += _char_sep;
	}
	
	_current_word = """";
	
	if (_char == "" "")
	{
		_draw_x += _char_sep;
	}
	else if (_char == ""\n"")
	{
		_draw_x = _start_x;
		_draw_y += _line_sep;
	}
}
");


importGroup.QueueAppend("gml_Script_dutils_draw_monospace",
@"var _base_draw_x = argument0;
var _base_draw_y = argument1;
var str = argument2;

var str_len = string_length(str);
var _char_sep = (global.darkzone == 1) ? 15 : 8;
var _line_sep = (global.darkzone == 1) ? 32 : 16;

var _draw_x = _base_draw_x;
var _draw_y = _base_draw_y;
for (var i = 1; i <= str_len; i++) {
	var mychar = string_char_at(str, i);

	if (mychar == ""\n"") {
		_draw_y += _line_sep;
		_draw_x = _base_draw_x;
		continue;
	}
	draw_text(_draw_x, _draw_y, mychar);
	_draw_x += _char_sep;
}
");




importGroup.QueueAppend("gml_Script_dutils_get_storage_left",
@"return (dutils_get_itemcount(0));
");


importGroup.QueueAppend("gml_Script_dutils_get_storage_space",
@"return (8);
");


importGroup.QueueAppend("gml_Script_dutils_get_itemcount",
@"var item_id = argument0;

var storage_size = dutils_get_storage_space(item_type);
var item_list;

switch (item_type) {
	case ""item"":
		item_list = global.item;
		break;
}

var res = 0;
for (var i = 0; i < storage_size; i++) {
	if (item_list[i] == item_id)
		res++;
}
return (res);
");


importGroup.QueueAppend("gml_Script_dutils_give_item",
@"var item_id = argument0;
var quantity = argument1;

if (quantity == 0)
	return (0);

var _remove = (quantity < 0);
for (var i = 0; i < abs(quantity); i++) {
	if (_remove)
		scr_itemremove(item_id);
	else
		scr_itemget(item_id);
}
");


importGroup.QueueAppend("gml_Script_dutils_get_itemname",
@"var item_id = argument0;

var name_string_id = ""item_name_"" + string(item_id);
return (scr_gettext(name_string_id));
");




importGroup.QueueAppend("gml_Script_dutils_clear_key",
@"_dutils_set_key(argument0, 0);
");


importGroup.QueueAppend("gml_Script_dutils_cur_kb_key",
@"return (obj_dkeyboard_system.current_key);
");


importGroup.QueueAppend("gml_Script_dutils_get_kb_cursor",
@"return (obj_dkeyboard_system.cursor_pos);
");


importGroup.QueueAppend("gml_Script_dutils_get_kb_selection_range",
@"if (!obj_dkeyboard_system.is_selecting)
	return (undefined);

return (obj_dkeyboard_system.selected_ranges);
");


importGroup.QueueAppend("gml_Script_dutils_get_kb_text",
@"return (dkb_api(""get_text""));
");


importGroup.QueueAppend("gml_Script_dutils_key_pressed",
@"var key = argument0;

return (dkb_api(""key_pressed"", key));
");


importGroup.QueueAppend("gml_Script_dutils_press_key",
@"_dutils_set_key(argument0, 1);
");


importGroup.QueueAppend("gml_Script_dutils_reading_kb",
@"return (obj_dkeyboard_system.reading_kb);
");


importGroup.QueueAppend("gml_Script_dutils_set_kb_cursor",
@"var new_cursor_x = argument0;
dkb_api(""set_cursor_pos"", new_cursor_x);
");


importGroup.QueueAppend("gml_Script_dutils_set_kb_text",
@"var new_text = argument0;
var cursor_pos = argument1;

dkb_api(""set_text"", new_text);

if (cursor_pos != undefined) {
	dutils_set_kb_cursor(cursor_pos);
}
");


importGroup.QueueAppend("gml_Script__dutils_set_key",
@"var key = argument0;
var value = argument1;

var ipt_type = typeof(key);

if (ipt_type == ""string"")
	key = ord(key);
else if (ipt_type != ""number"")
	scr_debug_print(""Input type = "" + ipt_type);

var _control_limit = 10;
var _game_idx = -1;
for (var i = 0 i < _control_limit; i++) {
	if (global.input_k[i] != key)
		continue;

	_game_idx = i;
	break;
}

/*if (value == 0)
	keyboard_clear(key);
else
	keyboard_press(key);

if (_game_idx != -1) {
	global.input_held[_game_idx] = value;
	global.input_pressed[_game_idx] = value;
}*/
//TODO
");


importGroup.QueueAppend("gml_Script_dutils_toggle_kb",
@"var new_kb_state = defarg(argument0, undefined, 0, argument_count);
var new_text = defarg(argument1, """", 1, argument_count);

dkb_api(""toggle_kb"", new_kb_state);
dutils_set_kb_text(new_text);
");




importGroup.QueueAppend("gml_Script_dutils_copy_file",
@"var src = argument0;
var dest = argument1;

var cur_path = ""./"";
var dest_parts = dutils_string_split(dest, ""/"");
var nb_dest_parts = darray_length(dest_parts);
for (var i = 0; i < nb_dest_parts; i++) {
	var new_path = dest_parts[i];

	cur_path += new_path;
	if (i  == (nb_dest_parts - 1))
		break;

	cur_path += ""/"";
	if (directory_exists(cur_path))
		continue;

	directory_create(cur_path);
}

dutils_write_file(cur_path, dutils_read_file(src));
");


importGroup.QueueAppend("gml_Script_dutils_get_filepath",
@"var basepath = argument0;
if (basepath == undefined)
	return (undefined);

var path_tries = darray(
	""./"",
	working_directory + ""/"",
	working_directory + ""/../""
);

var path;
var nb_tries = darray_length(path_tries);
for (var i = 0; i < nb_tries; i++) {
	path = path_tries[i] + basepath;

	if (file_exists(path))
		break;
}

if (i == nb_tries)
	return (undefined);

return (path);
");


importGroup.QueueAppend("gml_Script_dutils_read_file",
@"var basepath = argument0;

var path = dutils_get_filepath(basepath);
if (path == undefined)
	return (undefined);

var file = file_text_open_read(path);
var file_content = """";
while (!file_text_eof(file))
{
	file_content += file_text_readln(file);
}

file_text_close(file);
return (file_content);
");


importGroup.QueueAppend("gml_Script_dutils_remove_file_extension",
@"var filename = argument0;

var name_len = string_length(filename);
for (var i = name_len; i > 1; i--) {
	var mychar = string_char_at(filename, i);

	if (mychar == ""."")
		break;
}

if (i == 1)
	return (filename);

return (string_copy(filename, 1, i - 1));
");


importGroup.QueueAppend("gml_Script_dutils_write_file",
@"var filepath = argument0;
var content = argument1;

var file = file_text_open_write(filepath);
file_text_write_string(file, content);
file_text_close(file);
");




importGroup.QueueAppend("gml_Script_darray",
@"var _size = argument_count;
var _res = array_create(0);

for (var i = 0; i < _size; i++) {
	_res[i] = argument[i];
}

_res[_size] = undefined;
return (_res);
");


importGroup.QueueAppend("gml_Script_darray_create",
@"var size = argument0;
var default_val = argument1;

var res = array_create(size, default_val);
res[size] = undefined;

return (res);
");


importGroup.QueueAppend("gml_Script_darray_get",
@"var lst = argument0;

var lookup = lst;
for (var i = 1; i < argument_count; i++) {
	lookup = lookup[argument[i]];
}

return (lookup);
");


importGroup.QueueAppend("gml_Script_darray_copy_all",
@"var src = argument0;
var dest = darray();

darray_copy(dest, 0, src, 0, darray_length(src));
return (dest);
");


importGroup.QueueAppend("gml_Script_darray_copy",
@"var dest = argument0;
var dest_index = argument1;
var src = argument2;
var src_index = argument3;
var copy_len = argument4;

var dest_len = darray_length(dest);
var src_len = darray_length(src);

var offset = 0;
for (var i = src_index; i < copy_len; i++) {
	if (i >= src_len)
		break;

	dest[dest_index + offset] = src[i];
	offset++;
}

dest[dest_index + offset] = undefined;
");


importGroup.QueueAppend("gml_Script_darray_delete",
@"var lst = argument0;
var index = argument1;
var del_len = argument2;

var _size = darray_length(lst);

del_len = min(del_len, _size - index);

for (var i = index + del_len; i < _size; i++) {
	lst[i - del_len] = lst[i];
}

lst[i - del_len + 1] = undefined;

return (lst);
");


importGroup.QueueAppend("gml_Script_darray_insert",
@"var lst = argument0;
var new_index = argument1;
var new_value = argument2;

var _size = darray_length(lst);

for (var i = _size; i > new_index; i--) {
	lst[i] = lst[i - 1];
}

lst[_size + 1] = undefined;

return (lst);
");


importGroup.QueueAppend("gml_Script_darray_length",
@"var lst = argument0;
var __limit = defarg(argument1, 99999, 1, argument_count);

for (var i = 0; i < __limit; i++) {
	if (lst[i] == undefined)
		return (i);
}

return (-10);
");


importGroup.QueueAppend("gml_Script_darray_pop",
@"var lst = argument0;

var _size = darray_length(lst);
if (_size == 0)
	return (undefined);

var res = lst[_size - 1];
lst[_size - 1] = undefined;

return (res);
");


importGroup.QueueAppend("gml_Script_darray_push",
@"var lst = argument0;
var value = argument1;

var _size = darray_length(lst);

lst[_size] = value;
lst[_size + 1] = undefined;

return (lst);
");


importGroup.QueueAppend("gml_Script_darray_resize",
@"var lst = argument0;
var cutoff = argument1;

lst[cutoff] = undefined;
");


importGroup.QueueAppend("gml_Script_darray_sort",
@"var lst = argument0;
var sorting_func = argument1;

if (argument_count == 0)
	sorting_func = true;

var lst_size = darray_length(lst);
var custom_func = (typeof(sorting_func) != ""bool"");

for (var i = 0; i < lst_size; i++) {
	for (var j = i + 1; j < lst_size; j++) {
		var value1 = lst[i];
		var value2 = lst[j];

		var order;
		if (custom_func) {
			order = script_execute(sorting_func, value1, value2);
		}
		else {
			order = ((value1 > value2) == custom_func) ? 1 : -1;
		}

		if (order == -1) {
			var temp = lst[i];

			lst[i] = lst[j];
			lst[j] = temp;
		}
	}
}
");




importGroup.QueueAppend("gml_Script_dutils_get_debug_depth",
@"var object_name = argument0;

switch (object_name) {
	case ""dprint"":
		return (-99999);

	case ""dconsole"":
		return (-90000);

	case ""dmenu"":
		return (-80000);

	case ""dprint_pers"":
		return (-10000);
}
return (0);
");


importGroup.QueueAppend("gml_Script_dtest",
@"var jsp = argument0;
var inutile = argument1;

return (jsp);
");


importGroup.QueueAppend("gml_Script_scr_debug_fullheal",
@"if (global.inbattle) {
	instance_create(0, 0, obj_foodsound);
}
else {
	snd_play(snd_heal_c);
}

script_execute(scr_recover, 999);
");


importGroup.QueueReplace("gml_Script_scr_turn_skip",
@"if (global.turntimer > 2)
{
	global.turntimer = 2;
	scr_debug_print(dstr(""Enemy's turn skipped"", ""Tour de l'ennemi passé""));
}
");


importGroup.QueueReplace("gml_Script_scr_dstr",
@"if (argument_count == 1 || global.dlang != ""fr"")
{
	return argument[0];
}

return argument[1];
");


importGroup.QueueReplace("gml_Script_dstr",
@"if (argument_count == 1)
{
	return scr_dstr(argument[0]);
}

return scr_dstr(argument[0], argument[1]);
");


importGroup.QueueReplace("gml_Script_scr_debug",
@"return global.debug;
");


importGroup.QueueAppend("gml_Script_dsave_export_savedata",
@"var dsave_path = argument0;
var output_path = argument1;

if (argument_count == 0)
	output_path = "".temp"";

if (!file_exists(dsave_path))
	exit;

var _content = json_decode(dutils_read_file(dsave_path));
dutils_write_file(output_path, ds_map_find_value(_content, ""save_file""));
ds_map_clear(_content);
");


importGroup.QueueAppend("gml_Script__dsaves_fetch_json_info",
@"var _json = argument0;
var _field = argument1;
var default_value = argument2;

if (_json == undefined)
	return (default_value);

var _res_value = ds_map_find_value(_json, _field);
if (_res_value == undefined)
	return (default_value);

return (_res_value);
");


importGroup.QueueAppend("gml_Script_dsaves_get_file_info",
@"var path = argument0;
if (argument_count == 0)
	path = undefined;

var _path_content = dutils_read_file(path);
var _metadata = undefined;
if (_path_content != undefined) {
	var _content = json_decode(_path_content);
}

var filename = filename_name(path);
var filepath = filename_path(path);

var res_json = instance_create(0, 0, obj_dsave_json);
res_json.save_content = _dsaves_fetch_json_info(_save, ""save_content"", """");

res_json.SaveName = _dsaves_fetch_json_info(_save, ""SaveName"", dutils_remove_file_extension(filename));
res_json.Category = _dsaves_fetch_json_info(_save, ""Category"", filename_name(filepath));
res_json.Description = _dsaves_fetch_json_info(_save, ""Description"", ""A save file"");

return (res_json);
");


importGroup.QueueAppend("gml_Script_dsave_sort_saves",
@"var save1 = argument0;
var save2 = argument1;

if (save1.cat == """" && save2.cat != """")
	return -1;

if (save1.cat != """" && save2.cat == """")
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
");


importGroup.QueueAppend("gml_Script_import_debug_save_file",
@"var fileprefix = argument0;
var filesuffix = argument1;
var output_path = argument2;


var target_path = fileprefix + ""/"" + filesuffix;
var file_content = dutils_read_file(target_path);

if (dutils_strend_with(target_path, "".save""))
{
	dutils_copy_file(target_path, output_path);
	return (1);
}

var _newsave = instance_create(0, 0, obj_dsave_json);
_newsave.save_content = file_content;

var path_parts = dutils_string_split(filesuffix, ""/"");
var p_len = darray_length(path_parts);

var ext_cat = ""Imported"";
if (p_len >= 3)
{
	ext_name = path_parts[p_len - 2];
	ext_cat = path_parts[p_len - 3];
}
else
{
	ext_name = path_parts[0];
}

_newsave.SaveName = ext_name;
_newsave.Category = ext_cat;
_newsave.Description = ""Raw save imported from folder structure."";

var base_dir = ""debug_save/"";
if (!directory_exists(base_dir))
	directory_create(base_dir);

var cat_dir = base_dir + ext_cat;
if (!directory_exists(cat_dir))
	directory_create(cat_dir);

var new_file_path = cat_dir + ""/"" + ext_name + "".save"";
dutils_write_file(new_file_path, json_encode(_newsave));
return (1);
");


importGroup.QueueAppend("gml_Script_scr_debug_cleanup_folder",
@"var fullpath = argument0;

var folder_path = filename_dir(fullpath);
var folder_name = filename_name(folder_path);
folder_path += ""/"";

if (folder_name == ""debug_save"")
	exit;

var is_empty = true;
var file = file_find_first(folder_path + ""*"", 16);

while (file != """")
{
	if (file != ""."" && file != "".."")
	{
		is_empty = false;
		break;
	}
	
	file = file_find_next();
}

file_find_close();

if (is_empty && directory_exists(folder_path))
	directory_destroy(folder_path);
");


importGroup.QueueAppend("gml_Script_scr_debug_load",
@"var file = string(argument0);

if (dutils_strend_with(file, "".save"")) {
	var output_file = "".temp"";
	dsave_export_savedata(file, output_file);
	file = output_file;
}

var option_flags = darray();
var nb_cached_options = darray_length(option_flags);
var cache_option_flags = darray();
for (var i = 0; i < nb_cached_options; i++)
{
	_cur_flag = option_flags[i];
	cache_option_flags[_cur_flag] = global.flag[_cur_flag];
}

scr_load(file);

for (var i = 0; i < nb_cached_options; i++)
{
	_cur_flag = option_flags[i];
	global.flag[_cur_flag] = cache_option_flags[_cur_flag];
}
");


importGroup.QueueAppend("gml_Script_scr_debug_save",
@"var save_path = argument0;
var _newsave = dsaves_get_file_info(save_path);

var _old_filechoice = global.filechoice;
global.filechoice = 999;
scr_saveprocess();
var raw_file_path = ""file"" + string(global.filechoice);
global.filechoice = _old_filechoice;

if (!file_exists(raw_file_path)) {
	scr_debug_print(""Error, '"" + raw_file_path + ""' doesn't exist"");
	exit;
}   

var save_content = dutils_read_file(raw_file_path);
file_delete(raw_file_path);

_newsave.save_file = save_content;
dutils_write_file(save_path, json_encode(_newsave));
instance_destroy(_newsave);
");


importGroup.QueueAppend("gml_Script_scr_debug_save_import",
@"var import_path = get_open_filename(""Save files|*.save;filech*|All files|*.*"", """");

if (import_path == """")
{
	scr_debug_print(dstr(""Import cancelled"", ""Importation annulée""));
	exit;
}

import_debug_save_file("""", import_path, ""debug_save/"" + filename_name(import_path));
scr_debug_print(dstr(""Save file '"", ""Sauvegarde '"") + file_only_name + dstr(""' imported successfully!"", ""' importée avec succès !""));
snd_play(snd_shineselect);
");


importGroup.QueueAppend("gml_Script_scr_debug_save_modify_info",
@"var _file = argument0;
var update_lst = argument1;

if (!file_exists(_file))
{
	scr_debug_print(dstr(
		""Error: Save file not found on disk."",
		""Erreur : Fichier de sauvegarde introuvable""
	));
	return """";
}

var _json = dsaves_get_file_info(_file);

for (var i = 0; i < darray_length(update_lst); i++)
{
	var ini = update_lst[i];
	var ini_key = ini[0];
	var ini_value = ini[1];

	variable_instance_set(_json, ini_key, init_value);
	scr_debug_print(
		dstr(""Updated "", ""Mise à jour de "") + ini_key +
		dstr("" to: "", "" à : "") + string(ini_value)
	);
}

dutils_write_file(_file, json_encode(_json));
snd_play(snd_save);

instance_destroy(_json);
");


importGroup.QueueAppend("gml_Script_scr_debug_save_scan_imports",
@"var import_dir = ""debug_save/import/"";
var import_dir_len = string_length(import_dir);

if (!directory_exists(import_dir))
{
	directory_create(import_dir);
	scr_debug_print(dstr(""Created 'import' folder. Place your folders/saves inside!"", ""Dossier 'import' créé. Placez y vos dossiers/sauvegardes !""));
	snd_play(snd_noise);
	exit;
}

var dirs_to_scan = darray(import_dir);
var files_to_import = darray();

while (darray_length(dirs_to_scan) > 0)
{
	var current_dir = darray_pop(dirs_to_scan);
	var f_name = file_find_first(current_dir + ""*"", 16);
	
	while (f_name != """")
	{
		if (f_name != ""."" && f_name != "".."")
		{
			var full_path = current_dir + f_name;
			
			if (directory_exists(full_path))
				dirs_to_scan = darray_push(dirs_to_scan, full_path + ""/"");
			else
				files_to_import = darray_push(files_to_import, full_path);
		}
		
		f_name = file_find_next();
	}
	file_find_close();
}

var nb_files_to_import = darray_length(files_to_import);
if (nb_files_to_import == 0)
{
	scr_debug_print(dstr(
		""No files found to import"",
		""Aucun fichier à importer trouvé""
	));
	exit;
}

var success_count = 0;

for (var f = 0; f < nb_files_to_import; f++)
{
	var fullpath = files_to_import[f];
	
	var filesuffix = string_copy(fullpath, import_dir_len, string_length(fullpath) - import_dir_len);
	var output_path = ""debug_save/"" + filesuffix;
	success_count += import_debug_save_file(import_dir, filesuffix, output_path);
}

if (directory_exists(import_dir))
	directory_destroy(import_dir);

scr_debug_print(string(success_count) + dstr(
	"" files imported successfully!"",
	"" fichiers importés avec succès !""
));
snd_play(snd_shineselect);
");


importGroup.QueueAppend("gml_Script_scr_get_debug_save_list",
@"var base_dir = ""debug_save/"";

var dirs_to_scan = darray(base_dir);
var files_to_read = darray();

while (darray_length(dirs_to_scan) > 0)
{
	var current_dir = darray_pop(dirs_to_scan);
	var f_name = file_find_first(current_dir + ""*"", 16);
	
	while (f_name != """")
	{
		if (f_name != ""."" && f_name != "".."")
		{
			var full_path = current_dir + f_name;
			
			if (directory_exists(full_path))
				dirs_to_scan = darray_push(dirs_to_scan, full_path + ""/"");
			else if (dutils_strend_with(string_lower(f_name), "".save""))
				files_to_read = darray_push(files_to_read, full_path);
		}
		
		f_name = file_find_next();
	}
	
	file_find_close();
}

var nb_files = darray_length(files_to_read);
var unsorted_saves = darray_create(nb_files);
for (var i = 0; i < nb_files; i++)
{
	unsorted_saves[i] = dsaves_get_file_info(files_to_read[i]);
}

darray_sort(unsorted_saves, dsave_sort_saves);

debug_saves = unsorted_saves;
return (debug_saves);
");


importGroup.QueueFindReplace(@"gml_Script_scr_load",
@"file = ""file"" + string(global.filechoice);",
@"file = (argument_count == 0) ? (""file"" + string(global.filechoice)) : (argument0);"
);


UndertaleGameObject obj_dkeyboard_system = new UndertaleGameObject();
obj_dkeyboard_system.Name = Data.Strings.MakeString("obj_dkeyboard_system");
obj_dkeyboard_system.Visible = true;
obj_dkeyboard_system.Persistent = true;
obj_dkeyboard_system.Awake = true;
Data.GameObjects.Add(obj_dkeyboard_system);

importGroup.QueueReplace("gml_Object_obj_dkeyboard_system_Create_0",
@"/* Api Documentation

Other_11 = read key function (used in Step 0)
Other_12 = Core back function
Other_13 = Keyboard shortcut stuff

*/


// Main stuff
text = """";
text_len = 0;
reading_kb = false;
current_key = undefined;
pressing_special = false;


// Not that important stuff
key_timing = 0;
back_read_this_frame = false;
key_timing_threshold = 10;
cursor_pos = 0;
is_selecting = false;
selected_range_origin = 0;
selected_ranges = darray(0, 0);


// Shortcut stuff
back_clipboard = """";


// Settings
allow_movement = true;

special_keys = darray(
	vk_left, vk_right, vk_up, vk_down,
	vk_backspace, vk_delete,
	vk_enter, vk_escape
);

nb_special_keys = darray_length(special_keys);

// API stuff
arg_limit = 5;
argv = darray_create(arg_limit);
argc = 0;
callres = 0;
");


importGroup.QueueReplace("gml_Object_obj_dkeyboard_system_Step_1",
@"if (!reading_kb && !back_read_this_frame) {
	if (current_key != undefined)
		dkb_api(""set_pressed_key"", undefined);

	exit;
}

back_read_this_frame = false;
pressed_key = undefined;
event_user(1); // read kb key
keyboard_string = """";

if (pressed_key == current_key)
	dkb_api(""update_hold_timer"");

dkb_api(""set_pressed_key"", pressed_key);

if (!reading_kb)
	exit;

if (scr_debug() && keyboard_check_pressed(vk_control))
{
	; // Info stuff for when reading ig
}

event_user(3); // Check for keyboard shortcuts
if (callres == 1)
	exit;

if (!dkb_api(""valid_key_input""))
	exit;

var is_char = true;
for (var i = 0; i < nb_special_keys; i++) {
	if (pressed_key != special_keys[i])
		continue;

	is_char = false;
	break;
}

if (is_char) {
	dkb_api(""add_text"", chr(pressed_key));
}

else if (pressed_key == vk_left)
	dkb_api(""move_cursor_left"");

else if (pressed_key == vk_right)
	dkb_api(""move_cursor_right"");

else if (pressed_key == vk_backspace || pressed_key == vk_delete)
	dkb_api(""erase_cursor"");
");


importGroup.QueueReplace("gml_Object_obj_dkeyboard_system_Other_11",
@"for (var i = 0; i < nb_special_keys; i++) {
	var key = special_keys[i];
	if (!keyboard_check_pressed(key))
		continue;

	pressed_key = key;
	exit;
}

if (pressing_special) {
	if (keyboard_check(current_key)) {
		pressed_key = current_key;
		exit;
	}
}

var keyboard_strlen = string_length(keyboard_string);
if (keyboard_strlen == 0) {
	exit;
}

var newchar = ord(string_char_at(keyboard_string, 1));
pressed_key = newchar
");


importGroup.QueueReplace("gml_Object_obj_dkeyboard_system_Other_12",
@"var arg_name = argv[0];
callres = undefined;

// Main functions
if (arg_name == ""move_cursor"")
{
	var _left = argv[1];
	var _right = argv[2];

	if ((!_left && !_right) || (_left && _right))
		exit;

	var _new_cursor_pos;

	var update_ranges = keyboard_check_direct(vk_shift);
	if (!is_selecting && update_ranges) {
		selected_range_origin = cursor_pos;
		dkb_api(""reset_selected_ranges"");
	}

	if (!update_ranges && is_selecting)
		_new_cursor_pos = selected_ranges[_right];

	else {
		_new_cursor_pos = dkb_api(""get_next_cursor_pos"", _left ? -1 : 1);
		if (update_ranges) {
			if (_new_cursor_pos <= selected_range_origin) {
				selected_ranges[0] = _new_cursor_pos;
				selected_ranges[1] = selected_range_origin;
			}
			else {
				selected_ranges[0] = selected_range_origin;
				selected_ranges[1] = _new_cursor_pos;
			}
		}
	}

	is_selecting = update_ranges;
	if (is_selecting && selected_ranges[0] == selected_ranges[1])
		is_selecting = false;

	cursor_pos = _new_cursor_pos;
}


if (arg_name == ""add_text"")
{
	var new_text = argv[1];
	var new_len = string_length(new_text);

	if (is_selecting)
		dkb_api(""erase_cursor"");

	text = string_insert(new_text, text, cursor_pos + 1);

	cursor_pos += new_len;
	text_len += new_len;
}


if (arg_name == ""erase_cursor"")
{
	var _direction = 1;

	if (keyboard_check(vk_backspace))
		_direction = -1;

	var erase_start = cursor_pos;
	var erase_end = cursor_pos;
	if (is_selecting) {
		erase_start = selected_ranges[0];
		erase_end = selected_ranges[1];
		is_selecting = false;
	}
	else if (_direction == -1) {
		erase_start = dkb_api(""get_next_cursor_pos"", _direction);
	}
	else if (_direction == 1) {
		erase_end = dkb_api(""get_next_cursor_pos"", _direction);
	}

	if (erase_start == erase_end)
		exit;

	var nb_deleted = erase_end - erase_start;
	text = string_delete(text, erase_start + 1, nb_deleted);

	text_len -= nb_deleted;
	cursor_pos = erase_start;
}


if (arg_name == ""update_hold_timer"")
{
	var new_timer = defarg(argv[1], undefined, 1, argc);

	if (new_timer == undefined)
		key_timing++;
	else {
		key_timing = new_timer;
	}
}


if (arg_name == ""set_pressed_key"")
{
	var new_key = argv[1];

	if (new_key == current_key)
		exit;

	pressing_special = false;
	for (var i = 0; i < nb_special_keys; i++) {
		var key = special_keys[i];

		if (new_key != key)
			continue;
		pressing_special = true;
		break;
	}

	current_key = new_key;
	dkb_api(""update_hold_timer"", 0);
}


if (arg_name == ""get_next_cursor_pos"")
{
	var _incr = argv[1];
	var new_pos = cursor_pos;

	var break_counter = 1;

	var ctrl_mode = keyboard_check_direct(vk_control);
	if (ctrl_mode) {
		if (_incr == -1 && dutils_iswhitespace(dkb_api(""get_left_char"")))
			break_counter = 2;
		else if (_incr == 1 && dutils_iswhitespace(dkb_api(""get_right_char"")))
			break_counter = 2;
	}

	while (1)
	{
		if (_incr == -1 && new_pos == 0)
			break;
		if (_incr == 1 && new_pos == text_len)
			break;

		if (break_counter == 0)
			break;

		new_pos += _incr;
		if (!ctrl_mode) {
			break_counter--;
		}

		else if (ctrl_mode) {
			var mychar = string_char_at(text, new_pos);
			var char_is_ws = dutils_iswhitespace(mychar);

			if (break_counter == 1 && char_is_ws)
				break_counter--;
			else if (break_counter == 2 && !char_is_ws)
				break_counter--;
		}
	}
	callres = new_pos;
}


if (arg_name == ""get_nchar"")
{
	var pos = argv[1];
	var get_after = defarg(argv[2], true, 2, argc);

	if (!get_after && pos <= 0)
		exit;
	if (get_after && pos >= text_len)
		exit;

	var _charpos = pos + (get_after ? 1 : 0);
	callres = string_char_at(text, _charpos);
}


if (arg_name == ""timing_passed"")
{
	callres = (key_timing == 0 || key_timing >= key_timing_threshold);
}


if (arg_name == ""valid_key_input"")
{
	if (current_key == undefined) {
		callres = false;
		exit;
	}

	callres = dkb_api(""timing_passed"");
}


// Wrappers
if (arg_name == ""move_cursor_left"")
{
	dkb_api(""move_cursor"", true, false);
}


if (arg_name == ""move_cursor_right"")
{
	dkb_api(""move_cursor"", false, true);
}


if (arg_name == ""get_left_char"")
{
	callres = dkb_api(""get_nchar"", cursor_pos, false);
}


if (arg_name == ""get_right_char"")
{
	callres = dkb_api(""get_nchar"", cursor_pos, true);
}


if (arg_name == ""reset_selected_ranges"")
{
	dkb_api(""set_selected_ranges"", cursor_pos, cursor_pos);
}


// API Functions
if (arg_name == ""key_pressed"")
{
	var key = argv[1];

	if (back_read_this_frame == true) {
		callres = (key == current_key);
		exit;
	}

	var ipt_type = typeof(key);

	if (ipt_type == ""string"")
		key = ord(key);

	if (!keyboard_check(key)) {
		callres = false;
		exit;
	}

	if (key != current_key)
		dkb_api(""set_pressed_key"", key);

	back_read_this_frame = true;
	var is_pressed = keyboard_check_pressed(key);
	callres = (is_pressed || dkb_api(""valid_key_input""));
}


if (arg_name == ""kbcopy_text"")
{
	var copied_text = argv[1];

	back_clipboard = copied_text;
	dkb_api(""clipboard_set_text"", copied_text);
}


if (arg_name == ""get_clipboard_text"")
{
	if (clipboard_has_text()) {
		callres =  dkb_api(""clipboard_get_text"");
		exit;
	}

	callres = back_clipboard;
}


if (arg_name == ""get_selected_text"")
{
	if (!is_selecting) {
		callres = """";
		exit;
	}

	var _selec_start = selected_ranges[0] + 1;
	var _selec_end = selected_ranges[1] + 1;
	callres = string_copy(text, _selec_start, _selec_end - _selec_start);
}


if (arg_name == ""set_selected_ranges"")
{
	selected_ranges[0] = argv[1];
	selected_ranges[1] = argv[2];
}


if (arg_name == ""toggle_kb"")
{
	var _state = defarg(argv[1], undefined, 1, argc);

	if (_state == undefined)
		reading_kb = !reading_kb;
	else
		reading_kb = _state;

	text = """";
	keyboard_string = """";
}


if (arg_name == ""get_text"")
{
	callres = text;
}


if (arg_name == ""set_text"")
{
	text = argv[1];
	text_len = string_length(text);

	dkb_api(""set_cursor_pos"");
	keyboard_string = """";
}


if (arg_name == ""set_cursor_pos"")
{
	var new_pos = defarg(argv[1], cursor_pos, 1, argc);

	if (new_pos < 0)
		new_pos = text_len - (new_pos + 1);

	cursor_pos = clamp(new_pos, 0, text_len);
	selected_range_origin = cursor_pos;
}
");


importGroup.QueueReplace("gml_Object_obj_dkeyboard_system_Other_13",
@"var ctrl = keyboard_check_direct(vk_control);
var alt = keyboard_check_direct(vk_alt);
var shift = keyboard_check_direct(vk_shift);

var callfunc = undefined;

if (ctrl && keyboard_check_pressed(ord(""A"")))
	callfunc = ""ctrl_a"";

else if (ctrl && keyboard_check_pressed(ord(""C"")))
	callfunc = ""ctrl_c"";

else if (ctrl && keyboard_check_pressed(ord(""V"")))
	callfunc = ""ctrl_v"";

else if (ctrl && keyboard_check_pressed(ord(""X"")))
	callfunc = ""ctrl_x"";

if (callfunc == undefined) {
	callres = 0;
	exit;
}


// Logic
callres = 1;

if (callfunc == ""ctrl_a"")
{
	if (!text_len)
		exit;

	dkb_api(""set_cursor_pos"", 0);
	dkb_api(""set_selected_ranges"", 0, text_len);
	is_selecting = true;
}

if (callfunc == ""ctrl_c"" || callfunc == ""ctrl_x"")
{
	if (!is_selecting)
		exit;

	var cur_text = dkb_api(""get_selected_text"");
	dkb_api(""kbcopy_text"", cur_text);
}

if (callfunc == ""ctrl_x"")
{
	if (!is_selecting)
		exit;

	dkb_api(""erase_cursor"");
}

if (callfunc == ""ctrl_v"")
{
	var clipboard_text = dkb_api(""get_clipboard_text"");
	dkb_api(""add_text"", clipboard_text);
}
");


importGroup.QueueReplace("gml_Script_dkb_api",
@"var api_return = undefined;

with (obj_dkeyboard_system)
{
	for (var i = 0; i < argument_count; i++) {
		argv[i] = argument[i];
	}
	for (var i = argument_count; i < arg_limit; i++) {
		argv[i] = undefined;
	}

	argv[arg_limit] = undefined;
	argc = argument_count;

	event_user(2);
	api_return = callres;
}

return (api_return);
");




importGroup.QueueAppend("gml_Script_dcmd_flag_used",
@"var flag_list = argument0;

var target = argument1;
var target_len = string_length(target);

var value_sep = ""="";
var value_sep_len = string_length(value_sep);

for (var i = 0; i < darray_length(flag_list); i++)
{
	var cur_flag = flag_list[i];
	if (string_copy(cur_flag, 1, target_len) != target)
		continue;

	if (string_length(cur_flag) == target_len)
		return (1);

	if (string_copy(cur_flag, 1 + target_len, value_sep_len) == value_sep)
		return (1);
}
return (0);
");


importGroup.QueueAppend("gml_Script_dcmd_fused",
@"return (dcmd_flag_used(argument0, argument1));
");


importGroup.QueueAppend("gml_Script_dcmd_get_argv_flags",
@"var argv = argument0;
var argc = darray_length(argv);

var flags = darray();
var flag_index = 0;

var flag_suffix = ""--"";
var flag_suf_len = string_length(flag_suffix);

for (var i = 1; i < argc; i++)
{
	var arg = argv[i];
	
	if (arg == flag_suffix)
		break;
	
	var arg_len = string_length(arg);
	if (arg_len >= 2 && (string_copy(arg, 1, flag_suf_len) == flag_suffix))
		flags[flag_index++] = string_copy(arg, 1 + flag_suf_len, arg_len - flag_suf_len);
}

flags[flag_index] = undefined;
return (flags);
");


importGroup.QueueAppend("gml_Script_dcmd_get_avf",
@"return (dcmd_get_argv_flags(argument0));
");


importGroup.QueueAppend("gml_Script_dcmd_get_flag",
@"var flag_list = argument0;

var target = argument1;
var target_len = string_length(target);

var value_sep = ""="";
var value_sep_len = string_length(value_sep);

var nb_flags = darray_length(flag_list);
for (var i = 0; i < nb_flags; i++)
{
	var cur_flag = flag_list[i];
	if (string_copy(cur_flag, 1, target_len) != target)
		continue;

	if (string_length(cur_flag) == target_len)
		return ("""");

	if (string_copy(cur_flag, 1 + target_len, value_sep_len) == value_sep)
		return (string_copy(cur_flag, 1 + target_len + value_sep_len, string_length(cur_flag) - target_len - value_sep_len));
}
return ("""");
");


importGroup.QueueAppend("gml_Script_dcmd_get_fvalue",
@"return (dcmd_get_flag(argument0, argument1));
");


importGroup.QueueAppend("gml_Script_dcmd_remove_argv_flags",
@"var argv = argument0;
var argc = darray_length(argv);

var flags_saw = 0;
var flag_suffix = ""--"";
var flag_suf_len = string_length(flag_suffix);

for (var i = 1; i < argc; i++)
{
	var arg = argv[i];
	
	if (arg == flag_suffix)
	{
		flags_saw++;
		break;
	}
	
	var arg_len = string_length(arg);
	if (arg_len >= 2 && (string_copy(arg, 1, flag_suf_len) == flag_suffix))
	{
		flags_saw++;
		for (var j = i; j < (argc - flags_saw); j++)
			argv[j] = argv[j + 1];
	}
}

darray_resize(argv, argc - flags_saw);
return (argv);
");


importGroup.QueueAppend("gml_Script_dcmd_rm_avf",
@"return (dcmd_remove_argv_flags(argument0));
");


importGroup.QueueAppend("gml_Script_dconsole_exec",
@"var cmd_str = argument0;

var argv = dconsole_parse_cmd(cmd_str);
var command;

if (darray_length(argv) == 0)
{
	scr_debug_print(""FIXME jsp"");
	return (-1);
}

command = dconsole_fetch_function(argv[0]);
if (command == undefined) {
	scr_debug_print(""Error: unknown command '"" + argv[0] + ""'"");
	return (1);
}

scr_debug_print(""DEBUG: launching argv "" + string(argv));
var flags = dcmd_get_argv_flags(argv);
argv = dcmd_remove_argv_flags(argv);

var res = script_execute(command, darray_length(argv), argv, flags);
return (res);
");


importGroup.QueueAppend("gml_Script_dconsole_fetch_function",
@"var cmd = string(argument0);

switch (cmd)
{
	// DEBUG COMMANDS
	case ""resetkb"":
	case ""reset_kb"":
		return (dcmd_reset_kb);


	// WARPING COMMANDS
	case ""warp"":
		return (dcmd_warp);

	case ""setteam"":
	case ""set_team"":
		return (dcmd_setteam);


	// RECRUIT COMMANDS
	case ""recruit"":
		return (dcmd_recruit);

	case ""recruitchap"":
	case ""recruit_chap"":
		return (dcmd_recruit_chapter);

	case ""recruitall"":
	case ""recruit_all"":
		return (dcmd_recruit_all);

	case ""lose"":
		return (dcmd_lose);

	case ""losechap"":
	case ""lose_chap"":
		return (dcmd_lose_chapter);

	case ""loseall"":
	case ""lose_all"":
		return (dcmd_lose_all);


	// SETTERS COMMANDS
	case ""setg"":
	case ""setglobal"":
	case ""set_global"":
		return (dcmd_set_global);



	// ITEM COMMANDS
	case ""gitem"":
	case ""giveitem"":
	case ""give_item"":
		return (dcmd_give_item);

	case ""garmor"":
	case ""givearmor"":
	case ""give_armor"":
		return (dcmd_give_armor)

	case ""gweapon"":
	case ""giveweapon"":
	case ""give_weapon"":
		return (dcmd_give_weapon)

	case ""gkitem"":
	case ""gkeyitem"":
	case ""givekeyitem"":
	case ""give_key_item"":
		return (dcmd_give_key_item)


	// DEBUG SAVES COMMANDS
	case ""loaddsave"":
	case ""load_dsave"":
	case ""dsave_load"":
		return (dcmd_load_debug_save);

	case ""deldsave"":
	case ""del_dsave"":
	case ""dsave_del"":
	case ""delete_dsave"":
	case ""dsave_delete"":
		return (dcmd_delete_debug_save);

	case ""savedsave"":
	case ""save_dsave"":
	case ""dsave_save"":
		return (dcmd_save_debug_save);

	case ""dsave_export"":
	case ""export_dsave"":
		return (dcmd_export_debug_save);

	case ""update_dsave"":
	case ""dsave_update"":
		return (dcmd_update_debug_save);

	// Fight commands
	case ""fight"":
	case ""battle"":
		return (dcmd_fight);
}

return (undefined);
");


importGroup.QueueAppend("gml_Script_dconsole_parse_cmd",
@"var cmd_str = argument0;
var cmd_len = string_length(cmd_str) + 1;

var argv = darray();
var argv_index = 0;

var cur_arg = """";
var arg_start_index = 1;

var cur_quote = """";

scr_debug_print(""Starting parsing for "" + string(cmd_str));
for (var i = arg_start_index; i < cmd_len; i++)
{
	var char = string_char_at(cmd_str, i);
	
	if (char == "" "" && cur_quote == """")
	{
		scr_debug_print(""Adding at argv["" + string(argv_index) + ""] = "" + cur_arg);
		argv[argv_index++] = cur_arg;
		while (char == "" "" && ++i < cmd_len)
			char = string_char_at(cmd_str, i);

		i--;
		arg_start_index = i;
		cur_arg = """";
	}
	else if (char == '""')
	{
		if (i != 1 && string_char_at(cmd_str, i - 1) == ""\\"")
			cur_arg += '""';
		else if (cur_quote == char)
			cur_quote = """";
		else
			cur_quote = char;
	}
	else if (char != ""\\"")
	{
		cur_arg += char;
	}
}
if (cur_quote != """")
{
	scr_debug_print(""Error: quotes not closed during command parsing (got "" + cur_quote + "")"");
	return (argv);
}

scr_debug_print(""Adding at argv["" + string(argv_index) + ""] = "" + cur_arg);
if (string_char_at(cmd_str, string_length(cmd_str)) != "" "")
	argv[argv_index] = cur_arg;

argv[argv_index + 1] = undefined;
return (argv);
");






importGroup.QueueAppend("gml_Script_dcmd_delete_debug_save",
@"argc = argument1;
argv = argument2;
flags = argument3;

if (argc != 2)
	return (1);

var target_path = argv[1];

if (!file_exists(target_path))
{
	scr_debug_print(dstr(""Error: File already missing"", ""Erreur : Fichier déjà manquant""));
	return (1);
}

file_delete(target_path);
scr_debug_cleanup_folder(target_path);
scr_debug_print(dstr(""Save file permanently deleted"", ""Fichier de sauvegarde supprimé""));
snd_play(snd_badexplosion);
scr_get_debug_save_list();
return (0);
");


importGroup.QueueAppend("gml_Script__dcmd_export_debug",
@"var source_file = argument0;
var filename = filename_name(source_file);
var export_path = get_save_filename(""Debug save (*.save)|*.save"", filename);

if (file_exists(export_path))
	file_delete(export_path);

file_copy(source_file, export_path);
scr_debug_print(dstr(""Exported custom .save successfully!"", ""Fichier .save exporté avec succès !""));
snd_play(snd_shineselect);
");


importGroup.QueueAppend("gml_Script_dcmd_export_debug_save",
@"argc = argument0;
argv = argument1;
flags = argument2;

if (argc != 2)
	return (1);

var source_file = argv[1];
if (!file_exists(source_file))
{
	scr_debug_print(dstr(""Error: Base save file not found"", ""Erreur : Fichier de sauvegarde de base introuvable""));
	snd_play(snd_error);
	return (1);
}

var export_mode = ""normal"";
if (dcmd_flag_used(flags, ""mode""))
	export_mode = dcmd_get_flag(flags, ""mode"");


if (export_mode == ""normal"")
	_dcmd_export_normal(source_file);

else if (export_mode == ""debug"")
	_dcmd_export_debug(source_file);

else
{
	scr_debug_print(dstr(""Error: unrecognized export format"", ""Erreur : format d'export inconnu""));
	snd_play(snd_error);
	return (1);
}
return (0);
");


importGroup.QueueAppend("gml_Script__dcmd_export_normal",
@"var source_file = argument0;

var _route_suffix = """";
if (variable_global_exists(""filechoice_route""))
	_route_suffix = string(global.filechoice_route);

var suggested_name = ""filech"" + string(global.chapter) + ""_0"" + _route_suffix;
var export_path = get_save_filename(""Deltarune Save|*"", suggested_name);

if (export_path == """")
{
	scr_debug_print(dstr(""Export cancelled"", ""Exportation annulée""));
	exit;
}

var _save = dsaves_get_file_info(source_file);
dsave_export_savedata(_save, export_path)

scr_debug_print(""'"" + _save.SaveName + ""' exporté avec succès !"");
snd_play(snd_shineselect);
");


importGroup.QueueAppend("gml_Script_dcmd_load_debug_save",
@"argc = argument0;
argv = argument1;
flags = argument2;

if (argc != 2)
	return (1);

var target_path = argv[1];
var exist = file_exists(target_path);
if (exist)
{
	scr_debug_load(target_path);
}
else
{
	snd_play(snd_error);
	scr_debug_print(dstr(""Error: Save file '"", ""Erreur : Le fichier de sauvegarde '"") + target_name + dstr(""' could not be found on disk"", ""' n'a pu être trouvé""));
}
return (exist == 0);
");


importGroup.QueueAppend("gml_Script_dcmd_save_debug_save",
@"argc = argument0;
argv = argument1;
flags = argument2;

if (argc > 2)
	return (1);

var target_name = ""Untitled"";
var base_folder = ""debug_save/"";
if (argc == 2)
	target_name = argv[1];

if (!dutils_strstart_with(target_name, base_folder))
	target_name = base_folder + target_name;

if (!dutils_strend_with(target_name, "".save""))
	target_name += "".save"";

scr_debug_save(target_name);
scr_debug_print(dstr(""Save created: "", ""Sauvegarde créée : "") + target_name);
snd_play(snd_save);                                                              
");


importGroup.QueueAppend("gml_Script_dcmd_update_debug_save",
@"argc = argument0;
argv = argument1;
flags = argument2;

if (argc != 2)
	return (1);

var save_path = argv[1];
var update_key_lst = darray(
	darray(""savename"", ""SaveName""),
	darray(""description"", ""Description""),
	darray(""category"", ""Category"")
);

var update_lst = darray();
for (var i = 0; i < darray_length(update_key_lst); i++)
{
	var cur_key = update_key_lst[i];

	var target_flag = cur_key[0];
	var target_ini_key = cur_key[1];

	if (dcmd_flag_used(flags, target_flag))
		update_lst = darray_push(update_lst, darray(target_ini_key, dcmd_get_flag(flags, target_flag)));
}

scr_debug_save_modify_info(save_path, update_lst);
return (0);
");




importGroup.QueueAppend("gml_Script__dcmd_fetch_item_from_name",
@"var target_name = argument0;

var name_is_id = dutils_isuint(target_name);
if (name_is_id) {
	return (real(target_name));
}

var itemtype_lst = ds_map_find_value(global.item_id_map, ""item"");
if (itemtype_lst == undefined) {
	scr_derror_print(""Error: no item map defined"");
	return (undefined);
}

for (var j = 0; j < darray_length(itemtype_lst); j++) {
	var _item = itemtype_lst[j];
	if (_item == undefined)
		continue;

	var item_id = _item[0];
	var item_id_name = _item[2];
	if (item_id_name == target_name)
		return (item_id);
}

scr_derror_print(""Error: no item found with name '"" + target_name + ""'"");
return (undefined);
");


importGroup.QueueAppend("gml_Script_dcmd_give_item",
@"argc = argument0;
argv = argument1;
flags = argument2;

var item_id;
var item_name;
var quantity;

if (argc == 1) {
	scr_derror_print(""Error, not enough arguments"");
	return (1);
}

if (argc >= 3) {
	item_name = argv[1];
	quantity = argv[2];
}

if (argc == 2) {
	item_name = argv[1];
	quantity = 1;
}

item_name = dutils_normalize_id(item_name);
var item_id = _dcmd_fetch_item_from_name(item_name);
if (item_id == undefined) {
	scr_derror_print(""Error: couldn't find infos for item '"" + item_name + ""'"");
	return (1);
}

if (!dutils_isint(string(quantity))) {
	scr_derror_print(""Error: not enough information to give item '"" + argv[1] + ""'"");
	return (1);
}
quantity = real(quantity);

dutils_give_item(item_id, quantity);
return (0);
");




importGroup.QueueAppend("gml_Script__dcmd_get_room_id",
@"var arg = argument0;

if (dutils_isuint(arg) && room_exists(real(arg)))
	return (real(arg));

var cur_room = room_first;
while (cur_room != -1)
{
	var cur_room_name = room_get_name(cur_room)
	if (cur_room_name == arg)
		return (cur_room);

	cur_room = room_next(cur_room);
}

scr_debug_print(""Error, room "" + arg + "" not found, defaulting to current room"");
return (-1);
");


importGroup.QueueAppend("gml_Script_dcmd_warp",
@"argc = argument0;
argv = argument1;
flags = argument2;

var _room_index = room;
if (argc != 1)
{
	_room_index = _dcmd_get_room_id(argv[1]);
	if (_room_index == -1)
		_room_index = room;
}

if (!room_exists(_room_index))
{
	scr_debug_print(""Error, room id "" + string(_room_index) + "" doesn't exist"");
	return (1);
}

if (dcmd_flag_used(flags, ""plot""))
	global.plot = real(dcmd_get_flag(flags, ""plot""));

room_goto(_room_index);
return (0);
");




importGroup.QueueAppend("gml_Script__dcmd_check_access_lst",
@"var lst = argument0;
var len = argument1;

for (var i = 1; i < len; i++) {
	if (!dutils_isuint(lst[i]))
		return (undefined);

	lst[i] = real(lst[i]);
}
return (lst);
");


importGroup.QueueAppend("gml_Script__dcmd_get_global_string",
@"var access_list = dutils_get_global_access_list(argument0);
if (access_list == undefined)
	return ("""");

var access_len = darray_length(access_list);

var global_name = access_list[0];
if (!variable_global_exists(global_name))
	return ("""");

var glob_value = variable_global_get(global_name);
if (access_len == 1)
	return (string(glob_value));

for (var i = 1; i < access_len; i++) {
	var access_index_str = access_list[i];
	if (!dutils_isuint(access_index_str)) {
		scr_debug_print(""Error: invalid number '"" + access_index_str + ""'"");
		return (undefined);
	}

	var access_index = real(access_index_str);
	if (typeof(glob_value) != ""array"")
		return (dstr(""(Not an array)"", ""(Pas un tableau)""));

	if (i == (access_len - 1))
		return (string(glob_value[access_index]));
	glob_value = glob_value[access_index];
}
return ("""");
");


importGroup.QueueAppend("gml_Script__dcmd_set_global",
@"// screw you gms2 and its parent gms1

var access_lst = argument0;
var access_lst_len = argument1;
var end_value = argument2;

access_lst = _dcmd_check_access_lst(access_lst, access_lst_len);
if (access_lst == undefined)
	return (1);

var glob_name = access_lst[0];
var glob_value = variable_global_get(glob_name);

var lst = access_lst;
if (access_lst_len == 1) {
	glob_value = end_value;
}
else if (access_lst_len == 2) {
	glob_value[lst[1]] = end_value;
}

//TODO
/*else if (access_list_len == 3) {
	glob_value[lst[1]][lst[2]] = end_value;
}
else if (access_list_len == 4) {
	glob_value[lst[1]][lst[2]][lst[3]] = end_value;
}
else if (access_list_len == 5) {
	glob_value[lst[1]][lst[2]][lst[3]][lst[4]] = end_value;
}
else if (access_list_len == 6) {
	glob_value[lst[1]][lst[2]][lst[3]][lst[4]][lst[5]] = end_value;
}*/

variable_global_set(glob_name, glob_value);
return (0);
");


importGroup.QueueAppend("gml_Script_dcmd_set_global",
@"argc = argument0;
argv = argument1;
flags = argument2;

if (argc == 1)
	return (0);

var global_str = argv[1];
var end_value = undefined;
var update_global = (argc == 3);
if (update_global)
	end_value = dutils_parse_strvar(argv[argc - 1]);

var access_list = dutils_get_global_access_list(argv[1]);
if (access_list == undefined)
	return (1);

var access_list_len = darray_length(access_list);
var global_name = access_list[0];

var res = _dcmd_set_global(access_list, access_list_len, end_value);
return (res);
");


importGroup.QueueReplace("gml_Object_obj_time_Draw_0",
@"if (scr_debug())
{
    draw_set_font(fnt_maintext);
    var text_scale = 1;
    draw_set_color(c_red);
    draw_text(__view_get(""x"", 0), __view_get(""y"", 0), fps);
    draw_set_color(c_green);
    draw_text_transformed((__view_get(""x"", 0) + __view_get(""w"", 0)) - (string_width(room_get_name(room)) * text_scale), __view_get(""y"", 0), room_get_name(room), text_scale, text_scale, 0);
    draw_text_transformed((__view_get(""x"", 0) + __view_get(""w"", 0)) - (string_width(""plot "" + string(global.plot)) * text_scale), __view_get(""y"", 0) + (15 * text_scale), ""plot "" + string(global.plot), text_scale, text_scale, 0);
    draw_set_color(c_white);
}
");


importGroup.QueueAppend("gml_Object_obj_time_Step_0",
@"if (!variable_global_exists(""dtime""))
	global.dtime = 0;

global.dtime++;

// Debug mode activation
if (keyboard_check_pressed(vk_f10))
{
    global.debug = !global.debug;
    
    if (global.debug)
        scr_debug_print(dstr(""Debug Mode activated!"", ""Mode Debug activé !""));
    else
        scr_debug_print(dstr(""Debug Mode deactivated!"", ""Mode Debug désactivé !""), true);
}


// QOL keybinds
if (scr_debug() && !dutils_reading_kb())
{
    if (keyboard_check_pressed(ord(""G"")))
    {
		global.dgodmode = !global.dgodmode;

        if (global.dgodmode)
			scr_debug_print(dstr(""Godmode enabled"", ""Godmode activé""));
		else
			scr_debug_print(dstr(""Godmode disabled"", ""Godmode désactivé""));
    }

    if (keyboard_check_pressed(ord(""H""))) {
        scr_debug_fullheal();
        scr_debug_print(dstr(""HP fully restored"", ""PV restaurés""));
    }
    
    if (keyboard_check_pressed(ord(""L""))) {
        scr_load();
	}

    if (keyboard_check_pressed(ord(""R"")))
	{
		audio_stop_all();
		global.interact = 0;
		room_restart();
	}
}


// Audio stuff
if (scr_debug() && !dutils_reading_kb())
{
	if (keyboard_check_pressed(ord(""M"")))
	{
		if (keyboard_check(vk_shift)) {
			audio_stop_all();
		}
		else {
			var _old = audio_get_master_gain(0);

			audio_set_master_gain(0, (_old == 0) ? 1 : 0);
		}
	}
}


// Speed related keybinds
if (scr_debug() && !dutils_reading_kb())
{
	var old_speed = global.fps_speed;
	var new_speed = old_speed;

    if (keyboard_check_pressed(ord(""P"")) && !keyboard_check(vk_alt))
    {
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 1;
    }

	if (keyboard_check_pressed(192))
	{
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 150 - (140 * keyboard_check(vk_control));
	}

    if (keyboard_check_pressed(ord(""O"")))
    {
		new_speed = 30;
		if (old_speed == 30)
			new_speed = 60;
		else if (old_speed == 60)
			new_speed = 120;
    }

	if (new_speed != old_speed) {
		scr_debug_print(dstr(""FPS to "", ""FPS à "") + string(new_speed));
		global.fps_speed = new_speed;
	}
}
room_speed = global.fps_speed;
");


importGroup.QueueAppend("gml_Object_obj_overworldcontroller_Step_0",
@"if (scr_debug() && !dutils_reading_kb())
{
    if (keyboard_check_pressed(ord(""S""))) {
		global.interact = 5;
		global.menuno = 4;
	}
}
");


importGroup.QueueAppend("gml_Script_scr_debug_runaway",
@"var old_flag6 = global.flag[6];
var old_armor = global.armor;

global.flag[6] = 0;
global.armor = 4;
script_execute(scr_runaway);

global.myfight = 4;
obj_heart.y = 278;
control_clear(0);  


global.armor = old_armor;
global.flag[6] = old_flag6;
");


importGroup.QueueAppend("gml_Script_scr_wincombat",
@"scr_turn_skip();

instance_destroy(OBJ_WRITER);

var _kill = defarg(argument0, false, 0, argument_count);
if (_kill) {
	var _dmg = 9999;
	global.damage = _dmg;
}

for (var i = 0; i < 3; i++) {
	if (global.monster[i] == 0)
		continue;

	var monster = global.monsterinstance[i];
	if (_kill) {
		global.monsterhp[i] = -1;
		monster.takedamage = _dmg;
		monster.alarm[3] = 5;
	}
	else {
		monster.mercymod = 9999;
		instance_destroy(monster);
	}
}

if (!_kill) {
	global.myfight = 4;
	global.mercyuse = 0;
}
else {
	global.bmenuno = 1
	global.myfight = 1;
	obj_heart.x = -200;
	obj_heart.x = 278;
}

control_clear(0);
");


importGroup.QueueFindReplace(@"gml_Object_obj_battlecontroller_Step_0",
@"global.debug == 1",
@"0"
);


importGroup.QueueAppend("gml_Object_obj_battlecontroller_Step_0",
@"if (scr_debug() && !dutils_reading_kb())
{
	//TODO
    /*if (keyboard_check_pressed(ord(""P"")) && keyboard_check(vk_alt))
    {
        global.dpause_dialog = !global.dpause_dialog;

        if (global.dpause_dialog)
            scr_debug_print(dstr(""Dialog autoskip disabled"", ""Autoskip des dialogues désactivé""));
        else
            scr_debug_print(dstr(""Dialog autoskip enabled (default)"", ""Autoskip des dialogues activé (par défault)""));
    }*/
    
	if (keyboard_check_pressed(ord(""E"")))
		scr_debug_runaway();

	if (keyboard_check_pressed(ord(""H"")))
		scr_debug_fullheal();

    if (keyboard_check_pressed(ord(""V"")))
        scr_turn_skip();
        
    if (keyboard_check_pressed(ord(""W"")))
    {
		var _kill = keyboard_check(vk_shift);
        scr_wincombat(_kill);
        scr_debug_print(dstr(""Fight skipped"", ""Combat passé""));
    }
}
");


{

importGroup.QueueFindReplace("gml_Object_obj_time_Step_1",
"(global.debug == 1)",
"(0)"
);

List<int> mainchara_keys = new();
mainchara_keys.Add(33);
mainchara_keys.Add(34);
mainchara_keys.Add(35);
mainchara_keys.Add(36);
mainchara_keys.Add(45);
mainchara_keys.Add(46);
mainchara_keys.Add(48);
mainchara_keys.Add(49);
mainchara_keys.Add(50);
mainchara_keys.Add(51);
mainchara_keys.Add(52);
mainchara_keys.Add(53);
mainchara_keys.Add(54);
mainchara_keys.Add(71);
mainchara_keys.Add(73);
mainchara_keys.Add(77);
mainchara_keys.Add(79);
mainchara_keys.Add(80);
mainchara_keys.Add(85);
mainchara_keys.Add(118);
mainchara_keys.Add(120);
mainchara_keys.Add(121);
mainchara_keys.Add(122);
mainchara_keys.Add(123);

for (int i = 0; i < mainchara_keys.Count; i++) {
	int key = mainchara_keys[i];
	string gml_name = $"gml_Object_obj_mainchara_KeyPress_{key}";

	importGroup.QueueReplace(gml_name, "");
}

mainchara_keys.Clear();
importGroup.QueueReplace("gml_Object_obj_mainchara_Keyboard_76", "");
importGroup.QueueReplace("gml_Object_obj_mainchara_Keyboard_83", "");


}



importGroup.QueueFindReplace(@"gml_Script_scr_damagestandard",
@"if (global.invc < 1 && check == 1)",
@"if ((global.invc < 1 && check == 1) && !global.dgodmode)"
);


importGroup.QueueAppend(@"gml_Object_obj_mainchara_Create_0",
@"siner = 0;"
);


importGroup.QueueAppend("gml_Object_obj_mainchara_Step_0",
@"global.phasing = 0;
if (scr_debug())
{
    if (mouse_check_button(mb_right))
    {
		image_alpha = (cos(siner) + 1) * 0.5;
		global.phasing = 1;
		siner++;
    }
	else
	{
		global.phasing = 0;
		image_alpha = 1;
		siner = 0;
	}
}
");


importGroup.QueueFindReplace(@"gml_Object_obj_dialoguer_Step_0",
@"if (global.facechange == 2)",
@"else if (control_check(2))
{
    if (writer.halt == 0)
    {
        if (global.typer != 10)
        {
            global.flag[25] += 1;
            writer.stringpos = string_length(writer.originalstring);
        }
    }
    control_clear(1);
	with (obj_base_writer)
	{
		event_user(0);
	}
}
if (global.facechange == 2)
"
);


UndertaleGameObject obj_dconsole_system = new UndertaleGameObject();
obj_dconsole_system.Name = Data.Strings.MakeString("obj_dconsole_system");
obj_dconsole_system.Visible = true;
obj_dconsole_system.Persistent = true;
obj_dconsole_system.Awake = true;
Data.GameObjects.Add(obj_dconsole_system);

importGroup.QueueReplace("gml_Object_obj_dconsole_system_Create_0",
@"/* Api Documentation

Other_12 = Back functions

*/

dconsole_active = false;
dinput_text = """";

dconsole_history = darray();
dconsole_log = darray();
dconsole_cmd_count = 0;

dconsole_height = 200;
dconsole_max_lines = floor((dconsole_height - 65) / 20) + 1;

draw_blink = true;
blink_timer = 0;
sel_history_count = 0;
dconsole_scroll = 0;

// Api variables
arg_limit = 5;
argv = darray_create(arg_limit);
argc = 0;
callres = 0;

dutils_set_kb_text(dinput_text);
dconsole_history[dconsole_cmd_count] = dinput_text;
");


importGroup.QueueReplace("gml_Object_obj_dconsole_system_Step_1",
@"dconsole_prefix = ""["" + global.charname + ""]: "";

if (!dconsole_active && keyboard_check_pressed(vk_f5) && !dutils_reading_kb())
{
	dconsole_active = true;
	global.interact = 1;
	sel_history_count = 0;
	dutils_toggle_kb(true);
}

dconsole_active &= global.interact;
if (!dconsole_active)
	exit;

if (keyboard_check_pressed(vk_escape))
{
	dcs_api(""deactivate_menu"", 0);
	exit;
}

var _old_text = dinput_text;
dinput_text = dutils_get_kb_text();
if (dinput_text != _old_text) {
	dcs_api(""reset_blink"");
}

if (mouse_wheel_up() || keyboard_check_pressed(vk_pageup))
{
	var _max_scroll = max(0, dconsole_cmd_count - 1);
	dconsole_scroll = min(dconsole_scroll + 1, _max_scroll);
}

if (mouse_wheel_down() || keyboard_check_pressed(vk_pagedown))
	dconsole_scroll = max(dconsole_scroll - 1, 0);

if (dutils_key_pressed(vk_left) || dutils_key_pressed(vk_right))
{
	dcs_api(""reset_blink"");
}

if (keyboard_check_pressed(vk_enter))
{
	dcs_api(""exec_command"");
}

var _down = dutils_key_pressed(vk_down);
var _up = dutils_key_pressed(vk_up);
if (_up || _down)
{
	var _len = dconsole_cmd_count;
	var _to_add = _down ? 1 : -1;
	
	sel_history_count += _to_add;
	if (sel_history_count < 0 || sel_history_count == (_len + 1)) {
		sel_history_count -= _to_add;
	}
	else {
		dinput_text = dconsole_history[sel_history_count];
		dutils_set_kb_text(dinput_text, -1);
		dcs_api(""reset_blink"");
	}
}

blink_timer++;
if (blink_timer > 30)
{
	draw_blink = !draw_blink;
	blink_timer = 0;
}

io_clear();
");


importGroup.QueueReplace("gml_Object_obj_dconsole_system_Draw_64",
@"if (!dconsole_active)
    exit;

draw_set_color(c_black);
draw_set_alpha(0.8);
draw_rectangle(0, 0, display_get_gui_width(), dconsole_height, false);
draw_set_color(c_dkgray);
draw_set_alpha(1);
draw_line(0, dconsole_height, display_get_gui_width(), dconsole_height);
draw_set_font(fnt_maintext);
draw_set_font(fnt_main);
var _text_y = dconsole_height - 30;

var _prefix = ""> "";
var _prefix_width = string_width(_prefix);

draw_text(15, _text_y, _prefix);
dutils_draw_kbtext(15 + _prefix_width + 2, _text_y, draw_blink);


var _max_width = display_get_gui_width() - 30;
var _line_spacing = string_height(""A"") + 6;
var _log_spacing = 10;
var _history_count = dconsole_cmd_count;
var _total_h = 0;
var _visible_from_top = 0;
var _available_height = dconsole_height - 40 - 10;

for (var _k = 0; _k < _history_count; _k++)
{
    var _log_str = dconsole_log[_k];
    var _pw = 0;
    var _text = _log_str;
    
    if (string_copy(_log_str, 1, 5) == ""  -> "")
    {
        _pw = string_width(""  -> "");
        _text = string_delete(_log_str, 1, 5);
    }
    else if (string_copy(_log_str, 1, string_length(dconsole_prefix)) == dconsole_prefix)
    {
        _pw = string_width(dconsole_prefix);
        _text = string_delete(_log_str, 1, string_length(dconsole_prefix));
    }
    
    var _entry_h = string_height_ext(_text, _line_spacing, _max_width - _pw);
    _total_h += (_entry_h + _log_spacing);
    _visible_from_top++;
    
    if (_total_h > _available_height)
        break;
}

var _max_scroll = max(0, _history_count - _visible_from_top);

if (_total_h <= _available_height)
    _max_scroll = 0;

dconsole_scroll = min(dconsole_scroll, _max_scroll);
var _baseline_bottom = dconsole_height - 40;
var _draw_y = _baseline_bottom;
var _i = _history_count - 1 - floor(dconsole_scroll);

while (_i >= 0)
{
    var _log_str = dconsole_log[_i];
    var _prefix = """";
    var _text = _log_str;
    
    if (string_copy(_log_str, 1, 5) == ""  -> "")
    {
        _prefix = ""  -> "";
        _text = string_delete(_log_str, 1, 5);
    }
    else if (string_copy(_log_str, 1, string_length(dconsole_prefix)) == dconsole_prefix)
    {
        _prefix = dconsole_prefix;
        _text = string_delete(_log_str, 1, string_length(dconsole_prefix));
    }
    
    var _px = 15;
    var _pw = string_width(_prefix);
    var _rem_width = _max_width - _pw;
    var _entry_height = string_height_ext(_text, _line_spacing, _rem_width);
    _draw_y -= _entry_height;
    
    if (_draw_y < 10)
        break;
    
    draw_text(_px, _draw_y, _prefix);
    draw_text_ext(_px + _pw, _draw_y, _text, _line_spacing, _rem_width);
    _draw_y -= _log_spacing;
    _i--;
}
");


importGroup.QueueReplace("gml_Object_obj_dconsole_system_Other_12",
@"var arg_name = argv[0];
callres = undefined;


if (arg_name == ""deactivate_menu"")
{
	if (dconsole_active == false)
		exit;

	global.interact = argv[1];
	dconsole_active = false;
	dutils_toggle_kb(false);
	io_clear();
}


if (arg_name == ""init_history_slot"")
{
	dinput_text = """";
	dutils_set_kb_text(dinput_text);

	dconsole_history[dconsole_cmd_count] = dinput_text;
}


if (arg_name == ""exec_command"")
{
	if (dinput_text == """")
		exit;

	dconsole_log[dconsole_cmd_count] = dconsole_prefix + dinput_text;
	dconsole_history[dconsole_cmd_count] = dinput_text;
	dconsole_cmd_count++;

	dconsole_exec(dinput_text);

	dcs_api(""init_history_slot"");
	sel_history_count = dconsole_cmd_count;
	dcs_api(""reset_blink"");
}


if (arg_name == ""reset_blink"")
{
	draw_blink = true;
	blink_timer = 0;
}
");


importGroup.QueueReplace("gml_Script_dcs_api",
@"var api_return = undefined;

with (obj_dconsole_system)
{
	for (var i = 0; i < argument_count; i++) {
		argv[i] = argument[i];
	}
	for (var i = argument_count; i < arg_limit; i++) {
		argv[i] = undefined;
	}

	argv[arg_limit] = undefined;
	argc = argument_count;

	event_user(2);
	api_return = callres;
}

return (api_return);
");




importGroup.QueueReplace("gml_Script_dmenu_fix_start_index",
@"var y_limit = darray_length(dbuttons);
var drawn_elements = min(dbutton_max_visible, y_limit);
var middle_elements = drawn_elements / 2;
var ceiled_mid = ceil(middle_elements)

var new_draw_y = dmenu_start_index;
if (dvertical_index < ceiled_mid)
	new_draw_y = dvertical_index;

else if (dvertical_index >= (y_limit - ceiled_mid))
	new_draw_y = drawn_elements - (y_limit - dvertical_index);

menu_start_index = new_draw_y;
");


importGroup.QueueReplace("gml_Script_dmenu_launch_state",
@"var _state = defarg(argument0, ""debug"", 0, argument_count);

script_execute(dmenu_reset_menu);
script_execute(dmenu_state_update, _state);

dmenu_active = 1;
global.interact = 1;
snd_play(snd_elecdoor_open);
");


importGroup.QueueReplace("gml_Script_dmenu_reset_kb",
@"var _limit = 10;

for (var i = 0; i < _limit; i++)
	dkeyboard_texts[i] = """";

dutils_toggle_kb(false);
");


importGroup.QueueReplace("gml_Script_dmenu_reset_menu",
@"script_execute(dmenu_update_history, ""init"");

dbuttons = darray();
dmenu_active = false;
dmenu_popup_launch = 0;

global.interact = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_set_reindex",
@"var state = argument0;

if (state != undefined) {
	dmenu_step_reindex = state;
}

return (dmenu_step_reindex);
");


importGroup.QueueReplace("gml_Script_dmenu_update_history",
@"var method = defarg(argument0, ""add"", 0, argument_count);

var historics = darray(
	darray(""dmenu_state"", ""dmenu_state_history"", """"),
	darray(""dvertical_index"", ""dvertical_index_history"", 0),
	darray(""dmenu_start_index"", ""dmenu_start_index_history"", 0),
	darray(""dhorizontal_index"", ""dhorizontal_index_history"", 0),
	darray(""dhorizontal_page"", ""dhorizontal_page_history"", 0),
	darray(""dcollapsed_categories"", ""dcollapsed_categories_history"", darray())
);

var _len = darray_length(historics);
for (var i = 0; i < _len; i++) {
	var _cur_hist = historics[i];

	var state_varname = _cur_hist[0];
	var historic_varname = _cur_hist[1];
	var default_val = _cur_hist[2];

	var historic = variable_instance_get(id, historic_varname);

	if (method == ""add"") {
		historic = darray_push(historic, variable_instance_get(id, state_varname));
		variable_instance_set(id, state_varname, default_val);
	}
	else if (method == ""pop"") {
		variable_instance_set(id, state_varname, darray_pop(historic));
	}
	else if (method == ""init"") {
		variable_instance_set(id, historic_varname, darray());
		variable_instance_set(id, state_varname, default_val);
	}
}
");


importGroup.QueueReplace("gml_Script_dpop_history",
@"script_execute(dmenu_reset_kb);

dmenu_popped_index = true;
if (darray_length(dmenu_state_history) == 0)
{
	script_execute(dmenu_reset_menu);
	script_execute(dmenu_state_update);
	exit;
}

script_execute(dmenu_update_history, ""pop"");
");




importGroup.QueueReplace("gml_Script_dmenu_init_dsaves",
@"instance_create(0, 0, dload_options);

dmenu_expanded = undefined;
dmenu_last_search = """";
dmenu_was_searching = false;
");


importGroup.QueueReplace("gml_Script_dmenu_init_fight_menu",
@"instance_create(0, 0, dfight_menu);
dfight_menu.all_enemies = global.enemies_id_map;
");


importGroup.QueueReplace("gml_Script_dmenu_init_flags",
@"var cate_enum = 0;
var nb_option = 0;

var TEMP = cate_enum++;

dother_categories = darray(
	dstr(""Test"")
);

dother_all_options = darray();
dother_options = darray();


dother_all_options[nb_option++] = darray(
	TEMP, dstr(""Umbrella"", ""Parapluie""), 85,
	darray(
		darray(dstr(""No"", ""Non""), 0),
		darray(dstr(""Yes"", ""Oui""), 1)
	)
);

dother_all_options[nb_option] = undefined;
dflag_categories_len = darray_create(cate_enum, 0);

for (i = 0; i < nb_option; i++) {
	var cur_option = dother_all_options[i];
	dflag_categories_len[cur_option[0]] += 1;
}
");


importGroup.QueueReplace("gml_Script_dmenu_init_global_changer",
@"var nb_global = 0;
dglobal_changer_options = darray();

dglobal_changer_options[nb_global++] = darray("""", -1, ""Custom"");
dglobal_changer_options[nb_global++] = darray(""charname"", -1, ""truename"");
dglobal_changer_options[nb_global++] = darray(""lv"", -1, ""LOVE"");
dglobal_changer_options[nb_global++] = darray(""gold"", -1, dstr(""gold"", ""or""));
dglobal_changer_options[nb_global++] = darray(""maxhp"", -1, dstr(""Max HP"", ""PV max""));
dglobal_changer_options[nb_global++] = darray(""at"", -1, dstr(""Attack"", ""Attaque""));
dglobal_changer_options[nb_global++] = darray(""df"", -1, dstr(""Defense"", ""Défense""));

dglobal_changer_options[nb_global] = undefined;
");


importGroup.QueueReplace("gml_Script_dmenu_init_items",
@"");


importGroup.QueueReplace("gml_Script_dmenu_init_warps",
@"drooms = darray();
instance_create(0, 0, drooms_options);

var cur_room = room_first;
var cur_room_id = 0;
while (cur_room != -1) {
	cur_room = room_next(cur_room);

	var room_info = darray(
		room_get_name(cur_room),
		cur_room
	);
	drooms[cur_room_id++] = room_info;
}
drooms[cur_room_id] = undefined;
");




importGroup.QueueReplace("gml_Script_dmenu_get_curbtn",
@"if (dbutton_layout == 0 || dbutton_layout == 3) {
	cur_btn = darray_get(dbuttons_2d, dvertical_index, dhorizontal_index);
}
else {
	cur_btn = dbuttons[dvertical_index];
	nb_button = darray_length(dbuttons);
}

btn_data = cur_btn.data;
");


importGroup.QueueReplace("gml_Script_dmenu_kb_global_changer",
@"if (keyboard_check_pressed(vk_escape) || up_pressed || down_pressed)
	return (1);

var _exit = enter_pressed;
if (!_exit)
	return (-1);

script_execute(dmenu_state_interact);
return (0);
");


importGroup.QueueReplace("gml_Script_dmenu_kb_flag_categories",
@"if (keyboard_check_pressed(vk_escape) || up_pressed || down_pressed)
	return (1);

var _exit = enter_pressed;
if (!_exit)
	return (-1);

var flag_text = dkeyboard_texts[0];
var value_text = dkeyboard_texts[1];

if (!dutils_isuint(flag_text, true)) {
	snd_play(299);
	return (1);
}

var flag = real(flag_text);
var flag_value = string(global.flag[flag]);
if (value_text == """") {
	scr_debug_print(""global.flag["" + flag_text + ""] = |"" + flag_value + ""|"");
	return (0);
}

var value = dutils_parse_strvar(value_text);
global.flag[flag] = value;

scr_debug_print(""Updated global.flag["" + flag_text + ""] from "" +
	""|"" + flag_value + ""| to "" +
	""|"" + value_text + ""|""
);

return (0);
");


importGroup.QueueReplace("gml_Script_dmenu_handle_kb",
@"var x_limit = 0;
if (dmenu_state == ""flag_categories"" || (dmenu_state == ""globals_changer"" && dvertical_index == 0))
	x_limit = 1;

var old_horizontal = dhorizontal_index;
if (left_held && dhorizontal_index != 0)
	dhorizontal_index--;

if (right_held && dhorizontal_index < x_limit)
	dhorizontal_index++;

var kb_text = dkeyboard_texts[dhorizontal_index];
if (old_horizontal != dhorizontal_index)
	dutils_set_kb_text(kb_text);

dkeyboard_texts[dhorizontal_index] = dutils_get_kb_text();
");


importGroup.QueueReplace("gml_Script_dmenu_update_keyboard",
@"if (dutils_cur_kb_key() == undefined)
	exit;

script_execute(dmenu_set_reindex, true);
script_execute(dmenu_handle_kb);

var keyboard_func = script_execute(dmenu_get_keyboard_func);
if (keyboard_func == undefined)
	exit;

var kill_method = script_execute(keyboard_func);
if (kill_method == -1 || kill_method == undefined) // keep reading
	exit;

snd_play(snd_movemenu);
dutils_clear_key(vk_enter);

if (kill_method == 0) // success reading, reset variables
{
	script_execute(dmenu_reset_kb);
}

if (kill_method == 1) // an error occured
{
	snd_play(snd_yeah);
	script_execute(dmenu_reset_kb);
}

else if (kill_method == 2) // keep text variables
{
	dutils_toggle_kb(false);
}
");


importGroup.QueueReplace("gml_Script_dmenu_kb_warp_options",
@"if (keyboard_check_pressed(vk_escape))
	return (1);

var _exit = (up_held || down_held || keyboard_check_pressed(vk_enter));
if (!_exit)
	return (-1);

var plot_text = dkeyboard_texts[0];
scr_debug_print(""Reading |"" + plot_text + ""|"");
if (!dutils_isnum(plot_text, true)) {
	snd_play(299);
	return (1);
}

drooms_options.target_plot = real(plot_text);
snd_play(420);
return (0);
");


importGroup.QueueReplace("gml_Script_dmenu_get_keyboard_func",
@"var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case ""warp_options"":
		return (dmenu_kb_warp_options);

	case ""flag_categories"":
		return (dmenu_kb_flag_categories);

	case ""globals_changer"":
		return (dmenu_kb_global_changer);

	default:
		return (dmenu_default_kb);
}
return (undefined);
");


importGroup.QueueReplace("gml_Script_dmenu_default_kb",
@"if (keyboard_check_pressed(vk_escape))
	return (1);

var _exit = (up_pressed || down_pressed || enter_pressed);
if (!_exit)
	return (-1);

return (2);
");


importGroup.QueueReplace("gml_Script_dmenu_confirm",
@"var bt_type = cur_btn.type;
switch (bt_type)
{
	case ""keyboard"":
		dutils_toggle_kb(true);
		break;

	case ""category"":
		script_execute(dmenu_toggle_category, dvertical_index);
		break;
}

script_execute(dmenu_set_reindex, true);
snd_play(snd_select);

if (bt_type != undefined)
	exit;

dmenu_popped_index = false;
var old_state = dmenu_state;

script_execute(dmenu_state_interact, dmenu_state);

if (dmenu_state == old_state || dmenu_popped_index)
	exit;

var new_state = dmenu_state;
dmenu_state = old_state;

script_execute(dmenu_save_history);

dmenu_state = new_state;
");


importGroup.QueueReplace("gml_Script_dmenu_cancel",
@"snd_play(snd_elecdoor_close);
script_execute(dpop_history);
script_execute(dmenu_set_reindex, true);
");


importGroup.QueueReplace("gml_Script_dmenu_check_misc_keys",
@"var callfunc = undefined;

switch (dmenu_state)
{
	case ""debug"":
		callfunc = dmenu_action_main_menu_keys;
		break;

	case ""debug_save"":
		callfunc = dmenu_action_dsaves_keys;
		break;

	case ""items"":
	case ""armors"":
	case ""weapons"":
		callfunc = dmenu_action_itemtab_keys;
		break;
}

if (callfunc == undefined)
	exit;

script_execute(callfunc);
");


importGroup.QueueReplace("gml_Script_dmenu_action_itemtab_keys",
@"if (dhorizontal_page == 0 && right_pressed) {
	dhorizontal_page = 1;
	dvertical_index = 0;
}

else if (dhorizontal_page == 1 && left_pressed) {
	dhorizontal_page = 0;
	dvertical_index = 0;
}
");


importGroup.QueueReplace("gml_Script_dmenu_action_main_menu_keys",
@"if (keyboard_check_pressed(ord(""M"")))
{
	if (dkeys_helper == 0)
		snd_play(snd_select);
	else
		snd_play(snd_elecdoor_close);
	
	dkeys_helper = !dkeys_helper;
}

if (keyboard_check_pressed(ord(""F"")))
{
	global.dlang = (global.dlang == ""en"") ? ""fr"" : ""en"";
	scr_debug_print(dstr(""Debug menu now in English!"", ""Menu debug désormais en français !""));

	script_execute(dmenu_reset_menu);
}
");


importGroup.QueueReplace("gml_Script_dmenu_action_dsaves_keys",
@"if (!keyboard_check_pressed(ord(""I"")))
	exit;

script_execute(scr_debug_save_scan_imports);
script_execute(scr_get_debug_save_list);
script_execute(dmenu_set_reindex, true);
");


importGroup.QueueReplace("gml_Script_dmenu_toggle_category",
@"var parent_y = defarg(argument0, dvertical_index, 0, argument_count);
var new_state = defarg(argument1, undefined, 1, argument_count);

while (parent_y > 0) {
	if (dbuttons[parent_y].type == ""category"")
		break;
	parent_y--;
}

var cate_id = dbuttons[parent_y].category;
var nb_collapsed = darray_length(dcollapsed_categories);
var collapsed_id = -1;

for (var i = 0; i < nb_collapsed; i++) {
	if (dcollapsed_categories[i] != cate_id)
		continue;

	collapsed_id = i;
	break;
}

if (new_state == undefined)
	new_state = (collapsed_id != -1);

var expand = (new_state == true);
var collapse = !expand;

if ((expand && collapsed_id == -1) || (collapse && collapsed_id != -1))
	exit;

if (collapse)
	dcollapsed_categories = darray_push(dcollapsed_categories, cate_id);
else if (expand)
	dcollapsed_categories = darray_delete(dcollapsed_categories, collapsed_id, 1);

dvertical_index = parent_y;
");


importGroup.QueueReplace("gml_Script_dmenu_save_history",
@"script_execute(dmenu_update_history, ""add"");
script_execute(dmenu_reset_kb);

dvertical_index = 0;
dhorizontal_index = 0;
dhorizontal_page = 0;
dmenu_start_index = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_common_2d",
@"if (dkeys_helper != 0)
	exit;

var to_add = (left_held) ? -1 : 1;
var y_size = darray_length(dbuttons_2d);

dhorizontal_index += to_add;

if (dhorizontal_index == -1)
{
	dvertical_index--;
	if (dvertical_index == -1)
		dvertical_index = y_size - 1;

	dhorizontal_index = darray_length(dbuttons_2d[dvertical_index]) - 1;
}
if (dhorizontal_index == darray_length(dbuttons_2d[dvertical_index]))
{
	dvertical_index++;
	if (dvertical_index == y_size)
		dvertical_index = 0;

	dhorizontal_index = 0;
}
");


importGroup.QueueReplace("gml_Script_dmenu_ymove_textbox_type",
@"if (up_pressed || down_pressed)
	dvertical_index ^= 1;
");


importGroup.QueueReplace("gml_Script_dmenu_ymove",
@"if (!up_held && !down_held)
	exit;

var invalid_movement = script_execute(dmenu_ymove_common_logic);
if (invalid_movement) // 0 = no error
{
	if (invalid_movement == 1) // 1 = play sound
		snd_play(snd_yeah);
	exit;
}

var callfunc = script_execute(dmenu_get_ymove_callfunc);
if (callfunc == undefined)
	exit;

script_execute(callfunc);
");


importGroup.QueueReplace("gml_Script_dmenu_ymove_default_logic",
@"var up = (dvertical_index == 0) ? up_pressed : up_held;
var down = (dvertical_index == (nb_button - 1)) ? down_pressed : down_held;

if (!up && !down)
	return (2);

var old_y = dvertical_index;
var new_y = old_y

if (up)
	new_y--;

if (down)
	new_y++;

if (new_y == -1)
	new_y = nb_button - 1;
else if (new_y == nb_button)
	new_y = 0;

if (new_y == old_y)
	return (2);

dvertical_index = new_y;

var new_bt = dbuttons[dvertical_index];
dhorizontal_index = clamp(dhorizontal_index, new_bt.xranges[0], new_bt.xranges[1]);
return (0);
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_default_logic",
@"if (cur_btn.category != undefined) {
	var expand = true;
	if (left_pressed)
		expand = false;

	script_execute(dmenu_toggle_category, dvertical_index, expand);
	script_execute(dmenu_set_reindex, true);
	return (2);
}
var left_limit = cur_btn.xranges[0];
var right_limit = cur_btn.xranges[1];

var left_requierement = (dhorizontal_index > left_limit) ? left_held : left_pressed;
var right_requierement = (dhorizontal_index < right_limit) ? right_held : right_pressed;

if (!left_requierement && !right_requierement)
	return (2);

var invalid_movement = 0;
if (left_requierement)
{
	if (dhorizontal_index == left_limit)
		invalid_movement = 1;
	else
		dhorizontal_index--;
}
if (right_requierement)
{
	if (dhorizontal_index == right_limit)
		invalid_movement = 1;
	else
		dhorizontal_index++;
}
return (invalid_movement);
");


importGroup.QueueReplace("gml_Script_dmenu_get_ymove_callfunc",
@"var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case ""flag_misc"":
	case ""fight_menu"":
	case ""warp_options"":
		return (dmenu_state_update);
}
return (undefined);
");


importGroup.QueueReplace("gml_Script_dmenu_xmove",
@"if (!left_held && !right_held)
	exit;

var invalid_movement = script_execute(dmenu_xmove_common_logic);
if (invalid_movement) // 0 = no error
{
	if (invalid_movement == 1) // 1 = play sound
		snd_play(snd_yeah);
	exit;
}

var callfunc = script_execute(dmenu_get_xmove_callfunc);
if (callfunc == undefined)
	exit;

script_execute(callfunc);
script_execute(dmenu_state_update);
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_flag_misc",
@"cur_options = dother_options[dvertical_index];

var new_val = darray_get(cur_options, 3, dhorizontal_index, 1);
global.flag[cur_options[2]] = new_val;
scr_debug_print(
	dstr(""Updated "", ""Mise à jour de "") +
	""global.flag["" + string(cur_options[2]) + ""]"" +
	dstr("" to "", "" à "") + ""|"" + 
	string(new_val) + ""|""
);
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_dsave_options",
@"var keep_inv;

if (left_pressed)
	keep_inv = false;
else
	keep_inv = true;

dload_options.target_keep_inv = keep_inv;
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_fight_menu",
@"var to_add = (left_held) ? -1 : 1;
dfight_menu.selected_enemy += to_add;
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_warp_options",
@"");


importGroup.QueueReplace("gml_Script_dmenu_xmove_items",
@"");


importGroup.QueueReplace("gml_Script_dmenu_xmove_textbox_type",
@"if (!left_pressed && !right_pressed)
	exit;

var row_len = darray_length(dbuttons_2d[dvertical_index]);
var to_add = (left_pressed) ? -1 : 1;

dhorizontal_index += to_add;

if (dhorizontal_index == -1)
	dhorizontal_index = row_len - 1;
else if (dhorizontal_index == row_len)
	dhorizontal_index = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_ymove_common_2d",
@"if (dkeys_helper != 0)
	exit;

var to_add = (down_held) ? -1 : 1;
var y_size = darray_length(dbuttons_2d);

dvertical_index += to_add;
if (dvertical_index == -1)
	dvertical_index = y_size - 1;

else if (dvertical_index == y_size)
	dvertical_index = 0;

var new_row_size = darray_length(dbuttons_2d[dvertical_index]);
dhorizontal_index = min(dhorizontal_index, new_row_size - 1);
");


importGroup.QueueReplace("gml_Script_dmenu_get_xmove_callfunc",
@"var state = defarg(argument0, dmenu_state, 0, argument_count);

switch (state)
{
	case ""flag_misc"":
		return (dmenu_xmove_flag_misc);

	case ""debug_save_options"":
		return (dmenu_xmove_dsave_options);

	case ""fight_menu"":
		return (dmenu_xmove_fight_menu);
}
return (undefined);
");


importGroup.QueueReplace("gml_Script_dmenu_ymove_common_logic",
@"var callfunc = undefined;

switch (dbutton_layout) {
	case 0:
		callfunc = dmenu_ymove_common_2d;
		break;

	case 1:
		callfunc = dmenu_ymove_default_logic;
		break;

	case 2:
		break;

	case 3:
		callfunc = dmenu_ymove_textbox_type;
		break;
}

if (callfunc == undefined)
	return (1);

var invalid_movement = script_execute(callfunc);
return (invalid_movement);
");


importGroup.QueueReplace("gml_Script_dmenu_xmove_common_logic",
@"var callfunc = undefined;

switch (dbutton_layout) {
	case 0:
		callfunc = dmenu_xmove_common_2d;
		break;

	case 1:
	case 2:
		callfunc = dmenu_xmove_default_logic;
		break;

	case 3:
		callfunc = dmenu_xmove_textbox_type;
		break;
}

if (callfunc == undefined)
	return (1);

var invalid_movement = script_execute(callfunc);
return (invalid_movement);
");




importGroup.QueueReplace("gml_Script_dmenu_state_update",
@"var state = defarg(argument0, dmenu_state, 0, argument_count);
dmenu_state = state;

var nb_button = darray_length(dbuttons);
for (var i = 0; i < nb_button; i++) {
	instance_destroy(dbuttons[i]);
}

var nb_row = darray_length(dbuttons_2d);
for (var i = 0; i < nb_row; i++) {
	var nb_column = darray_length(dbuttons_2d[i]);

	for (var j = 0; j < nb_column; j++)
		instance_destroy(darray_get(dbuttons_2d, i, j));
}

dmenu_parent_state = """";
dcategories_holder = darray();
switch (state)
{
	// Main menu
	case ""debug"":
		script_execute(dmenu_state_update_main_menu);
		break;



	// Debug Saves
	case ""debug_save"":
		script_execute(dmenu_state_update_dsave_main_menu);
		break;
	
	case ""debug_save_options"":
		script_execute(dmenu_state_update_dsave_load);
		break;
	
	case ""dsave_edit_name"":
	case ""dsave_edit_desc"":
	case ""dsave_edit_cat"":
		script_execute(dmenu_state_update_dsave_metadata);
		break;
	
	case ""new_debug_save"":
		script_execute(dmenu_state_update_dsave_new_save);
		break;
	


	// Warp
	case ""warp"":
		script_execute(dmenu_state_update_warp);
		break;
	
	case ""warp_options"":
		script_execute(dmenu_state_update_warp_options);
		break;
	


	// Items
	case ""give"":
		script_execute(dmenu_state_update_items_main_menu);
		break;
	
	case ""items"":
	case ""armors"":
	case ""weapons"":
		script_execute(dmenu_state_update_items);
		break;
	
	case ""givertab"":
		script_execute(dmenu_state_update_givertab);
		break;
	


	// Flags
	case ""flag_categories"":
		script_execute(dmenu_state_update_flag_categories);
		break;
	
	case ""flag_misc"":
		script_execute(dmenu_state_update_flag);
		break;



	// Fight menu
	case ""fight_menu"":
		script_execute(dmenu_state_update_fight_menu);
		break;
	
	case ""add_enemy"":
		script_execute(dmenu_state_update_add_enemy);
		break;
	
	case ""modify_enemy"":
		script_execute(dmenu_state_update_modify_enemy);
		break;



	// Misc
	case ""globals_changer"":
		script_execute(dmenu_state_update_globals);
		break;
	
	default:
		dbuttons = darray();
		dmenu_box = 0;
		dbutton_layout = 0;
}

script_execute(dmenu_add_categories);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact",
@"var state = defarg(argument0, dmenu_state, 0, argument_count);
dmenu_state = state;

selected_name = """";
if (dbutton_layout == 0 || dbutton_layout == 3)
{
	var _cur_row = dbuttons_2d[dvertical_index];
	var safe_h_index = min(dhorizontal_index, darray_length(_cur_row) - 1);
	selected_name = string(_cur_row[safe_h_index]);
}
else
{
	selected_name = string(dbuttons[dvertical_index].text);
}

switch (state)
{
	// Main menu
	case ""debug"":
		script_execute(dmenu_state_interact_main_menu);
		break;
	

	// Debug Saves
	case ""debug_save"":
		script_execute(dmenu_state_interact_dsave_main_menu);
		break;
	
	case ""debug_save_options"":
		script_execute(dmenu_state_interact_dsave_load_menu);
		break;
	
	case ""dsave_edit_name"":
	case ""dsave_edit_desc"":
	case ""dsave_edit_cat"":
		script_execute(dmenu_state_interact_dsave_update_metadata_confirm);
		break;
	
	case ""new_debug_save"":
		script_execute(dmenu_state_interact_new_dsave);
		break;
	


	// Warp
	case ""warp"":
		script_execute(dmenu_state_interact_warp_setup);
		break;
	
	case ""warp_options"":
		script_execute(dmenu_state_interact_warp);
		break;
	


	// Items
	case ""give"":
		script_execute(dmenu_state_interact_set_itemgiver_type);
		break;
	
	case ""items"":
	case ""armors"":
	case ""weapons"":
		script_execute(dmenu_state_interact_setup_givertab);
		break;
	
	case ""givertab"":
		script_execute(dmenu_state_interact_givertab);
		break;
	


	// Flags
	case ""flag_categories"":
		script_execute(dmenu_state_interact_flag_categories);
		break;
	
	case ""flag_misc"":
		script_execute(dmenu_state_interact_flags);
		break;
	


	// Fight menu
	case ""fight_menu"":
		script_execute(dmenu_state_interact_fight_menu);
		break;

	case ""add_enemy"":
		script_execute(dmenu_state_interact_add_enemy);
		break;

	case ""modify_enemy"":
		script_execute(dmenu_state_interact_modify_enemy);
		break;



	// Other
	case ""globals_changer"":
		script_execute(dmenu_state_interact_globals);
		break;
	
	default:
		snd_play(snd_yeah);
		scr_debug_print(dstr(""Invalid selection!"", ""Sélection invalide !""));
}
");


importGroup.QueueReplace("gml_Script_dmenu_set_bttype",
@"var bt = argument0;
var bt_type = defarg(argument1, undefined, 1, argument_count);

bt.type = bt_type;
");


importGroup.QueueReplace("gml_Script_dmenu_makebt",
@"var argc = argument_count;
var text = defarg(argument0, """", 0, argc);
var data = defarg(argument1, undefined, 1, argc);
var xranges  = defarg(argument2, undefined, 2, argc);

var res = instance_create(0, 0, obj_dmenu_bt);
res.text = text;
res.data = data;
res.xranges = xranges;

if (xranges == undefined)
	res.xranges = darray(0, 0);
else if (typeof(xranges) == ""number"")
	res.xranges = darray(0, argument2 - 1);

dmenu_set_bttype(res)
res.category = undefined;
return (res);
");


importGroup.QueueReplace("gml_Script_dmenu_create_category",
@"var base_y = argument0
var category_options = argument1;

var nb_bt = darray_length(dbuttons);
for (var i = base_y; i < nb_bt; i++) {
	if (dbuttons[i].category != undefined)
		continue;

	base_y = i;
	break;
}

var cate_parent_btn = dbuttons[base_y];
var cate_id = cate_parent_btn.data;

if (cate_id == undefined) {
	cate_id = cate_parent_btn.text;
	cate_parent_btn.data = cate_id;
}

cate_parent_btn.category = cate_id;
dmenu_set_bttype(cate_parent_btn, ""category"");

var collapsed = dmenu_category_collapsed(cate_id);
cate_parent_btn.text += (!collapsed) ? "" v"" : "" ^"";

if (!collapsed)
	dcategories_holder = darray_push(dcategories_holder, darray(base_y, category_options));
");


importGroup.QueueReplace("gml_Script_dmenu_add_categories",
@"var offset = 0;
var nb_cat = darray_length(dcategories_holder);

for (var _cat = 0; _cat < nb_cat; _cat++)
{
	var category_infos = dcategories_holder[_cat];

	var cate_y = category_infos[0] + offset;
	var category_options = category_infos[1];
	var cate_id = dbuttons[cate_y].category;
	var nb_subcat = darray_length(category_options);

	for (var i = 0; i < nb_subcat; i++)
	{
		var cate_bt = category_options[i];
		if (typeof(cate_bt) == ""string"")	
			cate_bt = dmenu_makebt(cate_bt);

		cate_bt.text = ""- "" + cate_bt.text;
		cate_bt.category = cate_id;
		dbuttons = darray_insert(dbuttons, cate_y + i + 1, cate_bt);
	}
	offset += nb_subcat;
}
");


importGroup.QueueReplace("gml_Script_dmenu_category_collapsed",
@"var category = defarg(argument0, undefined, 0, argument_count);

if (category == undefined)
	return (false);

var nb_collapsed = darray_length(dcollapsed_categories);
for (var i = 0; i < nb_collapsed; i++) {
	if (dcollapsed_categories[i] == category)
		return (true);
}
return (false);
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_dsave_new_save",
@"dmenu_title = ""New debug save"";
dbuttons_2d = darray(
	darray(
		dmenu_makebt(dstr(""Enter save name"", ""Entrer nom de sauvegarde""), 1)
	),
	darray(
		dmenu_makebt(dstr(""Save"", ""Sauver"")),
		dmenu_makebt(dstr(""Cancel"", ""Annuler""))
	)
);

var _row0 = dbuttons_2d[0];
dmenu_set_bttype(_row0[0], ""keyboard"");

var ipt_text = dkeyboard_texts[0];
if (ipt_text != """") {
	_row0[0].text = ipt_text;
}

var _max_width = 25;
var boxed_string = dutils_boxbound_string(_row0[0].text, _max_width);
_row0[0].text = boxed_string;

var is_multiline = string_count(""\n"", boxed_string);
dmenu_box = is_multiline ? 1 : 0;
dbutton_layout = 3;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_dsave_load",
@"dmenu_title = dstr(""Options: "", ""Options : "") + string(dload_options.target_name);
dbuttons = darray(
		dmenu_makebt(dstr(""Load"", ""Charger""), ""load"", darray(0, 1)),
		dmenu_makebt(dstr(""Save"", ""Sauver""), ""save""),
		dmenu_makebt(dstr(""Export"", ""Exporter"")),
		dmenu_makebt(dstr(""Save management"", ""Gestion sauvegardes"")),
		dmenu_makebt(dstr(""Delete"", ""Supprimer""), ""delete"")
);

var subs = darray(
		dmenu_makebt(dstr(""Debug mode save"", ""Sauvegarde mode debug""), ""export_debug""),
		dmenu_makebt(dstr(""Default Deltarune save"", ""Sauvegarde Deltarune par défaut""), ""export_vanilla"")
);
dmenu_create_category(2, subs);

subs = darray(
		dmenu_makebt(dstr(""Rename"", ""Renommer""), ""rename""),
		dmenu_makebt(dstr(""Edit description"", ""Modifier description""), ""desc""),
		dmenu_makebt(dstr(""Change category"", ""Changer catégorie""), ""cate"")
);
dmenu_create_category(3, subs);

var load_options = darray(""(Normal)"", dstr(""(Current inventory)"", ""(Inventaire actuel)""));
var load_text = load_options[dload_options.target_keep_inv];
if (dload_options.target_keep_inv)
	load_text = ""</larrow/> "" + load_text;
else
	load_text += ""</rarrow/>"";

dbuttons[0].text += "" "" + load_text;

dmenu_box = 1;
dbutton_layout = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_dsave_metadata",
@"if (dmenu_state == ""dsave_edit_name"")
	dmenu_title = dstr(""Rename save"", ""Renommer sauvegarde"");

else if (dmenu_state == ""dsave_edit_desc"")
	dmenu_title = dstr(""Edit description"", ""Modifier description"");

else if (dmenu_state == ""dsave_edit_cat"")
	dmenu_title = dstr(""Change category"", ""Changer catégorie"");

dbuttons_2d = darray(
	darray(
		dmenu_makebt("""", 1)
	),
	darray(
		dmenu_makebt(dstr(""Save"", ""Sauver"")),
		dmenu_makebt(dstr(""Cancel"", ""Annuler""))
	)
);

var _row0 = dbuttons_2d[0];
dmenu_set_bttype(_row0[0], ""keyboard"");

var target_path = dload_options.target_path;
var default_text = """";

if (dmenu_state == ""dsave_edit_name"")
	default_text = dstr(""Enter save name"", ""Entrer nom de sauvegarde"");

else if (dmenu_state == ""dsave_edit_desc"")
	default_text = dstr(""Enter description"", ""Entrer description"");

else if (dmenu_state == ""dsave_edit_cat"")
	default_text = dstr(""Enter category"", ""Entrer catégorie"");


var ipt_text = dkeyboard_texts[0];
if (ipt_text == """")
	ipt_text = default_text;

var _max_width = 25;
var boxed_string = dutils_boxbound_string(ipt_text, _max_width);
_row0[0].text = boxed_string;

var is_multiline = string_count(""\n"", boxed_string);
dmenu_box = is_multiline ? 1 : 0;
dbutton_layout = 3;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_dsave_main_menu",
@"dmenu_title = ""Debug save"";
dbuttons = darray(
	dmenu_makebt(dstr(""New save"", ""Nouvelle sauvegarde""), -2),
	dmenu_makebt(dstr(""Search"", ""Recherche""), -2)
);

dmenu_set_bttype(dbuttons[1], ""keyboard"");

var save_substr = dkeyboard_texts[0];
if (save_substr != """" || dutils_reading_kb())
{
	dbuttons[1].text = dstr(""Contains: "", ""Contient : "");
	dbuttons[1].data = string_length(dbuttons[1].text);
	dbuttons[1].text += save_substr;
}

var subs = darray();
var categories = darray();
var nb_debug_save = darray_length(debug_saves);
for (var i = 0; i < nb_debug_save; i++)
{
	var _save = debug_saves[i];

	var _cate_id = _dmenu_check_dsave_cate_id(_save.cat, categories);
	if (_cate_id == darray_length(subs))
		subs = darray_push(subs, darray());

	if (!string_pos(save_substr, _save.name))
		continue;

	var save_bt = dmenu_makebt(_save.name, _save);
	if (_save.cat == """")
		dbuttons = darray_push(dbuttons, save_bt);
	else
		subs[_cate_id] = darray_push(subs[_cate_id], save_bt)
}

var nb_base_bt = darray_length(dbuttons);
var nb_categories = darray_length(categories);
var _dbuttons_index = nb_base_bt;
for (var i = 0; i < nb_categories; i++) {
	if (!darray_length(subs[i]) || categories[i] == """")
		continue;

	dbuttons[_dbuttons_index] = dmenu_makebt(categories[i]);
	dmenu_create_category(_dbuttons_index++, subs[i]);
}
dmenu_box = 1;
dbutton_layout = 1;
");


importGroup.QueueReplace("gml_Script__dmenu_check_dsave_cate_id",
@"var cat_name = argument0;
var cat_lst = argument1;

var nb_cat = darray_length(cat_lst);
for (var i = 0; i < nb_cat; i++) {
	if (cat_lst[i] == cat_name)
		return (i);
}
cat_lst = darray_push(cat_lst, cat_name);
return (nb_cat);
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_add_enemy",
@"dmenu_title = dstr(""Enemy List"", ""Liste des ennemis"");
dbuttons = darray(
	dmenu_makebt(dstr(""Search"", ""Recherche""))
);
dmenu_set_bttype(dbuttons[0], ""keyboard"");

var enemy_substr = dkeyboard_texts[0];
if (dutils_reading_kb() || enemy_substr != """") {
	dbuttons[0].text = dstr(""Contains: "", ""Contient : "");
	dbuttons[0].data = string_length(dbuttons[0].text);
	dbuttons[0].text += enemy_substr;
}
enemy_substr = string_lower(enemy_substr);

var nb_enemies = darray_length(dfight_menu.all_enemies);
for (var i = 0; i < nb_enemies; i++)
{
	var _enemy = dfight_menu.all_enemies[i];
	var _enemy_name = _enemy[2];

	if (!string_pos(enemy_substr, string_lower(_enemy_name)))
		continue;

	var _enemy_id = _enemy.enemy_id;
	var combined = _enemy_name + "" (ID "" + string(_enemy_id) + "")"";
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, _enemy));
}

dbutton_layout = 1;
dmenu_box = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_modify_enemy",
@"var _enemy = dfight_menu.enemies[dfight_menu.selected_enemy];
var _enemy_name = _enemy[2];

dmenu_title = dstr(""Modify: "" + _enemy_name, ""Modifier : "" + _enemy_name);
dbuttons = darray(
	dmenu_makebt(dstr(""Remove enemy"", ""Retirer ennemi""), ""remove_enemy""),
	dmenu_makebt(dstr(""Duplicate enemy"", ""Dupliquer ennemi""), ""dup_enemy""),
	dmenu_makebt(dstr(""Change enemy"", ""Changer ennemi""), ""change_enemy"")
);
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_fight_menu",
@"dmenu_title = dstr(""Fight maker"", ""Menu de Combat"");
dbuttons = darray(
	dmenu_makebt(dstr(""Enemy list: "", ""Liste des ennemis : ""), ""enemy_list""),
	dmenu_makebt(dstr(""Add enemy"", ""Ajouter ennemi""), ""add_enemy""),
	dmenu_makebt(dstr(""Encounter ID: "", ""ID de rencontre : "")),
	dmenu_makebt(dstr(""Fight"", ""Combattre""), ""fight"")
);

if (dfight_menu.selected_enemy == -1)
	dfight_menu.selected_enemy = dfight_menu.nb_enemies - 1;

var no_enemy_text = dstr(""No enemy selected"", ""Aucun ennemi sélectionné"");
if (dfight_menu.nb_enemies == 0) {
	dbuttons[0].text += ""|"" + no_enemy_text + ""|"";
}
else {
	var lst_x = dfight_menu.selected_enemy;

	if (lst_x != 0)
		dbuttons[0].text += ""</larrow/>"";

	var _enemy = dfight_menu.enemies[lst_x];
	dbuttons[0].text += "" |"" + _enemy[2] + ""|"";

	if (lst_x != (dfight_menu.nb_enemies - 1))
		dbuttons[0].text += ""</rarrow/>"";

	dbuttons[0].xranges = darray(0, dfight_menu.nb_enemies - 1);
	if (dvertical_index == 0)
		dhorizontal_index = lst_x;
}

var encounter_text = string(dfight_menu.encounterno);
var encounter_kb_text = dkeyboard_texts[0];
if (dutils_reading_kb() || encounter_kb_text != """")
	encounter_text = encounter_kb_text;

dbuttons[2].data = string_length(dbuttons[2].text);
dbuttons[2].text += encounter_text;
dmenu_set_bttype(dbuttons[2], ""keyboard"");

if (dfight_menu.nb_enemies == 0) {
	dbuttons[3].text = ""("" + no_enemy_text + "")"";
}

dbutton_layout = 1;
dmenu_box = 2;
");


importGroup.QueueReplace("gml_Script__dmenu_find_subarray_index",
@"var value = global.flag[argument0];
var lst = argument1;

var prev = 0;
var nb_option = darray_length(lst);
for (i = 0; i < nb_option; i++)
{
	if (darray_get(lst, i, 1) > value)
		break;
	
	prev = i;
}

return (prev);
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_flag_categories",
@"dmenu_title = dstr(""Flags"");
dbuttons = darray(
	dmenu_makebt(dstr(""Custom""))
);

dmenu_set_bttype(dbuttons[0], ""keyboard"");

categories_len = darray_length(dother_categories);
var max_len = 40;

if (dutils_reading_kb())
{
	dbuttons[0].text = ""global.flag["";
	if (dhorizontal_index == 0)
		dbuttons[0].data = string_length(dbuttons[0].text);

	dbuttons[0].text += dkeyboard_texts[0] + ""] = |""
	if (dhorizontal_index == 1)
		dbuttons[0].data = string_length(dbuttons[0].text);

	dbuttons[0].text += dkeyboard_texts[1] + ""|"";
}

for (var i = 0; i < categories_len; i++)
{
	if (dflag_categories_len[i] == 0)
		continue;
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(dother_categories[i], i));
}

dmenu_box = 1;
dbutton_layout = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_flag",
@"dmenu_title = dstr(""Flags"");
dbuttons = darray();

other_len = darray_length(dother_options);
var max_len = 40;

for (var i = 0; i < other_len; i++)
{
	var cur_option = dother_options[i];
	var flag_number = global.flag[cur_option[2]];
	var nb_options = darray_length(cur_option[3]);

	var combined = cur_option[1] + "" - "" + dstr(""problem lol"", ""problème lol"");
	option_index = _dmenu_find_subarray_index(cur_option[2], cur_option[3]);
	
	combined = cur_option[1] + "" - ""
	if (option_index != 0)
		combined += ""</larrow/> ""

	combined += darray_get(cur_option, 3, option_index, 0);

	if (option_index != (nb_options - 1))
		combined += ""</rarrow/>"";


	if (string_length(combined) > max_len && 0)
		combined = string_copy(combined, 1, max_len - 3) + ""..."";

	if (i == dvertical_index)
		dhorizontal_index = option_index;
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, i, nb_options));
}

dmenu_box = 2;
dbutton_layout = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_globals",
@"dmenu_title = dstr(""Global changer"", ""Changeur de global"");
dbuttons = darray();

dmenu_box = 1;
dbutton_layout = 1;
reading_custom = dvertical_index == 0 && dutils_reading_kb();

set_derror_print(false);
var nb_option = darray_length(dglobal_changer_options);
for (var i = 0; i < nb_option; i++)
{
	var _cur_glob_node = dglobal_changer_options[i];

	var name = _cur_glob_node[0];
	var limit = _cur_glob_node[1];
	var display_name = _cur_glob_node[2];
	
	var text = display_name;
	var global_value = """";

	var _keyboard_textstart = -1;
	if (i == 0 && reading_custom) {
		name = dkeyboard_texts[0];
		text = ""global."" + name;
		if (dhorizontal_index == 0)
			_keyboard_textstart = string_length(""global."");
	}

	else if (i > 0 && limit != -1) {
		var bt_index = 0;
		if (i == dvertical_index)
			bt_index = dhorizontal_index;

		var _add = ""["" + string(bt_index) + ""]"";
		name += _add;
		display_name += _add;
		text = display_name;
	}


	if (i > 0 || reading_custom)
	{
		global_value = _dcmd_get_global_string(name);
		if (global_value == undefined)
			global_value = """";
	}

	if (dutils_reading_kb() && i == dvertical_index)
	{
		var _keyboard_text = dkeyboard_texts[reading_custom];
		if (_keyboard_text != """" || i > 0)
			global_value = _keyboard_text;
	}
	
	text += "" = |"";
	if (_keyboard_textstart == -1)
		_keyboard_textstart = string_length(text);
	text += string(global_value) + ""|"";

	var btlimit = darray(0, 0);
	if (limit != -1)
		btlimit = darray(0, limit - 1);

	dbuttons = darray_push(dbuttons, dmenu_makebt(text, _keyboard_textstart, btlimit));
	dmenu_set_bttype(dbuttons[i], ""keyboard"");
}
set_derror_print(true);
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_warp",
@"dmenu_title = dstr(""Room List"", ""Liste des salles"");
dbuttons = darray(
	dmenu_makebt(dstr(""Current Room"", ""Salle actuelle"")),
	dmenu_makebt(dstr(""Search"", ""Recherche""))
);

dmenu_set_bttype(dbuttons[1], ""keyboard"");

var room_substr = dkeyboard_texts[0];
if (dutils_reading_kb() || room_substr != """") {
	dbuttons[1].text = dstr(""Contains: "", ""Contient : "");
	dbuttons[1].data = string_length(dbuttons[1].text);
	dbuttons[1].text += room_substr;
}

var nb_rooms = darray_length(drooms);
for (var i = 0; i < nb_rooms; i++)
{
	var _room = drooms[i];
	var _room_name = _room[0];
	var _room_id = _room[1];

	if (!string_pos(room_substr, _room_name))
		continue;
	
	var combined = _room_name;
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, _room_id));
}

dbutton_layout = 1;
dmenu_box = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_warp_options",
@"dmenu_title = dstr(""Warp Options"", ""Options du saut"");
dbuttons = darray(
		dmenu_makebt(dstr(""Cancel"", ""Annuler""), ""cancel""),
		dmenu_makebt(dstr(""Plot Value: "", ""Valeur de plot : ""), ""plot"")
);

var plot_string = dkeyboard_texts[0];
dbuttons[1].data = string_length(dbuttons[2]);
dbuttons[1].text += dutils_reading_kb() ? plot_string : string(drooms_options.target_plot);
dmenu_set_bttype(dbuttons[1], ""keyboard"");

dbuttons = darray_push(dbuttons, dmenu_makebt(dstr(""Warp"", ""Sauter""), ""warp""));
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_items",
@"dmenu_parent_state = ""items"";
dmenu_title = dstr(""Item List"", ""Liste d'objets"");

var max_len = 33;
var range_start = 0
var range_end = 70;

for (var _id = range_start; _id < range_end; _id++)
{
	var itemname = dutils_get_itemname(_id);
	if (itemname == """" || itemname == "" "")
		continue;

	var combined = string_replace_all(itemname, ""#"", "" "");
	
	if (string_length(combined) > max_len)
		combined = string_copy(combined, 1, max_len - 3) + ""..."";
	
	dbuttons = darray_push(dbuttons, dmenu_makebt(combined, i));
}

dmenu_box = 2;
dbutton_layout = 1;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_items_main_menu",
@"dmenu_title = dstr(""Item Type"", ""Type d'items"");
dbuttons_2d = darray(
	darray(
		dmenu_makebt(dstr(""Items"", ""Objets""), ""items""),
		dmenu_makebt(dstr(""Armors"", ""Armures""), ""armors""),
		dmenu_makebt(dstr(""Weapons"", ""Armes""), ""weapons""),
		dmenu_makebt(dstr(""Key Items"", ""Obj Clés""), ""keyitems"")
	)
);
dmenu_box = 0;
dbutton_layout = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_givertab",
@"dmenu_title = dstr(""Add how many to inventory?"", ""Ajouter combien à l'inventaire ?"");

dhorizontal_index = 1;
if (dgiver_infos.storage_space == 0)
	dhorizontal_index = 0;

scr_debug_print(""["" + string(-dgiver_infos.owned_amt) + "", "" + string(dgiver_infos.storage_space) + ""]"");
dbuttons = darray(
	dmenu_makebt("""", -1, darray(-dgiver_infos.owned_amt, dgiver_infos.storage_space))
);

dmenu_box = 0;
dbutton_layout = 2;
");


importGroup.QueueReplace("gml_Script_dmenu_state_update_main_menu",
@"dmenu_title = dstr(""Debug Menu"", ""Menu Debug"");

dmenu_state = ""debug"";
dmenu_parent_state = """";

dbuttons = darray();
dbuttons_2d = darray(
	darray(
		dmenu_makebt(dstr(""Warps"", ""Sauts""), ""warp""),
		dmenu_makebt(dstr(""Items""), ""give""),
		dmenu_makebt(dstr(""Flags""), ""flag_categories"")
	),
	darray(
		dmenu_makebt(dstr(""Debug save""), ""debug_save""),
		dmenu_makebt(dstr(""Fight""), ""fight_menu""),
		dmenu_makebt(dstr(""Globals""), ""globals_changer"")
	)
);

dmenu_box = 0;
dbutton_layout = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_export_dsave",
@"if (dvertical_index == 1 && dhorizontal_index == 0) {
	var cmd = 'export_dsave --mode=debug ""' + dload_options.target_path + '""';
	dconsole_exec(cmd);
}

script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_save",
@"var target_path = dload_options.target_path;
var cmd = 'dsave_save ""' + target_path + '""';

dconsole_exec(cmd);
script_execute(dmenu_reset_menu);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_delete",
@"var target_path = dload_options.target_path;

var cmd = 'dsave_delete ""' + string(target_path) + '""';
var res = dconsole_exec(cmd);

script_execute(dpop_history);
dvertical_index = 0;
dbutton_layout = 0;
dmenu_start_index = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_update_metadata_confirm",
@"if (!(dvertical_index == 1 && dhorizontal_index == 0)) {
	script_execute(dpop_history);
	exit;
}

var target_path = dload_options.target_path;
var final_text = dkeyboard_texts[0];
var cmd_arg = """";
var ini_key = """";

if (dmenu_state == ""dsave_edit_name"")
	cmd_arg = ""savename"";
else if (dmenu_state == ""dsave_edit_desc"")
	cmd_arg = ""description"";
else if (dmenu_state == ""dsave_edit_cat"")
	cmd_arg = ""category"";

cmd_arg = ""--"" + cmd_arg + '=""' + final_text + '""';
var cmd = 'dsave_update ""' + string(target_path) + '"" ' + cmd_arg;
var res = dconsole_exec(cmd);

if (typeof(res) == ""string"")
	global.debug_selected_save_section = res;

if (dmenu_state == ""dsave_edit_name"" && final_text != """")
	global.debug_selected_save_name = final_text;

script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_main_menu",
@"if (dvertical_index == 0)
{
	dmenu_state = ""new_debug_save"";
	exit;
}

var _save = dbuttons[dvertical_index].data;
dload_options.target_name = _save.name;
dload_options.target_path = _save.path;
dload_options.target_section = _save.cat;

dmenu_state = ""debug_save_options"";
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_export_normal",
@"if (dvertical_index == 1 && dhorizontal_index == 0) {
	var cmd = 'export_dsave ""' + dload_options.target_path + '""';
	dconsole_exec(cmd);
}

script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_load_menu",
@"if (btn_data == ""save"")
	script_execute(dmenu_state_interact_dsave_save);

else if (btn_data == ""load"")
	script_execute(dmenu_state_interact_dsave_load);

else if (btn_data == ""delete"")
	script_execute(dmenu_state_interact_dsave_delete);

else if (btn_data == ""export_debug"")
	script_execute(dmenu_state_interact_dsave_export_dsave);

else if (btn_data == ""export_vanilla"")
	script_execute(dmenu_state_interact_dsave_export_normal);

else
	script_execute(dmenu_state_interact_dsave_update_metadata);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_update_metadata",
@"if (btn_data == ""rename"")
	dmenu_state = ""dsave_edit_name"";

else if (btn_data == ""desc"")
	dmenu_state = ""dsave_edit_desc"";

else if (btn_data == ""cate"")
	dmenu_state = ""dsave_edit_cat"";
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_dsave_load",
@"var target_path = dload_options.target_path;
var res = dconsole_exec('dsave_load ""' + string(target_path) + '""');

if (res == 0)
	script_execute(dmenu_reset_menu());
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_new_dsave",
@"var _created = (dvertical_index == 1 && dhorizontal_index == 0);
if (!_created) {
	script_execute(dpop_history);
	exit;
}

var entered_text = dkeyboard_texts[0];
var target_name = dstr(""Untitled"", ""Sans titre"");
if (entered_text != """")
	target_name = entered_text;

var cmd = 'save_dsave ""' + target_name + '""';
dconsole_exec(cmd);
script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_fight_menu",
@"var _id = cur_btn.data;

if (_id == ""fight"") {
	var cmd = ""fight"";
	for (var i = 0; i < dfight_menu.nb_enemies; i++)
		cmd += ' ""' + string(dfight_menu.enemies[i].enemy_id) + '""';

	script_execute(dmenu_reset_menu);
	dconsole_exec(cmd);
	exit;
}

if (_id == ""enemy_list"") {
	if (dfight_menu.nb_enemies == 0) {
		snd_play(snd_yeah);
		exit;
	}
	dfight_menu.selected_enemy = dhorizontal_index;
	dmenu_state = ""modify_enemy"";
	exit;
}

if (_id == ""add_enemy"") {
	dfight_menu.selected_enemy = -1;
	dmenu_state = ""add_enemy"";
	exit;
}
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_modify_enemy",
@"var _id = cur_btn.data;
var _selected_enemy_x = dfight_menu.selected_enemy;
var _base_enemy = dfight_menu.enemies[_selected_enemy_x];

if (_id == ""dup_enemy"") {
	script_execute(_dmenu_state_inteact_back_add_enemy, _base_enemy, -1);
}

else if (_id == ""change_enemy"") {
	dmenu_state = ""add_enemy"";
}

else if (_id == ""remove_enemy"") {
	dfight_menu.enemies = darray_delete(dfight_menu.enemies, _selected_enemy_x, 1);
	if (_selected_enemy_x != 0)
		dfight_menu.selected_enemy--;
	dfight_menu.nb_enemies--;
}

script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_add_enemy",
@"var _enemy = cur_btn.data;

script_execute(_dmenu_state_inteact_back_add_enemy, _enemy, dfight_menu.selected_enemy);
script_execute(dpop_history);
");


importGroup.QueueReplace("gml_Script__dmenu_state_inteact_back_add_enemy",
@"var _enemy = argument0;
var _new_id = argument1;

if (_new_id == -1) {
	_new_id = dfight_menu.nb_enemies++;
	dfight_menu.selected_enemy = _new_id;
}

dfight_menu.enemies[_new_id] = _enemy;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_globals",
@"var cmd = ""setg"";
var reading_double_flag = (dvertical_index == 0);

var global_name = """";
var global_value = """";

if (!reading_double_flag) {
	var cur_glob = dglobal_changer_options[dvertical_index];
	global_name = cur_glob[0];
	if (cur_glob[1] != -1)
		global_name += ""["" + string(dhorizontal_index) + ""]"";

	global_value = dkeyboard_texts[0];
}
else {
	global_name = dkeyboard_texts[0];
	global_value = dkeyboard_texts[1];
}

cmd += "" "" + global_name + ' ""' + global_value + '""';

dconsole_exec(cmd);
if (reading_double_flag)
	dhorizontal_index = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_init_fight_menu",
@"dfight_menu.enemies = darray();
dfight_menu.nb_enemies = 0;
dfight_menu.selected_enemy = 0;
dfight_menu.encounterno = global.encounterno;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_main_menu",
@"dvertical_index = 0;

dmenu_state = cur_btn.data;

if (dmenu_state == ""warp"")
	script_execute(dmenu_state_interact_init_warps);

else if (dmenu_state == ""recruits"")
	dhorizontal_page = 0;

else if (dmenu_state == ""debug_save"")
	script_execute(scr_get_debug_save_list);

else if (dmenu_state == ""fight_menu"")
	script_execute(dmenu_state_interact_init_fight_menu);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_init_warps",
@"drooms_options.target_plot = global.plot;
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_flag_categories",
@"dother_options = darray();
var real_index = dbuttons[dvertical_index].data;

var nb_option = darray_length(dother_all_options);
for (var i = 0; i < nb_option; i++)
{
	options = dother_all_options[i];
	
	if (options[0] == real_index)
		dother_options = darray_push(dother_options, options);
}

dmenu_state = ""flag_misc"";
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_flags",
@"exit
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_warp_setup",
@"drooms_options.target_room = -1;
if (dvertical_index != 0)
	drooms_options.target_room = dbuttons[dvertical_index].data;

drooms_options.target_plot = global.plot;
dmenu_state = ""warp_options"";
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_warp",
@"if (btn_data == ""cancel"")
	dmenu_state = ""warp"";

else if (btn_data == ""warp"")
{
	new_room = drooms_options.target_room;
	
	var cmd = ""warp "" + string(new_room);
	cmd += "" --plot="" + string(drooms_options.target_plot);

	global.interact = 0;
	dmenu_active = false;
	dconsole_exec(cmd);
}
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_givertab",
@"var item_name = dgiver_infos.item_name;
var quantity = string(dhorizontal_index);

var cmd = ""gitem "" + item_name + '"" ' + quantity;
dconsole_exec(cmd);

script_execute(dpop_history);
dmenu_active = false;
global.interact = 0;
");


importGroup.QueueReplace("gml_Script_dmenu_setup_dgiver_infos",
@"var item_id = btn_data;

dgiver_infos.item_id = item_id;
dgiver_infos.item_name = dutils_get_itemname(item_id, item_type);
dgiver_infos.owned_amt = dutils_get_itemcount(item_id, item_type);
dgiver_infos.storage_space = dutils_get_storage_left(item_type);
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_setup_givertab",
@"script_execute(dmenu_setup_dgiver_infos);

//TODO
/*if (dhorizontal_page == 1 && (dmenu_state == ""armors"" || dmenu_state == ""weapons""))
{
	if (dmenu_state == ""armors"")
		global.armor = darmors[dvertical_index][0];
	else
		global.weapon = dweapons[dvertical_index][0];
	exit;
}*/
dmenu_state = ""givertab"";
");


importGroup.QueueReplace("gml_Script_dmenu_state_interact_set_itemgiver_type",
@"dmenu_state = cur_btn.data;

dhorizontal_page = 0;
dvertical_index = 0;
dhorizontal_index = 0;
");




importGroup.QueueReplace("gml_Script_dmenu_draw_menu_sprite",
@"var sprite_id = argument0;
var _xpos = argument1;
var valid = true;

var mono_spacing = 8;
var dx = _draw_x + (_xpos * mono_spacing);
var dy = _draw_y;

var spr = undefined;
var spr_frame = 0;
var spr_angle = 0;
var xscale = 1;
var yscale = 1;
var spr_alpha = 1;
var timing = global.time;

switch (sprite_id)
{
	case ""larrow"":
	case ""rarrow"":
		var _left = (sprite_id == ""larrow"");

		var side_arrows_mult = darray(12, 5);
		var _arrow_scale = 1;

		spr = spr_pianoarrow_0;
		dx += floor(mono_spacing / 2) + (2 * sin(timing / 10));
		dy += side_arrows_mult[_left];
		xscale = _arrow_scale;
		yscale = _arrow_scale;
		spr_frame = (_left) ? 1 : 3;
		break;

	default:
		valid = false;
		break;
}

if (!valid)
	return (false);

draw_sprite_ext(
	spr, spr_frame,
	dx, dy, xscale, yscale,
	spr_angle, c_white, spr_alpha
);

return (true);
");


importGroup.QueueReplace("gml_Script_dmenu_draw_sprite_tags",
@"var str = defarg(argument0, """", 0, argument_count);

var spr_tag_start = ""</"";
var spr_tag_end = ""/>"";

var tag_start_len = string_length(spr_tag_start);
var tag_end_len = string_length(spr_tag_end);

var ret_string = """";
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
	var _temp_word = """";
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
scr_debug_print(""Returning "" + string(ret_string));
return (ret_string);
");


importGroup.QueueReplace("gml_Script_dmenu_draw_key_helper",
@"var dkeys_data = darray(
	dstr(""F10 - Toggle debug mode"", ""F10 - Activer/désactiver le debug mode""),
	dstr(""S - Save game"", ""S - Sauvegarder la partie""),
	dstr(""L - Load last save"", ""L - Charger la dernière sauvegarde""),
	dstr(""R - Reload room | Backspace+R - Restart game"", ""R - Charger la salle | Retour arrière+R - Redémarrer le jeu""),
	dstr(""M+1 | M+2 - Add/remove 100 D$"", ""M+1 | M+2 - Ajouter/retirer 100 D$""),
	dstr(""Delete - Go to previous room"", ""Suppr - Se rendre à la salle précédente""),
	dstr(""Insert - Go to next room"", ""Insert - Se rendre à la salle suivante""),
	dstr(""G - Toggle godmode"", ""G - Activer/désactiver le godmode""),
	dstr(""W - Skip battle | Shift+W - Skip battle with recruit"", ""W - Passer un combat | Shift+W - Passer un combat avec recrue""),
	dstr(""V - Skip enemy turn"", ""V - Passer le tour de l'ennemi""),
	dstr(""H - Restore party HP"", ""H - Restaurer les HP du party""),
	dstr(""T - Fill/empty TP bar"", ""T - Remplir/vider la barre de TP""),
	dstr(""P -Set game to 1 FPS | Alt+P - Disable/restore bubble dialog autoskip"", ""P - Mettre le jeu à 1 FPS | Alt+P - Désactiver l'autoskip des bulles de combat""),
	dstr(""O - Toggle 30, 60, 120 FPS"", ""O - Basculer entre 30, 60 et 120 FPS""),
	dstr(""Backspace - Skip intro sequence (Ch1)"", ""Retour arrière - Passer le segment d'intro (Ch1)""),
	dstr(""Middle Click - Room Editor"", ""Clic milieu - Éditeur de salle"")
);

menu_width = 264;
menu_length = 204;
xcenter = 160;
ycenter = 120;
x_padding = 14 * d;
y_start = 50 * d;
x_spacing = 10 * d;
y_spacing = 10.5 * d;
x_start = (((xcenter - (menu_width / 2))) * d) + x_padding;

draw_set_color(c_white);
draw_rectangle(((xcenter - (menu_width / 2) - 3) * d) + xx, ((ycenter - (menu_length / 2) - 3) * d) + yy, ((xcenter + (menu_width / 2) + 3) * d) + xx, ((ycenter + (menu_length / 2) + 3) * d) + yy, false);
draw_set_color(c_black);
draw_rectangle(((xcenter - (menu_width / 2)) * d) + xx, ((ycenter - (menu_length / 2)) * d) + yy, ((xcenter + (menu_width / 2)) * d) + xx, ((ycenter + (menu_length / 2)) * d) + yy, false);

var text_scale = 1;

draw_set_font(fnt_main);
draw_set_halign(fa_right);
draw_set_color(c_gray);
var right_border = (xcenter + (menu_width / 2)) * d;
var padding = 8 * d;
var draw_x = (right_border + xx) - padding;
var draw_y = (((ycenter - (menu_length / 2)) + 8) * d) + yy;

draw_text_transformed(draw_x, draw_y, string(dstr(""M - Close"", ""M - Fermer"")), text_scale, text_scale, 0);

draw_set_halign(fa_left);
draw_set_color(c_white);

draw_text_transformed(x_start + xx, (((ycenter - (menu_length / 2)) + 8) * d) + yy, string(dstr(""Debug Mode Keys"", ""Touches du debug mode"")), text_scale, text_scale, 0);

for (var i = 0; i < darray_length(dkeys_data); i++)
{
	draw_set_font(fnt_main);
	draw_set_color(c_white);
	
	draw_text_transformed(x_start + xx, y_start + yy + (i * y_spacing), string(dkeys_data[i]), text_scale, text_scale, 0);
}
");


importGroup.QueueReplace("gml_Script__dmenu_draw_inputbox",
@"var border = 1 * d;
draw_set_color((dvertical_index == 0 && !dutils_reading_kb()) ? c_yellow : c_white);

for (var i = 0; i < border; i++) {
	draw_rectangle(
		(argument0 - border) + i,
		(argument1 - border) + i,
		(argument2 + border) - i,
		(argument3 + border) - i,
		true
	);
}
");


importGroup.QueueReplace("gml_Script_dmenu_draw_text",
@"_draw_x = argument0;
_draw_y = argument1;
var str = argument2;

var _text = script_execute(dmenu_draw_sprite_tags, str);

scr_debug_print(""Poopping ("" + string(_draw_x) + "", "" + string(_draw_y) + ""):"" + string(_text));
exit;
dutils_draw_monospace(_draw_x, _draw_y, _text);
");


importGroup.QueueReplace("gml_Script_dmenu_draw_state_specific",
@"var callfunc = undefined;

switch (dmenu_state)
{
	case ""debug"":
		callfunc = dmenu_draw_main_menu_specific;
		break;
}

if (dmenu_parent_state == ""items"")
	callfunc = dmenu_draw_items_specific;

if (callfunc == undefined)
	exit;

script_execute(callfunc);
");


importGroup.QueueReplace("gml_Script_dmenu_draw_main_menu_specific",
@"draw_set_halign(fa_right);
draw_set_font(fnt_maintext);
var text_scale = 1;
draw_set_color(c_gray);

var key_text = string(dstr(""M - Keys"", ""M - Touches""));
var lang_text = string(dstr(""F - French"", ""F - Anglais""));

var draw_x = (((xcenter + (menu_width / 2)) - 10) * d) + xx;
var key_draw_y = (((ycenter + (menu_height / 2)) - 15) * d) + yy;
var lang_draw_y = (((ycenter - (menu_height / 2)) + 8) * d) + yy;

draw_text_transformed(draw_x, key_draw_y, key_text, text_scale, text_scale, 0);
draw_text_transformed(draw_x, lang_draw_y, lang_text, text_scale, text_scale, 0);

draw_set_font(fnt_maintext);
draw_set_halign(fa_left);
");


importGroup.QueueReplace("gml_Script_dmenu_draw_items_specific",
@"var draw_y = title_y;
var draw_x = xx + 640 - x_start - 15;

draw_set_halign(fa_right);
var _item_cat_text;
var _side_text;
var _side_text_x;

if (dhorizontal_page == 0) {
	_item_cat_text = ""(Darkworld)""
	_side_text = ""</rarrow/>"";
	_side_text_x = draw_x;
}
else {
	_item_cat_text = ""(Lightworld)"";
	_side_text = ""</larrow/>"";
	_side_text_x = draw_x - string_width(_item_cat_text) - 15;
}

draw_text(draw_x, draw_y, _item_cat_text);
dmenu_draw_text(_side_text_x, draw_y, _side_text);
draw_set_halign(fa_left);
");


UndertaleGameObject obj_dmenu_system = new UndertaleGameObject();
obj_dmenu_system.Name = Data.Strings.MakeString("obj_dmenu_system");
obj_dmenu_system.Visible = true;
obj_dmenu_system.Persistent = true;
obj_dmenu_system.Awake = true;
Data.GameObjects.Add(obj_dmenu_system);

importGroup.QueueReplace("gml_Object_obj_dmenu_system_Create_0",
@"dmenu_active = false;

script_execute(dmenu_update_history, ""init"");

dbutton_max_visible = 5;
dmenu_popup_launch = 0;
dhinter_text = """";

instance_create(0, 0, dgiver_infos);

script_execute(dmenu_init_warps);
script_execute(dmenu_init_items);
script_execute(dmenu_init_flags);
script_execute(dmenu_init_global_changer);
script_execute(dmenu_init_dsaves);
script_execute(dmenu_init_fight_menu);

dkeyboard_texts = darray_create(5, """");

dcategories_holder = darray();
dkeys_helper = 0;
");


importGroup.QueueReplace("gml_Object_obj_dmenu_system_Step_0",
@"if (!dutils_reading_kb() && keyboard_check_pressed(ord(""D"")))
{
	dmenu_active = !dmenu_active;
	if (dmenu_state == """")
		script_execute(dmenu_state_update_main_menu);
	
	if (dmenu_active)
		snd_play(snd_elecdoor_open);
	else
		snd_play(snd_elecdoor_close);

	global.interact = dmenu_active;
}

if (!dmenu_active)
	exit;

left_held = dutils_key_pressed(vk_left);
right_held = dutils_key_pressed(vk_right);
up_held = dutils_key_pressed(vk_up);
down_held = dutils_key_pressed(vk_down);

enter_pressed = keyboard_check_pressed(vk_enter);
left_pressed = keyboard_check_pressed(vk_left);
right_pressed = keyboard_check_pressed(vk_right);
up_pressed = keyboard_check_pressed(vk_up);
down_pressed = keyboard_check_pressed(vk_down);

script_execute(dmenu_get_curbtn);

script_execute(dmenu_set_reindex, false);
if (dutils_reading_kb())
{
	script_execute(dmenu_update_keyboard);
}

if (!dutils_reading_kb())
{
	var original_page = dhorizontal_page;
	var original_x = dhorizontal_index;
	var original_y = dvertical_index;

	script_execute(dmenu_check_misc_keys);
	script_execute(dmenu_xmove);
	script_execute(dmenu_ymove);

	var changed_x = original_x != dhorizontal_index;
	var changed_y = original_y != dvertical_index;
	var changed_page = original_page != dhorizontal_page;

	if (changed_x || changed_y || changed_page)
		snd_play(snd_movemenu);

	if (dbutton_layout != 2 && (changed_x || changed_page))
		script_execute(dmenu_set_reindex, true);

	//TODO put vanilla functions
    if (enter_pressed)
		script_execute(dmenu_confirm);
    
    if (keyboard_check_pressed(vk_shift) || keyboard_check_pressed(ord(""X"")))
		script_execute(dmenu_cancel);

	if (dhorizontal_page != original_page)
		script_execute(dmenu_set_reindex, true);
}

if (dmenu_step_reindex == true)
{
	script_execute(dmenu_state_update, dmenu_state);
}

script_execute(dmenu_fix_start_index);
script_execute(dmenu_get_curbtn);
");


importGroup.QueueReplace("gml_Object_obj_dmenu_system_Draw_0",
@"if (!dmenu_active)
	exit;


xx = __view_get(""x"", 0);
yy = __view_get(""y"", 0);
d = 1;

var dmenu_arrow_timer = global.dtime;
var mono_spacing = 8;
var reading_kb = dutils_reading_kb();

if (dmenu_box == 0)
{
    menu_width = 214;
    menu_height = 94;
    xcenter = 160;
    ycenter = 105;
}

if (dmenu_box == 1)
{
    menu_width = 214;
    menu_height = 154;
    xcenter = 160;
    ycenter = 135;
}

if (dmenu_box == 2)
{
    menu_width = 256;
    menu_height = 154;
    xcenter = 160;
    ycenter = 135;
}

x_padding = 7 * d;
x_start = ((xcenter - (menu_width / 2)) * d) + x_padding;
y_start = 95 * d;

x_spacing = 10 * d;
y_spacing = 10 * d;

if (dbutton_layout == 0)
{
    y_start = 100 * d;
}

if (dbutton_layout == 1)
{
    y_spacing = 20 * d;
}

if (dbutton_layout == 2)
{
}

if (dbutton_layout == 3)
{
}


button_count = darray_length(dbuttons);

draw_set_color(c_white);
draw_rectangle(((xcenter - (menu_width / 2) - 3) * d) + xx, ((ycenter - (menu_height / 2) - 3) * d) + yy, ((xcenter + (menu_width / 2) + 3) * d) + xx, ((ycenter + (menu_height / 2) + 3) * d) + yy, false);
draw_set_color(c_black);
draw_rectangle(((xcenter - (menu_width / 2)) * d) + xx, ((ycenter - (menu_height / 2)) * d) + yy, ((xcenter + (menu_width / 2)) * d) + xx, ((ycenter + (menu_height / 2)) * d) + yy, false);


var myfnt = fnt_maintext;
draw_set_font(myfnt);
draw_set_color(c_white);

title_y = (((ycenter - (menu_height / 2)) + 8) * d) + yy;
draw_text(x_start + xx, title_y, string(dmenu_title));

if (reading_kb)
{
	draw_set_halign(fa_right);
	draw_set_color(c_gray);
	var right_border = (xcenter + (menu_width / 2)) * d;
	var padding = 8 * d;
	var draw_x = (right_border + xx) - padding;
	var draw_y = (((ycenter - (menu_height / 2)) + 8) * d) + yy;
	draw_text(draw_x, draw_y, string(dstr(""Esc - Cancel"", ""Esc - Annuler"")));
	draw_set_halign(fa_left);
}

if (reading_kb)
{
	var base_x = x_start + xx;
	var base_y = y_start + yy + ((dmenu_start_index + 1) * y_spacing) - 10;
	var thickness = 1 * d;
	var cursor_padding = 3 * d;

	var prefix_len = cur_btn.data;
	var w_prefix = prefix_len * mono_spacing;

	var ipt_text = dkeyboard_texts[dhorizontal_index];
	var w_input = string_length(ipt_text) * mono_spacing;

	var left_x = base_x + w_prefix;
	var right_x = left_x + w_input;

	draw_set_color(c_yellow);
	draw_rectangle(left_x - cursor_padding, base_y, right_x + cursor_padding, base_y + thickness, false);
}

script_execute(dmenu_draw_state_specific);
if (dbutton_layout == 0)
{
	var draw_y = y_start + yy;
	
	var nb_rows = darray_length(dbuttons_2d);
	for (var j = 0; j < nb_rows; j++)
	{
		var cur_row = dbuttons_2d[j];
		var draw_x = x_start + xx;

		var nb_col = darray_length(cur_row);
		for (var i = 0; i < nb_col; i++)
		{
			var cur_btn = cur_row[i];
			var cur_text = string(cur_btn.text);
			var text_width = string_width(cur_text);

			if (dvertical_index != j || dhorizontal_index != i)
				draw_set_color(c_white);
			else
				draw_set_color(c_yellow);

			draw_text(draw_x, draw_y, cur_text);
			draw_x += (text_width + x_spacing);
		}
		draw_y += 15 * d;
	}
}

if (dbutton_layout == 1)
{
	var option_start_index = dvertical_index - abs(dmenu_start_index);
	var nb_option_to_draw = min(dbutton_max_visible, button_count);

	var dmenu_arrow_yoffset = 2 * sin(dmenu_arrow_timer / 10);
	var darrow_scale = d / 2;
	
	var _dx = xx + x_start;
	var _dy = yy + y_start;

	var dcan_scroll_up = (option_start_index > 0);
	if (dcan_scroll_up)
	{
		var _yoffset = (dbutton_max_visible * (y_spacing * -0.03));
		draw_sprite_ext(spr_morearrow, 0, _dx, _dy + _yoffset + dmenu_arrow_yoffset, darrow_scale, -darrow_scale, 0, c_white, 1);
	}
	

	for (var i = 0; i < nb_option_to_draw; i++)
	{
		var button_index = option_start_index + i;
		if (button_index < 0 || button_index >= button_count)
			continue;
		
		is_cur_line = dvertical_index == button_index;
		var text_color = is_cur_line ? c_yellow : c_white;
		draw_set_color(text_color);

		var bt_text = dbuttons[button_index].text;
		scr_debug_print(""Printing ("" + string(_dx) + "", "" + string(_dy) + ""):"" + bt_text);
		script_execute(dmenu_draw_text, _dx, _dy, bt_text);
		_dy += y_spacing;
	}
	
	var dcan_scroll_down = ((option_start_index + nb_option_to_draw) != button_count);
	if (dcan_scroll_down)
	{
		draw_sprite_ext(spr_morearrow, 0, _dx, _dy - dmenu_arrow_yoffset, darrow_scale, darrow_scale, 0, c_white, 1);
	}
}

if (dbutton_layout == 2)
{
	dmenu_arrow_yoffset = 2 * sin(dmenu_arrow_timer / 10);
	draw_set_color(c_yellow);
	draw_text(((xcenter - (string_length(string(dhorizontal_index)) * 4)) * d) + xx, (ycenter * d) + yy, string(dhorizontal_index));
	draw_set_color(c_white);
	var itemreminder = """";
	
	var given_id = dgiver_infos.item_id;
	var given_name = dgiver_infos.item_name;
	var given_type = dgiver_infos.item_type;

	var itemreminder = ""["" + string(given_name) + ""]"";
	var item_cate_name;
	var limit = dutils_get_storage_space(given_type);
	switch (given_type)
	{
		case ""items"":
		case ""litems"":
			item_cate_name = dstr(""ITEMs: "", ""OBJETs : "");
			break;

		case ""armors"":
			item_cate_name = dstr(""ARMORs: "", ""ARMUREs : "");
			break;

		case ""weapons"":
			item_cate_name = dstr(""WEAPONs: "", ""ARMEs : "");
			break;

		case ""keyitems"":
			item_cate_name = dstr(""KEY ITEMs: "", ""OBJETs CLÉs : "");
			break;
	}

	draw_text(x_start + xx, ((ycenter + 25) * d) + yy, item_cate_name + string(limit - dgiver_infos.storage_space) + "" / "" + string(limit));

	var text_width = string_width(itemreminder);
	draw_text(((xcenter * d) - (text_width / 2)) + xx, ((ycenter - 22) * d) + yy, itemreminder);
	darrow_scale = d / 2;
	draw_sprite_ext(spr_morearrow, 0, ((xcenter - 15) * d) + xx + dmenu_arrow_yoffset, ((ycenter + 6) * d) + yy, darrow_scale, darrow_scale, 270, c_white, 1);
	draw_sprite_ext(spr_morearrow, 0, (((xcenter + 15) * d) + xx) - dmenu_arrow_yoffset, ((ycenter + 12) * d) + yy, darrow_scale, darrow_scale, 90, c_white, 1);
}

if (dbutton_layout == 3)
{
	var text_x = x_start + x_padding + xx;
	var text_y = y_start + yy;

	var temp_bt = dbuttons_2d[0];
	var cur_text = string(temp_bt[0].text);

	var is_multiline = dmenu_box == 1;
	var buttons_y = yy + (is_multiline ? (185 * d) : (125 * d));
	
	temp_bt = dbuttons_2d[1];
	for (var i = 0; i < darray_length(dbuttons_2d[1]); i++)
	{
		var bottom_btn_str = string(temp_bt[i].text);
		var text_is_yellow = dvertical_index == 1 && dhorizontal_index == i;
		draw_set_color(text_is_yellow ? c_yellow : c_white);
		draw_text(x_start + (12 * power(10, i) * d) + xx, buttons_y, bottom_btn_str);
	}

	var line_count = string_count(""\n"", cur_text);
	var line_spacing = 16 * d;
	var extra_height = line_count * line_spacing;
	var dynamic_bottom_y = text_y + (19 * d) + extra_height;
	

	var box_right_edge = (((xcenter + (menu_width / 2)) * d) - x_padding) + xx;
	script_execute(_dmenu_draw_inputbox, x_start + xx, text_y, box_right_edge, dynamic_bottom_y);


	var color = c_gray;
	if (dvertical_index == 0 && reading_kb)
		color = c_yellow;
	else if (dkeyboard_texts[0] != """")
		color = c_white;
	
	draw_set_color(color);
	dutils_draw_monospace(text_x, text_y, cur_text);
	var heartsprite = (d == 2) ? spr_heart : spr_heartsmall;
	
	if (dvertical_index != 0)
	{
		var heart_y = buttons_y + (5 * d);
		draw_sprite_ext(heartsprite, 0, x_start + (108 * dhorizontal_index * d) + xx, heart_y, 1, 1, 0, c_white, 1);
	}
}
    
if (dhinter_text != """")
{
	draw_set_color(c_white);
	draw_rectangle(((xcenter - (menu_width / 2) - 3) * d) + xx, (2 * d) + yy, ((xcenter + (menu_width / 2) + 3) * d) + xx, (51 * d) + yy, false);
	draw_set_color(c_black);
	draw_rectangle(((xcenter - (menu_width / 2)) * d) + xx, (5 * d) + yy, ((xcenter + (menu_width / 2)) * d) + xx, (48 * d) + yy, false);
	draw_set_color(c_white);
	var x_start_desc = ((xcenter - (menu_width / 2)) + x_padding) * d;
	draw_text_ext(x_start_desc + xx, (10 * d) + yy, string(dhinter_text), 18 * d, (menu_width - (x_padding * 2)) * d);
}

if (dkeys_helper == 1)
	dmenu_draw_key_helper();
");


importGroup.Import();

ScriptMessage("Mode Debug ajouté.\r\n" + "Pour activer le Mode Debug en jeu, appuyer sur F10.");
