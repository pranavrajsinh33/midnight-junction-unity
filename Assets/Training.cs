using UnityEngine;
public partial class Junction {
 // Lessons advance only when the player operates the indicated real control.
 enum Action {Green1,A,Green2,B,Green3,UV,Tap,Temp,Paper,Siding,Hold,Pass,Transit,Finish}
 struct Step {
  public Action input; public string text;
  public Step(Action action,string description){input=action;text=description;}
 }
 readonly Step[] lesson={
  new Step(Action.Green1,"EXP01 NEEDS T1. TAP T1 TO SET GREEN."),
  new Step(Action.Transit,"THE EXPRESS IS CLEAR. WATCH IT CROSS."),
  new Step(Action.A,"FREIGHT NEEDS T2. PULL SW-A TO CHANGE ROUTE."),
  new Step(Action.Green2,"T2 IS SELECTED. TAP T2 FOR GREEN."),
  new Step(Action.Transit,"FREIGHT STOPS AT THE INSPECTION PLATFORM."),
  new Step(Action.UV,"CHECK THE SEAL UNDER ULTRAVIOLET LIGHT."),
  new Step(Action.Tap,"THE SEAL IS FAKE. TAP THE HULL TO LISTEN."),
  new Step(Action.Temp,"CHECK THE BOILER TEMPERATURE."),
  new Step(Action.Paper,"TAP THE MANIFEST TO READ THE NIGHT ORDERS."),
  new Step(Action.Paper,"ONE BAD TEST IS ENOUGH. TAP TO RETURN."),
  new Step(Action.Siding,"FAKE SEAL! PULL SID TO OPEN THE SIDING."),
  new Step(Action.Hold,"STAMP HOLD TO DETAIN THE FREIGHT."),
  new Step(Action.Transit,"THE FREIGHT IS LEAVING BY THE SIDING."),
  new Step(Action.B,"MAIL NEEDS T3. SW-B OVERRIDES SW-A."),
  new Step(Action.Green3,"TAP T3 TO CLEAR THE MAIL TRAIN."),
  new Step(Action.Transit,"MAIL CLEARED. ANOTHER FREIGHT IS DUE."),
  new Step(Action.B,"RELEASE SW-B TO RESTORE YOUR T2 ROUTE."),
  new Step(Action.Transit,"T2 IS STILL GREEN. NO NEW SIGNAL NEEDED."),
  new Step(Action.UV,"CHECK THIS SEAL."),
  new Step(Action.Tap,"VALID SEAL. LISTEN FOR A HOLLOW HULL."),
  new Step(Action.Temp,"SOLID HULL. CHECK THE BOILER."),
  new Step(Action.Pass,"ALL THREE RESULTS ARE SAFE. STAMP PASS."),
  new Step(Action.Transit,"THE FREIGHT IS CLEAR TO DEPART."),
  new Step(Action.Transit,"NO HEADLIGHTS. AN UNKNOWN TRAIN ON T2."),
  new Step(Action.UV,"USE UV TO REVEAL THE UNKNOWN SEAL."),
  new Step(Action.Tap,"GHOST SEAL! COMPLETE THE HULL CHECK."),
  new Step(Action.Temp,"FINISH THE BOILER CHECK."),
  new Step(Action.Siding,"OPEN THE SIDING FOR THE GHOST TRAIN."),
  new Step(Action.Hold,"STAMP HOLD TO PROTECT THE LINE."),
  new Step(Action.Transit,"THE LINE IS SAFE. WATCH THE LAST TRAIN."),
  new Step(Action.Finish,"TRAINING COMPLETE")
 };
 bool training;
 int step;
 Action TaskNow=>lesson[step].input;
 void Practice(){
  Begin(false);training=true;step=0;queue.Clear();noticeUntil=0;
  foreach(int k in new[]{0,1,2,1,3}){
   int n=queue.Count;
   queue.Add(new Train{type=k,id=names[k]+"0"+(n+1),weight=18+n*7,dir=n==2?-1:1,
    track=k==0?0:k==2?2:1,bad=n==1?1:k==3?4:0,eta=2+n*50});
  }
 }
 void PracticeTick(float dt){
  if(TaskNow!=Action.Transit)return;
  if(yard.Count==0){
   var t=queue[0];t.eta-=dt*2;
   if(t.eta>0)return;
   queue.RemoveAt(0);t.x=t.dir==1?-4:484;t.speed=150;yard.Add(t);
   if(t.type!=3)Sound(1);
   if(t.track!=1)Reward(40);
  }
  MoveTrains(dt);
  if(dock!=null||yard.Count==0){
   step++;
   if(queue.Count>0&&dock==null)queue[0].eta=2;
  }
 }
 RectInt Target(Action a){
  switch(a){
   case Action.Green1:return new RectInt(139,216,46,12);
   case Action.Green2:return new RectInt(191,216,46,12);
   case Action.Green3:return new RectInt(243,216,46,12);
   case Action.A:return new RectInt(139,175,46,41);
   case Action.B:return new RectInt(191,175,46,41);
   case Action.Siding:return new RectInt(243,175,46,41);
   case Action.Paper:return new RectInt(300,172,140,94);
   case Action.UV:return new RectInt(444,172,32,19);
   case Action.Tap:return new RectInt(444,191,32,19);
   case Action.Temp:return new RectInt(444,210,32,19);
   case Action.Pass:return new RectInt(444,229,32,19);
   case Action.Hold:return new RectInt(444,248,32,19);
   default:return new RectInt();
  }
 }
 bool PracticeInput(int x,int y){
  if(TaskNow==Action.Finish){
   if(y>=207&&y<240){
    if(x>=83&&x<233)Begin(false);
    else if(x>=247&&x<397){mode=Mode.Title;training=false;}
   }
   return false;
  }
  if(TaskNow==Action.Transit)return false;
  if(!Target(TaskNow).Contains(new Vector2Int(x,y))){Note("FOLLOW THE OUTLINE",1);return false;}
  step++;debounce=.15f;return true;
 }
 void DrawLesson(){
  R(0,0,385,21,Black);Plate(0,0,84,21);C(42,7,"LESSON "+(step+1)+"/"+lesson.Length,Gold);
  C(235,7,lesson[step].text,Light);
  if(dock!=null){
   C(66,198,"AT PLATFORM",Paper);C(66,212,dock.id+" / T2",Lamp);
   for(int j=0;j<3;j++){
    bool done=(dock.scan&(1<<j))!=0;
    T(25,226+j*11,done?"[+]":"[ ]",done?Green:Edge);
    T(49,226+j*11,new[]{"UV SEAL","HULL TAP","BOILER"}[j],done?Light:Ice);
   }
  }
  if(TaskNow==Action.Finish){
   Timber(168,102);
   Plate(51,175,378,88);C(240,187,"FIVE TRAINS CLEARED",Lamp,2);
   Key(83,207,150,33,"START SHIFT",Gold,true);Key(247,207,150,33,"MAIN MENU");
   C(240,246,"THE CLOCK WILL RUN DURING REAL INSPECTIONS.",Ice);return;
  }
  if(TaskNow==Action.Transit)return;
  var r=Target(TaskNow);int c=time%1<.55f?Light:Gold;
  R(r.x-1,r.y-1,r.width+2,2,c);R(r.x-1,r.yMax-1,r.width+2,2,c);
  R(r.x-1,r.y,2,r.height,c);R(r.xMax-1,r.y,2,r.height,c);
 }
}
