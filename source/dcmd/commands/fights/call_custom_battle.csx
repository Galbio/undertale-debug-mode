importGroup.QueueFindReplace(
"gml_Object_obj_battlecontroller_Create_0",
"scr_battlegroup(0, 0, 0, 0, 0);",
@"scr_debug_print(""Group = "" + string(global.battlegroup));
if (global.battlegroup == -1) {
	_dcmd_start_fight();
}
else {
	scr_battlegroup(0, 0, 0, 0, 0);
}
");
