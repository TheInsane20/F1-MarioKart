shader_type spatial;
varying vec3 position;
varying vec3 normal;
uniform sampler2D plaster:source_color,filter_linear_mipmap_anisotropic,repeat_enable;
float hash(vec2 p){vec3 a=fract(p.xyx*vec3(.109,.117,.126));a+=dot(a,a.yzx+31.32);return fract((a.x+a.y)*a.z);}
float rectangle(vec2 p,vec2 h,vec2 aa){
    vec2 edge=1.-smoothstep(h-aa,h+aa,abs(p));return edge.x*edge.y;
}
void vertex(){position=VERTEX;normal=NORMAL;}
void fragment(){
    vec2 cell=floor(UV);
    vec2 p=fract(UV)-.5;
    vec2 aa=clamp(fwidth(UV)*.64,vec2(.005),vec2(.13));
    float tone=hash(floor(normal.xz*63.)+floor(dot(position,normal)*.5));
    float variation=hash(cell+floor(normal.xz*12.));
    vec3 base=mix(vec3(.94,.873,.72),vec3(.97,.589,.367),tone*tone);
    if(tone<.37)base=vec3(.79,.807,.79);
    float trim=rectangle(p,vec2(.344,.381),aa);
    float pane=rectangle(p,vec2(.307,.337),aa);
    float mullion=rectangle(p,vec2(.012,.36),aa);
    float sill=rectangle(p-vec2(0,.376),vec2(.365,.023),aa);
    float shade=1.-smoothstep(-.34,.21,p.y);
    float blinds=step(.77,variation)*(1.-smoothstep(.02,.043,p.y+variation-.96));
    vec3 glass=mix(vec3(.008,.022,.037),vec3(.19,.28,.32),variation*.62+.17*p.y);
    glass*=1.-shade*.69;
    glass=mix(glass,base*.69,blinds);
    vec3 outer=base*(.67+.35*smoothstep(-.49,-.27,p.y));
    outer=mix(outer,vec3(.35,.31,.27),trim);
    outer=mix(outer,vec3(.79,.77,.68),sill);
    vec3 tint=texture(plaster,UV*.82).rgb;
    float window=pane*(1.-mullion);
    float slats=smoothstep(.25,.8,sin(p.y*97.))*.15;
    vec3 blinds_tint=vec3(.545,.475,.381)*(.81+slats);
    glass=mix(glass,blinds_tint,blinds*.43);
    vec3 interior=mix(vec3(.098,.146,.208),vec3(.211,.34,.435),smoothstep(-.3,.29,-p.y));
    glass=mix(glass,interior*.45,.19);
    float balcony=1.-smoothstep(-.31,.37,p.y);
    outer*=.95+.041*variation;
    float runoff=texture(plaster,vec2(UV.x*3.1,UV.y*.164)).r;
    ALBEDO=mix(outer*(.19+tint+.22*runoff),glass*(1.-.51*balcony),window);
    EMISSION=window*vec3(.23,.13,.064)*smoothstep(.965,1.,variation);
    ROUGHNESS=mix(.81,.19,window);
    METALLIC=window*.31;
    SPECULAR=.35+.32*window;
}
