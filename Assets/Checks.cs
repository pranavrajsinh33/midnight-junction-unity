#if UNITY_EDITOR
using UnityEngine;
using System.IO;
public partial class Junction {
 public static void CheckGame(){
  var go=new GameObject();var g=go.AddComponent<Junction>();
  try{g.TestRun();}finally{Object.DestroyImmediate(go);}
 }
 void TestRun(){
  InitPixels();mute=true;time=4;
  R(0,0,64,64,Black);D(32,32,30,Bronze);D(32,32,28,Gold);D(32,32,26,Sky);
  for(int i=0;i<4;i++){R(19-i*2,38+i*4,27+i*4,2,Brass);}
  for(int i=-1;i<=1;i+=2)L(32+i*6,35,32+i*14,54,Light);
  Box(19,11,27,30,Steel,Black);R(17,11,31,3,Gold);Box(22,16,21,9,Lamp,Black);R(31,16,3,9,Steel);
  D(32,32,8,Black);D(32,32,6,Glow);D(32,32,4,Light);D(23,37,2,Red);D(41,37,2,Red);
  var icon=new Texture2D(512,512);var data=new Color32[512*512];
  for(int j=0;j<data.Length;j++)data[j]=pixels[(206+j/4096)*480+j%512/8];
  icon.SetPixels32(data);icon.Apply();File.WriteAllBytes("Assets/Rail.png",icon.EncodeToPNG());
  void Check(bool ok,string why){if(!ok)throw new System.Exception(why);}
  void Snap(string name){
   Draw();screen.SetPixels32(pixels);screen.Apply();
   File.WriteAllBytes("../"+name+".png",screen.EncodeToPNG());
  }
  var track=Resources.Load<AudioClip>("Night");
  Check(track!=null&&track.length>46&&track.length<48,"Music missing");
  for(int k=0;k<4;k++){
   var sprite=TrainModels.Make(k);
   var tex=new Texture2D(TrainModels.Width,TrainModels.Height);
   for(int j=0;j<TrainModels.Height;j++)for(int x=0;x<TrainModels.Width;x++)
    tex.SetPixel(x,TrainModels.Height-1-j,sprite[j*TrainModels.Width+x]);
   tex.Apply();File.WriteAllBytes("Assets/RollingStock/"+TrainModels.Names[k]+".png",tex.EncodeToPNG());
  }
  Click(170,220);Check(training,"Start practice");
  Click(250,190);Run(400);Check(step==0&&bulbs==3&&remaining==300,"Practice waits");
  for(int i=0;i<1200&&TaskNow!=Action.Finish;i++){
   if(TaskNow==Action.Transit){Run(5);continue;}
   if(step==5)Snap("Tutorial");
   if(step==24)Snap("Ghost");
   var r=Target(TaskNow);debounce=0;Click(r.x+r.width/2,r.y+r.height/2);
  }
  Check(TaskNow==Action.Finish&&cleared==5&&bulbs==3,"Lessons failed "+step+" "+cleared);
  Snap("Graduation");Click(150,215);Check(!training&&cash==0&&bulbs==3&&signal[0]+signal[1]+signal[2]==0&&serial==4&&mode==Mode.Play,"Lesson handoff");
  mode=Mode.Title;time=4;
  Snap("Title");Click(90,220);Snap("Guide");Click(224,230);debounce=0;
  Click(162,221);Check(signal[0]==2,"Green");Snap("Booth");
  void Run(int n){for(int k=0;k<n&&mode==Mode.Play;k++){debounce-=.05f;time+=.05f;Tick(.05f);}}
  Run(330);Check(cleared==1,"First train");Click(161,193);Click(228,238);throwPos[0]=1;
  Run(455);Check(dock!=null,"Freight");Click(455,178);Click(455,196);Click(455,218);Snap("Inspection");
  Click(263,192);Click(460,257);Check(dock==null&&cleared==2&&bulbs==3,"Hold");
  for(int trial=0;trial<10;trial++){Begin(false);
  for(int level=1;level<=5;level++){
   for(int n=0;n<6500&&mode==Mode.Play;n++){
    Train v=queue[0];lever[0]=v.track==1;lever[1]=v.track==2;signal[v.track]=2;
    if(dock!=null){dock.scan=7;lever[2]=true;Stamp(dock.bad!=0);}
    Run(1);
   }
   Check(bulbs==3,"Unavoidable loss "+level+" "+cause);
   if(level<5){Check(mode==Mode.Depot,"Depot");Click(240,230);}
  }
  Check(mode==Mode.Won,"Win");}
  Begin(true);Run(1800);Check(mode==Mode.Lost,"Timeout loss");
  Debug.Log("JUNCTION TESTS PASSED");
 }
}
#endif
