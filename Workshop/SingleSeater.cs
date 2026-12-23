using System.Numerics;
using static System.MathF;
using static Fabrication;

namespace Riva.Workshop;

// Longitudinal dimensions in metres. Rear axle at -1.55, front axle at +1.85.
// The sprung body, steering wheel, helmet, wheel assemblies and lights are separate meshes.
public sealed class SingleSeater : Coachwork
{
    Team team;
    Material paint,trim,body,plate,front,wing,deck,halo;
    readonly Material weave=Paint("Composite weave","222830",.58f,.46f);
    readonly Material edge=Paint("Machined titanium","6D747E",.73f,.84f);
    readonly Material gold=Paint("Anodised fastener","EEA435",.69f,.64f);
    readonly Material tyre=Paint("Wrap 0 5","222226",.34f);
    readonly Material bead=Paint("Soft compound","EE392E",.27f);
    readonly Material lit=Paint("Rain LEDs","FD1A0B",.52f,.1f,null,3.2f);
    readonly Material vent=Paint("Duct","07090D",.16f);
    static float Shape(float f,float exp)=>Sign(f)*Pow(Abs(f),exp);
    record struct Section(float z,float x,float y,float w,float h,float shape=.67f);
    void Shell(Material m,int side,params Section[] sections){
        Loft(m,36,sections.Length-1,(i,a)=>{
            var c=sections[i];
            if(m==body&&c.z>1)c=c with{w=c.w*team.Nose};
            if(m==body&&side!=0&&c.z<.5f){
                float scale=1+(team.Pod-1)*Min(1,(.5f-c.z)*1.64f);
                c=c with{w=c.w*scale,shape=.66f+(1-team.Pod)*1.8f};
            }
            return V(side*c.x+c.w*Shape(Cos(a),c.shape),c.y+c.h*Shape(Sin(a),c.shape),c.z);
        });
    }
    // Cambered, swept multi-element wings with a rounded leading edge and thin trailing edge.
    void Foil(Material m,float span,float y,float z,float chord,float thick,float incidence,float sweep,float rise){
        Loft(m,24,32,(i,a)=>{
            float x=(i-16)/16f, t=.5f+.5f*Cos(a), u=x*x;
            float width=chord*(1-.24f*u);
            float camber=-.057f*width*Sin(t*PI);
            float section=y-Sin(a)*thick*(.44f+.56f*t)+camber+incidence*(.5f-t)+rise*u*u;
            return V(span*.5f*x,section,z+(t-.5f)*width-sweep*u);
        });
    }
    void Link(Vector3 a,Vector3 b,float radius){
        Tube(weave,a,b,radius,radius*.85f,10);
        Tube(edge,Vector3.Lerp(a,b,.88f),b,radius*.94f,-1,8);
    }
    void Cell(){
        Shell(weave,0,new(-2.17f,0,.18f,.44f,.02f),new(-1.58f,0,.115f,.49f,.073f),
            new(-1.12f,0,.079f,.758f,.039f),new(.61f,0,.068f,.79f,.032f),
            new(.93f,0,.082f,.54f,.03f),new(1.14f,0,.13f,.171f,.03f));
        Shell(body,0,new(-1.8f,0,.32f,.07f,.08f),new(-1.6f,0,.37f,.155f,.20f),
            new(-.94f,0,.403f,.245f,.276f),new(-.32f,0,.414f,.32f,.31f),
            new(.42f,0,.38f,.332f,.282f),new(.69f,0,.39f,.318f,.27f),
            new(.98f,0,.405f,.274f,.218f),new(1.32f,0,.43f,.222f,.167f),
            new(1.79f,0,.44f,.167f,.116f),new(2.04f,0,.409f,.148f,.109f),
            new(2.47f,0,.298f,.122f,.101f),new(2.82f,0,.19f,.111f,.077f),
            new(2.9f,0,.181f,.085f,.061f),new(2.938f,0,.175f,.012f,.009f));
        // Raised engine spine, dorsal fin and three-part induction scoop.
        Shell(body,0,new(-1.77f,0,.457f,.053f,.048f),new(-1.49f,0,.53f,.076f,.103f),
            new(-.95f,0,.621f,.156f,.189f),new(-.6f,0,.68f,.186f,.264f),
            new(-.33f,0,.784f,.179f,.331f),new(-.206f,0,.79f,.142f,.308f));
        Quad(body,V(0,.6f,-1.57f),V(0,.91f,-1.18f),V(0,1.094f,-.319f),V(0,.681f,-.32f),1,1,0,true);
        Tube(trim,V(0,.909f,-1.18f),V(0,1.096f,-.319f),.014f,-1,8);
        Oval(team.Name=="Williams"?Paint("Copper","C67B42",.7f,.55f):halo,V(0,1.018f,-.225f),V(.175f,.103f,.149f),default,32,14,.69f);
        Oval(vent,V(0,1.02f,-.119f),V(.142f,.084f,.067f),default,32,14,.78f);
        foreach(int d in S)Box(paint,V(d*.065f,1.015f,-.052f),V(.009f,.156f,.019f),Ang(0,0,14*d));
        Box(weave,V(0,1.153f,-.279f),V(.033f,.109f,.073f));
        Oval(amber,V(0,1.199f,-.266f),V(.137f,.029f,.056f),default,20,8,.55f);
        Tube(black,V(0,1.197f,-.225f),V(0,1.197f,-.194f),.016f);
        foreach(int d in S){
            // Undercut sidepod tapers to a narrow coke-bottle tail at the gearbox.
            Shell(body,d,new(-1.32f,.213f,.323f,.067f,.092f),new(-1.05f,.257f,.338f,.168f,.143f),
                new(-.72f,.315f,.333f,.253f,.19f),new(-.34f,.389f,.361f,.333f,.201f),
                new(.09f,.439f,.39f,.346f,.204f),new(.378f,.461f,.419f,.341f,.189f),
                new(.564f,.482f,.467f,.294f,.147f),new(.662f,.486f,.471f,.262f,.112f));
            Oval(vent,V(d*.509f,.47f,.637f),V(.233f,.084f,.083f),Ang(0,-7*d),32,10,.56f);
            Oval(trim,V(d*.538f,.56f,.652f),V(.235f,.018f,.084f),Ang(0,-7*d),22,8,.57f);
            for(int i=0;i<team.Louvres;i++){
                var pos=V(d*(.434f-.007f*i),.605f-.0075f*i,.239f-i*.066f);
                Oval(weave,pos,V(.121f,.008f,.022f),Ang(-7,d*15),14,6,.69f);
            }
            for(int k=0;k<3;k++){
                var a=V(d*(.63f+.021f*k),.568f-k*.012f,-.15f);
                var b=V(d*(.37f+.026f*k),.471f-k*.011f,-.91f);
                Tube(k==2?trim:weave,a,b,.009f,.006f,8);
            }
            Box(weave,V(.772f*d,.104f,-.19f),V(.047f,.085f,1.54f));
            Box(trim,V(.797f*d,.132f,-.19f),V(.011f,.023f,1.53f));
            for(int j=0;j<3;j++)Box(weave,V(d*(.538f+j*.092f),.155f,.724f),V(.014f,.19f,.267f),Ang(12,d*-19));
        }
        // Gearbox casing, rear crash structure and the four inboard wishbone clevises.
        Shell(weave,0,new(-2.135f,0,.302f,.053f,.091f),new(-2.02f,0,.322f,.115f,.128f),
            new(-1.93f,0,.358f,.144f,.155f),new(-1.71f,0,.352f,.171f,.193f),
            new(-1.39f,0,.348f,.18f,.193f));
        for(int side=-1;side<=1;side+=2){
            foreach(int k in S){
                var bracket=V(side*.128f,.364f+.092f*k,-1.934f);
                Box(weave,bracket,V(.065f,.057f,.114f));
                Tube(edge,bracket,bracket+X*side*.041f,.017f,-1,12);
            }
            Link(V(.114f*side,.27f,-2.008f),V(.092f*side,.163f,-2.124f),.014f);
        }
        for(int i=-4;i<=4;i++)Box(weave,V(i*.097f,.111f,-1.924f),V(.015f,.156f,.527f),Ang(9));
        Box(vent,V(0,.17f,-2.154f),V(.944f,.102f,.042f));
        for(int j=-4;j<=4;j++)Box(weave,V(j*.101f,.124f,-2.187f),V(.012f,.139f,.036f),Ang(5));
        Box(weave,V(0,.148f,-2.155f),V(.987f,.054f,.087f));
        Tube(edge,V(0,.466f,-1.53f),V(0,.488f,-2.012f),.086f,-1,32);
        Tube(vent,V(0,.488f,-2.012f),V(0,.489f,-2.017f),.076f,-1,32);
        Ring(gold,V(0,.488f,-2.015f),Z,.08f,.005f);
    }
    void Aero(){
        Foil(weave,1.88f,.106f,2.917f,.379f,.039f,.057f,.098f,.034f);
        Foil(deck,1.855f,.182f,2.683f,.219f,.018f,.091f,team.Sweep,.045f);
        Foil(trim,1.84f,.258f,2.567f,.157f,.012f,.09f,-.009f,.039f);
        Foil(weave,1.832f,.307f,2.509f,.097f,.009f,.057f,-.039f,.043f);
        foreach(int d in S){
            Oval(front,V(.93f*d,.219f,2.746f),V(.018f,.154f,.312f),Ang(9),26,12,.42f);
            Oval(weave,V(.93f*d,.086f,2.726f),V(.026f,.034f,.324f),default,20,8,.44f);
            for(int i=0;i<3;i++){
                float x=d*(.245f+.284f*i);
                Box(weave,V(x,.214f,2.654f),V(.013f,.18f,.051f),Ang(-28));
            }
            Link(V(.099f*d,.13f,2.749f),V(.084f*d,.265f,2.675f),.018f);
            // Swan-neck wing supports and sculpted rear end plates.
            Link(V(.093f*d,.272f,-1.794f),V(.093f*d,.834f,-1.82f),.036f);
            Link(V(.093f*d,.832f,-1.82f),V(.093f*d,.872f,-1.956f),.033f);
            Shell(weave,d,new(-2.17f,.536f,.801f,.012f,.161f),new(-2.09f,.536f,.718f,.017f,.247f),
                new(-1.876f,.536f,.616f,.014f,.283f),new(-1.74f,.536f,.642f,.012f,.193f),
                new(-1.702f,.536f,.716f,.006f,.09f));
            Oval(plate,V(.549f*d,.79f,-1.975f),V(.013f,.137f,.207f),Ang(12),26,10,.47f);
            Box(lit,V(.537f*d,.764f,-2.182f),V(.017f,.192f,.018f));
            for(int i=0;i<3;i++)Box(trim,V(.559f*d,.677f+i*.022f,-2.089f),V(.009f,.011f,.057f),Ang(-20));
        }
        Foil(weave,1.041f,.419f,-1.997f,.243f,.02f,.099f,.012f,.017f);
        Foil(weave,1.073f,.735f,-1.943f,.379f,.042f,.149f,.013f,.067f);
        Foil(paint,1.073f,.893f,-2.108f,.141f,.025f,.147f,.006f,.013f);
        Box(wing,V(0,.889f,-2.177f),V(1.04f,.164f,.018f),Ang(-7));
        Box(trim,V(0,.972f,-2.186f),V(1.032f,.012f,.017f));
        Oval(black,V(0,.841f,-1.974f),V(.041f,.048f,.157f),Ang(23),18,8);
        Box(black,V(0,.31f,-2.119f),V(.107f,.188f,.079f));
    }
    void Wheels(int d,bool back){
        float r=.354f,w=back?.188f:.141f;
        Lathe(tyre,Vector3.Zero,X,new Vector2[]{new(.227f,-w),new(.286f,-w),new(.322f,-w*.96f),new(.344f,-w*.874f),
            new(.353f,-w*.773f),new(r,0),new(.353f,w*.773f),new(.344f,w*.874f),
            new(.322f,w*.96f),new(.286f,w),new(.227f,w)},64);
        var p=X*w*d;
        Ring(bead,p-X*d*.002f,X,.311f,.0062f,54);
        Ring(bead,p,X,.251f,.0036f,54);
        Ring(edge,p,X,.229f,.009f,54);
        Tube(black,-X*w,X*w,.228f,-1,44);
        Tube(edge,p-X*.011f*d,p+X*.001f*d,.19f,-1,44);
        Tube(weave,p,p+X*d*.005f,.153f,-1,42);
        for(int j=0;j<18;j++){
            var q=Ang(20*j);
            var radial=Vector3.Transform(Y,q);
            Box(weave,p+X*d*.005f+radial*.162f,V(.01f,.124f,.018f),q*Ang(14));
            if(j%3==1)Box(edge,p+X*d*.012f+radial*.147f,V(.009f,.136f,.011f),q*Ang(14));
        }
        Tube(weave,p,p+X*.013f*d,.094f,-1,26);
        Ring(edge,p+X*.014f*d,X,.07f,.007f,25);
        Tube(gold,p,p+X*.025f*d,.049f,-1,6);
        Tube(vent,p+X*.025f*d,p+X*.026f*d,.031f,-1,18);
    }
    void Suspension(){
        foreach(int d in S)foreach(int end in S){
            float z=end<0?-1.55f:1.85f;
            var hub=V(d*.686f,.354f,z);
            Tube(edge,hub-X*.13f*d,hub+X*d*.045f,.098f,-1,20);
            Oval(weave,hub-X*.123f*d,V(.064f,.192f,.164f),default,24,14,.6f);
            foreach(int k in S){
                var outer=hub+Y*.097f*k;
                foreach(int j in S){
                    Vector3 mount;
                    if(end<0){
                        mount=j<0?V(d*.13f,.364f+k*.092f,-1.934f):V(d*.13f,.36f+k*.11f,-1.31f);
                    }else{
                        mount=j<0?V(d*.155f,.423f+k*.095f,1.43f):V(d*.096f,.391f+k*.069f,2.076f);
                        Tube(edge,mount,mount+X*d*.031f,.02f,-1,12);
                    }
                    Link(mount,outer,.018f);
                }
            }
            Link(hub-Y*.124f,V(.097f*d,.509f,z-.14f),.021f);
            Link(hub-Z*.089f,V(.087f*d,.36f,z-.147f),.012f);
            if(end<0)Tube(edge,X*.134f*d+V(0,.341f,z),hub,.026f);
        }
    }
    void Cockpit(){
        Oval(weave,V(0,.645f,.248f),V(.287f,.096f,.445f),default,38,12,.62f);
        Oval(vent,V(0,.694f,.277f),V(.244f,.067f,.385f),default,38,12,.69f);
        foreach(int d in S){
            Oval(body,V(.282f*d,.656f,.216f),V(.058f,.095f,.427f),default,28,10,.62f);
            Oval(weave,V(.187f*d,.701f,.194f),V(.063f,.088f,.122f));

            Link(V(.282f*d,.642f,.637f),V(.519f*d,.758f,.636f),.015f);
            Link(V(.51f*d,.581f,.567f),V(.538f*d,.752f,.659f),.011f);
            Oval(paint,V(.539f*d,.772f,.656f),V(.116f,.055f,.052f),Ang(31,d*35),28,14,.45f);
            Oval(edge,V(.515f*d,.797f,.622f),V(.105f,.046f,.008f),Ang(31,d*35),28,12,.48f);
            Vector3 last=V(.255f*d,.653f,-.112f);
            for(int j=0;j<=28;j++){
                float a=j*PI/56;
                var pt=V(.261f*d*Cos(a),.971f+.028f*Sin(a),-.083f+.741f*Sin(a));
                Tube(halo,last,pt,.028f,-1,12);
                last=pt;
            }
            Link(V(.255f*d,.718f,-.074f),V(.258f*d,.972f,-.06f),.044f);
        }
        Tube(halo,V(0,.653f,.788f),V(0,.996f,.655f),.032f,.023f,16);
        Tube(edge,V(0,.649f,1.045f),V(0,.833f,1.088f),.0041f,.0025f,8);
        Tube(black,V(0,.641f,1.231f),V(0,.726f,1.251f),.008f,.004f,8);
    }
    void Helmet(){
        Oval(trim,Vector3.Zero,V(.157f,.158f,.189f),default,36,24,.83f);
        Oval(paint,Y*.004f,V(.117f,.16f,.192f),default,32,20,.73f);
        Oval(weave,V(0,-.01f,.036f),V(.162f,.073f,.17f),default,36,16,.74f);
        Oval(Paint("Optical visor","364152",.97f,.83f),V(0,-.01f,.066f),V(.161f,.058f,.15f),default,38,18,.74f);
        foreach(int d in S){
            Oval(trim,V(.056f*d,.145f,.009f),V(.012f,.019f,.068f),Ang(8),16,8);
            Tube(edge,V(.156f*d,0,.032f),V(.169f*d,0,.032f),.019f);
        }
    }
    public void Make(int id){
        team=Teams.All[id];
        paint=Paint("Livery GP "+id,team.Paint,.79f,.35f);
        trim=Paint("Accent GP "+id,team.Accent,.67f,.19f);
        Material Wrap(int zone)=>Paint($"Wrap {id} {zone}",team.Paint,.76f,.32f);
        body=Wrap(0);plate=Wrap(1);front=Wrap(2);wing=Wrap(3);deck=Wrap(4);
        halo=id switch{0 or 5 or 9=>paint,4 or 8=>trim,_=>weave};
        string group="gp_"+id;
        Cell();Aero();Suspension();Cockpit();Flush(group,"Monocoque");
        Helmet();Flush(group,"Pilot");
        Box(weave,Vector3.Zero,V(.291f,.189f,.044f));
        Box(vent,-Z*.026f,V(.164f,.095f,.009f));
        foreach(int d in S)for(int j=0;j<4;j++)Tube(j%2==0?amber:red,V(.104f*d,.052f-.031f*j,-.023f),V(.104f*d,.052f-.031f*j,-.034f),.0096f);
        foreach(int d in S){
            // The hands rotate with their grips. The forearms are posed at runtime.
            var grip=X*.142f*d;
            Oval(weave,grip,V(.029f,.107f,.038f),default,18,10,.52f);
            Oval(trim,grip+V(d*.017f,-.004f,-.012f),V(.041f,.062f,.049f),Ang(5,0,13*d),22,12,.69f);
            Oval(paint,grip+V(d*.021f,-.008f,-.052f),V(.033f,.046f,.012f),Ang(5,0,13*d),16,8,.61f);
            for(int k=0;k<4;k++){
                var finger=grip+V(.026f*d,.035f-k*.023f,.013f);
                Oval(trim,finger,V(.036f,.011f,.033f),Ang(0,-34*d,8*d),16,8,.67f);
            }
            Oval(trim,grip+V(-d*.015f,.023f,-.043f),V(.018f,.037f,.021f),Ang(0,0,d*26),18,8,.78f);
            Box(bright,grip+V(d*.023f,.004f,-.066f),V(.035f,.008f,.004f),Ang(0,0,22*d));
        }
        Flush(group,"Steering");
        for(int k=0;k<4;k++){
            Wheels(k%2==0?-1:1,k<2);Flush(group,"Slick"+k);
        }
        for(int y=-3;y<=3;y++)for(int x=-1;x<=1;x++)
            Box(lit,V(x*.028f,.31f+y*.021f,-2.164f),V(.02f,.014f,.012f));
        Flush(group,"Rain");
        Tube(Paint("Plume","62C5FE",.5f,0,null,3.3f),Vector3.Zero,-Z*.45f,.057f,.001f,16);
        Flush(group,"Overtake");
    }
}
