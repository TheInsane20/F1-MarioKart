shader_type spatial;
render_mode cull_disabled;
void fragment(){
    vec2 v=UV*6.55;
    vec2 c=vec2(v.x+v.y,v.y-v.x);
    vec2 aa=fwidth(c);
    float edge=min(abs(fract(c.x)-.5),abs(fract(c.y)-.5));
    float coverage=1.-smoothstep(.016,.049,edge);
    ALPHA=coverage*(1.-smoothstep(.44,1.6,max(aa.x,aa.y)));
    ALPHA_SCISSOR_THRESHOLD=.48;
    ALBEDO=vec3(.126,.145,.16);
    METALLIC=.65;
    ROUGHNESS=.44;
}
