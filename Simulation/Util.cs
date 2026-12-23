global using System;
using System.Numerics;
using static System.MathF;
public static class Util {
public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t);
 public const float Rad2Deg=180/PI,Deg2Rad=PI/180;
 public static float Repeat(float a,float b)=>a-b*Floor(a/b);
 public static float DeltaAngle(float a,float b)=>Repeat(b-a+180,360)-180;
 public static float Clamp(float a,float b,float c)=>Math.Clamp(a,b,c);
 public static float Clamp01(float a)=>Math.Clamp(a,0,1);
 public static float InverseLerp(float a,float b,float c)=>Clamp01((c-a)/(b-a));
 public static float MoveTowards(float a,float b,float d)=>a+Clamp(b-a,-d,d);
 public static int CeilToInt(float x)=>(int)Ceiling(x);
 public static int FloorToInt(float x)=>(int)Floor(x);
 public static Vector3 Unit(this Vector3 p)=>Vector3.Normalize(p);
 public static float Angle(Vector3 a,Vector3 b,Vector3 up)=>Rad2Deg*Atan2(Vector3.Dot(Vector3.Cross(a,b),up),Vector3.Dot(a,b));
 public static Quaternion Look(Vector3 t,Vector3 y)=>Quaternion.CreateFromYawPitchRoll(Atan2(t.X,t.Z),-Asin(t.Y),0);

}
