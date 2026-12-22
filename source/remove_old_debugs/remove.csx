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
