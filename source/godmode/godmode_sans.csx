importGroup.QueueFindReplace("gml_Object_obj_sansb_body_Other_12",
	"global.hp -= 1;",
	"global.hp -= 1 * !global.dgodmode;"
);

importGroup.QueueFindReplace("gml_Object_obj_sansbullet_parent_Other_17",
	"global.km += 1;",
	"global.km += 1 * !global.dgodmode;"
);

importGroup.QueueFindReplace("gml_Object_obj_sansbullet_parent_Other_17",
	"global.km += innate_karma;",
	"global.km += innate_karma * !global.dgodmode;"
);
