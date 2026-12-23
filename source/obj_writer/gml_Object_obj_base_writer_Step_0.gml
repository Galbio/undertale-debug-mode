if (control_check_pressed(0) == 1)
{
    event_user(0);
}
else if (control_check_pressed(1) || control_check(2))
{
    if (halt == 0)
    {
        if (global.typer != 10)
        {
            global.flag[25] += 1;
            stringpos = string_length(originalstring);
        }
    }
	if (control_check_pressed(1))
		control_clear(1);
	else
		event_user(0);
}
