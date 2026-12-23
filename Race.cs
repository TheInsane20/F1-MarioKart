using Godot;
using Riva;
using static System.MathF;
using static Util;
using V=Godot.Vector3;
using N=System.Numerics;

[Tool]
public partial class Race:Node3D
{
    public enum Mode {Title,Grid,Racing,Paused,Results}
    public Mode mode;
    public Driver[] field = new Driver[6];
    readonly Rival[] rivals=new Rival[6];
    public int difficulty=2;
    public string DifficultyName=>difficulty switch{0=>"CLUB",1=>"PRO",_=>"EXPERT"};
    public Driver Player=>field[0];
    public bool assist=true, drift, rear;
    public float best,music=.28f,sfx=.72f,remaining=3,clock;
    public Font title,body;
    public N.Vector2 controls;
    public int Rank {
        get { int r=1;foreach(var d in field)if(d.s>Player.s)r++;return Player.Finished?Player.place:r; }
    }
    Mode held;
    Camera3D camera;
    Porto city;
    Dashboard hud;
    Radio audio;
    Quaternion heading=Quaternion.Identity;
    int finished;
    float bank,remainder;
    bool snap;
    ConfigFile saves=new ConfigFile();
    const string settings="user://porto.cfg";
    public override void _Ready(){
        camera=GetNode<Camera3D>("ChaseCamera");
        title=GD.Load<FontFile>("res://Art/Type/BarlowCondensed-BlackItalic.ttf");
        body=GD.Load<FontFile>("res://Art/Type/BarlowCondensed-SemiBold.ttf");
        if(Engine.IsEditorHint()){
            SetProcess(false);
            SetProcessInput(false);
            Callable.From(PreviewGrid).CallDeferred();
            return;
        }
        DisplayServer.WindowSetTitle("Riva Sprint   /   Porto Sole");
        Engine.MaxFps=90;
        city=new Porto(this,title);
        saves.Load(settings);
        assist=saves.GetValue("driving","assist",true).AsBool();
        difficulty=Math.Clamp(saves.GetValue("driving","difficulty",2).AsInt32(),0,2);
        best=saves.GetValue("records","best",0f).AsSingle();
        music=saves.GetValue("volume","music",music).AsSingle();
        sfx=saves.GetValue("volume","sfx",sfx).AsSingle();
        audio=new Radio(this);
        GetTree().AutoAcceptQuit=false;
        var layer=new CanvasLayer();AddChild(layer);
        hud=new Dashboard{game=this};layer.AddChild(hud);hud.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        Bind("left",Key.A,Key.Left);Bind("right",Key.D,Key.Right);
        Bind("gas",Key.W,Key.Up);Bind("brake",Key.S,Key.Down);
        Bind("drift",Key.Space);Bind("behind",Key.C);
        Reset(Mode.Title);
    }
    // Scene preview nodes have no scene owner. Only the authored camera and light are saved.
    void PreviewGrid(){
        if(!IsInsideTree() || HasNode("Marina") || !Engine.IsEditorHint())return;
        city=new Porto(this,title);
        for(int i=0;i<6;i++)city.Karts[i].Pose(new Driver{id=i,s=-4f-(5-i)*3.15f,x=i%2==0?-2.25f:2.25f},0);
    }
    static void Bind(string tag,params Key[] keys){
        if(InputMap.HasAction(tag))return;
        InputMap.AddAction(tag);
        foreach(var key in keys)InputMap.ActionAddEvent(tag,new InputEventKey{PhysicalKeycode=key});
    }
    bool leaving;
    public override void _ExitTree(){
        if(!leaving)audio?.Silence();
    }
    public override void _Notification(int what){
        if(what==NotificationWMCloseRequest && !Engine.IsEditorHint())ExitGame();
    }
    public async void ExitGame(){
        if(leaving)return;
        leaving=true;Save();SetProcess(false);SetProcessInput(false);
        if(hud!=null)hud.MouseFilter=Control.MouseFilterEnum.Ignore;
        audio?.Silence();
        // Give the audio mixer time to release the last block of each looping stream.
        await ToSignal(GetTree().CreateTimer(.16),SceneTreeTimer.SignalName.Timeout);
        if(IsInsideTree())GetTree().Quit();
    }
    public void Save(){
        saves.SetValue("driving","assist",assist);
        saves.SetValue("driving","difficulty",difficulty);
        saves.SetValue("records","best",best);
        saves.SetValue("volume","music",music);saves.SetValue("volume","sfx",sfx);
        saves.Save(settings);
    }
    public void Reset(Mode m){
        mode=m;finished=0;remaining=3;remainder=0;
        snap=true;bank=0;rear=drift=false;controls=N.Vector2.Zero;
        for(int i=0;i<6;i++){
            field[i]=new Driver {id=i,s=-4f-(5-i)*3.15f,x=i%2==0?-2.25f:2.25f};
            if(i>0)rivals[i]=new Rival(i,difficulty,field[i].x);
        }
        hud.options=false;hud.menu=0;
        if(mode==Mode.Grid)audio.Beep(510);
        CameraStep(0);
    }
    public void Pause(){
        if(hud.options){hud.options=false;hud.menu=0;Save();return;}
        if(mode==Mode.Paused)mode=held;
        else if(mode==Mode.Grid||mode==Mode.Racing){held=mode;mode=Mode.Paused;}
        else if(mode==Mode.Results)Reset(Mode.Title);
        hud.menu=0;audio.Beep(380);
    }
    public void Recover(){if(mode==Mode.Racing){Player.Recover();snap=true;}}
    public override void _Input(InputEvent e){
        if(Engine.IsEditorHint())return;
        if(e is InputEventKey k && k.Pressed&&!k.Echo){
            if(k.Keycode==Key.Escape||k.Keycode==Key.P)Pause();
            else if(k.Keycode==Key.Enter||k.Keycode==Key.KpEnter)hud.Confirm();
            else if(k.Keycode==Key.R){
                if(mode==Mode.Results)Reset(Mode.Grid);else Recover();
            }else if(k.Keycode==Key.Down||k.Keycode==Key.Up)hud.Navigate(k.Keycode==Key.Down?1:-1);
            else if(k.Keycode==Key.Left||k.Keycode==Key.Right)hud.Adjust(k.Keycode==Key.Right?1:-1);
        }
        if(e is InputEventJoypadButton pad&&pad.Pressed){
            switch(pad.ButtonIndex){
                case JoyButton.A:hud.Confirm();break;
                case JoyButton.Start:case JoyButton.B:Pause();break;
                case JoyButton.Y:Recover();break;
                case JoyButton.DpadUp:hud.Navigate(-1);break;
                case JoyButton.DpadDown:hud.Navigate(1);break;
                case JoyButton.DpadLeft:hud.Adjust(-1);break;
                case JoyButton.DpadRight:hud.Adjust(1);break;
            }
        }
    }
    void Advance(float dt){
        bool powered=Player.boost>0,crash=Player.hit>0;int lap=Player.laps;
        for(int i=0;i<field.Length;i++){
            Driver d=field[i];
            if(d.Finished){ d.s+=dt*8;continue; }
            d.Tick(dt,i==0?controls:rivals[i].Drive(d,field,dt),i==0&&drift,i==0&&assist);
            if(d.laps>=3)d.place=++finished;
        }
        for(int i=0;i<field.Length;i++)for(int j=i+1;j<field.Length;j++)Pairs.Contact(field[i],field[j]);
        if(!crash&&Player.hit>0)audio.Hit();
        if(!powered&&Player.boost>0)audio.Beep(890);
        if(Player.laps!=lap){
            if(best==0||Player.last<best){best=Player.last;Save();}
            audio.Beep(1160);
        }
        if(Player.Finished){mode=Mode.Results;hud.menu=0;}
    }
    public override void _Process(double delta){
        if(Engine.IsEditorHint())return;
        float dt=Min((float)delta,.12f);
        if(mode!=Mode.Paused)clock+=dt;
        float turn=Input.GetAxis("left","right"),gas=Input.GetAxis("brake","gas");
        float stick=Input.GetJoyAxis(0,JoyAxis.LeftX);
        if(Abs(stick)>.12f)turn=Sign(stick)*(Abs(stick)-.12f)/.88f;
        float pedals=Input.GetJoyAxis(0,JoyAxis.TriggerRight)-Input.GetJoyAxis(0,JoyAxis.TriggerLeft);
        if(Abs(pedals)>.05f)gas=pedals;
        controls=new N.Vector2(turn,gas);
        drift=Input.IsActionPressed("drift")||Input.IsJoyButtonPressed(0,JoyButton.X);
        rear=Input.IsActionPressed("behind")||Input.IsJoyButtonPressed(0,JoyButton.LeftShoulder);
        if(mode==Mode.Grid){
            int beat=CeilToInt(remaining);remaining-=dt;
            if(remaining<=0){mode=Mode.Racing;remaining=0;audio.Beep(1020);}
            else if(CeilToInt(remaining)!=beat)audio.Beep(510);
        }else if(mode==Mode.Racing){
            remainder+=dt;
            const float tick=1f/120;
            while(remainder>=tick&&mode==Mode.Racing){Advance(tick);remainder-=tick;}
        }
        if(mode!=Mode.Paused){
            for(int i=0;i<6;i++)city.Karts[i].Pose(field[i],clock);
            CameraStep(dt);
        }
        audio.Mix();hud.QueueRedraw();
    }
    void CameraStep(float dt){
        var p=Player;var anchor=Porto.World(p.Position);float fov;
        if(mode==Mode.Title||mode==Mode.Results){
            var q=Porto.Rot(p.Rotation)*new Basis(V.Up,-.78f+.175f*Sin(clock*.25f));
            var pos=anchor+q*new V(0,1.23f+.08f*Cos(clock*.25f),-5.02f);
            var look=Basis.LookingAt(anchor+V.Up*.55f-pos,V.Up);
            camera.Transform=new Transform3D(look*new Basis(V.Up,mode==Mode.Title?.189f:-.189f),pos);
            fov=34;
        }else{
            var follow=(Porto.Rot(Circuit.Orient(p.s+1.25f))*new Basis(V.Up,-p.yaw*.62f)).GetRotationQuaternion();
            heading=snap?follow:heading.Slerp(follow,1-Exp(-9*dt)).Normalized();
            var dir=new Basis(heading)*new Basis(V.Up,rear?PI:0);
            float speed=Clamp01(p.Speed/34);
            bank=Lerp(bank,-p.wheel*speed*.037f,1-Exp(-5*dt));
            var pos=anchor+dir*new V(0,1.78f+speed*.32f,3.98f+speed*.68f);
            pos+=new V(Sin(clock*133),Sin(clock*115),0)*p.hit*.053f;
            var look=dir*Basis.FromEuler(new V(-.14f-.033f*speed,0,bank));
            camera.Transform=new Transform3D(look,pos);
            fov=52+speed*8+(p.boost>0?7:0);
        }
        camera.Fov=snap?fov:Lerp(camera.Fov,fov,1-Exp(-7*dt));snap=false;
    }
}
