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
    if(width<10.){
        // The surface carries traces of the public streets shut for the race.
        float s=road.y;
        float dust=texture(aggregate,UV*5.6).g;
        float lanes=0.;
        if((s>14.&&s<155.)||(s>275.&&s<670.)||(s>939.&&s<1086.)||(s>1460.&&s<2000.)||(s>3044.&&s<3295.)){
            float dash=1.-smoothstep(1.38,1.49,abs(mod(s,8.)-4.));
            lanes=stripe(road.x,.068,aa)*dash;
            lanes+=stripe(abs(road.x)-3.85,.064,aa)*step(.21,fract(s*.12));
        }
        float bars=1.-smoothstep(.208,.257,abs(mod(road.x,.92)-.46));
        float zebra=min(min(abs(s-126.),abs(s-585.)),min(abs(s-975.),abs(s-3100.)));
        float walk=bars*(1.-smoothstep(1.46,1.52,zebra))*(1.-smoothstep(3.7,3.74,abs(road.x)));
        float drain=length(vec2(abs(road.x)-3.56,mod(s,34.)-17.));
        float cover=1.-smoothstep(.257,.28,drain);
        float circles=stripe(drain-.232,.011,aa);
        float metal=.082+.018*sin(road.x*163.)*cos(s*137.);
        float weather=clamp(.79+fine.r*3.8+dust*2.,0.,1.);
        float strip=clamp(lanes*.54+walk*.47,0.,1.);
        float grit=texture(aggregate,wp.xz/6.+vec2(.03,.82)).r;
        float marks=clamp(1.6*grit+.35*oil,0.,1.);
        ALBEDO*=vec3(1.25,1.21,1.16)*(1.+.23*marks);
        ALBEDO=mix(ALBEDO,vec3(metal-.051*circles),cover);
        ALBEDO=mix(ALBEDO,vec3(.54,.51,.445),strip*weather*(1.-rubber*.72));
        ROUGHNESS=mix(ROUGHNESS-.091,.34,cover);
        SPECULAR=.4;
    }else SPECULAR=.37;
    NORMAL_MAP=texture(grain,UV*.83).rgb;
    NORMAL_MAP_DEPTH=.8;
}
