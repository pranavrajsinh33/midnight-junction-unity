using UnityEngine;
using System.Collections.Generic;
using Rand=UnityEngine.Random;

public partial class Junction:MonoBehaviour {
 enum Mode {Title,Guide,Play,Pause,Depot,Lost,Won}
 Mode mode,back;
 class Train {
  public int type,track,weight,bad,dir,scan;
  public float eta,x,wait,speed,travel;
  public int Motion=>held?1:dir;
  public string id;
  public bool spoof,warned,leaving,held;
 }
 List<Train> queue=new List<Train>(),yard=new List<Train>();
 Train dock;
 int shift=1,bulbs=3,cash,cleared,serial; int route=>lever[1]?2:lever[0]?1:0;
 bool[] lever=new bool[3],perk=new bool[6];
 float[] throwPos=new float[3];
 int[] signal={0,0,0},colors={Red,Amber,Green},cost={90,120,140,180,200,240};
 string[] names={"EXP","FRT","MAIL","UNK"},upgrades={"SPARE BULB","EARLY WIRE","UV RELAY","HEATED LEVERS","HAZARD X2","AUTO EXPRESS"};
 string[] benefits={"RESTORE ONE LIFE","6S MORE NOTICE","AUTO SCAN SEAL","NO FROZEN POINTS","DOUBLE HOLD PAY","ROUTE T1 EXPRESS"};
 float time,remaining=300,noticeUntil,freeze,nextFlash,flash,debounce;
 bool endless,orders,mute,ambienceOff,musicOff;
 string notice="",cause="";
 int weather=>shift>=4&&remaining%60<15?3:shift>=3?2:shift==2?1:0;
 int limit=>110-5*Mathf.Min(shift,6);
 AudioSource fx,rain,music;
 AudioClip[] sounds=new AudioClip[5];
 void Start(){
  Application.targetFrameRate=60;
  InitPixels(); InitAudio(); Screen.sleepTimeout=SleepTimeout.NeverSleep;
  musicOff=PlayerPrefs.GetInt("music")==1;mute=PlayerPrefs.GetInt("sfx")==1;ambienceOff=PlayerPrefs.GetInt("ambience")==1;Volumes();
 }
 void InitAudio(){
  fx=gameObject.AddComponent<AudioSource>();rain=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();
  var random=new System.Random(33);
  for(int k=0;k<6;k++){
   int n=new[]{1650,11025,6600,12000,3800,88200}[k];
   float[] data=new float[n];float low=0,f=new[]{160,950,625,90,220,0}[k];
   for(int j=0;j<n;j++){
    float noise=(float)random.NextDouble()*2-1,t=j/22050f;
    low+=.25f*(noise-low);

    data[j]=k==5?low:(.33f*Mathf.Sin(t*f*6.283f)+.15f*Mathf.Sin(t*f*12.71f)+noise*(k==0||k==4?.34f:.026f))*Mathf.Exp(-5f*j/n);
   }
   var clip=AudioClip.Create("Rail "+k,n,1,22050,false);clip.SetData(data,0);
   if(k==5)rain.clip=clip;else sounds[k]=clip;
  }
  rain.loop=music.loop=true;rain.Play();music.clip=Resources.Load<AudioClip>("Night");if(music.clip)music.Play();
 }
 void Volumes(){rain.volume=ambienceOff?0:.12f;music.volume=musicOff?0:.45f;PlayerPrefs.SetInt("music",musicOff?1:0);PlayerPrefs.SetInt("sfx",mute?1:0);PlayerPrefs.SetInt("ambience",ambienceOff?1:0);}
 void Sound(int k){if(!mute&&fx)fx.PlayOneShot(sounds[k],.65f);}
 void OnApplicationPause(bool paused){if(paused&&mode==Mode.Play)mode=Mode.Pause;}
 void Update(){
  var a=Screen.safeArea;
  float s=Mathf.Min(a.width/W,a.height/H);
  if(s>=1)s=Mathf.Floor(s);
  frame=new Rect(Mathf.Round(a.center.x-W*s/2),Mathf.Round(Screen.height-a.center.y-H*s/2),W*s,H*s);
  float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
  if(mode!=Mode.Pause&&mode!=Mode.Guide)time+=dt;
  debounce-=dt;
  if(Input.GetKeyDown(KeyCode.Escape)){
   if(mode==Mode.Play)mode=Mode.Pause;else if(mode==Mode.Pause)mode=Mode.Play;else if(mode==Mode.Guide)mode=back;
  }
  if(Input.touchCount>0){for(int i=0;i<Input.touchCount;i++){var t=Input.GetTouch(i);if(t.phase==TouchPhase.Began)Tap(t.position);}}
  else if(Input.GetMouseButtonDown(0))Tap(Input.mousePosition);
  if(mode==Mode.Play)Tick(dt);
  for(int i=0;i<3;i++)throwPos[i]=Mathf.MoveTowards(throwPos[i],lever[i]?1:0,dt*8);
  Draw();screen.SetPixels32(pixels);screen.Apply(false);
 }
 void Tap(Vector2 v){if(frame.width>0)Click(Mathf.FloorToInt((v.x-frame.x)*W/frame.width),Mathf.FloorToInt((Screen.height-v.y-frame.y)*H/frame.height));}
 void Begin(bool infinite){
  training=false;shift=1;bulbs=3;cash=serial=cleared=0;endless=infinite;perk=new bool[6];StartShift();
 }
 void StartShift(){
  remaining=300;nextFlash=time+Rand.Range(20,45);flash=freeze=0;mode=Mode.Play;
  yard.Clear();queue.Clear();dock=null;orders=false;
  lever=new bool[3];signal=new int[3];
  for(int i=0;i<4;i++)AddTrain();
  Note("SET ROUTE + GREEN",5);
 }
 void AddTrain(){
  int d=Mathf.Min(shift,10);
  float gap=Mathf.Max(7.2f,Rand.Range(15f,20f)-d);
  if(shift>=4&&serial%6==5)gap=5;
  float eta=queue.Count==0?16:queue[queue.Count-1].eta+gap;
  int k=serial==0?0:serial==1?1:shift>=4&&serial%6>=4?0:shift>=4&&Rand.value<.23f?3:Rand.Range(0,3);
  int track=k==1||k==3?1:serial==0?0:Rand.value<.5f?0:2;
  if(queue.Count>0&&gap<7&&track==queue[queue.Count-1].track)track=2-track;
  if(queue.Count>0&&track==1&&queue[queue.Count-1].track==1)
   eta=Mathf.Max(eta,queue[queue.Count-1].eta+12);
  var t=new Train{type=k,track=track,eta=eta,weight=Rand.Range(8,81),dir=Rand.value<.5f?-1:1,
   bad=k==3?4:serial==1?1:Rand.value<.48f?Rand.Range(1,4):0,spoof=shift>=4&&k!=3&&Rand.value<.2f};
  t.id=names[k]+(++serial%100).ToString("00");queue.Add(t);
 }
 void Note(string message,float seconds=3){notice=message;noticeUntil=time+seconds;}
 void Damage(string why){
  if(mode!=Mode.Play)return;
  cause=why;Note(why);Sound(3);
  if(--bulbs==0){mode=Mode.Lost;Record();}
 }
 void Reward(int amount){cash+=amount;cleared++;Note("CLEARED +$"+amount,2);Sound(2);}
 void Tick(float dt){
  if(training){PracticeTick(dt);return;}
  remaining=Mathf.Max(0,remaining-dt);freeze-=dt;flash-=dt;
  if(shift>=3&&time>=nextFlash){flash=.16f;nextFlash=time+Rand.Range(20,45);if(!perk[3])freeze=1.3f;}
  foreach(var t in queue){
   t.eta-=dt;
   if(!t.warned&&t.eta<=4){t.warned=true;if(t.type!=3)Sound(1);}
  }
  var first=queue[0];
  if(first.eta<=0&&remaining>0){
   int lane=route,light=signal[lane];
   if(perk[5]&&first.track==0&&first.type==0){lane=0;light=2;}
   if(light==0&&first.eta>-5){Note("RED - SET GREEN!",.3f);}
   else{
    queue.RemoveAt(0);AddTrain();
    Train other=yard.Find(v=>v.track==lane&&!v.held);
    if(light==0)Damage("MISSED "+first.id);
    else if(lane!=first.track)Damage("WRONG TRACK");
    else if(other!=null&&(light==2||other==dock||other.dir!=first.dir)){
     Damage("COLLISION");yard.Remove(other);if(dock==other)dock=null;
    }
    else{
     first.x=first.dir==1?-4:484;first.speed=light==1?49:98;
     yard.Add(first);
     if(lane!=1)Reward((first.type==0?32:24)+(light==2&&first.eta>-.3f?8:0));
    }
   }
  }
  if(mode!=Mode.Play)return;
  MoveTrains(dt);
  if(remaining<=0&&dock==null&&!yard.Exists(t=>t.track==1&&!t.leaving)){
   mode=shift>=5&&!endless?Mode.Won:Mode.Depot;
   Record();
  }
 }
 void MoveTrains(float dt){
  for(int i=yard.Count-1;i>=0;i--){
   Train v=yard[i];if(v==dock){v.wait+=dt;continue;}
   if(v.speed==49&&yard.Exists(a=>a!=v&&a.track==v.track&&(a.x-v.x)*v.dir>0&&Mathf.Abs(a.x-v.x)<138))continue;
   float stop=v.dir>0?300:168;
   bool approaching=v.track==1&&!v.leaving;
   float speed=v.speed;
   if(approaching) speed=Mathf.Min(speed,Mathf.Sqrt(2*185*Mathf.Abs(stop-v.x))+12);
   if(v.leaving) speed=Mathf.Min(speed,24+Mathf.Sqrt(2*150*Mathf.Abs(v.x-stop)));
   float before=v.x;
   v.x+=v.Motion*speed*dt;
   if(approaching&&(v.x-stop)*v.dir>=0){
    v.x=stop;dock=v;orders=false;if(perk[2])v.scan=1;Sound(4);
   }
   v.travel+=(v.x-before)*v.dir;
   if(v.x>624||v.x< -140)yard.RemoveAt(i);
  }
 }
 void Record(){
  if(cleared>PlayerPrefs.GetInt("record"))PlayerPrefs.SetInt("record",cleared);
 }
 void Stamp(bool hold){
  if(dock==null)return;
  if(hold&&!lever[2]){Note("PULL SID FIRST");return;}
  if(dock.scan!=7){Note("USE ALL 3 TOOLS");return;}
  if(hold!=(dock.bad!=0))Damage(hold?"FALSE DETENTION":"HAZARD RELEASED");
  else Reward((hold?(perk[4]?140:70):45)+(dock.wait<9?15:0));
  dock.held=hold;dock.leaving=true;dock.speed=120;

  dock=null;orders=false;lever[2]=false;
 }
}
