shader_type spatial;
uniform bool rubber=false;
varying vec3 local;
void vertex(){ local=VERTEX; }
float rnd(vec2 p){
    vec3 a=fract(p.xyx*vec3(.1031,.103,.0973));
    a+=dot(a,a.yzx+33.33);
    return fract((a.x+a.y)*a.z);
}
void fragment(){
    vec2 f=(local.xy+vec2(.59,.73)*local.z)*310.;
    float fade=1.-smoothstep(.45,2.1,length(fwidth(f)));
    if(rubber){
        float streak=rnd(floor(vec2(local.x*414.,UV.x*12.)));
        float marbles=rnd(floor(UV*vec2(600.,420.)));
        float grime=smoothstep(.09,.155,abs(local.x));
        float v=.015+mix(.002,streak*.012+marbles*.004,.48+fade*.52);
        ALBEDO=vec3(v*.96,v,v*1.08)*(1.-.28*grime);
        ROUGHNESS=.5+grime*.16+streak*.094;
        SPECULAR=.31;
    }else{
        vec2 q=vec2(f.x-f.y,f.x+f.y);
        float weave=sin(q.x*3.14159)*sin(q.y*3.14159);
        ALBEDO=vec3(.015,.021,.029)*(1.+weave*.43*fade);
        ROUGHNESS=.47+.105*fade*weave;
        METALLIC=.17;
        CLEARCOAT=.16;
        CLEARCOAT_ROUGHNESS=.32;
    }
}
