shader_type spatial;
render_mode cull_disabled;
varying vec3 world;
void vertex() {
    world = (MODEL_MATRIX * vec4(VERTEX,1.)).xyz;
}
float hash(vec2 p){
    vec3 q=fract(p.xyx*0.1031);
    q+=dot(q,q.yzx+33.33);
    return fract((q.x+q.y)*q.z);
}
float noise2(vec2 p){
    vec2 c=floor(p), f=fract(p);
    f=f*f*(3.-2.*f);
    return mix(mix(hash(c),hash(c+vec2(1,0)),f.x),mix(hash(c+vec2(0,1)),hash(c+1.),f.x),f.y);
}
void fragment() {
    vec2 p=world.xz;
    float t=TIME;
    float f=noise2(p*vec2(0.73,2.34)+vec2(t*0.3,-t*0.45));
    float g=noise2(p*vec2(2.1,4.7)-vec2(t*0.32,t*0.51));
    float h=noise2(p*vec2(1.21,0.47)+f*0.55-t*0.28);
    vec3 n=normalize(vec3((g-0.5)*0.26,1,(h+f-1.)*0.34));
    NORMAL=normalize((VIEW_MATRIX*vec4(n,0.)).xyz);
    ALBEDO=mix(vec3(0.003,0.093,0.146),vec3(0.011,0.31,0.32),f*0.41+g*0.23+h*0.31);
    ROUGHNESS=0.175;
    SPECULAR=0.86;
}
