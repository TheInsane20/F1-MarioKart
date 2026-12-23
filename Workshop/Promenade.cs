using System.Numerics;
using static System.MathF;
using static Riva.Circuit;
using static Util;

namespace Riva.Workshop;

public sealed partial class Coast
{
    Material fence=>Paint("Mesh fence","595e62");
    Material guard=>Paint("Steel rail","969DA2",.54f,.62f,"concrete_wall_004_diff_1k");
    Material lamp=>Paint("Fluorescent","fff0cb",.59f,0,null,3.75f);
    Material brass=>Paint("Gold detail","C99453",.55f,.64f);
    Material tile=>Paint("Stone trim","E4CFAC",.29f,.03f,"concrete_wall_004_diff_1k");
    Material navy=>Paint("Navy","112E41",.38f,.15f);
    Material seats=>Paint("Spectators","C22B26");
    void Chevron(int d){
        Box(black,Vector3.Zero,V(1.49f,.95f,.083f));
        foreach(int k in S)foreach(int j in S)
            Box(amber,V(.35f*k,j*.169f,-.06f),V(.16f,.53f,.028f),Ang(0,0,-d*j*46));
    }
    void Roadside(){
        int n=Monaco?146:36;
        for(int i=0;i<n;i++){
            float s=length*i/n;
            if(Monaco&&s>1518&&s<1924)continue;
            int d=i%2==0?1:-1;
            float edge=Monaco?6.37f:8.86f;
            Frame(P(s,d*edge),Ang(0,Atan2(Tangent(s).X,Tangent(s).Z)*Rad2Deg));
            if(i%4==1 || i%4==2){
                Tube(guard,-Y*.5f,Y*7.48f,.083f,.05f,7);
                Tube(guard,Y*7.45f,V(-d*1.34f,7.95f,0),.06f,.046f,7);
                Box(black,V(-d*1.49f,7.95f,0),V(.8f,.14f,.31f));
                Box(lamp,V(-d*1.55f,7.87f,0),V(.6f,.04f,.23f));
            }else{
                Tube(guard,-Y*.32f,Y*6.38f,.045f,-1,7);
                for(int k=0;k<5;k++){
                    var a=V(d*k*.39f,6.31f-.023f*k,Sin(k*1.4f)*.14f);
                    var b=V(d*(k+1)*.39f,6.3f-.023f*k,Sin((k+1)*1.4f)*.14f);
                    Quad(red,a,a-Y*.57f,b-Y*.57f,b,1,1,0,true);
                    Quad(bright,a-Y*.57f,a-Y*1.14f,b-Y*1.14f,b-Y*.57f,1,1,0,true);
                }
            }
            if(!Monaco&&Abs(Bend(s))<.011f){
                var p=V(-d*(Monaco?.76f:.83f),Monaco?1.64f:1.51f,0);
                Box(i%3==0?red:navy,p,V(.12f,1.01f,6.63f));
                Box(bright,p+Y*.48f,V(.15f,.055f,6.62f));
                Sign(i%3==0?"R I V A    /    0 7":(Monaco?"M O N A C O":"P O R T O    S O L E"),p-X*.08f*d,.64f,"FFFFFF",90*d);
            }
            if(i%12==11)Flush(world,"Promenade "+i);
        }
        float[] bends=Monaco?new float[]{205,736,1109,1253,1437,2099,2376,2701,2920,3018}:new float[]{92,268,451,629};
        foreach(var corner in bends)for(int j=1;j<=(Monaco?3:2);j++){
            float s=corner-j*25;int d=Bend(corner)>0?-1:1;
            if(Monaco&&s>1520&&s<1925)continue;
            Frame(P(s,d*(Monaco?6.09f:8.92f)),Orient(s)*Ang(0,d*25));
            Box(guard,Y*1.52f,V(.085f,3.34f,.085f));
            Box(bright,Y*3.24f,V(1.26f,.79f,.1f));
            Sign((j*25).ToString(),V(0,3.24f,-.065f),.72f,"121821");
        }
        Flush(world,"Brake boards");
        float[] posts=Monaco?new float[]{121,192,258,418,714,924,1070,1206,1312,1419,1498,1955,2042,2131,2360,2520,2671,2740,2876,2990,3123,3259}:new float[]{35,72,178,251,385,476,521,626,720};
        for(int i=0;i<posts.Length;i++){
            float s=posts[i];int d=Bend(s+13)>0?-1:1;
            var p=P(s,d*(Monaco?6.72f:9.28f));
            if(DistanceToRoad(p,out _)<(Monaco?6.58f:9.16f))continue;
            Frame(p,Orient(s)*Ang(0,d*54));
            Box(guard,Y*.18f,V(1.87f,.51f,1.35f));
            Box(red,V(.59f,.69f,-.28f),V(.33f,.71f,.37f));
            var orange=Paint("Marshal orange","FF601B",.19f);
            foreach(int side in S){
                float x=.117f*side;
                Box(black,V(x,.477f,-.046f),V(.15f,.12f,.28f));
                Tube(orange,V(x,.52f,0),V(x,1.28f,0),.091f,.123f,8);
                Tube(bright,V(x,.68f,0),V(x,.748f,0),.101f,-1,8);
                Tube(orange,V(side*.245f,1.75f,0),V(side*.31f,1.43f,-.11f),.088f,.069f,8);
                Tube(orange,V(side*.31f,1.43f,-.11f),V(side*.173f,1.44f,-.216f),.069f,.061f,8);
                Oval(black,V(side*.131f,1.43f,-.21f),V(.063f,.071f,.087f),default,7,4);
            }
            Oval(orange,Y*1.51f,V(.237f,.389f,.166f),default,10,7,.69f);
            Oval(bright,Y*1.56f,V(.244f,.057f,.171f),default,10,5,.58f);
            Oval(bright,Y*2.02f,V(.16f,.183f,.163f),default,12,8);
            Oval(black,V(0,2.02f,-.067f),V(.151f,.083f,.134f),default,12,6,.75f);
            Tube(steel,V(-.66f,.35f,0),V(-.66f,2.82f,0),.029f);
            Box(navy,V(-.66f,2.69f,0),V(.67f,.55f,.08f));
            Sign((i+1).ToString("00"),V(-.66f,2.69f,-.048f),.42f,"FFF3EB");
            if(i%5==4)Flush(world,"Marshals "+i);
        }
        Flush(world,"Officials");
        Frame(Vector3.Zero,Quaternion.Identity);
    }
    void Tribune(float s,int d,int rows,float width){
        float offset=Monaco?8.6f:10.1f;
        var forward=Tangent(s);
        var q=Ang(0,Atan2(forward.X,forward.Z)*Rad2Deg);
        if(DistanceToRoad(P(s,d*(offset+rows*.87f)),out _)<7.3f)return;
        Frame(P(s,d*offset),q);
        for(int i=0;i<rows;i++){
            float h=1.5f+i*.63f;
            var a=V(i*.9f*d,h,0);
            Box(guard,a-Y*(h/2+1),V(.92f,h+2,width));
            var b=a+X*d*.88f+Y*.63f;
            Quad(seats,a-Z*width/2,b-Z*width/2,b+Z*width/2,a+Z*width/2,width/.61f,1,0,true);
            for(float z=-width*.46f;z<width*.49f;z+=.84f){
                if(R(0,1)<.23f)continue;
                var p=a+V(-.22f*d,.64f,z);
                var col=Random.Range(0,6) switch{0=>red,1=>navy,2=>amber,3=>black,_=>bright};
                var skin=(i+(int)Abs(z*3))%3==0?Paint("Sunlit skin","B16C46"):Paint("Warm skin","DAA17B");
                var head=p+Y*.345f;
                Oval(col,p,V(.163f,.295f,.222f),default,6,4,.78f);
                Oval(skin,head,V(.113f,.143f,.104f),default,6,4);
                Oval((int)Abs(z*4)%2==0?navy:bark,head+V(.021f*d,.079f,0),V(.115f,.081f,.116f),default,6,3,.82f);
                foreach(int side in S){
                    bool cheering=(i+(int)(z*3)+side)%6==0;
                    Oval(col,p+V(-.04f*d,.039f,.222f*side),V(.091f,.161f,.062f),Ang(-side*18),5,3);
                    var arm=p+V(-d*.155f,cheering?.322f:-.068f,.248f*side);
                    Oval(skin,arm,V(.063f,cheering?.23f:.158f,.052f),Ang(side*14,0,cheering?d*19:-d*61),5,3);
                }
            }
        }
        foreach(int k in S){
            var pos=V(d*rows*.88f,0,k*(width*.5f-.26f));
            Tube(steel,pos,pos+Y*(rows*.63f+4.3f),.086f);
            Tube(steel,pos+Y*(rows*.63f+4.26f),V(-d*.74f,rows*.63f+3.69f,pos.Z),.098f);
        }
        Box(bright,V(d*rows*.45f,rows*.63f+4,0),V(rows*.94f,.19f,width+.11f),Ang(0,0,d*4));
        var rim=V(-d*.24f,rows*.63f+3.61f,0);
        Box(navy,rim,V(.17f,.66f,width));
        Box(red,rim-Y*.299f,V(.19f,.08f,width));
        Sign(Monaco?"M O N A C O     /     M O N T E   C A R L O":"R I V A    /    M A R I N A",rim-X*d*.101f,.53f,"F0F1EE",90*d);
        foreach(int side in S){
            var foot=V(-d*.31f,.2f,side*(width/2-.38f));
            Tube(guard,foot,foot+Y*(rows*.63f+3.49f),.085f,-1,7);
            for(int j=0;j<rows;j++){
                var a=foot+V(d*j*.87f,rows*.63f+3.31f+j*.062f,0);
                Tube(guard,a,a+V(d*.87f,.062f,0),.078f,-1,7);
                Tube(guard,a,a+V(d*.87f,-.31f,0),.049f,-1,6);
                Tube(guard,a-Y*.39f,a+V(d*.87f,.062f,0),.049f,-1,6);
            }
        }
        Flush(world,"Grandstand "+s);
    }
    void Yacht(Vector3 pos,float angle,float size){
        Frame(pos,Ang(0,angle));
        Oval(bright,Y*.5f*size,V(2.74f,1.55f,10.6f)*size,default,22,9,.62f);
        Oval(navy,V(0,.56f,0)*size,V(2.76f,.29f,10.62f)*size,default,22,6,.52f);
        for(int j=0;j<3;j++){
            var p=V(0,1.83f+j*1.47f,-.7f*j)*size;
            Box(bright,p,V(5.4f-j*.74f,.28f,15-j*3)*size);
            Box(glass,p+Y*.74f*size,V(4.73f-j*.74f,1.29f,11.6f-j*3)*size);
            Box(bright,p+Y*1.37f*size,V(4.94f-j*.74f,.17f,12.4f-j*3)*size);
        }
        Tube(steel,Y*5*size,Y*9.6f*size,.09f,.042f);
        Box(bright,Y*7.2f*size,V(2.4f,.23f,.35f)*size);
        Oval(bright,V(.87f,7.6f,0)*size,V(.4f,.42f,.4f)*size);
        foreach(int d in S){
            Box(steel,V(2.32f*d,2.6f,0)*size,V(.044f,.046f,14.6f)*size);
            for(int i=-3;i<=3;i++)Box(steel,V(2.32f*d,2.22f,i*2.4f)*size,V(.034f,.84f,.035f)*size);
        }
    }
    void CoastalDetails(){
        Tribune(32,-1,6,23);Tribune(178,1,7,14);
        Tribune(375,-1,5,18);Tribune(605,-1,6,17);
        for(int i=0;i<6;i++)Yacht(V(-50-i*9,-2,-48),18,1.12f);
        Flush(world,"Charter fleet");
        for(int i=0;i<43;i++){
            float s=(i+.5f)*length/43;
            int d=i%3==1?-1:1;
            var pt=P(s,d*10.54f,-.19f);
            if(DistanceToRoad(pt,out _)<9.5f||s<63)continue;
            Frame(pt,Orient(s));
            Box(tile,Y*.18f,V(1.48f,.82f,6.72f));
            for(int j=-3;j<=3;j++){
                var p=V(0,.69f,j);
                Oval(green,p,V(.74f,R(.51f,1.18f),.9f),default,9,7,.82f,.47f);
                for(int k=0;k<4;k++)Oval(i%2==0?red:bright,p+V(-.58f*d,R(.2f,.62f),R(-.45f,.45f)),V(.124f,.123f,.144f),default,6,4);
            }
            if(i%7==0)Flush(world,"Planters "+i);
        }
        Flush(world,"Bougainvillea");
    }
}
