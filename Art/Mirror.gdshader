shader_type spatial;
render_mode unshaded, shadows_disabled;
uniform sampler2D view_feed:source_color,filter_linear;
uniform float side=0.;
void fragment(){
    vec2 p=abs((UV-.5)*2.);
    if(pow(p.x,4.)+pow(p.y,4.)>1.)discard;
    float u=1.-(.41*UV.x+(side<0.?.054:.536));
    vec3 behind=texture(view_feed,vec2(u,.16+.68*UV.y)).rgb;
    ALBEDO=behind*vec3(.85,.91,.96)+vec3(.026,.034,.038);
}
