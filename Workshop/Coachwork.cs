using System;
using System.Collections.Generic;
using System.Numerics;
using static Util;
using static Fabrication;


using static System.MathF;

namespace Riva.Workshop
{
    // Mesh authoring helper. Batch by region and surface instead of a GameObject per bolt.
    public class Coachwork
    {
        public static Material Paint(string name,string color,float shine=.36f,float metal=0,string image=null,float glow=0)=>new(name,color,shine,metal,image??"",glow);
        public static string RGB(string code)=>code;
        protected static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        protected static readonly Vector3 X=Vector3.UnitX,Y=Vector3.UnitY,Z=Vector3.UnitZ;
        protected static Quaternion Ang(float pitch,float yaw=0,float roll=0)=>Quaternion.CreateFromYawPitchRoll(yaw*Deg2Rad,pitch*Deg2Rad,roll*Deg2Rad);
        protected static readonly int[] S={-1,1};
        protected Vector3 origin;
        protected Quaternion basis=Quaternion.Identity;
        protected void Frame(Vector3 o, Quaternion q){origin=o;basis=q;}
        protected Vector3 W(Vector3 p)=>origin+Vector3.Transform(p,basis);
        protected Material black=>Paint("Graphite","171F2A",.5f,.48f);
        protected Material rubber=>Paint("Vulcanized rubber","202126",.24f);
        protected Material bright=>Paint("Ivory","F2F3EC",.46f,.08f);
        protected Material steel=>Paint("Aluminum","BAC3CC",.68f,.77f);
        protected Material amber=>Paint("Signal","FFE140",.44f,.1f,null,.22f);
        protected Material red=>Paint("Vermilion","EE3522",.53f,.16f);
        protected Material aqua=>Paint("Lagoon","067D88");
        protected Material glass=>Paint("Indigo glass","244760",.9f,.52f);
        readonly List<Vector3> p=new(),n=new();
        readonly List<Vector2> uv=new();
        readonly Dictionary<Material,List<int>> tris=new();
        List<int> Indices(Material m){
            if(!tris.TryGetValue(m,out var list)){list=new List<int>();tris.Add(m,list);}return list;
        }
        void Vertex(Vector3 point,Vector3 normal,Vector2 tex){p.Add(W(point));n.Add(Vector3.Transform(normal,basis));uv.Add(tex);}
        void Faces(List<int> t,int a,int b,int c,int d){
            t.Add(a);t.Add(b);t.Add(c);t.Add(a);t.Add(c);t.Add(d);
        }
        protected void Triangle(Material m,Vector3 a,Vector3 b,Vector3 c){
            var normal=Vector3.Cross(b-a,c-a).Unit();var t=Indices(m);
            foreach(var pt in new[]{a,b,c}){
                t.Add(p.Count);Vertex(pt,normal,new(pt.X/6,pt.Z/6));
            }
        }
        protected void Quad(Material m, Vector3 a,Vector3 b,Vector3 c,Vector3 d,float tileX=1,float tileY=1,
             float start=0,bool both=false){
            var norm=Vector3.Cross(b-a,c-a).Unit();int h=p.Count;
            Vertex(a,norm,new(0,start));Vertex(b,norm,new(0,start+tileY));
            Vertex(c,norm,new(tileX,start+tileY));Vertex(d,norm,new(tileX,start));
            Faces(Indices(m),h,h+1,h+2,h+3);
            if(both)Quad(m,d,c,b,a,tileX,tileY,start);
        }
        protected void Box(Material m,Vector3 center,Vector3 size,Quaternion rot=default){
            if(rot==default)rot=Quaternion.Identity;
            var x=Vector3.Transform(X,rot)*size.X*.5f;var y=Vector3.Transform(Y,rot)*size.Y*.5f;var z=Vector3.Transform(Z,rot)*size.Z*.5f;
            void Side(Vector3 o,Vector3 u,Vector3 v){
                Quad(m,o-u-v,o-u+v,o+u+v,o+u-v,Max(.2f,u.Length()*.65f),Max(.2f,v.Length()*.65f));
            }
            Side(center+y,x,z);Side(center-y,x,-z);Side(center+z,y,x);Side(center-z,y,-x);
            Side(center+x,z,y);Side(center-x,z,-y);
        }
        // Surfaces of revolution, with shared normals along the profile and split texture seam.
        protected void Lathe(Material m,Vector3 a,Vector3 axis,Vector2[] profile,int steps=20,float span=360,float offset=0){
            Quaternion q=FromTo(Y,axis.Unit());
            int h=p.Count;var t=Indices(m);
            for(int j=0;j<profile.Length;j++){
                var here=profile[j];
                var dir=(profile[Math.Min(j+1,profile.Length-1)]-profile[Math.Max(j-1,0)]).Unit();
                for(int i=0;i<=steps;i++){
                    float theta=(offset+span*i/steps)*Deg2Rad;
                    var radial=V(Sin(theta),0,Cos(theta));
                    Vertex(a+Vector3.Transform(radial*here.X+Y*here.Y,q),Vector3.Transform(dir.Y*radial-dir.X*Y,q),new((float)i/steps,(float)j/(profile.Length-1)));
                    if(i<steps && j<profile.Length-1){
                        int b=h+j*(steps+1)+i;
                        Faces(t,b,b+1,b+steps+2,b+steps+1);
                    }
                }
            }
        }
        protected void Tube(Material m,Vector3 a,Vector3 b,float radius,float end=-1,int steps=10){
            if(end<0)end=radius;
            float l=(b-a).Length();
            Lathe(m,a,b-a,new Vector2[]{new(.001f,0),new(radius,0),new(radius,.008f*l),new(end,l*.992f),new(end,l),new(.001f,l)},steps);
        }
        protected void Ring(Material m,Vector3 c,Vector3 axis,float r,float bead,int steps=32){
            var profile=new Vector2[9];
            for(int i=0;i<9;i++)profile[i]=new Vector2(r+bead*Cos(i*PI/4),bead*Sin(i*PI/4));
            Lathe(m,c,axis,profile,steps);
        }
        protected void Oval(Material m,Vector3 c,Vector3 radius,Quaternion rot=default,int sides=20,int rows=12,float power=1f,float rough=0){
            if(rot==default)rot=Quaternion.Identity;
            int h=p.Count;var t=Indices(m);
            float Shape(float f,float k)=>Sign(f)*Pow(Abs(f),k);
            for(int j=0;j<=rows;j++){
                float phi=PI*(j/(float)rows-.5f);
                for(int i=0;i<=sides;i++){
                    float theta=2*PI*i/sides;
                    var v=V(Cos(phi)*Sin(theta),Sin(phi),Cos(phi)*Cos(theta));
                    var s=V(Shape(v.X,power),Shape(v.Y,power),Shape(v.Z,power));
                    var normal=V(Shape(v.X,2-power)/radius.X,Shape(v.Y,2-power)/radius.Y,Shape(v.Z,2-power)/radius.Z).Unit();
                    float k=1+rough*(PerlinNoise(v.X*4+c.X+v.Y,v.Z*4+c.Z)-.5f);
                    Vertex(c+Vector3.Transform(s*radius,rot)*k,Vector3.Transform(normal,rot),new Vector2(i/(float)sides*Max(1,radius.X),j/(float)rows*Max(1,radius.Y*.6f)));
                    if(i<sides&&j<rows){int a=h+j*(sides+1)+i;Faces(t,a,a+1,a+sides+2,a+sides+1);}
                }
            }
        }

