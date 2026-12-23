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
    Node3D set;
    PowerVisuals items;
    Instruments instruments;
    string BestKey=>(Vehicle.Formula?"gp_":"")+(Circuit.Monaco?"monaco":"best");
    public bool IsFormula=>Vehicle.Formula;
    public bool Onboard{get;private set;}
    public float Meters=>Player.s;
    public void SwitchVehicle(){
        if(mode!=Mode.Title||hud.options)return;
        Vehicle.Formula=!Vehicle.Formula;
        best=saves.GetValue("records",BestKey,0f).AsSingle();
        Reset(Mode.Title);Save();audio.Beep(660);
    }
    void View(){
        if(!Vehicle.Formula||mode!=Mode.Grid&&mode!=Mode.Racing)return;
        Onboard=!Onboard;snap=true;
    }
    public bool IsMonaco=>Circuit.Monaco;
    public string Inventory=>Player.power.Held.ToString();
    public int Uses=>Player.power.Activations;
    public int RivalUses=>field[1].power.Activations+field[2].power.Activations+field[3].power.Activations+field[4].power.Activations+field[5].power.Activations;
    void LoadTrack(bool monaco){
        if(set!=null){RemoveChild(set);set.QueueFree();}
        Circuit.Select(monaco);
        best=saves.GetValue("records",BestKey,0f).AsSingle();
        set=new Node3D{Name="World"};AddChild(set);
        city=new Porto(set,title);
        items=new PowerVisuals(set,city,title);
        instruments=new Instruments(set,city.Karts[0],title);
        DisplayServer.WindowSetTitle("Riva Sprint   /   "+Circuit.Name);
        GetNode<DirectionalLight3D>("Sun").RotationDegrees=monaco?new V(-38,61,0):new V(-35,114,0);
    }
    public void ChangeCourse(){
        if(mode!=Mode.Title||hud.options)return;
        LoadTrack(!Circuit.Monaco);Reset(Mode.Title);Save();audio.Beep(720);
    }
    void Activate(){
        if(mode!=Mode.Racing)return;
        var kind=Player.power.Held;
        if(Player.power.Use(Player,field))audio.Beep(kind==Item.Pulse?255:kind==Item.Nitro?1080:715);
    }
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
        saves.Load(settings);
        Vehicle.Formula=saves.GetValue("driving","formula",true).AsBool();
        LoadTrack(saves.GetValue("driving","monaco",true).AsBool());
        assist=saves.GetValue("driving","assist",true).AsBool();
        difficulty=Math.Clamp(saves.GetValue("driving","difficulty",2).AsInt32(),0,2);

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
        Vehicle.Formula=true;Circuit.Select(false);
        city=new Porto(this,title);
        for(int i=0;i<6;i++)city.Karts[i].Pose(new Driver{id=i,s=Vehicle.Grid(i),x=i%2==0?-2.25f:2.25f},0);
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
        saves.SetValue("driving","formula",Vehicle.Formula);
        saves.SetValue("driving","assist",assist);
        saves.SetValue("driving","difficulty",difficulty);
        saves.SetValue("records",BestKey,best);
        saves.SetValue("driving","monaco",Circuit.Monaco);
        saves.SetValue("volume","music",music);saves.SetValue("volume","sfx",sfx);
        saves.Save(settings);
    }
    public void Reset(Mode m){
        mode=m;finished=0;remaining=3;remainder=0;
        snap=true;bank=0;rear=drift=Onboard=false;controls=N.Vector2.Zero;
        for(int i=0;i<6;i++){
            field[i]=new Driver {id=i,s=Vehicle.Grid(i),x=i%2==0?-2.25f:2.25f};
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
            else if(k.Keycode==Key.F||k.Keycode==Key.E)Activate();
            else if(k.Keycode==Key.Tab)ChangeCourse();
            else if(k.Keycode==Key.G)SwitchVehicle();
            else if(k.Keycode==Key.V)View();
            else if(k.Keycode==Key.R){
                if(mode==Mode.Results)Reset(Mode.Grid);else Recover();
            }else if(k.Keycode==Key.Down||k.Keycode==Key.Up)hud.Navigate(k.Keycode==Key.Down?1:-1);
            else if(k.Keycode==Key.Left||k.Keycode==Key.Right)hud.Adjust(k.Keycode==Key.Right?1:-1);
        }
        if(e is InputEventJoypadButton pad&&pad.Pressed){
            switch(pad.ButtonIndex){
                case JoyButton.A:hud.Confirm();break;
                case JoyButton.Start:case JoyButton.B:Pause();break;
                case JoyButton.Y:if(mode==Mode.Title)SwitchVehicle();else Recover();break;
                case JoyButton.RightStick:View();break;
                case JoyButton.RightShoulder:Activate();break;
                case JoyButton.DpadUp:hud.Navigate(-1);break;
                case JoyButton.DpadDown:hud.Navigate(1);break;
                case JoyButton.DpadLeft:hud.Adjust(-1);break;
                case JoyButton.DpadRight:hud.Adjust(1);break;
            }
        }
    }
    void Advance(float dt){
        bool powered=Player.boost>0,crash=Player.hit>0;int lap=Player.laps;
        bool had=Player.power.Held!=Item.Empty,shocked=Player.power.Shock>0;
        for(int i=0;i<field.Length;i++){
            Driver d=field[i];
            if(d.Finished){ d.s+=dt*8;d.power.Shield=d.power.Wave=d.power.Shock=0;continue; }
            float previous=d.s;
            d.Tick(dt,i==0?controls:rivals[i].Drive(d,field,dt),i==0&&drift,i==0&&assist);
            d.power.Step(d,previous,dt);
            if(d.laps>=3)d.place=++finished;
        }
        for(int i=0;i<field.Length;i++)for(int j=i+1;j<field.Length;j++)Pairs.Contact(field[i],field[j]);
        for(int i=1;i<field.Length;i++)field[i].power.Think(field[i],field);
        if(!had&&Player.power.Held!=Item.Empty)audio.Beep(1340);
        if(!crash&&Player.hit>0||!shocked&&Player.power.Shock>0)audio.Hit();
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
            for(int i=0;i<6;i++){
                city.Karts[i].model.Visible=i==0||mode!=Mode.Title&&mode!=Mode.Results;
                city.Karts[i].Pose(field[i],clock);
            }
            city.Signal(mode==Mode.Grid?remaining:0);
            instruments.Update(Player,Vehicle.Formula&&Onboard&&!rear&&(mode==Mode.Grid||mode==Mode.Racing));
            items.Update(field,clock);
            CameraStep(dt);
        }
        audio.Mix();hud.QueueRedraw();
    }
    void CameraStep(float dt){
        var p=Player;var anchor=Porto.World(p.Position);float fov;
        if(mode==Mode.Title||mode==Mode.Results){
            var q=Porto.Rot(p.Rotation)*new Basis(V.Up,Vehicle.Formula?-.775f+.079f*Sin(clock*.27f):-.78f+.175f*Sin(clock*.25f));
            var pos=Vehicle.Formula?anchor+q*new V(0,1.91f+.16f*Cos(clock*.25f),-9.16f):
                anchor+q*new V(0,1.23f+.08f*Cos(clock*.25f),-5.02f);
            var look=Basis.LookingAt(anchor+V.Up*.55f-pos,V.Up);
            camera.Transform=new Transform3D(look*new Basis(V.Up,mode==Mode.Title?(Vehicle.Formula?.138f:.189f):-.189f),pos);
            fov=Vehicle.Formula?35:34;
        }else if(Vehicle.Formula&&Onboard&&!rear){
            var pose=Porto.Rot(p.Rotation);
            var pos=anchor+pose*new V(0,1.324f,.078f);
            camera.Transform=new Transform3D(pose*Basis.FromEuler(new V(-.186f,0,-.008f*p.Tilt)),pos);
            fov=72+Clamp01(p.u/80)*6;
        }else{
            var follow=(Porto.Rot(Circuit.Orient(p.s+1.25f))*new Basis(V.Up,-p.yaw*.62f)).GetRotationQuaternion();
            heading=snap?follow:heading.Slerp(follow,1-Exp(-9*dt)).Normalized();
            var dir=new Basis(heading)*new Basis(V.Up,rear?PI:0);
            float speed=Clamp01(p.Speed/(Vehicle.Formula?78:34));
            bank=Lerp(bank,-p.wheel*speed*.037f,1-Exp(-5*dt));
            var pos=Vehicle.Formula?anchor+dir*new V(0,2.37f+speed*.3f,(rear?7.45f:6.57f)+speed*.64f):
                anchor+dir*new V(0,1.78f+speed*.32f,3.98f+speed*.68f);
            if(Vehicle.Formula){
                // Pull in the chase camera when the wall is close beside a rotated car.
                var right=Porto.Rot(Circuit.Orient(p.s)).X;
                float offset=right.Dot(pos-anchor)+p.x;
                pos+=right*(Clamp(offset,-Circuit.Limit,Circuit.Limit)-offset);
            }
            pos+=new V(Sin(clock*133),Sin(clock*115),0)*p.hit*.053f;
            var look=dir*Basis.FromEuler(new V((Vehicle.Formula?-.124f:-.14f)-.033f*speed,0,bank));
            camera.Transform=new Transform3D(look,pos);
            fov=(Vehicle.Formula?49:52)+speed*8+(p.boost>0?6:0);
        }
        camera.Fov=snap?fov:Lerp(camera.Fov,fov,1-Exp(-7*dt));snap=false;
    }
}
