using Riva;using static System.MathF;using static Util;public class Pairs{        public static void Contact(Driver a,Driver b){
            float ds=Repeat(a.s-b.s+Circuit.length*.5f,Circuit.length)-Circuit.length*.5f,dx=a.x-b.x;
            if(Abs(ds)>2.18f||Abs(dx)>1.65f||a.Finished||b.Finished)return;
            float x=dx/1.62f,z=ds/2.17f;
            float dist=Sqrt(x*x+z*z);
            if(dist>=1)return;
            float lateral=dist<.001f?1:x/dist,forward=dist<.001f?0:z/dist;
            float push=(1-dist)*.51f;
            a.x=Clamp(a.x+push*lateral*1.62f,-Circuit.Limit,Circuit.Limit);
            b.x=Clamp(b.x-push*lateral*1.62f,-Circuit.Limit,Circuit.Limit);
            float correction=push*forward*2.17f;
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