        // Closed section loft. Split the UV seam but use matching normals on both sides.
        protected void Loft(Material m,int sides,int sections,Func<int,float,Vector3> point){
            int start=p.Count;
            var t=Indices(m);
            for(int j=0;j<=sections;j++)for(int i=0;i<=sides;i++){
                float angle=(i%sides)*2*PI/sides;
                var du=point(j,angle+.001f)-point(j,angle-.001f);
                var dv=point(Math.Min(j+1,sections),angle)-point(Math.Max(j-1,0),angle);
                var normal=Vector3.Cross(du,dv);
                Vertex(point(j,angle),normal.LengthSquared()>1e-20f?normal.Unit():Y,new((float)i/sides,(float)j/sections));
                if(i<sides&&j<sections){
                    int k=start+j*(sides+1)+i;
                    Faces(t,k,k+1,k+sides+2,k+sides+1);
                }
            }
        }
        protected void Flush(string parent,string name,bool shadow=true){
            var b=Fabrication.output;if(p.Count==0)return;
            b.Write(1);b.Str(parent);b.Str(name);b.Write(p.Count);
            foreach(var a in p)b.Vec(a);
            foreach(var a in n)b.Vec(a);
            foreach(var a in uv){b.Write(a.X);b.Write(1-a.Y);}
            b.Write(tris.Count);
            foreach(var kv in tris){
                var m=kv.Key;b.Str(m.name);b.Str(m.color);b.Write(m.shine);b.Write(m.metal);b.Str(m.image);b.Write(m.glow);
                b.Write(kv.Value.Count);foreach(var i in kv.Value)b.Write(i);
            }
            p.Clear();n.Clear();uv.Clear();tris.Clear();
        }
    }
}

