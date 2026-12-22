if (scr_debug())
{
    draw_set_font(fnt_maintext);
    var text_scale = 1;
    draw_set_color(c_red);
    draw_text(__view_get("x", 0), __view_get("y", 0), fps);
    draw_set_color(c_green);
    draw_text_transformed((__view_get("x", 0) + __view_get("w", 0)) - (string_width(room_get_name(room)) * text_scale), __view_get("y", 0), room_get_name(room), text_scale, text_scale, 0);
    draw_text_transformed((__view_get("x", 0) + __view_get("w", 0)) - (string_width("plot " + string(global.plot)) * text_scale), __view_get("y", 0) + (15 * text_scale), "plot " + string(global.plot), text_scale, text_scale, 0);
    draw_set_color(c_white);
}
