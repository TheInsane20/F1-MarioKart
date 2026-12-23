shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_disabled, shadows_disabled;
void fragment(){
    vec2 p=abs((UV-0.5)*2.);
    ALBEDO=vec3(.003,.005,.009);
    ALPHA=(1.-smoothstep(.36,1.,pow(pow(p.x,3.6)+pow(p.y,3.6),.27777)))*.59;
}
