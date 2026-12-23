using Godot;
using Riva;
using static System.MathF;

public class Radio
{
    Race race;
    AudioStreamPlayer engine,formula,tires,music,cue;
    AudioStreamWav bell,bump;
    const int Rate=24000;
    AudioStreamWav Synth(float sec,Func<float,float> value){
        var bytes=new byte[(int)(Rate*sec)*2];
        for(int i=0;i<bytes.Length/2;i++){
            int sample=(int)(Math.Clamp(value(i/(float)Rate),-1,1)*32760);
            bytes[2*i]=(byte)sample;bytes[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Data=bytes,MixRate=Rate,Format=AudioStreamWav.FormatEnum.Format16Bits,
            LoopMode=sec>=1?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled,LoopEnd=bytes.Length/2};
    }
    AudioStreamPlayer Channel(AudioStream tone){
        var source=new AudioStreamPlayer{VolumeDb=-80,Stream=tone};
        race.AddChild(source);if(tone!=null)source.Play();return source;
    }
    public Radio(Race root){
        race=root;var rng=new Random(515);
        float Air()=>(float)rng.NextDouble()*2-1;
        float S(float f,float t)=>Sin(2*PI*f*t);
        float previous=0;
        engine=Channel(Synth(1,t=>{
            float pulse=S(51,t)+.42f*S(102,t)+.28f*S(153,t)+.15f*S(306,t);
            return .31f*pulse+.092f*S(259,t)+.05f*Air()*(1+S(51,t));
        }));
        formula=Channel(Synth(1,t=>{
            float pulse=.27f*S(256,t)+.19f*S(512,t)+.09f*S(768,t)+.055f*S(1024,t);
            float whine=.055f*S(871,t)+.044f*S(1192,t)+.066f*S(128,t);
            return pulse+whine+.037f*Air();
        }));
        tires=Channel(Synth(1,t=>{
            previous=Util.Lerp(previous,Air(),.24f);
            return previous*.62f+.13f*Sin(2*PI*920*t+4*S(19,t))+.066f*S(1328,t);
        }));
        bell=Synth(.27f,t=>.58f*S(510,t)*Exp(-11*t)*Min(t*250,1));
        bump=Synth(.4f,t=>(.58f*Air()+.6f*S(82,t))*Exp(-14*t));
        cue=Channel(null);
        float[] bass={55,73.416f,65.406f,48.999f};
        int[] phrase={12,19,24,27,31,24,19,26,24,31,36,31,27,19,24,19};
        music=Channel(Synth(16,t=>{
            float f=bass[(int)t/2%4],beat=t%.5f,note=t%.25f;
            float sub=.23f*(S(f,beat)+.32f*S(f*2,beat))*Exp(-5*beat);
            float drum=.42f*Sin(300*beat-10*Exp(-48*beat))*Exp(-17*beat);
            float hats=Air()*Exp(-56*note)*(.13f+((int)(t*2)%2)*.11f);
            float key=f*Pow(2,phrase[(int)(t*4)%16]/12f);
            float pluck=(S(key,note)+.22f*S(key*2,note))*.15f*Min(note*80,1)*Exp(-12*note);
            return sub+drum+hats+pluck;
        }));
    }
    public void Beep(float hz){cue.Stream=bell;cue.PitchScale=hz/510;cue.Play();}
    public void Hit(){cue.Stream=bump;cue.PitchScale=1;cue.Play();}
    public void Silence(){
        foreach(var player in new[]{engine,formula,tires,music,cue}){
            var sound=player.Stream;
            player.Stop();
            player.Stream=null;
            if(sound!=null && sound!=bell && sound!=bump)sound.Dispose();
        }
        bell?.Dispose();bump?.Dispose();
        bell=bump=null;
    }
    float Db(float v)=>Mathf.LinearToDb(Max(.00001f,v));
    public void Mix(){
        var p=race.Player;bool paused=race.mode==Race.Mode.Paused;
        float gain=race.sfx*(paused?.22f:1)*(p.Finished?0:race.InPit?.61f:1);
        cue.VolumeDb=Db(race.sfx*.57f);
        float rev=Vehicle.Rev(p.u);
        formula.PitchScale=Util.Lerp(formula.PitchScale,.48f+rev*1.74f,.33f);
        formula.VolumeDb=Vehicle.Formula?Db(gain*(.085f+.21f*rev+.109f*Max(0,race.controls.Y))):-80;
        engine.VolumeDb=Vehicle.Formula?-80:Db(gain*(.105f+Min(1,p.Speed/24)*.42f));
        engine.PitchScale=Util.Lerp(engine.PitchScale,.76f+p.Speed*.064f+Max(0,race.controls.Y)*.26f+(p.boost>0?.31f:0),.11f);
        tires.VolumeDb=Db(gain*Max(p.slide,Min(1,Abs(p.v)*.175f))*.55f);
        music.VolumeDb=Db(race.music*(paused?.45f:race.mode==Race.Mode.Racing?.56f:1));
    }
}
