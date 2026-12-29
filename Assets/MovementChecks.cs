#if UNITY_EDITOR
using System.IO;
using UnityEngine;
public partial class Junction {
 public static void CheckMovement(){
  var go=new GameObject();
  try{go.AddComponent<Junction>().TestMotion();}
  finally{Object.DestroyImmediate(go);}
 }
 void TestMotion(){
  InitPixels();mute=true;time=0;
  string dir=System.Environment.GetEnvironmentVariable("JUNCTION_FRAMES");
  int frameIndex=0;
  void Assert(bool pass,string message){if(!pass)throw new System.Exception(message);}
  void Capture(){
   if(string.IsNullOrEmpty(dir))return;
   Draw();screen.SetPixels32(pixels);screen.Apply();
   File.WriteAllBytes(Path.Combine(dir,frameIndex++.ToString("D4")+".png"),screen.EncodeToPNG());
  }
  foreach(int direction in new[]{1,-1}){
   foreach(bool siding in new[]{false,true}){
    Begin(false);noticeUntil=0;int path=siding?1:2;
    lever[1]=!siding;lever[0]=siding;signal[path]=2;
    throwPos[0]=siding?1:0;throwPos[1]=siding?0:1;
    var train=new Train{type=siding?1:2,track=path,dir=direction,id=siding?"FRT02":"MAIL03",weight=42,bad=1,
     speed=98,x=direction>0?-4:484};
    yard.Add(train);queue.Clear();bool stopped=false;
    for(int tick=0;tick<360&&yard.Count>0;tick++){
     if(train==dock){
      stopped=true;float parked=train.travel;
      for(int n=0;n<30;n++){time+=1f/30;MoveTrains(1f/30);Capture();}
      Assert(parked==train.travel,"Parked wheels turned");
      train.scan=7;lever[2]=true;Stamp(true);
      Assert(train.dir==direction&&train.held,"Engine flipped at HOLD");
     }
     float last=train.x;time+=1f/30;
     MoveTrains(1f/30);Capture();
     Assert(Mathf.Abs(train.x-last)<=4.01f,"Position jumped");
     if(train.held)Assert(train.x>=last,"Wrong siding direction");
     for(int i=0;i<136;i++){
      int x=Mathf.RoundToInt(train.x)+direction*(i-135);
      int lane=train.held?3:path;
      Assert(Mathf.Abs(Rail(x,lane)-Rail(x-1,lane))<=1,"Discontinuous track");
     }
    }
    Assert(stopped==siding&&yard.Count==0,"Train failed to leave");
   }
  }
  Debug.Log("MOVEMENT CHECKS PASSED");
 }
}
#endif
