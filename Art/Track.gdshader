shader_type spatial;
uniform sampler2D aggregate:source_color,filter_linear_mipmap_anisotropic,repeat_enable;
uniform sampler2D grain:hint_normal,filter_linear_mipmap_anisotropic,repeat_enable;
uniform float width=12.3;
varying vec3 wp;
void vertex(){wp=VERTEX;}
float stripe(float d,float w,float aa){return 1.-smoothstep(w-aa,w+aa,abs(d));}
void fragment(){
    vec2 road=vec2(UV.x*3.85-width*.5,(1.-UV.y)*3.85);
    vec3 t=texture(aggregate,UV*.83).rgb;
    vec3 fine=texture(aggregate,UV*2.24+vec2(.23,.33)).rgb;
    float worn=texture(aggregate,wp.xz/24.).r;
    float aa=clamp(fwidth(road.x),.009,.34);
    float x=road.x-.88*sin(.061*road.y)-.47*sin(.038*road.y);
    float rubber=0.;
    for(int i=0;i<4;i++){
        float d=abs(x+float(i-2)*.26+.14*sin(road.y*.132+float(i)))-.693;
        rubber+=stripe(d,.103,aa+.052)*(.4+.52*cos(road.y*.28+float(i)*1.8));
    }
    rubber=clamp(rubber,.0,1.);
    float join=stripe(abs(road.x+.06*sin(.1*road.y))-width*.257,.013,aa);
    float edges=smoothstep(width*.5-1.6,width*.5,abs(road.x));
    float oil=.54+.32*sin(road.y*.17+.89*sin(road.x*1.45));
    ALBEDO=mix(t,fine,.23)*vec3(1.11,1.13,1.14)*(.81+2.35*worn)*(1.-.39*rubber-.51*join-.21*edges);
    ROUGHNESS=clamp(.64+.44*fine.r-.085*rubber+.11*oil,.38,.88);
    SPECULAR=.37;
    NORMAL_MAP=texture(grain,UV*.83).rgb;
    NORMAL_MAP_DEPTH=.8;
}
