var __prop = argument0;
var __index = argument1;

switch (__prop)
{
	case "x":
		__res = view_xview[__index];
		break;

	case "y":
		__res = view_yview[__index];
		break;

	case "w":
	case "width":
		__res = view_wview[__index];
		break;

	case "h":
	case "height":
		__res = view_hview[__index];
		break;

	case "a":
	case "angle":
		__res = view_angle[__index];
		break;

	case "hborder":
		__res = view_hborder[__index];
		break;

	case "vborder":
		__res = view_vborder[__index];
		break;

	case "object":
		__res = view_object[__index];
		break;

	default:
		break;
}

return __res;
