using static System.MathF;
using static Util;

namespace Riva;

public enum Item { Empty, Nitro, Barrier, Pulse }

// All drivers use the same slots and effect rules. Each row can be collected once
// per lap per kart, so a trailing kart still has a chance to defend itself.
public sealed class Powers {
    static readonly float[] coast={62,216,395,552,704};
    static readonly float[] streets={73,267,510,807,947,1163,1368,1500,1788,1964,2175,2420,2589,2770,3075,3252};
    public static float[] Rows=>Circuit.Monaco?streets:coast;
    public static float Lane(int slot)=>(slot-1)*(Circuit.Monaco?3.04f:3.98f);
    public static Item Kind(int row,int slot)=>(Item)(1+(row+slot)%3);
    public Item Held;
    public float Shield,Wave,Shock,Blocked,Collect,Used;
    public int Hits,Activations;
    int last=-1;
    public bool Available(int row,int lap)=>lap*Rows.Length+row>last;
    public void Step(Driver me,float previous,float dt){
        Shield=Max(0,Shield-dt);Wave=Max(0,Wave-dt);Shock=Max(0,Shock-dt);
        Blocked=Max(0,Blocked-dt);Collect=Max(0,Collect-dt);Used=Max(0,Used-dt);
        if(me.pit.Active||me.s<=previous||me.s<0||Held!=Item.Empty)return;
        int lap=(int)(me.s/Circuit.length);
        float here=me.s-lap*Circuit.length;
        for(int i=0;i<Rows.Length;i++){
            if(here<Rows[i]||here-(me.s-previous)>=Rows[i]||!Available(i,lap))continue;
            int slot=Math.Clamp((int)Round(me.x/Lane(2))+1,0,2);
            if(Abs(me.x-Lane(slot))>1.52f)return;
            Held=Kind(i,slot);last=lap*Rows.Length+i;Collect=.52f;
            break;
        }
    }
    static float Gap(Driver a,Driver b)=>Abs(Repeat(a.s-b.s+Circuit.length*.5f,Circuit.length)-Circuit.length*.5f);
    public void Think(Driver me,Driver[] field){
        if(Held==Item.Empty||Collect>.23f||me.Finished||me.pit.Active)return;
        if(Held==Item.Nitro){
            if(me.boost>0||me.hit>0||me.u<8)return;
            for(int k=0;k<46;k+=5)if(Abs(Circuit.Bend(me.s+k))>.02f)return;
        }else{
            bool threatened=false;
            foreach(var other in field){
                if(other==me||other.Finished||other.pit.Protected)continue;
                float gap=Gap(me,other);
                if(Held==Item.Pulse&&other.power.Shield<=0&&other.power.Shock<=0&&gap<29)threatened=true;
                if(Held==Item.Barrier&&Shield<=0&&gap<33)threatened=true;
            }
            if(!threatened){
                float next=Rows[0]+Circuit.length;
                float s=Repeat(me.s,Circuit.length);
                foreach(float row in Rows)if(row>s){next=row;break;}
                if(next-s>12)return;
            }
        }
        Use(me,field);
    }
    public bool Use(Driver me,Driver[] field){
        if(Held==Item.Empty||me.Finished||me.pit.Active)return false;
        switch(Held){
            case Item.Nitro:me.boost=Max(2.25f,me.boost);break;
            case Item.Barrier:Shield=5.5f;break;
            case Item.Pulse:
                Wave=.64f;
                foreach(var other in field){
                    if(other==me||other.Finished||other.pit.Protected||Gap(me,other)>30)continue;
                    Powers p=other.power;
                    if(p.Shield>0){p.Blocked=.73f;continue;}
                    if(p.Shock>0)continue;
                    other.u*=.58f;other.boost=0;p.Shock=.88f;Hits++;
                }
                break;
        }
        Activations++;Held=Item.Empty;Used=.5f;return true;
    }
}
