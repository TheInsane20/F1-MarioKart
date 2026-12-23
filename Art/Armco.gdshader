shader_type spatial;
varying vec3 wp;
void vertex(){wp=VERTEX;}
float rnd(vec2 p){
    vec3 a=fract(p.xyx*vec3(.1031,.103,.0973));
    a+=dot(a,a.yzx+33.33);
    return fract((a.x+a.y)*a.z);
}
void fragment(){
    vec2 uv=vec2(-UV.y*3.,UV.x*3.);
    float grime=rnd(floor(vec2(uv.x*1.9,wp.y*29.)));
    float scrape=smoothstep(.92,1.,sin((wp.y+grime*.002)*370.+sin(uv.x*.7)*1.3));
    float seam=1.-smoothstep(.007,.021,abs(fract(uv.x*.287)-.49));
    float bevel=1.-smoothstep(.015,.09,abs(fract(uv.x*.287)-.48));
    float bolt=length(vec2((fract(uv.x*.575)-.54)*1.7,(fract(wp.y*3.8)-.5)*.263));
    float stud=1.-smoothstep(.013,.026,bolt);
    ALBEDO=vec3(.31,.339,.343)*(.95+grime*.11-.41*seam+.16*bevel-.22*scrape-.35*stud);
    METALLIC=.59;
    ROUGHNESS=.43+.14*grime-.21*scrape;
}
