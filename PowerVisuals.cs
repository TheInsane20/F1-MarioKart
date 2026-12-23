using Godot;
using Riva;
using V=Godot.Vector3;
using static System.MathF;
using static Util;

public sealed class PowerVisuals
{
    readonly Node3D[,] gates=new Node3D[Powers.Rows.Length,3];
    readonly MeshInstance3D[] field=new MeshInstance3D[Teams.All.Length], rings=new MeshInstance3D[Teams.All.Length];
    readonly MeshInstance3D[] shock=new MeshInstance3D[Teams.All.Length];
    public static Color Tint(Item kind)=>new(kind switch{Item.Nitro=>"ffb321",Item.Barrier=>"28ebff",Item.Pulse=>"ff49ca",_=>"acedf6"});
    static StandardMaterial3D Glow(Color color,float strength)=>new(){
        AlbedoColor=color,EmissionEnabled=true,Emission=color,EmissionEnergyMultiplier=strength,
        Metallic=.24f,Roughness=.27f
    };
    static MeshInstance3D Model(Node3D parent,Mesh mesh,V pos){
        var node=new MeshInstance3D{Mesh=mesh,Position=pos,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        parent.AddChild(node);return node;
    }
    public PowerVisuals(Node3D parent,Porto city,Font display){
        var shell=new SphereMesh{Radius=1,Height=2,Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Barrier.gdshader")}};
        var blast=new TorusMesh{InnerRadius=.973f,OuterRadius=1,Rings=56,RingSegments=8,Material=Glow(Tint(Item.Pulse),3)};
        var arc=new TorusMesh{InnerRadius=.81f,OuterRadius=.841f,Material=Glow(Tint(Item.Pulse),4)};
        for(int i=0;i<field.Length;i++){
            field[i]=Model(city.Karts[i].model,shell,V.Up*.63f);
            rings[i]=Model(parent,blast,V.Zero);
            shock[i]=Model(city.Karts[i].model,arc,V.Up*.37f);
        }
        var core=new CylinderMesh{RadialSegments=6,TopRadius=.585f,BottomRadius=.585f,Height=.24f,
            Material=new StandardMaterial3D{AlbedoColor=new Color("12212D"),Metallic=.7f,Roughness=.16f}};
        var outline=new CylinderMesh{RadialSegments=6,TopRadius=.65f,BottomRadius=.65f,Height=.18f};
        var baseRing=new TorusMesh{InnerRadius=.61f,OuterRadius=.7f,Rings=24,RingSegments=6};
        var materials=new[]{Glow(Tint(Item.Nitro),1.7f),Glow(Tint(Item.Barrier),1.65f),Glow(Tint(Item.Pulse),1.65f)};
        for(int j=0;j<Powers.Rows.Length;j++)for(int k=0;k<3;k++){
            var kind=Powers.Kind(j,k);
            float s=Powers.Rows[j];
            var gate=gates[j,k]=new Node3D{Basis=Porto.Rot(Circuit.Orient(s)),Position=Porto.World(Circuit.P(s,Powers.Lane(k),.078f))};
            parent.AddChild(gate);
            var body=new Node3D();gate.AddChild(body);
            var mat=materials[(int)kind-1];
            var rim=Model(body,outline,V.Zero);rim.MaterialOverride=mat;
            var face=Model(body,core,V.Zero);
            rim.RotationDegrees=face.RotationDegrees=new V(90,0,0);
            Model(gate,baseRing,V.Zero).MaterialOverride=mat;
            string text=kind switch{Item.Nitro=>"NITRO",Item.Barrier=>"GUARD",_=>"PULSE"};
            var label=new Label3D{Text=text,Font=display,FontSize=84,PixelSize=.00365f,Modulate=Tint(kind),
                OutlineSize=1,Shaded=false,Position=V.Back*.154f};
            body.AddChild(label);
        }
    }
    public void Update(Driver[] drivers,float t,int laps){
        var player=drivers[0];
        for(int j=0;j<Powers.Rows.Length;j++){
            float delta=Repeat(Powers.Rows[j]-player.s+Circuit.length*.5f,Circuit.length)-Circuit.length*.5f;
            int lap=(int)Floor((player.s+delta)/Circuit.length);
            bool visible=lap>=0&&lap<laps&&Abs(delta)<145&&player.power.Available(j,lap);
            for(int k=0;k<3;k++){
                var gate=gates[j,k];gate.Visible=visible;
                if(!visible)continue;
                var body=gate.GetChild<Node3D>(0);
                body.Position=V.Up*(.91f+.075f*Sin(t*3+k));
                body.Rotation=new V(0,.29f*Sin(t*2.5f+k),0);
            }
        }
        for(int j=drivers.Length;j<rings.Length;j++)rings[j].Visible=false;
        foreach(var d in drivers){
            int i=d.team;var p=d.power;
            field[i].Visible=p.Shield>0;
            field[i].Scale=(Vehicle.Formula?new V(1.36f,.96f,3.46f):new V(1.07f,.93f,1.42f))*(p.Blocked>0?1.09f:1);
            field[i].Position=new V(0,.63f,Vehicle.Formula?-.41f:0);
            shock[i].Visible=p.Shock>0;
            shock[i].Position=V.Up*(.68f+.35f*Sin(t*32));
            rings[i].Visible=p.Wave>0;
            if(p.Wave>0){
                float radius=.68f+29.3f*(1-p.Wave/.64f);
                rings[i].Position=Porto.World(d.Position)+V.Up*.54f;
                rings[i].Basis=Porto.Rot(Circuit.Orient(d.s));
                rings[i].Scale=new V(radius,6,radius);
            }
        }
    }
}
