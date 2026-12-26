var _key = argument0;
var _method = argument1;

var res = false;
if (_method == "pressed") {
	res = mouse_check_button_pressed(_key);
}
else if (_method == "held") {
	res = mouse_check_button(_key);
}
else if (_method == "released") {
	res = mouse_check_button_released(_key);
}

return (res);
