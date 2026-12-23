shader_type spatial;
render_mode unshaded,blend_add,depth_draw_never;
void fragment(){
    float f=pow(1.-max(0.,dot(normalize(NORMAL),normalize(VIEW))),2.4);
    ALBEDO=vec3(.045,.79,1.)*1.65;
    ALPHA=.044+f*.83+.19*pow(.5+.5*sin(UV.y*82.+TIME*4.),14.);
}
