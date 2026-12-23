using System.Numerics;
using static Util;
using System.Collections.Generic;
using static System.MathF;

namespace Riva
{
    // Arc-length coordinates shared by road construction, tire contacts, AI and timing.
    public static class Circuit
    {
        public static bool Monaco {get;private set;}
        public static float Half=>Monaco?4.68f:6.15f;
        public static float Limit=>Monaco?4.55f:7.04f;
        public static string Name=>Monaco?"MONACO":"PORTO SOLE";
        static readonly Vector3[] porto={
            new(0,0,0),new(0,.1f,61),new(10,1,96),new(47,3,118),new(87,7,109),
            new(106,10,76),new(136,11,61),new(174,10,78),new(207,8,71),new(222,5,39),
            new(203,3,9),new(160,1,1),new(141,.4f,-29),new(159,0,-66),new(143,0,-98),
            new(93,.5f,-108),new(56,1,-90),new(18,0,-92),new(-1,0,-61)
        };
        static Vector3[] path;
        public static float length;
        static float step;
        public static readonly float[] portoPads={.144f,.345f,.55f,.782f,.903f};
        public static readonly float[] portoLanes={-2.6f,2.8f,-2.6f,2.5f,-2.6f};
        public static float[] Turbos,Lanes;
        static Circuit(){Select(false);}
        public static void Select(bool monaco){
            Monaco=monaco;
            var knots=monaco?MonacoPath.Points:porto;
            Turbos=monaco?new float[]{.098f,.177f,.295f,.457f,.553f,.667f,.79f,.956f}:portoPads;
            Lanes=monaco?new float[]{-1.9f,1.9f,-2,1.8f,-2,2,1.9f,-2}:portoLanes;
            int resolution=monaco?12:160;
            var points=new List<Vector3>();
            var lengths=new List<float>();
            float len=0;
            int count=knots.Length;
            for(int k=0;k<count;k++){
                Vector3 a=knots[(k+count-1)%count],b=knots[k],c=knots[(k+1)%count],d=knots[(k+2)%count];
                for(int j=0;j<resolution;j++){
                    float t=j/(float)resolution;
                    var v=.5f*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t);
                    if(points.Count>0)len+=Vector3.Distance(points[^1],v);
                    points.Add(v);lengths.Add(len);
                }
            }
            length=len+Vector3.Distance(points[^1],points[0]);points.Add(points[0]);lengths.Add(length);
            float sampledLength=length;
            if(monaco)length=3337;
            path=new Vector3[CeilToInt(length*2)];step=length/path.Length;
            int cursor=1;
            for(int i=0;i<path.Length;i++){
                float s=i*sampledLength/path.Length;while(lengths[cursor]<s)cursor++;
                path[i]=Vector3.Lerp(points[cursor-1],points[cursor],InverseLerp(lengths[cursor-1],lengths[cursor],s));
            }
        }
        public static Vector3 At(float s){
            float f=Repeat(s,length)/step;int a=FloorToInt(f);
            return Vector3.Lerp(path[a%path.Length],path[(a+1)%path.Length],f-a);
        }
        public static Vector3 Tangent(float s)=>(At(s+1.2f)-At(s-1.2f)).Unit();
        public static Vector3 Flat(Vector3 v){v.Y=0;return v;}
        public static float Bend(float s)=>Angle(Flat(Tangent(s-4)),Flat(Tangent(s+4)),Vector3.UnitY)*Deg2Rad/8;
        public static Quaternion Orient(float s)=>Look(Tangent(s),Vector3.UnitY)*Quaternion.CreateFromAxisAngle(Vector3.UnitZ,-Clamp(Bend(s)*(Monaco?28:115),Monaco?-1.7f:-6,Monaco?1.7f:6)*Deg2Rad);
        public static Vector3 P(float s,float x=0,float y=0)=>At(s)+Vector3.Transform(new Vector3(x,y,0),Orient(s));
        public static float DistanceToRoad(Vector3 loc,out float s){
            float best=1e8f;s=0;
            for(int i=0;i<path.Length;i+=6){
                var dist=Flat(path[i]-loc).LengthSquared();
                if(dist<best){s=i*step;best=dist;}
            }
            return Sqrt(best);
        }
        public static bool Boost(float s,float x){
            for(int i=0;i<Turbos.Length;i++){
                if(Abs(Repeat(s-Turbos[i]*length+length*.5f,length)-length*.5f)<2.6f && Abs(x-Lanes[i])<1.95f)return true;
            }
            return false;
        }
    }
}
