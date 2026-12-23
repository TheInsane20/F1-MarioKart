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
    StandardMaterial3D redLights;
    public void Signal(float seconds){
        if(redLights==null)return;
        redLights.EmissionEnabled=seconds>0;
        if(seconds>0)redLights.EmissionEnergyMultiplier=2+(.6f*(3-seconds));
    }
    public Kart[] Karts=new Kart[6];
    public static V World(N.Vector3 p)=>new(p.X,p.Y,-p.Z);
    public static Basis Rot(N.Quaternion q)=>new Basis(new Quaternion(-q.X,-q.Y,q.Z,q.W).Normalized());
    readonly Font display;
    public class Kart
    {
        public Node3D model=new(), suit,helmet,wheel,jet;
        public Node3D kart=new(){Name="Sprint"},formula=new(){Name="Formula"};
        public Node3D driver,steering,brake,exhaust;
        public Node3D[] sleeves=new Node3D[2];
        public Node3D[] slick=new Node3D[4];
        public Node3D[] tire=new Node3D[4];
        public GpuParticles3D[] sparks=new GpuParticles3D[2];
        public void Pose(Driver d,float t){
            var q=Rot(d.Rotation);
            model.Position=World(d.Position)+q.Y*(Sin(t*37+d.id)*.002f*Min(1,d.Speed/15));
            kart.Visible=!Vehicle.Formula;
            formula.Visible=Vehicle.Formula;
            foreach(var fx in sparks){
                fx.Emitting=!d.Finished&&(d.charge>.35f||d.hit>.44f);
                fx.Position=new V(fx.Position.X,Vehicle.Formula?.044f:.092f,Vehicle.Formula?1.56f:.7f);
            }
            if(Vehicle.Formula){
                model.Basis=q*Basis.FromEuler(new V(.004f*d.Pitch,0,.006f*d.Tilt));
                driver.RotationDegrees=new V(2-2*d.Pitch,-d.wheel*19,-d.Tilt*3);
                steering.RotationDegrees=new V(-43,0,-d.wheel*78);
                for(int i=0;i<2;i++){
                    int side=i==0?-1:1;
                    var elbow=new V(side*.193f,.713f,-.229f);
                    var wrist=steering.Transform*new V(side*.165f,-.012f,.045f);
                    var axis=wrist-elbow;
                    var basis=new Basis(new Quaternion(V.Up,axis.Normalized()));
                    basis.Y*=axis.Length();
                    sleeves[i].Transform=new Transform3D(basis,(elbow+wrist)*.5f);
                }
                for(int i=0;i<4;i++){
                    float angle=i<2?0:d.WheelAngle;
                    if(i>=2)angle=Atan2(3.4f*Sin(angle),3.4f*Cos(angle)-(i==2?-.79f:.79f)*Sin(angle));
                    slick[i].Basis=new Basis(V.Up,-angle)*new Basis(V.Right,-d.Spin);
                }
                brake.Visible=d.Braking||d.hit>0||d.boost>0&&Sin(38*t)>0;
                exhaust.Visible=d.boost>0&&!d.Braking&&!d.Finished;
                exhaust.Scale=V.One*(.73f+.21f*Sin(87*t));
                return;
            }
            model.Basis=q*Basis.FromEuler(new V(.014f*d.Pitch,0,.024f*d.Tilt));
            suit.RotationDegrees=new V(-6+d.Pitch*2+Sin(t*2.7f)*.5f,0,-7*d.Tilt);
            helmet.RotationDegrees=new V(4-d.Pitch*2,-d.wheel*22,-d.Tilt*4);
            wheel.RotationDegrees=new V(25,0,-d.wheel*53);
            for(int i=0;i<4;i++){
                tire[i].Basis=new Basis(V.Up,i>=2?-d.WheelAngle:0)*new Basis(V.Right,-d.Spin);
            }
            jet.Visible=d.boost>0&&!d.Finished;
            jet.Scale=V.One*(.82f+Sin(73*t)*.19f);

        }
    }
    public Porto(Node3D root,Font title){
        display=title;
        root.AddChild(course);
        var soft=new QuadMesh{Size=new Vector2(2.14f,2.93f),
            Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Shadow.gdshader")}};
        for(int k=0;k<6;k++){
            Karts[k]=new Kart();
            var actor=Karts[k].model;actor.Name="Racer"+k;root.AddChild(actor);
            var body=Karts[k].kart;
            actor.AddChild(body);actor.AddChild(Karts[k].formula);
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
                actor.AddChild(fx);fx.Position=new V(j==0?-.66f:.66f,.092f,.7f);Karts[k].sparks[j]=fx;
            }
        }
        var sky=GD.Load<Texture2D>("res://Art/Surfaces/kloppenheim_06_puresky_4k.hdr");
        var env=new Godot.Environment {
            BackgroundMode=Godot.Environment.BGMode.Sky,
            Sky=new Sky{SkyMaterial=new PanoramaSkyMaterial{Panorama=sky,EnergyMultiplier=.95f}},
            SkyRotation=new V(0,2.18f,0),
            AmbientLightSource=Godot.Environment.AmbientSource.Sky,
            AmbientLightEnergy=.39f,
            TonemapMode=Godot.Environment.ToneMapper.Aces,TonemapExposure=.855f,TonemapWhite=6,
            FogEnabled=true,FogDensity=Circuit.Monaco?.00108f:.00123f,FogLightColor=new Color("c0ddeb"),FogSkyAffect=.04f,
            SsaoEnabled=true,SsaoIntensity=2.45f,SsaoRadius=1.36f,SsaoPower=1.75f,
            GlowEnabled=true,GlowIntensity=.29f,GlowBloom=.008f,
            AdjustmentEnabled=true,AdjustmentContrast=1.04f,AdjustmentSaturation=.94f
        };
        root.AddChild(new WorldEnvironment{Environment=env});
        if(Circuit.Monaco){
            // Cool pools of light along the covered section, spaced to overlap at road height.
            for(float s=1536;s<1917;s+=14){
                course.AddChild(new OmniLight3D{Position=World(Circuit.P(s,0,4.86f)),OmniRange=11.7f,
                    OmniAttenuation=1.26f,LightEnergy=1.48f,LightColor=new Color("e6f0ff"),DistanceFadeEnabled=true,
                    DistanceFadeBegin=87,DistanceFadeLength=45,LightSpecular=.69f});
            }
        }
        Load(Circuit.Monaco?"res://Art/monaco.bin":"res://Art/circuit.bin");
        Load("res://Art/formula.bin");
        for(int k=0;k<6;k++)Decorate(k);
    }
    void Load(string path){
        using var input=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);
        using var file=new MemoryStream(input.GetBuffer((long)input.GetLength()));
        using var packed=new System.IO.Compression.GZipStream(file,System.IO.Compression.CompressionMode.Decompress);
        using var unpacked=new MemoryStream(path.EndsWith("formula.bin")?28*1024*1024:112*1024*1024);
        packed.CopyTo(unpacked);unpacked.Position=0;
        using var r=new BinaryReader(unpacked);
        for(int kind=r.ReadInt32();kind!=0;kind=r.ReadInt32()){
            if(kind==2){
                string s=Text(r);V p=Point(r);float size=r.ReadSingle();
                var logo=Letters(s,size,Text(r));logo.Position=p;
                logo.Basis=new Basis(Point(r),Point(r),-Point(r));course.AddChild(logo);
            }else ReadObject(r);
        }
    }
    void Decorate(int k){
            var team=Letters("R I V A",.058f,k%2==0?"14222D":"452A11");
            team.Position=new V(0,.369f,.175f);
            Karts[k].suit.AddChild(team);
            var tag=Letters(k==0?"07":(11+k*6).ToString(),.067f,"101A24");
            tag.Position=new V(0,-.051f,.231f);
            Karts[k].helmet.AddChild(tag);
            var car=Karts[k].formula;
            var cloth=new StandardMaterial3D{AlbedoColor=new Color("192028"),Roughness=.83f};
            var sleeve=new CylinderMesh{TopRadius=.041f,BottomRadius=.067f,Height=1,RadialSegments=16,Material=cloth};
            for(int i=0;i<2;i++){
                var arm=new MeshInstance3D{Mesh=sleeve};car.AddChild(arm);
                Karts[k].sleeves[i]=arm;
            }
            string name=new[]{"R I V A","S T R A D A","S O L A R","A Z U R","A P E X","O R B I T"}[k];
            string ink=k==5?"181D22":"FFFCF0";
            void Decal(string text,V p,float height,V angles,string color){
                var l=Letters(text,height,color);
                l.Position=p;l.RotationDegrees=angles;car.AddChild(l);
            }
            Decal(name,new V(0,.888f,2.208f),.172f,new V(-7,0,0),ink);
            Decal(tag.Text,new V(0,.46f,-2.274f),.145f,new V(-104,0,180),"101925");
            Decal(tag.Text,new V(0,1.128f,.285f),.09f,new V(-90,0,0),ink);
            foreach(int d in new[]{-1,1}){
                Decal(tag.Text,new V(d*.572f,.8f,1.98f),.142f,new V(0,90*d,0),ink);
                Decal(name,new V(d*.806f,.356f,-.18f),.128f,new V(0,90*d,0),ink);
                Decal("GP",new V(d*.962f,.282f,-2.735f),.098f,new V(0,90*d,0),ink);
                Decal(tag.Text,new V(d*.391f,.579f,.367f),.173f,new V(-82,0,0),ink);
            }
            var shadow=new QuadMesh{Size=new Vector2(2.34f,5.99f),Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Shadow.gdshader")}};
            car.AddChild(new MeshInstance3D{Mesh=shadow,RotationDegrees=new V(-90,0,0),Position=new V(0,.018f,-.37f),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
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
        if(name=="Composite weave"||name=="Race slick"){
            var detail=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Composite.gdshader")};
            detail.SetShaderParameter("rubber",name=="Race slick");
            return surfaces[name]=detail;
        }
        if(name=="Facade"){
            var city=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/City.gdshader")};
            city.SetShaderParameter("plaster",GD.Load<Texture2D>("res://Art/Surfaces/concrete_wall_004_diff_1k.jpg"));
            return surfaces[name]=city;
        }
        if(name=="Track"){
            var road=new ShaderMaterial{ResourceName="Track",Shader=GD.Load<Shader>("res://Art/Track.gdshader")};
            road.SetShaderParameter("aggregate",GD.Load<Texture2D>("res://Art/Surfaces/asphalt_track_diff_2k.jpg"));
            road.SetShaderParameter("grain",GD.Load<Texture2D>("res://Art/Surfaces/asphalt_track_nor_gl_2k.jpg"));
            road.SetShaderParameter("width",Circuit.Half*2);
            return surfaces[name]=road;
        }
        if(name=="Steel rail"){
            return surfaces[name]=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Armco.gdshader")};
        }
        if(name=="Mesh fence")return surfaces[name]=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Fence.gdshader")};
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
        if(name.StartsWith("Livery")||name=="Smoked iridium"||name=="Indigo glass"){
            m.ClearcoatEnabled=true;m.Clearcoat=.86f;m.ClearcoatRoughness=.12f;
        }
        if(name=="Lens"){redLights=m;m.Emission=new Color("ff1000");}
        if(glow>0){m.EmissionEnabled=true;m.Emission=new Color(color);m.EmissionEnergyMultiplier=glow;}
        return surfaces[name]=m;
    }
    static float[] Tangents(List<V> points,List<V> normals,List<Vector2> tex,int[] indices){
        var u=new V[points.Count];var v=new V[points.Count];
        for(int n=0;n<indices.Length;n+=3){
            int a=indices[n],b=indices[n+1],c=indices[n+2];
            var e=points[b]-points[a];var f=points[c]-points[a];
            var i=tex[b]-tex[a];var j=tex[c]-tex[a];
            float det=i.Cross(j);if(Abs(det)<1e-9f)continue;
            var t=(e*j.Y-f*i.Y)/det;var b2=(f*i.X-e*j.X)/det;
            u[a]+=t;u[b]+=t;u[c]+=t;v[a]+=b2;v[b]+=b2;v[c]+=b2;
        }
        var result=new float[4*points.Count];
        for(int i=0;i<points.Count;i++){
            var n=normals[i].Normalized();
            var t=(u[i]-n*u[i].Dot(n)).Normalized();
            if(t.LengthSquared()<.1f)t=n.Cross(Abs(n.Y)<.85f?V.Up:V.Right).Normalized();
            result[4*i]=t.X;result[4*i+1]=t.Y;result[4*i+2]=t.Z;
            result[4*i+3]=n.Cross(t).Dot(v[i])<0?-1:1;
        }
        return result;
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
            if(mat.ResourceName=="Track"||mat is StandardMaterial3D {NormalEnabled:true})
                arrays[(int)Mesh.ArrayType.Tangent]=Tangents(points,normals,uv,index);
            geom.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            geom.SurfaceSetMaterial(s,mat);
        }
        var node=new MeshInstance3D{Mesh=geom,Name=name};
        if(group=="coast"){
            if(name.StartsWith("Grandstand"))node.VisibilityRangeEnd=290;
            if(name.StartsWith("Sector "))node.VisibilityRangeEnd=477;
            if(name.StartsWith("Marshals "))node.VisibilityRangeEnd=245;
            if(name=="Water"||name=="Grid and turbo strips"||name=="Distant mountains")
                node.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            course.AddChild(node);return;
        }
        var kart=Karts[group[3]-'0'];
        if(group.StartsWith("gp_")){
            kart.formula.AddChild(node);
            switch(name){
                case "Monocoque":break;
                case "Pilot":kart.driver=node;node.Position=new V(0,.841f,-.161f);break;
                case "Steering":kart.steering=node;node.Position=new V(0,.814f,-.56f);break;
                case "Rain":kart.brake=node;break;
                case "Overtake":kart.exhaust=node;node.Position=new V(0,.488f,2.022f);break;
                default:
                    int i=name[5]-'0';kart.slick[i]=node;
                    node.Position=new V((i<2?.762f:.809f)*(i%2==0?-1:1),.354f,i<2?1.55f:-1.85f);
                    break;
            }
            return;
        }
        (name=="Helmet"?kart.suit:kart.kart).AddChild(node);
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
