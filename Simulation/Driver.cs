using System.Numerics;
using static Util;
using static System.MathF;

namespace Riva
{
    public sealed class Driver 
    {
        public string callsign;
        [System.NonSerialized] public float s,x,u,v,yaw,omega,wheel,charge,boost,hit,slide,time,lapTime,last,flash;
        [System.NonSerialized] public int id,laps,place;
        public bool Finished => place>0;
        public float Speed=>Sqrt(u*u+v*v);
        public float Heading=>yaw*Rad2Deg;
        public Vector3 Position=>Circuit.P(s,x,.018f);
        public Quaternion Rotation=>Circuit.Orient(s)*Quaternion.CreateFromAxisAngle(Vector3.UnitY,yaw);
        public float Cruise=>id==0?32f:30.5f-id*1.24f;
        float roll,accel,corner,smoke;
        public float Spin => roll*Deg2Rad;
        public float Tilt => corner;
        public float Pitch => accel;
        public float Slip => smoke;
        public float WheelAngle => wheel*SteerLimit;
        public void Recover(){
            u=v=yaw=omega=wheel=x=slide=charge=boost=0;
            hit=.25f;
        }
        public Vector2 Pilot(){
            float lane=Sin(s*.018f+id*2.35f)*2.8f;
            float reach=Clamp(4+Abs(u)*.36f,6,14);
            var aim=Vector3.Transform(Circuit.P(s+reach,lane)-Position,Quaternion.Inverse(Rotation));
            float target=Cruise;
            for(float d=1;d<46;d+=3){
                float k=Abs(Circuit.Bend(s+d));
                target=Min(target,Sqrt((13.1f-id*.63f)/Max(.001f,k)+Max(0,d-7)*18));
            }
            if(Abs(x)>5.3f)target=Min(target,14);
            float steer=Atan(2*1.24f*aim.X/Max(5,aim.LengthSquared()))/SteerLimit;
            return new Vector2(Clamp(steer,-1,1),Clamp((target-u)*.65f,-1,1));
        }
        float SteerLimit=>Lerp(.51f,.085f,InverseLerp(2,26,Abs(u)));
        static float Tire(float slip,float peak,float stiffness){
            return peak*(float)System.Math.Tanh(stiffness*slip/peak);
        }
        // Fixed 120 Hz, SI units. Body axes are longitudinal u, lateral v and yaw rate omega.
        // A lightweight single-track chassis resolves both tire slip angles and load transfer.
        public void Tick(float dt,Vector2 input,bool drift,bool assisted){
            if(Finished)return;
            const float mass=172, inertia=74, front=.68f, rear=.56f, gravity=9.81f;
            time+=dt;lapTime+=dt;hit=Max(0,hit-dt);flash=Max(0,flash-dt);
            boost=Max(0,boost-dt);
            if(Circuit.Boost(s,x) && u>4 && boost<.35f)boost=1.08f;
            float bend=Circuit.Bend(s);
            var slope=Circuit.Tangent(s);
            float throttle=Clamp(input.Y,-1,1);
            float steeringInput=input.X;
            if(assisted && u>2){
                var aim=Vector3.Transform(Circuit.P(s+Max(7,u*.55f),x*.74f)-Position,Quaternion.Inverse(Rotation));
                float correct=Atan(2*1.24f*aim.X/Max(5,aim.LengthSquared()))/SteerLimit;
                steeringInput=Clamp(steeringInput*.75f+correct*(1-.58f*Abs(steeringInput)),-1,1);
            }
            wheel=MoveTowards(wheel,steeringInput,dt*(Abs(steeringInput)>.01f?4.4f:6f));
            bool drifting=drift&&u>8&&Abs(wheel)>.14f;
            slide=MoveTowards(slide,drifting?1:0,dt*4);
            if(drifting)charge=Min(1,charge+dt*.81f);
            if(!drift || u<7){if(charge>.48f&&u>=7)boost=Max(boost,.38f+charge*.66f);charge=0;}
            bool dirty=Abs(x)>Circuit.Half+.35f;
            float grip=dirty?.94f:1.68f;
            float steer=wheel*SteerLimit*(1+.3f*slide);
            float drive=throttle>=0 ? throttle*9.65f : throttle*(u>.25f?15f:4.8f);
            if(hit>0 && drive>0)drive*=.15f;
            if(throttle==0 && Abs(u)<.1f && boost==0)u=0;
            float resistance=.0091f*u*Abs(u)+Clamp(u*2,-1,1)*(.65f+Abs(wheel)*.42f+slide*1.1f+(dirty?7.8f:0));
            float ax=drive-resistance-gravity*slope.Y*Cos(yaw)+(boost>0?14:0);
            float weight=mass*gravity;
            float loadFront=Clamp((weight*rear-mass*ax*.22f)/(front+rear),weight*.28f,weight*.69f);
            float safe=Max(4,Abs(u));
            float frontSlip=steer*Clamp(u/4,-1,1)-Atan((v+omega*front)/safe);
            float rearSlip=-Atan((v-omega*rear)/safe);
            float fyFront=Tire(frontSlip,grip*loadFront,17700);
            float fyRear=Tire(rearSlip,grip*(weight-loadFront)*(1-slide*.24f),20900*(1-.55f*slide));
            float torque=front*fyFront*Cos(steer)-rear*fyRear-omega*(88+Abs(u)*3);
            float lateral=(fyFront*Cos(steer)+fyRear)/mass;
            float newU=u+dt*(ax+v*omega-fyFront*Sin(steer)/mass);
            v+=dt*(lateral-u*omega+Clamp(bend*20,-1,1));
            omega=Clamp(omega+dt*torque/inertia,-2.5f,2.5f);
            if(Abs(u)<3){omega=Lerp(omega,u*Tan(steer)/1.24f,dt*17);v=Lerp(v,0,dt*15);}
            // A stability controller limits oversteer while retaining a controllable slip angle.
            v=Clamp(v,-safe*.46f,safe*.46f);
            u=Clamp(newU,-6,40);
            float ds=dt*(u*Cos(yaw)-v*Sin(yaw))/Max(.54f,1-bend*x);
            float dx=dt*(u*Sin(yaw)+v*Cos(yaw));
            float old=s;
            s+=ds;x+=dx;
            yaw=DeltaAngle(0,(yaw+omega*dt-bend*ds)*Rad2Deg)*Deg2Rad;
            if(Abs(x)>Circuit.Limit){
                float side=Sign(x);
                x=side*Circuit.Limit;
                if(dx*side>0){
                    if(hit<=0){u*=Clamp(.72f-Abs(dx/dt)*.052f,.32f,.7f);hit=.63f;charge=0;boost=0;}
                    v=-side*Min(2.5f,Abs(u)*.14f);
                    yaw=Lerp(yaw,-.11f*side,dt*29);omega=-side*.45f;
                }
            }
            if(id>0 && (Abs(yaw)>1.32f || (u<1&&time>4)))RecoverAI();
            if(old<(laps+1)*Circuit.length && s>=(laps+1)*Circuit.length){
                laps++;last=lapTime;lapTime=0;flash=2;
            }
            roll+=u*dt*Rad2Deg/.215f;
            corner=Lerp(corner,lateral/16,dt*9);accel=Lerp(accel,ax/11,dt*10);
            smoke=Max(slide,Abs(v)/4.8f);
        }
        void RecoverAI(){yaw=omega=v=0;u=5; x=Clamp(x,-5,5);}
    }
}
