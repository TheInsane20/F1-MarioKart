using System.Numerics;
using static Util;
using static Fabrication;
using static System.MathF;

namespace Riva.Workshop
{
    public class KartBuilder:Coachwork
    {
        static readonly string[] Colors={"F4311D","125CE0","F19C16","11AD9B","723FCE","B9DD28"};
        static readonly string[] Names={"Vega","Marin","Sol","Nico","Ada","Koa"};
        Material alloy=>Paint("Forged bronze","D69D4A",.67f,.79f);
        Material carbon=>Paint("Carbon","0E1621",.26f,.24f);
        Material enamel,trim;
        void Slick(float side,float w,bool rear){
            float r=rear?.225f:.205f;
            Lathe(rubber,Vector3.Zero,X,new Vector2[]{new(.115f,-w),new(.16f,-w),new(r*.94f,-w*.94f),new(r,-w*.79f),
                new(r,-.032f),new(r-.004f,-.029f),new(r-.004f,-.023f),new(r,-.02f),
                new(r,.02f),new(r-.004f,.023f),new(r-.004f,.029f),new(r,.032f),new(r,w*.79f),new(r*.94f,w*.94f),new(.16f,w),new(.115f,w)},40);
            Tube(black,-X*w,X*w,.13f,-1,24);
            Vector3 face=side*w*X;
            Ring(alloy,face,X,.125f,.009f);Ring(rubber,face,X,.155f,.003f);
            Ring(trim,face,X,r*.82f,.0027f);
            Tube(steel,face,face+X*.026f*side,.044f,-1,14);
            for(int i=0;i<7;i++){
                var rot=Ang(i*360f/7);
                Box(alloy,face+Vector3.Transform(Y,rot)*.077f,V(.012f,.092f,.019f),rot*Ang(-12));
                Tube(black,face+Vector3.Transform(Y,rot)*.034f,face+Vector3.Transform(Y,rot)*.034f+X*.028f*side,.006f,-1,6);
            }
            for(int i=-3;i<=3;i++){
                var q=Ang(i*5f);
                Box(bright,face+Vector3.Transform(Y,q)*(r*.755f),V(.004f,.014f,.006f),q*Ang(25));
            }
        }
        void Chassis(){
            Oval(carbon,V(0,.145f,0),V(.53f,.062f,.95f),default,28,8,.34f);
            Oval(enamel,V(0,.33f,.84f),V(.29f,.155f,.32f),Ang(-19),28,12,.49f);
            Oval(bright,V(0,.406f,.891f),V(.101f,.103f,.305f),Ang(-18),24,10,.42f);
            Oval(carbon,V(0,.164f,.996f),V(.76f,.092f,.18f),default,24,8,.45f);
            Oval(enamel,V(0,.258f,1.01f),V(.739f,.099f,.185f),default,24,10,.48f);
            Box(trim,V(0,.23f,1.198f),V(.43f,.034f,.008f));
            Tube(steel,V(-.78f,.226f,-.61f),V(.78f,.226f,-.61f),.039f);
            Oval(black,V(0,.405f,-.31f),V(.313f,.317f,.125f),Ang(-12),28,16,.73f);
            Oval(enamel,V(0,.549f,-.403f),V(.293f,.163f,.058f),Ang(-12),20,12,.59f);
            foreach(int d in S){
                Tube(enamel,V(d*.44f,.2f,-.86f),V(d*.44f,.2f,.9f),.04f);
                Tube(steel,V(.36f*d,.26f,-.59f),V(d*.17f,.56f,-.423f),.022f);
                Tube(black,V(0,.27f,.545f),V(.69f*d,.2f,.65f),.03f);
                Tube(steel,V(0,.34f,.413f),V(.61f*d,.235f,.61f),.016f);
                var pos=V(.574f*d,.268f,0);
                Oval(enamel,pos,V(.184f,.127f,.39f),Ang(0,-d*5),32,12,.42f);
                Oval(trim,pos+V(.006f*d,.081f,-.026f),V(.169f,.062f,.333f),Ang(0,-d*5),20,10,.52f);
                Oval(carbon,V(.599f*d,.278f,-.355f),V(.123f,.078f,.037f),default,20,10,.48f);
                for(int i=0;i<4;i++)Box(steel,V(.597f*d,.232f+i*.031f,-.391f),V(.16f,.009f,.01f));
                Tube(enamel,V(.47f*d,.19f,-.49f),V(.47f*d,.199f,-.965f),.035f);
                Tube(steel,V(.47f*d,.19f,-.965f),V(.47f*d,.33f,-.91f),.021f);
                Oval(black,V(d*.48f,.205f,-.937f),V(.302f,.094f,.068f),Ang(0,d*9),22,8,.4f);
                Oval(enamel,V(d*.49f,.236f,-.983f),V(.264f,.064f,.032f),Ang(0,d*9),22,8,.43f);
                Box(Paint("LED","FF2618",.72f,.2f,null,4),V(.472f*d,.242f,-1.016f),V(.305f,.021f,.013f),Ang(0,d*9));
            }
            // Exposed engine, oil cooler, pipework, silencer, and twin-wall outlet.
            Oval(steel,V(.36f,.368f,-.56f),V(.151f,.156f,.168f),default,20,10,.38f);
            for(int i=0;i<8;i++)Box(i==7?red:black,V(.36f,.37f+i*.026f,-.57f),V(.26f,.014f,.209f),Ang(0,12));
            Box(black,V(-.366f,.395f,-.59f),V(.25f,.35f,.09f),Ang(-14));
            for(int i=0;i<12;i++)Box(steel,V(-.477f+.02f*i,.395f,-.641f),V(.008f,.319f,.015f),Ang(-14));
            for(int j=0;j<3;j++){
                Tube(black,V(.37f+j*.036f,.5f,-.6f),V(.401f+j*.032f,.572f,-.745f),.014f);
                Tube(black,V(.401f+j*.032f,.572f,-.745f),V(.29f+j*.032f,.388f,-.819f),.014f);
            }
            Tube(alloy,V(.32f,.345f,-.59f),V(.314f,.421f,-.793f),.042f);
            Tube(steel,V(.3f,.42f,-.79f),V(-.36f,.42f,-.79f),.078f,-1,30);
            for(int i=-1;i<=1;i++)Ring(black,V(i*.243f,.42f,-.79f),X,.078f,.009f);
            Tube(alloy,V(-.33f,.419f,-.8f),V(-.339f,.439f,-.961f),.054f);
            Tube(carbon,V(-.339f,.439f,-.961f),V(-.339f,.44f,-.967f),.044f);
            Ring(steel,V(-.339f,.44f,-.967f),Z,.052f,.006f);
            Oval(carbon,V(0,.248f,-.97f),V(.213f,.132f,.054f),default,24,12,.34f);
            Box(amber,V(0,.259f,-1.022f),V(.336f,.183f,.007f));
            // Heat shield, braided coolant hoses, aluminium fittings and seat hardware.
            var copper=Paint("Exhaust wrap","997252",.5f,.76f);
            for(int j=0;j<13;j++)
                Ring(copper,V(-.195f+.016f*j,.42f,-.79f),X,.078f,.0035f,20);
            for(int j=0;j<2;j++){
                float x=.32f+j*.052f;
                Tube(black,V(x,.49f,-.64f),V(x-.028f,.63f,-.68f),.016f);
                Tube(alloy,V(x-.028f,.63f,-.68f),V(x-.06f,.662f,-.66f),.02f,-1,7);
                Tube(copper,V(x-.06f,.662f,-.66f),V(x-.10f,.514f,-.51f),.012f);
            }
            foreach(int d in S){
                Tube(steel,V(d*.258f,.411f,-.46f),V(d*.241f,.58f,-.49f),.014f);
                Tube(black,V(d*.241f,.58f,-.483f),V(d*.241f,.58f,-.513f),.022f,-1,12);
                Tube(alloy,V(d*.241f,.58f,-.508f),V(d*.241f,.58f,-.523f),.011f,-1,6);
                for(int i=0;i<5;i++)Box(carbon,V(d*(.632f+i*.021f),.24f,-1.002f+i*.004f),V(.01f,.047f,.022f),Ang(0,d*9,d*12));
                Box(trim,V(d*.52f,.258f,1.192f),V(.197f,.021f,.023f),Ang(0,d*4));
            }
            Tube(black,V(0,.278f,.65f),V(0,.632f,.344f),.034f);
        }
        void Suit(){
            var suit=Paint("Fireproof twill","192531",.15f);
            Oval(suit,V(0,.22f,0),V(.246f,.29f,.145f),default,30,16,.79f);
            Oval(enamel,V(0,.325f,-.005f),V(.258f,.195f,.15f),default,30,16,.81f);
            Oval(trim,V(0,.369f,-.012f),V(.26f,.079f,.149f),default,26,12,.64f);
            Tube(black,V(0,.454f,0),V(0,.534f,0),.119f);
            Ring(bright,V(0,.47f,0),Y,.122f,.014f);
            foreach(int side in S){
                Vector3 shoulder=V(.217f*side,.356f,.01f),elbow=V(.28f*side,.18f,.172f),hand=V(side*.154f,.317f,.439f);
                Oval(enamel,shoulder,V(.083f,.096f,.084f));Tube(enamel,shoulder,elbow,.082f,.069f,16);
                Oval(suit,elbow,V(.073f,.078f,.081f));
                Tube(trim,elbow,hand,.073f,.046f,16);
                Tube(suit,Vector3.Lerp(elbow,hand,.45f),hand,.068f,.05f,16);
                Oval(carbon,hand,V(.062f,.077f,.075f));
                Oval(enamel,hand+X*.043f*side,V(.027f,.06f,.062f));
                Tube(suit,V(.123f*side,.023f,.024f),V(.189f*side,.082f,.413f),.11f,.088f);
                Oval(suit,V(.188f*side,.081f,.4f),V(.088f,.094f,.105f));
                Tube(suit,V(.187f*side,.081f,.395f),V(.17f*side,-.09f,.689f),.089f,.055f);
            }
        }
        void Lid(){
            Oval(enamel,Vector3.Zero,V(.213f,.226f,.223f),default,48,32,.93f);
            // The shell is striped with conforming bands and a raised visor gasket.
            Oval(trim,V(0,.003f,0),V(.084f,.228f,.226f),default,44,24,.91f);
            Oval(black,V(0,.005f,0),V(.04f,.228f,.227f),default,40,24,.91f);
            Oval(enamel,V(0,-.096f,.065f),V(.204f,.117f,.213f),Ang(6),36,16,.69f);
            var mirror=Paint("Smoked iridium","172D4A",.975f,.72f);
            Oval(black,V(0,.008f,.076f),V(.218f,.116f,.21f),Ang(7),40,20,.73f);
            Oval(mirror,V(0,.009f,.084f),V(.22f,.103f,.212f),Ang(7),44,20,.73f);
            Ring(black,V(0,-.164f,.032f),Y,.159f,.014f);
            foreach(int d in S){
                Tube(steel,V(.211f*d,.006f,.058f),V(.226f*d,.006f,.058f),.032f,-1,22);
                Tube(black,V(.226f*d,.006f,.058f),V(.229f*d,.006f,.058f),.018f,-1,16);
                Oval(carbon,V(.082f*d,.175f,.098f),V(.028f,.015f,.054f),Ang(32),14,8);
                for(int i=0;i<3;i++)Box(black,V(d*(.042f+.021f*i),-.12f,.278f-i*.003f),V(.009f,.043f,.009f),Ang(0,0,-17*d));
            }
            Oval(trim,V(0,-.05f,-.21f),V(.076f,.048f,.015f),Ang(-9),20,8,.58f);
            foreach(int d in S){
                for(int k=0;k<3;k++){
                    var pos=V(d*(.111f+k*.016f),-.036f+k*.015f,-.188f+k*.012f);
                    Oval(carbon,pos,V(.009f,.034f,.012f),Ang(0,-31*d,21*d),14,6,.49f);
                }
                Oval(trim,V(d*.191f,.075f,-.047f),V(.022f,.029f,.104f),Ang(19,19*d),20,10,.7f);
                Ring(steel,V(d*.225f,.006f,.058f),X,.025f,.003f,16);
            }
            Oval(carbon,V(0,.054f,-.203f),V(.147f,.022f,.043f),Ang(8),24,10,.54f);
            Oval(trim,V(0,.062f,-.211f),V(.137f,.014f,.042f),Ang(8),24,10,.54f);
        }

        public void Make(int id){
            enamel=Paint("Livery "+id,Colors[id],.72f,.24f);trim=id%2==0?bright:amber;
            string group="car"+id;
            Chassis();Flush(group,"Frame");
            var bodywork=enamel;
            enamel=Paint("Race textile "+id,Colors[id],.21f,.01f);
            Suit();Flush(group,"Suit");enamel=bodywork;
            Lid();Flush(group,"Helmet");
            Ring(black,Vector3.Zero,Z,.159f,.022f);
            Tube(steel,-X*.145f,X*.145f,.019f);Tube(steel,Vector3.Zero,-Y*.14f,.022f);
            Box(carbon,Vector3.Zero,V(.095f,.061f,.044f));Box(amber,V(0,.159f,0),V(.022f,.047f,.047f));Flush(group,"Wheel");
            for(int i=0;i<4;i++){Slick(i%2==0?-1:1,i<2?.145f:.107f,i<2);Flush(group,"Tire"+i);}
            Tube(Paint("Jet","32BAFF",.6f,0,null,5),Vector3.Zero,-Z*.41f,.047f,.004f,14);Flush(group,"Jet");
        }
    }
}

