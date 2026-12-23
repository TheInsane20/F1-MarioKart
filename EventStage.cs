using Godot;
using Riva;
using static System.MathF;
using V=Godot.Vector3;
using Mat=Godot.StandardMaterial3D;

// Cutaways share the track's lighting. Only the scenery changes during a stop,
// so the clock, AI, sector positions and tyre changes run in the race simulation.
public sealed class EventStage {
    readonly Porto city;
    readonly Node3D parent;
    readonly Font title,body;
    readonly Camera3D camera;
    Node3D scene;
    readonly Mat navy=Paint("111B2A"),carbon=Paint("17191F"),black=Paint("080E17"),
        white=Paint("F2F4F9"),steel=Paint("78899E",.68f),gold=Paint("FFBA33",.61f),
        visor=Paint("122340",.79f),led=Paint("B6EBFF",0,2.3f),amber=Paint("FFCC29",0,1.4f);
    static readonly string[] KartColours={"ED2E2A","143FD2","EB6B17","008476","732DA1","BEDB23"};
    static string Tint(Driver d)=>Vehicle.Formula?Teams.All[d.team].Paint:KartColours[d.team];
    static string No(Driver d)=>Vehicle.Formula?Teams.All[d.team].Number.ToString():(d.id==0?"07":(11+d.id*6).ToString());
    static Mat Paint(string color,float metal=0,float light=0){
        var c=new Color(color);
        return new Mat{AlbedoColor=c,Roughness=metal>0?.24f:.53f,Metallic=metal,
            EmissionEnabled=light>0,Emission=c,EmissionEnergyMultiplier=light};
    }
    static Node3D Group(Node3D root,V p){
        var n=new Node3D{Position=p};root.AddChild(n);return n;
    }
    static MeshInstance3D Solid(Node3D root,Mesh mesh,Mat m,V p){
        var n=new MeshInstance3D{Mesh=mesh,Position=p,MaterialOverride=m};root.AddChild(n);return n;
    }
    static Node3D Block(Node3D root,Mat m,V p,V size)=>Solid(root,new BoxMesh{Size=size},m,p);
    static Node3D Oval(Node3D root,Mat m,V pos,V size){
        var sphere=Solid(root,new SphereMesh{Radius=.5f,Height=1,RadialSegments=24,Rings=12},m,pos);
        sphere.Scale=size;return sphere;
    }
    static Node3D Cone(Node3D root,Mat m,V p,float h,float bottom,float top){
        return Solid(root,new CylinderMesh{Height=h,TopRadius=top,BottomRadius=bottom,RadialSegments=32},m,p);
    }
    static void Rod(Node3D root,Mat m,V a,V b,float r,float s){
        var link=Cone(root,m,(a+b)*.5f,a.DistanceTo(b),r,s);
        link.Quaternion=new Quaternion(V.Up,(b-a).Normalized());
    }
    Label3D Type(Node3D root,string text,V p,float size,string colour="FFFFFF",bool heavy=true){
        var label=new Label3D{Font=heavy?title:body,Text=text,Modulate=new Color(colour),FontSize=128,OutlineSize=0,
            Position=p,PixelSize=size/128,Shaded=false,DoubleSided=false,
            TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic};
        root.AddChild(label);return label;
    }
    static void Shadow(Node3D node,V pos,float width,float length){
        var soft=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Shadow.gdshader")};
        node.AddChild(new MeshInstance3D{Mesh=new QuadMesh{Size=new Vector2(width,length),Material=soft},
            Position=pos,RotationDegrees=V.Right*-90,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
    }
    void Fill(V p,float energy){
        scene.AddChild(new OmniLight3D{Position=p,LightColor=new Color("E2EEFF"),
            LightEnergy=energy,OmniRange=10,LightSize=.18f,LightSpecular=.36f,OmniAttenuation=1.2f});
    }
    public EventStage(Node3D parent,Porto world,Camera3D camera,Font title,Font body){
        this.parent=parent;this.city=world;this.camera=camera;this.title=title;this.body=body;
    }
    void Open(string name){
        Close();scene=new Node3D{Name=name};parent.AddChild(scene);
        city.Course.Visible=false;
    }
    public void Close(){
        if(scene==null)return;
        if(roadWheels!=null){
            for(int i=0;i<4;i++)roadWheels[i].Position=mount[i];
            roadWheels=null;
        }
        scene.Visible=false;scene.QueueFree();scene=null;
        city.Course.Visible=true;
    }
    // Rounded helmet, collar, tailored racing suit and independently pivoted arms.
    sealed class Person {
        public Node3D root,head,left,right,prize;
    }
    Person Racer(Node3D parent,V p,Mat paint,string number,bool crew){
        var r=new Person{root=Group(parent,p)};
        var root=r.root;
        Shadow(root,new V(0,.012f,0),crew?1.24f:.95f,crew?1.45f:.66f);
        Mat trim=paint.AlbedoColor.V>.84f&&paint.AlbedoColor.S<.22f?navy:white;
        for(int j=-1;j<=1;j+=2){
            var hip=new V(j*.11f,.86f,0);
            var knee=new V(j*.143f,.49f,.035f);
            var ankle=new V(j*.169f,.105f,-.014f);
            if(crew){
                hip.Y=.52f;knee=new V(j*.175f,j==1?.34f:.103f,j==1?.326f:.093f);
                ankle=new V(j*.188f,.082f,j==1?.284f:-.322f);
            }
            Rod(root,paint,hip,knee,.113f,.087f);
            Rod(root,paint,knee,ankle,.092f,.067f);
            Oval(root,carbon,knee+V.Back*.027f,new V(.18f,.198f,.154f));
            Oval(root,black,ankle+new V(0,-.028f,.051f),new V(.157f,.146f,.303f));
            Block(root,trim,new V(ankle.X,.028f,ankle.Z+.045f),new V(.143f,.024f,.236f));
            Rod(root,trim,hip+V.Right*(j*.089f),knee+V.Right*(j*.071f),.022f,.016f);
        }
        var torso=Group(root,V.Up*(crew?.53f:.87f));
        if(crew)torso.RotationDegrees=new V(27,0,0);
        Oval(torso,paint,new V(0,-.005f,0),new V(.442f,.335f,.32f));
        Cone(torso,paint,V.Up*.257f,.504f,.174f,.251f).Scale=new V(1,1,.71f);
        Oval(torso,paint,V.Up*.455f,new V(.525f,.198f,.329f));
        Cone(torso,black,V.Up*.065f,.069f,.196f,.195f).Scale=new V(1,1,.8f);
        Block(torso,steel,new V(0,.067f,.159f),new V(.068f,.048f,.012f));
        Block(torso,carbon,new V(0,.322f,.18f),new V(.363f,.112f,.023f));
        Type(torso,crew?"PIT   /   "+number:"RIVA    "+number,new V(0,.328f,.195f),.085f);
        for(int j=-1;j<=1;j+=2){
            Block(torso,trim,new V(j*.111f,.425f,.157f),new V(.11f,.034f,.023f));
            Block(torso,carbon,new V(j*.086f,.215f,.145f),new V(.14f,.044f,.023f));
            Block(torso,trim,new V(j*.087f,.214f,.157f),new V(.119f,.015f,.012f));
            Rod(torso,carbon,new V(j*.16f,.113f,.071f),new V(j*.215f,.432f,.082f),.017f,.024f);
        }
        Type(torso,"R I V A    /    "+number,new V(0,.355f,-.185f),.079f).RotationDegrees=V.Up*180;
        Cone(torso,black,V.Up*.55f,.095f,.112f,.109f);
        r.head=Group(torso,V.Up*.726f);
        Oval(r.head,paint,V.Zero,new V(.349f,.382f,.392f));
        Oval(r.head,trim,new V(0,.038f,-.012f),new V(.149f,.318f,.394f));
        Oval(r.head,carbon,new V(0,-.003f,.041f),new V(.366f,.202f,.362f));
        Oval(r.head,visor,new V(0,-.003f,.061f),new V(.362f,.152f,.353f));
        Oval(r.head,paint,new V(0,-.12f,.1f),new V(.274f,.13f,.229f));
        Block(r.head,black,new V(0,-.129f,.214f),new V(.102f,.022f,.012f));
        Block(r.head,carbon,new V(0,.098f,.171f),new V(.145f,.054f,.009f));
        Type(r.head,"RIVA",new V(0,.101f,.179f),.047f);
        foreach(int j in new[]{-1,1}){
            Oval(r.head,steel,new V(j*.179f,.012f,.063f),new V(.021f,.061f,.059f));
            var arm=Group(torso,new V(j*.219f,.457f,0));
            if(j<0)r.left=arm;else r.right=arm;
            var elbow=crew?new V(.028f*j,-.178f,.269f):new V(j*.081f,.273f,.064f);
            var hand=crew?new V(-.152f*j,-.35f,.555f):new V(-.01f*j,.53f,.144f);
            Oval(arm,paint,V.Zero,new V(.194f,.195f,.199f));
            Rod(arm,paint,V.Zero,elbow,.092f,.071f);
            Rod(arm,trim,elbow*.42f,elbow*.6f,.089f,.087f);
            Oval(arm,carbon,elbow,new V(.151f,.154f,.148f));
            Rod(arm,paint,elbow,hand,.079f,.051f);
            Rod(arm,black,elbow.Lerp(hand,.78f),hand,.067f,.06f);
            Oval(arm,carbon,hand,new V(.132f,.154f,.139f));
            Oval(arm,trim,hand+new V(j*.041f,.015f,.039f),new V(.068f,.083f,.063f));
            if(j>0&&!crew)r.prize=Group(arm,hand);
        }
        return r;
    }
    void Cup(Node3D root,Mat metal){
        Cone(root,black,V.Up*.049f,.098f,.124f,.105f);
        Cone(root,metal,V.Up*.115f,.045f,.11f,.055f);
        Cone(root,metal,V.Up*.187f,.134f,.042f,.034f);
        Cone(root,metal,V.Up*.29f,.146f,.045f,.149f);
        Cone(root,metal,V.Up*.412f,.115f,.149f,.167f);
        Cone(root,black,V.Up*.47f,.004f,.151f,.15f);
        for(int i=-1;i<=1;i+=2){
            var ring=Solid(root,new TorusMesh{InnerRadius=.062f,OuterRadius=.086f,Rings=20,RingSegments=8},metal,new V(i*.15f,.37f,0));
            ring.RotationDegrees=V.Right*90;
        }
    }
    readonly Person[] winners=new Person[3];
    MultiMesh flakes;
    public void Podium(Driver[] order){
        Open("Podium");
        Fill(new V(-2,3.7f,3.1f),2.5f);Fill(new V(3,2.6f,2.2f),1.7f);
        Block(scene,navy,new V(0,-.17f,0),new V(20,.32f,15));
        Block(scene,black,new V(0,2.6f,-2.14f),new V(21,7,.23f));
        for(int j=-10;j<=10;j++){
            Block(scene,navy,new V(j*.86f,2.63f,-1.93f),new V(.84f,6.4f,.12f));
            for(int k=0;k<4;k++)if((j+k)%2==0)
                Block(scene,steel,new V(j*.86f,.49f+k*.86f,-1.856f),new V(.82f,.81f,.014f));
        }
        foreach(int side in new[]{-1,1}){
            for(int i=0;i<3;i++){
                var light=Block(scene,i==0?amber:led,new V(side*(3.95f+i*.17f),2.41f,-1.6f),new V(.052f,6,.05f));
                light.RotationDegrees=V.Back*(-side*9);
            }
            for(int i=0;i<6;i++){
                var x=side*(3.31f+i*.31f);
                Block(scene,black,new V(x,.151f,0),new V(.293f,.3f,.31f));
                Cone(scene,i%2==0?amber:led,new V(x,.32f,0),.042f,.09f,.09f);
            }
        }
        string[] metals={"FFC246","C5D6E8","ED915C"};
        for(int i=0;i<3;i++){
            Driver d=order[i];
            float x=i==0?0:i==1?-2.11f:2.11f;
            float h=i==0?1.09f:i==1?.81f:.647f;
            var paint=Paint(Tint(d),.13f);var medal=Paint(metals[i],.61f);
            var banner=Group(scene,new V(x,0,-1.68f));
            Block(banner,black,new V(0,2.35f,0),new V(2.064f,5.7f,.18f));
            Block(banner,paint,new V(0,2.35f,.11f),new V(1.861f,5.7f,.09f));
            for(int j=0;j<13;j++){
                var slant=Block(banner,navy,new V(0,.25f+j*.39f,.164f),new V(1.891f,.305f,.015f));
                slant.RotationDegrees=V.Back*12;
            }
            foreach(int sign in new[]{-1,1})
                Block(banner,medal,new V(.95f*sign,2.36f,.13f),new V(.021f,5.65f,.04f));
            Block(banner,navy,new V(0,3.96f,.181f),new V(1.86f,.61f,.025f));
            if(i!=0)Type(banner,"RIVA   /   GP",new V(0,3.961f,.203f),.279f);
            Block(scene,navy,new V(x,h*.5f,0),new V(2.088f,h,1.54f));
            Block(scene,medal,new V(x,h-.034f,0),new V(2.09f,.068f,1.585f));
            Block(scene,paint,new V(x,.129f,.79f),new V(2.076f,.233f,.053f));
            Block(scene,black,new V(x,.144f,.824f),new V(1.883f,.196f,.019f));
            Type(scene,Race.Entry(d)+(d.id==0?"  /  YOU":""),new V(x,.142f,.848f),.18f);
            Type(scene,(i+1).ToString(),new V(x,.114f+h*.5f,.794f),Min(.64f,h-.26f),metals[i]);
            var winner=winners[i]=Racer(scene,new V(x,h,0),paint,No(d),false);
            Cup(winner.prize,medal);
            winner.prize.Scale=V.One*(i==0?1:.8f);
        }
        flakes=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,
            Mesh=new BoxMesh{Size=new V(.046f,.09f,.004f),Material=new Mat{VertexColorUseAsAlbedo=true,Metallic=.32f}},InstanceCount=580};
        var palette=new[]{"FFBF18","FFFBDD","27DDF6","FF3D3A",Tint(order[0])};
        for(int i=0;i<flakes.InstanceCount;i++)flakes.SetInstanceColor(i,new Color(palette[i%palette.Length]));
        scene.AddChild(new MultiMeshInstance3D{Multimesh=flakes,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
    }
    public void Celebrate(float t){
        for(int i=0;i<3;i++){
            var p=winners[i];
            float lift=Mathf.SmoothStep(0,1.15f,Max(0,t-.19f*i));
            p.root.RotationDegrees=new V(0,Sin(2*t+i)*6+(i==1?9:i==2?-9:0),0);
            p.head.RotationDegrees=new V(Sin(t*6+i)*5,Sin(t*2.5f+i)*11,0);
            p.left.RotationDegrees=V.Back*(37+15*Sin(4*t+i)+(1-lift)*92);
            float arm=-28-(1-lift)*90+Sin(3*t+i)*9;
            p.right.RotationDegrees=V.Back*arm;
            p.prize.RotationDegrees=V.Back*(-arm-7);
        }
        for(int i=0;i<flakes.InstanceCount;i++){
            float age=Util.Repeat(t+i*.3941f,4.8f);
            float x=Util.Repeat(i*5.691f,10)-5+.42f*Sin(age*2.6f+i);
            float y=5.44f-age*(1.25f+.5f*Sin(i*71.2f))-.11f*age*age;
            float z=Util.Repeat(i*1.393f,4.32f)-1.43f+.2f*Cos(i+age*2);
            flakes.SetInstanceTransform(i,new Transform3D(Basis.FromEuler(new V(age*7+i,i+age*3,age*4)),new V(x,y,z)));
        }
        float arc=Sin(.34f*t-.92f);
        camera.Position=new V(arc*1.55f,2.14f+.22f*Cos(t*.46f),10.19f+.33f*Cos(.5f*t));
        camera.Fov=29;camera.LookAt(new V(0,1.76f,0),V.Up);
    }
    Node3D[] roadWheels;
    readonly V[] mount=new V[4];
    readonly Person[] crew=new Person[4];
    readonly Node3D[] spares=new Node3D[4],tools=new Node3D[4];
    Node3D stop,go;
    void BuildGarage(Driver d){
        Open("PitBay");
        Mat paint=Paint(Tint(d),.19f),lime=Paint("00FF87",0,2),red=Paint("FF240C",0,2);
        var floor=Paint("50565E");
        floor.AlbedoTexture=GD.Load<Texture2D>("res://Art/Surfaces/asphalt_track_diff_2k.jpg");
        floor.Uv1Scale=new V(3,16,1);
        Block(scene,floor,new V(0,-.121f,0),new V(38,.24f,162));
        Block(scene,white,new V(-4,.004f,0),new V(.123f,.006f,156));
        Block(scene,navy,new V(6.6f,2,0),new V(1,8,155));
        // Runoff, lane stripes and the access bridge beyond the working garages.
        Block(scene,white,new V(-4.92f,.58f,0),new V(.29f,1.15f,154));
        for(int i=0;i<23;i++){
            float z=-70+i*6;
            Block(scene,i%2==1?navy:paint,new V(-4.72f,.61f,z),new V(.14f,.8f,5.97f));
            Block(scene,steel,new V(-4.92f,1.81f,z),new V(.082f,1.46f,.071f));
            Block(scene,steel,new V(-4.92f,1.84f,z),new V(.046f,.065f,6.1f));
            if(Abs(z)<7)continue;
            foreach(int edge in new[]{-1,1}){
                var arrow=Block(scene,white,new V(.257f*edge,.006f,z),new V(.105f,.008f,.974f));
                arrow.RotationDegrees=V.Up*edge*34;
            }
        }
        for(int end=-1;end<=1;end+=2){
            Block(scene,navy,new V(0,2,67*end),new V(36,8,2));
            Block(scene,white,new V(0,5.17f,53*end),new V(21,1.67f,2.1f));
            for(int n=-5;n<=5;n++){
                Block(scene,visor,new V(n*1.91f,5.17f,51.86f*end),new V(1.79f,1.44f,.2f));
                Block(scene,steel,new V(n*1.91f,6.01f,51.79f*end),new V(1.91f,.14f,.42f));
            }
            for(int i=-2;i<=2;i++){
                float h=11+(i+2)*2;
                Block(scene,white,new V(i*8,h/2,73*end),new V(7.7f,h,7));
                for(int k=0;k<6;k++)
                    Block(scene,visor,new V(i*8,h-k*1.7f-1,69.25f*end),new V(7.23f,1.2f,.52f));
            }
        }
        for(int k=-7;k<8;k++){
            float z=k*8;
            Block(scene,steel,new V(5.99f,1.88f,z),new V(.21f,3.74f,7.8f));
            for(int j=0;j<14;j++)Block(scene,navy,new V(5.83f,.17f+j*.25f,z),new V(.09f,.224f,7.54f));
            Block(scene,k==0?paint:navy,new V(5.68f,3.74f,z),new V(1.11f,.81f,8));
            Block(scene,carbon,new V(5.01f,3.74f,z),new V(.25f,.56f,7.77f));
            var sign=Type(scene,k==0?Race.Entry(d)+"   /   "+No(d):"PIT   /   "+(k+9).ToString("00"),
                new V(4.844f,3.74f,z),.506f);
            sign.RotationDegrees=V.Up*-90;
            Block(scene,led,new V(4.92f,3.277f,z),new V(.095f,.041f,7.53f));
            Block(scene,steel,new V(5.46f,1.71f,z+3.86f),new V(.38f,3.42f,.28f));
            Block(scene,black,new V(5.7f,4.33f,z),new V(3.52f,.21f,8.02f));
            for(int j=0;j<4;j++)
                Block(scene,visor,new V(5.94f,5.28f,z-3+j*2),new V(.25f,1.72f,1.89f));
            Block(scene,white,new V(4.79f,6.23f,z),new V(4,.33f,8.02f));
            Block(scene,white,new V(1.48f,.006f,z),new V(.096f,.007f,4.7f));
        }
        foreach(int side in new[]{-1,1}){
            Shadow(scene,new V(3.32f,.014f,side*3),1.15f,1.22f);
            Shadow(scene,new V(4.47f,.014f,side*1.8f),2f,3.33f);
            Shadow(scene,new V(side*.78f,.014f,0),.77f,9.2f);
        }
        Block(scene,paint,new V(5.46f,1.53f,0),new V(.31f,3.04f,7.33f));
        Block(scene,black,new V(5.09f,1.432f,0),new V(.53f,2.84f,6.93f));
        for(int i=-1;i<=1;i++){
            Block(scene,steel,new V(4.593f,.68f,i*2),new V(.77f,1.36f,1.52f));
            for(int k=0;k<5;k++)Block(scene,navy,new V(4.19f,.21f+k*.23f,i*2),new V(.046f,.2f,1.42f));
            Block(scene,black,new V(4.59f,1.95f,i*2),new V(.15f,.88f,1.43f));
            for(int j=0;j<5;j++)
                Block(scene,j%2==1?lime:led,new V(4.506f,1.68f+.129f*j,i*2+.1f*Sin(i+j)),new V(.02f,.025f,.73f+.21f*Sin(i+j)));
        }
        for(int j=-1;j<=1;j+=2){
            Block(scene,amber,new V(j*1.18f,.009f,0),new V(.082f,.009f,6.61f));
            Block(scene,amber,new V(0,.009f,j*3.26f),new V(2.4f,.009f,.083f));
            for(int k=0;k<4;k++){
                Cone(scene,black,new V(3.32f,.15f+k*.32f,j*3),.309f,.356f,.356f);
                Cone(scene,paint,new V(3.32f,.224f+k*.32f,j*3),.034f,.357f,.357f);
            }
        }
        Rod(scene,steel,new V(4.6f,0,-3.57f),new V(4.6f,3,-3.57f),.07f,.07f);
        Rod(scene,steel,new V(4.6f,3,-3.57f),new V(0,3,-3.57f),.065f,.065f);
        Block(scene,black,new V(0,2.717f,-3.57f),new V(1,.574f,.163f));
        stop=Oval(scene,red,new V(-.223f,2.71f,-3.48f),new V(.347f,.347f,.083f));
        go=Oval(scene,lime,new V(.223f,2.71f,-3.48f),new V(.347f,.347f,.083f));
        var car=city.Karts[d.team];roadWheels=Vehicle.Formula?car.slick:car.tire;
        for(int i=0;i<4;i++){
            mount[i]=roadWheels[i].Position;
            int sign=i%2==0?-1:1;
            crew[i]=Racer(scene,V.Zero,paint,No(d),true);
            crew[i].root.RotationDegrees=V.Up*(-90*sign);
            spares[i]=Solid(scene,((MeshInstance3D)roadWheels[i]).Mesh,null,V.Zero);
            tools[i]=Group(scene,V.Zero);
            Rod(tools[i],steel,V.Zero,new V(.21f*sign,0,0),.035f,.056f);
            Rod(tools[i],gold,new V(.21f*sign,0,0),new V(.37f*sign,0,0),.079f,.079f);
            Block(tools[i],carbon,new V(.28f*sign,-.089f,0),new V(.083f,.172f,.086f));
        }
        scene.AddChild(new DirectionalLight3D{RotationDegrees=new V(-58,-122,0),LightEnergy=.78f,
            DirectionalShadowMaxDistance=48,ShadowEnabled=true,LightAngularDistance=2.2f});
        Fill(new V(-1,3.8f,2.62f),1.58f);Fill(new V(3,3.15f,-2.4f),1.25f);
    }
    public void Pit(Driver d){
        if(scene==null)BuildGarage(d);
        var car=city.Karts[d.team];
        float t=d.pit.ServiceTime;
        float Slide(float a,float b)=>Mathf.SmoothStep(a,b,t);
        float jack=Slide(.06f,.48f)-Slide(2.87f,3.28f);
        float outwards=Slide(.52f,1.13f)-Slide(2.11f,2.63f);
        float pulled=Slide(1.11f,1.49f)-Slide(1.65f,2.07f);
        car.model.Transform=new Transform3D(Basis.Identity,new V(0,.019f+.10f*jack,-d.pit.Offset));
        stop.Visible=t<3.3f;go.Visible=!stop.Visible;
        for(int i=0;i<4;i++){
            float side=Sign(mount[i].X),end=i<2?1:-1;
            V pull=new V(.44f*side*outwards,-.106f*pulled,.44f*end*pulled);
            roadWheels[i].Position=mount[i]+pull;
            float reach=Slide(-.71f,.25f)-Slide(2.86f,3.37f);
            var mechanic=crew[i];
            mechanic.root.Position=new V(side*(Abs(mount[i].X)+1.81f-.69f*reach+.32f*outwards),0,mount[i].Z);
            mechanic.head.RotationDegrees=V.Right*(7*Sin(t*10)+11);
            float wheelHeight=mount[i].Y+jack*.088f-.082f*pulled;
            mechanic.left.RotationDegrees=mechanic.right.RotationDegrees=V.Right*((.395f-wheelHeight)*104);
            tools[i].Position=new V(mechanic.root.Position.X-side*.89f,wheelHeight,mount[i].Z);
            tools[i].RotationDegrees=V.Right*(4*Sin(t*80));
            float swap=Slide(1.32f,1.62f)-Slide(1.62f,1.99f);
            spares[i].Position=new V(side*(1.287f-.12f*swap),mount[i].Y,mount[i].Z+end*(1.07f-.71f*swap));
            if(t>1.62f){
                roadWheels[i].Rotation=V.Zero;
                spares[i].Rotation=V.Right*(-d.Spin);
            }
        }
        float approach=1-Mathf.SmoothStep(-2.6f,-.1f,t);
        float distance=Vehicle.Formula?1.085f:.83f;
        V target=car.model.Position+new V(0,.73f,-.43f);
        V pos=target+new V(-7.15f+approach*3.3f,2.74f,-3.76f+Sin(t*.65f)*1.72f-approach*2.18f)*distance;
        camera.Position=pos;camera.LookAt(target+V.Up*.14f,V.Up);camera.Fov=39;
    }
}
