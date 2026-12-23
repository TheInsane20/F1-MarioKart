shader_type spatial;

// Project each continuous panel in car coordinates. Do not mirror the lettering on the far side.
uniform sampler2D atlas : source_color,filter_linear_mipmap_anisotropic,repeat_disable;
uniform int zone;
uniform int team;
uniform vec3 base : source_color;
varying vec3 p;
varying vec3 n;
void vertex(){p=VERTEX;n=NORMAL;}
vec3 decal(vec2 xy,vec4 panel){
    return texture(atlas,(panel.xy+clamp(xy,vec2(.009),vec2(.991))*panel.zw)/2048.).rgb;
}
void fragment(){
    float f=-p.z;
    float x=abs(p.x);
    vec3 paint=base;
    float right=step(0.,abs(p.x)<.0001?n.x:p.x);
    float sign_side=right*2.-1.;
    if(team==10 && right>.5)paint=vec3(.006,.007,.009);
    if(zone==0){
        // Side view from 840 mm ahead of the origin to the gearbox.
        float u=(.84-f)/2.72;
        float v=(1.16-p.y)/1.02;
        vec3 side=decal(vec2(mix(u,1.-u,right),v),vec4(0.,right*768.,2048.,768.));
        float strength=smoothstep(.28,.63,abs(n.x))*(1.-smoothstep(.77,.796,f));
        if(team==0 && p.y>.84 && f<-.2)paint=vec3(.92);
        if(team==7 && f<-.26)paint=vec3(.96,.03,.004);
        paint=mix(paint,side,strength);
        if(f>.84){
            vec3 nose=decal(vec2((2.94-f)/2.08,.5-p.x/.34),vec4(1024.,1536.,1024.,224.));
            paint=mix(paint,nose,smoothstep(.24,.76,n.y)*smoothstep(.84,.99,f));
        }
        if(x>.31&&p.y<.645&&n.y>.0){
            vec2 pos=vec2((.54-f)/1.26,(x-.33)/.36);
            float mask=smoothstep(.33,.43,x)*(1.-smoothstep(.60,.705,x))*smoothstep(.46,.88,n.y);
            mask*=smoothstep(-.72,-.48,f)*(1.-smoothstep(.33,.53,f));
            paint=mix(paint,decal(vec2(mix(pos.x,1.-pos.x,right),pos.y),vec4(0.,1824.,1024.,224.)),mask);
        }
    }else if(zone==1||zone==2){
        vec2 pos=zone==1?vec2(.5+sign_side*(f+1.975)/.414,.5-(p.y-.79)/.274):
                         vec2(.5+sign_side*(f-2.746)/.624,.5-(p.y-.219)/.308);
        if(n.x*sign_side<0.)pos.x=1.-pos.x;
        paint=decal(pos,vec4(zone==1?1024.:1536.,1760.,512.,288.));
    }else if(zone==3){
        paint=decal(vec2(.5+p.x/1.04,.5-(p.y-.889)/.164),vec4(0.,1536.,1024.,160.));
    }else if(zone==4){
        float at=(x-.13)/.75;
        vec2 xy=vec2(mix(at,1.-at,right),(f-2.54+x*x*.062)/.26);
        paint=decal(xy,vec4(1536.,1760.,512.,288.));
    }
    ALBEDO=paint;
    METALLIC=team==7||team==3||team==9?.39:.19;
    ROUGHNESS=.245;
    SPECULAR=.45;
    CLEARCOAT=.78;
    CLEARCOAT_ROUGHNESS=.22;
    if(zone==5){
        float r=length(p.yz);
        float angle=atan(f*sign(n.x),p.y);
        bool top=p.y>=0.;
        float dist=top?angle:angle-sign(angle)*3.141593;
        vec2 uv=vec2(.5+dist/.97,.5-(r-.282)/.049);
        vec3 wall=decal(uv,vec4(top?0.:512.,1696.,512.,128.));
        float grain=fract(sin(floor(x*430.)*11.31)*477.64);
        vec3 tyre=vec3(.016,.016,.019)*(.82+.34*grain);
        float mark=step(abs(dist),.48)*step(abs(r-.282),.025)*step(.12,x);
        ALBEDO=mix(tyre,wall,mark);
        METALLIC=0.;ROUGHNESS=.57+grain*.08;SPECULAR=.32;CLEARCOAT=0.;
    }
}
