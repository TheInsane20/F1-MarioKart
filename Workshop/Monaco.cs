using System.Numerics;
using static System.MathF;
using static Riva.Circuit;
using static Util;
using System.Globalization;

namespace Riva.Workshop;

public sealed partial class Coast
{
    Material frontage=>Paint("Facade","E0C9AB");
    // Riviera.dat is a local metric extract of OSM building rings, piers and shore.
    // Each record holds base elevation and storeys, then a triangulated roof.
    void Districts(){
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        int count=0;
        foreach(var row in File.ReadLines("Workshop/Riviera.dat")){
            var parts=row.Split('|');
            var data=parts[0].Split(' ',StringSplitOptions.RemoveEmptyEntries);
            var indices=parts[1].Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            bool block=data[0]=="B",relief=data[0]=="G";
            int levels=relief?0:int.Parse(data[2]);
            float top=relief?0:float.Parse(data[1])+levels*3.22f;
            var points=new List<Vector3>();
            for(int j=relief?1:3;j<data.Length;j+=relief?3:2)
                points.Add(V(float.Parse(data[j]),relief?float.Parse(data[j+1]):top,float.Parse(data[j+(relief?2:1)])));
            Frame(Vector3.Zero,Quaternion.Identity);
            var coating=block?(count%5==0?roof:tile):concrete;
            for(int j=0;j<indices.Length;j+=3){
                var a=points[indices[j]];var b=points[indices[j+2]];var c=points[indices[j+1]];
                if(Vector3.Cross(b-a,c-a).LengthSquared()<.000001f)continue;
                var mat=relief?(a.Y>7?(a.Y>57?stone:grass):concrete):coating;
                Triangle(mat,a,b,c);
            }
            if(relief){Flush(world,"Terrain");continue;}
            float dist=DistanceToRoad(points[0],out _);
            if(block&&levels>=4&&dist<230){
                var centre=Vector3.Zero;
                foreach(var corner in points)centre+=corner;
                centre/=points.Count;
                if(DistanceToRoad(centre,out _)>12){
                    Box(concrete,centre+Y*.96f,V(5.7f,1.94f,3.41f));
                    Box(bright,centre+Y*1.96f,V(6,.19f,3.69f));
                    Box(guard,centre+V(1.32f,2.41f,0),V(1.65f,.86f,1.17f));
                    Tube(steel,centre+X*2.57f,centre+X*2.57f+Y*5.87f,.056f,-1,6);
                }
            }
            for(int j=0;j<points.Count;j++){
                var a=points[j];var b=points[(j+1)%points.Count];
                float span=(b-a).Length();
                if(span<.01f)continue;
                float h=block?top+1:4;
                Quad(block?frontage:concrete,a-Y*h,a,b,b-Y*h,Max(1,Round(span/3.08f)),h/3.22f,1-h/3.22f);
                if(!block||dist>89||span<3.5f)continue;
                var outDir=Vector3.Cross(Y,(b-a).Unit());
                // Shaded projecting balcony slabs and glazed rails in the foreground.
                for(int floor=0;floor<=Min(12,levels);floor++){
                    var aa=a-Y*3.22f*floor;var bb=b-Y*3.22f*floor;
                    var depth=outDir*(floor==0?.46f:.92f);
                    Quad(tile,aa,bb,bb+depth,aa+depth,span*.38f,1,0,true);
                    Quad(bright,aa+depth-Y*.15f,aa+depth,bb+depth,bb+depth-Y*.15f);
                    if(floor==0||floor==levels||dist>54)continue;
                    Quad(glass,aa+depth,aa+depth+Y*.79f,bb+depth+Y*.79f,bb+depth);
                    Quad(steel,aa+depth+Y*.79f,aa+depth+Y*.85f,bb+depth+Y*.85f,bb+depth+Y*.79f);
                    if(floor%3==1&&span>6){
                        var tint=count%2==1?red:tile;
                        Quad(tint,aa+Y*2.58f,aa+Y*2.79f+depth*.95f,bb+Y*2.79f+depth*.95f,bb+Y*2.58f,2,1,0,true);
                    }
                }
            }
            if(!block||++count%32==0)Flush(world,"Monte Carlo "+count);
        }
        Flush(world,"Condamine");
    }
    void Casino(){
        Frame(V(250,42,359),Ang(0,65));
        var jade=Paint("Verdigris","437267",.38f,.35f);
        Box(tile,V(0,7.8f,0),V(65,23,29));
        Box(bright,V(0,18,0),V(67,.87f,30));
        for(int i=-8;i<=8;i++){
            var p=V(i*3.43f,0,-14.7f);
            Box(glass,p+Y*5,V(2.38f,10.9f,.65f));
            Oval(glass,p+Y*10,V(1.19f,1.56f,.39f));
            Tube(bright,p+X*1.66f,p+X*1.66f+Y*12,.37f,.27f,12);
            Box(bright,p+Y*12,V(3.4f,.64f,1.52f));
            Box(glass,p+Y*14.83f,V(1.62f,3.3f,.49f));
        }
        foreach(int side in S){
            var a=V(side*14.7f,0,-14.8f);
            Box(tile,a+Y*12,V(8,26,7));
            for(int i=-1;i<=1;i++){
                Box(glass,a+V(i*2.17f,9,-3.61f),V(1.27f,17,.31f));
                Tube(bright,a+V(i*2.25f+.96f,0,-3.8f),a+V(i*2.25f+.96f,19,-3.8f),.32f,.19f);
            }
            for(int j=0;j<4;j++)Box(bright,a+Y*(18+2*j),V(8.92f,.54f,7.94f));
            Oval(jade,a+Y*25,V(4.49f,6.74f,4),default,24,14,.79f);
            Tube(brass,a+Y*31,a+Y*35,.67f,.09f);
            Oval(brass,a+Y*34,V(.5f,.56f,.5f));
        }
        Box(tile,V(0,21,-14.77f),V(19,6,4));
        Tube(brass,V(0,22,-16.88f),V(0,22,-17.34f),2.55f,-1,26);
        Tube(bright,V(0,22,-17.34f),V(0,22,-17.4f),2.31f,-1,26);
        Box(black,V(0,22.91f,-17.5f),V(.13f,1.87f,.1f));
        Box(black,V(.65f,22,-17.5f),V(1.49f,.12f,.1f));
        Sign("C A S I N O     D E     M O N T E  C A R L O",V(0,12,-15.58f),1.05f,"3D2D1B");
        Frame(V(205,41.1f,385),Quaternion.Identity);
        Tube(tile,-Y*3,Y*.84f,8.7f);
        Tube(glass,Y*.84f,Y*.92f,7.96f);
        Oval(steel,Y*3.64f,V(3,3,3),default,36,20);
        Flush(world,"Place du Casino");
        Frame(V(133,42,389),Ang(0,-105));
        Box(frontage,V(0,10,0),V(53,34,38));
        for(int j=0;j<8;j++)Box(tile,V(0,4+j*3.2f,0),V(55,.36f,39.7f));
        foreach(int d in S){
            var p=V(d*23,0,-16);
            Tube(tile,p-Y*6,p+Y*29,5.7f,-1,24);
            Oval(jade,p+Y*29,V(6,7,6),default,28,12);
            for(int j=0;j<8;j++)Tube(bright,p+Y*(j*3.2f+4),p+Y*(j*3.2f+4.29f),6.22f,-1,24);
        }
        Sign("H O T E L    D E    P A R I S",V(0,10,-20),1.3f,"553B20");
        Flush(world,"Hotel de Paris");
        Frame(V(365,10,427),Ang(0,171));
        Box(frontage,V(0,13,0),V(76,31,41));
        for(int j=0;j<9;j++){
            Box(tile,V(0,3+j*3.21f,0),V(78,.41f,43));
            Box(glass,V(0,3.71f+j*3.21f,-21.25f),V(77,.84f,.31f));
        }
        Sign("M O N T E   C A R L O",V(0,28,-21.6f),2,"F7EAC2");
        for(int k=-9;k<=9;k++){
            Box(tile,V(k*4,12,-21.56f),V(.29f,28,.39f));
            if(k%4==0)Box(navy,V(k*4,8.16f,-22.02f),V(3.52f,1.16f,1.44f),Ang(-9));
        }
        Flush(world,"Grand Hotel");
        for(int j=0;j<5;j++)Palm(P(1246+j*8,-8.36f,-1),6+j*.71f);
        Flush(world,"Hairpin garden");
    }
    void Waterfront(){
        Frame(Vector3.Zero,Quaternion.Identity);
        Quad(Paint("Water","165367"),V(-1800,0,-1800),V(-1800,0,1800),V(1800,0,1800),V(1800,0,-1800));
        Flush(world,"Water",false);
        for(int j=0;j<3;j++)for(int k=0;k<11;k++){
            float x=-169+k*13.6f,z=-229+j*96;
            Yacht(V(x,0,z),R(-7,7),R(1.07f,1.94f));
            if(k==10)Flush(world,"Port Hercule "+j);
        }
        for(int k=0;k<16;k++)Yacht(V(-172+k*18.6f,0,48-k*.29f),-8,R(1.19f,2.32f));
        for(int k=0;k<8;k++)Yacht(V(-201+k*13.4f,0,64+k*1.91f),-5,R(1.31f,1.7f));
        Flush(world,"Quai");
        Frame(V(-254,2.61f,-154),Ang(0,-9));
        Box(bright,Vector3.Zero,V(39,1,69));
        Box(Paint("Pool","1ababb",.83f),Y*.54f,V(25,.11f,50));
        for(int i=-4;i<=4;i++)Box(i%2==0?red:amber,V(i*2.5f,.625f,0),V(.08f,.069f,50));
        Flush(world,"Piscine");
        for(int j=0;j<16;j++){
            float s=3048+j*13.4f;
            Frame(P(s,15.7f,-.21f),Orient(s));
            Box(tile,V(0,2.73f,0),V(10,7.82f,13.48f));
            Box(glass,V(-5.14f,5.31f,0),V(.57f,2.46f,13.26f));
            Box(navy,V(-5.13f,1.82f,0),V(.54f,3.83f,12.49f));
            Box(bright,V(0,6.87f,0),V(13.22f,.52f,13.65f));
            Box(j%3==0?red:navy,V(-5.61f,3.79f,0),V(1.23f,.86f,13.44f));
            Sign("RIVA     /     GARAGE   "+(j+1),V(-6.27f,3.82f,0),.71f,"FFFFFF",90);
            for(int n=-2;n<=2;n++)Box(steel,V(-5.49f,2.81f,n*2.56f),V(.16f,6.61f,.14f));
        }
        Flush(world,"Boulevard Albert Premier");
        foreach(int s in new[]{-68,-41,-14,13,40,67,94,121,148})Tribune(s,1,8,25);
        foreach(int s in new[]{2405,2440,2480,2510,2630,2660,2804,2835})Tribune(s,-1,7,23);
    }
    // Side streets are clipped to the terrain triangles, outside the racing strip.
    void Streets(){
        int id=0;
        Frame(Vector3.Zero,Quaternion.Identity);
        var pavement=Paint("Street asphalt","797D83",.21f,0,"concrete_wall_004_diff_1k");
        var walk=Paint("Street paving","E4DCCC",.22f,0,"concrete_wall_004_diff_1k");
        var plant=new System.Random(147);
        foreach(var row in File.ReadLines("Workshop/Streets.dat")){
            var p=row.Split(' ');
            Vector3 Point(int i)=>V(float.Parse(p[i]),float.Parse(p[i+1]),float.Parse(p[i+2]));
            if(p[0]=="T"){
                var a=Point(1);
                float h=5.4f+plant.NextSingle()*6.1f;
                Tube(bark,a-Y*.49f,a+Y*h*.78f,.173f,.11f,6);
                for(int j=0;j<4;j++){
                    float radius=h*(.16f+plant.NextSingle()*.11f);
                    var pos=a+V(plant.NextSingle()*2-1,h*.7f+plant.NextSingle()*2,plant.NextSingle()*2-1);
                    Oval(j%3!=1?green:light,pos,V(radius,radius*1.3f,radius),default,8,6,.94f,.59f);
                }
            }else{
                var a=Point(1);var b=Point(4);var c=Point(7);
                if(Vector3.Cross(b-a,c-a).LengthSquared()>.00001f)
                    Triangle(p[0]=="S"?pavement:walk,a,b,c);
            }
            id++;
            if(id%(p[0]=="T"?68:4200)==0)Flush(world,"Street "+id);
        }
        Flush(world,"Public gardens");
    }
    void City(){
        Districts();Casino();Waterfront();Streets();
        Frame(Vector3.Zero,Quaternion.Identity);
        for(int i=0;i<54;i++){
            float theta=-2.15f+i*.049f;
            var p=V(Sin(theta)*1430,-160,Cos(theta)*1430);
            Oval(stone,p,V(R(170,400),R(390,830),R(180,420)),Ang(0,i*37),28,14,1.13f,.31f);
        }
        Flush(world,"Distant mountains");
        for(int i=0;i<167;i++){
            float s=218+i*7.72f;
            if(i%4==0||s>1190&&s<1380)continue;
            var pt=P(s,i%2==0?-9:9,-.92f);
            if(DistanceToRoad(pt,out _)<8)continue;
            if(i%3==0)Palm(pt,R(6,10));
            else{
                Frame(pt,Quaternion.Identity);
                Tube(bark,-Y*3,Y*5,.21f,.14f,7);
                for(int j=0;j<6;j++)Oval(j%4==0?light:green,V(R(-1,1),R(4,6),R(-1,1)),V(1.65f,1.73f,1.87f),default,9,6,.95f,.51f);
            }
            if(i%17==1)Flush(world,"Gardens "+i);
        }
        Flush(world,"Jardin");RaceWeekend();
    }
}
