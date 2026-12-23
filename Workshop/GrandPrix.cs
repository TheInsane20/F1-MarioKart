using System.Numerics;
using static System.MathF;
using static Util;
using static Riva.Circuit;

namespace Riva.Workshop;

public sealed partial class Coast
{
    Material racingGreen=>Paint("Club green","04503F",.36f,.03f);
    Material raceRed=>Paint("Race red","BF1024",.31f,.08f);
    Material champagne=>Paint("Champagne","D9BB74",.6f,.38f);
    Material pitBlue=>Paint("Harbour blue","083358",.38f,.14f);
    Material wall=>Paint("Dressed stone","C9BFAC",.15f,0,"concrete_wall_004_diff_1k");

    void StreetsideBoards(){
        // Follow the curve in short sections. The sign face is on the racer's side of the mesh.
        void Boards(float start,float end,int d,int style,float height=1.26f,float bottom=.1f){
            var color=style switch{0=>racingGreen,1=>raceRed,2=>navy,3=>bright,_=>pitBlue};
            string logo=style switch{0=>"MONTE   CARLO",1=>"MONACO",2=>"R I V A     /     G P",3=>"CIRCUIT    DE    MONACO",_=>"PORT   HERCULE"};
            string letters=style switch{0=>"E7C67A",3=>"A31320",_=>"F6F5F0"};
            int parts=CeilToInt((end-start)/1.1f);
            float length=(end-start)/parts;
            for(int i=0;i<parts;i++){
                float s=start+(i+.5f)*length;
                float stretch=Max(.26f,1-5.32f*d*Bend(s));
                Frame(P(s,d*5.335f),Orient(s));
                Box(color,V(0,bottom+height*.5f,0),V(.074f,height,length*stretch+.042f));
                Box(style==0?champagne:guard,V(0,bottom+height-.014f,0),V(.092f,.032f,length*stretch+.074f));
            }
            int count=Math.Max(1,FloorToInt((end-start)/(style==3?9.4f:style==0?8.3f:7.55f)));
            for(int j=0;j<count;j++){
                float s=Lerp(start,end,(j+.5f)/count);
                float curve=Abs(Bend(s));
                float size=Min(style==3?.696f:.84f,height*.71f)*(curve>.035f?.55f:curve>.015f?.76f:1);
                Frame(P(s,d*5.283f,bottom+height*.53f),Orient(s)*Ang(0,d*90));
                Sign(logo,V(0,0,-Min(.285f,.024f+curve*3.8f)),size,letters);
                if(Abs(Bend(s-2.75f))>.007f||Abs(Bend(s+2.75f))>.007f||curve>.006f)continue;
                if(style==0){
                    Tube(champagne,V(-2.86f,.02f,0),V(-2.86f,.02f,-.019f),.36f,-1,25);
                    Tube(racingGreen,V(-2.86f,.02f,-.019f),V(-2.86f,.02f,-.023f),.305f,-1,25);
                    Box(bright,V(-2.86f,.125f,-.024f),V(.032f,.25f,.015f));
                    Box(bright,V(-2.78f,-.016f,-.024f),V(.16f,.03f,.015f),Ang(0,0,-23));
                }else if(style==1){
                    for(int k=0;k<3;k++)Box(bright,V(-2.47f+.255f*k,0,-.024f),V(.158f,.69f,.018f),Ang(0,0,-32));
                }
            }
            Flush(world,"Advertising "+start+" "+d);
        }
        Boards(-99,-54,1,1);Boards(-51,86,-1,0);Boards(-26,47,1,1);Boards(56,123,1,2);
        Boards(108,175,-1,3);Boards(172,217,1,0);Boards(184,235,-1,1,1.63f);
        Boards(263,329,-1,2);Boards(389,473,1,4);Boards(495,591,-1,0);
        Boards(639,715,1,3);Boards(738,791,1,1);Boards(818,879,-1,2);
        Boards(874,948,1,0);Boards(996,1062,1,1);Boards(1093,1151,-1,2);
        Boards(1176,1221,1,0);Boards(1211,1241,-1,1);Boards(1234,1297,1,2,1.72f);
        Boards(1242,1287,-1,3,1.04f);Boards(1290,1345,-1,0);Boards(1395,1455,-1,1);
        Boards(1465,1524,1,4);Boards(1922,1983,-1,2);Boards(1990,2070,1,4);
        Boards(2069,2122,-1,1);Boards(2128,2188,1,3);Boards(2210,2325,-1,4);
        Boards(2243,2329,1,0);Boards(2351,2391,1,1);Boards(2412,2509,-1,2);
        Boards(2440,2520,1,3);Boards(2543,2635,-1,4);Boards(2591,2685,1,0);
        Boards(2702,2777,-1,1);Boards(2792,2864,1,3);Boards(2882,2942,-1,1);
        Boards(2968,3029,1,2);Boards(3058,3104,-1,0);Boards(3117,3200,1,1);
        Boards(3173,3255,-1,2);
    }
    void Footbridge(float s,int style){
        Frame(At(s),Orient(s));
        float h=5.64f;
        foreach(int d in S){
            for(int k=0;k<3;k++){
                float x=d*(6.38f+k*.66f);
                Tube(guard,V(x,-.9f,-.75f),V(x,h+1.14f,-.75f),.089f,-1,9);
                Tube(guard,V(x,-.9f,.75f),V(x,h+1.14f,.75f),.089f,-1,9);
            }
            for(int k=0;k<7;k++)Tube(guard,V(d*6.43f,k,-.69f),V(d*6.43f,k+1,.69f),.046f);
        }
        Box(black,V(0,h-.58f,0),V(15.82f,.33f,2.56f));
        Box(style==0?raceRed:style==1?racingGreen:pitBlue,V(0,h+.28f,-1.25f),V(15.75f,1.91f,.18f));
        for(int k=-9;k<=9;k++){
            Box(guard,V(k*.85f,h+1.449f,-1.06f),V(.044f,.66f,.048f));
            Box(lamp,V(k*.85f,h-.768f,0),V(.043f,.032f,1.9f));
        }
        Box(guard,V(0,h+1.78f,-1.06f),V(15.58f,.048f,.077f));
        Sign(style==0?"MONACO     GRAND   PRIX":style==1?"M O N T E     C A R L O":"P O R T     H E R C U L E",V(0,h+.32f,-1.365f),1.25f,style==1?"F1CD80":"FFFFFF");
        foreach(int d in S)for(int k=0;k<3;k++)
            Box(style==1?champagne:bright,V(d*(6.11f+k*.47f),h+.29f,-1.371f),V(.29f,1.47f,.042f),Ang(0,0,-23));
        Flush(world,"Spectator bridge "+s);
    }
    void Crane(float s,int side,float angle){
        var pos=P(s,side*12.8f,-1.21f);
        if(DistanceToRoad(pos,out _)<9.7f)return;
        Frame(pos,Orient(s)*Ang(0,angle));
        var orange=Paint("Crane yellow","F39814",.4f,.13f);
        Box(black,Y*1.16f,V(3.2f,2.3f,6.18f));
        Box(orange,Y*2.6f,V(3.45f,1.14f,4.23f));
        Box(glass,V(.93f,4.11f,-1.08f),V(1.42f,2.09f,2.42f));
        Box(orange,V(.93f,5.24f,-1.08f),V(1.57f,.21f,2.59f));
        var tip=V(.02f,22.44f,11.46f);
        foreach(int d in S){
            var p=V(d*.49f,2.96f,-1.54f);
            var top=tip+X*.32f*d;
            Tube(orange,p,top,.193f,.125f,8);
            Tube(orange,p+Z*.99f,top+Z*.62f,.164f,.108f,8);
            for(int j=0;j<20;j++){
                var a=Vector3.Lerp(p,top,j*.05f)+Z*(j%2==0?.79f:0);
                var b=Vector3.Lerp(p,top,(j+1)*.05f)+Z*(j%2==1?.79f:0);
                Tube(orange,a,b,.066f,-1,6);
            }
            Tube(black,top,V(0,13.34f,11.44f),.025f,-1,6);
        }
        Box(orange,tip,V(1.19f,.69f,1.28f));
        Box(black,V(0,13.21f,11.44f),V(.49f,.59f,.49f));
        Ring(orange,V(0,12.72f,11.44f),X,.22f,.052f,15);
        Flush(world,"Recovery crane "+s);
    }
    void HotelTerraces(){
        Frame(V(365,10,427),Ang(0,171));
        // Glazed loggias, individual sun blinds, cafe parasols and guests along the hairpin.
        for(int j=1;j<=8;j++){
            float level=3.23f+j*3.21f;
            for(int i=-9;i<=9;i++){
                var p=V(i*4,level,-21.7f);
                Box(wall,p,V(3.98f,.18f,2.38f));
                Box(guard,p+V(0,1.06f,-1.13f),V(4,.054f,.065f));
                for(int k=-4;k<=4;k++)Box(guard,p+V(k*.44f,.55f,-1.13f),V(.032f,1.04f,.043f));
                if((j+i)%4==0){
                    Box(i%2==0?raceRed:pitBlue,p+V(0,.63f,-1.19f),V(2.73f,.79f,.038f));
                    Box(bright,p+V(0,.43f,-1.22f),V(2.72f,.36f,.032f));
                }
                if(i%3!=0&&j<8)Box((i+j)%3==0?navy:tile,p+V(0,2.55f,.01f),V(3.81f,.114f,2.58f),Ang(-12));
                for(int n=0;n<3;n++){
                    if(R(0,1)<.31f)continue;
                    var person=p+V(n-1,1.09f,R(-.89f,-.54f));
                    Oval(n==0?bright:n==1?navy:red,person,V(.208f,.39f,.145f),default,6,4,.86f);
                    Oval(brass,person+Y*.49f,V(.122f,.155f,.118f),default,6,4);
                    Oval(black,person+Y*.58f,V(.122f,.081f,.123f),default,6,3);
                }
            }
        }
        Flush(world,"Fairmont terraces");
        for(int k=0;k<28;k++){
            float s=1231+k*2.87f;
            var p=P(s,7.89f,-.3f);
            if(DistanceToRoad(p,out _)<7.28f)continue;
            Frame(p,Orient(s));
            Box(tile,V(0,.64f,0),V(1.45f,1.42f,3.06f));
            for(int j=-2;j<=2;j++){
                var a=V(0,1.47f,j*.59f);
                Oval(green,a,V(.81f,.63f,.62f),default,9,6,.88f,.28f);
                for(int u=0;u<7;u++)Oval(k%2==0?red:bright,a+V(-.61f,R(.11f,.43f),R(-.44f,.44f)),V(.117f,.123f,.133f),default,6,4);
            }
        }
        Flush(world,"Hairpin flowers");
    }
    void RaceWeekend(){
        StreetsideBoards();HotelTerraces();
        Footbridge(174,0);Footbridge(545,1);Footbridge(1482,0);Footbridge(2039,2);
        Footbridge(2356,1);Footbridge(2898,0);Footbridge(3190,1);
        Crane(188,-1,18);Crane(1126,-1,-36);Crane(1232,1,-32);
        Crane(2125,1,19);Crane(2365,-1,16);Crane(2718,-1,19);Crane(2942,-1,28);
        // Tile-faced retaining walls, iron railings and dense greenery on the climb.
        foreach(int station in new[]{144,231,273,318,387,476,541,658,783,898,1096,1331,2255,2294,2488,3006}){
            int side=station>2050?1:-1;
            for(int j=0;j<10;j++){
                float s=station+j*4.37f;
                var a=P(s,side*10.8f,-1);
                if(DistanceToRoad(a,out _)<9.6f)continue;
                Frame(a,Orient(s));
                Box(wall,Y*1.17f,V(1.66f,5.04f,4.69f));
                Box(tile,Y*3.68f,V(1.98f,.28f,4.71f));
                for(int k=0;k<3;k++){
                    var pos=V(0,3.76f,k*1.45f-1.46f);
                    Oval(green,pos,V(1,R(.64f,1.44f),1.21f),default,8,6,.67f,.64f);
                }
                if(j%3==0)Palm(a+Y*3.63f,R(5,8));
            }
            Flush(world,"Terrace "+station);
        }
    }
}
