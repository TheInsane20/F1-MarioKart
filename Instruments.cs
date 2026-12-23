using Godot;
using Riva;
using V=Godot.Vector3;
using static System.MathF;

// Two crops of one mirrored rear camera keep the extra pass inexpensive.
public sealed class Instruments
{
    readonly SubViewport mirror;
    readonly Camera3D rear;
    readonly Node3D cockpit=new(){Name="Dial"};
    readonly Label3D speed;
    readonly Node3D[] lights=new Node3D[12];
    readonly Node3D[] surfaces=new Node3D[2];
    int lastReadout=-1;

    public Instruments(Node3D root,Porto.Kart car,Font font){
        mirror=new SubViewport{Name="Mirrors",Size=new Vector2I(448,144),
            RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled,Disable3D=false,
            GuiDisableInput=true};
        root.AddChild(mirror);
        rear=new Camera3D{Fov=34,Near=.13f,Far=145,Current=true,CullMask=1};
        mirror.AddChild(rear);
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Mirror.gdshader")};
            material.SetShaderParameter("side",(float)side);
            material.SetShaderParameter("view_feed",mirror.GetTexture());
            var panel=new MeshInstance3D{
                Mesh=new QuadMesh{Size=new Vector2(.198f,.082f),Material=material},Layers=2,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
                Position=new V(.51f*side,.803f,-.614f),RotationDegrees=new V(-31,-side*35,0)};
            car.formula.AddChild(panel);surfaces[i]=panel;
        }
        car.steering.AddChild(cockpit);
        speed=new Label3D{Font=font,FontSize=86,PixelSize=.00038f,OutlineSize=1,
            Position=new V(0,.033f,.037f),Modulate=new Color("CBFFFF"),Layers=2,DoubleSided=false};
        cockpit.AddChild(speed);
        for(int i=0;i<lights.Length;i++){
            var color=new Color(i<5?"17F683":i<9?"F82018":"6278FF");
            var led=new StandardMaterial3D{AlbedoColor=color,EmissionEnabled=true,Emission=color,EmissionEnergyMultiplier=2.28f};
            var obj=new MeshInstance3D{Mesh=new BoxMesh{Size=new V(.012f,.008f,.006f),Material=led},
                Layers=2,Position=new V((i-5.5f)*.0165f,.076f,.031f),
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            cockpit.AddChild(obj);lights[i]=obj;
        }
    }
    public void Attach(Porto.Kart car){
        if(cockpit.GetParent()==car.steering)return;
        cockpit.Reparent(car.steering,false);
        foreach(var panel in surfaces)panel.Reparent(car.formula,false);
    }
    public void Update(Driver driver,bool active){
        foreach(var surface in surfaces)surface.Visible=active;
        cockpit.Visible=active;
        if(!active){mirror.RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled;return;}
        var q=Porto.Rot(driver.Rotation);
        var origin=Porto.World(driver.Position)+q*new V(0,1.07f,2.36f);
        rear.Transform=new Transform3D(q*new Basis(V.Up,PI)*new Basis(V.Right,-.092f),origin);
        if(Engine.GetProcessFrames()%2==0)mirror.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        int kmh=(int)Round(driver.Speed*3.6f);
        if(kmh!=lastReadout){
            int g=Vehicle.Gear(driver.u);
            speed.Text=(g==0?"R":g.ToString())+"    "+kmh.ToString("000");
            lastReadout=kmh;
        }
        float rev=Vehicle.Rev(driver.u);
        for(int i=0;i<lights.Length;i++)lights[i].Visible=i<rev*12;
    }
}
