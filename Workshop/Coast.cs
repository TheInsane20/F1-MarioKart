using System.Numerics;
using static Util;
using static Fabrication;

using static System.MathF;
using static Riva.Circuit;


namespace Riva.Workshop
{
    public sealed class Coast:Coachwork
    {
        Material stone=>Paint("Granite","D8C2AC",.21f,0,"rock_face_03_diff_1k");
        Material sand=>Paint("Shingle","FFF3DC",.2f,0,"coast_sand_rocks_02_diff_1k");
        Material concrete=>Paint("Barrier","F3F0EB",.27f,0,"concrete_wall_004_diff_1k");
        Material grass=>Paint("Grass","C4CF91",.17f,0,"grass_path_2_diff_1k");
        Material bark=>Paint("Bark","83634A",.12f);
        Material green=>Paint("Cypress","315937",.17f);
        Material light=>Paint("Frond","639341",.21f);
        Material roof=>Paint("Terracotta","B75A37",.22f);
        Material boost=>Paint("Accelerator","20DEEA",.45f,.12f,null,1.3f);
        float R(float min,float max)=>Random.Range(min,max);
        string world="coast";
        void Sign(string text,Vector3 pos,float scale,string color,float yaw=0){
            var q=basis*Ang(0,yaw);var b=Fabrication.output;b.Write(2);b.Str(text);b.Vec(W(pos));b.Write(scale);b.Str(color);
            b.Vec(Vector3.Transform(X,q));b.Vec(Vector3.Transform(Y,q));b.Vec(Vector3.Transform(Z,q));
        }
        void Arch(float s,bool start){
            Frame(At(s),Orient(s));
            foreach(int d in S){
                for(int z=-1;z<=1;z+=2)Tube(black,V(8.08f*d,0,z*.42f),V(8.08f*d,7.1f,z*.42f),.126f);
                for(int y=0;y<7;y++)Tube(steel,V(8*d,y,-.42f),V(8*d,y+1,.42f),.067f);
                Box(red,V(8*d,1.55f,0),V(.72f,3.1f,1.25f));
            }
            Box(black,V(0,6.29f,0),V(17.3f,1.91f,1.2f));
            Box(amber,V(0,5.38f,-.615f),V(17.28f,.07f,.055f));
            foreach(int d in S){
                for(int i=0;i<6;i++)Box(i%3==1?bright:red,V(d*(5.17f+i*.58f),6.31f,-.63f),V(.38f,1.67f,.04f),Ang(0,0,-19));
            }
            Sign(start?"RIVA   SPRINT":"PORTO   SOLE",V(0,6.36f,-.68f),1.41f,RGB("F3F4EA"));
            if(start){
                Box(black,V(0,4.96f,0),V(3.06f,.76f,.65f));
                for(int i=-2;i<=2;i++)Tube(Paint("Lens","661A18",.65f),V(i*.58f,4.95f,-.34f),V(i*.58f,4.95f,-.42f),.21f,-1,20);
            }
            Flush(world,start?"Start line":"Summit gate");
        }
        void Road(){
            var tarmac=Paint("Track","C8CBD1",.32f,0,"asphalt_track_diff_2k");
            var line=Paint("Painted line","E9E6D7",.25f);
            var curb=Paint("Kerb","CF2F20",.32f);
            int count=CeilToInt(length/1.45f);float step=length/count;
            for(int i=0;i<count;i++){
                float s=i*step,e=s+step;
                void Strip(Material mat,float a,float y,float b,float h,float tiles=4){
                    Quad(mat,P(s,a,y),P(e,a,y),P(e,b,h),P(s,b,h),Abs(b-a)/tiles,step/tiles,s/tiles);
                }
                Strip(tarmac,-Circuit.Half,0,Circuit.Half,0,3.85f);
                for(int d=-1;d<=1;d+=2){
                    void Edge(Material mat,float a,float y,float b,float h,float tile=3){
                        if(d==1)Strip(mat,a,y,b,h,tile);else Strip(mat,-b,h,-a,y,tile);
                    }
                    Edge(line,5.91f,.009f,6.06f,.009f);
                    Edge(i%4<2?curb:line,Circuit.Half,0,6.83f,.068f);
                    Edge(aqua,6.83f,.068f,7.86f,0);
                    Edge(concrete,7.86f,0,7.86f,.54f);
                    Edge(i%12<9?concrete:red,7.86f,.54f,8.28f,.54f);
                    Edge(concrete,8.28f,.54f,8.28f,-1.25f);
                    Edge((s>85&&s<505)?grass:sand,8.28f,-.06f,12,-.39f);
                    Edge(stone,12,-.39f,14,-At(s).Y-3);
                    if(i%2==0){
                        Frame(At(s),Orient(s));
                        Box(steel,V(d*8.09f,.825f,0),V(.111f,.76f,.098f));
                        if(i%4==0)Box(amber,V(d*7.98f,.855f,0),V(.14f,.13f,.22f));
                        Frame(Vector3.Zero,Quaternion.Identity);
                    }
                    Edge(steel,7.989f,.71f,7.989f,.825f);
                    Edge(steel,7.979f,1,7.979f,1.12f);
                    if(i%5==0&&d*Bend(s)<-.017f){
                        Frame(P(s,d*8.12f,1.77f),Orient(s)*Ang(0,d*25));
                        Box(black,Vector3.Zero,V(1.58f,1,.09f));
                        foreach(int k in S)foreach(int j in S)
                            Box(amber,V(.35f*k,j*.169f,-.06f),V(.16f,.53f,.028f),Ang(0,0,-d*j*46));
                        Frame(Vector3.Zero,Quaternion.Identity);
                    }
                }
                if(i%35==34||i==count-1)Flush(world,"Sector "+(1+i/35));
            }
            for(int k=0;k<2;k++)for(int i=-12;i<12;i++){
                Box((i+k)%2==0?bright:black,V((i+.5f)*.5f,.021f,k*.5f),V(.499f,.016f,.498f));
            }
            for(int i=0;i<6;i++){
                Frame(At(-4-(5-i)*3.15f),Orient(-4-(5-i)*3.15f));
                float x=i%2==0?-2.25f:2.25f;
                Box(line,V(x,.012f,1.47f),V(2.6f,.015f,.14f));
                foreach(int d in S)Box(line,V(x+d*1.25f,.013f,.91f),V(.1f,.012f,1.13f));
            }
            for(int i=0;i<Turbos.Length;i++){
                for(int j=-3;j<=3;j++){
                    float s=Turbos[i]*length+j*.68f;
                    Frame(P(s,Lanes[i],.043f),Orient(s));
                    Box(aqua,Vector3.Zero,V(3.71f,.021f,.71f));
                    foreach(int d in S){
                        Box(boost,X*1.81f*d+Y*.015f,V(.082f,.019f,.73f));
                        if(j%2==0)Box(boost,V(.735f*d,.026f,0),V(1.64f,.019f,.285f),Ang(0,22*d));
                    }
                }
            }
            Flush(world,"Grid and turbo strips",false);
            Arch(0,true);Arch(length*.391f,false);
        }
        void Palm(Vector3 pos,float h){
            Frame(pos,Ang(0,R(0,360)));
            Vector3 top=V(h*.078f,h,0);
            Tube(bark,Vector3.Zero,top,.245f,.124f,9);
            for(int k=1;k<11;k++){
                var ctr=top*(k*.083f);Tube(bark,ctr,ctr+Y*.09f,.254f-.011f*k,.216f-.011f*k,8);
            }
            for(int i=0;i<12;i++){
                var q=Ang(0,137.5f*i);
                float rise=R(.1f,.5f),l=R(.38f,.63f)*h;
                Vector3 End(float t)=>top+Vector3.Transform(V(t*l,(rise*t-.54f*t*t)*l,0),q);
                for(int j=0;j<8;j++){
                    float a=j/8f,b=(j+.98f)/8f;
                    var tint=(j+i)%3==0?green:light;
                    foreach(int d in S){
                        Vector3 Outer(float t)=>End(t)+Vector3.Transform(V(.21f,-.29f,d*.6f),q)*Sin(t*PI);
                        Quad(tint,End(a),End(b),Outer(b),Outer(a),1,1,0,true);
                    }
                }
            }
        }
        void Villa(Vector3 pos,float yaw,float w,int floors,int style){
            Frame(pos,Ang(0,yaw));
            var tint=Paint("Stucco "+style,new[]{"EFDBB9","EEAF78","ECE8D7","D58367","D9BD8C"}[style],.18f);
            float h=floors*3.13f;
            Box(tint,V(0,h*.5f-2,0),V(w,h+4,7.8f));
            Box(bright,V(0,h-.06f,0),V(w+.27f,.28f,8.29f));
            foreach(int d in S){
                Box(roof,V(0,h+.76f,d*2.12f),V(w+.65f,.29f,4.6f),Ang(17*d));
                for(int floor=0;floor<floors;floor++){
                    for(float x=-w/2+1.43f;x<w/2-.5f;x+=2.74f){
                        var p=V(x,floor*3.13f+1.61f,d*3.96f);
                        Box(glass,p,V(1.09f,1.75f,.16f));
                        Box(bright,p+Y*.93f,V(1.25f,.12f,.23f));
                        Box(bright,p-Y*.932f,V(1.29f,.13f,.35f));
                        foreach(int k in S)Box(style%2==0?aqua:green,p+X*.764f*k,V(.36f,1.73f,.13f));
                        if(floor==1){
                            Box(bright,p-Y*1.19f,V(2.36f,.14f,1.46f));
                            Box(black,p+Z*.71f*d-Y*.298f,V(2.21f,.07f,.06f));
                            for(int u=-3;u<=3;u++)Box(black,p+V(.355f*u,-.74f,d*.71f),V(.044f,.87f,.041f));
                        }
                    }
                }
            }
            Box(tint,V(w*.27f,h+1.18f,1),V(.92f,2.41f,.86f));
            Box(roof,V(w*.27f,h+2.42f,1),V(1.18f,.17f,1.1f));
        }
        void Port(){
            Frame(Vector3.Zero,Quaternion.Identity);
            var water=Paint("Water","0D828C");
            Quad(water,V(-950,-2,-900),V(-950,-2,900),V(950,-2,900),V(950,-2,-900));
            Flush(world,"Water",false);
            for(int i=0;i<33;i++){
                Frame(V(-R(31,175),-1.97f,R(-152,172)),Ang(0,R(0,360)));
                float h=R(5,15);
                Oval(i%4==0?black:bright,Vector3.Zero,V(1.37f,1.01f,h*.52f),default,18,8,.77f);
                Box(black,Y*.73f,V(1.78f,.77f,h*.43f));
                Tube(steel,Y*.3f,Y*h,.078f,.035f);
                Quad(bright,Y*1.63f,Y*h,Y*1.84f+Z*h*.385f,Y*1.63f+Z*.15f,1,1,0,true);
                Quad(i%3==0?red:bright,Y*1.83f,Y*(h*.866f),Y*2-Z*h*.286f,Y*1.9f-Z*.2f,1,1,0,true);
            }
            Flush(world,"Regatta");
            for(int k=0;k<2;k++){
                Frame(k==0?V(-29,-2,76):V(205,-2,-80),Quaternion.Identity);
                Oval(stone,Y*-1,V(19,5,16),default,26,12,.86f,.34f);
                for(int i=0;i<5;i++)Tube(i%2==0?bright:red,Y*(i*4+1),Y*(i*4+5),4-.37f*i,3.63f-.37f*i,24);
                Tube(black,Y*21,Y*21.6f,3.25f,-1,28);
                Tube(amber,Y*21.6f,Y*24.1f,1.95f,-1,24);
                Tube(red,Y*24.1f,Y*26.7f,3.1f,.1f,24);
                for(int i=0;i<8;i++){var v=Vector3.Transform(Z,Ang(0,i*45))*2;Tube(black,v+Y*21,v+Y*24.2f,.126f);}
            }
            Flush(world,"Lighthouses");
        }
        void Town(){
            for(int i=0;i<52;i++){
                float theta=(i/52f)*4.37f-.73f;
                float h=R(31,113),dist=R(302,510);
                Oval(stone,V(113+Sin(theta)*dist,-30,Cos(theta)*dist),V(R(64,118),h+32,R(52,101)),Ang(R(-11,11),R(-30,30)),24,14,1.14f,.47f);
            }
            Flush(world,"Distant mountains",false);
            for(int i=0;i<154;i++){
                var pt=V(R(9,275),0,R(-145,192));float dist=DistanceToRoad(pt,out float s);
                if(dist<21||pt.X<32&&pt.Z<65)continue;
                Frame(Vector3.Zero,Quaternion.Identity);
                float r=Min((dist-10.6f)*.805f,R(14,35)),h=R(.22f,.8f)*r+At(s).Y;
                Oval(i%4==0?stone:grass,pt-Y*4,V(r,h+4,r),default,16,10,.85f,.21f);
                if(r>15)Villa(pt+Y*(h-1.5f),R(-41,41),R(7,13),Random.Range(2,5),i%5);
                if(i%14==0)Flush(world,"Hillside "+i);
            }
            Flush(world,"Upper town");
            for(int i=0;i<104;i++){
                float s=i*length/104;
                int d=i%2==0?-1:1;
                var pt=P(s,d*R(10.2f,11.9f),-.65f);
                if(s<68&&d>0)continue;
                if((s<102||s>length-96)&&i%3!=0||i%7==0)Palm(pt,R(6.2f,10.3f));
                else{
                    Frame(pt,Quaternion.Identity);
                    for(int j=0;j<3;j++){
                        float h=R(2.3f,6);
                        Oval(j%2==0?green:light,V(R(-.75f,.75f),h*.65f,R(-1.7f,1.7f)),V(R(.74f,1.3f),h,R(.71f,1.3f)),default,10,11,.97f,.33f);
                    }
                }
                Frame(Vector3.Zero,Quaternion.Identity);
                if(i%10==0)Flush(world,"Trees "+i);
            }
            Flush(world,"Seafront");
            for(int i=0;i<65;i++){
                float s=length*i/65;
                Vector3 pos=P(s,i%2==0?18:-18,-.7f);
                if(DistanceToRoad(pos,out _) <16 ||pos.X<5 || s<70)continue;
                Villa(pos,Atan2(Tangent(s).X,Tangent(s).Z)*Rad2Deg+90+R(-5,5),R(7.6f,12),Random.Range(2,5),i%5);
                if(i%6==0)Flush(world,"Promenade "+i);
            }
            Flush(world,"Villas");
        }
        void Pits(){
            Frame(Vector3.Zero,Quaternion.Identity);
            for(int j=0;j<8;j++){
                float z=j*8;
                Box(concrete,V(17,2.7f,z),V(10,8,8));
                Box(glass,V(11.9f,5.4f,z),V(.33f,2.16f,7.79f));
                Box(black,V(11.73f,1.66f,z),V(.81f,3.6f,7.19f));
                Box(j%2==0?red:aqua,V(11.31f,3.54f,z),V(2,.56f,7.92f));
                Box(bright,V(14,6.98f,z),V(15,.52f,7.99f));
                for(int k=-1;k<=1;k++)Box(steel,V(11.59f,5.4f,z+k*2),V(.24f,2.26f,.1f));
                Sign("PIT   0"+(j+1),V(10.27f,3.54f,z),.51f,"FFFFFF",90);
            }
            for(int i=0;i<58;i++){
                float d=i%2==0?1:-1,s=Repeat(-32+i*length/58,length);
                Frame(P(s,d*8.57f),Orient(s));
                Tube(steel,Vector3.Zero,Y*5.75f,.055f);
                for(int j=0;j<6;j++){
                    float h=5.66f-j*.57f;
                    float w=.48f+.042f*j;
                    Box((i+j)%5==0?bright:(i%2==0?red:aqua),V(d*w,h-.25f,.09f*Sin(j)),V(w*2,.588f,.055f),Ang(0,14*Sin(j)));
                }
            }
            Flush(world,"Pit lane and pennants");
        }
        public void Build(){Road();Port();Frame(Vector3.Zero,Quaternion.Identity);Town();Pits();}
    }
}

