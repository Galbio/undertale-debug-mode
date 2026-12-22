var name = argument0;

var base_folder = "debug_save/";
var extension = ".save";

if (!dutils_strstart_with(name, base_folder))
    name = base_folder + name;

if (!dutils_strend_with(name, extension))
    name += extension;

return (name);
