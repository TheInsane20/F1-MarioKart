using System.Numerics;
using static System.MathF;
using static Util;

namespace Riva
{
    // Each rival reads the same road and requests steering and pedal inputs.
    // No position correction, teleporting or changes to engine power.
    public sealed class Rival
    {
        const int Samples=800;
        static readonly float spacing=Circuit.length/Samples;
        static readonly float[] turn=new float[Samples];
        static readonly float[] line=new float[Samples];
        static int Index(int i)=>(i+Samples)%Samples;
        static float Read(float[] a,float s){
            float f=Repeat(s,Circuit.length)/spacing;
            int k=(int)f;
            return Lerp(a[Index(k)],a[Index(k+1)],f-k);
        }
        static Rival(){
            for(int i=0;i<Samples;i++){
                for(int j=-10;j<=10;j++)
                    turn[i]+=Circuit.Bend((i+j)*spacing)*(11-Abs(j))/121f;
            }
            // Enter wide, clip the apex, then unwind. Ease the plan between successive turns.
            for(int i=0;i<Samples;i++){
                float local=turn[i],before=turn[Index(i-23)],after=turn[Index(i+23)];
                line[i]=Clamp(69*local-15*before-15*after,-2.7f,2.7f);
            }
            for(int k=0;k<6;k++){
                var copy=(float[])line.Clone();
                for(int i=0;i<Samples;i++)line[i]=(copy[Index(i-3)]+2*copy[i]+copy[Index(i+3)])*.25f;
            }
        }
        readonly float[] pace=new float[Samples];
        readonly float bias,aggression;
        float lane,planTime;
        int committedSide;
        public Rival(int id,int level,float startX){
            lane=startX;
            aggression=Clamp01((5-id)*.205f+.08f);
            bias=(id%2==0?-1:1)*(.5f+.17f*id);
            float cruise=level switch{0=>21+aggression*3,1=>26+aggression*3,_=>34+aggression*3};
            float grip=(level switch{0=>8.2f,1=>11f,_=>15.9f})+aggression*.73f;
            float brake=(level switch{0=>7f,1=>9.3f,_=>14.8f})+aggression;
            for(int i=0;i<Samples;i++){
                float best=cruise*cruise;
                for(int d=0;d<60;d++){
                    float curve=Abs(turn[Index(i+d)]);
                    float allowed=grip/Max(.001f,curve)+2*brake*Max(0,d*spacing-2.4f);
                    best=Min(best,allowed);
                }
                pace[i]=Sqrt(best);
            }
        }
        public Vector2 Drive(Driver me,Driver[] field,float dt){
            float speed=Max(0,me.u),reach=Clamp(3.8f+speed*.38f,6,15);
            float at=me.s+reach;
            float want=Read(line,at)+bias*.58f;
            float target=Read(pace,me.s);
            for(int k=0;k<Circuit.Turbos.Length;k++){
                float d=Repeat(Circuit.Turbos[k]*Circuit.length-at+7,Circuit.length)-7;
                if(d>=-7&&d<24){
                    float weight=Clamp01((24-d)/16)*Clamp01((d+7)/6);
                    float direction=Sign(turn[Index((int)(Circuit.Turbos[k]*Samples))]);
                    if(Circuit.Lanes[k]*direction>0 || Abs(Read(turn,at))<.007f)
                        want=Lerp(want,Circuit.Lanes[k],weight*.78f);
                }
            }
            planTime=Max(0,planTime-dt);
            Driver nearest=null;
            float gap=18;
            foreach(var other in field){
                if(other==me || other.Finished)continue;
                float ahead=Repeat(other.s-me.s+12,Circuit.length)-12;
                if(ahead<-.65f || ahead>gap)continue;
                if(Abs(other.x-want)>2.4f && Abs(me.x-other.x)>2.4f)continue;
                nearest=other;gap=ahead;
            }
            if(nearest!=null){
                if(planTime<=0){
                    committedSide=Abs(me.x-nearest.x)>1.38f?Sign(me.x-nearest.x):Sign(want-nearest.x);
                    if(committedSide==0)committedSide=Sign(bias);
                    if(Abs(nearest.x+committedSide*2.3f)>4.65f)committedSide=-committedSide;
                    planTime=.77f;
                }
                float pass=nearest.x+committedSide*2.35f;
                if((want-nearest.x)*committedSide<2.35f){
                    want=Lerp(want,pass,Clamp01((18-gap)/9));
                }
                if(gap<4.1f&&Abs(me.x-nearest.x)<1.6f)
                    target=Min(target,Max(8,nearest.u-.6f));
            }
            lane=MoveTowards(lane,Clamp(want,-4.55f,4.55f),dt*(5+2*aggression));
            var aim=Vector3.Transform(Circuit.P(at,lane)-me.Position,Quaternion.Inverse(me.Rotation));
            float steer=Atan(2*1.24f*aim.X/Max(5,aim.LengthSquared()))/me.SteerLimit;
            float outward=Sign(me.x)*(me.u*Sin(me.yaw)+me.v*Cos(me.yaw));
            if(Abs(me.x)+Max(0,outward)*.56f>5.8f)target=Min(target,15);
            if(me.boost>0)target-=Min(me.boost,.58f)*8;
            float accel=Clamp((target-speed)*.91f+.8f,-1,1);
            return new(Clamp(steer,-1,1),accel);
        }
    }
}
