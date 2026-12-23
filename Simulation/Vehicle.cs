using static System.MathF;
using static Util;

namespace Riva;

public static class Vehicle {
    public static bool Formula;
    public static int Count=>Formula?Teams.All.Length:6;
    public static float Grid(int id)=>Formula?-5.4f-(Count-1-id)*6.1f:-4f-(5-id)*3.15f;
    public static float Axles=>Formula?3.4f:1.24f;
    public static float Radius=>Formula?.354f:.215f;
    public static float Lookahead(float speed)=>Clamp(3.2f+speed*.33f,6.7f,23);
    // Extra width swept by the front wing at a yaw angle and at tight apexes.
    public static float Edge(float yaw,float curvature){
        if(!Formula)return Circuit.Limit;
        return Circuit.Limit-.22f-Min(2.1f,Abs(Sin(yaw))*2.74f+Abs(curvature)*3.3f);
    }
    public static int Gear(float speed)=>speed switch{
        <0=>0,<20=>1,<28=>2,<36=>3,<44=>4,<53=>5,<62=>6,<72=>7,_=>8
    };
    static readonly float[] thresholds={0,0,20,28,36,44,53,62,72,91};
    public static float Rev(float speed){
        int g=Gear(speed);
        return g<1?.25f:g==1?.27f+.73f*Clamp01(speed/20):
            .72f+.28f*InverseLerp(thresholds[g],thresholds[g+1],speed);
    }
}
