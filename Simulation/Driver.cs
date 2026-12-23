using System.Numerics;
using static Util;
using static System.MathF;

namespace Riva
{
    public sealed class Driver 
    {
        public readonly Stint pit=new();
        public readonly Powers power=new();
        [System.NonSerialized] public float s,x,u,v,yaw,omega,wheel,charge,boost,hit,slide,time,lapTime,last,flash;
        [System.NonSerialized] public int id,team,laps,place;
        public bool Finished => place>0;
        public bool Braking {get;private set;}
        public float Speed=>Sqrt(u*u+v*v);
        public float Heading=>yaw*Rad2Deg;
        public Vector3 Position=>Circuit.P(s,x,.018f);
        public Quaternion Rotation=>Circuit.Orient(s)*Quaternion.CreateFromAxisAngle(Vector3.UnitY,yaw);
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
        internal float SteerLimit=>Vehicle.Formula?Clamp(.037f+118/(140+u*u),.047f,.61f):Lerp(.51f,.085f,InverseLerp(2,26,Abs(u)));
        static float Tire(float slip,float peak,float stiffness){
            return peak*(float)System.Math.Tanh(stiffness*slip/peak);
        }
        internal void PitMove(float progress,float speed,float dt){
            float prior=s;
            time+=dt;lapTime+=dt;flash=Max(0,flash-dt);
            s=progress;u=speed;Braking=pit.ServiceTime<3.4f;
            corner=accel=smoke=0;
            roll+=(s-prior)*Rad2Deg/Vehicle.Radius;
            CountLap(prior);
        }
        void CountLap(float prior){
            if(prior<(laps+1)*Circuit.length && s>=(laps+1)*Circuit.length){
                laps++;last=lapTime;lapTime=0;flash=2;
            }
        }
        // Fixed 120 Hz, SI units. Body axes are longitudinal u, lateral v and yaw rate omega.
        // A lightweight single-track chassis resolves both tire slip angles and load transfer.
        public void Tick(float dt,Vector2 input,bool drift,bool assisted){
            if(Finished)return;
            bool formula=Vehicle.Formula;
            float mass=formula?790:172, inertia=formula?1110:74;
            float front=formula?1.85f:.68f, rear=formula?1.55f:.56f;
            const float gravity=9.81f;
            time+=dt;lapTime+=dt;hit=Max(0,hit-dt);flash=Max(0,flash-dt);
            boost=Max(0,boost-dt);
            if(Circuit.Boost(s,x) && u>4 && boost<.35f)boost=1.08f;
            float bend=Circuit.Bend(s);
            var slope=Circuit.Tangent(s);
            float throttle=Clamp(input.Y,-1,1);
            float steeringInput=input.X;
            float worn=pit.Loss;
            if(assisted && u>2){
                float look=Max(7,u*.55f);
                if(Circuit.Monaco||formula){
                    look=formula?Vehicle.Lookahead(u):Clamp(2.65f+u*.37f,5.6f,14);
                    throttle=Min(throttle,Clamp((Rival.AssistSpeed(s)*(1-.18f*worn)-u)*.91f+.8f,-1,1));
                }
                var aim=Vector3.Transform(Circuit.P(s+look,x*.74f)-Position,Quaternion.Inverse(Rotation));
                float correct=Atan(2*Vehicle.Axles*aim.X/Max(5,aim.LengthSquared()))/SteerLimit;
                steeringInput=Clamp(steeringInput*.75f+correct*(1-.58f*Abs(steeringInput)),-1,1);
            }
            Braking=throttle<-.08f&&u>1;
            wheel=MoveTowards(wheel,steeringInput,dt*(Abs(steeringInput)>.01f?4.4f:6f));
            bool drifting=drift&&u>8&&Abs(wheel)>.14f;
            slide=MoveTowards(slide,drifting?1:0,dt*4);
            if(drifting)charge=Min(1,charge+dt*.81f);
            if(!drift || u<7){if(charge>.48f&&u>=7)boost=Max(boost,.38f+charge*.66f);charge=0;}
            bool dirty=Abs(x)>Circuit.Half+.35f;
            float grip=(dirty?.94f:formula?1.99f:1.68f)*(1-.24f*worn);
            float air=formula?Min(26,.0058f*u*u):0;
            float steer=wheel*SteerLimit*(1+.3f*slide);
            float drive=throttle>=0 ? throttle*9.65f : throttle*(u>.25f?15f:4.8f);
            if(formula){
                // Traction-limited launch and power-limited acceleration at high speed.
                drive=throttle>=0?throttle*Min(15.7f,1020/Max(10,u)):throttle*(u>.25f?19.8f+air*1.03f:5);
            }
            if(drive>0)drive*=1-.25f*worn;
            if(hit>0 && drive>0)drive*=.15f;
            if(throttle==0 && Abs(u)<.1f && boost==0)u=0;
            float resistance=(formula?.00194f:.0091f)*u*Abs(u)+Clamp(u*2,-1,1)*(.65f+Abs(wheel)*.42f+slide*1.1f+(dirty?7.8f:0));
            if(power.Shock>0)drive=Min(drive,1);
            float ax=drive-resistance-gravity*slope.Y*Cos(yaw)+(boost>0 && throttle>=0?(formula?8.5f:14):0);
            float weight=mass*(gravity+air);
            float loadFront=Clamp((weight*rear-mass*ax*.22f)/(front+rear),weight*.28f,weight*.69f);
            float safe=Max(4,Abs(u));
            float frontSlip=steer*Clamp(u/4,-1,1)-Atan((v+omega*front)/safe);
            float rearSlip=-Atan((v-omega*rear)/safe);
            float stiffness=formula?1+air*.068f:1;
            float fyFront=Tire(frontSlip,grip*loadFront,(formula?133000:17700)*stiffness);
            float fyRear=Tire(rearSlip,grip*(weight-loadFront)*(1-slide*.24f),(formula?164000:20900)*stiffness*(1-.55f*slide));
            float torque=front*fyFront*Cos(steer)-rear*fyRear-omega*(formula?460+Abs(u)*18:88+Abs(u)*3);
            // Dampen sudden rear slip under hard braking as aero load drops.
            if(formula&&u>14){
                float beta=Atan(v/u);
                torque+=Clamp(beta*13900,-5200,5200)*(1-.66f*slide);
            }
            float lateral=(fyFront*Cos(steer)+fyRear)/mass;
            float newU=u+dt*(ax+v*omega-fyFront*Sin(steer)/mass);
            v+=dt*(lateral-u*omega+Clamp(bend*20,-1,1));
            omega=Clamp(omega+dt*torque/inertia,-2.5f,2.5f);
            if(Abs(u)<3){omega=Lerp(omega,u*Tan(steer)/Vehicle.Axles,dt*17);v=Lerp(v,0,dt*15);}
            // A stability controller limits oversteer while retaining a controllable slip angle.
            v=Clamp(v,-safe*.46f,safe*.46f);
            u=Clamp(newU,-6,formula?91:40);
            float ds=dt*(u*Cos(yaw)-v*Sin(yaw))/Max(.54f,1-bend*x);
            float dx=dt*(u*Sin(yaw)+v*Cos(yaw));
            float old=s;
            s+=ds;x+=dx;
            yaw=DeltaAngle(0,(yaw+omega*dt-bend*ds)*Rad2Deg)*Deg2Rad;
            float boundary=Vehicle.Edge(yaw,bend);
            if(Abs(x)>boundary){
                float side=Sign(x);
                x=side*boundary;
                if(dx*side>0){
                    if(hit<=0){u*=Clamp(.72f-Abs(dx/dt)*.052f,.32f,.7f);hit=.63f;charge=0;boost=0;}
                    v=-side*Min(2.5f,Abs(u)*.14f);
                    yaw=Lerp(yaw,-.11f*side,dt*29);omega=-side*.45f;
                }
            }
            if(id>0 && (Abs(yaw)>1.32f || (u<1&&time>4)))RecoverAI();
            CountLap(old);
            roll+=u*dt*Rad2Deg/Vehicle.Radius;
            corner=Lerp(corner,lateral/(formula?36:16),dt*9);accel=Lerp(accel,ax/11,dt*10);
            smoke=Max(slide,Abs(v)/4.8f);
        }
        void RecoverAI(){yaw=omega=v=0;u=5; x=Clamp(x,-Circuit.Limit,Circuit.Limit);}
    }
}
