shader_type sky;

// Narrow luminous banks for long highlights in the clear coat.
void sky(){
    vec3 v=EYEDIR;
    vec2 uv=v.xz/max(.01,v.y);
    vec3 c=mix(vec3(.032,.045,.07),vec3(.26,.32,.42),smoothstep(-.45,.82,v.y));
    float bank=1.-smoothstep(.10,.14,abs(abs(uv.x)-.84));
    float strip=1.-smoothstep(.045,.075,abs(abs(uv.y)-.62));
    c+=vec3(3.4,3.75,4.1)*bank*(1.-smoothstep(1.8,2.,abs(uv.y)));
    c+=vec3(2.2,2.16,2.)*strip*(1.-smoothstep(.4,1.4,abs(uv.x)));
    c+=vec3(1.75,1.82,2.)*(1.-smoothstep(.04,.064,abs(v.y-.16)))*smoothstep(.34,.67,abs(v.x));
    COLOR=c;
}
