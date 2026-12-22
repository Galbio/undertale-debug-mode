else if (control_check(2))
{
    if (writer.halt == 0)
    {
        if (global.typer != 10)
        {
            global.flag[25] += 1;
            writer.stringpos = string_length(writer.originalstring);
        }
    }
    control_clear(1);
	with (obj_base_writer)
	{
		event_user(0);
	}
}
if (global.facechange == 2)
