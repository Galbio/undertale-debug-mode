{

string[] all_calls = {
	"gml_Object_obj_targetchoice_Step_0",
	"gml_Object_obj_targetchoiceshoe_Step_0",
	"gml_Object_obj_targetchoicefist_Step_0",
	"gml_Object_obj_shoetargettest_Draw_0"
};

for (int i = 0; i < all_calls.Length; i++) {
	importGroup.QueueFindReplace(all_calls[i],
		"global.hurtanim[global.mytarget] = 1;",
		"dutils_damage_enemy();"
	);
}

}
