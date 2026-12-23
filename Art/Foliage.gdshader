shader_type spatial;
uniform vec3 base : source_color;
varying vec3 wp;
float h(vec3 p) {
    p=fract(p*vec3(0.1031,0.11369,0.13787));
    p+=dot(p,p.yzx+19.19);
    return fract((p.x+p.y)*p.z);
}
float leaves(vec3 p) {
    vec3 i=floor(p), f=fract(p);
    f=f*f*(3.-2.*f);
    vec2 d=vec2(0,1);
    return mix(mix(mix(h(i),h(i+d.yxx),f.x),mix(h(i+d.xyx),h(i+d.yyx),f.x),f.y),
      mix(mix(h(i+d.xxy),h(i+d.yxy),f.x),mix(h(i+d.xyy),h(i+d.yyy),f.x),f.y),f.z);
}
void vertex(){
    wp=VERTEX;
    VERTEX.x+=sin(TIME*1.3+wp.x*.42+wp.z*.17)*.045;
    VERTEX.z+=cos(TIME*.8+wp.y*.55+wp.z*.31)*.04;
}
void fragment(){
    float n=leaves(wp*vec3(4.,2.2,4.))*.48+leaves(wp*vec3(16.,9.,16.))*.37+leaves(wp*29.)*.15;
    ALBEDO=mix(base*.32,base*vec3(2.4,1.85,1.13),smoothstep(.27,.81,n));
    ROUGHNESS=.85;
    NORMAL=normalize(NORMAL+vec3(n-.52,(n-.42)*.65,0.));
}
