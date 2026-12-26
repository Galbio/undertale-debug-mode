var _key = argument0;
var _method = argument1;

var res = false;

if (_method == "pressed") {
	res = keyboard_check_pressed(_key);
}
else if (_method == "held") {
	res = keyboard_check_direct(_key);
}
else if (_method == "released") {
	res = keyboard_check_released(_key);
}

return (res);
