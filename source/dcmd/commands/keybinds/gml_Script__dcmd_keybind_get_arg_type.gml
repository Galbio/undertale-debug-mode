var arg = argument0;

if (arg == "pressed" || arg == "held" || arg == "released")
	return ("method");
if (arg == "keyboard" || arg == "key" || arg == "mouse")
	return ("control");
return ("key");
