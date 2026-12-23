using static System.MathF;
using static Util;
namespace Riva;

// All distances refer to the timing line. The separate service lane has its own
// speed profile, and rejoins the course 25 metres past the line.
public sealed class Stint {
    const float Entry=52, Approach=3.6f, Service=3.4f, Exit=2.6f, Box=-8;
    public const float Duration=Approach+Service+Exit;
    public int Requested, Stops;
    public float Wear, Elapsed, Release;
    public bool Active{get;private set;}
    public float ServiceTime=>Elapsed-Approach;
    public float Remaining=>Max(0,Duration-Elapsed);
    public float Loss=>Pow(Clamp01((Wear-.43f)/.57f),1.6f);
    public int Condition=>(int)Round((1-Wear)*100);
    public bool Protected=>Active||Release>0;
    float line;
    bool serviced;
    public float Offset{get;private set;}
    public int Next(Driver car)=>car.laps+1+(car.s>=(car.laps+1)*Circuit.length-Entry?1:0);
    public void Toggle(Driver car,int total){
        if(Active)return;
        int lap=Next(car);
        Requested=Requested==0&&lap<total?lap:0;
    }
    public void Travel(Driver d,float previous,float dt,int total){
        Release=Max(0,Release-dt);
        float distance=Abs(d.s-previous)/Circuit.length;
        Wear=Min(1,Wear+distance*(1+.24f*d.slide+.025f*Min(1,Abs(d.v)))/10);
        int lap=d.laps+1;
        // Split the field across adjacent pit windows; avoid a late stop for a short final stint.
        if(d.id!=0&&total>=8&&total-lap>=2&&Wear>=.64f+.062f*(d.team%3))
            Requested=lap;
        if(Requested==0)return;
        float start=Requested*Circuit.length-Entry;
        if(previous<start&&d.s>=start){
            line=Requested*Circuit.length;
            Elapsed=0;serviced=false;Active=true;Offset=-Entry-Box;
            Requested=0;d.s=start;
            d.x=d.yaw=d.omega=d.v=d.wheel=d.slide=d.hit=d.boost=d.charge=0;
            d.power.Shield=d.power.Wave=d.power.Shock=0;
        }else if(d.s>=start)Requested=0;
    }
    public void Step(Driver d,float dt){
        Elapsed+=dt;
        float f=Clamp01(Elapsed/Approach),g=Clamp01((ServiceTime-Service)/Exit);
        Offset=-(Entry+Box)*(1-f)*(1-f)+(25-Box)*g*g;
        float speed=2*((Entry+Box)*(1-f)/Approach+(25-Box)*g/Exit);
        if(ServiceTime>=Service&&!serviced){
            Wear=0;Stops++;serviced=true;
        }
        d.PitMove(line+Box+Offset,speed,dt);
        if(Elapsed<Duration)return;
        Active=false;
        d.x=2.7f;
        Release=1.35f;
    }
}
