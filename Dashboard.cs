using Godot;
using Riva;
using static System.MathF;
using V=Godot.Vector2;
using M=Race.Mode;

public partial class Dashboard:Control
{
    public Race game;
    public int menu;
    public bool options;
    readonly Color gold=new("ffe140"),white=new("f4f6f1"),aqua=new("43efe1"),red=new("fc3c21");
    Color Ink(float a=1)=>new(.028f,.062f,.108f,a);
    float W=>Size.X;
    float H=>Size.Y;
    int Count=>options?5:game.mode switch {M.Title=>3,M.Results=>3,M.Paused=>5,_=>0};
    Rect2[] buttons=new Rect2[5];
    Rect2 pause,selector,vehicle;
    float MenuTop=>(H-900)*.5f;
    Rect2 LapButton=>new(83,MenuTop+591,492,59);
    Rect2 PitButton=>new(47,game.IsFormula?306:191,277,86);
    Rect2 TeamButton=>new(83,MenuTop+518,492,65);
    Rect2 DriveButton=>new(W-444,MenuTop+748,372,92);
    Rect2 BackButton=>new(25,MenuTop+814,390,64);
    Rect2 TeamRow(int i)=>new(25,MenuTop+158+i*58,408,54);
    int hover=-1;
    bool orbit;
    int drag=-1;
    public void Confirm(){
        if(game.Garage){game.LeaveGarage(true);return;}
        if(game.mode==M.Podium){game.Results();return;}
        if(options){
            if(menu==4){options=false;game.Save();menu=0;}else Adjust(1);
        }else if(game.mode==M.Title){
            if(menu==0)game.Reset(M.Grid);
            else if(menu==1){options=true;menu=0;}
            else Quit();
        }else if(game.mode==M.Paused){
            switch(menu){
                case 0:game.Pause();break;
                case 1:game.Reset(M.Grid);break;
                case 2:options=true;menu=0;break;
                case 3:game.Reset(M.Title);break;
                case 4:Quit();break;
            }
        }else if(game.mode==M.Results){
            if(menu==2)game.Celebrate();else game.Reset(menu==0?M.Grid:M.Title);
        }
    }
    void Quit()=>game.ExitGame();
    public void Navigate(int dir){
        if(game.Garage){hover=-1;game.ShowTeam(game.Preview+dir);return;}
        int count=Count;if(count>0)menu=(menu+dir+count)%count;
    }
    public void Adjust(int dir){
        if(game.Garage){game.Rotate(dir*.39f);return;}
        if(!options){if(game.mode==M.Title)game.ChangeCourse();return;}
        if(menu==0)game.music=Util.Clamp01(game.music+.05f*dir);
        else if(menu==1)game.sfx=Util.Clamp01(game.sfx+.05f*dir);
        else if(menu==2)game.assist=!game.assist;
        else if(menu==3){
            game.difficulty=(game.difficulty+dir+3)%3;
            game.Save();
        }
    }
    void Slide(float x){
        float value=Util.Clamp01((x-W/2+70)/320);
        if(drag==0)game.music=value;else if(drag==1)game.sfx=value;
    }
    public override void _GuiInput(InputEvent e){
        if(e is not InputEventMouse mouse)return;
        var p=mouse.Position;
        if(game.Garage){
            hover=-1;
            for(int i=0;i<Teams.All.Length;i++)if(TeamRow(i).HasPoint(p))hover=i;
            if(mouse is InputEventMouseMotion motion&&orbit&&motion.ButtonMask.HasFlag(MouseButtonMask.Left))
                game.Rotate(-motion.Relative.X*.008f,motion.Relative.Y*.005f);
            if(mouse is InputEventMouseButton click){
                orbit=false;
                if(!click.Pressed)return;
                if(click.ButtonIndex==MouseButton.WheelUp)Navigate(-1);
                if(click.ButtonIndex==MouseButton.WheelDown)Navigate(1);
                if(click.ButtonIndex!=MouseButton.Left)return;
                if(hover>=0){game.ShowTeam(hover);if(click.DoubleClick)Confirm();}
                else if(DriveButton.HasPoint(p))Confirm();
                else if(BackButton.HasPoint(p))game.LeaveGarage(false);
                else orbit=true;
            }
            return;
        }
        if(e is InputEventMouseButton up&&!up.Pressed){drag=-1;return;}
        if(drag>=0 && e is InputEventMouseMotion){Slide(p.X);return;}
        bool clicked=e is InputEventMouseButton press&&press.Pressed&&press.ButtonIndex==MouseButton.Left;
        if(clicked&&game.mode==M.Podium){game.Results();return;}
        if(clicked&&game.mode==M.Racing&&PitButton.HasPoint(p)){game.Box();return;}
        if(clicked&&!options&&game.mode==M.Title&&LapButton.HasPoint(p)){game.Length(p.X<236?-1:1);return;}
        if(clicked&&!options&&game.mode==M.Title&&TeamButton.HasPoint(p)){game.Browse();return;}
        if(clicked&&!options&&game.mode==M.Title&&vehicle.HasPoint(p)){game.SwitchVehicle();return;}
        if(clicked&&!options&&game.mode==M.Title&&selector.HasPoint(p)){game.ChangeCourse();return;}
        if(Count==0&&clicked&&pause.HasPoint(p)){game.Pause();return;}
        for(int i=0;i<Count;i++)if(buttons[i].HasPoint(p)){
            if(e is InputEventMouseMotion||clicked)menu=i;
            if(clicked){
                if(options&&i<2){drag=i;Slide(p.X);}
                else Confirm();
            }
            return;
        }
    }
    public static string Stamp(float time){
        int ms=(int)(time*1000);
        return time<=0?"--:--.---":$"{ms/60000:00}:{ms/1000%60:00}.{ms%1000:000}";
    }
    void Box(float x,float y,float w,float h,Color color)=>DrawRect(new Rect2(x,y,w,h),color);
    void Plate(float x,float y,float w,float h,Color c,float skew=13){
        DrawColoredPolygon(new V[]{new(x+skew,y),new(x+w,y),new(x+w-skew,y+h),new(x,y+h)},c);
    }
    void Text(string s,float x,float y,int size,Color c,bool heavy=true,float align=0,bool shadow=false){
        var font=heavy?game.title:game.body;
        V pt=new V(x-align*font.GetStringSize(s,HorizontalAlignment.Left,-1,size).X,y);
        if(shadow)DrawStringOutline(font,pt,s,HorizontalAlignment.Left,-1,size,5,Ink(.82f));
        DrawString(font,pt,s,HorizontalAlignment.Left,-1,size,c);
    }
    void Btn(int i,string label,float x,float y,float w=347,float h=65){
        buttons[i]=new Rect2(x,y,w,h);
        Plate(x,y,w,h,i==menu?gold:Ink(.89f));
        Text(label,x+w*.5f,y+h*.5f+11,31,i==menu?Ink():white,true,.5f);
    }
    void Shade(bool right=false){
        float left=right?W:0,direction=right?-1:1;
        float[] widths={0,.22f,.35f,.50f,.67f};
        float[] opacity={.98f,.90f,.69f,.21f,0};
        for(int i=1;i<widths.Length;i++){
            float a=left+direction*W*widths[i-1],b=left+direction*W*widths[i];
            Color ca=Ink(opacity[i-1]),cb=Ink(opacity[i]);
            DrawPolygon(new V[]{new(a,0),new(a,H),new(b,H),new(b,0)},new Color[]{ca,ca,cb,cb});
        }
    }
    void Banner(string s,float x,float y){
        for(int i=0;i<3;i++)Plate(x+19*i,y-22,19,26,i==2?gold:white,8);
        Text(s,x+75,y,25,white,false);
    }
    void Title(){
        Shade();
        float y=MenuTop;
        selector=new Rect2(83,y+52,492,61);
        Plate(83,y+52,492,61,Ink(.87f));
        Text("<",112,y+94,33,gold);
        Text(Circuit.Monaco?"MONACO     /     MONTE CARLO":"PORTO SOLE     /     ITALIA",327,y+93,29,white,true,.5f);
        Text(">",527,y+94,33,gold);
        Text("TAB    /    CHANGE COURSE",599,y+92,20,aqua,false,0,true);
        if(Circuit.Monaco)Text("© OpenStreetMap contributors    /    ODbL",W-51,H-13,16,white,false,1,true);
        Text("RIVA",74,y+266,194,white);
        Text("SPRINT",72,y+414,194,gold);
        vehicle=new Rect2(83,y+446,492,65);
        Plate(83,y+446,492,65,Ink(.9f));
        Plate(83,y+446,75,65,aqua);
        Text("G",118,y+491,35,Ink(),true,.5f);
        Text(game.IsFormula?"FORMULA GP":"SPRINT KART",177,y+490,33,white);
        Text("SWITCH CLASS   >",547,y+487,22,aqua,false,1);
        var team=Teams.All[game.Chosen];
        Plate(83,y+518,492,65,Ink(.94f));Plate(83,y+518,75,65,white);
        Text("T",118,y+563,35,Ink(),true,.5f);
        Plate(157,y+518,22,65,new Color(team.Paint));
        Text(team.Name.ToUpperInvariant()+"   "+team.Model,186,y+560,24,white);
        Text("CHOOSE TEAM   >",547,y+560,20,aqua,false,1);
        Plate(83,y+591,492,59,Ink(.95f));Plate(83,y+591,75,59,aqua);
        Text("L",118,y+632,33,Ink(),true,.5f);
        Text("<",181,y+631,29,gold);
        Text(game.LapCount+(game.LapCount==1?" LAP":" LAPS"),274,y+632,31,white,true,.5f);
        Text(">",350,y+631,29,gold);
        Text((Circuit.length*game.LapCount/1000).ToString("0.0")+" KM   /   "+game.DifficultyName,550,y+630,21,aqua,false,1);
        Btn(0,"START RACE   >",83,y+663,302,70);
        Btn(1,"SETTINGS",392,y+663,185,70);
        Btn(2,"QUIT",W-178,H-96,138,58);
        Text("ENTER    START       + / -    LAPS       "+game.field.Length+" DRIVERS",89,y+770,22,aqua,false);
        Text("W A S D    DRIVE       SPACE    DRIFT       F    POWER-UP",89,y+807,22,white,false);
        Text("B    PIT STOP       R    RESET       ESC    PAUSE"+(game.IsFormula?"       V    VIEW":""),89,y+845,22,white,false);
        if(game.best>0){Plate(W-337,40,296,61,Ink(.86f));Text("BEST LAP    "+Stamp(game.best),W-190,80,26,gold,false,.5f);}
    }
    void Garage(){
        float y=MenuTop;
        Box(0,0,460,H,Ink(.94f));
        Box(459,0,1,H,new Color("293C51"));
        Banner("FORMULA GP     /     2026",38,y+59);
        Text("CHOOSE TEAM",36,y+129,64,white);
        for(int i=0;i<Teams.All.Length;i++){
            var entry=Teams.All[i];
            bool selected=i==game.Preview;
            float top=TeamRow(i).Position.Y;
            Box(25,top,408,54,selected?gold:new Color(i==hover?"334A61":"152538"));
            var ink=selected?Ink():white;
            Box(26,top,8,54,new Color(entry.Paint));Box(34,top,4,54,new Color(entry.Accent));
            Text(entry.Number.ToString("00"),78,top+37,29,selected?Ink():new Color("ACBFCE"),true,.5f);
            Text(entry.Name.ToUpperInvariant(),116,top+36,25,ink);
            Text(entry.Model,415,top+35,21,selected?Ink():new Color("9EB8CE"),false,1);
        }
        Text("<    ESC    BACK",40,y+852,24,aqua,false);
        Text("1 PLAYER   /   10 AI",414,y+852,21,white,false,1);
        var pick=Teams.All[game.Preview];
        float left=518;
        Text("CAR   "+(game.Preview+1).ToString("00")+"   /   "+Teams.All.Length,left,y+70,23,aqua,false);
        Text(pick.Name.ToUpperInvariant(),left-4,y+155,88,white);
        Text(pick.Model+"    /    #"+pick.Number,left,y+205,34,gold);
        Text("UP / DOWN    CHANGE CAR",left,y+786,23,white,false);
        Text("DRAG   OR   LEFT / RIGHT    ROTATE",left,y+828,23,aqua,false);
        var button=DriveButton;
        Plate(button.Position.X,button.Position.Y,button.Size.X,button.Size.Y,gold,18);
        Text("ENTER    DRIVE THIS CAR   >",W-258,y+806,33,Ink(),true,.5f);
    }
    void Settings(){
        Box(0,0,W,H,Ink(.68f));float x=W/2,y=H/2;
        Box(x-350,y-326,700,652,Ink(.94f));
        Text("SETTINGS",x,y-214,68,white,true,.5f);
        for(int i=0;i<2;i++){
            float yy=y-132+i*83;float v=i==0?game.music:game.sfx;
            buttons[i]=new Rect2(x-267,yy-34,534,68);
            Text(i==0?"MUSIC":"EFFECTS",x-258,yy+10,30,menu==i?gold:white,false);
            Box(x-70,yy-5,320,10,new Color("355059"));Box(x-70,yy-5,320*v,10,aqua);
            Box(x-77+320*v,yy-15,14,30,gold);
        }
        Btn(2,"STEERING ASSIST    /    "+(game.assist?"ON":"OFF"),x-269,y+3,538);
        Btn(3,"RIVALS    /    "+game.DifficultyName,x-269,y+86,538);
        Text(game.mode==M.Paused?"RIVAL CHANGES APPLY NEXT RACE":"CLUB      /      PRO      /      EXPERT",x,y+186,22,aqua,false,.5f);
        Btn(4,"BACK",x-269,y+213,538);
    }
    void PauseMenu(){
        Box(0,0,W,H,Ink(.68f));float x=W*.5f,y=H*.5f;
        Text("PAUSED",x,y-168,96,white,true,.5f);
        var labels=new[]{"RESUME","RESTART RACE","SETTINGS","MAIN MENU","QUIT"};
        for(int i=0;i<5;i++)Btn(i,labels[i],x-183,y-103+77*i,366);
    }
    readonly Driver[] order=new Driver[Teams.All.Length];
    void TeamOrder(bool full){
        game.Standings(order);
        int count=full?game.field.Length:3;
        int start=full?0:System.Math.Clamp(game.Rank-2,0,game.field.Length-count);
        float x=full?60:48,top=full?H*.5f-226:191,w=full?428:276,row=full?46:34;
        if(full){
            Box(x,top-62,w,59,Ink(.95f));
            Text("RACE RESULTS",x+19,top-21,32,white);
        }
        for(int i=0;i<count;i++){
            var d=order[start+i];var team=Teams.All[d.team];
            float y=top+row*i;
            bool player=d==game.Player;
            Color ink=player?gold:white;
            Box(x,y,w,row-2,Ink(player?.98f:.82f));
            Box(x,y,7,row-2,new Color(team.Paint));
            Box(x+7,y,3,row-2,new Color(team.Accent));
            Text((start+i+1).ToString(),x+32,y+row*.73f,full?27:21,ink,true,.5f);
            Text(Race.Entry(d),x+58,y+row*.73f,full?27:21,ink);
            string suffix=full?(d.Finished?Stamp(d.time):"RACING"):(d.pit.Active?"PIT":player?"YOU":"#"+team.Number);
            Text(suffix,x+w-13,y+row*.73f,full?25:20,ink,false,1);
        }
    }
    void Results(){
        TeamOrder(true);
        Shade(true);float x=W-362,y=H*.5f;
        Text(game.Rank==1?"VICTORY":"FINISH",x,y-198,136,gold,true,.5f);
        Text("P"+game.Rank+"   /   "+game.field.Length,x,y-80,85,white,true,.5f);
        Text("RACE TIME      "+Stamp(game.Player.time),x,y+12,35,white,false,.5f);
        Text("BEST LAP      "+Stamp(game.best),x,y+73,35,aqua,false,.5f);
        Text(game.LapCount+(game.LapCount==1?" LAP":" LAPS")+"     /     "+game.PitStops+(game.PitStops==1?" STOP":" STOPS"),x,y+116,23,white,false,.5f);
        Btn(0,"RACE AGAIN",x-190,y+148,380);
        Btn(1,"MAIN MENU",x-190,y+224,380);
        Btn(2,"VIEW PODIUM",x-190,y+300,380);
    }
    V Map(float s){
        var p=Circuit.At(s);
        return Circuit.Monaco?new V(157+(p.X-63)*.246f,H-164-(p.Z-83)*.246f):new V(163+(p.X-111)*.98f,H-159-(p.Z-6)*.98f);
    }
    void Tyres(){
        var p=game.Player.pit;
        var pos=PitButton.Position;
        float x=pos.X,y=pos.Y;
        Color c=p.Condition>40?aqua:p.Condition>19?gold:red;
        Box(x,y,277,86,Ink(.9f));
        Text("TYRES   "+p.Condition+"%",x+12,y+26,22,c);
        Text("STOPS   "+p.Stops,x+263,y+25,19,white,false,1);
        Box(x+12,y+35,251,6,new Color("344751"));Box(x+12,y+35,251*(1-p.Wear),6,c);
        bool last=p.Next(game.Player)>=game.LapCount;
        string line=p.Active?"PIT LANE":p.Release>0?"FRESH TYRES":game.BoxLap>0?"B   CANCEL   /   BOX LAP "+game.BoxLap:
            last?"PITS CLOSED":p.Condition<35?"B   BOX FOR NEW TYRES":"B   REQUEST PIT STOP";
        Text(line,x+13,y+71,22,p.Requested>0||p.Condition<35?gold:white);
    }
    void Service(){
        var p=game.Player.pit;
        float x=W*.5f;
        Plate(x-325,H-162,650,125,Ink(.95f),19);
        Text(p.ServiceTime<0?"PIT ENTRY":p.ServiceTime<3.4f?"CHANGING TYRES":"PIT EXIT",x-276,H-100,41,white);
        Text(p.Remaining.ToString("0.0")+" s",x+274,H-100,46,gold,true,1);
        Box(x-277,H-77,554,8,new Color("344751"));Box(x-277,H-77,554*Util.Clamp01(p.Elapsed/Stint.Duration),8,aqua);
        Text("AUTO DRIVE     /     RACE TIME    "+Stamp(game.Player.time),x,H-184,24,white,false,.5f,true);
    }
    void Ceremony(){
        float x=W*.5f;
        Text(Circuit.Name+"     /     "+game.LapCount+(game.LapCount==1?" LAP":" LAPS"),x,56,27,aqua,false,.5f,true);
        Text("PODIUM",x,133,83,white,true,.5f,true);
        Plate(x-204,H-88,408,59,gold);
        Text("ENTER     RACE RESULTS    >",x,H-49,29,Ink(),true,.5f);
        Text("YOUR FINISH    /    P"+game.Rank,52,H-52,27,white,false,0,true);
    }
    void Live(){
        var d=game.Player;
        Plate(40,36,175,100,Ink(.92f));Plate(40,36,23,100,gold);
        Text(game.Rank.ToString(),99,112,70,white,true,.5f);Text("/ "+game.field.Length,142,108,34,gold,false);
        Plate(212,36,162,100,Ink(.83f));
        Text("LAP",294,70,22,aqua,false,.5f);Text($"{Math.Min(game.LapCount,d.laps+1)} / {game.LapCount}",290,118,42,white,true,.5f);
        Plate(W-390,36,253,76,Ink(.87f));Text(d.lapTime>0?Stamp(d.lapTime):"00:00.000",W-265,92,46,white,true,.5f);
        pause=new Rect2(W-137,36,93,76);Plate(W-137,36,93,76,Ink(.87f));
        for(int i=0;i<2;i++)Box(W-105+i*19,57,11,33,white);
        if(game.best>0)Text("BEST    "+Stamp(game.best),W-265,151,26,white,false,.5f,true);
        Tyres();
        if(game.InPit){Service();return;}
        // In the onboard view leave both mirror panels clear of the speed display.
        float scale=game.Onboard&&!game.rear?.67f:1;
        DrawSetTransform(new V(W,H),0,V.One*scale);
        Plate(-374,-177,333,139,Ink(.92f),24);
        Text(Round(d.Speed*3.6f).ToString(),-196,-77,103,white,true,1);
        Text("KM/H",-174,-88,34,gold,false);
        if(game.IsFormula){
            int gear=Vehicle.Gear(d.u);
            Text(gear==0?"R":gear.ToString(),-79,-86,44,white,true,.5f);
            float rev=Vehicle.Rev(d.u);
            for(int k=0;k<12;k++)Box(-341+k*21,-164,16,6,k>=rev*12?new Color("344751"):k<6?aqua:k<9?gold:red);
        }
        Box(-352,-60,269,9,new Color("344751"));
        Box(-352,-60,269*Util.Clamp01(Max(d.boost,d.charge)),9,d.charge>.48f?gold:aqua);
        DrawSetTransform(V.Zero);
        string message=d.boost>0?"BOOST":d.charge>.48f?"RELEASE TO BOOST":d.charge>.02f?"DRIFT":Abs(d.Heading)>100?"WRONG WAY":"";
        if(message!="")Text(message,W-211*scale,H-196*scale,(int)(36*scale),aqua,true,.5f,true);
        var power=d.power;
        if(power.Held!=Item.Empty){
            var tint=PowerVisuals.Tint(power.Held);
            Plate(W*.5f-121,36,242,63,Ink(.9f));
            Plate(W*.5f-121,36,19,63,tint);
            Text(power.Held==Item.Barrier?"GUARD":power.Held.ToString().ToUpperInvariant(),W*.5f-86,78,33,tint);
            Text("F  /  RB",W*.5f+70,77,23,white,false,.5f);
        }
        if(power.Shield>0||power.Shock>0||power.Wave>0){
            string fx=power.Shock>0?"PULSE HIT":power.Wave>0?"PULSE":power.Blocked>0?"BLOCKED":"GUARD   "+power.Shield.ToString("0.0");
            Text(fx,W*.5f,power.Held==Item.Empty?93:144,31,power.Shock>0||power.Wave>0?PowerVisuals.Tint(Item.Pulse):aqua,true,.5f,true);
        }
        if(Circuit.Monaco){
            float s=Util.Repeat(d.s,Circuit.length);
            string loc=s switch{<145=>"BOULEVARD ALBERT I",<255=>"SAINTE DÉVOTE",<675=>"BEAU RIVAGE",<845=>"MASSENET",<995=>"CASINO",<1195=>"MIRABEAU HAUT",<1310=>"GRAND HOTEL",<1380=>"MIRABEAU BAS",<1528=>"PORTIER",<1920=>"TUNNEL",<2190=>"NOUVELLE CHICANE",<2450=>"TABAC",<2780=>"PISCINE",<2970=>"LA RASCASSE",<3088=>"ANTHONY NOGHÈS",_=>"BOULEVARD ALBERT I"};
            Text(loc,52,172,25,white,true,0,true);
        }
        if(game.IsFormula)TeamOrder(false);
        int samples=Circuit.Monaco?330:105;
        for(int i=0;i<2;i++)for(int j=0;j<samples;j++)
            DrawLine(Map(j*Circuit.length/samples),Map((j+1)*Circuit.length/samples),i==0?Ink(.86f):white,i==0?11:5,true);
        for(int i=game.field.Length-1;i>=0;i--){
            var pt=Map(game.field[i].s);
            DrawCircle(pt,i==0?13:8,Ink());DrawCircle(pt,i==0?10:5,i==0?gold:game.IsFormula?new Color(Teams.All[game.field[i].team].Paint):red);
        }
        bool grid=game.mode==M.Grid;
        string notice=grid?Ceiling(game.remaining).ToString():d.time<.84f?"GO!":d.flash>0?"LAP "+(d.laps+1):"";
        if(notice!="")Text(notice,W*.5f,H*.375f,grid?132+(int)(game.remaining%1*27):96,gold,true,.5f,true);
    }
    public override void _Draw(){
        if(game.Garage){Garage();return;}
        if(options){Settings();return;}
        switch(game.mode){
            case M.Podium:Ceremony();break;
            case M.Classifying:
                Plate(W/2-262,H*.5f-60,524,120,Ink(.93f));
                Text("FINISH   /   P"+game.Rank,W/2,H*.5f+5,59,gold,true,.5f);
                Text("FINALISING RACE TIMES",W/2,H*.5f+39,22,white,false,.5f);
                break;
            case M.Title:Title();break;
            case M.Paused:PauseMenu();break;
            case M.Results:Results();break;
            default:Live();break;
        }
    }
}
