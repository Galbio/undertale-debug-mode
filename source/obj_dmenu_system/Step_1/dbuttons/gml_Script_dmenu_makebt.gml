var argc = argument_count;
var text = defarg(argument0, "", 0, argc);
var data = defarg(argument1, undefined, 1, argc);
var xranges  = defarg(argument2, undefined, 2, argc);

var res = instance_create(0, 0, obj_dmenu_bt);
res.text = text;
res.data = data;
res.xranges = xranges;

if (xranges == undefined)
	res.xranges = darray(0, 0);
else if (typeof(xranges) == "number")
	res.xranges = darray(0, argument2 - 1);

dmenu_set_bttype(res)
res.category = undefined;
return (res);
