shader_type spatial;
render_mode cull_front;
uniform vec3 accent : source_color;
varying vec3 wp;
void vertex(){wp=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;}
void light(){
    // A diffuse stage with broad shadows. Highlights are reserved for the bodywork.
    DIFFUSE_LIGHT+=ATTENUATION*LIGHT_COLOR*max(0.,dot(NORMAL,LIGHT))*.135;
}
void fragment(){
    vec2 p=wp.xz+vec2(0.,.45);
    float r=length(p);

    float t=(r-5.)*.23;
    float halo=exp(-t*t);
    vec3 tint=vec3(.055,.072,.105)+accent*.065;
    if (wp.y>.001){
        ALBEDO=vec3(0.);
        EMISSION=vec3(.008,.014,.027);
        ROUGHNESS=1.;
    }else{
        // Fine machined rings with distance antialiasing, on a slate turntable.
        float aa=max(.001,fwidth(r));
        float a=1.-smoothstep(.011,.011+aa,abs(r-3.29));
        float b=1.-smoothstep(.002,.002+aa,abs(r-3.36));
        float shadow=smoothstep(.2,1.6,length(p*vec2(1.,.48)));
        float dots=step(.72,fract(atan(p.x,p.y)*28.648));
        ALBEDO=mix(vec3(.071,.095,.142),vec3(.003,.004,.007),smoothstep(3.25,3.3,r))*(.18+.82*shadow);
        EMISSION=vec3(.007,.012,.022)*smoothstep(6.,14.,r)+halo*tint*.65 + (a+.52*b*dots)*(.25+accent)*.86;
        ROUGHNESS=.29;METALLIC=.0;SPECULAR=.032;
    }
}
