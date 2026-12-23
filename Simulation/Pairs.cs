using Riva;using static System.MathF;using static Util;public class Pairs{        public static void Contact(Driver a,Driver b){
            float ds=Repeat(a.s-b.s+Circuit.length*.5f,Circuit.length)-Circuit.length*.5f,dx=a.x-b.x;
            float length=Vehicle.Formula?5.37f:2.17f,width=Vehicle.Formula?1.95f:1.62f;
            if(Abs(ds)>length||Abs(dx)>width||a.Finished||b.Finished||a.pit.Protected||b.pit.Protected)return;
            float x=dx/width,z=ds/length;
            float dist=Sqrt(x*x+z*z);
            if(dist>=1)return;
            float lateral=dist<.001f?1:x/dist,forward=dist<.001f?0:z/dist;
            float push=(1-dist)*.51f;
            a.x=Clamp(a.x+push*lateral*width,-Circuit.Limit,Circuit.Limit);
            b.x=Clamp(b.x-push*lateral*width,-Circuit.Limit,Circuit.Limit);
            float correction=push*forward*length;
            a.s=Min(a.s+correction,(a.laps+1)*Circuit.length-.001f);
            b.s=Min(b.s-correction,(b.laps+1)*Circuit.length-.001f);
            float approach=(a.u-b.u)*forward+(a.v-b.v)*lateral;
            if(approach>=0)return;
            float impulse=-.61f*approach;
            a.u+=forward*impulse;b.u-=forward*impulse;
            a.v+=lateral*impulse;b.v-=lateral*impulse;
            if(impulse>1){a.hit=b.hit=.21f;}
        }
}
