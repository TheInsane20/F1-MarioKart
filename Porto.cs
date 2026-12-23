using Godot;
using System.IO;
using System.Collections.Generic;
using Riva;
using V=Godot.Vector3;
using N=System.Numerics;
using static System.MathF;

public sealed class Porto
{
    readonly Node3D course=new(){Name="Marina"};
    readonly Dictionary<string,Material> surfaces=new();
    public Kart[] Karts=new Kart[6];
    public static V World(N.Vector3 p)=>new(p.X,p.Y,-p.Z);
    public static Basis Rot(N.Quaternion q)=>new Basis(new Quaternion(-q.X,-q.Y,q.Z,q.W).Normalized());
    readonly Font display;
    public class Kart
    {
        public Node3D model=new(), suit,helmet,wheel,jet;
        public Node3D[] tire=new Node3D[4];
        public GpuParticles3D[] sparks=new GpuParticles3D[2];
        public void Pose(Driver d,float t){
            var q=Rot(d.Rotation);
            model.Position=World(d.Position)+q.Y*(Sin(t*37+d.id)*.002f*Min(1,d.Speed/15));
            model.Basis=q*Basis.FromEuler(new V(.014f*d.Pitch,0,.024f*d.Tilt));
            suit.RotationDegrees=new V(-6+d.Pitch*2+Sin(t*2.7f)*.5f,0,-7*d.Tilt);
            helmet.RotationDegrees=new V(4-d.Pitch*2,-d.wheel*22,-d.Tilt*4);
            wheel.RotationDegrees=new V(25,0,-d.wheel*53);
            for(int i=0;i<4;i++){
                tire[i].Basis=new Basis(V.Up,i>=2?-d.WheelAngle:0)*new Basis(V.Right,-d.Spin);
            }
            jet.Visible=d.boost>0&&!d.Finished;
            jet.Scale=V.One*(.82f+Sin(73*t)*.19f);
            foreach(var fx in sparks)fx.Emitting=!d.Finished&&(d.charge>.35f||d.hit>.44f);
        }
    }
    public Porto(Node3D root,Font title){
        display=title;
        root.AddChild(course);
        var soft=new QuadMesh{Size=new Vector2(2.14f,2.93f),
            Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Shadow.gdshader")}};
        for(int k=0;k<6;k++){
            Karts[k]=new Kart();var body=Karts[k].model;
            body.Name="Kart"+k;root.AddChild(body);
            var label=Letters(k==0?"07":(11+k*6).ToString(),.212f,"101926");
            body.AddChild(label);label.Position=new V(0,.264f,1.034f);
            var nose=Letters(label.Text,.159f,"101926");
            nose.Position=new V(0,.482f,-1.12f);
            nose.RotationDegrees=new V(-137,0,180);
            body.AddChild(nose);
            var shadow=new MeshInstance3D{Mesh=soft,Name="Contact",Position=new V(0,.029f,0),
                RotationDegrees=new V(-90,0,0),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            body.AddChild(shadow);
            for(int j=0;j<2;j++){
                int side=j==0?-1:1;
                var badge=Letters("RIVA",.146f,"F7F3EA");
                badge.Position=new V(.772f*side,.268f,0);
                badge.RotationDegrees=new V(0,side*95,0);
                body.AddChild(badge);
                var fx=new GpuParticles3D{Name="Friction"+j,Amount=24,Lifetime=.2,Emitting=false,LocalCoords=false};
                fx.ProcessMaterial=new ParticleProcessMaterial{Direction=new V(j==0?-1:1,1,1),Spread=42,Gravity=new V(0,-10,0),
                    InitialVelocityMin=1,InitialVelocityMax=4,ScaleMin=.6f,ScaleMax=1.4f};
                fx.DrawPass1=new BoxMesh{Size=new V(.024f,.022f,.076f),Material=new StandardMaterial3D{
                    AlbedoColor=new Color("ffb243"),EmissionEnabled=true,Emission=new Color("ff8300"),EmissionEnergyMultiplier=5}};
                body.AddChild(fx);fx.Position=new V(j==0?-.66f:.66f,.092f,.7f);Karts[k].sparks[j]=fx;
            }
        }
        var sky=GD.Load<Texture2D>("res://Art/Surfaces/kloppenheim_06_puresky_4k.hdr");
        var env=new Godot.Environment {
            BackgroundMode=Godot.Environment.BGMode.Sky,
            Sky=new Sky{SkyMaterial=new PanoramaSkyMaterial{Panorama=sky,EnergyMultiplier=.95f}},
            SkyRotation=new V(0,2.18f,0),
            AmbientLightSource=Godot.Environment.AmbientSource.Sky,
            AmbientLightEnergy=.59f,
            TonemapMode=Godot.Environment.ToneMapper.Aces,TonemapExposure=.96f,TonemapWhite=6,
            FogEnabled=true,FogDensity=.0013f,FogLightColor=new Color("c0ddeb"),FogSkyAffect=.04f,
            SsaoEnabled=true,SsaoIntensity=1.6f,SsaoRadius=.85f,
            GlowEnabled=true,GlowIntensity=.31f,GlowBloom=.026f,
            AdjustmentEnabled=true,AdjustmentContrast=1.04f,AdjustmentSaturation=1.09f
        };
        root.AddChild(new WorldEnvironment{Environment=env});
        using var input=Godot.FileAccess.Open("res://Art/circuit.bin",Godot.FileAccess.ModeFlags.Read);
        using var r=new BinaryReader(new MemoryStream(input.GetBuffer((long)input.GetLength())));
        for(int kind=r.ReadInt32();kind!=0;kind=r.ReadInt32()){
            if(kind==2){
                string s=Text(r);V p=Point(r);float size=r.ReadSingle();
                var logo=Letters(s,size,Text(r));logo.Position=p;
                logo.Basis=new Basis(Point(r),Point(r),-Point(r));course.AddChild(logo);
            }else ReadObject(r);
        }
    }
    Label3D Letters(string s,float size,string hex)=>new Label3D{
        Text=s,Font=display,FontSize=100,PixelSize=size/100f,Modulate=new Color(hex),
        OutlineSize=0,Shaded=false,DoubleSided=false,TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic
    };
    static string Text(BinaryReader r)=>System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
    static V Point(BinaryReader r)=>new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    Material ReadSurface(BinaryReader r){
        var name=Text(r);string color=Text(r);float gloss=r.ReadSingle(),metal=r.ReadSingle();
        string photo=Text(r);float glow=r.ReadSingle();
        if(surfaces.TryGetValue(name,out var old))return old;
        if(name=="Water")return surfaces[name]=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Sea.gdshader")};
        if(name=="Cypress"||name=="Frond"){
            var trees=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Foliage.gdshader")};
            trees.SetShaderParameter("base",new Color(color));
            return surfaces[name]=trees;
        }
        var m=new StandardMaterial3D{
            ResourceName=name,AlbedoColor=new Color(color),Roughness=1-gloss,Metallic=metal,
            TextureFilter=BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic
        };
        if(photo.Length>0){
            string path="res://Art/Surfaces/"+photo+".jpg";
            m.AlbedoTexture=GD.Load<Texture2D>(path);
            if(photo.StartsWith("asphalt")||photo.StartsWith("rock")){
                m.NormalEnabled=true;m.NormalScale=.57f;m.NormalTexture=GD.Load<Texture2D>(path.Replace("_diff_","_nor_gl_"));
            }
        }
        if(glow>0){m.EmissionEnabled=true;m.Emission=new Color(color);m.EmissionEnergyMultiplier=glow;}
        return surfaces[name]=m;
    }
    void ReadObject(BinaryReader r){
        string group=Text(r),name=Text(r);
        int count=r.ReadInt32();
        var pos=new V[count];var norm=new V[count];var tex=new Vector2[count];
        for(int i=0;i<count;i++)pos[i]=Point(r);
        for(int i=0;i<count;i++){var n=Point(r);norm[i]=n.IsFinite()&&n.LengthSquared()>.001f?n:V.Up;}
        for(int i=0;i<count;i++)tex[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
        var geom=new ArrayMesh{ResourceName=name};
        int slots=r.ReadInt32();
        for(int s=0;s<slots;s++){
            var mat=ReadSurface(r);
            int len=r.ReadInt32();int[] index=new int[len];
            var points=new List<V>();var normals=new List<V>();var uv=new List<Vector2>();
            var lookup=new Dictionary<int,int>();
            for(int i=0;i<len;i++){
                int source=r.ReadInt32();
                if(!lookup.TryGetValue(source,out int local)){
                    lookup[source]=local=points.Count;
                    points.Add(pos[source]);normals.Add(norm[source]);uv.Add(tex[source]);
                }
                index[i]=local;
            }
            using var arrays=new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex]=points.ToArray();
            arrays[(int)Mesh.ArrayType.Normal]=normals.ToArray();
            arrays[(int)Mesh.ArrayType.TexUV]=uv.ToArray();
            arrays[(int)Mesh.ArrayType.Index]=index;
            geom.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            geom.SurfaceSetMaterial(s,mat);
        }
        var node=new MeshInstance3D{Mesh=geom,Name=name};
        if(group=="coast"){
            if(name=="Water"||name=="Grid and turbo strips"||name=="Distant mountains")
                node.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            course.AddChild(node);return;
        }
        var kart=Karts[group[3]-'0'];
        (name=="Helmet"?kart.suit:kart.model).AddChild(node);
        switch(name){
            case "Suit":kart.suit=node;node.Position=new V(0,.361f,.123f);break;
            case "Helmet":kart.helmet=node;node.Position=new V(0,.665f,-.029f);break;
            case "Wheel":kart.wheel=node;node.Position=new V(0,.632f,-.344f);break;
            case "Jet":kart.jet=node;node.Position=new V(-.339f,.44f,.97f);break;
            case "Frame":break;
            default:
                int i=name[4]-'0';kart.tire[i]=node;
                node.Position=new V((i<2?.66f:.635f)*(i%2==0?-1:1),i<2?.226f:.206f,i<2?.61f:-.64f);break;
        }
    }
}
