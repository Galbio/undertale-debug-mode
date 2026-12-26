if (scr_debug())
{
    if (dkeybind_pressed("toggle_noclip"))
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
