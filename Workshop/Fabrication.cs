using System.Numerics;
using static System.MathF;
public static class Fabrication {
public static BinaryWriter output;
public static Vector2 Unit(this Vector2 p)=>Vector2.Normalize(p);
public static void Vec(this BinaryWriter b,Vector3 v){b.Write(v.X);b.Write(v.Y);b.Write(-v.Z);}
public static void Str(this BinaryWriter b,string s){var a=System.Text.Encoding.UTF8.GetBytes(s);b.Write(a.Length);b.Write(a);}
public static Quaternion FromTo(Vector3 a,Vector3 b){
 var dot=Vector3.Dot(a,b);if(dot<-.99999f)return Quaternion.CreateFromAxisAngle(Vector3.UnitX,PI);
 return Quaternion.Normalize(new Quaternion(Vector3.Cross(a,b),1+dot));
}
public static float PerlinNoise(float x,float y)=>.5f+.24f*Sin(x*2+y*3)+.19f*Cos(y*4-x)+.07f*Sin(17*x+5*y);
}
public record Material(string name,string color,float shine,float metal,string image,float glow);
public static class Random {
 static System.Random r=new(7709);
 public static float Range(float a,float b)=>a+(b-a)*(float)r.NextDouble();
 public static int Range(int a,int b)=>r.Next(a,b);
}

