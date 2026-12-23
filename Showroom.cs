using Godot;
using Riva;
using static System.MathF;
using V=Godot.Vector3;

// The same meshes, materials and cockpit used on track, viewed at rest under studio lights.
public sealed class Showroom {
    readonly Node3D course,stage=new(){Name="Garage",Visible=false};
    readonly Camera3D camera;
    readonly Godot.Environment lighting=new(){
        BackgroundMode=Godot.Environment.BGMode.Sky,
        Sky=new Sky{SkyMaterial=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Softbox.gdshader")}},
        AmbientLightSource=Godot.Environment.AmbientSource.Sky,AmbientLightEnergy=.72f,
        TonemapMode=Godot.Environment.ToneMapper.Aces,TonemapExposure=.96f,
        SsaoEnabled=true,SsaoRadius=1.22f,SsaoIntensity=2.38f,SsaoPower=1.54f,
        AdjustmentEnabled=true,AdjustmentContrast=1.05f,AdjustmentSaturation=1.08f
    };
    readonly ShaderMaterial finish=new(){Shader=GD.Load<Shader>("res://Art/Studio.gdshader")};
    Viewport.Msaa previousMsaa;
    float angle,height,delay;
    public Showroom(Node3D parent,Node3D course,Camera3D camera){
        this.course=course;this.camera=camera;
        parent.AddChild(stage);
        stage.AddChild(new MeshInstance3D{
            Mesh=new BoxMesh{Size=new V(50,40,50),Material=finish},
            Position=V.Up*20,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        foreach(var p in new[]{new V(2.2f,3.6f,.4f),new V(-3.3f,2,-2.4f),new V(0,1.6f,3.3f)})
            stage.AddChild(new OmniLight3D{Position=p,LightColor=new Color(p.X>0?"E0F3FF":"FFF5EB"),
                LightEnergy=.59f,LightSize=.12f,LightSpecular=.22f,OmniRange=8,OmniAttenuation=1.35f});
    }
    public void Open(){
        previousMsaa=camera.GetViewport().Msaa3D;
        camera.GetViewport().Msaa3D=Viewport.Msaa.Msaa4X;
        course.Visible=false;stage.Visible=true;camera.Environment=lighting;
        angle=-1.095f;height=.173f;delay=4;
        Step(0,0);
    }
    public void Close(){
        camera.GetViewport().Msaa3D=previousMsaa;
        camera.Environment=null;course.Visible=true;stage.Visible=false;
    }
    public void Paint(Team pick)=>finish.SetShaderParameter("accent",new Color(pick.Paint));
    public void Rotate(float yaw,float lift){
        angle+=yaw;height=System.Math.Clamp(height+lift,.041f,1.41f);delay=18;
    }
    public void Step(float dt,float stick){
        if(Abs(stick)>.12f)Rotate(stick*dt*2,0);
        delay-=dt;
        if(delay<=0)angle-=dt*.102f;
        var target=new V(0,.54f,-.45f);
        // Keep the car centred in the free space beside the fixed-width list.
        Vector2 screen=camera.GetViewport().GetVisibleRect().Size;
        float offset=240f/Max(900,1600*screen.Y/screen.X);
        camera.Fov=28;
        float span=9.9f+Max(0,4.8f*Sin(height)-1.12f)+Abs(Cos(angle))*1.12f;
        float aspect=screen.X/screen.Y;
        span*=Max(1,(16f/9)/aspect);
        var pos=target+new V(Sin(angle)*Cos(height),Sin(height),-Cos(angle)*Cos(height))*span;
        var look=Basis.LookingAt(target-pos,V.Up);
        camera.Transform=new Transform3D(look*new Basis(V.Up,Atan(offset*Tan(14*PI/180)*2)),pos);
    }
}
