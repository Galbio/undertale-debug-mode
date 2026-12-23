global.phasing = 0;
if (scr_debug())
{
    if (mouse_check_button(mb_right))
    {
		image_alpha = (cos(siner * 0.2) + 1) * 0.5;
		global.phasing = 1;
		siner++;
    }
	else
	{
		global.phasing = 0;
		image_alpha = 1;
		siner = 0;
	}
}
